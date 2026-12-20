# Cold start: open, first lookup and first query on an iPhone 14 Plus

Measured on 2026-12-20 on the same iPhone 14 Plus as the earlier runs (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios` (Mono AOT; this app also enables the interpreter for BenchmarkDotNet, see below), starting from commit `cec994d8`.

Each run is a fresh launch of `--headless --cold-start realm-split` ([ColdStart.cs](../../PerformanceTests/Comparison/ColdStart.cs)) after one `--cold-start prepare`: open a 2 MB file with 10,000 rows, `Find`, build, translate and run a filtered and sorted query, materialize and read all its rows. Every step reports wall time, this thread's CPU, the other threads' CPU, major page faults and collections. A change was kept only if the median total of 5 or 6 launches went down.

## Where the time goes, before and after

Medians of 6 launches, ms. `o_*` is `Realm.GetInstance` split into its parts; `o_config` (building the `RealmConfiguration` and its schema from the model types) is new in this mode and not part of `open_ms` in the `realm` mode.

| Step | What it is | Before | After |
|---|---|---|---|
| `o_config` | `RealmConfiguration` + schema from `Type[]` | 3.29 | **1.38** |
| `o_init` | native library, callbacks | 1.59 | 1.58 |
| `o_native_config` | schema and config converted for native | 2.52 | **0.47** |
| `o_native_open` | `shared_realm_open` (core) | 4.10 | **2.26** |
| `o_realm` | managed `Realm`: table keys, helpers, metadata | 1.29 | 1.27 |
| `first_find` | `Find` + read | 1.23 | 1.26 |
| `q_all` + `q_expr` | `All<T>()`, then the caller's expression tree | 2.20 | 2.35 (0.36 + 1.99) |
| `t_partial_eval` … `t_results` | translation (`Visit` 1.33 → **1.03**) | 2.19 | 2.02 |
| `query_run` … `query_read` | run, materialize, read 10,000 rows | 4.04 | 3.99 |
| **Total** | | **22.65** | **16.77** |

Totals per launch: before 21.0, 21.2, 22.4, 22.9, 23.3, 30.8; after 15.9, 16.7, 16.8, 16.8, 17.6, 19.2.

The plain `realm` mode on the final build (6 launches): open 5.08, first `Find` 1.25, first query 8.71, **total 15.14 ms** (was about 18 in the previous run).

```
          open (with config)                                       find   build+translate+run+read
before  |config 3.3|init 1.6|nat.cfg 2.5|native open 4.1|realm 1.3|  1.2 | 8.4 |  = 22.7
after   |cfg 1.4|init 1.6|0.5|open 2.3|realm 1.3|                   1.3 | 8.4 |  = 16.8
```

Almost all of the gain is in the open (12.8 → 7.1 ms); the query steps add up to about the same (the `Visit` gain is offset by small first-use costs that moved into `t_results` and `q_expr`).

## What changed

| # | Change | Total (median) | Why it was slow |
|---|---|---|---|
| 1 | Schema building and conversion to native without first-use costs | 22.65 → 19.41 | `Property.Primitive` formatted two error messages on every call (`Argument.Ensure(…, $"… {RealmValueType.Null}")`), which also loads enum names through reflection the first time; `Property` kept two `HashSet<PropertyType>` (the enum comparer is created through reflection); `ObjectSchema`/`RealmSchema.ToNative` went through LINQ `Select`/`ToArray` over structs. Each distinct generic instantiation is set up the first time a process uses it. |
| 2 | One generated helper per model type, explicit `TableKey` comparer | 19.41 → 18.46 | The `Realm` constructor created each model's helper again through reflection (`GetCustomAttribute` + `Activator.CreateInstance`); `Dictionary<TableKey, …>` created its default comparer through reflection. |
| 3 | `Visit`: method lookups built lazily | `t_visit` 1.33 → 1.03 | `RealmResultsVisitor.Methods.String` built 12 expression trees in its static initializer to find `MethodInfo`s, and Mono's AOT code runs `beforefieldinit` initializers when a method that refers to them starts, so every first query paid for it. |
| 4 | Core: read the top array's region ahead first, then the whole file | 19.01 → 17.25 (with timers) | See below. |

### The native open

Timers inside core (temporary, not committed) split `shared_realm_open`:

| Part | Wall | CPU |
|---|---|---|
| wrapper config, coordinator | 0.12 | 0.12 |
| lock file: open, initialize | 0.27 | 0.27 |
| shared lock, map | 0.09 | 0.09 |
| interprocess mutex files (3) | 0.22 | 0.22 |
| `attach_file` (open, read header, read-ahead request) | 0.28 | 0.19 |
| backup check and cleanup | 0.23 | 0.23 |
| first access to the top array | **1.84** | **0.03** |
| rest of `DB::open`, notifier, `Realm`, schema check | 0.70 | 0.70 |

The read-ahead added earlier (`util::File::prefetch` for the whole file) is one request from offset 0 to the end. The top array that the open reads first was written by the last commit near the end of the file, so the open waited 1.8 ms for most of the file to arrive. Asking for 256 KB around the top array first and then for the whole file let the open go on after 0.11 ms, and the rest of the file arrives while the managed steps that follow run on the CPU: native open went from 3.86 to 2.30 ms and nothing later got slower (no new page-fault waits in the query or read steps).

## Tried and reverted (no gain)

| Change | Result |
|---|---|
| `[UnmanagedCallersOnly]` function pointers instead of delegates for the 4 scheduler callbacks | `o_init` 1.60 → 1.59, total 18.46 → 18.67. Marshalling the delegates is not what `o_init` spends its time on. |
| Cache the native library handle in the iOS `DllImportResolver` | Mono calls the resolver once per process, not once per P/Invoke; total 18.46 → 18.44. |

## Caveats

- `Benchmarks.Maui` enables the Mono interpreter (`UseInterpreter`, BenchmarkDotNet needs it). Only 20 methods in the whole run were not AOT-compiled (Mono's AOT log), none of them in the measured steps apart from reflection invoke stubs, so this app's numbers should be close to an app without the interpreter, but that was not measured.
- The Android library has not been rebuilt with the read-ahead ordering; nothing here was measured on Android.
- `raw/` has one JSON line per launch. `probe-*.jsonl` come from builds with the temporary native timers (`n_*` keys); `x-*.jsonl` are the reverted experiments.
