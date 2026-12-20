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
using Realms.Native;
using Realms.Schema;
using Realms.Weaving;

namespace Realms;

internal class Metadata
{
    internal readonly TableKey TableKey;

    internal readonly IRealmObjectHelper Helper;

    internal readonly ObjectSchema Schema;

    // Every property of the schema by name, with its index in this Realm's table and its read-cache slot. The value is a
    // class, not an IntPtr or a tuple: Mono sets up each generic instantiation over a value type the first time a process
    // uses it (Dictionary<string, IntPtr> and ReadOnlyDictionary<string, IntPtr> cost about 0.2 ms when the first Realm was
    // opened on an iPhone), while a reference-type value shares code that is already set up.
    private readonly Dictionary<string, NumberedProperty> _properties;

    // The indices of the cacheable properties in slot order (see ObjectReadCache).
    private readonly IntPtr[] _cachedPropertyIndices;

    public Metadata(TableKey tableKey, IRealmObjectHelper helper, ObjectSchema schema)
    {
        TableKey = tableKey;
        Helper = helper;
        Schema = schema;

        // Core keeps the property indices aligned with the order of the ObjectSchema, persisted and computed properties
        // counted separately. The cache holds persisted primitive, string and RealmValue properties: not links,
        // collections or backlinks, which are accessors already, and not byte[], which callers can change.
        var ordered = schema.OrderedProperties;
        var properties = new Dictionary<string, NumberedProperty>(ordered.Length);
        var cached = new IntPtr[ordered.Length];
        var cachedCount = 0;
        var persisted = -1;
        var computed = -1;
        for (var i = 0; i < ordered.Length; i++)
        {
            var property = ordered[i];
            var index = (IntPtr)(property.Type.IsComputed() ? ++computed : ++persisted);
            var slot = -1;
            if (IsCacheable(property.Type))
            {
                slot = cachedCount++;
                cached[slot] = index;
            }

            properties[property.Name] = new NumberedProperty(property.Name, index, slot);
        }

        if (cachedCount < cached.Length)
        {
            var trimmed = new IntPtr[cachedCount];
            Array.Copy(cached, trimmed, cachedCount);
            cached = trimmed;
        }

        _properties = properties;
        _cachedPropertyIndices = cached;
    }

    internal int PropertyCount => _properties.Count;

    internal IntPtr[] CachedPropertyIndices => _cachedPropertyIndices;

    internal bool TryGetPropertyIndex(string propertyName, out IntPtr index)
    {
        if (_properties.TryGetValue(propertyName, out var property))
        {
            index = property.Index;
            return true;
        }

        index = IntPtr.Zero;
        return false;
    }

    private CreationProperty[]? _creationProperties;

    internal CreationProperty[] GetCreationProperties(ObjectSchema classSchema) => _creationProperties ??= FindCreationProperties(classSchema);

    private CreationProperty[] FindCreationProperties(ObjectSchema classSchema)
    {
        var result = new List<CreationProperty>();
        foreach (var property in Schema.OrderedProperties)
        {
            var baseType = property.Type & ~PropertyType.Flags;
            if (property.IsPrimaryKey ||
                (property.Type & (PropertyType.Array | PropertyType.Set | PropertyType.Dictionary)) != 0 ||
                baseType is PropertyType.Object or PropertyType.LinkingObjects or PropertyType.RealmValue ||
                !classSchema.TryFindProperty(property.Name, out var classProperty) ||
                classProperty.Type != property.Type ||
                !TryGetPropertyIndex(property.Name, out var index))
            {
                continue;
            }

            result.Add(new CreationProperty(property.Name, index));
        }

        return result.ToArray();
    }

    internal readonly record struct CreationProperty(string Name, IntPtr Index);

    public IntPtr GetPropertyIndex(string propertyName, out int cacheSlot)
    {
        if (_properties.TryGetValue(propertyName, out var result))
        {
            cacheSlot = result.Slot;
            return result.Index;
        }

        throw new MissingMemberException(Schema.Name, propertyName);
    }

    private static bool IsCacheable(PropertyType type) =>
        (type & (PropertyType.Array | PropertyType.Set | PropertyType.Dictionary)) == 0 &&
        (type & ~PropertyType.Flags) is PropertyType.Int or PropertyType.Bool or PropertyType.String
            or PropertyType.Date or PropertyType.Float or PropertyType.Double or PropertyType.RealmValue
            or PropertyType.ObjectId or PropertyType.Decimal or PropertyType.Guid;

    // Properties by the number the source generator gives each property of the model class (its position in the class).
    // Filled on first use of each number, by name, so the class's own properties are matched to this Realm's schema
    // whatever its order (migrations, hand-written schemas). Entries are immutable and the array is only ever replaced
    // or written one reference at a time: a Metadata is shared with frozen Realms on other threads, and a lost update
    // is resolved again on the next get.
    private NumberedProperty?[] _numberedProperties = Array.Empty<NumberedProperty?>();

    /// <summary>
    /// Gets the property the model class numbers <paramref name="propertyNumber"/> (see
    /// <see cref="ManagedAccessor"/>.GetValue(int, string)): its index and its read-cache slot.
    /// </summary>
    /// <exception cref="MissingMemberException">The Realm's schema has no property <paramref name="propertyName"/>.</exception>
    internal NumberedProperty GetNumberedProperty(int propertyNumber, string propertyName)
    {
        var numbered = _numberedProperties;

        // The name is the generated code's literal, so the same call site passes the same string: a reference check
        // is enough, and a different name (a number from other generated code) is resolved by name instead.
        if ((uint)propertyNumber < (uint)numbered.Length &&
            numbered[propertyNumber] is { } result &&
            ReferenceEquals(result.Name, propertyName))
        {
            return result;
        }

        return ResolveNumberedProperty(propertyNumber, propertyName);
    }

    private NumberedProperty ResolveNumberedProperty(int propertyNumber, string propertyName)
    {
        // Throws MissingMemberException, and caches nothing, when the schema lacks the property.
        var index = GetPropertyIndex(propertyName, out var slot);
        var result = new NumberedProperty(propertyName, index, slot);

        if (propertyNumber >= 0)
        {
            var numbered = _numberedProperties;
            if (propertyNumber >= numbered.Length)
            {
                var grown = new NumberedProperty?[Math.Max(propertyNumber + 1, numbered.Length * 2)];
                Array.Copy(numbered, grown, numbered.Length);
                grown[propertyNumber] = result;
                _numberedProperties = grown;
            }
            else
            {
                numbered[propertyNumber] = result;
            }
        }

        return result;
    }

    /// <summary>
    /// A model property's index in this Realm's schema and its read-cache slot (-1 when the cache does not hold it).
    /// </summary>
    internal sealed class NumberedProperty
    {
        public readonly string Name;
        public readonly IntPtr Index;
        public readonly int Slot;

        public NumberedProperty(string name, IntPtr index, int slot)
        {
            Name = name;
            Index = index;
            Slot = slot;
        }
    }

    public IntPtr GetPropertyIndex(string propertyName)
    {
        if (_properties.TryGetValue(propertyName, out var result))
        {
            return result.Index;
        }

        throw new MissingMemberException(Schema.Name, propertyName);
    }

    // For the query translator, which has always reported a property missing from this Realm's schema as a missing key.
    internal IntPtr GetPropertyIndexForQuery(string propertyName) => _properties.TryGetValue(propertyName, out var result)
        ? result.Index
        : throw new KeyNotFoundException($"The given key '{propertyName}' was not present in the dictionary.");
}
