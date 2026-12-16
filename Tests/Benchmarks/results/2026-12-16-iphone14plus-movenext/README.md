# Enumerator without native calls per row: A/B on an iPhone 14 Plus

Measured on 2026-12-16 on the same iPhone 14 Plus as the [indexer run](../2026-12-15-iphone14plus-indexer/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is the managed code before this change (commit `5029c6e1`).
- **B** reads the snapshot's size once per enumeration.

Both use the same native library. The two copies of `realm-wrappers` are byte-identical once the code signature is removed, and the main executables are 59.11 MB (A) and 59.12 MB (B).

## What the change does

Enumerating results, or a list or set of objects, walks a snapshot. Each `MoveNext` used to read the collection's `Count`, which made two native calls per row: `results_is_valid` (the `IsValid` check inside `Count`) and `results_count`. A snapshot of objects never changes size: core does not update it (`UpdatePolicy::Never`), and rows deleted later stay in it as null entries. Its validity depends only on its table accessor, which stays valid while the Realm is open. So the enumerator now reads the size once, on the first `MoveNext` (with the same validity check as before), and every later `MoveNext` only checks, in managed code, that the snapshot's handle and its Realm are not closed. A Realm disposed in the middle of a loop still ends it.

Collections that are not snapshotted (lists, sets and dictionaries of primitives, and frozen collections) still read their size on every `MoveNext`.

## Method

The same as the earlier runs: [ab.sh](../2026-12-14-iphone14plus-read-cache/tools/ab.sh) alternates A and B launches, each waiting for a "Nominal" thermal state first. [abnorm.py](../2026-12-14-iphone14plus-read-cache/tools/abnorm.py) divides each Realm mean by the sqlite-net-pcl mean of the same category in the same launch, then compares A and B on the median of those ratios. All three classes ran in each launch. `ToList` goes through the enumerator (`List<T>` copies through `RealmCollectionBase.CopyTo`, which uses `foreach`), so every benchmark here takes the changed path.

3 rounds were planned. The third B launch never ran: the phone was still at "Serious" after A-3, and while it waited to cool down the connection to the device dropped (`CoreDeviceError 3`). One more A/B pair was run later (launches 4) to replace it. So A has 4 launches and B 3, all used.

## Results, B relative to A (below 1.00 = faster with the change)

| Operation | Rows | A | B | raw B/A | normalized B/A |
|---|---|---|---|---|---|
| Load all rows (`ToList`, no reads) | 1,000 | 0.972 ms | 0.941 ms | 0.97 | **0.94** |
| | 10,000 | 10.22 ms | 9.12 ms | 0.89 | **0.89** |
| `ToList`, then read every column | 1,000 | 2.11 ms | 2.08 ms | 0.98 | **0.94** |
| | 10,000 | 22.3 ms | 21.9 ms | 0.98 | **0.96** |
| Filter, order, `ToList`, then read | 1,000 | 0.391 ms | 0.378 ms | 0.97 | **0.97** |
| | 10,000 | 4.07 ms | 3.86 ms | 0.95 | **0.93** |
| Where + link access, `foreach` + reads | 1,000 | 0.418 ms | 0.411 ms | 0.98 | **0.97** |
| | 10,000 | 4.48 ms | 4.32 ms | 0.96 | **0.95** |

- **Every enumeration is faster.** Loading without reads gains the most (11% at 10,000 rows), because the two calls saved per row are a large share of what a load costs: 1.1 ms over 10,000 rows, about 110 ns per row.
- Where rows are also read, the same saving is a smaller share: 2 to 7% faster.
- **Allocations** are the same: within 1.6 KB of A per benchmark, whatever the number of rows (B allocates 16 B more for the enumerator's two new fields, and the load case allocates slightly less).

## Files

| Folder | What it is |
|---|---|
| `raw/enumerate-query-relation/` | `EnumerateAllComparison`, `QueryFilterOrderComparison` and `RelationComparison`, A launches 1 to 4, B launches 1, 2 and 4 |

Each launch folder holds the BenchmarkDotNet CSV and markdown, and the device state at the start and end of the launch. `python3 ../2026-12-14-iphone14plus-read-cache/tools/abnorm.py raw/enumerate-query-relation` reproduces the ratios above.

## Caveats

- **iOS only.** Android was not measured.
- **Thermal state.** Launches started at "Nominal", except A-3, which started at "Fair" (the wait for "Nominal" gives up after 10 minutes), and ended at "Serious" or "Fair". The A and B launches alternate.
- **Unequal rounds.** 4 A launches against 3 B. The medians are robust to that, but the replacement pair ran several hours after the others.
