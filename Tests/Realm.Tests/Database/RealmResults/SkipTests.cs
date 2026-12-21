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
using System.Linq;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// Skip, alone and combined with the other steps. Expectations are computed with LINQ to Objects over the same rows.
/// </summary>
[Preserve(AllMembers = true)]
public class SkipTests : RealmInstanceTest
{
    private static readonly (string Name, int Age)[] Data =
    {
        ("Rex", 1), ("Fido", 5), ("Spot", 9), ("Rover", 5), ("Max", 1), ("Bella", 9), ("Zed", 3),
    };

    protected override void CustomSetUp()
    {
        base.CustomSetUp();

        _realm.Write(() =>
        {
            foreach (var (name, age) in Data)
            {
                _realm.Add(new Dog { Name = name, Age = age });
            }
        });
    }

    private static string[] Names(IQueryable<Dog> dogs) => dogs.ToArray().Select(d => d.Name!).ToArray();

    private static (string Name, int Age)[] Sorted() =>
        Data.OrderBy(d => d.Age).ThenBy(d => d.Name, StringComparer.Ordinal).ToArray();

    private IQueryable<Dog> SortedDogs => _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name);

    [Fact]
    public void Skip_AfterOrdering()
    {
        for (var n = -1; n <= Data.Length + 1; n++)
        {
            Assert.Equal(Sorted().Skip(n).Select(d => d.Name), Names(SortedDogs.Skip(n)));
            Assert.Equal(Sorted().Skip(n).Count(), SortedDogs.Skip(n).Count());
            Assert.Equal(Sorted().Skip(n).Count(), SortedDogs.Skip(n).AsRealmCollection().Count);
        }
    }

    [Fact]
    public void Skip_WithoutOrdering_SkipsInInsertionOrder()
    {
        Assert.Equal(Data.Skip(3).Select(d => d.Name), Names(_realm.All<Dog>().Skip(3)));
        Assert.Equal(Data.Length - 3, _realm.All<Dog>().Skip(3).Count());
        Assert.Equal(Data.Where(d => d.Age > 1).Skip(2).Select(d => d.Name), Names(_realm.All<Dog>().Where(d => d.Age > 1).Skip(2)));
        Assert.Equal(Data.Count(d => d.Age > 1) - 2, _realm.All<Dog>().Where(d => d.Age > 1).Skip(2).Count());
    }

    [Fact]
    public void Skip_KeepsTheOrderOfTies()
    {
        // Ages 1, 5 and 9 appear twice: which of two equal rows is skipped follows LINQ's stable OrderBy.
        for (var n = 0; n <= Data.Length; n++)
        {
            Assert.Equal(Data.OrderBy(d => d.Age).Skip(n).Select(d => d.Name), Names(_realm.All<Dog>().OrderBy(d => d.Age).Skip(n)));
            Assert.Equal(Data.OrderBy(d => d.Age).Reverse().Skip(n).Select(d => d.Name), Names(_realm.All<Dog>().OrderBy(d => d.Age).Reverse().Skip(n)));
        }
    }

    [Fact]
    public void Skip_ThenTake_Pages()
    {
        const int pageSize = 3;
        for (var page = 0; page < 4; page++)
        {
            var skip = page * pageSize;
            var dogs = SortedDogs.Skip(skip).Take(pageSize);
            Assert.Equal(Sorted().Skip(skip).Take(pageSize).Select(d => d.Name), Names(dogs));
            Assert.Equal(Sorted().Skip(skip).Take(pageSize).Count(), dogs.Count());
            Assert.Equal(Sorted().Skip(skip).Take(pageSize).Count(), dogs.AsRealmCollection().Count);
        }
    }

    [Fact]
    public void Take_ThenSkip()
    {
        Assert.Equal(Sorted().Take(5).Skip(2).Select(d => d.Name), Names(SortedDogs.Take(5).Skip(2)));
        Assert.Equal(3, SortedDogs.Take(5).Skip(2).Count());
        Assert.Empty(SortedDogs.Take(2).Skip(5));
        Assert.Equal(0, SortedDogs.Take(2).Skip(5).Count());
    }

    [Fact]
    public void Skip_Chained()
    {
        Assert.Equal(Sorted().Skip(1).Take(5).Skip(2).Take(2).Select(d => d.Name), Names(SortedDogs.Skip(1).Take(5).Skip(2).Take(2)));
        Assert.Equal(Sorted().Skip(2).Skip(3).Select(d => d.Name), Names(SortedDogs.Skip(2).Skip(3)));
        Assert.Equal(2, SortedDogs.Skip(1).Take(5).Skip(2).Take(2).Count());
        Assert.Equal(2, SortedDogs.Skip(2).Skip(3).Count());
    }

    [Fact]
    public void Skip_WithScalarOperators()
    {
        var dogs = SortedDogs.Skip(2);
        var expected = Sorted().Skip(2).ToArray();

        Assert.True(dogs.Any());
        Assert.False(SortedDogs.Skip(Data.Length).Any());
        Assert.Equal(expected[0].Name, dogs.First().Name);
        Assert.Equal(expected[^1].Name, dogs.Last().Name);
        Assert.Equal(expected[3].Name, dogs.ElementAt(3).Name);
        Assert.Null(dogs.ElementAtOrDefault(expected.Length));
        Assert.Null(SortedDogs.Skip(Data.Length).FirstOrDefault());
        Assert.Equal(expected.Last().Name, SortedDogs.Skip(Data.Length - 1).Single().Name);
        Assert.Equal(expected.Max(d => d.Age), dogs.Max(d => d.Age));
        Assert.Equal(expected.Sum(d => d.Age), dogs.Sum(d => d.Age));
        Assert.Equal(expected.Min(d => d.Age), dogs.Min(d => d.Age));
        // Skip(2) drops both dogs aged 1.
        Assert.True(dogs.All(d => d.Age > 1));
        Assert.False(dogs.All(d => d.Age > 3));
    }

    [Fact]
    public void Skip_IndexOfAndContains()
    {
        var rex = _realm.All<Dog>().Single(d => d.Name == "Rex");
        var zed = _realm.All<Dog>().Single(d => d.Name == "Zed");

        // Rex is the first row in insertion order: Skip(1) drops it.
        Assert.False(_realm.All<Dog>().Skip(1).Contains(rex));
        Assert.Equal(-1, _realm.All<Dog>().Skip(1).AsRealmCollection().IndexOf(rex));
        Assert.True(_realm.All<Dog>().Skip(1).Contains(zed));
        Assert.Equal(Data.Length - 2, _realm.All<Dog>().Skip(1).AsRealmCollection().IndexOf(zed));
    }

    [Fact]
    public void Where_AfterSkip_FiltersTheRemainingRows()
    {
        var dogs = SortedDogs.Skip(2).Where(d => d.Age != 5);
        var expected = Sorted().Skip(2).Where(d => d.Age != 5).ToArray();
        Assert.Equal(expected.Select(d => d.Name), Names(dogs));
        Assert.Equal(expected.Length, dogs.Count());
        Assert.Equal(Sorted().Skip(2).Count(d => d.Age > 3), SortedDogs.Skip(2).Count(d => d.Age > 3));
        Assert.Equal(Data.Skip(1).First(d => d.Age == 1).Name, _realm.All<Dog>().Skip(1).First(d => d.Age == 1).Name);
    }

    [Fact]
    public void Skip_AfterWhereAfterTake()
    {
        var dogs = SortedDogs.Take(6).Where(d => d.Age > 1).Skip(1);
        var expected = Sorted().Take(6).Where(d => d.Age > 1).Skip(1).ToArray();
        Assert.Equal(expected.Select(d => d.Name), Names(dogs));
        Assert.Equal(expected.Length, dogs.Count());
    }

    [Fact]
    public void OrderBy_AfterSkip_SortsTheRemainingRows()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).Skip(2).OrderBy(d => d.Age);
        Assert.Equal(Data.OrderBy(d => d.Name, StringComparer.Ordinal).Skip(2).OrderBy(d => d.Age).Select(d => d.Name), Names(dogs));
    }

    [Fact]
    public void Skip_WithDistinctByAndReverse()
    {
        Assert.Equal(
            Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).Skip(1).Select(d => d.Name),
            Names(_realm.All<Dog>().OrderBy(d => d.Name).DistinctBy(d => d.Age).Skip(1)));
        Assert.Equal(
            Data.OrderBy(d => d.Name, StringComparer.Ordinal).Skip(1).DistinctBy(d => d.Age).Select(d => d.Name),
            Names(_realm.All<Dog>().OrderBy(d => d.Name).Skip(1).DistinctBy(d => d.Age)));
        Assert.Equal(Sorted().Skip(2).Reverse().Select(d => d.Name), Names(SortedDogs.Skip(2).Reverse()));
        Assert.Equal(Sorted().Reverse().Skip(2).Select(d => d.Name), Names(SortedDogs.Reverse().Skip(2)));
        Assert.Equal(Data.Reverse().Skip(2).Take(2).Select(d => d.Name), Names(_realm.All<Dog>().Reverse().Skip(2).Take(2)));
    }

    [Fact]
    public void Skip_WithAVariable()
    {
        var count = 4;
        var dogs = SortedDogs.Skip(count);
        Assert.Equal(Sorted().Skip(4).Select(d => d.Name), Names(dogs));
    }

    [Fact]
    public void Skip_OnAList()
    {
        var owner = _realm.Write(() => _realm.Add(new Owner { Name = "Carl" }));
        _realm.Write(() =>
        {
            foreach (var name in new[] { "Spot", "Rex", "Fido", "Zed" })
            {
                owner.ListOfDogs.Add(_realm.All<Dog>().Single(d => d.Name == name));
            }
        });

        var dogs = owner.ListOfDogs.AsRealmQueryable();
        Assert.Equal(new[] { "Fido", "Zed" }, Names(dogs.Skip(2)));
        Assert.Equal(2, dogs.Skip(2).Count());
        Assert.Equal(2, dogs.Skip(2).AsRealmCollection().Count);
        Assert.Equal(new[] { "Rex" }, Names(dogs.Skip(1).Take(1)));
        Assert.Equal(1, dogs.Where(d => d.Age > 1).Skip(2).Count());
        Assert.Equal(new[] { "Zed" }, Names(dogs.Where(d => d.Age > 1).Skip(2)));
        Assert.Equal(new[] { "Rex", "Spot" }, Names(dogs.Reverse().Skip(2)));
    }

    [Fact]
    public void Skip_IsLive()
    {
        var dogs = SortedDogs.Skip(5);
        Assert.Equal(new[] { "Bella", "Spot" }, Names(dogs));

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 0 }));
        Assert.Equal(new[] { "Rover", "Bella", "Spot" }, Names(dogs));
        Assert.Equal(3, dogs.Count());
    }

    [Fact]
    public void Skip_RaisesNotifications()
    {
        // Rows stay in table order after a skip: the notifier's table-order path must still report the right indices.
        var dogs = _realm.All<Dog>().Skip(2);
        ChangeSet? lastChanges = null;
        using var token = dogs.SubscribeForNotifications((_, changes) =>
        {
            if (changes != null)
            {
                lastChanges = changes;
            }
        });
        _realm.Refresh();

        // Rex is skipped; removing it moves Spot (the first visible row) out of the window.
        RunOnOtherThread(r => r.Write(() => r.Remove(r.All<Dog>().Single(d => d.Name == "Rex"))));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { 0 }, lastChanges!.DeletedIndices);
        Assert.Empty(lastChanges.InsertedIndices);
        Assert.Equal(Data.Skip(3).Select(d => d.Name), Names(dogs));

        lastChanges = null;
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 2 })));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { Data.Length - 3 }, lastChanges!.InsertedIndices);
        Assert.Empty(lastChanges.DeletedIndices);
    }

    [Fact]
    public void Skip_AfterOrdering_RaisesNotifications()
    {
        var dogs = SortedDogs.Skip(2);
        ChangeSet? lastChanges = null;
        using var token = dogs.SubscribeForNotifications((_, changes) =>
        {
            if (changes != null)
            {
                lastChanges = changes;
            }
        });
        _realm.Refresh();

        // Ace sorts first, pushing Zed (sorted third) into the visible rows.
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 0 })));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { 0 }, lastChanges!.InsertedIndices);
        Assert.Equal("Rex", dogs.First().Name);
    }

    private void RunOnOtherThread(Action<Realm> action)
    {
        Exception? caught = null;
        var config = _configuration;
        var thread = new System.Threading.Thread(() =>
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
            throw caught;
        }
    }
}
