# Per-thread read cache: A/B on an iPhone 14 Plus

Measured on 2026-12-14 on the same iPhone 14 Plus as the [2026-12-13 run](../2026-12-13-iphone14plus/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is the managed code before the read cache (commit `b1007770`).
- **B** adds the read cache (`Realm/Realm/Handles/ObjectReadCache.cs`).

Both use the same native library, which already has the core patch and the `object_get_values` export. The core patch only regroups three counters and A never calls the new export, so the difference between A and B is the cache alone.

## What the cache does

Reading a property of a live object used to be one native call per property. Now, the second read of a property of the same object loads all of its primitive, string and `RealmValue` properties in one native call into a small cache. That cache belongs to the thread and holds the last two objects read. Later reads come from that cache until core's versioning counters for the object's table change:

- any write to the table's rows,
- an advance or rollback of the Realm,
- closing the Realm.

The first read of an object still goes straight to native, so code that reads one property per object pays nothing extra. The cache's buffers are reused, so it allocates nothing beyond the strings, which are allocated without the cache too.

## Method

- **Alternating launches:** A and B launched alternately (A, B, A, B, ...), with [tools/ab.sh](tools/ab.sh). Each launch waits for the phone to reach a "Nominal" thermal state first, then runs 3 warm-up and 10 measured iterations per case.
- **Normalization:** each Realm mean is divided by the mean of the matching sqlite-net-pcl case in the *same launch*. This cancels drift between launches, such as heat or background activity. A and B are then compared on the median of those ratios ([tools/abnorm.py](tools/abnorm.py)). "raw" compares the median means directly.
- **Rounds:** 3 for every class except `ReadByKeyComparison`, which got 6 because its 3-round result was mixed.

## Results, B relative to A (below 1.00 = faster with the cache)

| Operation | Rows | A | B | raw B/A | normalized B/A | Rounds |
|---|---|---|---|---|---|---|
| Load all rows (`ToList`, no reads) | 1,000 | 1.08 ms | 1.07 ms | 0.99 | 0.97 | 3 |
| | 10,000 | 11.2 ms | 11.3 ms | 1.00 | 0.99 | 3 |
| Load all rows and read every column | 1,000 | 2.57 ms | 2.43 ms | 0.95 | **0.93** | 3 |
| | 10,000 | 28.3 ms | 26.3 ms | 0.93 | **0.95** | 3 |
| Find by key and read every column | 1,000 | 2.48 µs | 2.30 µs | 0.93 | **0.92** | 6 |
| | 10,000 | 2.68 µs | 2.51 µs | 0.94 | **0.95** | 6 |
| Filter, order, `ToList` | 1,000 | 0.363 ms | 0.334 ms | 0.92 | **0.93** | 3 |
| | 10,000 | 4.11 ms | 3.83 ms | 0.93 | **0.96** | 3 |
| Where + link access (relation) | 1,000 | 0.508 ms | 0.483 ms | 0.95 | **0.95** | 3 |
| | 10,000 | 5.06 ms | 4.90 ms | 0.97 | **0.97** | 3 |
| Find + set one property (update) | 1,000 | 2.48 ms | 2.45 ms | 0.99 | 1.08 | 3 |
| | 10,000 | 2.78 ms | 3.06 ms | 1.10 | 1.03 | 3 |
| Set one property of a held object | 1,000 | 2.56 ms | 2.44 ms | 0.95 | 1.02 | 3 |
| | 10,000 | 2.13 ms | 2.25 ms | 1.05 | 0.94 | 3 |

- **Allocations** are the same in A and B for every case, within a few bytes. For example, load + read of 10,000 rows allocates 4,963,376 B in both.
- **Reads are 3 to 8% faster.** That covers load + read, Find, filter/order and relation.
- **Load without reads is unchanged.**
- **Update rows:** the ratios fall on both sides of 1.00 (0.94 to 1.10). The cache cannot affect these cases: setters do not use it, and it is skipped inside write transactions. Their time is mostly the commit's flush to flash, which the [2026-12-13 run](../2026-12-13-iphone14plus/README.md) already found varies by up to 13% between runs.

## A design that was dropped

A first version gave every object its own cache, filled on the first read. It was slower: load + read of 10,000 rows went from 27.5 to 29.6 ms (normalized 1.06 after 2 rounds). Allocations went from 5.0 to 7.4 MB, because each object carried its own cache array, and every object handle grew by 24 bytes even without reads. Its raw results are in `raw/dropped-per-object-cache-enumerate/`.

## Files

| Folder | What it is |
|---|---|
| `raw/enumerate/` | `EnumerateAllComparison`, 3 rounds |
| `raw/find/` | `ReadByKeyComparison`, 6 rounds |
| `raw/query-read-relation-update/` | `QueryFilterOrderComparison`, `ReadByKeyComparison`, `RelationComparison` and `UpdateComparison`, 3 rounds, all in each launch |
| `raw/dropped-per-object-cache-enumerate/` | The dropped first design, `EnumerateAllComparison`, 2 rounds |
| `tools/` | The A/B launcher and the normalized report |

Each launch folder holds the BenchmarkDotNet CSV and markdown, and the device state at the start and end of the launch. Running `python3 tools/abnorm.py raw/<folder>` reproduces the ratios above.

## Caveats

- **iOS only.** Android was not measured. Windows cannot be built on this machine.
- **Thermal state.** Every launch started at "Nominal". Most ended at "Fair" or "Serious": 10 of the 12 query/relation/update and enumerate launches ended at "Serious", and 11 of the 12 Find launches at "Fair". The A and B launches alternate, so both sides ran under the same conditions.
- **Few rounds.** These are 3 or 6 rounds per class. Effects of a few percent sit close to the run-to-run noise, so the size of each gain is less certain than its direction. The direction is the same at 1,000 and 10,000 rows for every read case.
- **What the benchmarks read.** Each one reads the properties it touches once. Code that reads the same property several times, as data binding does, hits the cache more often than these benchmarks do.
