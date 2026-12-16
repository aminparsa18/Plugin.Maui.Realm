using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using Realms;

namespace PerformanceTests.Comparison
{
    /// <summary>
    /// Where the time of materializing a row of results goes, layer by layer, over a snapshot of all rows. Each case adds
    /// one layer to the one before: a native call per row with no row (the P/Invoke floor), the row's handle disposed at
    /// once, the same handles kept until the next collection (as a loaded list keeps them), the managed object built on
    /// each handle, and the public <c>ToList</c>. A row handle holds only the row's key until something needs its native
    /// object; the last case creates it for every row, which is what each row cost before. Realm only; not part of the
    /// comparison runs.
    /// </summary>
    public class RowCostBreakdown : ComparisonBase
    {
        private ResultsHandle _results = null!;
        private Metadata _metadata = null!;

        protected override void OnSetup()
        {
            _results = ((RealmResults<RealmItem>)_realm.All<RealmItem>()).ResultsHandle;
            _metadata = _realm.Metadata["RealmItem"];
        }

        [Benchmark(Description = "1. Native call per row, no row (Count)")]
        public int NativeCallFloor()
        {
            using var snapshot = _results.Snapshot();
            var sum = 0;
            for (var i = 0; i < Rows; i++)
            {
                sum += snapshot.Count();
            }

            return sum;
        }

        [Benchmark(Description = "2. Row handle, disposed at once")]
        public int HandleDisposed()
        {
            using var snapshot = _results.Snapshot();
            var count = 0;
            for (var i = 0; i < Rows; i++)
            {
                using var handle = snapshot.GetObjectHandleAtIndex(i, _metadata, _realm);
                count += handle is null ? 0 : 1;
            }

            return count;
        }

        [Benchmark(Description = "3. Row handle, kept")]
        public object HandleKept()
        {
            using var snapshot = _results.Snapshot();
            var handles = new List<ObjectHandle?>(Rows);
            for (var i = 0; i < Rows; i++)
            {
                handles.Add(snapshot.GetObjectHandleAtIndex(i, _metadata, _realm));
            }

            return handles;
        }

        [Benchmark(Description = "4. Row handle + managed object")]
        public List<RealmItem> HandleAndObject()
        {
            using var snapshot = _results.Snapshot();
            var items = new List<RealmItem>(Rows);
            for (var i = 0; i < Rows; i++)
            {
                items.Add((RealmItem)_realm.MakeObject(_metadata, snapshot.GetObjectHandleAtIndex(i, _metadata, _realm)!));
            }

            return items;
        }

        [Benchmark(Description = "5. All().ToList()")]
        public List<RealmItem> ToList() => _realm.All<RealmItem>().ToList();

        [Benchmark(Description = "6. Row handle with its native object, kept")]
        public object HandleWithNativeKept()
        {
            using var snapshot = _results.Snapshot();
            var handles = new List<ObjectHandle?>(Rows);
            for (var i = 0; i < Rows; i++)
            {
                var handle = snapshot.GetObjectHandleAtIndex(i, _metadata, _realm)!;
                handle.EnsureNative();
                handles.Add(handle);
            }

            return handles;
        }
    }
}
