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
using System.Collections.Specialized;
using System.Linq;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// GroupBy over a Realm query. Expectations are computed with LINQ to Objects over the same rows.
/// </summary>
[Preserve(AllMembers = true)]
public class GroupByTests : RealmInstanceTest
{
    private sealed record DogData(string Name, int Age, string? Color, bool Vaccinated);

    private static readonly DogData[] Data =
    {
        new("Rex", 1, "Brown", true), new("Fido", 5, null, false), new("Spot", 9, "White", true), new("Rover", 5, "Brown", false),
        new("Max", 1, "White", false), new("Bella", 9, null, true), new("Zed", 3, "Brown", true),
    };

    protected override void CustomSetUp()
    {
        base.CustomSetUp();

        _realm.Write(() =>
        {
            foreach (var d in Data)
            {
                _realm.Add(new Dog { Name = d.Name, Age = d.Age, Color = d.Color, Vaccinated = d.Vaccinated });
            }

            Dog DogNamed(string name) => _realm.All<Dog>().Single(d => d.Name == name);
            _realm.Add(new Owner { Name = "Alice", TopDog = DogNamed("Rex") });
            _realm.Add(new Owner { Name = "Bob", TopDog = DogNamed("Spot") });
            _realm.Add(new Owner { Name = "Carl" });
            _realm.Add(new Owner { Name = "Dana", TopDog = DogNamed("Rex") });
            _realm.Add(new Owner { Name = "Eve" });
        });
    }

    // Each group as its key and the names of its rows, in order.
    private static (TKey Key, string[] Names)[] Shape<TKey>(IEnumerable<IGrouping<TKey, Dog>> groups) =>
        groups.Select(g => (g.Key, g.Select(d => d.Name!).ToArray())).ToArray();

    private static (TKey Key, string[] Names)[] Expected<TKey>(IEnumerable<IGrouping<TKey, DogData>> groups) =>
        groups.Select(g => (g.Key, g.Select(d => d.Name).ToArray())).ToArray();

    private static void AssertGroups<TKey>((TKey Key, string[] Names)[] expected, (TKey Key, string[] Names)[] actual)
    {
        Assert.Equal(expected.Select(g => g.Key), actual.Select(g => g.Key));
        for (var i = 0; i < expected.Length; i++)
        {
            Assert.Equal(expected[i].Names, actual[i].Names);
        }
    }

    [Fact]
    public void GroupBy_GroupsInTheOrderOfTheirFirstRow()
    {
        AssertGroups(Expected(Data.GroupBy(d => d.Age)), Shape(_realm.All<Dog>().GroupBy(d => d.Age)));
    }

    [Fact]
    public void GroupBy_AfterOrdering_KeepsTheOrderInsideGroups()
    {
        AssertGroups(
            Expected(Data.OrderBy(d => d.Name, StringComparer.Ordinal).GroupBy(d => d.Age)),
            Shape(_realm.All<Dog>().OrderBy(d => d.Name).GroupBy(d => d.Age)));

        // Ordering by the key first gives groups in key order, the usual way to build a grouped list.
        AssertGroups(
            Expected(Data.OrderBy(d => d.Age).ThenByDescending(d => d.Name, StringComparer.Ordinal).GroupBy(d => d.Age)),
            Shape(_realm.All<Dog>().OrderBy(d => d.Age).ThenByDescending(d => d.Name).GroupBy(d => d.Age)));

        AssertGroups(
            Expected(Data.Reverse().GroupBy(d => d.Age)),
            Shape(_realm.All<Dog>().Reverse().GroupBy(d => d.Age)));
    }

    [Fact]
    public void GroupBy_StringKeyWithNulls()
    {
        AssertGroups(Expected(Data.GroupBy(d => d.Color)), Shape(_realm.All<Dog>().GroupBy(d => d.Color)));
        Assert.Contains(_realm.All<Dog>().GroupBy(d => d.Color), g => g.Key == null);
    }

