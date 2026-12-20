using System.Collections.Generic;
using System.Linq;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Realms;

namespace PerformanceTests.Comparison
{
    /// <summary>
    /// <see cref="IndexedReadComparison"/> with the <c>CollectionView</c> bound to a list property instead of a query:
    /// every row, newest first, read through the list indexer. Realm binds one live <see cref="RealmItemList.Items"/>;
    /// sqlite-net-pcl keeps the list as a join table ordered by position and loads its rows into a <c>List</c>, which
    /// is what a page bound to sqlite-net data does. The categories are those of <see cref="IndexedReadComparison"/>.
    /// </summary>
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory, BenchmarkLogicalGroupRule.ByParams)]
    public class ListIndexedReadComparison : ComparisonBase
    {
        private const string LoadListSql =
            "SELECT Item.* FROM ItemListEntry JOIN Item ON Item.Id = ItemListEntry.ItemId ORDER BY ItemListEntry.Position";

        private IRealmCollection<RealmItem> _bound = null!;

        protected override void OnSetup()
        {
            _bound = _realm.Write(() =>
            {
                var list = _realm.Add(new RealmItemList { Id = 1 });
                foreach (var item in _realm.All<RealmItem>().OrderByDescending(i => i.CreatedAt))
                {
                    list.Items.Add(item);
                }

                return list.Items.AsRealmCollection();
            });

            _net.Execute("CREATE TABLE ItemListEntry (Position INTEGER NOT NULL PRIMARY KEY, ItemId INTEGER NOT NULL)");
            _net.Execute("INSERT INTO ItemListEntry (ItemId) SELECT Id FROM Item ORDER BY CreatedAt DESC");
            Checkpoint(_net);
        }

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: list indexer, read every column")]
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

        [Benchmark(Description = "sqlite-net-pcl: list query, indexer, read every column")]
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

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: list indexer twice, read every column of the second")]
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

        [Benchmark(Description = "sqlite-net-pcl: list query, indexer twice, read every column of the second")]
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

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: list indexer, read one column")]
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

        [Benchmark(Description = "sqlite-net-pcl: list query, indexer, read one column")]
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

        [Benchmark(Baseline = true, Description = "Plugin.Maui.Realm: list indexer, no reads")]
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

        [Benchmark(Description = "sqlite-net-pcl: list query, indexer, no reads")]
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

        private List<SqliteItem> LoadSqliteNet() => _net.Query<SqliteItem>(LoadListSql);
    }
}
