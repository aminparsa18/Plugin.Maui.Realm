# Cold start, fourth round: the first filtered, sorted query

Measured on 2026-12-20 on the same iPhone 14 Plus as [the third round](../2026-12-20-iphone14plus-cold-start-config-realm/README.md) (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios`, starting from commit `3cef3492`. Same method: one `--cold-start prepare`, then 6 fresh launches per mode ([ColdStart.cs](../../PerformanceTests/Comparison/ColdStart.cs)); the total is the sum of the wall-time steps. Every measured app was a clean build.

The third round left the first query 1.9 ms slower than sqlite-net's. This round split the query steps it had not split (the visitor outside the comparisons and the sort, making the native results, the first row, materializing and reading the rows) with a temporary event log: named `Stopwatch` timestamps recorded by Realm and the benchmark, later with this process's minor page faults (`getrusage`) at each event. Mono's AOT log (`MONO_LOG_MASK=aot`) showed which methods were loaded between two events. A change was kept if the section it changes got faster in every launch.

## Result

Medians of 6 launches, ms. "Before" is the third round's final build ([2-final-realm-split.jsonl](../2026-12-20-iphone14plus-cold-start-config-realm/raw/2-final-realm-split.jsonl)), "after" is [raw/final-realm-split.jsonl](raw/final-realm-split.jsonl).

| Step | What it is | Before | After |
|---|---|---|---|
| `o_config` … `o_realm` | configuration and open | 4.54 | 4.59 |
| `first_find` | `Find` + reading the object | 0.58 | 0.60 |
| `q_all` + `q_expr` | `All<T>()`, the caller's expression tree | 1.98 | 2.07 |
| `t_partial_eval` | partial evaluation | 0.42 | **0.33** |
| `t_simplify` + `t_make_visitor` | | 0.10 | 0.10 |
| `t_visit` | the visitor that builds the native query | 1.10 | **0.83** |
| `t_results` | making the native results, then disposing them | 0.38 | **0.11** |
| `query_run` … `query_read` | run, first row, materialize and read about 1,435 rows | 4.04 | 3.99 |
| **Total** | | **13.33** | **12.90** |

Totals per launch: before 12.9, 13.2, 13.3, 13.4, 13.5, 13.6; after 12.2, 12.4, 12.8, 13.0, 13.6, 16.1 (the 16.1 launch is slower in 11 of the 17 steps, most in `q_expr` 2.6, `o_native_open` 2.9 and `q_all` 1.3). The medians of the steps do not add up to the median total.

```
              build expr   translate          run, first row, materialize, read
before  |q 2.0          |pe 0.4|visit 1.1|res 0.4|              4.0 |
after   |q 2.1          |0.3|visit 0.8|0.1|                      4.0 |
```

### Against sqlite-net, same build

6 launches of each mode on the final build ([raw/final-realm.jsonl](raw/final-realm.jsonl), [raw/final-sqlite-net.jsonl](raw/final-sqlite-net.jsonl)). Both read the same 1,435 rows.

| Step, ms | Plugin.Maui.Realm | sqlite-net-pcl |
|---|---|---|
| open | **3.19** | 6.28 |
| first lookup by primary key | **0.54** | 3.78 |
| first filtered, sorted query, rows read | 7.48 (was 7.98) | **6.16** |
| **Total** | **11.19** (launches 11.0 to 13.0) | 16.21 (15.8 to 19.3) |

Realm's first query in parts: building the expression tree 1.97 (the caller's LINQ; sqlite-net builds the same tree), translating 1.29 (was 1.64, every launch 1.26 to 1.35 against 1.60 to 1.78), running 0.15, materializing 1.70, reading 2.32.

## What changed

| # | Change | Measured on | Why it was slow |
|---|---|---|---|
| 1 | `RealmResultsVisitor.VisitMethodCall` handles `Where`, `OrderBy` and `ThenBy` itself and hands every other `Queryable` operator, and every other method (IN clauses, `string` and `QueryMethods` methods), to methods of their own | the step from the visitor's first `Visit` into `VisitMethodCall` 0.21 → 0.00; `t_visit` 1.09 → 0.81 ([probe-1](raw/probe-1-translation-split.jsonl) → [probe-2](raw/probe-2-method-split.jsonl), every launch) | Mono's AOT code sets up what a method refers to the first time the method runs. `VisitMethodCall` held every operator's exception messages, closures and lookups, and the first query paid for all of them before its first statement. |
| 2 | `AddQueryForConvertibleTypes` keeps the primitive types and moves `RealmInteger<T>`, `ObjectId`, `Guid`, `byte[]`, `DateTimeOffset`, objects and `RealmValue` to `AddQueryForOtherTypes`; `ToInt64` and the other converters reach `Operator.Convert<T>` through non-inlined helpers | entering `AddQueryForConvertibleTypes` 0.09 → 0.01 (every launch) | Same cause: `typeof(RealmInteger<byte>)` and the other generic types and methods over value types were set up on the first comparison. |
| 3 | `PartialEvaluator`'s finder checks the arguments of a method call with a loop instead of `Arguments.Any(IsQueryable)` | the check 0.17 → 0.11 to 0.12 (17 of 18 launches in three later sets below the earlier minimum); `t_partial_eval` 0.42 → 0.33 | The first use of LINQ's `Any` and its delegate in the process. |
| 4 | `RealmHandle.ReleaseHandle` logs a failure from a method of its own | the first release 0.29 → 0.02; `t_results` 0.38 → 0.11 | Mono runs a class's static initializer when a method that refers to it starts. `ReleaseHandle` referred to `RealmLogger.Default` in its `catch`, so the first handle released in a process ran `RealmLogger`'s initializer (the default loggers and log categories), although nothing was logged. The AOT log shows the initializer loaded right before `ReleaseHandle`. In the `realm` mode no handle is released during the first query, so this cost was paid later, at the first `Dispose` or finalized handle. |

## Looked at, not changed

| What | Finding |
|---|---|
| A 0.35 to 0.45 ms step that moves | In every launch one step in the visitor took about 0.4 ms more: in the first probe set either the entry into `VisitMethodCall` or `ToInt64`, after change 1 always `ToInt64`, with probes added either a type check before it or the end of `AddSort`. With page faults recorded it came with 15 to 18 minor faults each time ([probe-3](raw/probe-3-faults-release.jsonl)): memory touched for the first time, not code. Where it lands depends on how much was allocated before, so moving code only moves it. It was in `t_visit` in every launch of every set, before and after the changes. |
| `q_expr` (1.6 ms) | The caller's expression tree: 42 to 49 minor faults during this step. Not Realm code. |
| `Realm.All<T>()` (0.18 ms before its first statement) | Nothing else is loaded in between (AOT log). Making the members of `Argument.FailureMessageHandler` non-inlined (so `All<T>` would not refer to `ArrayPool<char>`) changed nothing ([probe-4](raw/probe-4-handler-first-row.jsonl)), so the change was reverted. Most likely the setup of a shared generic method; it cannot be avoided without changing the API. |
| `IsQueryable` skipping lambdas and quotes | 0.12 → 0.11, within noise; reverted. |
| The first row (0.49 ms) | `Snapshot()` takes 0.34: `Count` in `query_run` only counts rows, so the snapshot runs the filter again and sorts (`find_all`). Real work, which an app that does not call `Count` first also does once. The enumerator, `MoveNext` and `Current` take 0.02 to 0.04 each. |
| Materializing the rows (0.95 ms) | Rows 3 to 100 take 0.04 ms, about 0.4 µs a row. Most of the rest is a Gen 0 collection of 0.4 to 0.8 ms with 42 to 50 minor faults, which copies the live rows (each row's object, accessor and `ObjectHandle`) out of the nursery ([probe-6](raw/probe-6-rows.jsonl)). |
| Reading the rows (2.3 ms) | Steady from the start: about 2.1 µs a row for rows 3 to 100, 1.5 µs for the rest, plus a collection of about 0.18 ms. Per-row work, not a first-use cost. |
| The first call of each P/Invoke | 0.01 to 0.03 ms each. |

## Caveats

- `GC.GetTotalPauseDuration` returns 0 on Mono, so the collections were found as the slowest row of a loop (`x_*_maxrow_*` in [probe-6](raw/probe-6-rows.jsonl)) and by the finalizer thread's `ReleaseHandle` events that follow them.
- The probe builds have more events than the final one, and the `getrusage` call in each event adds a few µs; compare probe sets with each other, not with the final sets.
- `Benchmarks.Maui` enables the Mono interpreter (see the first round); every method looked at here was AOT-compiled (AOT log).
- Nothing was measured on Android.
- `raw/` has one JSON line per launch. `probe-*.jsonl` come from builds with temporary events (`x_NN_<event>` keys: the time since the previous event, `_mf` the minor faults; `NN` is the event's position, which differs between builds, so compare them by name). The probes are not committed.
