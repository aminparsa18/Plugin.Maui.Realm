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

    // A class as the value, not a (IntPtr, int) tuple: Mono sets up each generic instantiation over a value type the first
    // time a process uses it, which made the first read of a model cost about 0.7 ms on an iPhone; a reference-type value
    // shares code that is already set up.
    private Dictionary<string, NumberedProperty>? _readProperties;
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
    private Dictionary<string, NumberedProperty> BuildReadProperties()
    {
        var result = new Dictionary<string, NumberedProperty>(PropertyIndices.Count);

        // The indices in slot order, in an array rather than a List<IntPtr> (another value-type instantiation).
        var cached = new IntPtr[Schema.Count];
        var cachedCount = 0;
        foreach (var property in Schema)
        {
            if (!PropertyIndices.TryGetValue(property.Name, out var index))
            {
                continue;
            }

            var slot = -1;
            if (IsCacheable(property.Type))
            {
                slot = cachedCount++;
                cached[slot] = index;
            }

            result[property.Name] = new NumberedProperty(property.Name, index, slot);
        }

        if (cachedCount < cached.Length)
        {
            var trimmed = new IntPtr[cachedCount];
            Array.Copy(cached, trimmed, cachedCount);
            cached = trimmed;
        }

        _cachedPropertyIndices = cached;
        _readProperties = result;
        return result;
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
        if (PropertyIndices.TryGetValue(propertyName, out var result))
        {
            return result;
        }

        throw new MissingMemberException(Schema.Name, propertyName);
    }
}
