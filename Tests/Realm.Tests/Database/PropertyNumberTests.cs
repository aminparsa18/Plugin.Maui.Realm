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
using Realms.Schema;
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// Generated accessors find a property by its position in the model class (Metadata.GetNumberedProperty). These tests
/// open the Realm with a schema whose order differs from the class (reversed, with an extra property first), so a
/// number that was used as a schema index would read or write the wrong column.
/// </summary>
[Preserve(AllMembers = true)]
public class PropertyNumberTests : RealmInstanceTest
{
    private const string ExtraProperty = "Extra";

    private static readonly DateTimeOffset _when = new(2001, 2, 3, 4, 5, 6, TimeSpan.Zero);
    private static readonly Guid _guid = Guid.Parse("8b5a6f2e-3d1c-4a7b-9e0f-112233445566");

    protected override RealmConfiguration CreateConfiguration(string path)
    {
        var builder = new ObjectSchema.Builder(typeof(ReorderedSchemaObject));
        var classOrder = builder.ToList();
        foreach (var property in classOrder)
        {
            builder.Remove(property.Name);
        }

        builder.Add(Property.FromType<long>(ExtraProperty));
        foreach (var property in Enumerable.Reverse(classOrder))
        {
            builder.Add(property);
        }

        return new RealmConfiguration(path) { Schema = new[] { builder.Build() } };
    }

    [Fact]
    public void Schema_OrderDiffersFromClass()
    {
        var classOrder = ReorderedSchemaObject.RealmSchema.Select(p => p.Name).ToArray();
        Assert.True(_realm.Schema.TryFindObjectSchema(nameof(ReorderedSchemaObject), out var realmSchema));
        var realmOrder = realmSchema.Select(p => p.Name).ToArray();

        // The builder does not keep insertion order after removals, so only check that the orders differ.
        var withoutExtra = realmOrder.Where(n => n != ExtraProperty).ToArray();
        Assert.Contains(ExtraProperty, realmOrder);
        Assert.Equal(classOrder.OrderBy(n => n), withoutExtra.OrderBy(n => n));
        Assert.NotEqual(classOrder, withoutExtra);
        Assert.NotEqual(classOrder[0], realmOrder[0]);
    }

    [Fact]
    public void Add_ThenReadEveryProperty()
    {
        var added = _realm.Write(() => _realm.Add(Create(1)));

        AssertValues(added, 1);
        AssertValues(_realm.Find<ReorderedSchemaObject>(1)!, 1);
        Assert.Equal(0L, added.DynamicApi.Get<long>(ExtraProperty));
    }

    [Fact]
    public void SetEveryProperty_ThenRead()
    {
        var obj = _realm.Write(() => _realm.Add(new ReorderedSchemaObject { Id = 1 }));

        // Read once before and twice after, so values come from native and from the read cache.
        AssertDefaults(obj);

        _realm.Write(() =>
        {
            obj.Name = "name 2";
            obj.Count = 2;
            obj.Ratio = 2.5;
            obj.Flag = true;
            obj.Amount = 2.25m;
            obj.When = _when.AddDays(2);
            obj.Mixed = "mixed 2";
            obj.Ref = _guid;
            obj.Data = new byte[] { 2, 2 };
            obj.Link = obj;
            obj.Numbers.Add(2);
        });

        AssertValues(obj, 2);
        AssertValues(obj, 2);
        Assert.Equal(0L, obj.DynamicApi.Get<long>(ExtraProperty));
    }

    [Fact]
    public void GeneratedAndDynamicAccess_SeeTheSameProperty()
    {
        var obj = _realm.Write(() => _realm.Add(Create(1)));

        _realm.Write(() =>
        {
            obj.DynamicApi.Set(ExtraProperty, 42L);
            obj.DynamicApi.Set(nameof(ReorderedSchemaObject.Count), 7);
        });

        Assert.Equal(7, obj.Count);
        Assert.Equal(42L, obj.DynamicApi.Get<long>(ExtraProperty));

        _realm.Write(() => obj.Ratio = 9.5);
        Assert.Equal(9.5, obj.DynamicApi.Get<double>(nameof(ReorderedSchemaObject.Ratio)));
        Assert.Equal(42L, obj.DynamicApi.Get<long>(ExtraProperty));
    }

    [Fact]
    public void FrozenObject_ReadsEveryProperty()
    {
        var obj = _realm.Write(() => _realm.Add(Create(1)));

        var frozen = Freeze(obj);

        AssertValues(frozen, 1);
        AssertValues(frozen, 1);
    }

    private static ReorderedSchemaObject Create(int n)
    {
        var obj = new ReorderedSchemaObject
        {
            Id = n,
            Name = $"name {n}",
            Count = n,
            Ratio = n + 0.5,
            Flag = true,
            Amount = n + 0.25m,
            When = _when.AddDays(n),
            Mixed = $"mixed {n}",
            Ref = _guid,
            Data = new byte[] { (byte)n, (byte)n },
        };
        obj.Link = obj;
        obj.Numbers.Add(n);
        return obj;
    }

    private static void AssertValues(ReorderedSchemaObject obj, int n)
    {
        Assert.Equal(1, obj.Id);
        Assert.Equal($"name {n}", obj.Name);
        Assert.Equal(n, obj.Count);
        Assert.Equal(n + 0.5, obj.Ratio);
        Assert.True(obj.Flag);
        Assert.Equal(n + 0.25m, obj.Amount);
        Assert.Equal(_when.AddDays(n), obj.When);
        Assert.Equal($"mixed {n}", obj.Mixed.AsString());
        Assert.Equal(_guid, obj.Ref);
        Assert.Equal(new byte[] { (byte)n, (byte)n }, obj.Data);
        Assert.Equal(obj, obj.Link);
        Assert.Equal(new[] { n }, obj.Numbers);
    }

    private static void AssertDefaults(ReorderedSchemaObject obj)
    {
        Assert.Null(obj.Name);
        Assert.Equal(0, obj.Count);
        Assert.Equal(0.0, obj.Ratio);
        Assert.False(obj.Flag);
        Assert.Equal(0m, obj.Amount);
        Assert.Equal(default, obj.When);
        Assert.Equal(RealmValue.Null, obj.Mixed);
        Assert.Null(obj.Ref);
        Assert.Null(obj.Data);
        Assert.Null(obj.Link);
        Assert.Empty(obj.Numbers);
    }
}

public partial class ReorderedSchemaObject : IRealmObject
{
    [PrimaryKey]
    public partial int Id { get; set; }

    public partial string? Name { get; set; }

    public partial int Count { get; set; }

    public partial double Ratio { get; set; }

    public partial bool Flag { get; set; }

    public partial decimal Amount { get; set; }

    public partial DateTimeOffset When { get; set; }

    public partial RealmValue Mixed { get; set; }

    public partial Guid? Ref { get; set; }

    public partial byte[]? Data { get; set; }

    public partial ReorderedSchemaObject? Link { get; set; }

    public partial IList<int> Numbers { get; }
}
