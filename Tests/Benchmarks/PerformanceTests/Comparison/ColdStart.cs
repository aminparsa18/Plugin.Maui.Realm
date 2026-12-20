using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Realms;

namespace PerformanceTests.Comparison
{
    /// <summary>
    /// Measures what the first use of a database costs in a freshly started process: loading the native library, opening the
    /// file, the first lookup and the first filtered query (which includes translating the query the first time).
    /// BenchmarkDotNet cannot measure this, because it warms the process up first. The host app runs one mode per process start:
    /// <c>prepare</c> creates the database files, then <c>realm</c>, <c>realm-encrypted</c>, <c>sqlite-net</c> or <c>mds</c> measures.
    /// The files are in the OS file cache after the prepare step, so this is a cold process, not a cold disk.
    /// </summary>
    public static class ColdStart
    {
        public const int Rows = 10_000;

        public static readonly string[] Modes = { "realm", "realm-encrypted", "sqlite-net", "mds" };

        /// <summary>Runs one mode and returns a single line of JSON with the timings.</summary>
        public static string Run(string mode, string directory)
        {
            Directory.CreateDirectory(directory);
            var realmPath = Path.Combine(directory, "cold-realm.realm");
            var encryptedPath = Path.Combine(directory, "cold-realm-encrypted.realm");
            var netPath = Path.Combine(directory, "cold-net.db");
            var mdsPath = Path.Combine(directory, "cold-mds.db");

            return mode switch
            {
                "prepare" => Prepare(realmPath, encryptedPath, netPath, mdsPath),
                "realm" => MeasureRealm("Plugin.Maui.Realm", Operations.RealmConfig(realmPath)),
                "realm-encrypted" => MeasureRealm("Plugin.Maui.Realm (encrypted)", Operations.RealmConfig(encryptedPath, encrypted: true)),
                "realm-split" => MeasureRealmSteps(realmPath),
                "sqlite-net" => MeasureSqliteNet(netPath),
                "mds" => MeasureMds(mdsPath),
                _ => throw new ArgumentException($"Unknown cold start mode '{mode}'.", nameof(mode)),
            };
        }

        private static string Prepare(string realmPath, string encryptedPath, string netPath, string mdsPath)
        {
            var data = DataSet.Generate(Rows);

            foreach (var path in new[] { realmPath, encryptedPath, netPath, mdsPath })
            {
                BenchmarkEnvironment.DeleteSqlite(path);
                BenchmarkEnvironment.DeleteFile(path + ".lock");
            }

            foreach (var config in new[] { Operations.RealmConfig(realmPath), Operations.RealmConfig(encryptedPath, encrypted: true) })
            {
                using var realm = Realm.GetInstance(config);
                Operations.InsertRealm(realm, data, Operations.EnsureRealmCategories(realm));
            }

            using (var net = SqliteSupport.OpenSqliteNet(netPath))
            {
                Operations.EnsureSqliteNetCategories(net);
                Operations.InsertSqliteNet(net, data);
            }

            using (var mds = SqliteSupport.OpenMds(mdsPath))
            {
                Operations.EnsureMdsCategories(mds);
                Operations.InsertMds(mds, data);
            }

            return Json("prepare", 0, 0, 0, 0);
        }

        private static string MeasureRealm(string engine, RealmConfiguration config)
        {
            var clock = Stopwatch.StartNew();
            using var realm = Realm.GetInstance(config);
            var open = Lap(clock);

            var check = Operations.Touch(realm.Find<RealmItem>(1)!);
            var find = Lap(clock);

            // The first query in parts: build the expression tree and root results, translate it into a native query (IsValid does
            // not evaluate it), run it (Count evaluates the query and the sort), materialize the objects, then read their columns.
            var queryable = realm.All<RealmItem>().Where(i => i.Priority >= 8 && i.IsDone == false).OrderByDescending(i => i.CreatedAt);
            var build = Lap(clock);

            var results = queryable.AsRealmCollection();
            check += results.IsValid ? 1 : 0;
            var translate = Lap(clock);

            check += results.Count;
            var run = Lap(clock);

            var list = results.ToList();
            var materialize = Lap(clock);

            check += Operations.Touch(list);
            var read = Lap(clock);

            var query = build + translate + run + materialize + read;

            // A second query of a different shape, after the first: what is left is the per-query cost, not first-use warm-up.
            // Not part of the total.
            check += Operations.Touch(realm.All<RealmItem>().Where(i => i.Priority >= 7 && i.IsDone == true).OrderBy(i => i.CreatedAt).ToList());
            var second = Lap(clock);

            var ci = CultureInfo.InvariantCulture;
            var parts = string.Create(ci, $",\"query_build_ms\":{build:F2},\"query_translate_ms\":{translate:F2},\"query_run_ms\":{run:F2},\"query_materialize_ms\":{materialize:F2},\"query_read_ms\":{read:F2},\"second_query_ms\":{second:F2}");
            return Json(engine, open, find, query, check, parts);
        }

