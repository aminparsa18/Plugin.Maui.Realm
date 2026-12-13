# Plugin.Maui.Realm vs SQLite on an iPhone 14 Plus, after the performance work

Measured on 2026-12-13 on the same physical iPhone 14 Plus as the [2026-12-12 run](../2026-12-12-iphone14plus/README.md) (iPhone14,8, iOS 26.7.1, 6 cores), plugged in, Release build, .NET 10.0.14 (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285, Microsoft.Data.Sqlite.Core 10.0.14 on the system SQLite (3.51.0). The Realm side is the code at commit `2952953a` (seven performance commits on top of 0.1.0). The method is the same as on 2026-12-12: one benchmark class per app launch, wait for a "Nominal" thermal state, 3 warm-up and 10 measured iterations, SQLite in WAL mode with `synchronous=FULL` and `fullfsync`.

| File | What it is |
|---|---|
| `comparison.png` | Realm vs sqlite-net-pcl vs Microsoft.Data.Sqlite per scenario, 1,000 and 10,000 rows |
| `fork-features.png` | LINQ Sum/Average/Min/Max, Take, DistinctBy, encrypted vs plain Realm, warm open |
| `raw/comparison/` | BenchmarkDotNet CSV and GitHub markdown per class, plus start/end device state of every launch |
| `raw/cold-start/cold-start.jsonl` | Fresh-process first-use measurements, 7 rounds, engines rotated per round |

## What changed, 10,000 rows, mean per operation

Realm column is the 2026-12-12 run, then this run. SQLite is the same library in both runs, so its numbers show the run-to-run noise (within 3% for reads and bulk writes, up to 13% for the rows dominated by commit latency).

| Operation | Realm 12-12 | Realm 12-13 | sqlite-net 12-13 |
|---|---|---|---|
| Insert 10,000 rows in one transaction | 72.4 ms | **43.5 ms** | 28.3 ms |
| Find by primary key | 5.3 µs | **2.7 µs** | 34.6 µs |
| Count rows matching a filter | 30.5 µs | **27.0 µs** | 684 µs |
| Filter, order, `ToList` | 4.74 ms | **4.04 ms** | 4.95 ms |
| Load all rows (not reading columns) | 15.6 ms | **11.2 ms** | 27.4 ms |
| Load all rows and read every column | 34.5 ms | **28.4 ms** | 31.1 ms |
| `Where + Sum` | 14.2 ms | **0.37 ms** | 0.81 ms |
| `Where + Average` | 11.6 ms | **0.33 ms** | 0.71 ms |
| `Min` / `Max` of a `DateTimeOffset` | 21.0 / 17.1 ms | **0.12 / 0.10 ms** | 0.73 / 0.66 ms |
| Where + link access (relation) | 5.13 ms | **4.38 ms** | 4.59 ms (JOIN) |
| Insert one row and commit | 2.92 ms | 3.54 ms | 1.33 ms |
| Change one field of one row (by key) | 3.40 ms | 3.71 ms | 1.07 ms |
| Delete one row (by key) | 3.72 ms | 3.71 ms | 1.55 ms |
| Delete about 10% of the rows (by filter) | 8.89 ms | 8.97 ms | 7.80 ms |
| `OrderByDescending + Take(20)` | 1.34 ms | 1.34 ms | 0.92 ms |
| `OrderBy + DistinctBy` | 2.98 ms | 2.99 ms | 2.19 ms |
| Warm open + Find + close | 0.86 ms | 0.85 ms | 1.01 ms |

Cold start in a fresh process (median of 7): Realm 34.1 ms (open 6.3, first find 0.48, first filtered query 27.2), encrypted 37.4 ms, sqlite-net-pcl 15.7 ms, Microsoft.Data.Sqlite 13.2 ms. On 2026-12-12 Realm was 34.4 ms, so this did not change.

The write rows that did not improve are the ones dominated by the commit's flush to flash. Single insert (2.9 to 3.5 ms) and update (3.4 to 3.7 ms) moved the other way, but the 1,000-row and 10,000-row runs of the very same single-insert operation differ by about 30% in this run (4.6 and 3.5 ms), so those differences are not larger than the noise. They are still 2 to 3.5 times slower than SQLite and were not touched by this work.

## What each change bought

Measured on the phone one change at a time, each against the build before it. The runs happened in the order listed and cover only the classes the change could affect (`-` is not measured in that step). The 12-13 baseline run measured bulk insert at 89.7 ms, against 72.4 ms for the same code on 12-12, which is the size of the variation between runs on this phone; this is why the table above compares with 12-12 and this one with the baseline of its own session.

| Build | Bulk insert | Load + read all columns | `Find` | Filter, order, `ToList` | `Where + Sum` |
|---|---|---|---|---|---|
| Baseline (code of 12-12, measured again) | 89.7 ms | 33.6 ms | 5.1 µs | 5.27 ms | 14.5 ms |
| + cached mapped names | 60.0 ms | 34.4 ms | 3.0 µs | 4.84 ms | - |
| + no per-object finalizer and `Lazy<int>` | 60.4 ms | 28.6 ms | 2.7 µs | 4.34 ms | - |
| + native aggregates, wrapper fixes (one primary-key lookup, no `Property` copy) | 46.6 ms | 27.2 ms | - | - | 0.37 ms |
| + create objects with their values in one call, core `FieldValues::reserve` | 42.7 ms | - | - | - | - |
| Full run (this folder) | 43.5 ms | 28.4 ms | 2.7 µs | 4.04 ms | 0.37 ms |

The full device test suite passes on this build: 5,250 tests, 0 failed, 11 skipped.

## Caveats

- **iOS only.** Nothing here was measured on Android yet.
- **Not like-for-like everywhere.** Realm objects are live and lazy, sqlite-net-pcl returns copies. A Realm relation is a link, SQLite's is a join. Memory columns are managed allocations only.
- **Thermal state.** The phone was "Nominal" at the start of every launch but ended some of them at "Fair" (8 times) or "Serious" (3 times), so the last cases of a class may have run warm. The step-by-step runs had the same behaviour.
- **Different runs, different days.** The step-by-step table mixes runs from one session. Differences of a few percent are noise; the SQLite rows show how large it can be.
- **Realm's aggregates over a path through links** (`Sum(o => o.TopDog.Age)`) are still computed object by object. Only properties of the queried type use the native aggregate.
- **`NaN` is skipped** by the native `Sum`, `Min`, `Max` and `Average` over `float` and `double` properties, where LINQ to Objects would return `NaN`.
- **SQLite's encrypted mode is not compared**, because it needs SQLCipher, a different native library.
- **Warm open** (the `OpenComparison` class) reopens in a process that already loaded the library. The cold-start numbers are the first-use ones.
