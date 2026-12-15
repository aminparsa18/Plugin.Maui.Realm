////////////////////////////////////////////////////////////////////////////
//
// Copyright 2026 Realm Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Realms.Exceptions;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// Staleness tests for the read cache (ObjectReadCache): every test reads a property first (which fills the cache when
/// there is one), changes the row through some path, and checks that the next read sees the change, or throws when
/// the object is gone. They pass without a cache too; they exist to catch a missed invalidation.
/// </summary>
[Preserve(AllMembers = true)]
public class ObjectReadCacheTests : RealmInstanceTest
{
    [Fact]
    public void SetThroughSameAccessor_IsVisible()
    {
        var obj = Seed();
        ReadAll(obj);

        _realm.Write(() =>
        {
            obj.Int = 2;
            Assert.Equal(2, obj.Int);
            obj.Str = "two";
            obj.Dbl = 2.5;
            obj.Dec = 2.25m;
            obj.Mixed = "mixed2";
            obj.Date = new DateTimeOffset(2002, 2, 2, 0, 0, 0, TimeSpan.Zero);
            obj.Flag = false;
            obj.NullableInt = null;
            obj.Str2 = null;
        });

        Assert.Equal(2, obj.Int);
        Assert.Equal("two", obj.Str);
        Assert.Equal(2.5, obj.Dbl);
        Assert.Equal(2.25m, obj.Dec);
        Assert.Equal("mixed2", obj.Mixed.AsString());
        Assert.Equal(new DateTimeOffset(2002, 2, 2, 0, 0, 0, TimeSpan.Zero), obj.Date);
        Assert.False(obj.Flag);
        Assert.Null(obj.NullableInt);
        Assert.Null(obj.Str2);
    }

    [Fact]
    public void SetThroughOtherAccessorOfSameRow_IsVisible()
    {
        var obj = Seed();
        var other = _realm.Find<CacheTestObject>(1L)!;
        ReadAll(obj);
        ReadAll(other);

        _realm.Write(() => other.Int = 2);
        Assert.Equal(2, obj.Int);

        _realm.Write(() => obj.Str = "two");
        Assert.Equal("two", other.Str);
    }

    [Fact]
    public void SetThroughDynamicApi_IsVisible()
    {
        var obj = Seed();
        ReadAll(obj);

        _realm.Write(() =>
        {
            obj.DynamicApi.Set(nameof(CacheTestObject.Int), 3);
            Assert.Equal(3, obj.Int);
            obj.DynamicApi.Set(nameof(CacheTestObject.Str), "three");
        });

        Assert.Equal(3, obj.Int);
        Assert.Equal("three", obj.Str);

        var dynamicObj = _realm.DynamicApi.Find(nameof(CacheTestObject), 1L)!;
        Assert.Equal(3, dynamicObj.DynamicApi.Get<int>(nameof(CacheTestObject.Int)));
        _realm.Write(() => dynamicObj.DynamicApi.Set(nameof(CacheTestObject.Int), 4));
        Assert.Equal(4, obj.Int);
    }

    [Fact]
    public void AddWithUpdate_IsVisible()
    {
        var obj = Seed();
        ReadAll(obj);

        _realm.Write(() => _realm.Add(new CacheTestObject { Id = 1, Int = 5, Str = "five", Dbl = 5.5 }, update: true));

        Assert.Equal(5, obj.Int);
        Assert.Equal("five", obj.Str);
        Assert.Equal(5.5, obj.Dbl);
    }

    [Fact]
    public void RealmIntegerIncrement_IsVisible()
    {
        var obj = Seed();
        Assert.Equal(10, (int)obj.Counter);

        _realm.Write(() => obj.Counter.Increment());
        Assert.Equal(11, (int)obj.Counter);

        _realm.Write(() =>
        {
            obj.Counter.Increment(5);
            Assert.Equal(16, (int)obj.Counter);
        });

        Assert.Equal(16, (int)obj.Counter);
    }