    [Fact]
    public void GroupBy_BoolKey()
    {
        AssertGroups(Expected(Data.GroupBy(d => d.Vaccinated)), Shape(_realm.All<Dog>().GroupBy(d => d.Vaccinated)));
    }

    [Fact]
    public void GroupBy_ConvertedKey()
    {
        AssertGroups(Expected(Data.GroupBy(d => (long)d.Age)), Shape(_realm.All<Dog>().GroupBy(d => (long)d.Age)));
        AssertGroups(Expected(Data.GroupBy(d => (int?)d.Age)), Shape(_realm.All<Dog>().GroupBy(d => (int?)d.Age)));
    }

    [Fact]
    public void GroupBy_AnonymousKey()
    {
        var expected = Data.GroupBy(d => new { d.Color, d.Vaccinated }).ToArray();
        var actual = _realm.All<Dog>().GroupBy(d => new { d.Color, d.Vaccinated }).ToArray();

        Assert.Equal(expected.Select(g => (g.Key.Color, g.Key.Vaccinated)), actual.Select(g => (g.Key.Color, g.Key.Vaccinated)));
        Assert.Equal(expected.Select(g => g.Select(d => d.Name)), actual.Select(g => g.Select(d => d.Name!)));
    }

    [Fact]
    public void GroupBy_LinkKey()
    {
        var owners = _realm.All<Owner>();
        var groups = owners.GroupBy(o => o.TopDog).ToArray();

        Assert.Equal(new[] { "Rex", "Spot", null }, groups.Select(g => g.Key?.Name));
        Assert.Equal(new[] { new[] { "Alice", "Dana" }, new[] { "Bob" }, new[] { "Carl", "Eve" } }, groups.Select(g => g.Select(o => o.Name!).ToArray()));
    }

    [Fact]
    public void GroupBy_PathThroughALink()
    {
        var owners = _realm.All<Owner>();
        var groups = owners.GroupBy(o => (int?)o.TopDog!.Age).ToArray();
        Assert.Equal(new int?[] { 1, 9, null }, groups.Select(g => g.Key));
        Assert.Equal(new[] { new[] { "Alice", "Dana" }, new[] { "Bob" }, new[] { "Carl", "Eve" } }, groups.Select(g => g.Select(o => o.Name!).ToArray()));

        var byName = owners.GroupBy(o => o.TopDog!.Name).ToArray();
        Assert.Equal(new[] { "Rex", "Spot", null }, byName.Select(g => g.Key));
        Assert.Equal(new[] { "Carl", "Eve" }, byName[2].Select(o => o.Name!));

        // A non-nullable key cannot hold the value of a null link, as in LINQ to objects.
        Assert.Throws<InvalidOperationException>(() => owners.GroupBy(o => o.TopDog!.Age).ToArray());
    }

    [Fact]
    public void GroupBy_NullLinkAndNullValue_ShareTheNullGroup()
    {
        // Frank's top dog has no color; Carl and Eve have no top dog. LINQ puts all three under the null key.
        _realm.Write(() => _realm.Add(new Owner { Name = "Frank", TopDog = _realm.All<Dog>().Single(d => d.Name == "Fido") }));

        var groups = _realm.All<Owner>().GroupBy(o => o.TopDog!.Color).ToArray();
        Assert.Equal(new[] { "Brown", "White", null }, groups.Select(g => g.Key));
        Assert.Equal(new[] { "Carl", "Eve", "Frank" }, groups[2].Select(o => o.Name!));
    }