        // Diagnostic: the first use in finer steps than MeasureRealm (translation split into partial evaluation, simplification,
        // the visitor that builds the native query and creating the results; the first row, where core runs the filter and the
        // sort, apart from the other rows). Each step reports its wall time, the CPU time of this thread and of the other
        // threads, the major page faults and any collections, so waiting on storage or on another thread shows up.
        private static string MeasureRealmSteps(string realmPath)
        {
            var parts = new System.Collections.Generic.List<(string Name, double Ms)>();
            var clock = Stopwatch.StartNew();
            var gcs = (GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));
            var processCpu = CpuNanoseconds(ProcessCpuClock);
            var threadCpu = CpuNanoseconds(ThreadCpuClock);
            var faults = MajorFaults();

            // Every step records its wall time, the CPU time of this thread and of the whole process during it (this thread
            // below the wall time means it waited; the process above this thread means other threads ran), and the
            // collections that happened during it (any thread's allocations can start one, and it stops this thread too).
            void Mark(string name)
            {
                parts.Add((name, Lap(clock)));
                var processNow = CpuNanoseconds(ProcessCpuClock);
                var threadNow = CpuNanoseconds(ThreadCpuClock);
                parts.Add(("cpu_thread_" + name, (threadNow - threadCpu) / 1e6));
                parts.Add(("cpu_others_" + name, ((processNow - processCpu) - (threadNow - threadCpu)) / 1e6));
                processCpu = processNow;
                threadCpu = threadNow;
                var faultsNow = MajorFaults();
                parts.Add(("major_faults_" + name, faultsNow - faults));
                faults = faultsNow;
                var now = (GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2));
                if (now != gcs)
                {
                    parts.Add(("gc_in_" + name, (now.Item1 - gcs.Item1) + (10 * (now.Item2 - gcs.Item2)) + (100 * (now.Item3 - gcs.Item3))));
                    gcs = now;
                }

                clock.Restart();
            }

            // Realm.GetInstance in its parts: loading the native library and installing the callbacks, converting the
            // configuration and schema for native, the native open (file, schema check, first read transaction), then the
            // managed Realm (table keys, object helpers). The configuration comes first, with the schema built from the model
            // types (not part of open_ms in the other modes).
            var config = Operations.RealmConfig(realmPath);
            Mark("o_config_ms");

            NativeCommon.Initialize();
            Mark("o_init_ms");

            var schema = config.Schema;
            SharedRealmHandle realmHandle;
            using (var arena = new Realms.Native.Arena())
            {
                var nativeConfig = config.CreateNativeConfiguration(arena);
                Mark("o_native_config_ms");

                realmHandle = config.CreateHandle(nativeConfig);
                Mark("o_native_open_ms");
            }

            using var realm = config.GetRealm(realmHandle, schema);
            Mark("o_realm_ms");

            long check = Operations.Touch(realm.Find<RealmItem>(1)!);
            Mark("first_find_ms");

            // Building the query: the root results (Realm), then the expression tree, which the caller's compiled lambdas and
            // Queryable build with System.Linq.Expressions (no Realm code apart from CreateQuery).
            var all = realm.All<RealmItem>();
            Mark("q_all_ms");

            var queryable = all.Where(i => i.Priority >= 8 && i.IsDone == false).OrderByDescending(i => i.CreatedAt);
            Mark("q_expr_ms");

            var evaluated = PartialEvaluator.EvaluateIndependentSubtrees(queryable.Expression);
            Mark("t_partial_eval_ms");

            var simplified = PredicateSimplifier.Simplify(evaluated);
            Mark("t_simplify_ms");

            var visitor = ((RealmResultsProvider)queryable.Provider).MakeVisitor();
            Mark("t_make_visitor_ms");

            visitor.Visit(simplified);
            Mark("t_visit_ms");

            using (var handle = visitor.MakeResultsForQuery())
            {
                check += handle.IsValid ? 1 : 0;
            }

