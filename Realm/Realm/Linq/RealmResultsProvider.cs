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
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Realms;

internal class RealmResultsProvider : IQueryProvider
{
    private readonly Realm _realm;
    private readonly Metadata? _metadata;

    private Metadata Metadata => _metadata ?? throw new NotSupportedException("Realm queries are not supported on collections of primitives");

    internal RealmResultsProvider(Realm realm, Metadata? metadata)
    {
        _realm = realm;
        _metadata = metadata;
    }

    internal RealmResultsVisitor MakeVisitor() => new RealmResultsVisitor(_realm, Metadata);

    // Enumeration and scalar operators (Count, Any, First, ...) must see the same expression, or the same
    // predicate can be accepted by one and rejected or translated differently by the other.
    internal static Expression PrepareExpression(Expression expression) =>
        PredicateSimplifier.Simplify(PartialEvaluator.EvaluateIndependentSubtrees(expression));

    public IQueryable<T> CreateQuery<T>(Expression expression)
    {
        if (expression is MethodCallExpression { Method.Name: nameof(Queryable.Select), Arguments.Count: 2 } select &&
            select.Method.DeclaringType == typeof(Queryable) &&
            !RealmResultsVisitor.IsIdentitySelector((LambdaExpression)StripQuotes(select.Arguments[1])))
        {
            return CreateProjection<T>(select);
        }

        if (expression is MethodCallExpression { Method.Name: nameof(Queryable.DefaultIfEmpty) } defaultIfEmpty &&
            defaultIfEmpty.Method.DeclaringType == typeof(Queryable))
        {
            return CreateDefaultIfEmpty<T>(defaultIfEmpty);
        }

        if (expression is MethodCallExpression { Method.Name: nameof(Queryable.GroupBy) } groupBy &&
            groupBy.Method.DeclaringType == typeof(Queryable))
        {
            return CreateGroupBy<T>(groupBy);
        }

        // If that line is changed, make sure to update the non-generic CreateQuery below!
        return new RealmResults<T>(_realm, Metadata, this, expression);
    }

    private static Expression StripQuotes(Expression e)
    {
        while (e.NodeType == ExpressionType.Quote)
        {
            e = ((UnaryExpression)e).Operand;
        }

        return e;
    }

    // Select(x => ...) over a Realm query: a live list of the projected values (see LiveSequence). Every operator applied
    // after Select runs in memory over those values.
    private LiveSequence<T> CreateProjection<T>(MethodCallExpression select)
    {
        var lambda = (LambdaExpression)StripQuotes(select.Arguments[1]);
        if (lambda.Parameters.Count != 1)
        {
            throw new NotSupportedException("Select with the index of the row is not supported. Materialize the query first with ToList() or AsEnumerable() and use LINQ to objects.");
        }

        var source = (ILiveSequenceSource)CreateQuery(select.Arguments[0]);
        var body = lambda.Body;
        while (body.NodeType is ExpressionType.Convert or ExpressionType.ConvertChecked)
        {
            body = ((UnaryExpression)body).Operand;
        }

        // A persisted property or a path through links: read without running the selector.
        var visitor = MakeVisitor();
        if (body is MemberExpression member && !IsCollection(body.Type) && visitor.TryGetPersistedPath(member, out var names))
        {
            return LiveSequence<T>.Projection(source, obj => RealmResultsVisitor.ReadPath((IRealmObjectBase)obj, names).As<T>(), KeyPathsCollection.Of(CSharpPath(member)));
        }

        // Anything else (new { d.Name, d.Age }, d.Price * d.Quantity, new NoteViewModel(d), ...): the selector runs on each
        // object when its value is read. Values change when a property the selector reads changes.
        var parameter = Expression.Parameter(typeof(object), "obj");
        var projected = new ParameterReplacer(lambda.Parameters[0], Expression.Convert(parameter, lambda.Parameters[0].Type)).Visit(lambda.Body);
        if (projected.Type != typeof(T))
        {
            projected = Expression.Convert(projected, typeof(T));
        }

        var project = Expression.Lambda<Func<object, T>>(projected, parameter).Compile();
        return LiveSequence<T>.Projection(source, project, SelectorKeyPaths.Of(lambda, visitor));
    }

