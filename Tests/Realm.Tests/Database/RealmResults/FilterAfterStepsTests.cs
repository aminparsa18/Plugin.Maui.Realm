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
/// Filter("...") after Take, Skip, DistinctBy and Reverse: the predicate applies to the rows those steps leave, and the
/// SORT, DISTINCT and LIMIT of the string come after it. Expectations are computed with LINQ to Objects over the same rows.
/// </summary>
[Preserve(AllMembers = true)]
public class FilterAfterStepsTests : RealmInstanceTest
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

    private static void AssertSame((string Name, int Age)[] expected, IQueryable<Dog> actual)
    {
        Assert.Equal(expected.Select(d => d.Name), Names(actual));
        Assert.Equal(expected.Length, actual.Count());
        Assert.Equal(expected.Length, actual.AsRealmCollection().Count);
    }

    [Fact]
    public void Filter_AfterTake_FiltersTheTakenRows()
    {
        for (var n = 0; n <= Data.Length; n++)
        {
            AssertSame(Sorted().Take(n).Where(d => d.Age > 1).ToArray(), SortedDogs.Take(n).Filter("Age > 1"));
        }

        AssertSame(Data.Take(3).Where(d => d.Age > 1).ToArray(), _realm.All<Dog>().Take(3).Filter("Age > 1"));
    }

    [Fact]
    public void Filter_AfterSkip_FiltersTheRemainingRows()
    {
        for (var n = 0; n <= Data.Length; n++)
        {
            AssertSame(Sorted().Skip(n).Where(d => d.Age != 5).ToArray(), SortedDogs.Skip(n).Filter("Age != 5"));
        }

        AssertSame(Sorted().Skip(1).Take(4).Where(d => d.Age > 1).ToArray(), SortedDogs.Skip(1).Take(4).Filter("Age > 1"));
    }

    [Fact]
    public void Filter_AfterDistinctBy_FiltersTheDistinctRows()
    {
        // DistinctBy keeps the first dog of each age in name order: which dog that is decides whether the filter keeps it.
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name).DistinctBy(d => d.Age).Filter("Name BEGINSWITH 'R' OR Name == 'Zed'");
        var expected = Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age)
            .Where(d => d.Name.StartsWith('R') || d.Name == "Zed").ToArray();
        AssertSame(expected, dogs);
    }

    [Fact]
    public void Filter_AfterReverse()
    {
        AssertSame(Sorted().Reverse().Where(d => d.Age > 1).ToArray(), SortedDogs.Reverse().Filter("Age > 1"));
        AssertSame(Sorted().Reverse().Take(3).Where(d => d.Age < 9).ToArray(), SortedDogs.Reverse().Take(3).Filter("Age < 9"));
        AssertSame(Sorted().Take(3).Reverse().Where(d => d.Age > 1).ToArray(), SortedDogs.Take(3).Reverse().Filter("Age > 1"));
    }

    [Fact]
    public void Filter_WithArguments()
    {
        AssertSame(
            Sorted().Take(5).Where(d => d.Age > 1 && d.Name != "Rover").ToArray(),
            SortedDogs.Take(5).Filter("Age > $0 AND Name != $1", 1, "Rover"));

        var rex = _realm.All<Dog>().Single(d => d.Name == "Rex");
        var zed = _realm.All<Dog>().Single(d => d.Name == "Zed");
        _realm.Write(() =>
        {
            _realm.Add(new Owner { Name = "Ann", TopDog = rex });
            _realm.Add(new Owner { Name = "Bob", TopDog = zed });
            _realm.Add(new Owner { Name = "Cid", TopDog = rex });
            _realm.Add(new Owner { Name = "Dee", TopDog = rex });
        });

        var owners = _realm.All<Owner>().OrderBy(o => o.Name).Take(3).Filter("TopDog == $0", rex);
        Assert.Equal(new[] { "Ann", "Cid" }, owners.ToArray().Select(o => o.Name));
        Assert.Equal(2, owners.Count());
    }

    [Fact]
    public void Filter_WithItsOwnSortDistinctAndLimit_AppliesThemAfterTheCondition()
    {
        AssertSame(
            Sorted().Take(5).Where(d => d.Age > 1).OrderByDescending(d => d.Name, StringComparer.Ordinal).Take(2).ToArray(),
            SortedDogs.Take(5).Filter("Age > 1 SORT(Name DESC) LIMIT(2)"));
        AssertSame(
            Sorted().Skip(2).Where(d => d.Age > 1).DistinctBy(d => d.Age).ToArray(),
            SortedDogs.Skip(2).Filter("Age > 1 DISTINCT(Age)"));

        // No condition: only the steps are added.
        AssertSame(
            Sorted().Take(4).OrderBy(d => d.Name, StringComparer.Ordinal).ToArray(),
            SortedDogs.Take(4).Filter("TRUEPREDICATE SORT(Name ASC)"));
        AssertSame(
            Data.OrderBy(d => d.Name, StringComparer.Ordinal).Take(3).ToArray(),
            _realm.All<Dog>().Filter("TRUEPREDICATE SORT(Name ASC) LIMIT(3)"));
    }

    [Fact]
    public void Filter_ChainedAfterTake()
    {
        AssertSame(
            Sorted().Take(5).Where(d => d.Age > 1).Where(d => d.Age < 9).ToArray(),
            SortedDogs.Take(5).Filter("Age > 1").Filter("Age < 9"));

        // The LIMIT of the first string selects rows: the second filters what it leaves.
        AssertSame(
            Sorted().Where(d => d.Age > 1).Take(3).Where(d => d.Age != 5).ToArray(),
            SortedDogs.Filter("Age > 1 LIMIT(3)").Filter("Age != 5"));
        AssertSame(
            Sorted().Take(6).Where(d => d.Age > 1).Where(d => d.Age != 5).ToArray(),
            SortedDogs.Take(6).Where(d => d.Age > 1).Filter("Age != 5"));
    }

    [Fact]
    public void Filter_WithoutRowSelectingSteps_GoesToTheQuery()
    {
        // Without Take, Skip or DistinctBy the condition is part of the query (indexes apply); after them it is a step.
        AssertSame(Sorted().Where(d => d.Age > 1).ToArray(), SortedDogs.Filter("Age > 1"));
        Assert.Contains("Age > 1", SortedDogs.Filter("Age > 1").ToString());
        Assert.Contains("Age > 1", SortedDogs.Reverse().Filter("Age > 1").ToString());
        Assert.DoesNotContain("Age", SortedDogs.Take(4).Filter("Age > 1").ToString());
    }

    [Fact]
    public void Where_AfterFilterWithRowSelectingSteps_FiltersTheSelectedRows()
    {
        // Each case gives a different answer if the Where runs before the steps of the Filter results.
        AssertSame(
            Sorted().Take(5).Where(d => d.Age > 1).Where(d => d.Age != 5).ToArray(),
            SortedDogs.Take(5).Filter("Age > 1").Where(d => d.Age != 5));
        AssertSame(
            Sorted().Take(3).Where(d => d.Age > 1).ToArray(),
            SortedDogs.Filter("TRUEPREDICATE LIMIT(3)").Where(d => d.Age > 1));
        AssertSame(
            Sorted().Skip(4).Where(d => d.Age > 1).Where(d => d.Age != 1).ToArray(),
            SortedDogs.Skip(4).Filter("Age > 1").Where(d => d.Age != 1));
        AssertSame(
            Data.OrderBy(d => d.Name, StringComparer.Ordinal).DistinctBy(d => d.Age).Where(d => d.Name == "Rex" || d.Name == "Zed").ToArray(),
            _realm.All<Dog>().Filter("TRUEPREDICATE SORT(Name ASC) DISTINCT(Age)").Where(d => d.Name == "Rex" || d.Name == "Zed"));
    }

    [Fact]
    public void Linq_AfterFilterWithRowSelectingSteps()
    {
        var firstThree = SortedDogs.Filter("TRUEPREDICATE LIMIT(3)");
        var expected = Sorted().Take(3).ToArray();

        Assert.Equal(expected.Count(d => d.Age > 1), firstThree.Count(d => d.Age > 1));
        Assert.Equal(expected.First(d => d.Age > 1).Name, firstThree.First(d => d.Age > 1).Name);
        Assert.Null(firstThree.FirstOrDefault(d => d.Age > 3));
        Assert.False(firstThree.Any(d => d.Age > 3));

        // A new ordering and Take apply to the three rows.
        AssertSame(
            Sorted().Take(4).OrderBy(d => d.Name, StringComparer.Ordinal).Take(2).ToArray(),
            SortedDogs.Filter("TRUEPREDICATE LIMIT(4)").OrderBy(d => d.Name).Take(2));
        AssertSame(
            Sorted().Take(4).Where(d => d.Age > 1).Reverse().ToArray(),
            SortedDogs.Take(4).Filter("Age > 1").Reverse());

        // Live: Ace sorts first and pushes Zed out of the first three rows.
        var dogs = firstThree.Where(d => d.Age > 1);
        Assert.Equal(new[] { "Zed" }, Names(dogs));
        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 0 }));
        Assert.Empty(Names(dogs));
    }

    [Fact]
    public void Where_AfterFilterWithoutRowSelectingSteps_GoesToTheQuery()
    {
        var dogs = SortedDogs.Filter("Age > 1").Where(d => d.Age < 9);
        AssertSame(Sorted().Where(d => d.Age > 1 && d.Age < 9).ToArray(), dogs);
        Assert.Contains("Age > 1", dogs.ToString());
        Assert.Contains("Age < 9", dogs.ToString());
    }

    [Fact]
    public void Filter_AfterTake_Aggregates()
    {
        var dogs = SortedDogs.Take(5).Filter("Age > 1");
        var expected = Sorted().Take(5).Where(d => d.Age > 1).ToArray();
        Assert.Equal(expected.Sum(d => d.Age), dogs.Sum(d => d.Age));
        Assert.Equal(expected.Max(d => d.Age), dogs.Max(d => d.Age));
        Assert.Equal(expected.Min(d => d.Age), dogs.Min(d => d.Age));
        Assert.Equal(expected[0].Name, dogs.First().Name);
        Assert.Equal(expected[^1].Name, dogs.Last().Name);
    }

    [Fact]
    public void Filter_OnAList()
    {
        var owner = _realm.Write(() => _realm.Add(new Owner { Name = "Carl" }));
        var names = new[] { "Spot", "Rex", "Fido", "Zed", "Max" };
        _realm.Write(() =>
        {
            foreach (var name in names)
            {
                owner.ListOfDogs.Add(_realm.All<Dog>().Single(d => d.Name == name));
            }
        });

        var inList = names.Select(n => Data.Single(d => d.Name == n)).ToArray();
        var dogs = owner.ListOfDogs.AsRealmQueryable();
        AssertSame(inList.Take(3).Where(d => d.Age > 1).ToArray(), dogs.Take(3).Filter("Age > 1"));
        AssertSame(inList.Skip(2).Where(d => d.Age > 1).ToArray(), dogs.Skip(2).Filter("Age > 1"));
        AssertSame(
            inList.OrderBy(d => d.Age).Take(3).Where(d => d.Age > 1).ToArray(),
            dogs.OrderBy(d => d.Age).Take(3).Filter("Age > 1"));

        // Filter on the list itself has no steps before it.
        AssertSame(inList.Where(d => d.Age > 1).ToArray(), owner.ListOfDogs.Filter("Age > 1"));
        AssertSame(
            inList.Where(d => d.Age > 1).OrderBy(d => d.Name, StringComparer.Ordinal).Take(2).ToArray(),
            owner.ListOfDogs.Filter("Age > 1 SORT(Name ASC) LIMIT(2)"));
    }

    [Fact]
    public void Filter_AfterTake_IsLive()
    {
        // Sorted: Max 1, Rex 1, Zed 3, ... Take(3) then Age > 1 leaves Zed.
        var dogs = SortedDogs.Take(3).Filter("Age > 1");
        Assert.Equal(new[] { "Zed" }, Names(dogs));

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 0 }));
        Assert.Empty(Names(dogs));
        Assert.Equal(0, dogs.Count());
    }

    [Fact]
    public void Filter_AfterTake_RaisesNotifications()
    {
        var dogs = SortedDogs.Take(3).Filter("Age > 1");
        ChangeSet? lastChanges = null;
        using var token = dogs.SubscribeForNotifications((_, changes) =>
        {
            if (changes != null)
            {
                lastChanges = changes;
            }
        });
        _realm.Refresh();

        // Ace sorts first and pushes Zed out of the first three rows.
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 0 })));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { 0 }, lastChanges!.DeletedIndices);
        Assert.Empty(lastChanges.InsertedIndices);
        Assert.Empty(Names(dogs));

        // Max (age 1, second after Ace) turns 2: still among the first three rows, and now it passes the filter.
        lastChanges = null;
        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Max").Age = 2));
        _realm.Refresh();

        Assert.NotNull(lastChanges);
        Assert.Equal(new[] { 0 }, lastChanges!.InsertedIndices);
        Assert.Equal(new[] { "Max" }, Names(dogs));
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
