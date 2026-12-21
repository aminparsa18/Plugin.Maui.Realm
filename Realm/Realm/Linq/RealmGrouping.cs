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
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Realms;

/// <summary>
/// One group of <c>GroupBy(key)</c> over a Realm query: the rows of the query whose key equals <see cref="Key"/>, in the
/// query's order. It is the query <c>source.Where(x =&gt; key(x) == Key)</c>, so it is live, raises its own change
/// notifications, and operators applied to it run in Realm.
/// </summary>
internal sealed class RealmGrouping<TKey, TElement> : RealmResults<TElement>, IGrouping<TKey, TElement>
{
    internal RealmGrouping(Realm realm, Metadata metadata, RealmResultsProvider provider, Expression expression, TKey key)
        : base(realm, metadata, provider, expression)
    {
        Key = key;
    }

    public TKey Key { get; }
}

/// <summary>A persisted property, or a path through links, that is (part of) a GroupBy key.</summary>
internal sealed class GroupKeyPart
{
    // The key selector's expression for this part (its body, or an argument of an anonymous key), with any conversion,
    // so that a group's predicate compares exactly what the key holds: Selector == value.
    public readonly Expression Selector;

    // The persisted names from the queried object down to the value, as ReadPath takes them.
    public readonly IReadOnlyList<string> Names;

    // The C# property names, as change notifications take them ("Owner.Name").
    public readonly string KeyPath;

    public GroupKeyPart(Expression selector, IReadOnlyList<string> names, string keyPath)
    {
        Selector = selector;
        Names = names;
        KeyPath = keyPath;
    }

    // The value of this part in a row, as the key holds it.
    public object? Read(IRealmObjectBase obj)
    {
        var type = Selector.Type;
        var value = RealmResultsVisitor.ReadPath(obj, Names);
        if (type == typeof(RealmValue))
        {
            return value;
        }

        var underlying = Nullable.GetUnderlyingType(type);
        if (value.Type == RealmValueType.Null)
        {
            if (type.IsValueType && underlying == null)
            {
                throw new InvalidOperationException($"The GroupBy key '{KeyPath}' is null for some rows (a link on the path is null), but its type {type.Name} cannot hold null. Use the nullable type in the key selector, for example GroupBy(d => (int?)d.Owner.Age).");
            }

            return null;
        }

        var target = underlying ?? type;
        var boxed = value.AsAny()!;
        return target.IsInstanceOfType(boxed) ? boxed : Convert.ChangeType(boxed, target, CultureInfo.InvariantCulture);
    }
}

/// <summary>The source of a GroupBy: a Realm query over <c>TElement</c>, which builds the groups for its element type.</summary>
internal interface IGroupBySource
{
    IQueryable<TGrouping> GroupBy<TGrouping>(Expression sourceExpression, LambdaExpression keySelector, GroupKeyPart[] parts, ConstructorInfo? anonymousKey);
}

/// <summary>
/// Builds the groups of <c>GroupBy(key)</c> over a query of <typeparamref name="TElement"/>.
/// </summary>
/// <remarks>
/// <c>Queryable.GroupBy</c> reaches the provider as <c>CreateQuery&lt;IGrouping&lt;TKey, TElement&gt;&gt;</c>, generic over the
/// grouping type only. A group must be a type over the exact key type, and making one at run time over a value type would
/// need code generated at run time (NativeAOT, iOS). The key types a persisted property can have are value types from a
/// short list, so each is named here, and only reference-type keys (objects, anonymous keys) are made at run time: those
/// use the code shared by all reference types.
/// </remarks>
internal static class RealmGroupBy<TElement>
{
    public static IQueryable<TGrouping> Create<TGrouping>(Realm realm, Metadata metadata, RealmResultsProvider provider, Expression sourceExpression, LambdaExpression keySelector, GroupKeyPart[] parts, ConstructorInfo? anonymousKey)
    {
        var keyType = typeof(TGrouping).GetGenericArguments()[0];
        var args = new GroupByArguments(realm, metadata, provider, sourceExpression, keySelector, parts, anonymousKey);
        var groups = keyType.IsValueType ? CreateForValueKey(keyType, args) : CreateForReferenceKey(keyType, args);
        return (IQueryable<TGrouping>)groups;
    }

    private static object CreateForValueKey(Type keyType, GroupByArguments args) => keyType switch
    {
        _ when keyType == typeof(int) => Create<int>(args),
        _ when keyType == typeof(int?) => Create<int?>(args),
        _ when keyType == typeof(long) => Create<long>(args),
        _ when keyType == typeof(long?) => Create<long?>(args),
        _ when keyType == typeof(bool) => Create<bool>(args),
        _ when keyType == typeof(bool?) => Create<bool?>(args),
        _ when keyType == typeof(DateTimeOffset) => Create<DateTimeOffset>(args),
        _ when keyType == typeof(DateTimeOffset?) => Create<DateTimeOffset?>(args),
        _ when keyType == typeof(short) => Create<short>(args),
        _ when keyType == typeof(short?) => Create<short?>(args),
        _ when keyType == typeof(byte) => Create<byte>(args),
        _ when keyType == typeof(byte?) => Create<byte?>(args),
        _ when keyType == typeof(char) => Create<char>(args),
        _ when keyType == typeof(char?) => Create<char?>(args),
        _ when keyType == typeof(float) => Create<float>(args),
        _ when keyType == typeof(float?) => Create<float?>(args),
        _ when keyType == typeof(double) => Create<double>(args),
        _ when keyType == typeof(double?) => Create<double?>(args),
        _ when keyType == typeof(decimal) => Create<decimal>(args),
        _ when keyType == typeof(decimal?) => Create<decimal?>(args),
        _ when keyType == typeof(Guid) => Create<Guid>(args),
        _ when keyType == typeof(Guid?) => Create<Guid?>(args),
        _ when keyType == typeof(ObjectId) => Create<ObjectId>(args),
        _ when keyType == typeof(ObjectId?) => Create<ObjectId?>(args),
        _ when keyType == typeof(RealmValue) => Create<RealmValue>(args),
        _ => throw new NotSupportedException($"GroupBy does not support keys of type {keyType}. Group by a persisted property of a supported type, or call ToList() first and group with LINQ to Objects."),
    };