            Mark("t_results_ms");

            // The same translation again, now warm.
            var results = queryable.AsRealmCollection();
            check += results.IsValid ? 1 : 0;
            Mark("translate_again_ms");

            check += results.Count;
            Mark("query_run_ms");

            check += results.Count;
            Mark("count_again_ms");

            // The first row makes core run the filter and the sort (and register the background notifier); the rest only
            // creates and reads objects.
            var list = new System.Collections.Generic.List<RealmItem>();
            using (var enumerator = results.GetEnumerator())
            {
                enumerator.MoveNext();
                list.Add(enumerator.Current);
                Mark("query_first_row_ms");

                while (enumerator.MoveNext())
                {
                    list.Add(enumerator.Current);
                }
            }

            Mark("query_materialize_rest_ms");

            check += Operations.Touch(list);
            Mark("query_read_ms");

            var ci = CultureInfo.InvariantCulture;
            var body = string.Join(",", parts.Select(p => string.Create(ci, $"\"{p.Name}\":{p.Ms:F2}")));
            return string.Create(ci, $"{{\"engine\":\"Plugin.Maui.Realm (steps)\",\"rows\":{Rows},{body},\"check\":{check}}}");
        }

        // Darwin's clock_gettime_nsec_np: CPU time of the process or of the calling thread. Only the diagnostic mode calls it.
        private const int ProcessCpuClock = 12;
        private const int ThreadCpuClock = 16;

        [System.Runtime.InteropServices.DllImport("/usr/lib/libSystem.dylib", EntryPoint = "clock_gettime_nsec_np")]
        private static extern ulong ClockGetTimeNanoseconds(int clock);

        // getrusage(RUSAGE_SELF): ru_majflt, the page faults of the process that had to read from storage. struct rusage is
        // two 16-byte timevals followed by 14 longs; ru_majflt is the sixth of those.
        [System.Runtime.InteropServices.DllImport("/usr/lib/libSystem.dylib", EntryPoint = "getrusage")]
        private static extern int GetResourceUsage(int who, [System.Runtime.InteropServices.Out] long[] usage);

        private static double MajorFaults()
        {
            if (!(OperatingSystem.IsIOS() || OperatingSystem.IsMacOS()))
            {
                return 0;
            }

            var usage = new long[18];
            return GetResourceUsage(0, usage) == 0 ? usage[9] : -1;
        }

        private static double CpuNanoseconds(int clock) => OperatingSystem.IsIOS() || OperatingSystem.IsMacOS() ? ClockGetTimeNanoseconds(clock) : 0;

        private static string MeasureSqliteNet(string path)
        {
            var clock = Stopwatch.StartNew();
            using var connection = SqliteSupport.OpenSqliteNet(path);
            var open = Lap(clock);

            var check = Operations.Touch(connection.Find<SqliteItem>(1));
            var find = Lap(clock);

            check += Operations.Touch(connection.Table<SqliteItem>().Where(i => i.Priority >= 8 && i.IsDone == false).OrderByDescending(i => i.CreatedAt).ToList());
            var query = Lap(clock);

            return Json("sqlite-net-pcl", open, find, query, check);
        }

        private static string MeasureMds(string path)
        {
            var clock = Stopwatch.StartNew();
            using var connection = SqliteSupport.OpenMds(path);
            var open = Lap(clock);

            var check = Operations.Touch(Operations.QueryMds(connection, $"SELECT {Operations.MdsItemColumns} FROM Item WHERE Id = 1")[0]);
            var find = Lap(clock);

            check += Operations.Touch(Operations.QueryMds(connection, $"SELECT {Operations.MdsItemColumns} FROM Item WHERE Priority >= 8 AND IsDone = 0 ORDER BY CreatedAt DESC"));
            var query = Lap(clock);

            return Json("Microsoft.Data.Sqlite", open, find, query, check);
        }

        private static double Lap(Stopwatch clock)
        {
            var elapsed = clock.Elapsed.TotalMilliseconds;
            clock.Restart();
            return elapsed;
        }

        private static string Json(string engine, double open, double find, double query, long check, string extra = "")
        {
            var ci = CultureInfo.InvariantCulture;
            return string.Create(ci, $"{{\"engine\":\"{engine}\",\"rows\":{Rows},\"open_ms\":{open:F2},\"first_find_ms\":{find:F2},\"first_query_ms\":{query:F2},\"total_ms\":{open + find + query:F2},\"check\":{check}{extra}}}");
        }
    }
}