    [Fact]
    public void Remove_LaterReadsThrow()
    {
        var obj = Seed();
        var other = _realm.Find<CacheTestObject>(1L)!;
        ReadAll(obj);
        ReadAll(other);

        _realm.Write(() => _realm.Remove(obj));

        Assert.False(obj.IsValid);
        Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Int);
        Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Str);
        Assert.Throws<RealmInvalidObjectException>(() => _ = other.Int);
        Assert.Throws<RealmInvalidObjectException>(() => _ = other.Str);
    }

    [Fact]
    public void RemoveInsideTransaction_ReadInSameTransactionThrows()
    {
        var obj = Seed();
        ReadAll(obj);

        _realm.Write(() =>
        {
            _ = obj.Int;
            _realm.Remove(obj);
            Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Int);
        });
    }

    [Fact]
    public void RemoveAll_LaterReadsThrow()
    {
        var obj = Seed();
        var obj2 = Seed(2);
        ReadAll(obj);
        ReadAll(obj2);

        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Int);
        Assert.Throws<RealmInvalidObjectException>(() => _ = obj2.Str);
    }

    [Fact]
    public void RemoveRange_LaterReadsThrow()
    {
        var obj = Seed();
        var obj2 = Seed(2);
        var keep = Seed(3);
        ReadAll(obj);
        ReadAll(obj2);
        ReadAll(keep);

        _realm.Write(() => _realm.RemoveRange(_realm.All<CacheTestObject>().Where(o => o.Id < 3)));

        Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Int);
        Assert.Throws<RealmInvalidObjectException>(() => _ = obj2.Int);
        Assert.Equal(3, keep.Int);
    }

    [Fact]
    public void RemovedByAnotherThread_ReadAfterRefreshThrows()
    {
        var obj = Seed();
        ReadAll(obj);

        RunOnOtherThread(r => r.Write(() => r.Remove(r.Find<CacheTestObject>(1L)!)));
        _realm.Refresh();

        Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Int);
    }

    [Fact]
    public void ReplacedEmbeddedObject_OldAccessorThrows()
    {
        var obj = Seed();
        var oldChild = obj.Child!;
        Assert.Equal(7, oldChild.Value);
        Assert.Equal("child", oldChild.Name);

        _realm.Write(() => obj.Child = new CacheTestEmbedded { Value = 8, Name = "new child" });

        Assert.Throws<RealmInvalidObjectException>(() => _ = oldChild.Value);
        Assert.Equal(8, obj.Child!.Value);
        Assert.Equal("new child", obj.Child.Name);
    }

    [Fact]
    public void EmbeddedObjectSet_IsVisible()
    {
        var obj = Seed();
        var child = obj.Child!;
        Assert.Equal(7, child.Value);

        _realm.Write(() => obj.Child!.Value = 9);

        Assert.Equal(9, child.Value);
    }

    [Fact]
    public void RemovingParent_CascadesToEmbeddedAccessor()
    {
        var obj = Seed();
        var child = obj.Child!;
        Assert.Equal(7, child.Value);

        _realm.Write(() => _realm.Remove(obj));

        Assert.Throws<RealmInvalidObjectException>(() => _ = child.Value);
    }

    [Fact]
    public void Rollback_RestoresOldValue()
    {
        var obj = Seed();
        ReadAll(obj);

        using (var transaction = _realm.BeginWrite())
        {
            obj.Int = 2;
            obj.Str = "two";
            Assert.Equal(2, obj.Int);
            Assert.Equal("two", obj.Str);
            transaction.Rollback();
        }

        Assert.Equal(1, obj.Int);
        Assert.Equal("one", obj.Str);
    }

    [Fact]
    public void DisposeWithoutCommit_RestoresOldValue()
    {
        var obj = Seed();
        ReadAll(obj);

        using (_realm.BeginWrite())
        {
            obj.Int = 2;
            Assert.Equal(2, obj.Int);
        }

        Assert.Equal(1, obj.Int);
    }

    [Fact]
    public void ExceptionInsideWrite_RestoresOldValue()
    {
        var obj = Seed();
        ReadAll(obj);

        Assert.Throws<InvalidOperationException>(() => _realm.Write(() =>
        {
            obj.Int = 2;
            obj.Str = "two";
            Assert.Equal(2, obj.Int);
            throw new InvalidOperationException("roll back");
        }));

        Assert.Equal(1, obj.Int);
        Assert.Equal("one", obj.Str);
    }

    [Fact]
    public void RollbackOfAdd_NewObjectInvalid()
    {
        Seed();
        CacheTestObject added = null!;
        using (var transaction = _realm.BeginWrite())
        {
            added = _realm.Add(new CacheTestObject { Id = 2, Int = 22 });
            Assert.Equal(22, added.Int);
            transaction.Rollback();
        }

        Assert.False(added.IsValid);
        Assert.Throws<RealmInvalidObjectException>(() => _ = added.Int);
    }

    [Fact]
    public void RollbackOfRemove_ObjectReadableAgain()
    {
        var obj = Seed();
        ReadAll(obj);

        using (var transaction = _realm.BeginWrite())
        {
            _realm.Remove(_realm.Find<CacheTestObject>(1L)!);
            Assert.Throws<RealmInvalidObjectException>(() => _ = obj.Int);
            transaction.Rollback();
        }

        // The accessor that saw the removal stays invalid (as it does without a cache); a fresh one reads the row.
        Assert.Equal(1, _realm.Find<CacheTestObject>(1L)!.Int);
    }

    [Fact]
    public void CommitOnOtherThread_VisibleAfterRefresh()
    {
        var obj = Seed();
        ReadAll(obj);

        RunOnOtherThread(r => r.Write(() =>
        {
            var o = r.Find<CacheTestObject>(1L)!;
            o.Int = 2;
            o.Str = "two";
        }));

        _realm.Refresh();

        Assert.Equal(2, obj.Int);
        Assert.Equal("two", obj.Str);
    }

    [Fact]
    public void CommitOnOtherThreadToOtherTable_LeavesValuesCorrect()
    {
        var obj = Seed();
        ReadAll(obj);

        RunOnOtherThread(r => r.Write(() => r.Add(new IntPropertyObject { Int = 99 })));
        _realm.Refresh();

        Assert.Equal(1, obj.Int);
        Assert.Equal("one", obj.Str);

        RunOnOtherThread(r => r.Write(() => r.Find<CacheTestObject>(1L)!.Int = 3));
        _realm.Refresh();

        Assert.Equal(3, obj.Int);
    }

    [Fact]
    public void Autorefresh_IsVisible()
    {
        TestHelpers.RunAsyncTest(async () =>
        {
            var obj = Seed();
            ReadAll(obj);

            await Task.Run(() =>
            {
                using var r = GetRealm(_configuration);
                r.Write(() => r.Find<CacheTestObject>(1L)!.Int = 2);
            });

            await TestHelpers.WaitForConditionAsync(() => obj.Int == 2, errorMessage: "The live object never showed the other thread's commit.");
            Assert.Equal(2, obj.Int);
        });
    }

    [Fact]
    public void BeginWrite_AdvancesToLatestVersion()
    {
        var obj = Seed();
        ReadAll(obj);

        RunOnOtherThread(r => r.Write(() => r.Find<CacheTestObject>(1L)!.Int = 2));

        _ = obj.Int;
        _realm.Write(() =>
        {
            Assert.Equal(2, obj.Int);
            obj.Int++;
        });

        Assert.Equal(3, obj.Int);
    }

    [Fact]
    public void PropertyChangedHandler_SeesNewValue()
    {
        var obj = Seed();
        ReadAll(obj);

        var seen = new List<int>();
        PropertyChangedEventHandler handler = (_, e) =>
        {
            if (e.PropertyName == nameof(CacheTestObject.Int))
            {
                seen.Add(obj.Int);
            }
        };
        obj.PropertyChanged += handler;

        try
        {
            RunOnOtherThread(r => r.Write(() => r.Find<CacheTestObject>(1L)!.Int = 2));
            _ = obj.Int;
            _realm.Refresh();

            RunOnOtherThread(r => r.Write(() => r.Find<CacheTestObject>(1L)!.Int = 3));
            _ = obj.Int;
            _realm.Refresh();

            Assert.Equal(new[] { 2, 3 }, seen);
        }
        finally
        {
            obj.PropertyChanged -= handler;
        }
    }

    [Fact]
    public void PropertyChangedHandler_LocalCommit_SeesNewValue()
    {
        var obj = Seed();
        ReadAll(obj);

        var seen = new List<string?>();
        PropertyChangedEventHandler handler = (_, e) =>
        {
            if (e.PropertyName == nameof(CacheTestObject.Str))
            {
                seen.Add(obj.Str);
            }
        };
        obj.PropertyChanged += handler;
        _realm.Refresh();

        try
        {
            _realm.Write(() => obj.Str = "two");
            _realm.Refresh();

            Assert.Equal(new[] { "two" }, seen);
        }
        finally
        {
            obj.PropertyChanged -= handler;
        }
    }

    [Fact]
    public void CollectionNotificationCallback_SeesNewValue()
    {
        var obj = Seed();
        ReadAll(obj);

        var query = _realm.All<CacheTestObject>();
        var seen = new List<int>();
        using var token = query.SubscribeForNotifications((sender, changes) =>
        {
            if (changes != null)
            {
                seen.Add(obj.Int);
                seen.Add(sender.First().Int);
            }
        });
        _realm.Refresh();

        RunOnOtherThread(r => r.Write(() => r.Find<CacheTestObject>(1L)!.Int = 2));
        _ = obj.Int;
        _realm.Refresh();

        Assert.Equal(new[] { 2, 2 }, seen);
    }

    [Fact]
    public void TwoInstancesOnSameThread_OtherInstanceCommitVisibleAfterRefresh()
    {
        var obj = Seed();
        ReadAll(obj);

        var second = GetRealm(_configuration);
        var secondObj = second.Find<CacheTestObject>(1L)!;
        ReadAll(secondObj);

        second.Write(() => secondObj.Int = 2);
        Assert.Equal(2, secondObj.Int);

        _realm.Refresh();
        Assert.Equal(2, obj.Int);

        _realm.Write(() => obj.Str = "from first");
        second.Refresh();
        Assert.Equal("from first", secondObj.Str);
    }

    [Fact]
    public void Migration_ReadsAfterWritesInCallbackAreCurrent()
    {
        var path = Guid.NewGuid().ToString();
        var v1 = new RealmConfiguration(path) { Schema = new[] { typeof(CacheTestObject), typeof(CacheTestEmbedded), typeof(CacheTestTarget) } };
        using (var realm = GetRealm(v1))
        {
            realm.Write(() => realm.Add(new CacheTestObject { Id = 1, Int = 1, Str = "one" }));
        }

        var inCallback = new List<object?>();
        var v2 = new RealmConfiguration(path)
        {
            Schema = new[] { typeof(CacheTestObject), typeof(CacheTestEmbedded), typeof(CacheTestTarget) },
            SchemaVersion = 2,
            MigrationCallback = (migration, _) =>
            {
                var newObj = migration.NewRealm.All<CacheTestObject>().Single();
                inCallback.Add(newObj.Int);
                newObj.Int = 5;
                inCallback.Add(newObj.Int);
                newObj.DynamicApi.Set(nameof(CacheTestObject.Str), "migrated");
                inCallback.Add(newObj.Str);

                var dynamicObj = migration.NewRealm.DynamicApi.All(nameof(CacheTestObject)).Single();
                dynamicObj.DynamicApi.Set(nameof(CacheTestObject.Int), 6);
                inCallback.Add(newObj.Int);
            },
        };

        var migrated = GetRealm(v2);
        var obj = migrated.All<CacheTestObject>().Single();

        Assert.Equal(new object?[] { 1, 5, "migrated", 6 }, inCallback);
        Assert.Equal(6, obj.Int);
        Assert.Equal("migrated", obj.Str);
    }

    [Fact]
    public void DisposedRealm_ReadThrows()
    {
        var realm = GetRealm(_configuration);
        var obj = Seed(1, realm);
        ReadAll(obj);

        realm.Dispose();

        Assert.Throws<RealmClosedException>(() => _ = obj.Int);
        Assert.Throws<RealmClosedException>(() => _ = obj.Str);
    }

    [Fact]
    public void DisposeAndReopenOnSameThread_NewAccessorsReadCurrentValues()
    {
        var config = new RealmConfiguration(Guid.NewGuid().ToString());
        var first = GetRealm(config);
        var obj = Seed(1, first);
        ReadAll(obj);
        first.Dispose();

        // Reopening recycles core's table accessors; reads through new accessors must see current data.
        for (var i = 0; i < 3; i++)
        {
            var realm = GetRealm(config);
            var again = realm.Find<CacheTestObject>(1L)!;
            Assert.Equal(1 + i, again.Int);
            realm.Write(() => again.Int++);
            Assert.Equal(2 + i, again.Int);
            Assert.Throws<RealmClosedException>(() => _ = obj.Int);
            realm.Dispose();
        }
    }

    [Fact]
    public void FrozenObject_KeepsItsVersion()
    {
        var obj = Seed();
        ReadAll(obj);
        var frozen = Freeze(obj);
        ReadAll(frozen);

        _realm.Write(() =>
        {
            obj.Int = 2;
            obj.Str = "two";
        });

        Assert.Equal(1, frozen.Int);
        Assert.Equal("one", frozen.Str);
        Assert.Equal(2, obj.Int);
        Assert.Equal("two", obj.Str);

        var frozenAgain = Freeze(obj);
        Assert.Equal(2, frozenAgain.Int);
    }

    [Fact]
    public void ReadFromOtherThread_StillThrows()
    {
        var obj = Seed();
        ReadAll(obj);

        Exception? caught = null;
        var thread = new Thread(() => caught = Record.Exception(() => _ = obj.Int));
        thread.Start();
        thread.Join();

        var ex = Assert.IsType<RealmException>(caught);
        Assert.Contains("incorrect thread", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RealmValueProperty_ChangingKind_IsVisible()
    {
        var obj = Seed();
        Assert.Equal("mixed", obj.Mixed.AsString());

        _realm.Write(() => obj.Mixed = 42);
        Assert.Equal(42, obj.Mixed.AsInt32());

        _realm.Write(() => obj.Mixed = new List<RealmValue> { 1, "two" });
        Assert.Equal(RealmValueType.List, obj.Mixed.Type);
        Assert.Equal(2, obj.Mixed.AsList().Count);

        var target = _realm.Write(() => _realm.Add(new IntPropertyObject { Int = 77 }));
        _realm.Write(() => obj.Mixed = target);
        Assert.Equal(77, obj.Mixed.As<IntPropertyObject>().Int);

        _realm.Write(() => target.Int = 78);
        Assert.Equal(78, obj.Mixed.As<IntPropertyObject>().Int);

        _realm.Write(() => obj.Mixed = RealmValue.Null);
        Assert.Equal(RealmValueType.Null, obj.Mixed.Type);
    }

    [Fact]
    public void StringReads_ReturnEqualValuesAcrossWrites()
    {
        var obj = Seed();
        var first = obj.Str;
        var second = obj.Str;
        Assert.Equal(first, second);

        _realm.Write(() => obj.Str = "changed");
        Assert.Equal("changed", obj.Str);

        _realm.Write(() => obj.Str = string.Empty);
        Assert.Equal(string.Empty, obj.Str);
    }

    [Fact]
    public void ByteArray_IsNotShared()
    {
        var obj = Seed();
        var bytes = obj.Bytes!;
        bytes[0] = 99;

        Assert.Equal(new byte[] { 1, 2, 3 }, obj.Bytes);
    }

    [Fact]
    public void LinkAndListReads_FollowChanges()
    {
        var obj = Seed();
        var target = _realm.Write(() => _realm.Add(new CacheTestTarget { Int = 5 }));
        Assert.Null(obj.Link);
        Assert.Empty(obj.Ints);

        _realm.Write(() =>
        {
            obj.Link = target;
            obj.Ints.Add(1);
        });

        Assert.Equal(5, obj.Link!.Int);
        Assert.Equal(new[] { 1 }, obj.Ints);

        _realm.Write(() => _realm.Remove(target));
        Assert.Null(obj.Link);
    }

    [Fact]
    public void ManyObjectsReadInLoop_ThenBulkUpdate_AllCurrent()
    {
        _realm.Write(() =>
        {
            for (var i = 0; i < 200; i++)
            {
                _realm.Add(new CacheTestObject { Id = i, Int = i, Str = $"s{i}" });
            }
        });

        var objects = _realm.All<CacheTestObject>().OrderBy(o => o.Id).ToList();
        Assert.Equal(Enumerable.Range(0, 200), objects.Select(o => o.Int));

        _realm.Write(() =>
        {
            foreach (var o in objects)
            {
                o.Int += 1000;
                o.Str += "!";
            }
        });

        Assert.Equal(Enumerable.Range(1000, 200), objects.Select(o => o.Int));
        Assert.Equal(Enumerable.Range(0, 200).Select(i => $"s{i}!"), objects.Select(o => o.Str));
    }

    [Fact]
    public void AlternatingReadsOfTwoObjects_StayCurrent()
    {
        var a = Seed(1);
        var b = Seed(2);
        for (var i = 0; i < 3; i++)
        {
            Assert.Equal(1 + (i * 10), a.Int);
            Assert.Equal(2 + (i * 10), b.Int);
            Assert.Equal(1 + (i * 10), a.Int);
            Assert.Equal("s2", b.Str);
            _realm.Write(() =>
            {
                a.Int += 10;
                b.Int += 10;
            });
        }
    }

    [Fact]
    public void ReadsAcrossMoreObjectsThanEntries_StayCurrent()
    {
        var objects = Enumerable.Range(1, 5).Select(i => Seed(i)).ToArray();
        for (var round = 0; round < 3; round++)
        {
            foreach (var o in objects)
            {
                Assert.Equal((int)o.Id + (round * 100), o.Int);
                Assert.Equal((int)o.Id + (round * 100), o.Int);
            }

            foreach (var o in objects.Reverse())
            {
                ReadAll(o);
            }

            _realm.Write(() =>
            {
                foreach (var o in objects)
                {
                    o.Int += 100;
                }
            });
        }
    }

    [Fact]
    public void SingleReadPerObject_ThenWrite_IsCurrent()
    {
        var a = Seed(1);
        var b = Seed(2);
        Assert.Equal(1, a.Int);
        Assert.Equal(2, b.Int);
        Assert.Equal("one", a.Str);

        _realm.Write(() => a.Str = "changed");

        Assert.Equal("changed", a.Str);
        Assert.Equal("changed", a.Str);
    }

    [Fact]
    public void ObjectsOfTwoRealmsOnOneThread_DoNotMix()
    {
        var a = Seed(1);
        ReadAll(a);

        var otherConfig = new RealmConfiguration(Guid.NewGuid().ToString());
        var other = GetRealm(otherConfig);
        var b = Seed(1, other);
        other.Write(() => b.Int = 50);
        ReadAll(b);

        Assert.Equal(1, a.Int);
        Assert.Equal(50, b.Int);
        Assert.Equal(1, a.Int);

        other.Dispose();
        Assert.Throws<RealmClosedException>(() => _ = b.Int);
        Assert.Equal(1, a.Int);
        Assert.Equal("one", a.Str);
    }

    // Enumerating results fills the cache while it materializes a row once the previous row was read twice
    // (RealmResults.GetValueForEnumerator). The tests below read every row twice so that path is taken from the
    // second row on, and compare with values computed without Realm.
    [Fact]
    public void Enumerate_ReadingEveryRowTwice_ValuesCorrect()
    {
        var target = _realm.Write(() => _realm.Add(new CacheTestTarget { Int = 99 }));
        _realm.Write(() =>
        {
            for (var i = 0; i < 50; i++)
            {
                _realm.Add(new CacheTestObject
                {
                    Id = i,
                    Int = i,
                    NullableInt = i % 3 == 0 ? null : i,
                    Str = i % 4 == 0 ? null : $"s{i}",
                    Str2 = $"t{i}",
                    Dbl = i + 0.5,
                    Dec = i + 0.25m,
                    Flag = i % 2 == 0,
                    Date = new DateTimeOffset(2000 + i, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    Mixed = (i % 5) switch
                    {
                        0 => i,
                        1 => $"m{i}",
                        2 => target,
                        3 => new byte[] { (byte)i },
                        _ => RealmValue.Null,
                    },
                    Counter = i * 2,
                    Bytes = new[] { (byte)i },
                });
            }
        });

        var seen = 0;
        foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            for (var pass = 0; pass < 2; pass++)
            {
                var i = (int)o.Id;
                Assert.Equal(i, o.Int);
                Assert.Equal(i % 3 == 0 ? null : i, o.NullableInt);
                Assert.Equal(i % 4 == 0 ? null : $"s{i}", o.Str);
                Assert.Equal($"t{i}", o.Str2);
                Assert.Equal(i + 0.5, o.Dbl);
                Assert.Equal(i + 0.25m, o.Dec);
                Assert.Equal(i % 2 == 0, o.Flag);
                Assert.Equal(new DateTimeOffset(2000 + i, 1, 1, 0, 0, 0, TimeSpan.Zero), o.Date);
                Assert.Equal(i * 2, (int)o.Counter);
                Assert.Equal(new[] { (byte)i }, o.Bytes);
                switch (i % 5)
                {
                    case 0: Assert.Equal(i, o.Mixed.AsInt32()); break;
                    case 1: Assert.Equal($"m{i}", o.Mixed.AsString()); break;
                    case 2: Assert.Equal(99, o.Mixed.AsRealmObject<CacheTestTarget>().Int); break;
                    case 3: Assert.Equal(new[] { (byte)i }, o.Mixed.AsData()); break;
                    default: Assert.Equal(RealmValueType.Null, o.Mixed.Type); break;
                }
            }

            seen++;
        }

        Assert.Equal(50, seen);
    }

    [Fact]
    public void Enumerate_RowChangedAfterMaterialization_ReadIsCurrent()
    {
        SeedRows(10);

        var objects = new List<CacheTestObject>();
        foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            objects.Add(o);

            // The row is materialized (and, from the second row on, cached) before this write.
            var id = o.Id;
            RunOnOtherThread(r => r.Write(() => r.Find<CacheTestObject>(id)!.Int += 100));
            _realm.Refresh();

            Assert.Equal((int)o.Id + 100, o.Int);
            Assert.Equal((int)o.Id + 100, o.Int);
            Assert.Equal($"s{o.Id}", o.Str);
        }

        Assert.Equal(10, objects.Count);
    }

    [Fact]
    public void Enumerate_LocalWriteAfterMaterialization_ReadIsCurrent()
    {
        SeedRows(10);
        var accessors = _realm.All<CacheTestObject>().OrderBy(o => o.Id).ToList();

        foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            // o was materialized (and, from the second row on, cached) before this write through another accessor.
            _realm.Write(() => accessors[(int)o.Id].Str = $"changed{o.Id}");

            Assert.Equal($"changed{o.Id}", o.Str);
            Assert.Equal($"changed{o.Id}", o.Str);
            Assert.Equal((int)o.Id, o.Int);
        }
    }

    [Fact]
    public void Enumerate_RowDeletedDuringEnumeration_SameResultWithAndWithoutPrefetch()
    {
        CacheTestObject?[] Enumerate(int readsPerRow)
        {
            _realm.Write(() => _realm.RemoveAll<CacheTestObject>());
            SeedRows(8);

            var items = new List<CacheTestObject?>();
            foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
            {
                items.Add(o);
                if (o is null || !o.IsValid)
                {
                    continue;
                }

                for (var r = 0; r < readsPerRow; r++)
                {
                    Assert.Equal((int)o.Id, o.Int);
                }

                if (o.Id == 2)
                {
                    RunOnOtherThread(r => r.Write(() => r.Remove(r.Find<CacheTestObject>(4L)!)));
                    _realm.Refresh();
                }
            }

            return items.ToArray();
        }

        var plain = Enumerate(readsPerRow: 1).Select(o => o?.IsValid == true).ToArray();
        var prefetched = Enumerate(readsPerRow: 2).Select(o => o?.IsValid == true).ToArray();
        Assert.Equal(plain, prefetched);
        Assert.False(prefetched[4]);
    }

    [Fact]
    public void Enumerate_InsideWriteTransaction_ReadsAreCurrent()
    {
        SeedRows(10);

        _realm.Write(() =>
        {
            foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
            {
                Assert.Equal((int)o.Id, o.Int);
                o.Int += 1;
                Assert.Equal((int)o.Id + 1, o.Int);
                Assert.Equal((int)o.Id + 1, o.Int);
            }
        });

        foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            Assert.Equal((int)o.Id + 1, o.Int);
            Assert.Equal((int)o.Id + 1, o.Int);
        }
    }

    [Fact]
    public void Enumerate_Frozen_ReadsTheFrozenVersion()
    {
        SeedRows(10);
        var frozen = _realm.All<CacheTestObject>().OrderBy(o => o.Id).Freeze();
        _realm.Write(() =>
        {
            foreach (var o in _realm.All<CacheTestObject>())
            {
                o.Int = -1;
            }
        });

        var count = 0;
        foreach (var o in frozen)
        {
            Assert.Equal((int)o.Id, o.Int);
            Assert.Equal($"s{o.Id}", o.Str);
            Assert.Equal((int)o.Id, o.Int);
            count++;
        }

        Assert.Equal(10, count);
    }

    [Fact]
    public void Enumerate_TwoInterleavedEnumerations_ValuesCorrect()
    {
        SeedRows(20);
        var query = _realm.All<CacheTestObject>().OrderBy(o => o.Id);
        var descending = _realm.All<CacheTestObject>().OrderByDescending(o => o.Id);

        foreach (var (a, b) in query.AsEnumerable().Zip(descending.AsEnumerable()))
        {
            Assert.Equal((int)a.Id, a.Int);
            Assert.Equal((int)b.Id, b.Int);
            Assert.Equal($"s{a.Id}", a.Str);
            Assert.Equal($"s{b.Id}", b.Str);
            Assert.Equal(19 - a.Id, b.Id);
        }
    }

    [Fact]
    public void Enumerate_CurrentReadTwice_ReturnsSameRow()
    {
        SeedRows(5);
        using var enumerator = _realm.All<CacheTestObject>().OrderBy(o => o.Id).GetEnumerator();
        var expected = 0;
        while (enumerator.MoveNext())
        {
            var first = enumerator.Current;
            Assert.Equal(expected, first.Int);
            Assert.Equal(expected, first.Int);
            var second = enumerator.Current;
            Assert.Equal(expected, second.Int);
            Assert.Equal($"s{expected}", second.Str);
            Assert.Equal(first, second);
            expected++;
        }

        Assert.Equal(5, expected);
    }

    [Fact]
    public void Enumerate_RealmDisposedDuringEnumeration_StopsAndReadsThrow()
    {
        SeedRows(5);
        var realm = GetRealm(_configuration);
        var seen = new List<CacheTestObject>();
        foreach (var o in realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            seen.Add(o);
            _ = o.Int;
            _ = o.Int;
            if (o.Id == 2)
            {
                realm.Dispose();
            }
        }

        Assert.Equal(3, seen.Count);
        Assert.Throws<RealmClosedException>(() => _ = seen[2].Int);
    }

    private void SeedRows(int count)
    {
        _realm.Write(() =>
        {
            for (var i = 0; i < count; i++)
            {
                _realm.Add(new CacheTestObject { Id = i, Int = i, Str = $"s{i}" });
            }
        });
    }

    private static void ReadAll(CacheTestObject obj)
    {
        _ = obj.Int;
        _ = obj.NullableInt;
        _ = obj.Str;
        _ = obj.Str2;
        _ = obj.Dbl;
        _ = obj.Dec;
        _ = obj.Flag;
        _ = obj.Date;
        _ = obj.Mixed;
        _ = obj.Counter;
    }

    private CacheTestObject Seed(long id = 1, Realm? realm = null)
    {
        realm ??= _realm;
        return realm.Write(() => realm.Add(new CacheTestObject
        {
            Id = id,
            Int = (int)id,
            NullableInt = 100,
            Str = id == 1 ? "one" : $"s{id}",
            Str2 = "second",
            Dbl = 1.5,
            Dec = 1.25m,
            Flag = true,
            Date = new DateTimeOffset(2001, 1, 1, 0, 0, 0, TimeSpan.Zero),
            Mixed = "mixed",
            Counter = 10,
            Bytes = new byte[] { 1, 2, 3 },
            Child = new CacheTestEmbedded { Value = 7, Name = "child" },
        }));
    }

    private void RunOnOtherThread(Action<Realm> action)
    {
        Exception? caught = null;
        var config = _configuration;
        var thread = new Thread(() =>
        {
            try
            {
                using var r = Realm.GetInstance(config);
                action(r);
            }
            catch (Exception ex)
            {
                caught = ex;
            }
        });
        thread.Start();
        thread.Join();
        if (caught != null)
        {
            throw new InvalidOperationException("The background write failed.", caught);
        }
    }
}

public partial class CacheTestObject : IRealmObject
{
    [PrimaryKey]
    public partial long Id { get; set; }

    public partial int Int { get; set; }

    public partial int? NullableInt { get; set; }

    public partial string? Str { get; set; }

    public partial string? Str2 { get; set; }

    public partial double Dbl { get; set; }

    public partial decimal Dec { get; set; }

    public partial bool Flag { get; set; }

    public partial DateTimeOffset Date { get; set; }

    public partial RealmValue Mixed { get; set; }

    public partial RealmInteger<int> Counter { get; set; }

    public partial byte[]? Bytes { get; set; }

    public partial CacheTestEmbedded? Child { get; set; }

    public partial CacheTestTarget? Link { get; set; }

    public partial IList<int> Ints { get; }
}

public partial class CacheTestTarget : IRealmObject
{
    public partial int Int { get; set; }
}

public partial class CacheTestEmbedded : IEmbeddedObject
{
    public partial int Value { get; set; }

    public partial string? Name { get; set; }
}
