using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Realms;

namespace PerformanceTests.Comparison
{
    /// <summary>
    /// Every row of a list ordered by creation time (newest first) read through the list indexer, the way a MAUI
    /// <c>CollectionView</c> reads its <c>ItemsSource</c> (<c>IList.this[int]</c>) while it binds cells. Realm keeps one
    /// live result, as a bound <c>ItemsSource</c> does, and looks rows up in it; sqlite-net-pcl loads the same rows into a
    /// <c>List</c> and indexes that, which is what a page bound to sqlite-net data does.
    /// </summary>
    /// <remarks>
    /// The categories follow what MAUI does per cell. "Bind" looks a row up once and reads the bound properties (Android).
    /// "Template + bind" looks it up twice and reads only the second object (iOS, which picks the cell template from the
    /// first lookup; Android with a <c>DataTemplateSelector</c>). "One property" reads a single column per row, and
    /// "Lookup only" reads none; neither should pay for the read cache.
    /// </remarks>
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory, BenchmarkLogicalGroupRule.ByParams)]
    public class IndexedReadComparison : ComparisonBase
    {
        private IRealmCollection<RealmItem> _bound = null!;

        protected override void OnSetup() => _bound = _realm.All<RealmItem>().OrderByDescending(i => i.CreatedAt).AsRealmCollection();

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: indexer, read every column")]
        [BenchmarkCategory("Bind")]
        public long PluginMauiRealm_Bind()
        {
            var list = _bound;
            var count = list.Count;
            long sum = 0;
            for (var i = 0; i < count; i++)
            {
                sum += Operations.Touch(list[i]);
            }

            return sum;
        }

        [Benchmark(Description = "sqlite-net-pcl: ToList, indexer, read every column")]
        [BenchmarkCategory("Bind")]
        public long SqliteNetPcl_Bind()
        {
            var list = LoadSqliteNet();
            long sum = 0;
            for (var i = 0; i < list.Count; i++)
            {
                sum += Operations.Touch(list[i]);
            }

            return sum;
        }

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: indexer twice, read every column of the second")]
        [BenchmarkCategory("Template + bind")]
        public long PluginMauiRealm_TemplateAndBind()
        {
            var list = _bound;
            var count = list.Count;
            long sum = 0;
            for (var i = 0; i < count; i++)
            {
                var template = list[i];
                sum += Operations.Touch(list[i]) + (template is null ? 0 : 1);
            }

            return sum;
        }

        [Benchmark(Description = "sqlite-net-pcl: ToList, indexer twice, read every column of the second")]
        [BenchmarkCategory("Template + bind")]
        public long SqliteNetPcl_TemplateAndBind()
        {
            var list = LoadSqliteNet();
            long sum = 0;
            for (var i = 0; i < list.Count; i++)
            {
                var template = list[i];
                sum += Operations.Touch(list[i]) + (template is null ? 0 : 1);
            }

            return sum;
        }

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: indexer, read one column")]
        [BenchmarkCategory("One property")]
        public long PluginMauiRealm_OneProperty()
        {
            var list = _bound;
            var count = list.Count;
            long sum = 0;
            for (var i = 0; i < count; i++)
            {
                sum += list[i].Title.Length;
            }

            return sum;
        }

        [Benchmark(Description = "sqlite-net-pcl: ToList, indexer, read one column")]
        [BenchmarkCategory("One property")]
        public long SqliteNetPcl_OneProperty()
        {
            var list = LoadSqliteNet();
            long sum = 0;
            for (var i = 0; i < list.Count; i++)
            {
                sum += list[i].Title.Length;
            }

            return sum;
        }

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: indexer, no reads")]
        [BenchmarkCategory("Lookup only")]
        public long PluginMauiRealm_LookupOnly()
        {
            var list = _bound;
            var count = list.Count;
            long sum = 0;
            for (var i = 0; i < count; i++)
            {
                sum += list[i] is null ? 0 : 1;
            }

            return sum;
        }

        [Benchmark(Description = "sqlite-net-pcl: ToList, indexer, no reads")]
        [BenchmarkCategory("Lookup only")]
        public long SqliteNetPcl_LookupOnly()
        {
            var list = LoadSqliteNet();
            long sum = 0;
            for (var i = 0; i < list.Count; i++)
            {
                sum += list[i] is null ? 0 : 1;
            }

            return sum;
        }

        private List<SqliteItem> LoadSqliteNet() => _net.Table<SqliteItem>().OrderByDescending(i => i.CreatedAt).ToList();
    }
}