    // The C# property names of a member path, as change notifications take them ("Owner.Name").
    private static string CSharpPath(MemberExpression member)
    {
        var names = new List<string>();
        for (var m = member; m != null; m = m.Expression as MemberExpression)
        {
            names.Insert(0, m.Member.Name);
        }

        return string.Join(".", names);
    }

    private sealed class ParameterReplacer : ExpressionVisitor
    {
        private readonly ParameterExpression _parameter;
        private readonly Expression _replacement;

        public ParameterReplacer(ParameterExpression parameter, Expression replacement)
        {
            _parameter = parameter;
            _replacement = replacement;
        }

        protected override Expression VisitParameter(ParameterExpression node) => node == _parameter ? _replacement : node;
    }

    // The properties a selector reads, as notification key paths. When every use of the object is a path of persisted
    // properties that ends at a value (d.Name, d.Owner.Name.Length reads Owner.Name), the projected values change only
    // when those change. Otherwise (the object itself, an object or collection property, a property that is not
    // persisted) the selector may read anything, so every change of the object counts.
    private sealed class SelectorKeyPaths : ExpressionVisitor
    {
        private readonly ParameterExpression _parameter;
        private readonly RealmResultsVisitor _visitor;
        private readonly List<string> _paths = new();
        private bool _readsAnything;

        private SelectorKeyPaths(ParameterExpression parameter, RealmResultsVisitor visitor)
        {
            _parameter = parameter;
            _visitor = visitor;
        }

        public static KeyPathsCollection Of(LambdaExpression selector, RealmResultsVisitor visitor)
        {
            var collector = new SelectorKeyPaths(selector.Parameters[0], visitor);
            collector.Visit(selector.Body);
            return collector._readsAnything || collector._paths.Count == 0 ? KeyPathsCollection.Full : KeyPathsCollection.Of(collector._paths.Distinct().Select(p => (KeyPath)p).ToArray());
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            // The members from the object outwards: d, d.Owner, d.Owner.Name, d.Owner.Name.Length.
            var chain = new List<MemberExpression>();
            Expression? current = node;
            while (current is MemberExpression m)
            {
                chain.Insert(0, m);
                current = m.Expression;
            }

            if (current != _parameter)
            {
                return base.VisitMember(node);
            }

            // The longest persisted path at the start of the chain.
            MemberExpression? persisted = null;
            foreach (var m in chain)
            {
                if (!_visitor.TryGetPersistedPath(m, out _))
                {
                    break;
                }

                persisted = m;
            }

            if (persisted == null || IsCollection(persisted.Type) || typeof(IRealmObjectBase).IsAssignableFrom(persisted.Type))
            {
                _readsAnything = true;
            }
            else
            {
                _paths.Add(CSharpPath(persisted));
            }

            return node;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            // The object itself, not through a property.
            _readsAnything |= node == _parameter;
            return node;
        }
    }

    // DefaultIfEmpty() / DefaultIfEmpty(value): the rows of the query, or a single default when there are none. The
    // default can be null, which a Realm collection cannot contain, so the result is a live list over the query (see
    // LiveSequence) rather than a Realm collection.
    private LiveSequence<T> CreateDefaultIfEmpty<T>(MethodCallExpression call)
    {
        T? defaultValue = default;
        if (call.Arguments.Count == 2)
        {
            if (!RealmResultsVisitor.TryExtractConstantValue(call.Arguments[1], out var value))
            {
                throw new NotSupportedException($"The method '{call.Method}' has to be invoked with a constant or closure variable.");
            }

            defaultValue = (T?)value;
        }

        var source = (ILiveSequenceSource)CreateQuery<T>(call.Arguments[0]);
        return LiveSequence<T>.DefaultIfEmpty(source, defaultValue!);
    }

