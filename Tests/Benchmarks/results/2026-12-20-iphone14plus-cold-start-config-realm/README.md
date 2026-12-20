# Cold start, third round: configuration, managed `Realm`, rest of the native open

Measured on 2026-12-20 on the same iPhone 14 Plus as [the second round](../2026-12-20-iphone14plus-cold-start-init/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios`, starting from commit `d4156ea2`. Same method: one `--cold-start prepare`, then 6 fresh launches of `--cold-start realm-split` ([ColdStart.cs](../../PerformanceTests/Comparison/ColdStart.cs)); the total is the sum of the wall-time steps. Every measured app was a clean build. The three steps the second round had not looked into were split with temporary timers (managed `Stopwatch` timestamps, and `clock_gettime_nsec_np` inside core read through a temporary export); a change was kept if the section it changes got faster in every launch and the median total did not go up.

## Result

Medians of 6 launches, ms. "Before" is the second round's final build ([6-final-realm-split.jsonl](../2026-12-20-iphone14plus-cold-start-init/raw/6-final-realm-split.jsonl)), "after" is [raw/2-final-realm-split.jsonl](raw/2-final-realm-split.jsonl).

| Step | What it is | Before | After |
|---|---|---|---|
| `o_config` | `RealmConfiguration` + schema from `Type[]` | 1.25 | **0.85** |
| `o_init` | native library, callbacks | 0.55 | 0.55 |
| `o_native_config` | schema and config converted for native | 0.47 | 0.48 |
| `o_native_open` | `shared_realm_open` (core) | 2.30 | **1.99** |
| `o_realm` | managed `Realm` | 1.17 | **0.67** |
| `first_find` | `Find` + reading the object | 0.71 | **0.57** |
| `q_all` + `q_expr` | `All<T>()`, the caller's expression tree | 2.35 | 1.97 |
| `t_partial_eval` … `t_results` | translation (`t_make_visitor` 0.13 → 0.05) | 2.12 | 2.00 |
| `query_run` … `query_read` | run, materialize, read about 1,435 rows | 3.99 | 4.03 |
| **Total** | | **14.96** | **13.33** |

Totals per launch: before 14.4, 14.7, 14.8, 15.1, 17.5, 24.1; after 12.9, 13.2, 13.3, 13.4, 13.5, 13.6.

```
          open (with config)                                   find   build+translate+run+read
before  |cfg 1.3|0.6|0.5|open 2.3|realm 1.2|                    0.7 | 8.5 |  = 15.0
after   |cfg 0.9|0.6|0.5|open 2.0|0.7|                          0.6 | 8.0 |  = 13.3
```

`q_expr` (the caller's `System.Linq.Expressions` code, no Realm code in it) went from 1.96 to 1.62 with the metadata change and stayed there; the expression code does not use the removed instantiations directly, so this is most likely Mono's one-time setup for value-type generics now happening in fewer places, but it was not split further.

### Against sqlite-net, same build

6 launches of each mode on the final build ([raw/2-final-realm.jsonl](raw/2-final-realm.jsonl), [raw/2-final-sqlite-net.jsonl](raw/2-final-sqlite-net.jsonl)); in these modes the configuration is built before the clock starts. Both read the same 1,435 rows.

| Step, ms | Plugin.Maui.Realm | sqlite-net-pcl |
|---|---|---|
| open | **3.12** | 6.39 |
| first lookup by primary key | **0.54** | 3.80 |
| first filtered, sorted query, rows read | 7.98 | **6.09** |
| **Total** | **11.61** (launches 11.3 to 12.2) | 16.27 (15.2 to 18.2) |

The second round's `realm` mode was 14.19 ms. On 2026-12-13 ([results](../2026-12-13-iphone14plus/README.md)) Realm took 34.1 ms and sqlite-net 15.7 ms. Realm's first query is still slower than sqlite-net's: building the expression tree (1.95 ms, the caller's LINQ), translating it (1.64) and materializing and reading the rows (4.06).

## What changed

| # | Change | Measured on | Why it was slow |
|---|---|---|---|
| 1 | `RealmMetadata` finds a table's metadata in an array indexed by the table's index (the low 16 bits of core's table key, full key compared) instead of a `Dictionary<TableKey, Metadata>`, and is filled by a loop instead of LINQ `Select` | metadata of all models 1.05 → 0.28; `o_realm` 1.51 → 0.71 (with timers) | A dictionary keyed by a struct is a generic instantiation over a value type, which Mono sets up the first time a process uses it. |
| 2 | `Metadata` keeps one `Dictionary<string, NumberedProperty>` (a class value), built when the Realm opens, instead of `Dictionary<string, IntPtr>` wrapped in a `ReadOnlyDictionary<string, IntPtr>`; `PropertyIndices` is gone | first model 0.25 → 0.10; `first_find` 0.67 → 0.52 (the read table it built on first read now exists) | Two more value-type instantiations. |
| 3 | The schema builders keep their elements in an array (linear lookup by name) instead of a `Dictionary<string, T>`; `ObjectSchema` keeps its properties by name in a `Dictionary<string, PropertyEntry>` (a class wrapping the `Property` struct) instead of `ReadOnlyDictionary<string, Property>` | first model's generated schema 0.46 → 0.26 (`Add` 0.11 → 0.03, `Build` 0.16 → 0.08); `o_config` 1.23 → 1.00 | `Property` is a struct, so every generated model schema went through `Dictionary<string, Property>` and `ReadOnlyDictionary<string, Property>`. |
| 4 | Core: an existing FIFO is opened directly (`open` with `O_NONBLOCK`, then `fstat`) and only created when that fails, for the two interprocess condition variables and the notifier | 0.16 → 0.08, 0.13 → 0.06 and 0.15 → 0.08 (all CPU); `o_native_open` 2.16 → 2.01 | Each open of a Realm did `mkfifo` (failing with `EEXIST`), `stat`, `open` and `fcntl` for each of the three FIFOs. |
| 5 | `WovenAttribute.CreateHelper` reads the attribute with `Attribute.GetCustomAttribute(type, typeof(WovenAttribute), inherit: false)` | the lookup 0.22 → 0.08; `o_config` 1.00 → 0.84; total 13.60 without it, 13.32 with it ([x-without-attribute-change-realm-split.jsonl](raw/x-without-attribute-change-realm-split.jsonl), [1-with-attribute-realm-split.jsonl](raw/1-with-attribute-realm-split.jsonl)) | `GetCustomAttribute<T>` also searches the base types. The generator puts the attribute on every class it implements, so a model class without one is not a generated model. |
| 6 | The visitor's sort clauses are a `List<SortClause>` (a class) instead of a `List<(IntPtr[], bool)>` | `AddSort` 0.27 → 0.08; `t_visit` 1.25 → 1.10; `t_make_visitor` 0.12 → 0.05 | See below. |

### A cost that moved: the first sorted query

After change 3, `t_visit` (translating the query) went from about 1.0 to 1.25 ms in every launch, while `o_config` went down by about as much: the schema's dictionaries over `Property` had been the first value-type instantiations of the process, and the one-time setup moved to the next one, in the visitor. Timers in the visitor ([probe-5-visitor-split.jsonl](raw/probe-5-visitor-split.jsonl)) found it in `AddSort`, 0.27 ms, of which the native call and the chain took 0.04: the rest was the `List<(IntPtr[] Chain, bool Ascending)>` of sort clauses. With a class instead, `AddSort` took 0.08 ([probe-6-sort-clause.jsonl](raw/probe-6-sort-clause.jsonl)) and `t_visit` came back to the second round's value.

### The rest of the native open

The second round timed everything in `shared_realm_open` after `attach_file` and the backup check as one block (0.70 ms). Split ([probe-1-metadata-and-native-split.jsonl](raw/probe-1-metadata-and-native-split.jsonl), `x_n*` keys; wall time and this thread's CPU were the same in every part, so nothing waited):

| Part | Before | After change 4 |
|---|---|---|
| top array validation, version and history checks, versioning | 0.05 | 0.05 |
| condition variable `new_commit` (FIFO) | 0.16 | 0.08 |
| condition variable `pick_writer` (FIFO) | 0.13 | 0.06 |
| `RealmCoordinator::init_external_helpers`: notifier (FIFO, `kqueue`, pipe, thread) | 0.15 | 0.08 |
| `Realm::make_shared_realm`: first read transaction, schema read from the file | 0.20 | 0.19 |
| `update_schema` (schema check against the file) | 0.03 | 0.03 |
| wrapper: GUID check, `new_realm` | 0.03 | 0.03 |

## Looked at, not changed

| What | Finding |
|---|---|
| `Realm::make_shared_realm` (0.19 ms, all CPU) | Reads the schema from the file in a read transaction the first time a path is opened. Real work, done once per process per file. |
| What is left in `o_config` (0.85 ms) | The first model's generated static schema (0.26, the rest of Mono's first use of `ObjectSchema.Builder` and `Property`; the next models take 0.01 each), creating the helpers (0.11, attribute and `Activator.CreateInstance`), the schema builder over the types (about 0.2) and the configuration itself (0.06, including the benchmark's own `new Random` for its encryption key). |
| What is left in `o_realm` (0.67 ms) | The managed state (`State`, its `GCHandle` and two P/Invokes, 0.11), the field initializers (0.11, mostly the per-thread read cache) and the metadata (0.25). |
| `ToInt64` in the first comparison | Takes 0.09 or about 0.4 ms from launch to launch, with and without these changes, all CPU: the same kind of launch-to-launch variation as `t_partial_eval` in the second round. |
| First lookups in the visitor (`TryFindProperty`, `TryGetPropertyIndex`, `GetPropertyIndexForQuery`) | 0.01 ms or less on first call ([probe-4-visitor-lookups.jsonl](raw/probe-4-visitor-lookups.jsonl)). |

## Caveats

- Removing a value-type instantiation can move its one-time setup to the next one in the process instead of removing it (see above). Totals were compared after every change for that reason, and the visitor was split when one step went up.
- The FIFO change applies to Android too (its condition variables use the same emulation), but the Android library has not been rebuilt with it and nothing here was measured on Android.
- `Benchmarks.Maui` enables the Mono interpreter (see the first round).
- `raw/` has one JSON line per launch. `probe-*.jsonl` come from builds with temporary timers (`x_*` keys, not part of the totals; `x_alloc_kb_*` are this thread's allocations per step, `x_n*` the native parts); the timers are not committed. `x-*.jsonl` is the build without change 5.
