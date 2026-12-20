////////////////////////////////////////////////////////////////////////////
//
// Copyright 2016 Realm Inc.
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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Realms.Helpers;
using Realms.Native;
using Realms.Weaving;

namespace Realms.Schema;

/// <summary>
/// Public description of a class stored in a Realm, as a collection of managed Property objects. To construct
/// a new instance, use the <see cref="Builder">ObjectSchema.Builder</see> API.
/// </summary>
[DebuggerDisplay("Name = {Name}, Properties = {Count}")]
public class ObjectSchema : IReadOnlyCollection<Property>
{
    /// <summary>
    /// Represents the object schema type of an <see cref="ObjectSchema"/>.
    /// </summary>
    public enum ObjectType : byte
    {
        /// <summary>
        /// The value represents a <see cref="IRealmObject"/> schema type.
        /// </summary>
        RealmObject = 0,

        /// <summary>
        /// The value represents a <see cref="IEmbeddedObject"/> schema type.
        /// </summary>
        EmbeddedObject = 1,
    }

    private static readonly ConcurrentDictionary<Type, ObjectSchema> _cache = new();

    // The properties by name. The value is a class wrapping the Property struct: a Dictionary<string, Property> (and its
    // ReadOnlyDictionary) would be generic instantiations over a value type, which Mono sets up the first time a process
    // uses them, and every model's generated schema builds one when the first Realm is opened.
    private readonly Dictionary<string, PropertyEntry> _properties;

    // The properties in the order they were added to the builder, for enumerating and for converting to native without LINQ or dictionary
    // enumerators (each generic instantiation costs something the first time a process uses it).
    private readonly Property[] _ordered;

    // The properties in order, for internal loops that must not go through IEnumerable<Property> (an enumerator over the
    // Property struct is one more instantiation to set up on first use). Callers must not change the array.
    internal Property[] OrderedProperties => _ordered;

    /// <summary>
    /// Gets the name of the original class declaration from which the schema was built.
    /// </summary>
    /// <value>The name of the class.</value>
    public string Name { get; }

    /// <summary>
    /// Gets the number of properties in the schema, which is the persistent properties from the original class.
    /// </summary>
    /// <value>The number of persistent properties for the object.</value>
    public int Count => _ordered.Length;

    internal Property? PrimaryKeyProperty { get; }

    internal Type? Type { get; private set; }

    // The generated helper of Type, created when the schema was built from the type. Helpers are stateless, so every Realm
    // opened with this schema shares it instead of creating its own through reflection.
    internal IRealmObjectHelper? Helper { get; private set; }

    /// <summary>
    /// Gets a <see cref="ObjectType"/> indicating whether this <see cref="ObjectSchema"/> describes
    /// a top level object, an embedded object or an asymmetric object.
    /// </summary>
    /// <value>The type of ObjectSchema.</value>
    public ObjectType BaseType { get; }

    // properties is the builder's copy, owned by this schema from now on.
    private ObjectSchema(string name, ObjectType schemaType, Property[] properties)
    {
        Name = name;
        BaseType = schemaType;

        _ordered = properties;
        _properties = ByName(properties);

        foreach (var property in _ordered)
        {
            if (!property.IsPrimaryKey)
            {
                continue;
            }

            if (PrimaryKeyProperty != null)
            {
                var pkProperties = _ordered.Where(p => p.IsPrimaryKey).Select(p => p.Name);
                throw new ArgumentException($"This schema already contains more than one property that is designated as primary key: {string.Join(",", pkProperties)}", nameof(properties));
            }

            PrimaryKeyProperty = property;
        }
    }

    // The schema of a model type: the generated static schema's properties (immutable, so shared rather than copied through a
    // Builder) with the type and its helper attached. The generated schema itself is public and stays without a type.
    private ObjectSchema(ObjectSchema generated, Type type, IRealmObjectHelper helper)
    {
        Name = generated.Name;
        BaseType = generated.BaseType;
        _properties = generated._properties;
        _ordered = generated._ordered;
        PrimaryKeyProperty = generated.PrimaryKeyProperty;
        Type = type;
        Helper = helper;
    }

