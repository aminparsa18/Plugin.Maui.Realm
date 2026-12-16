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
using System.Linq;
using System.Threading;
using Realms.Exceptions;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// The enumerator of results of objects walks a snapshot whose size it reads once, on the first MoveNext; later calls
/// only check that the Realm is open (RealmCollectionBase.Enumerator). These tests pin what a loop sees when rows are
/// added or deleted, when the Realm or the enumerator is disposed, and that collections of primitives, which are not
/// snapshotted, still follow their live size.
/// </summary>
[Preserve(AllMembers = true)]
public class EnumeratorTests : RealmInstanceTest
{
    [Fact]
    public void EmptyResults_MoveNextReturnsFalse()
    {
        using var enumerator = _realm.All<CacheTestObject>().GetEnumerator();

        Assert.False(enumerator.MoveNext());
        Assert.False(enumerator.MoveNext());
    }

    [Fact]
    public void Results_YieldsEveryRowOnce()
    {
        SeedRows(25);

        var ids = _realm.All<CacheTestObject>().OrderBy(o => o.Id).AsEnumerable().Select(o => o.Id).ToArray();

        Assert.Equal(Enumerable.Range(0, 25).Select(i => (long)i), ids);
    }

    [Fact]
    public void RowsAddedDuringLoop_AreNotEnumerated()
    {
        SeedRows(5);

        var seen = new List<long>();
        foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            seen.Add(o.Id);
            var id = 100 + o.Id;
            _realm.Write(() => _realm.Add(new CacheTestObject { Id = id, Int = (int)id }));
        }

