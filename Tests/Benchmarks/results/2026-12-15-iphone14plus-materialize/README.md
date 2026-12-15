# Read cache filled at materialization: A/B on an iPhone 14 Plus

Measured on 2026-12-15 on the same iPhone 14 Plus as the [read cache run](../2026-12-14-iphone14plus-read-cache/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is the managed code before this change (commit `a2b76b50`).
- **B** adds filling the read cache while results are enumerated.

Both use the same native library, which has the new `results_get_object_values` export. A never calls it. The two copies of `realm-wrappers` are byte-identical once the code signature is removed.

## What the change does

Enumerating results used to cost three native calls per row for code that reads several properties of each row: one to materialize the row (`results_get_value`), one for the first read (`object_get_value`), and one for the second read, which fills the read cache (`object_get_values`). `results_get_object_values` returns the row and its cacheable values in one call, and the enumerator puts them in the cache, so the first read is already a hit.

Only rows that are being read should pay for loading their values, so the enumerator does this only when the previous row was read at least twice through the cache. A `ToList()` without reads never takes the new path. A loop that reads one property per row takes it for one row and then stops.

The cache keeps the last two objects. So this only helps code that reads rows **inside** the enumeration (`foreach`, LINQ to Objects over the results). With `ToList()` followed by reads, every row is materialized before the first read, and values loaded then would be replaced long before they are read. Two of the three benchmarks below are of that kind. They show that the change costs nothing there, not that it helps.

## Method

The same as the read cache run: [ab.sh](../2026-12-14-iphone14plus-read-cache/tools/ab.sh) alternates A and B launches, each waiting for a "Nominal" thermal state first. [abnorm.py](../2026-12-14-iphone14plus-read-cache/tools/abnorm.py) divides each Realm mean by the sqlite-net-pcl mean of the same launch, then compares A and B on the median of those ratios. 3 rounds, all three classes in each launch.

## Results, B relative to A (below 1.00 = faster with the change)

| Operation | Rows | A | B | raw B/A | normalized B/A | New path? |
|---|---|---|---|---|---|---|
| Where + link access (relation), `foreach` + reads | 1,000 | 0.445 ms | 0.429 ms | 0.96 | **0.96** | yes |
| | 10,000 | 4.71 ms | 4.56 ms | 0.97 | **0.97** | yes |
| Load all rows (`ToList`, no reads) | 1,000 | 1.07 ms | 1.04 ms | 0.97 | 0.97 | no |
| | 10,000 | 11.2 ms | 11.3 ms | 1.00 | 1.00 | no |
| `ToList`, then read every column | 1,000 | 2.27 ms | 2.31 ms | 1.02 | 1.02 | no |
| | 10,000 | 24.9 ms | 25.1 ms | 1.01 | 1.00 | no |
| Filter, order, `ToList`, then read | 1,000 | 0.410 ms | 0.416 ms | 1.02 | 1.02 | no |
| | 10,000 | 4.26 ms | 4.34 ms | 1.02 | 1.02 | no |

- **Reading during enumeration is about 3.5% faster**, at both sizes, raw and normalized.
- **Loading without reads is unchanged.**
- **Filter + order** came out 1.6 to 1.7% slower at both sizes although it never takes the new path. Its per-row work is the same as in the load case, which shows no cost over ten times as many rows, so this is most likely run-to-run noise. With 3 rounds a small real cost cannot be ruled out.
- **Allocations** are the same: B allocates 16 to 160 B more per benchmark (the enumerator's extra field and the thread's cache object), whatever the number of rows.

## A run that was discarded

A first A/B (3 rounds) showed load-only 1.5 to 2.5% slower and the relation case 1 to 2% faster. Its B build turned out to differ from A in more than the code: B's main executable was 59 MB against A's 9 MB, from a stale incremental build. Its data is not kept. One real cost did show up while looking into it: the enumerator read the thread-static cache on every row. It now reads it once, when the enumerator is created, and checks the full conditions only when it is about to load values.

## Files

| Folder | What it is |
|---|---|
| `raw/enumerate-query-relation/` | `EnumerateAllComparison`, `QueryFilterOrderComparison` and `RelationComparison`, 3 rounds, all in each launch |

Each launch folder holds the BenchmarkDotNet CSV and markdown, and the device state at the start and end of the launch. Running `python3 ../2026-12-14-iphone14plus-read-cache/tools/abnorm.py raw/enumerate-query-relation` reproduces the ratios above.

## Caveats

- **iOS only.** Android was not measured (no device connected).
- **Thermal state.** Every launch started at "Nominal" and ended at "Serious". The A and B launches alternate, so both sides ran under the same conditions.
- **Few rounds.** Effects of a few percent sit close to run-to-run noise.
- **MAUI binding does not take this path yet.** A `CollectionView` reads items through the list indexer, not the enumerator.
