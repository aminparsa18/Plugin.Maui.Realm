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
using System.Linq;
using System.Threading;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// DefaultIfEmpty over a Realm query: the rows, or a single default when there are none.
/// </summary>
[Preserve(AllMembers = true)]
public class DefaultIfEmptyTests : RealmInstanceTest
{
    protected override void CustomSetUp()
    {
        base.CustomSetUp();

        _realm.Write(() =>
        {
            _realm.Add(new Dog { Name = "Rex", Age = 1 });
            _realm.Add(new Dog { Name = "Fido", Age = 5 });
            _realm.Add(new Dog { Name = "Spot", Age = 9 });
        });
    }

    [Fact]
    public void DefaultIfEmpty_WhenEmpty_ReturnsASingleNull()
    {
        var none = _realm.All<Dog>().Where(d => d.Age > 100);

        var result = none.DefaultIfEmpty().ToList();
        Assert.Single(result);
        Assert.Null(result[0]);
        Assert.Null(none.DefaultIfEmpty().First());
        Assert.Equal(1, none.DefaultIfEmpty().Count());
    }

    [Fact]
    public void DefaultIfEmpty_WhenNotEmpty_ReturnsTheRows()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age > 2).OrderByDescending(d => d.Name);

        Assert.Equal(new[] { "Spot", "Fido" }, dogs.DefaultIfEmpty().ToArray().Select(d => d!.Name));
        Assert.Equal("Spot", dogs.DefaultIfEmpty().First()!.Name);
    }

    [Fact]
    public void DefaultIfEmpty_WithDefaultValue()
    {
        var fallback = _realm.All<Dog>().Single(d => d.Name == "Rex");

        var none = _realm.All<Dog>().Where(d => d.Age > 100);
        Assert.Same(fallback, none.DefaultIfEmpty(fallback).Single());

        var some = _realm.All<Dog>().Where(d => d.Age > 4);
        Assert.Equal(2, some.DefaultIfEmpty(fallback).Count());
    }

    [Fact]
    public void DefaultIfEmpty_IsEvaluatedEachTimeItIsEnumerated()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age > 100).DefaultIfEmpty();
        Assert.Null(Assert.Single(dogs));

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 200 }));
        Assert.Equal("Ace", Assert.Single(dogs)!.Name);
    }

    [Fact]
    public void DefaultIfEmpty_IsALiveList()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age > 100).DefaultIfEmpty();
        var list = Assert.IsAssignableFrom<IReadOnlyList<Dog?>>(dogs);
        Assert.Equal(1, list.Count);
        Assert.Null(list[0]);
        Assert.Null(((IList)dogs)[0]);

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 200 }));
        Assert.Equal("Ace", Assert.Single(list)!.Name);
    }

    [Fact]
    public void DefaultIfEmpty_RaisesCollectionChanged()
    {
        var dogs = _realm.All<Dog>().Where(d => d.Age > 100).DefaultIfEmpty();
        var events = new List<NotifyCollectionChangedEventArgs>();
        ((INotifyCollectionChanged)dogs).CollectionChanged += (_, e) => events.Add(e);
        _realm.Refresh();
        events.Clear();

        // From the default to rows: read again.
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Ace", Age = 200 })));
        _realm.Refresh();
        Assert.Equal(NotifyCollectionChangedAction.Reset, Assert.Single(events).Action);
        events.Clear();

        // Between rows: the usual events.
        RunOnOtherThread(r => r.Write(() => r.Add(new Dog { Name = "Bo", Age = 300 })));
        _realm.Refresh();
        var added = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Add, added.Action);
        Assert.Equal(1, added.NewStartingIndex);
        events.Clear();

        // Back to the default: read again.
        RunOnOtherThread(r => r.Write(() => r.RemoveRange(r.All<Dog>().Where(d => d.Age > 100))));
        _realm.Refresh();
        Assert.Equal(NotifyCollectionChangedAction.Reset, Assert.Single(events).Action);
        Assert.Null(Assert.Single((IReadOnlyList<Dog?>)dogs));
    }

    [Fact]
    public void DefaultIfEmpty_AfterSelect()
    {
        var ages = _realm.All<Dog>().Where(d => d.Age > 100).Select(d => d.Age);
        Assert.Equal(0, ages.DefaultIfEmpty().Single());
        Assert.Equal(-1, ages.DefaultIfEmpty(-1).Single());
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
