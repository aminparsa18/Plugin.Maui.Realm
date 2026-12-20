# Keys-only handles for links and Realm.Find: A/B on an iPhone 14 Plus

Measured on 2026-12-20 on the same iPhone 14 Plus as the [keys-only rows run](../2026-12-16-iphone14plus-lazy-row-handle/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT), BenchmarkDotNet 0.15.8, sqlite-net-pcl 1.11.285.

- **A** is `main` before the change (commit `36cc38f8`), with its own native library.
- **B** is the change: managed code and native library.

Both sides run the same benchmark code (`ListIndexedReadComparison` and the `RealmItemList` model were copied into A). The native library differs between A and B, so each side runs with the library it was built for; the code section of the library inside each app was checked against the build it came from.

## What changed

The [previous change](../2026-12-16-iphone14plus-lazy-row-handle/README.md) gave rows of results a handle that holds only the row's table key and object key, and reads by key. Every other object still came with a native `realm::Object`, created by native code and destroyed after the managed handle's finalizer ran:

```
                       before                                   after
list[i], set element,  native: new realm::Object(realm, obj)    native: { obj_key, table_key }
link property,         managed: ObjectHandle(ptr), finalizer    managed: ObjectHandle(table, key),
dictionary value,      later: native destroy                             finalizer suppressed
RealmValue link
Realm.Find             same as above                            native returns the key only
```

Now native hands every link to managed code as the row's keys (`to_capi(Obj)` fills `realm_link_t` with the object key instead of a new `Object`), and `shared_realm_get_object_for_primary_key` returns a key. These handles work like rows of results: reads go to native by key, and anything else (writes, collections, notifications, thread-safe references, `Remove`, passing the object as an argument) creates the native `Object` first. Links passed from managed code to native still carry the `Object` pointer, so the native side that consumes links did not change.

Embedded objects reached through a list, a dictionary or a link property also get keys-only handles now. Core allocates object keys from a sequence number that only grows, so the key of a deleted embedded object is not reused by a new one: a handle of a replaced element stays invalid (`LazyRowHandleTests.EmbeddedListElements_ReadWriteAndParent`).

## Method

The same as the earlier runs: [ab.sh](../2026-12-14-iphone14plus-property-numbers/tools/ab.sh) alternates A and B launches, each waiting for a "Nominal" thermal state first, and [abnorm.py](../2026-12-14-iphone14plus-read-cache/tools/abnorm.py) divides each Realm mean by the sqlite-net-pcl mean of the same category in the same launch, then compares A and B on the median of those ratios. Each launch ran `ReadByKeyComparison`, `IndexedReadComparison` and `ListIndexedReadComparison`, 3 rounds.

`ListIndexedReadComparison` is new: `IndexedReadComparison` with the `CollectionView` bound to a list property (`RealmItemList.Items`, every item newest first) instead of a query. sqlite-net-pcl keeps the list as a join table ordered by position and loads its rows into a `List`.

## Results, B relative to A (below 1.00 = faster with the change)

| Operation | Rows | A | B | raw B/A | normalized B/A |
|---|---|---|---|---|---|
| `Find` + read every column (per lookup) | 1,000 | 2.76 µs | 2.25 µs | 0.82 | **0.78** |
| | 10,000 | 2.94 µs | 2.40 µs | 0.82 | **0.79** |
| List indexer, no reads | 1,000 | 1.11 ms | 0.413 ms | 0.37 | **0.37** |
| | 10,000 | 11.2 ms | 4.23 ms | 0.38 | **0.37** |
| List indexer, read one column | 1,000 | 1.51 ms | 0.856 ms | 0.57 | **0.56** |
| | 10,000 | 15.2 ms | 8.54 ms | 0.56 | **0.55** |
| List indexer, read every column | 1,000 | 2.67 ms | 2.14 ms | 0.80 | **0.79** |
| | 10,000 | 26.7 ms | 21.6 ms | 0.81 | **0.79** |
| List indexer twice (iOS template lookup), read every column | 1,000 | 3.47 ms | 2.64 ms | 0.76 | **0.74** |
| | 10,000 | 34.7 ms | 26.8 ms | 0.77 | **0.75** |
| Results indexer, all four categories (control) | both | | | 0.98 to 1.03 | **0.97 to 1.01** |

A and B are medians over the 3 launches. `python3 ../2026-12-14-iphone14plus-read-cache/tools/abnorm.py raw/links` reproduces the table.

- **A `CollectionView` bound to a list property now costs what one bound to a query does.** Looking up 10,000 list elements took 11.2 ms before against 3.8 ms for the same rows through results; it now takes 4.2 ms. Reading every column of 10,000 list elements takes 21.6 ms, against 40.8 ms for sqlite-net-pcl's join query.
- **`Realm.Find` is 21% faster**, 2.25 µs per lookup and read against 39 µs for sqlite-net-pcl's `Find`.
- **The results indexer, which this change does not touch, stays within 3%**, so the gains are not a device-state difference between A and B.
- **Allocations do not change** (for example 1,641 KB for 10,000 list lookups on both sides): every handle already had the key fields, and a keys-only handle only skips the native object.

## Not measured

- Android: no device was connected, and the Android wrapper was not rebuilt with this change.
- Link properties, sets and dictionaries were not benchmarked separately; they take the same native path as list elements.

## Files

| Folder | Contents |
|---|---|
| `raw/links/` | BenchmarkDotNet reports and environment of each launch (`links-<A\|B>-<round>`) |
