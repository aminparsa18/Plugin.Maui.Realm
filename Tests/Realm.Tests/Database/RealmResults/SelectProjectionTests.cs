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
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// Select of a persisted property, a link path, the object itself or a computed value. Operators applied after the Select
/// run in memory.
/// </summary>
[Preserve(AllMembers = true)]
public class SelectProjectionTests : RealmInstanceTest
{
    private static readonly (string Name, int Age)[] Data =
    {
        ("Rex", 1), ("Fido", 5), ("Spot", 9), ("Rover", 5), ("Max", 1),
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

            var dogs = _realm.All<Dog>();
            _realm.Add(new Owner { Name = "Alice", TopDog = dogs.Single(d => d.Name == "Rex") });
            _realm.Add(new Owner { Name = "Bob", TopDog = dogs.Single(d => d.Name == "Rex") });
            _realm.Add(new Owner { Name = "Carl", TopDog = dogs.Single(d => d.Name == "Spot") });
            _realm.Add(new Owner { Name = "Nobody" });
        });
    }

    [Fact]
    public void Select_Property_AfterFilterAndOrdering()
    {
        var names = _realm.All<Dog>().Where(d => d.Age > 2).OrderBy(d => d.Name).Select(d => d.Name).ToList();
        Assert.Equal(Data.Where(d => d.Age > 2).OrderBy(d => d.Name, StringComparer.Ordinal).Select(d => d.Name), names);

        var ages = _realm.All<Dog>().OrderByDescending(d => d.Age).ThenBy(d => d.Name).Select(d => d.Age).ToArray();
        Assert.Equal(Data.OrderByDescending(d => d.Age).ThenBy(d => d.Name, StringComparer.Ordinal).Select(d => d.Age), ages);
    }

    [Fact]
    public void Select_ThenOperatorsRunInMemory()
    {
        var ages = _realm.All<Dog>().Select(d => d.Age);
        Assert.Equal(new[] { 1, 5, 9 }, ages.Distinct().OrderBy(a => a).ToArray());
        Assert.Equal(Data.Sum(d => d.Age), ages.Sum());
        Assert.Equal(9, ages.Max());
        Assert.Equal(Data.Average(d => d.Age), ages.Average());
        Assert.Equal(Data.Length, ages.Count());
        Assert.True(ages.Any(a => a > 8));
        Assert.Equal(new[] { 1, 5 }, ages.OrderBy(a => a).Distinct().Take(2).ToArray());
        Assert.Equal(new[] { 5, 9 }, ages.Distinct().OrderBy(a => a).Skip(1).ToArray());
        Assert.Equal(Data.GroupBy(d => d.Age).Count(), ages.GroupBy(a => a).Count());
    }

    [Fact]
    public void Select_OverCollectionPredicateAndLinks()
    {
        var owners = _realm.All<Owner>();
        Assert.Equal(new[] { "Alice", "Bob", "Carl" }, owners.Where(o => o.TopDog != null).OrderBy(o => o.Name).Select(o => o.Name).ToArray());
        Assert.Equal(new[] { "Rex", "Rex", "Spot", null }, owners.OrderBy(o => o.Name).Select(o => o.TopDog!.Name).ToArray());
        Assert.Equal(new int?[] { 1, 1, 9, null }, owners.OrderBy(o => o.Name).Select(o => (int?)o.TopDog!.Age).ToArray());
    }

    [Fact]
    public void Select_ObjectProperty_ReturnsManagedObjects()
    {
        var topDogs = _realm.All<Owner>().Where(o => o.TopDog != null).Select(o => o.TopDog).Distinct().ToList();
        Assert.Equal(new[] { "Rex", "Spot" }, topDogs.Select(d => d!.Name!).OrderBy(n => n, StringComparer.Ordinal).ToArray());
        Assert.All(topDogs, d => Assert.True(d!.IsManaged));
    }

    [Fact]
    public void Select_IsEvaluatedEachTimeItIsEnumerated()
    {
        var names = _realm.All<Dog>().Where(d => d.Age > 5).Select(d => d.Name);
        Assert.Equal(new[] { "Spot" }, names.ToArray());

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 20 }));
        Assert.Equal(new[] { "Ace", "Spot" }, names.OrderBy(n => n, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void Select_IsALiveList()
    {
        var names = _realm.All<Dog>().Select(d => d.Name);
        var list = Assert.IsAssignableFrom<IReadOnlyList<string?>>(names);
        Assert.Equal(Data.Length, list.Count);
        Assert.Equal("Fido", list[1]);
        Assert.Equal("Spot", ((IList)names)[2]);

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 20 }));
        Assert.Equal(Data.Length + 1, list.Count);
        Assert.Equal("Ace", list[^1]);
    }

    [Fact]
    public void Select_RaisesCollectionChanged()
    {
        var names = _realm.All<Dog>().Select(d => d.Name);
        var events = new List<NotifyCollectionChangedEventArgs>();
        var countChanges = 0;
        ((INotifyCollectionChanged)names).CollectionChanged += (sender, e) =>
        {
            Assert.Same(names, sender);
            events.Add(e);
        };
        ((INotifyPropertyChanged)names).PropertyChanged += (_, e) => countChanges += e.PropertyName == "Count" ? 1 : 0;
        _realm.Refresh();

        // The first delivery has no change set, so the list asks to be read again.
        Assert.Equal(NotifyCollectionChangedAction.Reset, Assert.Single(events).Action);
        events.Clear();

        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 20 })));
        _realm.Refresh();
        var added = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Add, added.Action);
        Assert.Equal(Data.Length, added.NewStartingIndex);
        Assert.Equal("Ace", Assert.Single(added.NewItems!.Cast<string>()));
        events.Clear();

        // A change of the projected property replaces the value.
        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Fido").Name = "Fido II"));
        _realm.Refresh();
        var replaced = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Replace, replaced.Action);
        Assert.Equal(1, replaced.NewStartingIndex);
        Assert.Equal("Fido II", Assert.Single(replaced.NewItems!.Cast<string>()));
        events.Clear();

        // A change of another property changes no value.
        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Rex").Age = 30));
        _realm.Refresh();
        Assert.Empty(events);

        RunOnOtherThread(r => r.Write(() => r.Remove(r.All<Dog>().Single(d => d.Name == "Spot"))));
        _realm.Refresh();
        var removed = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Remove, removed.Action);
        Assert.Equal(2, removed.OldStartingIndex);
        Assert.True(countChanges >= 3);
    }

    [Fact]
    public void Select_OverALink_FollowsTheLinkedObject()
    {
        var topDogNames = _realm.All<Owner>().Where(o => o.TopDog != null).OrderBy(o => o.Name).Select(o => o.TopDog!.Name);
        var events = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)topDogNames).CollectionChanged += (_, e) => events.Add(e);
        _realm.Refresh();
        events.Clear();

        // Carl's top dog is Spot.
        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Spot").Name = "Spotty"));
        _realm.Refresh();
        var replaced = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Replace, replaced.Action);
        Assert.Equal(2, replaced.NewStartingIndex);
        Assert.Equal("Spotty", ((IReadOnlyList<string?>)topDogNames)[2]);
    }

    [Fact]
    public void Select_UnsubscribingStopsEvents()
    {
        var names = _realm.All<Dog>().Select(d => d.Name);
        var events = 0;
        NotifyCollectionChangedEventHandler handler = (_, _) => events++;
        ((INotifyCollectionChanged)names).CollectionChanged += handler;
        _realm.Refresh();
        ((INotifyCollectionChanged)names).CollectionChanged -= handler;
        events = 0;

        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 20 })));
        _realm.Refresh();
        Assert.Equal(0, events);
    }

    [Fact]
    public void Select_IsReadOnly()
    {
        var names = (IList)_realm.All<Dog>().Select(d => d.Name);
        Assert.True(names.IsReadOnly);
        Assert.Throws<NotSupportedException>(() => names.Add("x"));
        Assert.Equal(1, names.IndexOf("Fido"));
        Assert.True(names.Contains("Max"));
    }

    [Fact]
    public void Select_Identity_KeepsALiveQuery()
    {
        var query = _realm.All<Dog>().Where(d => d.Age > 2).Select(d => d);
        Assert.IsAssignableFrom<IRealmCollection<Dog>>(query);
        Assert.Equal(3, query.Count());
        Assert.Equal(3, query.AsRealmCollection().Count);
    }

    [Fact]
    public void Select_QuerySyntax()
    {
        var names = (from d in _realm.All<Dog>() where d.Age > 4 orderby d.Name select d.Name).ToArray();
        Assert.Equal(new[] { "Fido", "Rover", "Spot" }, names);
    }

    [Fact]
    public void Select_WithIndex_Throws()
    {
        Assert.Throws<NotSupportedException>(() => _realm.All<Dog>().Select((d, i) => d.Name).ToList());
    }

    private sealed class DogViewModel
    {
        public DogViewModel(Dog dog)
        {
            Title = $"{dog.Name} ({dog.Age})";
        }

        public string Title { get; }
    }

    [Fact]
    public void Select_Computed_MatchesLinqToObjects()
    {
        var dogs = _realm.All<Dog>().OrderBy(d => d.Name);
        var data = Data.OrderBy(d => d.Name, StringComparer.Ordinal).ToArray();

        Assert.Equal(data.Select(d => new { d.Name, d.Age }), dogs.Select(d => new { Name = d.Name!, d.Age }).ToArray());
        Assert.Equal(data.Select(d => d.Age * 2), dogs.Select(d => d.Age * 2).ToArray());
        Assert.Equal(data.Select(d => d.Name.Length), dogs.Select(d => d.Name!.Length).ToArray());
        Assert.Equal(data.Select(d => $"{d.Name} ({d.Age})"), dogs.Select(d => new DogViewModel(d)).ToArray().Select(vm => vm.Title));
        Assert.Equal(data.Select(d => (d.Name, d.Age > 2)), dogs.Select(d => ValueTuple.Create(d.Name!, d.Age > 2)).ToArray());

        var factor = 3;
        Assert.Equal(data.Select(d => d.Age * factor), dogs.Select(d => d.Age * factor).ToArray());
    }

    [Fact]
    public void Select_Computed_OverLinksAndCollections()
    {
        var owners = _realm.All<Owner>().OrderBy(o => o.Name);
        Assert.Equal(new[] { "Rex", "Rex", "Spot", "none" }, owners.Select(o => o.TopDog == null ? "none" : o.TopDog.Name!).ToArray());
        Assert.Equal(new[] { 2, 2, 10, -1 }, owners.Select(o => o.TopDog != null ? o.TopDog.Age + 1 : -1).ToArray());
        Assert.Equal(new[] { 0, 0, 0, 0 }, owners.Select(o => o.ListOfDogs.Count).ToArray());
        Assert.Equal(4, owners.Select(o => new { o.Name, Dogs = o.ListOfDogs }).Count());
    }

    [Fact]
    public void Select_Computed_IsALiveList()
    {
        var titles = (IReadOnlyList<string>)_realm.All<Dog>().Where(d => d.Age > 4).OrderBy(d => d.Name).Select(d => d.Name + "!");
        Assert.Equal(new[] { "Fido!", "Rover!", "Spot!" }, titles);

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 7 }));
        Assert.Equal(4, titles.Count);
        Assert.Equal("Ace!", titles[0]);
    }

    [Fact]
    public void Select_Computed_RaisesReplaceOnlyForPropertiesItReads()
    {
        var pairs = _realm.All<Dog>().OrderBy(d => d.Name).Select(d => new { d.Name, Double = d.Age * 2 });
        var events = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)pairs).CollectionChanged += (_, e) => events.Add(e);
        _realm.Refresh();
        events.Clear();

        // Vaccinated is not read: no event.
        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Rex").Vaccinated = true));
        _realm.Refresh();
        Assert.Empty(events);

        // Age is read: the value of Rex (third by name) is replaced.
        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Rex").Age = 30));
        _realm.Refresh();
        var replaced = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Replace, replaced.Action);
        Assert.Equal(2, replaced.NewStartingIndex);
        Assert.Equal(60, pairs.ToArray()[2].Double);
    }

    [Fact]
    public void Select_Computed_FromTheWholeObject_RaisesReplaceForAnyChange()
    {
        // The selector receives the object, so any property can change its value.
        var titles = _realm.All<Dog>().OrderBy(d => d.Name).Select(d => new DogViewModel(d));
        var events = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)titles).CollectionChanged += (_, e) => events.Add(e);
        _realm.Refresh();
        events.Clear();

        RunOnOtherThread(r => r.Write(() => r.All<Dog>().Single(d => d.Name == "Rex").Age = 30));
        _realm.Refresh();
        var replaced = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Replace, replaced.Action);
        Assert.Equal("Rex (30)", ((IReadOnlyList<DogViewModel>)titles)[2].Title);
    }

    [Fact]
    public void Select_Computed_OverACollection_RaisesReplaceWhenItChanges()
    {
        var counts = _realm.All<Owner>().OrderBy(o => o.Name).Select(o => o.ListOfDogs.Count);
        var events = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)counts).CollectionChanged += (_, e) => events.Add(e);
        _realm.Refresh();
        events.Clear();

        RunOnOtherThread(r => r.Write(() => r.All<Owner>().Single(o => o.Name == "Bob").ListOfDogs.Add(r.All<Dog>().First())));
        _realm.Refresh();
        var replaced = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Replace, replaced.Action);
        Assert.Equal(1, replaced.NewStartingIndex);
        Assert.Equal(1, ((IReadOnlyList<int>)counts)[1]);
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
            throw caught;
        }
    }
}
