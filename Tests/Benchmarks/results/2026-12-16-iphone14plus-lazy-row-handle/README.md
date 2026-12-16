# Rows of results without a native object: A/B on an iPhone 14 Plus

Measured on 2026-12-16 on the same iPhone 14 Plus as the [enumerator run](../2026-12-16-iphone14plus-movenext/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is `main` before the change (commit `418af2a4`), with its own native library.
- **B** is the change: managed code and native library.

The native library differs between A and B because the change adds native exports and changes one (`results_get_object_values`), so each side runs with the library it was built for.

## What changed

Every row that results hand out (enumeration, `ToList`, the list indexer that a `CollectionView` uses) used to get a native `realm::Object` (a heap object holding a reference to the Realm) and a managed `ObjectHandle` that owned it. When the row was collected, its handle's finalizer queued it on the Realm's unbind list, and a later native call destroyed the `Object`.

Now a row's handle holds only the row's table key and object key, and its finalizer is suppressed. Reads go to native by those keys (`shared_realm_get_value_by_key`, and `shared_realm_get_values_by_key` to fill the read cache), so a row that is only loaded or read never gets a native `Object`. Anything else (writes, collections, notifications, thread-safe references, `Remove`) creates it first (`shared_realm_get_object_by_key`) and registers the finalizer again. A row deleted before that behaves as before: `IsValid` is false and every access throws `RealmInvalidObjectException`. The hash code is computed from the keys with the native formula, so both kinds of handle of a row hash alike.

The first version created the native `Object` on the first read instead of reading by key. In its first A/B pair, loads were 54 to 64% faster, but reading rows after `ToList` was 14% slower, and a link access 7% slower: creating the object late (a native call, a lock and re-registering the finalizer) cost more than creating it with the row. The by-key reads replaced that before the 3 rounds below. Case 6 of the breakdown measures the same thing: creating every row's native object afterwards costs about 1,070 ns per row, against 630 ns when the row was materialized with it.

## Where a row's time went

`RowCostBreakdown` (in `PerformanceTests/Comparison`) times each layer of materializing 10,000 rows of a snapshot. Before, from `raw/breakdown-before`:

| Layer | Per row |
|---|---|
| One native call with no row (`Count`), the floor | 67 ns |
| Row handle (native `Object` + `SafeHandle`), disposed at once | 474 ns |
| The same, kept and left to the finalizer | 627 ns |
| Plus the managed object (`MakeObject`) | 960 ns |
| `ToList()` | 1,034 ns |

After, from `raw/final-B`:

| Layer | Per row |
|---|---|
| One native call with no row (`Count`) | 71 ns |
| Row handle (keys only), disposed at once | 250 ns |
| The same, kept | 275 ns |
| Plus the managed object | 425 ns |
| `ToList()` | 470 ns |

An empty `SafeHandle` whose finalizer still runs costs about 330 ns per row on this phone, 140 ns with its finalizer suppressed, and a plain object 70 ns (measured once during the work, not kept). The handle stays a `SafeHandle` with its finalizer suppressed: a plain object would save about another 70 ns per row, but would mean reworking the handle hierarchy (`NotifiableObjectHandleBase`, `IThreadConfinedHandle`) and its 100 or so uses.

## Method

The same as the earlier runs: [ab.sh](../2026-12-14-iphone14plus-property-numbers/tools/ab.sh) alternates A and B launches, each waiting for a "Nominal" thermal state first, and [abnorm.py](../2026-12-14-iphone14plus-read-cache/tools/abnorm.py) divides each Realm mean by the sqlite-net-pcl mean of the same category in the same launch, then compares A and B on the median of those ratios. Each launch ran `EnumerateAllComparison`, `IndexedReadComparison`, `QueryFilterOrderComparison` and `RelationComparison`, 3 rounds.

## Results, B relative to A (below 1.00 = faster with the change)

| Operation | Rows | A | B | raw B/A | normalized B/A |
|---|---|---|---|---|---|
| Load all rows (`ToList`, no reads) | 1,000 | 0.922 ms | 0.398 ms | 0.43 | **0.44** |
| | 10,000 | 9.17 ms | 4.24 ms | 0.46 | **0.47** |
| `ToList`, then read every column | 1,000 | 2.04 ms | 1.99 ms | 0.98 | **0.95** |
| | 10,000 | 22.5 ms | 21.5 ms | 0.95 | **0.93** |
| Filter, order, `ToList`, then read | 1,000 | 0.395 ms | 0.379 ms | 0.96 | **0.93** |
| | 10,000 | 4.03 ms | 3.79 ms | 0.94 | **0.94** |
| Where + link access, `foreach` + reads | 1,000 | 0.420 ms | 0.392 ms | 0.93 | **0.92** |
| | 10,000 | 4.39 ms | 4.08 ms | 0.93 | **0.91** |
| Indexer, no reads | 1,000 | 1.09 ms | 0.411 ms | 0.38 | **0.37** |
| | 10,000 | 11.0 ms | 4.17 ms | 0.38 | **0.38** |
| Indexer, read one column | 1,000 | 1.52 ms | 0.840 ms | 0.55 | **0.55** |
| | 10,000 | 15.3 ms | 8.48 ms | 0.56 | **0.54** |
| Indexer, read every column | 1,000 | 2.54 ms | 1.86 ms | 0.73 | **0.72** |
| | 10,000 | 25.6 ms | 18.7 ms | 0.73 | **0.72** |
| Indexer twice (iOS template lookup), read every column | 1,000 | 3.30 ms | 2.35 ms | 0.71 | **0.70** |
| | 10,000 | 33.9 ms | 23.7 ms | 0.70 | **0.69** |

A and B are medians over the 3 launches. `python3 ../2026-12-14-iphone14plus-read-cache/tools/abnorm.py raw/reads` reproduces the table.

- **Loading rows is 2.1 to 2.7 times faster**: `ToList` of 10,000 rows went from 9.2 to 4.2 ms, and indexer lookups without reads from 11.0 to 4.2 ms. Loading 10,000 rows now takes a sixth of sqlite-net-pcl's `Table.ToList()` (27 ms), down from a third.
- **The indexer gains the most where rows are read** (28 to 46% faster): each lookup used to create and later destroy a native object, even when the row's values came from the read cache.
- **Reading after `ToList` or in a `foreach`** is 5 to 9% faster: the per-row native object was a smaller share of those.
- **Allocations** grow by 16 bytes per row: the handle's table key, object key and state. For example, `ToList` of 10,000 rows allocates 1,764,248 B against 1,602,166 B. The 3 rounds ran with a first cut of the handle that used 24 bytes; `raw/final-B` is the final handle (one launch of `EnumerateAllComparison` and the breakdown), at the same speed.

## Files

| Folder | What it is |
|---|---|
| `raw/reads/lazy-{A,B}-{1,2,3}` | The 3 alternating rounds, four classes per launch |
| `raw/final-B` | One launch of the final B: `EnumerateAllComparison` and `RowCostBreakdown` |
| `raw/breakdown-before` | `RowCostBreakdown` before the change (its case 6 did not exist yet) |

Each launch folder holds the BenchmarkDotNet CSV and markdown, and the device state at the start and end of the launch.

## Caveats

- **iOS only.** The Samsung S23 was not connected, so Android was neither tested nor measured. The Android arm64 library is built with the change; the x86_64 one is not, and lacks the new exports.
- **Thermal state.** Every launch started at "Nominal" and ended at "Serious". A and B alternate.
- **Find by primary key** (`Realm.Find`) still creates the native object with the row, so `ReadByKeyComparison` was not run. It could use the same handle.
- **Lists and sets of objects** still create a native object per element.
