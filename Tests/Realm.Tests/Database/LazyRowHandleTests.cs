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
using System.Threading.Tasks;
using Realms.Exceptions;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// Objects materialized from results (enumeration, <c>ToList</c>, the indexer) hold only their row's key until something
/// needs the row's native object (ObjectHandle's keys constructor). Each test uses such an object for the first time
/// through one path, often after its row changed or was deleted, and checks that it behaves as an object that had its
/// native object from the start.
/// </summary>
[Preserve(AllMembers = true)]
public class LazyRowHandleTests : RealmInstanceTest
{
    [Fact]
    public void RowDeletedBeforeFirstUse_IsInvalidAndThrowsOnAccess()
    {
        Seed(1);
        Seed(2);
        var rows = _realm.All<CacheTestObject>().ToList();

        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        foreach (var row in rows)
        {
            Assert.False(row.IsValid);
            Assert.Throws<RealmInvalidObjectException>(() => row.Int);
            Assert.Throws<RealmInvalidObjectException>(() => row.Str);
            Assert.Throws<RealmInvalidObjectException>(() => row.Link);
            Assert.Throws<RealmInvalidObjectException>(() => _realm.Write(() => row.Int = 5));
            Assert.Equal("CacheTestObject (removed)", row.ToString());
        }
    }