    internal ObjectSchema(in SchemaObject native)
    {
        Name = native.name!;
        BaseType = native.table_type;
        _ordered = new Property[native.properties.Count];
        for (var i = 0; i < _ordered.Length; i++)
        {
            _ordered[i] = new Property(native.properties[i]);
        }

        _properties = ByName(_ordered);
        if (native.primary_key)
        {
            PrimaryKeyProperty = _properties[native.primary_key!].Value;
        }
    }

    /// <summary>
    /// Looks for a <see cref="Property"/> by <see cref="Property.Name"/>.
    /// Failure to find means it is not regarded as a property to persist in a <see cref="Realm"/>.
    /// </summary>
    /// <returns><c>true</c>, if a <see cref="Property"/> was found matching <see cref="Property.Name"/>;
    /// <c>false</c> otherwise.</returns>
    /// <param name="name"><see cref="Property.Name"/> of the <see cref="Property"/> to match exactly.</param>
    /// <param name="property"><see cref="Property"/> returned only if found matching Name.</param>
    public bool TryFindProperty(string name, out Property property)
    {
        Argument.NotNullOrEmpty(name, nameof(name));

        if (_properties.TryGetValue(name, out var entry))
        {
            property = entry.Value;
            return true;
        }

        property = default;
        return false;
    }

    /// <summary>
    /// Create a mutable <see cref="Builder"/> containing the properties in this schema.
    /// </summary>
    /// <returns>
    /// A <see cref="Builder"/> instance that can be used to mutate the schema and eventually
    /// produce a new one by calling <see cref="Builder.Build"/>.
    /// </returns>
    public Builder GetBuilder()
    {
        var builder = new Builder(Name, BaseType);
        foreach (var prop in this)
        {
            builder.Add(prop);
        }

        builder.Type = Type;
        builder.Helper = Helper;

        return builder;
    }

    private static Dictionary<string, PropertyEntry> ByName(Property[] properties)
    {
        var result = new Dictionary<string, PropertyEntry>(properties.Length);
        foreach (var property in properties)
        {
            result.Add(property.Name, new PropertyEntry(property));
        }

        return result;
    }

    private sealed class PropertyEntry
    {
        public readonly Property Value;

        public PropertyEntry(Property value)
        {
            Value = value;
        }
    }

    /// <inheritdoc/>
    public IEnumerator<Property> GetEnumerator() => ((IEnumerable<Property>)_ordered).GetEnumerator();

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    internal static ObjectSchema FromType(Type type)
    {
        Argument.NotNull(type, nameof(type));

        return _cache.GetOrAdd(type, static t => FromGeneratedSchema(t));
    }

    private static ObjectSchema FromGeneratedSchema(Type type)
    {
        Argument.Ensure(type.IsRealmObject() || type.IsEmbeddedObject(),
            $"The class {type.FullName} must descend directly from either RealmObject or EmbeddedObject", nameof(type));

        var helper = WovenAttribute.CreateHelper(type);
        var generated = helper.ObjectSchema;
        if (generated.Count == 0)
        {
            throw new InvalidOperationException($"No properties in {type.Name}. A Realm model needs at least one persisted property.");
        }

        return new ObjectSchema(generated, type, helper);
    }

    internal unsafe SchemaObject ToNative(Arena arena)
    {
        var properties = new MarshaledVector<SchemaProperty>(null, 0);
        if (_ordered.Length > 0)
        {
            var buffer = arena.Allocate<SchemaProperty>(_ordered.Length);
            for (var i = 0; i < _ordered.Length; i++)
            {
                buffer.Data[i] = _ordered[i].ToNative(arena);
            }

            properties = new MarshaledVector<SchemaProperty>(buffer.Data, buffer.Length);
        }

        return new()
        {
            name = StringValue.AllocateFrom(Name, arena),
            table_type = BaseType,
            properties = properties,
            primary_key = StringValue.AllocateFrom(PrimaryKeyProperty?.Name, arena)
        };
    }

    /// <summary>
    /// A mutable builder that allows you to construct an <see cref="ObjectSchema"/> instance.
    /// </summary>
    public class Builder : SchemaBuilderBase<Property>
    {
        internal Type? Type;

        internal IRealmObjectHelper? Helper;