        Assert.Equal(new long[] { 0, 1, 2, 3, 4 }, seen);
        Assert.Equal(10, _realm.All<CacheTestObject>().Count());
    }

    [Fact]
    public void RowsAddedByOtherThreadDuringLoop_AreNotEnumerated()
    {
        SeedRows(5);

        var seen = 0;
        foreach (var o in _realm.All<CacheTestObject>())
        {
            seen++;
            var id = 100 + o.Id;
            RunOnOtherThread(r => r.Write(() => r.Add(new CacheTestObject { Id = id })));
            _realm.Refresh();
        }

        Assert.Equal(5, seen);
        Assert.Equal(10, _realm.All<CacheTestObject>().Count());
    }

    [Fact]
    public void RowDeletedLocallyDuringLoop_StaysInTheLoopAsNull()
    {
        SeedRows(6);

        var items = new List<CacheTestObject?>();
        foreach (var o in _realm.All<CacheTestObject>().OrderBy(o => o.Id))
        {
            items.Add(o);
            if (o?.Id == 1)
            {
                _realm.Write(() => _realm.Remove(_realm.Find<CacheTestObject>(3L)!));
            }
        }

        Assert.Equal(6, items.Count);
        Assert.Equal(new[] { true, true, true, false, true, true }, items.Select(o => o is not null));
        Assert.Equal(5, items[5]!.Int);
    }

    [Fact]
    public void AllRowsDeletedDuringLoop_LoopStillRunsToTheSnapshotSize()
    {
        SeedRows(4);

        var items = new List<CacheTestObject?>();
        foreach (var o in _realm.All<CacheTestObject>())
        {
            if (items.Count == 0)
            {
                _realm.Write(() => _realm.RemoveAll<CacheTestObject>());
            }

            items.Add(o);
        }

        // The first row was returned before the delete (an invalid object); the others come back as null.
        Assert.Equal(4, items.Count);
        Assert.False(items[0]!.IsValid);
        Assert.All(items.Skip(1), Assert.Null);
    }

    [Fact]
    public void RealmDisposedDuringLoop_MoveNextReturnsFalse()
    {
        SeedRows(5);
        var realm = GetRealm(_configuration);

        using var enumerator = realm.All<CacheTestObject>().GetEnumerator();
        Assert.True(enumerator.MoveNext());
        Assert.True(enumerator.MoveNext());

        realm.Dispose();

        Assert.False(enumerator.MoveNext());
        Assert.False(enumerator.MoveNext());
    }

    [Fact]
    public void RealmDisposedBeforeFirstMoveNext_MoveNextReturnsFalse()
    {
        SeedRows(5);
        var realm = GetRealm(_configuration);

        using var enumerator = realm.All<CacheTestObject>().GetEnumerator();
        realm.Dispose();

        Assert.False(enumerator.MoveNext());
    }

    [Fact]
    public void EnumeratorDisposed_MoveNextReturnsFalse()
    {
        SeedRows(5);

        var enumerator = _realm.All<CacheTestObject>().GetEnumerator();
        Assert.True(enumerator.MoveNext());
        enumerator.Dispose();

        Assert.False(enumerator.MoveNext());
    }

    [Fact]
    public void Reset_EnumeratesTheSameSnapshotAgain()
    {
        SeedRows(3);

        using var enumerator = _realm.All<CacheTestObject>().OrderBy(o => o.Id).GetEnumerator();
        var first = new List<long>();
        while (enumerator.MoveNext())
        {
            first.Add(enumerator.Current.Id);
        }

        _realm.Write(() => _realm.Add(new CacheTestObject { Id = 50 }));
        enumerator.Reset();

        var second = new List<long>();
        while (enumerator.MoveNext())
        {
            second.Add(enumerator.Current.Id);
        }

        Assert.Equal(new long[] { 0, 1, 2 }, first);
        Assert.Equal(first, second);
    }

    [Fact]
    public void MoveNextAfterTheEnd_KeepsReturningFalse()
    {
        SeedRows(2);

        using var enumerator = _realm.All<CacheTestObject>().GetEnumerator();
        Assert.True(enumerator.MoveNext());
        Assert.True(enumerator.MoveNext());
        Assert.False(enumerator.MoveNext());
        Assert.False(enumerator.MoveNext());
    }

    [Fact]
    public void ListOfObjects_ItemsAddedDuringLoop_AreNotEnumerated()
    {
        var owner = _realm.Write(() =>
        {
            var o = _realm.Add(new Owner { Name = "owner" });
            for (var i = 0; i < 3; i++)
            {
                o.ListOfDogs.Add(new Dog { Name = $"d{i}" });
            }

            return o;
        });

        var seen = new List<string?>();
        foreach (var d in owner.ListOfDogs)
        {
            seen.Add(d.Name);
            var name = $"new{d.Name}";
            _realm.Write(() => owner.ListOfDogs.Add(new Dog { Name = name }));
        }

        Assert.Equal(new[] { "d0", "d1", "d2" }, seen);
        Assert.Equal(6, owner.ListOfDogs.Count);
    }

    [Fact]
    public void ListOfObjects_OwnerDeletedDuringLoop_LoopRunsToTheSnapshotSize()
    {
        var owner = _realm.Write(() =>
        {
            var o = _realm.Add(new Owner { Name = "owner" });
            for (var i = 0; i < 3; i++)
            {
                o.ListOfDogs.Add(new Dog { Name = $"d{i}" });
            }

            return o;
        });

        var seen = new List<string?>();
        foreach (var d in owner.ListOfDogs)
        {
            seen.Add(d.Name);
            if (seen.Count == 1)
            {
                _realm.Write(() => _realm.Remove(owner));
            }
        }

        // Deleting the owner does not delete the dogs, and the snapshot is a view of the dog table.
        Assert.Equal(new[] { "d0", "d1", "d2" }, seen);
        Assert.False(owner.IsValid);
    }

    [Fact]
    public void ListOfPrimitives_IsNotSnapshotted_ItemsAddedDuringLoopAreEnumerated()
    {
        var obj = _realm.Write(() =>
        {
            var o = _realm.Add(new CacheTestObject { Id = 1 });
            o.Ints.Add(1);
            o.Ints.Add(2);
            return o;
        });

        var seen = new List<int>();
        foreach (var i in obj.Ints)
        {
            seen.Add(i);
            if (i < 4)
            {
                _realm.Write(() => obj.Ints.Add(i + 2));
            }
        }

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, seen);
    }

    [Fact]
    public void FrozenResults_EnumerateTheFrozenVersion()
    {
        SeedRows(4);
        var frozen = Freeze(_realm.All<CacheTestObject>().OrderBy(o => o.Id));
        _realm.Write(() => _realm.Add(new CacheTestObject { Id = 99 }));

        Assert.Equal(new long[] { 0, 1, 2, 3 }, frozen.AsEnumerable().Select(o => o.Id));
    }

    [Fact]
    public void EnumeratorUsedOnOtherThread_CurrentThrows()
    {
        SeedRows(3);
        using var enumerator = _realm.All<CacheTestObject>().GetEnumerator();
        Assert.True(enumerator.MoveNext());

        Exception? caught = null;
        var thread = new Thread(() => caught = Record.Exception(() =>
        {
            if (enumerator.MoveNext())
            {
                _ = enumerator.Current;
            }
        }));
        thread.Start();
        thread.Join();

        var ex = Assert.IsType<RealmException>(caught);
        Assert.Contains("incorrect thread", ex.Message, StringComparison.Ordinal);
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