    [Fact]
    public void RowDeletedBeforeFirstUse_FromIndexer_IsInvalid()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().AsRealmCollection()[0];

        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        Assert.False(row.IsValid);
        Assert.Throws<RealmInvalidObjectException>(() => row.Int);
    }

    [Fact]
    public void RowDeletedAfterFirstUse_IsInvalid()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();
        Assert.Equal(1, row.Int);

        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        Assert.False(row.IsValid);
        Assert.Throws<RealmInvalidObjectException>(() => row.Int);
    }

    [Fact]
    public void Row_EqualsAndHashesLikeFoundObject()
    {
        Seed(1);
        Seed(2);
        var found = _realm.Find<CacheTestObject>(2L)!;

        // Hash first, so that it is computed while the listed object has only its key.
        var listed = _realm.All<CacheTestObject>().ToList().Single(o => o.GetHashCode() == found.GetHashCode());

        Assert.Equal(2, listed.Id);
        Assert.Equal(found, listed);
        Assert.Equal(listed, found);
        Assert.NotEqual(_realm.Find<CacheTestObject>(1L), listed);

        var set = new HashSet<CacheTestObject> { found };
        Assert.Contains(listed, set);
    }

    [Fact]
    public void RowDeleted_EqualsNothingAndKeepsItsHash()
    {
        Seed(1);
        var first = _realm.All<CacheTestObject>().ToList().Single();
        var second = _realm.All<CacheTestObject>().ToList().Single();
        Assert.Equal(first, second);
        var hash = second.GetHashCode();

        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        Assert.NotEqual(first, second);
        Assert.Equal(hash, second.GetHashCode());
        Assert.Equal(hash, first.GetHashCode());
    }

    [Fact]
    public void Row_Freeze_ReadsItsValues()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();

        var frozen = row.Freeze();

        Assert.True(frozen.IsFrozen);
        Assert.True(frozen.IsValid);
        Assert.Equal(1, frozen.Int);
        Assert.Equal("one", frozen.Str);
        Assert.Equal(7, frozen.Child!.Value);
    }

    [Fact]
    public void RowDeleted_Freeze_IsInvalid()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();
        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        var frozen = row.Freeze();

        Assert.True(frozen.IsFrozen);
        Assert.False(frozen.IsValid);
    }

    [Fact]
    public void FrozenRow_FirstUsedOnOtherThreads_ReadsItsValues()
    {
        TestHelpers.RunAsyncTest(async () =>
        {
            for (var i = 1; i <= 20; i++)
            {
                Seed(i);
            }

            var rows = _realm.All<CacheTestObject>().Freeze().ToList();

            // Several threads use each row for the first time at once, so they race to create its native object.
            var sums = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() => rows.Sum(r => r.Int))));

            Assert.All(sums, sum => Assert.Equal(210, sum));
            Assert.All(rows, row => Assert.True(row.IsValid));
        });
    }

    [Fact]
    public void Row_AsLinkTarget()
    {
        var obj = Seed(1);
        _realm.Write(() => _realm.Add(new CacheTestTarget { Int = 42 }));
        var target = _realm.All<CacheTestTarget>().ToList().Single();

        _realm.Write(() => obj.Link = target);

        Assert.Equal(target, obj.Link);
        Assert.Equal(42, obj.Link!.Int);
    }

    [Fact]
    public void Row_InListAndContains()
    {
        _realm.Write(() => _realm.Add(new CacheTestTarget { Int = 42 }));
        var target = _realm.All<CacheTestTarget>().ToList().Single();

        Assert.Contains(target, _realm.All<CacheTestTarget>());
        Assert.Equal(0, _realm.All<CacheTestTarget>().AsRealmCollection().IndexOf(target));
    }

    [Fact]
    public void Row_Remove()
    {
        Seed(1);
        Seed(2);
        var row = _realm.All<CacheTestObject>().ToList().First();

        _realm.Write(() => _realm.Remove(row));

        Assert.False(row.IsValid);
        Assert.Single(_realm.All<CacheTestObject>());
    }

    [Fact]
    public void Row_PropertyChanged_IsRaised()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();
        var changed = new List<string?>();
        row.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        _realm.Write(() => _realm.Find<CacheTestObject>(1L)!.Int = 2);
        _realm.Refresh();

        Assert.Contains(nameof(CacheTestObject.Int), changed);
        Assert.Equal(2, row.Int);
    }

    [Fact]
    public void Row_ThreadSafeReference_Resolves()
    {
        TestHelpers.RunAsyncTest(async () =>
        {
            Seed(1);
            var row = _realm.All<CacheTestObject>().ToList().Single();
            var reference = ThreadSafeReference.Create(row);
            var config = _realm.Config;

            var value = await Task.Run(() =>
            {
                using var otherRealm = GetRealm(config);
                return otherRealm.ResolveReference(reference)!.Int;
            });

            Assert.Equal(1, value);
        });
    }

    [Fact]
    public void Row_ReadsEmbeddedObjectAndLink_ThenWritesThroughThem()
    {
        var obj = Seed(1);
        _realm.Write(() => obj.Link = _realm.Add(new CacheTestTarget { Int = 42 }));
        var row = _realm.All<CacheTestObject>().ToList().Single();

        Assert.Equal(7, row.Child!.Value);
        Assert.Equal(42, row.Link!.Int);

        _realm.Write(() =>
        {
            row.Child.Value = 8;
            row.Link.Int = 43;
        });

        Assert.Equal(8, obj.Child!.Value);
        Assert.Equal(43, obj.Link!.Int);
    }

    [Fact]
    public void Row_RealmIntegerIncrement()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();

        _realm.Write(() => row.Counter.Increment(5));

        Assert.Equal(5, (int)row.Counter);
        Assert.Equal(5, (int)_realm.Find<CacheTestObject>(1L)!.Counter);
    }

    [Fact]
    public void Row_ChangedBeforeFirstUse_ReadsTheNewValues()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();

        _realm.Write(() => _realm.Find<CacheTestObject>(1L)!.Str = "changed");

        Assert.Equal("changed", row.Str);
    }

    [Fact]
    public void Row_WrongThread_Throws()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();

        Exception? caught = null;
        var thread = new Thread(() => caught = Record.Exception(() => _ = row.Int));
        thread.Start();
        thread.Join();

        var ex = Assert.IsType<RealmException>(caught);
        Assert.Contains("incorrect thread", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Row_RealmClosed_Throws()
    {
        Seed(1);
        var row = _realm.All<CacheTestObject>().ToList().Single();

        _realm.Dispose();

        Assert.False(row.IsValid);
        Assert.Throws<RealmClosedException>(() => row.Int);
    }

    // Realm.Find and every link native hands out (list, set and dictionary elements, link properties, RealmValue links)
    // give keys-only handles too.
    [Fact]
    public void Found_DeletedBeforeFirstUse_IsInvalid()
    {
        Seed(1);
        var found = _realm.Find<CacheTestObject>(1L)!;

        _realm.Write(() => _realm.RemoveAll<CacheTestObject>());

        Assert.False(found.IsValid);
        Assert.Throws<RealmInvalidObjectException>(() => found.Int);
        Assert.Null(_realm.Find<CacheTestObject>(1L));
    }

    [Fact]
    public void Found_ReadsWritesAndNotifies()
    {
        Seed(1);
        var found = _realm.Find<CacheTestObject>(1L)!;
        var changed = new List<string?>();
        found.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        Assert.Equal("one", found.Str);
        _realm.Write(() => found.Str = "changed");
        _realm.Refresh();

        Assert.Equal("changed", _realm.Find<CacheTestObject>(1L)!.Str);
        Assert.Contains(nameof(CacheTestObject.Str), changed);
    }

    [Fact]
    public void ListAndSetElements_DeletedBeforeFirstUse_AreInvalid()
    {
        var owner = SeedOwner();
        var fromList = owner.ListOfDogs[0];
        var fromSet = owner.SetOfDogs.First();
        var fromDict = owner.DictOfDogs["a"]!;
        var fromLink = owner.TopDog!;

        _realm.Write(() => _realm.RemoveAll<Dog>());

        foreach (var dog in new[] { fromList, fromSet, fromDict, fromLink })
        {
            Assert.False(dog.IsValid);
            Assert.Throws<RealmInvalidObjectException>(() => dog.Name);
        }
    }

    [Fact]
    public void ListAndSetElements_ReadEqualAndHashLikeFoundObjects()
    {
        var owner = SeedOwner();
        var rex = _realm.All<Dog>().Single(d => d.Name == "Rex");

        var fromList = owner.ListOfDogs.Single(d => d.Name == "Rex");
        var fromSet = owner.SetOfDogs.Single(d => d.Name == "Rex");
        var fromDict = owner.DictOfDogs["a"]!;

        foreach (var dog in new[] { fromList, fromSet, fromDict, owner.TopDog! })
        {
            Assert.Equal(rex.GetHashCode(), dog.GetHashCode());
            Assert.Equal(rex, dog);
            Assert.Equal(3, dog.Age);
            Assert.Equal(owner, dog.Owners.Single());
        }
    }

    [Fact]
    public void ListElement_AsArgument_AddsFindsAndRemoves()
    {
        var owner = SeedOwner();
        var other = _realm.Write(() => _realm.Add(new Owner { Name = "other" }));

        _realm.Write(() =>
        {
            other.ListOfDogs.Add(owner.ListOfDogs[1]);
            other.SetOfDogs.Add(owner.SetOfDogs.First(d => d.Name == "Fido"));
            other.TopDog = owner.ListOfDogs[0];
        });

        Assert.Equal("Fido", other.ListOfDogs.Single().Name);
        Assert.Equal("Fido", other.SetOfDogs.Single().Name);
        Assert.Equal("Rex", other.TopDog!.Name);
        Assert.Equal(1, owner.ListOfDogs.IndexOf(owner.ListOfDogs[1]));
        Assert.Contains(owner.SetOfDogs.First(), owner.SetOfDogs);

        _realm.Write(() =>
        {
            Assert.True(owner.ListOfDogs.Remove(owner.ListOfDogs[0]));
            Assert.True(owner.SetOfDogs.Remove(owner.SetOfDogs.First(d => d.Name == "Rex")));
        });

        Assert.Equal("Fido", owner.ListOfDogs.Single().Name);
        Assert.Equal("Fido", owner.SetOfDogs.Single().Name);
    }

    [Fact]
    public void ListElement_RemoveFromRealmAndThreadSafeReference()
    {
        TestHelpers.RunAsyncTest(async () =>
        {
            var owner = SeedOwner();
            var reference = ThreadSafeReference.Create(owner.ListOfDogs[1]);
            var config = _realm.Config;

            var name = await Task.Run(() =>
            {
                using var otherRealm = GetRealm(config);
                return otherRealm.ResolveReference(reference)!.Name;
            });
            Assert.Equal("Fido", name);

            _realm.Write(() => _realm.Remove(owner.ListOfDogs[0]));

            Assert.Equal("Fido", owner.ListOfDogs.Single().Name);
            Assert.Null(owner.TopDog);
        });
    }

    [Fact]
    public void EmbeddedListElements_ReadWriteAndParent()
    {
        var parent = _realm.Write(() =>
        {
            var p = _realm.Add(new ObjectWithEmbeddedProperties());
            p.ListOfAllTypesObjects.Add(new EmbeddedAllTypesObject { Int32Property = 1 });
            p.ListOfAllTypesObjects.Add(new EmbeddedAllTypesObject { Int32Property = 2 });
            p.DictionaryOfAllTypesObjects["a"] = new EmbeddedAllTypesObject { Int32Property = 3 };
            return p;
        });

        var first = parent.ListOfAllTypesObjects[0];
        var fromDict = parent.DictionaryOfAllTypesObjects["a"]!;
        Assert.Equal(1, first.Int32Property);
        Assert.Equal(3, fromDict.Int32Property);
        Assert.Equal(parent, first.Parent);
        Assert.Equal(parent, fromDict.Parent);

        _realm.Write(() => parent.ListOfAllTypesObjects[1].Int32Property = 20);
        Assert.Equal(20, parent.ListOfAllTypesObjects[1].Int32Property);

        // Replacing an element deletes the embedded object it held.
        var second = parent.ListOfAllTypesObjects[1];
        _realm.Write(() => parent.ListOfAllTypesObjects[1] = new EmbeddedAllTypesObject { Int32Property = 30 });

        Assert.False(second.IsValid);
        Assert.Throws<RealmInvalidObjectException>(() => second.Int32Property);
        Assert.Equal(30, parent.ListOfAllTypesObjects[1].Int32Property);
    }

    [Fact]
    public void RealmValueLink_ReadsAndCompares()
    {
        var owner = SeedOwner();
        var obj = Seed(1);
        _realm.Write(() => obj.Mixed = RealmValue.Object(owner.ListOfDogs[0]));

        var dog = obj.Mixed.As<Dog>();

        Assert.Equal("Rex", dog.Name);
        Assert.Equal(owner.TopDog, dog);
        Assert.Equal(obj.Mixed, RealmValue.Object(owner.TopDog!));
    }

    [Fact]
    public void FrozenListElement_ReadsItsValues()
    {
        var owner = SeedOwner();
        var frozen = Freeze(owner);

        _realm.Write(() => owner.ListOfDogs[0].Age = 10);

        var dog = frozen.ListOfDogs[0];
        Assert.True(dog.IsFrozen);
        Assert.Equal(3, dog.Age);
        Assert.Equal(5, Task.Run(() => frozen.ListOfDogs[1].Age).GetAwaiter().GetResult());
    }

    private Owner SeedOwner() => _realm.Write(() =>
    {
        var rex = new Dog { Name = "Rex", Age = 3 };
        var fido = new Dog { Name = "Fido", Age = 5 };
        var owner = new Owner { Name = "owner", TopDog = rex };
        owner.ListOfDogs.Add(rex);
        owner.ListOfDogs.Add(fido);
        owner.SetOfDogs.Add(rex);
        owner.SetOfDogs.Add(fido);
        owner.DictOfDogs["a"] = rex;
        return _realm.Add(owner);
    });

    private CacheTestObject Seed(long id) => _realm.Write(() => _realm.Add(new CacheTestObject
    {
        Id = id,
        Int = (int)id,
        Str = id == 1 ? "one" : $"s{id}",
        Child = new CacheTestEmbedded { Value = 7, Name = "child" },
    }));
}
