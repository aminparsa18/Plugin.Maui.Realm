using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Realms;

namespace PerformanceTests.Comparison
{
    /// <summary>
    /// Counts the garbage collections one kind of row handle causes, outside BenchmarkDotNet. On Mono, BenchmarkDotNet's Gen1
    /// and Gen2 columns are both the major collection count (SGen has a nursery and one old generation), and
    /// <c>GC.GetTotalPauseDuration</c> always returns zero, so this times every operation itself: an operation during which
    /// a major collection ran, against the median of those with a minor collection only, gives the cost of a major.
    /// It also samples the managed heap and native memory (malloc bytes in use, iOS only).
    /// The host app runs one scenario per process start, so that one scenario's heap does not shape the next one's
    /// collections. <c>--ballast N</c> keeps N MB of small live objects, as an app with a larger heap would have.
    /// </summary>
    public static class GcProbe
    {
        public const int Rows = 10_000;

        public static readonly string[] Scenarios =
        {
            // Realm: what RowCostBreakdown cases 3, 6 and 5 do.
            "keys", "native", "tolist",

            // No Realm: a SafeHandle of the old handle's size (40 B) and the new one's (56 B), with its finalizer left
            // registered or suppressed, and a plain object of 56 B.
            "sh40-final", "sh40-suppressed", "sh56-final", "sh56-suppressed", "plain56",
        };

        private const int WarmupOps = 100;

        private const int MeasuredOps = 1000;

        /// <summary>Runs one scenario and returns a single line of JSON.</summary>
        public static string Run(string scenario, string directory, int ballastMb)
        {
            Directory.CreateDirectory(directory);
            var realmPath = Path.Combine(directory, "gc-probe.realm");

            if (scenario == "prepare")
            {
                BenchmarkEnvironment.DeleteFile(realmPath);
                BenchmarkEnvironment.DeleteFile(realmPath + ".lock");
                using var seed = Realm.GetInstance(Operations.RealmConfig(realmPath));
                Operations.InsertRealm(seed, DataSet.Generate(Rows), Operations.EnsureRealmCategories(seed));
                return "{\"scenario\":\"prepare\"}";
            }

            using var realm = Realm.GetInstance(Operations.RealmConfig(realmPath));
            var results = ((RealmResults<RealmItem>)realm.All<RealmItem>()).ResultsHandle;
            var metadata = realm.Metadata["RealmItem"];

            Func<object> op = scenario switch
            {
                "keys" => () => Handles(results, metadata, realm, native: false),
                "native" => () => Handles(results, metadata, realm, native: true),
                "tolist" => () => realm.All<RealmItem>().ToList(),
                "sh40-final" => () => Fill(() => new Sh40(suppress: false)),
                "sh40-suppressed" => () => Fill(() => new Sh40(suppress: true)),
                "sh56-final" => () => Fill(() => new Sh56(suppress: false)),
                "sh56-suppressed" => () => Fill(() => new Sh56(suppress: true)),
                "plain56" => () => Fill(() => new Plain56()),
                _ => throw new ArgumentException($"Unknown GC probe scenario '{scenario}'.", nameof(scenario)),
            };

            // Native bytes of one row's handle, kept alive: 10,000 handles of each kind, measured once.
            var nativeKeys = NativeBytesPerRow(() => Handles(results, metadata, realm, native: false));
            var nativeObject = NativeBytesPerRow(() => Handles(results, metadata, realm, native: true));

            var ballast = Ballast(ballastMb);

            for (var i = 0; i < WarmupOps; i++)
            {
                GC.KeepAlive(op());
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var times = new double[MeasuredOps];
            var minorDelta = new int[MeasuredOps];
            var majorDelta = new int[MeasuredOps];
            long heapSum = 0, heapPeak = 0, nativeSum = 0, nativePeak = 0;
            var samples = 0;

            var allocatedStart = GC.GetTotalAllocatedBytes(precise: true);
            var minorStart = GC.CollectionCount(0);
            var majorStart = GC.CollectionCount(1);
            var total = Stopwatch.StartNew();
            for (var i = 0; i < MeasuredOps; i++)
            {
                var minor = GC.CollectionCount(0);
                var major = GC.CollectionCount(1);
                var started = Stopwatch.GetTimestamp();
                GC.KeepAlive(op());
                times[i] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
                minorDelta[i] = GC.CollectionCount(0) - minor;
                majorDelta[i] = GC.CollectionCount(1) - major;

                if (i % 10 == 0)
                {
                    // Outside the timed part: GetTotalMemory takes the GC lock.
                    var heap = GC.GetTotalMemory(false);
                    var native = MallocInUse();
                    heapSum += heap;
                    heapPeak = Math.Max(heapPeak, heap);
                    nativeSum += native;
                    nativePeak = Math.Max(nativePeak, native);
                    samples++;
                }
            }

            total.Stop();
            var allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedStart;
            var minors = GC.CollectionCount(0) - minorStart;
            var majors = GC.CollectionCount(1) - majorStart;
            var info = GC.GetGCMemoryInfo();

            var noGc = Median(times.Where((_, i) => minorDelta[i] == 0 && majorDelta[i] == 0));
            var minorOnly = Median(times.Where((_, i) => minorDelta[i] > 0 && majorDelta[i] == 0));
            var withMajor = Median(times.Where((_, i) => majorDelta[i] > 0));
            var majorOps = majorDelta.Count(d => d > 0);

            GC.KeepAlive(ballast);

            var fields = new (string Name, object Value)[]
            {
                ("scenario", scenario),
                ("ballastMb", ballastMb),
                ("ops", MeasuredOps),
                ("totalMs", total.Elapsed.TotalMilliseconds),
                ("meanOpMs", times.Average()),
                ("medianOpMs", Median(times)),
                ("minorsPer1000", minors * 1000.0 / MeasuredOps),
                ("majorsPer1000", majors * 1000.0 / MeasuredOps),
                ("bdnGen1", GC.CollectionCount(1)),
                ("bdnGen2", GC.CollectionCount(2)),
                ("opsNoGc", minorDelta.Where((d, i) => d == 0 && majorDelta[i] == 0).Count()),
                ("medianNoGcMs", noGc),
                ("medianMinorOnlyMs", minorOnly),
                ("opsWithMajor", majorOps),
                ("medianWithMajorMs", withMajor),
                ("majorCostMs", withMajor - minorOnly),
                ("majorTimeShare", majorOps * Math.Max(0, withMajor - minorOnly) / total.Elapsed.TotalMilliseconds),
                ("allocatedPerOp", allocated / MeasuredOps),
                ("heapAvg", heapSum / samples),
                ("heapPeak", heapPeak),
                ("gcInfoHeapSize", info.HeapSizeBytes),
                ("gcInfoCommitted", info.TotalCommittedBytes),
                ("nativeAvg", nativeSum / samples),
                ("nativePeak", nativePeak),
                ("nativeBytesPerKeysRow", nativeKeys),
                ("nativeBytesPerNativeRow", nativeObject),
            };

            return "{" + string.Join(",", fields.Select(f => $"\"{f.Name}\":{Format(f.Value)}")) + "}";
        }

        private static List<ObjectHandle?> Handles(ResultsHandle results, Metadata metadata, Realm realm, bool native)
        {
            using var snapshot = results.Snapshot();
            var handles = new List<ObjectHandle?>(Rows);
            for (var i = 0; i < Rows; i++)
            {
                var handle = snapshot.GetObjectHandleAtIndex(i, metadata, realm)!;
                if (native)
                {
                    handle.EnsureNative();
                }

                handles.Add(handle);
            }

            return handles;
        }

        private static List<object> Fill(Func<object> create)
        {
            var items = new List<object>(Rows);
            for (var i = 0; i < Rows; i++)
            {
                items.Add(create());
            }

            return items;
        }

        private static double NativeBytesPerRow(Func<object> create)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            var before = MallocInUse();
            var kept = create();
            var after = MallocInUse();
            GC.KeepAlive(kept);
            return before < 0 ? -1 : (after - before) / (double)Rows;
        }