    [Fact]
    public void DistinctBy_PathThroughANullLink_KeepsTheFirstRowWithANullKey()
    {
        // Core's DISTINCT drops rows with a null link on the path; LINQ's DistinctBy keeps one of them under a null key.
        var owners = _realm.All<Owner>().DistinctBy(o => o.TopDog!.Name).ToArray();
        Assert.Equal(new[] { "Alice", "Bob", "Carl" }, owners.Select(o => o.Name!));
        Assert.Equal(3, _realm.All<Owner>().DistinctBy(o => o.TopDog!.Name).Count());
        Assert.Equal(new[] { "Bob", "Dana", "Eve" }, _realm.All<Owner>().OrderByDescending(o => o.Name).DistinctBy(o => o.TopDog!.Name).Reverse().ToArray().Select(o => o.Name!));

        // A query string's DISTINCT keeps Realm's documented behavior and removes them.
        Assert.Equal(new[] { "Alice", "Bob" }, _realm.All<Owner>().Filter("TRUEPREDICATE DISTINCT(TopDog.Name)").ToArray().Select(o => o.Name!));
    }

    [Fact]
    public void GroupBy_AfterWhereTakeAndSkip()
    {
        AssertGroups(
            Expected(Data.Where(d => d.Age > 1).OrderBy(d => d.Name, StringComparer.Ordinal).Take(4).GroupBy(d => d.Age)),
            Shape(_realm.All<Dog>().Where(d => d.Age > 1).OrderBy(d => d.Name).Take(4).GroupBy(d => d.Age)));

        // A group's rows are the source's rows: a row the Take dropped is not in its group.
        AssertGroups(
            Expected(Data.OrderBy(d => d.Name, StringComparer.Ordinal).Skip(2).Take(3).GroupBy(d => d.Color)),
            Shape(_realm.All<Dog>().OrderBy(d => d.Name).Skip(2).Take(3).GroupBy(d => d.Color)));
    }

    [Fact]
    public void GroupBy_GroupsAreQueries()
    {
        var group = _realm.All<Dog>().GroupBy(d => d.Age).Single(g => g.Key == 5);
        var rows = Data.Where(d => d.Age == 5).ToArray();

        Assert.Equal(rows.Length, group.Count());
        Assert.Equal(rows.OrderBy(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), group.AsQueryable().OrderBy(d => d.Name).ToArray().Select(d => d.Name!));
        Assert.Equal(rows.Count(d => d.Vaccinated), group.AsQueryable().Count(d => d.Vaccinated));
        Assert.Equal(rows[0].Name, group.First().Name);
        Assert.IsAssignableFrom<IRealmCollection<Dog>>(group);
    }

    [Fact]
    public void GroupBy_InMemoryOperatorsOnTheGroups()
    {
        var counts = _realm.All<Dog>().OrderBy(d => d.Age).GroupBy(d => d.Age).Select(g => new { g.Key, Count = g.Count() }).ToArray();
        Assert.Equal(Data.GroupBy(d => d.Age).OrderBy(g => g.Key).Select(g => new { g.Key, Count = g.Count() }), counts);

        var byKey = _realm.All<Dog>().GroupBy(d => d.Color).Where(g => g.Key != null).ToDictionary(g => g.Key!, g => g.Count());
        Assert.Equal(3, byKey["Brown"]);
    }

    [Fact]
    public void GroupBy_QuerySyntax()
    {
        var groups = from d in _realm.All<Dog>() orderby d.Name group d by d.Age;
        AssertGroups(Expected(Data.OrderBy(d => d.Name, StringComparer.Ordinal).GroupBy(d => d.Age)), Shape(groups));
    }

    [Fact]
    public void GroupBy_OnAList()
    {
        var owner = _realm.All<Owner>().Single(o => o.Name == "Carl");
        var names = new[] { "Spot", "Rex", "Fido", "Bella", "Max" };
        _realm.Write(() =>
        {
            foreach (var name in names)
            {
                owner.ListOfDogs.Add(_realm.All<Dog>().Single(d => d.Name == name));
            }
        });

        var inList = names.Select(n => Data.Single(d => d.Name == n));
        AssertGroups(Expected(inList.GroupBy(d => d.Age)), Shape(owner.ListOfDogs.AsRealmQueryable().GroupBy(d => d.Age)));
    }

    [Fact]
    public void GroupBy_ReturnsTheSameGroupEachTime()
    {
        var groups = (IReadOnlyList<IGrouping<int, Dog>>)_realm.All<Dog>().GroupBy(d => d.Age);
        Assert.Same(groups[1], groups[1]);
        Assert.Same(groups[0], groups.First());
    }