        /// <summary>
        /// Gets or sets the name of the class described by the builder.
        /// </summary>
        /// <value>The name of the class.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating the object's <see cref="ObjectType"/> this <see cref="Builder"/> describes.
        /// </summary>
        /// <value><see cref="ObjectType"/> of the schema of the object.</value>
        public ObjectType RealmSchemaType { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Builder"/> class with the provided name.
        /// </summary>
        /// <param name="name">The name of the <see cref="ObjectSchema"/> this builder describes.</param>
        /// <param name="schemaType">The <see cref="ObjectType"/> of the object this builder describes.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="name"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Thrown if <paramref name="name"/> is the empty string.</exception>
        public Builder(string name, ObjectType schemaType = ObjectType.RealmObject)
        {
            Argument.NotNullOrEmpty(name, nameof(name));

            Name = name;
            RealmSchemaType = schemaType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Builder"/> class populated with properties from the
        /// provided <paramref name="type"/>.
        /// </summary>
        /// <param name="type">
        /// The <see cref="System.Type"/> that will be used to populate the builder. It must be a <see cref="IRealmObject"/> or
        /// an <see cref="IEmbeddedObject"/> inheritor.
        /// </param>
        /// <remarks>
        /// If you want to use strongly typed API, such as <see cref="Realm.Add{T}(T, bool)">Realm.Add&lt;T&gt;</see> or
        /// <see cref="Realm.All{T}">Realm.All&lt;T&gt;</see>, you must use this method to build your schema.
        /// <br/>
        /// Adding new properties is fully supported, but removing or changing properties defined on the class will result
        /// in runtime errors being thrown if those properties are accessed via the object property accessors.
        /// </remarks>
        /// <example>
        /// <code>
        /// class Person : RealmObject
        /// {
        ///     public partial string Name { get; set; }
        /// }
        ///
        /// var personSchema = new Builder(typeof(Person));
        ///
        /// // someTagsCollection is a collection of tags determined at runtime - e.g. obtained
        /// // from a REST API.
        /// foreach (var tag in someTagsCollection)
        /// {
        ///     personSchema.Add(Property.Primitive(tag, RealmValueType.Bool));
        /// }
        ///
        /// var config = new RealmConfiguration
        /// {
        ///     Schema = new[] { personSchema.Build() }
        /// }
        /// using var realm = Realm.GetInstance(config);
        ///
        /// // Query for all people with a particular tag
        /// var tag = "Tall";
        /// var matches = realm.All&lt;Person&gt;().Filter($"{tag} = TRUE");
        ///
        /// // Get/set the tag of a particular person
        /// var hasTag = person.DynamicApi.Get&lt;bool&gt;(tag);
        /// person.DynamicApi.Set(tag, true);
        /// </code>
        /// </example>
        public Builder(Type type)
        {
            Argument.NotNull(type, nameof(type));
            Argument.Ensure(type.IsRealmObject() || type.IsEmbeddedObject(),
                $"The class {type.FullName} must descend directly from either RealmObject or EmbeddedObject", nameof(type));

            RealmSchemaType = type.GetRealmSchemaType();

            // The generated helper returns the model's generated static schema; no reflection over the model's members.
            Helper = WovenAttribute.CreateHelper(type);
            var objectSchema = Helper.ObjectSchema;
            Name = objectSchema.Name;

            foreach (var prop in objectSchema)
            {
                Add(prop);
            }

            if (Count == 0)
            {
                throw new InvalidOperationException($"No properties in {type.Name}. A Realm model needs at least one persisted property.");
            }

            Type = type;
        }

        /// <summary>
        /// Constructs an <see cref="ObjectSchema"/> from the properties added to this <see cref="Builder"/>.
        /// </summary>
        /// <returns>An immutable <see cref="ObjectSchema"/> instance that contains the properties added to the <see cref="Builder"/>.</returns>
        public ObjectSchema Build() => new(Name, RealmSchemaType, ToArray()) { Type = Type, Helper = Helper };

        /// <summary>
        /// Adds a new <see cref="Property"/> to this <see cref="Builder"/>.
        /// </summary>
        /// <param name="item">The <see cref="Property"/> to add.</param>
        /// <returns>The original <see cref="Builder"/> instance to enable chaining multiple <see cref="Add(Property)"/> calls.</returns>
        public new Builder Add(Property item)
        {
            base.Add(item);

            return this;
        }

        private protected override string GetKey(Property item) => item.Name;
    }
}
