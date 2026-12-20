# Cold start, second round: native library load, first read, first sort

Measured on 2026-12-20 on the same iPhone 14 Plus as [the first round](../2026-12-20-iphone14plus-cold-start-open/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios`, starting from commit `00336e8c`. Same method: one `--cold-start prepare`, then fresh launches of `--cold-start realm-split` ([ColdStart.cs](../../PerformanceTests/Comparison/ColdStart.cs)); the total is the sum of the wall-time steps. A change was kept only if the median total of 5 or 6 launches went down, or, for a change too small to show in the total, if the section it changes got faster in every launch under temporary timers.

## Result

Medians of 6 launches, ms. "Before" is the last build of the first round (`4-final-with-schema-snapshot.jsonl` there).

| Step | What it is | Before | After |
|---|---|---|---|
| `o_config` | `RealmConfiguration` + schema from `Type[]` | 1.29 | 1.25 |
| `o_init` | native library, callbacks | 1.58 | **0.55** |
| `o_native_config` | schema and config converted for native | 0.47 | 0.47 |
| `o_native_open` | `shared_realm_open` (core) | 2.33 | 2.30 |
| `o_realm` | managed `Realm` | 1.38 | 1.17 |
| `first_find` | `Find` + reading the object | 1.23 | **0.71** |
| `q_all` + `q_expr` | `All<T>()`, the caller's expression tree | 2.32 | 2.35 |
| `t_partial_eval` … `t_results` | translation | 2.07 | 2.12 |
| `query_run` … `query_read` | run, materialize, read about 1,440 rows | 4.08 | 3.99 |
| **Total** | | **16.92** | **14.96** |

Totals per launch: before 16.1, 16.7, 16.8, 17.1, 18.3, 18.5; after 14.4, 14.7, 14.8, 15.1, 17.5, 24.1.

The plain `realm` mode (6 launches): open 4.74, first `Find` 0.68, first query 8.67, **total 14.19 ms** (was 15.14; launches 13.0 to 14.5).

```
          open (with config)                                   find   build+translate+run+read
before  |cfg 1.3|init 1.6|0.5|open 2.3|realm 1.4|               1.2 | 8.5 |  = 16.9
after   |cfg 1.3|0.6|0.5|open 2.3|realm 1.2|                    0.7 | 8.5 |  = 15.0
```

## What changed

| # | Change | Measured on | Why it was slow |
|---|---|---|---|
| 1 | iOS `DllImportResolver` loads the framework by its full path | `o_init` 1.42 → 0.55; total 16.32 → 15.75 | See below. |
| 2 | `ObjectSchema.FromType` shares the generated schema instead of copying it | `o_config` 1.27 → 1.17–1.19 (two sets); total 15.75 → 15.02 | `new Builder(type).Build()` built a second dictionary, `ReadOnlyDictionary` and array from the model's generated static schema. The new schema shares the generated one's (immutable) properties and adds the type and helper; the generated `RealmSchema` itself is not changed. |
| 3 | Core: a mutex file is only resized when it is empty | mutex files 0.220 → 0.195 ms (temporary timers, 6 launches each, ranges 0.21–0.23 and 0.19–0.21) | With `REALM_ROBUST_MUTEX_EMULATION` (Apple, Android) each of the three `.mx` files was `ftruncate`d to 1 byte on every open, a metadata write. Only a new file needs it (exFAT gives a file an id once it is not empty) and nothing truncates the files again, so an `fstat` decides. Too small for the totals to show (15.02 → 15.47 between sets, see Caveats). |
| 4 | `Metadata`'s read-property table holds `NumberedProperty` objects, not `(IntPtr, int)` tuples; the cached indices are an array, not a `List<IntPtr>` | first property read of a model 0.72 → 0.15 (every launch) | Mono sets up each generic instantiation over a value type the first time a process uses it: `Dictionary<string, (IntPtr Index, int Slot)>` and `List<IntPtr>` cost about 0.55 ms on the first read of any model's property, in `Find` or in the first row of a query. |
| 5 | `RealmResultsVisitor.TraverseSort` fills an array instead of a `List<IntPtr>` | `t_visit` 1.24 → 0.98; total 15.60 → 15.28 (after 4) | With 4 alone, the first use of `List<IntPtr>` moved to the first sorted query (`t_visit` up 0.15–0.2 ms in every launch). |

### The native library load (`o_init`)

The first round could not explain `o_init`'s 1.6 ms of CPU. Splitting it with timestamps in `NativeCommon.Initialize`:

| Part | ms |
|---|---|
| `SetDllImportResolver` | 0.05 |
| scheduler callbacks: the first P/Invoke, which runs the resolver | **1.17** |
| `install_callbacks` (11 delegates) | 0.17 |

Loading the framework with `NativeLibrary.Load` before `Initialize` took 1.23 ms and did not make the first P/Invoke any cheaper, so the time was not dyld (the app links the framework, so it is already loaded) but the resolver's call. Mono's DLL log (`MONO_LOG_LEVEL=debug MONO_LOG_MASK=dll`, [raw/mono-dll-log-before.txt](raw/mono-dll-log-before.txt)) shows that `NativeLibrary.Load("@rpath/realm-wrappers.framework/realm-wrappers", assembly, DllImportSearchPath.ApplicationDirectory)` first tries ten names that do not exist (`//@rpath/…`, `<app>/@rpath/…`, each with `lib` and `.dylib`, `.so`, `.bundle`), and dyld tries three locations for each, before the name loads. The resolver now calls `NativeLibrary.TryLoad` with `<app>/Frameworks/realm-wrappers.framework/realm-wrappers` and keeps the probing call as a fallback ([raw/mono-dll-log-after.txt](raw/mono-dll-log-after.txt): no failed attempts).

### The first lookup (`first_find`)

| Part | Before | After |
|---|---|---|
| metadata lookup | 0.08 | |
| native primary-key lookup | 0.10 | |
| `MakeObject` | 0.05 | |
| first property read | **0.85** (0.72 of it the read-property table) | 0.27 |
| the other five reads | 0.11 | |

## Looked at, not changed

| What | Finding |
|---|---|
| Backup check in `DB::open` (0.21 ms, all CPU) | Six `access()` calls for backups of old file formats, on every open. Skipping them would leave old backups undeleted; left as is by decision. |
| Rows of the first query: materialize 0.95, read 2.33 ms, one Gen 0 collection each | Allocations per step (`GC.GetAllocatedBytesForCurrentThread`, [raw/probe-allocations-per-step.jsonl](raw/probe-allocations-per-step.jsonl)): reading allocates 483,184 bytes, exactly the two strings each row reads (72 + 264 bytes for 24 and 120 characters, about 1,438 rows); materializing allocates about 194 bytes a row, the object, its accessor and its `ObjectHandle` plus the list growing. Nothing to remove without changing the object model. |
| `t_partial_eval` (0.42 or 0.8 ms) | Takes either about 0.42 or about 0.8 ms from launch to launch in every set, with and without the changes, all on this thread's CPU with no collection: most likely the thread running on an efficiency core. |

## Caveats

- Between sets of launches, a step can shift by up to 0.5 ms with no code change (`o_native_open` was 1.69 in one set and 2.26 in another on the same build), and the thread's CPU time shifts with it, so it looks like core placement or clock speed rather than waiting. Changes smaller than about 0.3 ms were judged with timers on the section they change, not on totals.
- One build crashed at startup in Mono (SIGABRT before the first P/Invoke) after an incremental build; the same code built clean ran fine. Every measured build here was a clean build of the iOS app.
- `Benchmarks.Maui` enables the Mono interpreter (see the first round). Nothing here was measured on Android; the Android library has not been rebuilt with the mutex-file patch.
- `raw/` has one JSON line per launch. `probe-*.jsonl` come from builds with temporary timers (`x_*` keys, not part of the totals); the timers are not committed.