    [Fact]
    public void GroupBy_IsLive()
    {
        var groups = (IReadOnlyList<IGrouping<int, Dog>>)_realm.All<Dog>().OrderBy(d => d.Age).GroupBy(d => d.Age);
        var fives = groups.Single(g => g.Key == 5);
        Assert.Equal(4, groups.Count);

        _realm.Write(() =>
        {
            _realm.Add(new Dog { Name = "Ace", Age = 7 });
            _realm.Add(new Dog { Name = "Bo", Age = 5 });
        });

        Assert.Equal(new[] { 1, 3, 5, 7, 9 }, groups.Select(g => g.Key));
        Assert.Equal(new[] { "Fido", "Rover", "Bo" }, fives.Select(d => d.Name!));

        // A row whose key changes moves to its new group; a group whose rows are all gone disappears.
        _realm.Write(() => _realm.All<Dog>().Single(d => d.Name == "Zed").Age = 7);
        Assert.Equal(new[] { 1, 5, 7, 9 }, groups.Select(g => g.Key));
        Assert.Equal(new[] { "Zed", "Ace" }, groups.Single(g => g.Key == 7).Select(d => d.Name!));
    }

    [Fact]
    public void GroupBy_RaisesCollectionChanged()
    {
        var groups = _realm.All<Dog>().OrderBy(d => d.Age).GroupBy(d => d.Age);
        var list = (IReadOnlyList<IGrouping<int, Dog>>)groups;
        var groupEvents = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)groups).CollectionChanged += (_, e) => groupEvents.Add(e);

        var fives = list.Single(g => g.Key == 5);
        var rowEvents = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)fives).CollectionChanged += (_, e) => rowEvents.Add(e);
        _realm.Refresh();
        groupEvents.Clear();
        rowEvents.Clear();

        // A new key: the list of groups raises Add at the group's position.
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 7 })));
        _realm.Refresh();
        var added = Assert.Single(groupEvents);
        Assert.Equal(NotifyCollectionChangedAction.Add, added.Action);
        Assert.Equal(3, added.NewStartingIndex);
        Assert.Equal(7, ((IGrouping<int, Dog>)added.NewItems![0]!).Key);
        Assert.Empty(rowEvents);
        groupEvents.Clear();

        // A row joins an existing group: that group raises Add, the list of groups nothing.
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Bo", Age = 5 })));
        _realm.Refresh();
        Assert.Empty(groupEvents);
        var joined = Assert.Single(rowEvents);
        Assert.Equal(NotifyCollectionChangedAction.Add, joined.Action);
        Assert.Equal(2, joined.NewStartingIndex);
        rowEvents.Clear();

        // The last row of a key goes: the group is removed.
        RunOnOtherThread(r => r.Write(() => r.Remove(r.All<Dog>().Single(d => d.Name == "Zed"))));
        _realm.Refresh();
        var removed = Assert.Single(groupEvents);
        Assert.Equal(NotifyCollectionChangedAction.Remove, removed.Action);
        Assert.Equal(1, removed.OldStartingIndex);
        Assert.Equal(new[] { 1, 5, 7, 9 }, list.Select(g => g.Key));
    }

    [Fact]
    public void GroupBy_Unsupported_Throws()
    {
        var dogs = _realm.All<Dog>();
        Assert.Throws<NotSupportedException>(() => dogs.GroupBy(d => d.Age * 2));
        Assert.Throws<NotSupportedException>(() => dogs.GroupBy(d => d.Age, d => d.Name));
        Assert.Throws<NotSupportedException>(() => dogs.GroupBy(d => d.Age, (k, g) => k));
        Assert.Throws<NotSupportedException>(() => dogs.GroupBy(d => d.Name, StringComparer.OrdinalIgnoreCase));
        Assert.Throws<NotSupportedException>(() => _realm.All<Owner>().GroupBy(o => o.ListOfDogs));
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
