////////////////////////////////////////////////////////////////////////////
//
// Copyright 2022 Realm Inc.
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
using System.Collections.ObjectModel;
using Realms.Native;
using Realms.Schema;
using Realms.Weaving;

namespace Realms;

internal class Metadata
{
    internal readonly TableKey TableKey;

    internal readonly IRealmObjectHelper Helper;

    internal readonly IReadOnlyDictionary<string, IntPtr> PropertyIndices;

    internal readonly ObjectSchema Schema;

    public Metadata(TableKey tableKey, IRealmObjectHelper helper, IDictionary<string, IntPtr> propertyIndices, ObjectSchema schema)
    {
        TableKey = tableKey;
        Helper = helper;
        PropertyIndices = new ReadOnlyDictionary<string, IntPtr>(propertyIndices);
        Schema = schema;
    }

    private CreationProperty[]? _creationProperties;

    /// <summary>
    /// The properties an added object can be created with in one native call (see Realm.AddInternal): persisted, not the
    /// primary key, of a primitive type (no links, collections or <see cref="RealmValue"/>), and declared by the model
    /// class with the same type. <paramref name="classSchema"/> is the class's own schema; it differs from
    /// <see cref="Schema"/> when the schema was written by hand or the class does not match the file (during a migration).
    /// The rest are copied by the generated code as before.
    /// </summary>
    internal CreationProperty[] GetCreationProperties(ObjectSchema classSchema) => _creationProperties ??= FindCreationProperties(classSchema);

    private CreationProperty[] FindCreationProperties(ObjectSchema classSchema)
    {
        var result = new List<CreationProperty>();
        foreach (var property in Schema)
        {
            var baseType = property.Type & ~PropertyType.Flags;
            if (property.IsPrimaryKey ||
                (property.Type & (PropertyType.Array | PropertyType.Set | PropertyType.Dictionary)) != 0 ||
                baseType is PropertyType.Object or PropertyType.LinkingObjects or PropertyType.RealmValue ||
                !classSchema.TryFindProperty(property.Name, out var classProperty) ||
                classProperty.Type != property.Type ||
                !PropertyIndices.TryGetValue(property.Name, out var index))
            {
                continue;
            }

            result.Add(new CreationProperty(property.Name, index));
        }

        return result.ToArray();
    }

    internal readonly record struct CreationProperty(string Name, IntPtr Index);

    private Dictionary<string, (IntPtr Index, int Slot)>? _readProperties;
    private IntPtr[]? _cachedPropertyIndices;

    /// <summary>
    /// Gets the indices of the persisted properties the read cache holds, in cache-slot order (see
    /// <see cref="ObjectReadCache"/>).
    /// </summary>
    internal IntPtr[] CachedPropertyIndices
    {
        get
        {
            if (_cachedPropertyIndices is null)
            {
                BuildReadProperties();
            }

            return _cachedPropertyIndices!;
        }
    }

    /// <summary>
    /// Gets a property's index, and its slot in the read cache, or -1 when the cache does not hold it.
    /// </summary>
    public IntPtr GetPropertyIndex(string propertyName, out int cacheSlot)
    {
        if ((_readProperties ?? BuildReadProperties()).TryGetValue(propertyName, out var result))
        {
            cacheSlot = result.Slot;
            return result.Index;
        }

        throw new MissingMemberException(Schema.Name, propertyName);
    }

    // The cache holds persisted primitive, string and RealmValue properties: not links, collections or backlinks,
    // which are accessors already, and not byte[], which callers can change.
    private Dictionary<string, (IntPtr Index, int Slot)> BuildReadProperties()
    {
        var result = new Dictionary<string, (IntPtr Index, int Slot)>(PropertyIndices.Count);
        var cached = new List<IntPtr>();
        foreach (var property in Schema)
        {
            if (!PropertyIndices.TryGetValue(property.Name, out var index))
            {
                continue;
            }

            var isCacheable = (property.Type & (PropertyType.Array | PropertyType.Set | PropertyType.Dictionary)) == 0 &&
                              (property.Type & ~PropertyType.Flags) is PropertyType.Int or PropertyType.Bool or PropertyType.String
                                  or PropertyType.Date or PropertyType.Float or PropertyType.Double or PropertyType.RealmValue
                                  or PropertyType.ObjectId or PropertyType.Decimal or PropertyType.Guid;
            var slot = -1;
            if (isCacheable)
            {
                slot = cached.Count;
                cached.Add(index);
            }

            result[property.Name] = (index, slot);
        }

        _cachedPropertyIndices = cached.ToArray();
        _readProperties = result;
        return result;
    }

    public IntPtr GetPropertyIndex(string propertyName)
    {
        if (PropertyIndices.TryGetValue(propertyName, out var result))
        {
            return result;
        }

        throw new MissingMemberException(Schema.Name, propertyName);
    }
}
