# Property reads by number: A/B on an iPhone 14 Plus

Measured on 2026-12-14 on the same iPhone 14 Plus as the [read cache run](../2026-12-14-iphone14plus-read-cache/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is `main` before the change (commit `9bc34acc`).
- **B** adds property numbers: the runtime lookup (`57fe91af`) and the generator change (`77dae049`).

Both apps contain the same native library. The `realm-wrappers` binaries are byte-identical once their code signatures are removed, so A and B differ only in managed code.

## What changed

The getter of every property used to pass the property's name: `GetValue("Name")`. For a managed object, each get looked the name up in a dictionary (`Metadata.GetPropertyIndex`) to find the property's index and its read-cache slot, before the read cache or native code was reached.

Now the source generator gives each property a number, its position in the model class, and the getter passes it with the name: `GetValue(3, "Name")`. On the first get of each number, `Metadata` resolves the name as before. It keeps the index and slot in an array, so later gets of that property read one array entry. Setters other than the primary key's work the same way. Unmanaged objects are unaffected, because their generated accessor already reads fields.

## Method

Same as the read-cache run:

- **Alternating launches:** A and B were launched alternately with [tools/ab.sh](tools/ab.sh). Each launch waits for the phone to reach the "Nominal" thermal state, then runs 3 warm-up and 10 measured iterations per case.
- **Normalization:** [tools/abnorm.py](tools/abnorm.py) divides each Realm mean by the matching sqlite-net-pcl mean of the same launch, then compares A and B on the median of those ratios.
- **Rounds:** each launch ran `EnumerateAllComparison`, `QueryFilterOrderComparison`, `ReadByKeyComparison` and `RelationComparison`, for 3 rounds. In launch B-3 the device connection dropped while `ReadByKeyComparison` was running, so B-3 has no Find or relation results. One more A/B pair of those two classes (`rerun-A-4`, `rerun-B-4`) replaces the missing results. For Find and relation, A therefore has 4 launches and B has 3. The copied `ab.sh` now reports a dropped connection as a failed run; the original did not.

## Results, B relative to A (below 1.00 = faster with property numbers)

| Operation | Rows | A | B | raw B/A | normalized B/A |
|---|---|---|---|---|---|
| Load all rows (`ToList`, no reads) | 1,000 | 1.06 ms | 1.06 ms | 1.00 | 0.98 |
| | 10,000 | 11.05 ms | 11.07 ms | 1.00 | 0.97 |
| Load all rows and read every column | 1,000 | 2.39 ms | 2.31 ms | 0.97 | **0.94** |
| | 10,000 | 26.2 ms | 25.2 ms | 0.96 | **0.94** |
| Find by key and read every column | 1,000 | 2.79 µs | 2.71 µs | 0.97 | **0.96** |
| | 10,000 | 3.02 µs | 2.86 µs | 0.95 | **0.95** |
| Filter, order, `ToList` | 1,000 | 0.430 ms | 0.415 ms | 0.96 | **0.94** |
| | 10,000 | 4.48 ms | 4.27 ms | 0.95 | **0.93** |
| Where + link access (relation) | 1,000 | 0.479 ms | 0.463 ms | 0.97 | **0.97** |
| | 10,000 | 4.92 ms | 4.72 ms | 0.96 | **0.96** |

A and B are medians over the launches. Run `python3 tools/abnorm.py raw/reads` to reproduce the table.

- **Reads are 3 to 7% faster** (raw 3 to 5%) in every read case, at both 1,000 and 10,000 rows. No class went the other way, so no extra rounds were run.
- **Load without reads is unchanged** (raw 1.00). It reads no property, so this change cannot affect it. Its normalized 0.97 to 0.98 shows how far the sqlite-net reference drifted between launches: the sqlite-net rows ran up to 4% slower in the B launches. Treat normalized differences of about 3% or less as noise.
- **Allocations** are the same in A and B for every case, within a few hundred bytes. For example, load + read of 10,000 rows allocates 4,963,376 B in both, and Find allocates 488 B in both. The per-number array is allocated once per class and Realm schema, not per object.

## Files

| Folder | What it is |
|---|---|
| `raw/reads/read4-{A,B}-{1,2,3}` | The 3 alternating rounds, four classes per launch (B-3 has `EnumerateAllComparison` and `QueryFilterOrderComparison` only) |
| `raw/reads/rerun-{A,B}-4` | The extra pair of `ReadByKeyComparison` and `RelationComparison` |
| `tools/` | The A/B launcher and the normalized report |

Each launch folder holds the BenchmarkDotNet CSV and markdown, and the device state at the start and end of the launch (B-3 has no end state because its connection dropped).

## Caveats

- **iOS only.** Android was not measured. Windows cannot be built on this machine. The phone ran `net10.0-ios`; `net11.0-ios` is unverified.
- **Thermal state.** Every launch started at "Nominal" and every launch that finished ended at "Serious". A and B alternate, so both ran under the same conditions.
- **Few rounds.** 3 rounds, plus one extra pair for Find and relation. The gains are close to the run-to-run noise (see the load-only row), so the size of each gain is less certain than its direction. The direction is the same at 1,000 and 10,000 rows for every read case.
- **Writes were not measured.** Setters use the same lookup, but a single-row write's time is dominated by the commit's flush to flash, so the difference would be lost in that noise. Bulk insert was left out on purpose: `Realm.Add` already writes the primitive values in one native call, and the generated setters then return early, so the change only saves about 6 dictionary lookups per row (an estimated 1 to 2 ms of the roughly 43 ms for 10,000 rows, close to the run-to-run noise).