    // A reference-type key (string, byte[], a Realm object, an anonymous key): Create<TKey> over it runs the code shared
    // by all reference types, so making the method at run time needs no new code. Create<string> below makes sure that
    // shared code is compiled.
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "The key type is a reference type: Create<TKey> uses the shared code that Create<string> compiles.")]
    [UnconditionalSuppressMessage("Trimming", "IL2060", Justification = "Create is kept by the DynamicDependency below.")]
    [DynamicDependency(nameof(Create), typeof(RealmGroupBy<>))]
    private static object CreateForReferenceKey(Type keyType, GroupByArguments args)
    {
        if (keyType == typeof(string))
        {
            return Create<string?>(args);
        }

        var method = typeof(RealmGroupBy<TElement>).GetMethod(nameof(Create), BindingFlags.NonPublic | BindingFlags.Static, new[] { typeof(GroupByArguments) })!;
        try
        {
            return method.MakeGenericMethod(keyType).Invoke(null, new object[] { args })!;
        }
        catch (TargetInvocationException tie)
        {
            throw tie.InnerException ?? tie;
        }
    }

    private static LiveSequence<IGrouping<TKey, TElement>> Create<TKey>(GroupByArguments args)
    {
        // The groups in the order of their first row: DistinctBy keeps the first row of each key in the query's order,
        // which is the order LINQ's GroupBy gives its groups.
        var distinctBy = new Func<IQueryable<TElement>, Expression<Func<TElement, TKey>>, IQueryable<TElement>>(Queryable.DistinctBy).Method;
        var firstRows = new RealmResults<TElement>(args.Realm, args.Metadata, args.Provider, Expression.Call(distinctBy, args.SourceExpression, Expression.Quote(args.KeySelector)));

        var groups = new GroupList<TKey>(args);
        var keyPaths = args.Parts.Select(p => p.KeyPath).ToArray();
        return LiveSequence<IGrouping<TKey, TElement>>.Projection(firstRows, groups.GroupOf, keyPaths);
    }

    private sealed class GroupByArguments
    {
        public readonly Realm Realm;
        public readonly Metadata Metadata;
        public readonly RealmResultsProvider Provider;
        public readonly Expression SourceExpression;
        public readonly LambdaExpression KeySelector;
        public readonly GroupKeyPart[] Parts;
        public readonly ConstructorInfo? AnonymousKey;

        public GroupByArguments(Realm realm, Metadata metadata, RealmResultsProvider provider, Expression sourceExpression, LambdaExpression keySelector, GroupKeyPart[] parts, ConstructorInfo? anonymousKey)
        {
            Realm = realm;
            Metadata = metadata;
            Provider = provider;
            SourceExpression = sourceExpression;
            KeySelector = keySelector;
            Parts = parts;
            AnonymousKey = anonymousKey;
        }
    }

    // The group of each key, made once: a group is the query of its key and stays valid as rows change, so the list
    // returns the same group (and its notification subscription) every time it is read.
    private sealed class GroupList<TKey>
    {
        private readonly GroupByArguments _args;
        private readonly Dictionary<object, RealmGrouping<TKey, TElement>> _groups = new();
        private RealmGrouping<TKey, TElement>? _nullGroup;

        public GroupList(GroupByArguments args)
        {
            _args = args;
        }

        public RealmGrouping<TKey, TElement> GroupOf(object firstRow)
        {
            var row = (IRealmObjectBase)firstRow;
            var parts = _args.Parts;
            var values = new object?[parts.Length];
            for (var i = 0; i < parts.Length; i++)
            {
                values[i] = parts[i].Read(row);
            }

            var key = _args.AnonymousKey != null ? _args.AnonymousKey.Invoke(values) : values[0];
            if (key == null)
            {
                return _nullGroup ??= MakeGroup(default!, values);
            }

            if (!_groups.TryGetValue(key, out var group))
            {
                group = MakeGroup((TKey)key, values);
                _groups.Add(key, group);
            }

            return group;
        }

        // source.Where(x => part1 == value1 && part2 == value2 ...)
        private RealmGrouping<TKey, TElement> MakeGroup(TKey key, object?[] values)
        {
            var parts = _args.Parts;
            Expression? body = null;
            for (var i = 0; i < parts.Length; i++)
            {
                var selector = parts[i].Selector;
                var equal = Expression.Equal(selector, Expression.Constant(values[i], selector.Type));
                body = body == null ? equal : Expression.AndAlso(body, equal);
            }

            var predicate = Expression.Lambda<Func<TElement, bool>>(body!, _args.KeySelector.Parameters);
            var where = new Func<IQueryable<TElement>, Expression<Func<TElement, bool>>, IQueryable<TElement>>(Queryable.Where).Method;
            return new RealmGrouping<TKey, TElement>(_args.Realm, _args.Metadata, _args.Provider, Expression.Call(where, _args.SourceExpression, Expression.Quote(predicate)), key);
        }
    }
}