        private static List<byte[]> Ballast(int megabytes)
        {
            // 1 KB arrays: small objects in the old generation, as an app's live data would be, not one large object.
            var ballast = new List<byte[]>(megabytes * 1024);
            for (var i = 0; i < megabytes * 1024; i++)
            {
                ballast.Add(new byte[1000]);
            }

            return ballast;
        }

        private static double Median(IEnumerable<double> values)
        {
            var sorted = values.OrderBy(v => v).ToArray();
            return sorted.Length == 0 ? double.NaN : sorted[sorted.Length / 2];
        }

        private static string Format(object value) => value switch
        {
            string s => $"\"{s}\"",
            double d => double.IsNaN(d) ? "null" : d.ToString("0.####", CultureInfo.InvariantCulture),
            IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString()!,
        };

        [StructLayout(LayoutKind.Sequential)]
        private struct MallocStatistics
        {
            public uint BlocksInUse;
            public nuint SizeInUse;
            public nuint MaxSizeInUse;
            public nuint SizeAllocated;
        }

        [DllImport("/usr/lib/libSystem.B.dylib", EntryPoint = "malloc_zone_statistics")]
        private static extern void malloc_zone_statistics(IntPtr zone, out MallocStatistics stats);

        private static long MallocInUse()
        {
            if (!OperatingSystem.IsIOS() && !OperatingSystem.IsMacOS())
            {
                return -1;
            }

            // A null zone sums all malloc zones.
            malloc_zone_statistics(IntPtr.Zero, out var stats);
            return (long)stats.SizeInUse;
        }

        // The old row handle: SafeHandle (32 B with the object header) plus one reference, 40 B.
        private sealed class Sh40 : SafeHandle
        {
            private readonly object? _root;

            public Sh40(bool suppress) : base(IntPtr.Zero, true)
            {
                _root = null;
                if (suppress)
                {
                    GC.SuppressFinalize(this);
                }
            }

            public override bool IsInvalid => _root == null;

            protected override bool ReleaseHandle() => true;
        }

        // The new row handle: 16 B more (table key, state and object key).
        private sealed class Sh56 : SafeHandle
        {
            private readonly object? _root;
            private readonly long _a;
            private readonly long _b;

            public Sh56(bool suppress) : base(IntPtr.Zero, true)
            {
                _root = null;
                _a = _b = 0;
                if (suppress)
                {
                    GC.SuppressFinalize(this);
                }
            }

            public override bool IsInvalid => _root == null && _a == _b;

            protected override bool ReleaseHandle() => true;
        }

        // The new handle's fields in a plain object: no SafeHandle, no finalizer.
#pragma warning disable CS0649 // The fields only give the object its size.
        private sealed class Plain56
        {
            public object? Root;
            public IntPtr Handle;
            public int State;
            public bool Owns;
            public bool Initialized;
            public long A;
            public long B;
        }
#pragma warning restore CS0649
    }
}
