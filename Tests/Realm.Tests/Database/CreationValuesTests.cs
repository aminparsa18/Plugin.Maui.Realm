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
using Realms.Exceptions;
using Xunit;
using TestRealmObject = Realms.IRealmObject;

namespace Realms.Tests.Database;

/// <summary>
/// Realm.Add creates a new object together with its primitive values in one native call, and the generated code then
/// skips copying those values again. These tests cover the cases where that could differ from setting each property.
/// </summary>
[Preserve(AllMembers = true)]
public class CreationValuesTests : RealmInstanceTest
{
    [Fact]
    public void Add_StoresEveryPrimitiveType()
    {
        var bytes = new byte[] { 1, 2, 3 };
        var objectId = ObjectId.GenerateNewId();
        var guid = Guid.NewGuid();
        var date = new DateTimeOffset(2026, 12, 13, 10, 0, 0, TimeSpan.Zero);
        var added = new AllTypesObject
        {
            CharProperty = 'x',
            ByteProperty = 7,
            Int16Property = -16,
            Int32Property = 32,
            Int64Property = long.MinValue,
            SingleProperty = 1.5f,
            DoubleProperty = -2.25,
            BooleanProperty = true,
            DateTimeOffsetProperty = date,
            DecimalProperty = 12.345m,
            ObjectIdProperty = objectId,
            GuidProperty = guid,
            RequiredStringProperty = "required ü 字",
            StringProperty = string.Empty,
            ByteArrayProperty = bytes,
            NullableInt32Property = 0,
            NullableDoubleProperty = null,
            NullableGuidProperty = guid,
            Int32CounterProperty = 5,
        };

        _realm.Write(() => _realm.Add(added));

        var stored = _realm.All<AllTypesObject>().Single();
        Assert.Equal('x', stored.CharProperty);
        Assert.Equal((byte)7, stored.ByteProperty);
        Assert.Equal((short)-16, stored.Int16Property);
        Assert.Equal(32, stored.Int32Property);
        Assert.Equal(long.MinValue, stored.Int64Property);
        Assert.Equal(1.5f, stored.SingleProperty);
        Assert.Equal(-2.25, stored.DoubleProperty);
        Assert.True(stored.BooleanProperty);
        Assert.Equal(date, stored.DateTimeOffsetProperty);
        Assert.Equal(12.345m, stored.DecimalProperty);
        Assert.Equal(objectId, stored.ObjectIdProperty);
        Assert.Equal(guid, stored.GuidProperty);
        Assert.Equal("required ü 字", stored.RequiredStringProperty);
        Assert.Equal(string.Empty, stored.StringProperty);
        Assert.Equal(bytes, stored.ByteArrayProperty);
        Assert.Equal(0, stored.NullableInt32Property);
        Assert.Null(stored.NullableDoubleProperty);
        Assert.Null(stored.NullableInt64Property);
        Assert.Equal(guid, stored.NullableGuidProperty);
        Assert.Equal(5, (int)stored.Int32CounterProperty);
    }

    [Fact]
    public void Add_OnManagedCanChangeAValueTheObjectWasCreatedWith()
    {
        var added = new CreationValuesObject { Id = 1, Name = "rename me", Counter = 1 };

        _realm.Write(() => _realm.Add(added));

        Assert.Equal("renamed", added.Name);
        Assert.Equal(2, added.Counter);
        var stored = _realm.Find<CreationValuesObject>(1)!;
        Assert.Equal("renamed", stored.Name);
        Assert.Equal(2, stored.Counter);
    }

    [Fact]
    public void Add_WithDuplicatePrimaryKey_ThrowsAndAddsNothing()
    {
        _realm.Write(() => _realm.Add(new CreationValuesObject { Id = 1, Name = "first" }));

        var duplicate = new CreationValuesObject { Id = 1, Name = "second", Link = new CreationValuesObject { Id = 2, Name = "linked" } };
        _realm.Write(() =>
        {
            Assert.Throws<RealmDuplicatePrimaryKeyValueException>(() => _realm.Add(duplicate));
        });

        Assert.False(duplicate.IsManaged);
        Assert.Single(_realm.All<CreationValuesObject>());
        Assert.Equal("first", _realm.Find<CreationValuesObject>(1)!.Name);
    }

    [Fact]
    public void Add_WithLinkToUnmanagedObject_AddsBoth()
    {
        var added = new CreationValuesObject { Id = 1, Name = "parent", Link = new CreationValuesObject { Id = 2, Name = "child" } };

        _realm.Write(() => _realm.Add(added));

        Assert.Equal(2, _realm.All<CreationValuesObject>().Count());
        Assert.Equal("child", _realm.Find<CreationValuesObject>(1)!.Link!.Name);
        Assert.True(added.Link!.IsManaged);
    }

    [Fact]
    public void Add_RaisesOneInsertionWithTheValuesVisible()
    {
        var notifications = 0;
        string? seen = null;
        using var token = _realm.All<CreationValuesObject>().SubscribeForNotifications((sender, changes) =>
        {
            if (changes?.InsertedIndices.Length == 1)
            {
                notifications++;
                seen = sender[changes.InsertedIndices[0]].Name;
            }
        });
        _realm.Refresh();

        _realm.Write(() => _realm.Add(new CreationValuesObject { Id = 1, Name = "visible" }));
        _realm.Refresh();

        Assert.Equal(1, notifications);
        Assert.Equal("visible", seen);
    }

    [Fact]
    public void Add_WithUpdate_StillUpdatesEveryValue()
    {
        _realm.Write(() => _realm.Add(new CreationValuesObject { Id = 1, Name = "old", Counter = 3 }));

        _realm.Write(() => _realm.Add(new CreationValuesObject { Id = 1, Name = "new" }, update: true));

        var stored = _realm.Find<CreationValuesObject>(1)!;
        Assert.Equal("new", stored.Name);
        Assert.Equal(0, stored.Counter);
    }
}

public partial class CreationValuesObject : TestRealmObject
{
    [PrimaryKey]
    public partial int Id { get; set; }

    public partial string? Name { get; set; }

    public partial int Counter { get; set; }

    public partial CreationValuesObject? Link { get; set; }

    partial void OnManaged()
    {
        if (Name == "rename me")
        {
            Name = "renamed";
            Counter++;
        }
    }
}
