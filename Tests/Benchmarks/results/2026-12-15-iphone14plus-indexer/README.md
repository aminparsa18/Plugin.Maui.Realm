# Read cache filled by the list indexer: A/B on an iPhone 14 Plus

Measured on 2026-12-15 on the same iPhone 14 Plus as the [materialize run](../2026-12-15-iphone14plus-materialize/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is the managed code before this change (commit `5dc3f839`), with the new benchmark class added.
- **B** fills the read cache from the list indexer.

Both use the same native library. The two copies of `realm-wrappers` are byte-identical once the code signature is removed, and the main executables are 59.09 MB (A) and 59.11 MB (B).

## How a CollectionView reads its items

Read from MAUI's source (`dotnet/maui`, `src/Controls/src/Core/Handlers/Items*`):

- On both platforms `ObservableItemsSource.ElementAt` uses `IList.this[int]` when the `ItemsSource` is an `IList`, so a bound `RealmResults` is read only through its indexer, never through its enumerator.
- **iOS** uses the `Items2` handler (`CollectionViewHandler2`) by default. `ItemsViewController2.GetCell` looks each index up **twice**: once in `DetermineCellReuseId` to pick the template (the object is not read, unless a `DataTemplateSelector` reads it), then again for `TemplatedCell2.Bind`, whose object the bindings read. Each lookup makes a new object.
- **Android** looks each index up once, in `ItemsViewAdapter.OnBindViewHolder`. With a `DataTemplateSelector`, `GetItemViewType` looks it up first, which gives the same doubled pattern as iOS. RecyclerView binds in increasing order when scrolling down and decreasing order when scrolling up, and prefetches one item ahead in the scroll direction.

So "the previous row" is not a usable signal on iOS: the lookup before the bound one is the template lookup of the same row, which is never read.

## What the change does

`RealmResults.GetValueAtIndex` keeps the last two handles it returned and the last index. It materializes a row together with its values (`results_get_object_values`, as the enumerator does) when either of those two objects was read at least twice through the cache, and, once a lookup has repeated the previous index (template lookup, then bound lookup), only on such repeated lookups. On Android that gives one native call per bound row instead of three. On iOS the template lookup stays a plain lookup, and the bound lookup gets the row and its values in one call. The per-lookup check reads no thread-static: it asks the Realm's own cache (`OwnerReadCache`) and confirms with `ObjectReadCache.For` only before a fill.

## Method

The same as the earlier runs: [ab.sh](../2026-12-14-iphone14plus-read-cache/tools/ab.sh) alternates A and B launches, each waiting for a "Nominal" thermal state first. [abnorm.py](../2026-12-14-iphone14plus-read-cache/tools/abnorm.py) divides each Realm mean by the sqlite-net-pcl mean of the same category in the same launch, then compares A and B on the median of those ratios. 3 rounds.

The new benchmark is `IndexedReadComparison` (`Tests/Benchmarks/PerformanceTests/Comparison/IndexedReadComparison.cs`): every row of `All<RealmItem>().OrderByDescending(CreatedAt)`, read through the indexer of one live result kept across invocations, as a bound `ItemsSource` is. Four categories:

| Category | Per row |
|---|---|
| Bind (Android) | one lookup, read every column |
| Template + bind (iOS) | two lookups, read every column of the second |
| One property | one lookup, read one column |
| Lookup only | one lookup, no reads |

The sqlite-net-pcl counterpart loads the same rows with `ToList` and indexes the list. It is there as the normalization reference, not as a comparison: its time is almost all in the `ToList`.

## Results, B relative to A (below 1.00 = faster with the change)

| Category | Rows | A | B | raw B/A | normalized B/A |
|---|---|---|---|---|---|
| Template + bind (iOS) | 1,000 | 3.47 ms | 3.25 ms | 0.94 | **0.92** |
| | 10,000 | 35.1 ms | 32.8 ms | 0.94 | **0.92** |
| Bind (Android) | 1,000 | 2.07 ms | 2.05 ms | 0.99 | **0.98** |
| | 10,000 | 22.6 ms | 21.6 ms | 0.96 | **0.95** |
| One property | 1,000 | 1.44 ms | 1.50 ms | 1.04 | 1.04 |
| | 10,000 | 15.0 ms | 15.0 ms | 1.00 | 0.98 |
| Lookup only | 1,000 | 0.95 ms | 0.92 ms | 0.97 | 0.96 |
| | 10,000 | 9.53 ms | 9.51 ms | 1.00 | 0.98 |

- **iOS's pattern is about 7 to 8% faster** at both sizes, raw and normalized.
- **Android's pattern is 2 to 5% faster.**
- **Lookups without reads cost nothing extra**: B is 0 to 4% faster. The plain path now builds the object directly from the handle the native call returns, which skips `RealmValue.As<T>()`.
- **One property**: 1,000 rows came out 3.7% slower, but A's first launch (1.26 ms) is an outlier against A's other two (1.48 and 1.44 ms) and B's three (1.50, 1.47 and 1.50 ms). Without it the gap is about 2%, and at 10,000 rows it is 0 to 2% the other way. A single read per row never takes the new path, and its code is the same as in "Lookup only", so this is most likely noise. 3 rounds cannot rule out a 1 to 2% cost.
- **Allocations** are the same: equal or within 100 B per benchmark.
- Side A shows what a bound list costs: a bare lookup is about 0.95 µs per row, and iOS's extra template lookup adds about 1.4 µs per row to binding every column (3.47 against 2.07 ms for 1,000 rows).

## The first version

The first B (data in `raw/indexer-first-version`, same A app, same method) recovered the handle of the object a plain lookup returned through `(result as IRealmObjectBase)?.Accessor is ManagedAccessor`, which is an interface cast and an interface call in shared generic code under Mono AOT. That made **lookups without reads 5 to 10% slower** (normalized 1.05 at 1,000 rows, 1.10 at 10,000), against gains of 3 to 6% on the read paths. The version measured above takes the handle from the native value instead. Both versions passed the full device suite.

## Files

| Folder | What it is |
|---|---|
| `raw/indexer/` | `IndexedReadComparison`, the final change, 3 rounds |
| `raw/indexer-first-version/` | `IndexedReadComparison`, the first version, 3 rounds |

Each launch folder holds the BenchmarkDotNet CSV and markdown, and the device state at the start and end of the launch. `python3 ../2026-12-14-iphone14plus-read-cache/tools/abnorm.py raw/indexer` reproduces the ratios above.

## Caveats

- **iOS only.** Android was not measured. The Android pattern ("Bind") was measured on the iPhone.
- **The benchmark reproduces MAUI's lookup pattern, not a real CollectionView.** In an app, cell layout and bindings cost far more than the lookups, so the gain in a scrolling list is a small share of the frame time.
- **Thermal state.** Every launch started at "Nominal" and ended at "Serious", except one A launch per run that ended at "Fair". The A and B launches alternate.
- **Few rounds.** Effects of a few percent sit close to run-to-run noise.
