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
/// Take, DistinctBy, Distinct and Reverse. Expectations are computed with LINQ to Objects over the same rows.
/// </summary>
[Preserve(AllMembers = true)]
public class LimitDistinctReverseTests : RealmInstanceTest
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

            var bella = _realm.All<Dog>().Single(d => d.Name == "Bella");
            var rex = _realm.All<Dog>().Single(d => d.Name == "Rex");
            _realm.Add(new Owner { Name = "Alice" }).ListOfDogs.Add(rex);
            _realm.Add(new Owner { Name = "Bob" }).ListOfDogs.Add(bella);
            _realm.Add(new Owner { Name = "Carl" });
        });
    }

    private static string[] Names(IQueryable<Dog> dogs) => dogs.ToArray().Select(d => d.Name!).ToArray();

    private static (string Name, int Age)[] Sorted(Func<(string Name, int Age), bool>? where = null) =>
        Data.Where(where ?? (_ => true)).OrderBy(d => d.Age).ThenBy(d => d.Name, StringComparer.Ordinal).ToArray();

    [Fact]
    public void Take_AfterOrdering()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name);
        Assert.Equal(Sorted().Take(3).Select(d => d.Name), Names(dogs.Take(3)));
        Assert.Equal(Sorted().Take(1).Select(d => d.Name), Names(dogs.Take(1)));
        Assert.Empty(dogs.Take(0));
        Assert.Equal(Data.Length, dogs.Take(100).Count());

        var limit = 4;
        Assert.Equal(Sorted().Take(limit).Select(d => d.Name), Names(dogs.Take(limit)));
    }

    [Fact]
    public void Take_AfterWhere()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age > 2).OrderByDescending(d => d.Age).ThenBy(d => d.Name);
        var expected = Data.Where(d => d.Age > 2).OrderByDescending(d => d.Age).ThenBy(d => d.Name, StringComparer.Ordinal).Take(2).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs.Take(2)));
    }

    [Fact]
    public void Take_WithScalarOperators()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(3);
        var expected = Sorted().Take(3).Select(d => d.Name).ToArray();

        Assert.Equal(3, dogs.Count());
        Assert.True(dogs.Any());
        Assert.False(_realm.All<Dog>().Take(0).Any());
        Assert.Equal(expected[0], dogs.First().Name);
        Assert.Equal(expected[2], dogs.Last().Name);
        Assert.Equal(expected[1], dogs.ElementAt(1).Name);
        Assert.Equal(expected, dogs.ToList().Select(d => d.Name));
    }

    [Fact]
    public void Take_WithCollectionPredicate()
    {
        var owners = _realm.All<Owner>().Where(o => o.ListOfDogs.Any()).OrderByDescending(o => o.Name).Take(1);
        Assert.Equal("Bob", Assert.Single(owners).Name);
    }

    [Fact]
    public void Take_IsLive()
    {
        var top = _realm.All<Dog>().OrderByDescending(d => d.Age).ThenBy(d => d.Name).Take(2);
        Assert.Equal(new[] { "Bella", "Spot" }, Names(top));

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 20 }));
        Assert.Equal(new[] { "Ace", "Bella" }, Names(top));
    }

    [Fact]
    public void Where_AfterTake_FiltersTheLimitedRows()
    {
        var top = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(4);
        Assert.Equal(Sorted().Take(4).Where(d => d.Age > 1).Select(d => d.Name), Names(top.Where(d => d.Age > 1)));

        var prefix = "R";
        Assert.Equal(Sorted().Take(4).Where(d => d.Name.StartsWith(prefix, StringComparison.Ordinal)).Select(d => d.Name), Names(top.Where(d => d.Name!.StartsWith(prefix))));
        Assert.Equal(Sorted().Take(4).Where(d => d.Age == 1 || d.Name == "Fido").Select(d => d.Name), Names(top.Where(d => d.Age == 1 || d.Name == "Fido")));
        Assert.Empty(top.Where(d => d.Age > 100));
    }

    [Fact]
    public void Where_AfterTake_WithScalarOperators()
    {
        var top = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(4);
        var expected = Sorted().Take(4).ToArray();

        Assert.Equal(expected.Count(d => d.Age > 1), top.Count(d => d.Age > 1));
        Assert.Equal(expected.Count(d => d.Age > 1), top.Where(d => d.Age > 1).Count());
        Assert.True(top.Any(d => d.Age == 5));
        Assert.False(top.Any(d => d.Age == 9));
        Assert.Equal(expected.First(d => d.Age > 1).Name, top.First(d => d.Age > 1).Name);
        Assert.Equal(expected.Last(d => d.Age < 5).Name, top.Last(d => d.Age < 5).Name);
        Assert.True(top.All(d => d.Age < 9));
        Assert.False(top.All(d => d.Age < 5));
        Assert.Equal(expected.Where(d => d.Age > 1).Max(d => d.Age), top.Where(d => d.Age > 1).Max(d => d.Age));
    }

    [Fact]
    public void Where_AfterDistinctBy()
    {
        // Filtering first would keep Spot (the next dog aged 9 after Bella); filtering after DistinctBy drops age 9 entirely.
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).DistinctBy(d => d.Age).Where(d => d.Name != "Bella");
        var expected = Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).Where(d => d.Name != "Bella").Select(d => d.Name);
        Assert.Equal(expected, Names(dogs));
    }

    [Fact]
    public void Where_AfterTake_ThenMoreSteps()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age < 9).OrderBy(d => d.Name).Take(5).Where(d => d.Age != 3).Take(3).OrderByDescending(d => d.Age).ThenBy(d => d.Name).Where(d => d.Age > 1);
        var expected = Data.Where(d => d.Age < 9).OrderBy(d => d.Name, StringComparer.Ordinal).Take(5).Where(d => d.Age != 3).Take(3)
            .OrderByDescending(d => d.Age).ThenBy(d => d.Name, StringComparer.Ordinal).Where(d => d.Age > 1).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs));
        Assert.Equal(expected.Count(), dogs.Count());
    }

    [Fact]
    public void Where_AfterTake_WithCollectionAndLinkPredicates()
    {
        var owners = _realm.All<Owner>().OrderBy(o => o.Name).Take(2);
        Assert.Equal(new[] { "Alice", "Bob" }, owners.Where(o => o.ListOfDogs.Any()).ToArray().Select(o => o.Name));
        Assert.Equal("Bob", Assert.Single(owners.Where(o => o.ListOfDogs.Any(d => d.Age > 5))).Name);

        var rex = _realm.All<Dog>().Single(d => d.Name == "Rex");
        Assert.Equal("Alice", Assert.Single(owners.Where(o => o.ListOfDogs.Contains(rex))).Name);
    }

    [Fact]
    public void Where_AfterTake_IsLive()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(4).Where(d => d.Age > 1);
        Assert.Equal(new[] { "Zed", "Fido" }, Names(dogs));

        _realm.Write(() => _realm.All<Dog>().Single(d => d.Name == "Max").Age = 4);
        Assert.Equal(new[] { "Zed", "Max", "Fido" }, Names(dogs));
    }

    [Fact]
    public void Where_AfterTake_OverALink_FollowsChangesToTheLinkedObject()
    {
        _realm.Write(() =>
        {
            _realm.All<Owner>().Single(o => o.Name == "Alice").TopDog = _realm.All<Dog>().Single(d => d.Name == "Rex");
            _realm.All<Owner>().Single(o => o.Name == "Bob").TopDog = _realm.All<Dog>().Single(d => d.Name == "Bella");
        });

        var owners = _realm.All<Owner>().OrderBy(o => o.Name).Take(2).Where(o => o.TopDog!.Age > 3);
        Assert.Equal("Bob", Assert.Single(owners).Name);

        // Only the Dog table changes: the filter step reports it as a dependency, so the results are evaluated again.
        _realm.Write(() => _realm.All<Dog>().Single(d => d.Name == "Rex").Age = 7);
        Assert.Equal(new[] { "Alice", "Bob" }, owners.ToArray().Select(o => o.Name));
    }

    [Fact]
    public void Where_AfterTake_RaisesNotifications()
    {
        // Notifications are computed on the notifier thread, which runs the filter step against its own transaction.
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(4).Where(d => d.Age > 1);
        ChangeSet? lastChanges = null;
        using var token = dogs.SubscribeForNotifications((_, changes) =>
        {
            if (changes != null)
            {
                lastChanges = changes;
            }
        });
        _realm.Refresh();

        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Max").Age = 4));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { 1 }, lastChanges!.InsertedIndices);
        Assert.Equal(new[] { "Zed", "Max", "Fido" }, Names(dogs));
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

    [Fact]
    public void OrderBy_AfterTake_SortsTheLimitedRows()
    {
        var top = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(4);
        Assert.Equal(Sorted().Take(4).OrderBy(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), Names(top.OrderBy(d => d.Name)));
        Assert.Equal(Sorted().Take(4).OrderByDescending(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), Names(top.OrderByDescending(d => d.Name)));

        // A later OrderBy replaces the earlier one.
        Assert.Equal(Sorted().Take(4).OrderBy(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), Names(top.OrderByDescending(d => d.Age).OrderBy(d => d.Name)));
    }

    [Fact]
    public void OrderBy_AfterTake_KeepsTheIncomingOrderOfTies()
    {
        // Ages 1, 5 and 9 appear twice: ties must stay in the order Take produced them, as LINQ's stable OrderBy does.
        var byName = _realm.All<Dog>().OrderBy(d => d.Name).Take(6);
        var expected = Data.OrderBy(d => d.Name, StringComparer.Ordinal).Take(6).OrderBy(d => d.Age).Select(d => d.Name);
        Assert.Equal(expected, Names(byName.OrderBy(d => d.Age)));

        var thenBy = Data.OrderBy(d => d.Name, StringComparer.Ordinal).Take(6).OrderByDescending(d => d.Age).ThenByDescending(d => d.Name, StringComparer.Ordinal).Select(d => d.Name);
        Assert.Equal(thenBy, Names(byName.OrderByDescending(d => d.Age).ThenByDescending(d => d.Name)));
    }

    [Fact]
    public void OrderBy_AfterTake_WithScalarOperatorsAndTake()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(5).OrderByDescending(d => d.Name);
        var expected = Sorted().Take(5).OrderByDescending(d => d.Name, StringComparer.Ordinal).Select(d => d.Name).ToArray();

        Assert.Equal(5, dogs.Count());
        Assert.Equal(expected[0], dogs.First().Name);
        Assert.Equal(expected[^1], dogs.Last().Name);
        Assert.Equal(expected[2], dogs.ElementAt(2).Name);
        Assert.Equal(expected.Take(2), Names(dogs.Take(2)));
    }

    [Fact]
    public void OrderBy_AfterTake_IsLive()
    {
        var top = _realm.All<Dog>().OrderByDescending(d => d.Age).ThenBy(d => d.Name).Take(3).OrderBy(d => d.Name);
        Assert.Equal(new[] { "Bella", "Fido", "Spot" }, Names(top));

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 20 }));
        Assert.Equal(new[] { "Ace", "Bella", "Spot" }, Names(top));
    }

    [Fact]
    public void Take_AfterTake()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name);
        Assert.Equal(Sorted().Take(2).Select(d => d.Name), Names(dogs.Take(5).Take(2)));
        Assert.Equal(Sorted().Take(2).Select(d => d.Name), Names(dogs.Take(2).Take(5)));
    }

    [Fact]
    public void DistinctBy_AfterTake()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).Take(5);
        var expected = Data.OrderBy(d => d.Name, StringComparer.Ordinal).Take(5).DistinctBy(d => d.Age).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs.DistinctBy(d => d.Age)));
    }

    [Fact]
    public void OrderBy_AfterDistinctBy()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).DistinctBy(d => d.Age).OrderByDescending(d => d.Age);
        var expected = Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).OrderByDescending(d => d.Age).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs));
    }

    [Fact]
    public void DistinctBy_KeepsFirstRowOfEachKeyInSortOrder()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name);
        var expected = Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs.DistinctBy(d => d.Age)));
        Assert.Equal(expected.Count(), dogs.DistinctBy(d => d.Age).Count());
    }

    [Fact]
    public void DistinctBy_CompositeKeyAndTake()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name);
        Assert.Equal(Data.Length, dogs.DistinctBy(d => new { d.Name, d.Age }).Count());

        var expected = Sorted().DistinctBy(d => d.Age).Take(2).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs.DistinctBy(d => d.Age).Take(2)));
    }

    [Fact]
    public void DistinctBy_AfterWhere()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age < 9).OrderBy(d => d.Name);
        var expected = Data.Where(d => d.Age < 9).OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs.DistinctBy(d => d.Age)));
    }

    [Fact]
    public void DistinctBy_UnsupportedKey_Throws()
    {
        Assert.Throws<NotSupportedException>(() => _realm.All<Dog>().DistinctBy(d => d.Age + 1).ToList());
        Assert.Throws<NotSupportedException>(() => _realm.All<Dog>().Take(2).DistinctBy(d => d.Age + 1).ToList());
    }

    [Fact]
    public void Distinct_OnObjects_ReturnsEveryRow()
    {
        Assert.Equal(Data.Length, _realm.All<Dog>().Distinct().Count());
        Assert.Equal(2, _realm.All<Dog>().Where(d => d.Age > 5).Distinct().Count());
    }

    [Fact]
    public void Reverse_FlipsTheOrdering()
    {
        var expected = Sorted().Reverse().Select(d => d.Name);
        Assert.Equal(expected, Names(_realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Reverse()));

        Assert.Equal(Data.OrderByDescending(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), Names(_realm.All<Dog>().OrderBy(d => d.Name).Reverse()));
        Assert.Equal(Data.OrderBy(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), Names(_realm.All<Dog>().OrderBy(d => d.Name).Reverse().Reverse()));
    }

    [Fact]
    public void Reverse_WithWhereAndTake()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age != 5).OrderBy(d => d.Age).ThenBy(d => d.Name).Reverse().Take(2);
        var expected = Sorted(d => d.Age != 5).Reverse().Take(2).Select(d => d.Name);
        Assert.Equal(expected, Names(dogs));
    }

    [Fact]
    public void Reverse_AfterTake_ReversesTheLimitedRows()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(3);
        Assert.Equal(Sorted().Take(3).Reverse().Select(d => d.Name), Names(dogs.Reverse()));
        Assert.Equal(Sorted().Take(3).Select(d => d.Name), Names(dogs.Reverse().Reverse()));
        Assert.Equal(Sorted().Take(3).Reverse().Take(2).Select(d => d.Name), Names(dogs.Reverse().Take(2)));
    }

    [Fact]
    public void Reverse_AfterOrderByAfterTake()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Age).ThenBy(d => d.Name).Take(4).OrderBy(d => d.Name).Reverse();
        Assert.Equal(Sorted().Take(4).OrderBy(d => d.Name, StringComparer.Ordinal).Reverse().Select(d => d.Name), Names(dogs));
    }

    [Fact]
    public void Reverse_AfterDistinctBy()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).DistinctBy(d => d.Age).Reverse();
        Assert.Equal(Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).Reverse().Select(d => d.Name), Names(dogs));
    }

    [Fact]
    public void Reverse_WithoutOrdering_ReversesInsertionOrder()
    {
        // Objects are added in Data order and a query without an ordering returns them in that order.
        Assert.Equal(Data.Select(d => d.Name), Names(_realm.All<Dog>()));
        Assert.Equal(Data.Reverse().Select(d => d.Name), Names(_realm.All<Dog>().Reverse()));
        Assert.Equal(Data.Take(3).Reverse().Select(d => d.Name), Names(_realm.All<Dog>().Take(3).Reverse()));
        Assert.Equal(Data.Reverse().Take(3).Select(d => d.Name), Names(_realm.All<Dog>().Reverse().Take(3)));
        Assert.Equal(Data.Where(d => d.Age > 1).Reverse().Select(d => d.Name), Names(_realm.All<Dog>().Where(d => d.Age > 1).Reverse()));
        Assert.Equal(Data.Select(d => d.Name), Names(_realm.All<Dog>().Reverse().Reverse()));
    }

    [Fact]
    public void Reverse_AfterOrderBy_SwapsTiesLikeLinq()
    {
        // Ages 1, 5 and 9 appear twice. LINQ's Reverse also reverses the order of rows that compare equal.
        Assert.Equal(Data.OrderBy(d => d.Age).Reverse().Select(d => d.Name), Names(_realm.All<Dog>().OrderBy(d => d.Age).Reverse()));
        Assert.Equal(Data.OrderBy(d => d.Age).Reverse().Take(3).Select(d => d.Name), Names(_realm.All<Dog>().OrderBy(d => d.Age).Reverse().Take(3)));
    }

    [Fact]
    public void Where_AfterReverse()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).Reverse().Where(d => d.Age > 1);
        Assert.Equal(Data.OrderBy(d => d.Name, StringComparer.Ordinal).Reverse().Where(d => d.Age > 1).Select(d => d.Name), Names(dogs));
        Assert.Equal(Data.Count(d => d.Age > 1), _realm.All<Dog>().Reverse().Count(d => d.Age > 1));
        Assert.Equal(Data.Reverse().First(d => d.Age == 5).Name, _realm.All<Dog>().Reverse().First(d => d.Age == 5).Name);
    }

    [Fact]
    public void OrderBy_AfterReverse_KeepsTheReversedOrderOfTies()
    {
        var dogs = _realm.All<Dog>().Reverse().OrderBy(d => d.Age);
        Assert.Equal(Data.Reverse().OrderBy(d => d.Age).Select(d => d.Name), Names(dogs));
    }

    [Fact]
    public void Reverse_OnAList_ReversesTheListOrder()
    {
        var owner = _realm.All<Owner>().Single(o => o.Name == "Carl");
        _realm.Write(() =>
        {
            foreach (var name in new[] { "Spot", "Rex", "Fido" })
            {
                owner.ListOfDogs.Add(_realm.All<Dog>().Single(d => d.Name == name));
            }
        });

        var dogs = owner.ListOfDogs.AsRealmQueryable();
        Assert.Equal(new[] { "Spot", "Rex", "Fido" }, Names(dogs));
        Assert.Equal(new[] { "Fido", "Rex", "Spot" }, Names(dogs.Reverse()));
        Assert.Equal(new[] { "Fido", "Rex" }, Names(dogs.Reverse().Take(2)));
    }

    [Fact]
    public void Take_OnAList_CountsTheLimitedRows()
    {
        // Core counted every row of a query over a list, ignoring the limit, so the last indices read as null.
        var owner = _realm.All<Owner>().Single(o => o.Name == "Carl");
        _realm.Write(() =>
        {
            foreach (var dog in _realm.All<Dog>())
            {
                owner.ListOfDogs.Add(dog);
            }
        });

        var dogs = owner.ListOfDogs.AsRealmQueryable();
        Assert.Equal(2, dogs.Take(2).Count());
        Assert.Equal(2, dogs.Take(2).AsRealmCollection().Count);
        Assert.Equal(Data.Take(2).Select(d => d.Name), Names(dogs.Take(2)));
        Assert.Equal(2, dogs.Where(d => d.Age > 1).Take(2).AsRealmCollection().Count);
        Assert.Equal(Data.Length, dogs.Take(100).AsRealmCollection().Count);
    }

    [Fact]
    public void Reverse_IndexOfAndContains()
    {
        var dogs = _realm.All<Dog>().Reverse().AsRealmCollection();
        var rex = _realm.All<Dog>().Single(d => d.Name == "Rex");
        Assert.Equal(Data.Length - 1, dogs.IndexOf(rex));
        Assert.True(_realm.All<Dog>().Reverse().Contains(rex));
        Assert.Equal("Rex", _realm.All<Dog>().Reverse().Last().Name);
    }

    [Fact]
    public void Reverse_RaisesNotifications()
    {
        // The notifier must not treat reversed results as being in table order.
        var dogs = _realm.All<Dog>().Reverse();
        ChangeSet? lastChanges = null;
        using var token = dogs.SubscribeForNotifications((_, changes) =>
        {
            if (changes != null)
            {
                lastChanges = changes;
            }
        });
        _realm.Refresh();

        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 2 })));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { 0 }, lastChanges!.InsertedIndices);
        Assert.Empty(lastChanges.DeletedIndices);
        Assert.Equal("Ace", dogs.First().Name);

        RunOnOtherThread(r => r.Write(() => r.Remove(r.All<Dog>().Single(d => d.Name == "Rex"))));
        _realm.Refresh();

        Assert.Equal(new[] { Data.Length }, lastChanges!.DeletedIndices);
    }
}