    // GroupBy(x => x.Key) over a Realm query: a live list of groups (see LiveSequence), each a live query of the rows with
    // its key (see RealmGrouping). The key is a persisted property, a path through links, or an anonymous object of them.
    private IQueryable<T> CreateGroupBy<T>(MethodCallExpression call)
    {
        const string Unsupported = "GroupBy is supported with a key selector only, whose key is a persisted property, a path through links, or an anonymous object of them, for example GroupBy(n => n.Category) or GroupBy(n => new { n.Year, n.Month }). For other groupings, materialize the query first with ToList() or AsEnumerable() and use LINQ to objects.";

        if (call.Arguments.Count != 2)
        {
            throw new NotSupportedException(Unsupported);
        }

        var keySelector = (LambdaExpression)StripQuotes(call.Arguments[1]);
        var body = keySelector.Body;
        ConstructorInfo? anonymousKey = null;
        Expression[] selectors;
        if (body is NewExpression { Constructor: not null, Members: not null } newKey)
        {
            anonymousKey = newKey.Constructor;
            selectors = newKey.Arguments.ToArray();
        }
        else
        {
            selectors = new[] { body };
        }

        var visitor = MakeVisitor();
        var parts = new GroupKeyPart[selectors.Length];
        for (var i = 0; i < selectors.Length; i++)
        {
            var member = selectors[i];
            while (member.NodeType is ExpressionType.Convert or ExpressionType.ConvertChecked)
            {
                member = ((UnaryExpression)member).Operand;
            }

            if (member is not MemberExpression || IsCollection(member.Type) || IsEmbedded(member.Type))
            {
                throw new NotSupportedException(Unsupported);
            }

            var names = visitor.GetPersistedPath(member);
            var keyPath = new List<string>();
            for (var m = member as MemberExpression; m != null; m = m.Expression as MemberExpression)
            {
                keyPath.Insert(0, m.Member.Name);
            }

            parts[i] = new GroupKeyPart(selectors[i], names, string.Join(".", keyPath));
        }

        var source = (IGroupBySource)CreateQuery(call.Arguments[0]);
        return source.GroupBy<T>(call.Arguments[0], keySelector, parts, anonymousKey);
    }

    private static bool IsEmbedded(Type type) => typeof(IEmbeddedObject).IsAssignableFrom(type);

    private static bool IsCollection(Type type) => type != typeof(string) && type != typeof(byte[]) && typeof(IEnumerable).IsAssignableFrom(type);

    // Queryable operators call the generic CreateQuery<T>; this overload is only reached by callers that build queries
    // from a non-generic IQueryable. Realm query results are always over model types, which are reference types, so
    // RealmResults<T> uses the shared canonical code that CreateQuery<T> already compiles.
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "RealmResults<T> elements are model types (reference types), which use shared generic code.")]
    public IQueryable CreateQuery(Expression expression)
    {
        var elementType = GetElementType(expression.Type);
        try
        {
            var resultsType = typeof(RealmResults<>).MakeGenericType(elementType);
            var ctor = resultsType.GetTypeInfo().DeclaredConstructors.Single(c => c.GetParameters().Length == 4);
            return (IQueryable)ctor.Invoke(new object[] { _realm, Metadata, this, expression });
        }
        catch (TargetInvocationException tie)
        {
            throw tie.InnerException ?? tie;
        }
    }

    private static Type GetElementType(Type queryableType)
    {
        if (queryableType.IsGenericType && typeof(IQueryable).IsAssignableFrom(queryableType) && queryableType.GetGenericArguments() is [var elementType])
        {
            return elementType;
        }

        throw new NotSupportedException($"Cannot create a Realm query from an expression of type {queryableType}.");
    }

    public T Execute<T>(Expression expression) => (T)Execute(expression)!;

    public object? Execute(Expression expression)
    {
        expression = PrepareExpression(expression);
        var v = MakeVisitor();
        var visitResult = v.Visit(expression);
        var constExp = visitResult as ConstantExpression;
        return constExp?.Value;
    }
}
