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
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Realms;

// Query operators applied after Select, GroupBy or DefaultIfEmpty over a Realm query (a LiveSequence) run in memory over
// the values. AsQueryable's LINQ to Objects provider would do it, but it finds the matching Enumerable method by reflection
// and calls MakeGenericMethod: trimming can remove those methods, and NativeAOT can miss a value-type instantiation at
// run time. Here the source is generic over its element type and has a generic method over the result type, so every
// Enumerable call is compiled ahead of time. Operators not listed below throw NotSupportedException.

/// <summary>A source of in-memory query operators: the root of the query and the result of each operator.</summary>
internal interface IInMemoryQueryable
{
    IQueryable<TResult> CreateQuery<TResult>(MethodCallExpression call);

    TResult Execute<TResult>(MethodCallExpression call);
}

internal sealed class InMemoryQueryProvider : IQueryProvider
{
    public static readonly InMemoryQueryProvider Instance = new();

    private InMemoryQueryProvider()
    {
    }

    public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
    {
        var (source, call) = Parse(expression);
        return source.CreateQuery<TElement>(call);
    }

    public TResult Execute<TResult>(Expression expression)
    {
        var (source, call) = Parse(expression);
        return source.Execute<TResult>(call);
    }

    // Queryable's operators call the generic methods; the element or result type is not known here.
    public IQueryable CreateQuery(Expression expression) => throw Unsupported(expression);

    public object? Execute(Expression expression) => throw Unsupported(expression);

    internal static NotSupportedException Unsupported(Expression expression)
        => new($"'{expression}' is not supported after Select, GroupBy or DefaultIfEmpty over a Realm query. Call AsEnumerable() or ToList() first and use LINQ to Objects.");

    // Queryable's operators call the provider with their own call over the source's expression, a constant of the source.
    private static (IInMemoryQueryable Source, MethodCallExpression Call) Parse(Expression expression)
    {
        if (expression is MethodCallExpression call && call.Method.DeclaringType == typeof(Queryable) &&
            call.Arguments.Count > 0 && call.Arguments[0] is ConstantExpression { Value: IInMemoryQueryable source })
        {
            return (source, call);
        }

        throw Unsupported(expression);
    }
}

/// <summary>The result of an in-memory operator: evaluated each time it is enumerated, like LINQ to Objects.</summary>
internal sealed class InMemoryQuery<T> : IOrderedQueryable<T>, IInMemoryQueryable
{
    // An OrderBy's result is an IOrderedEnumerable, which a ThenBy over this query extends.
    private readonly IEnumerable<T> _values;

    public InMemoryQuery(IEnumerable<T> values)
    {
        _values = values;
        Expression = Expression.Constant(this);
    }

    public Type ElementType => typeof(T);

    public Expression Expression { get; }

    public IQueryProvider Provider => InMemoryQueryProvider.Instance;

    public IEnumerator<T> GetEnumerator() => _values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IQueryable<TResult> CreateQuery<TResult>(MethodCallExpression call) => InMemoryOperators<T>.CreateQuery<TResult>(_values, call);

    public TResult Execute<TResult>(MethodCallExpression call) => InMemoryOperators<T>.Execute<TResult>(_values, call);
}

/// <summary>The operators, over a source of <typeparamref name="TSource"/>.</summary>
internal static class InMemoryOperators<TSource>
{
    public static IQueryable<TResult> CreateQuery<TResult>(IEnumerable<TSource> source, MethodCallExpression call)
    {
        var args = call.Arguments;
        var result = call.Method.Name switch
        {
            nameof(Queryable.Where) => Same<TResult>(call, Arg(args, 1) is Expression<Func<TSource, int, bool>> indexed
                ? source.Where(indexed.Compile())
                : source.Where(Lambda<Func<TSource, bool>>(call, 1))),
            nameof(Queryable.Select) => Arg(args, 1) is Expression<Func<TSource, int, TResult>> indexed
                ? source.Select(indexed.Compile())
                : source.Select(Lambda<Func<TSource, TResult>>(call, 1)),
            nameof(Queryable.SelectMany) when args.Count == 2 => source.SelectMany(Lambda<Func<TSource, IEnumerable<TResult>>>(call, 1)),
            nameof(Queryable.OrderBy) => Same<TResult>(call, source.OrderBy(Key(call, 1), KeyComparer(call, 2))),
            nameof(Queryable.OrderByDescending) => Same<TResult>(call, source.OrderByDescending(Key(call, 1), KeyComparer(call, 2))),
            nameof(Queryable.ThenBy) => Same<TResult>(call, Ordered(call, source).ThenBy(Key(call, 1), KeyComparer(call, 2))),
            nameof(Queryable.ThenByDescending) => Same<TResult>(call, Ordered(call, source).ThenByDescending(Key(call, 1), KeyComparer(call, 2))),
            nameof(Queryable.Distinct) => Same<TResult>(call, source.Distinct(args.Count > 1 ? Constant<IEqualityComparer<TSource>?>(call, 1) : null)),
            nameof(Queryable.DistinctBy) when args.Count == 2 => Same<TResult>(call, source.DistinctBy(Key(call, 1))),
            nameof(Queryable.Take) when args[1].Type == typeof(int) => Same<TResult>(call, source.Take(Constant<int>(call, 1))),
            nameof(Queryable.Skip) => Same<TResult>(call, source.Skip(Constant<int>(call, 1))),
            nameof(Queryable.TakeLast) => Same<TResult>(call, source.TakeLast(Constant<int>(call, 1))),
            nameof(Queryable.SkipLast) => Same<TResult>(call, source.SkipLast(Constant<int>(call, 1))),
            nameof(Queryable.TakeWhile) when Arg(args, 1) is Expression<Func<TSource, bool>> => Same<TResult>(call, source.TakeWhile(Lambda<Func<TSource, bool>>(call, 1))),
            nameof(Queryable.SkipWhile) when Arg(args, 1) is Expression<Func<TSource, bool>> => Same<TResult>(call, source.SkipWhile(Lambda<Func<TSource, bool>>(call, 1))),
            nameof(Queryable.Reverse) => Same<TResult>(call, source.Reverse()),
            nameof(Queryable.DefaultIfEmpty) => Same<TResult>(call, source.DefaultIfEmpty(args.Count > 1 ? Constant<TSource>(call, 1) : default!)),
            nameof(Queryable.Append) => Same<TResult>(call, source.Append(Constant<TSource>(call, 1))),
            nameof(Queryable.Prepend) => Same<TResult>(call, source.Prepend(Constant<TSource>(call, 1))),
            nameof(Queryable.Concat) => Same<TResult>(call, source.Concat(Constant<IEnumerable<TSource>>(call, 1))),
            nameof(Queryable.GroupBy) when args.Count == 2 => GroupBy<TResult>(call, source),
            nameof(Queryable.Cast) => source.Cast<TResult>(),
            nameof(Queryable.OfType) => source.OfType<TResult>(),
            _ => throw InMemoryQueryProvider.Unsupported(call),
        };

        return new InMemoryQuery<TResult>(result);
    }

    public static TResult Execute<TResult>(IEnumerable<TSource> source, MethodCallExpression call)
    {
        var args = call.Arguments;
        var hasPredicate = Arg(args, 1) is Expression<Func<TSource, bool>>;
        object? result = call.Method.Name switch
        {
            nameof(Queryable.Count) => hasPredicate ? source.Count(Predicate(call)) : source.Count(),
            nameof(Queryable.LongCount) => hasPredicate ? source.LongCount(Predicate(call)) : source.LongCount(),
            nameof(Queryable.Any) => hasPredicate ? source.Any(Predicate(call)) : source.Any(),
            nameof(Queryable.All) => source.All(Predicate(call)),
            nameof(Queryable.First) => hasPredicate ? source.First(Predicate(call)) : source.First(),
            nameof(Queryable.Last) => hasPredicate ? source.Last(Predicate(call)) : source.Last(),
            nameof(Queryable.Single) => hasPredicate ? source.Single(Predicate(call)) : source.Single(),
            nameof(Queryable.FirstOrDefault) => OrDefault(call, source, Enumerable.FirstOrDefault, Enumerable.FirstOrDefault),
            nameof(Queryable.LastOrDefault) => OrDefault(call, source, Enumerable.LastOrDefault, Enumerable.LastOrDefault),
            nameof(Queryable.SingleOrDefault) => OrDefault(call, source, Enumerable.SingleOrDefault, Enumerable.SingleOrDefault),
            nameof(Queryable.ElementAt) when args[1].Type == typeof(int) => source.ElementAt(Constant<int>(call, 1)),
            nameof(Queryable.ElementAtOrDefault) when args[1].Type == typeof(int) => source.ElementAtOrDefault(Constant<int>(call, 1)),
            nameof(Queryable.Contains) => source.Contains(Constant<TSource>(call, 1), args.Count > 2 ? Constant<IEqualityComparer<TSource>?>(call, 2) : null),
            nameof(Queryable.Min) => Arg(args, 1) is Expression<Func<TSource, TResult>> selector ? source.Min(selector.Compile()) : source.Min(Comparer(call)),
            nameof(Queryable.Max) => Arg(args, 1) is Expression<Func<TSource, TResult>> selector ? source.Max(selector.Compile()) : source.Max(Comparer(call)),
            nameof(Queryable.MinBy) when args.Count == 2 => source.MinBy(Key(call, 1), Comparer<object?>.Default),
            nameof(Queryable.MaxBy) when args.Count == 2 => source.MaxBy(Key(call, 1), Comparer<object?>.Default),
            nameof(Queryable.Sum) or nameof(Queryable.Average) => Numeric(call, source),
            _ => throw InMemoryQueryProvider.Unsupported(call),
        };

        return (TResult)result!;
    }

    private static Expression? Arg(ReadOnlyCollection<Expression> args, int index)
    {
        if (index >= args.Count)
        {
            return null;
        }

        var e = args[index];
        while (e.NodeType == ExpressionType.Quote)
        {
            e = ((UnaryExpression)e).Operand;
        }

        return e;
    }

    private static TDelegate Lambda<TDelegate>(MethodCallExpression call, int index)
        where TDelegate : Delegate
        => Arg(call.Arguments, index) is Expression<TDelegate> lambda ? lambda.Compile() : throw InMemoryQueryProvider.Unsupported(call);

    private static Func<TSource, bool> Predicate(MethodCallExpression call) => Lambda<Func<TSource, bool>>(call, 1);

    // Values that are not lambdas (counts, items, comparers) are constants in the call: Queryable's operators wrap them so.
    private static T Constant<T>(MethodCallExpression call, int index)
        => Arg(call.Arguments, index) is ConstantExpression { Value: var value } && (value is T || value is null)
            ? (T)value!
            : throw InMemoryQueryProvider.Unsupported(call);

    private static IEnumerable<TResult> Same<TResult>(MethodCallExpression call, IEnumerable<TSource> values)
        => values as IEnumerable<TResult> ?? throw InMemoryQueryProvider.Unsupported(call);

    private static IOrderedEnumerable<TSource> Ordered(MethodCallExpression call, IEnumerable<TSource> source)
        => source as IOrderedEnumerable<TSource> ?? throw InMemoryQueryProvider.Unsupported(call);

    // A key selector whose key type is only known at run time: the key is boxed, and compared with the default comparer
    // of object (IComparable, nulls first) or the non-generic comparer passed in, which gives the same order as
    // LINQ to Objects for the key types a query projects (numbers, strings, dates...).
    private static Func<TSource, object?> Key(MethodCallExpression call, int index)
    {
        if (Arg(call.Arguments, index) is not LambdaExpression { Parameters.Count: 1 } lambda || lambda.Parameters[0].Type != typeof(TSource))
        {
            throw InMemoryQueryProvider.Unsupported(call);
        }

        var body = lambda.Body.Type == typeof(object) ? lambda.Body : Expression.Convert(lambda.Body, typeof(object));
        return Expression.Lambda<Func<TSource, object?>>(body, lambda.Parameters).Compile();
    }

    private static Comparer<object?>? KeyComparer(MethodCallExpression call, int index)
    {
        if (index >= call.Arguments.Count)
        {
            return null;
        }

        return Constant<object?>(call, index) switch
        {
            null => null,
            IComparer comparer => Comparer<object?>.Create(comparer.Compare),
            _ => throw new NotSupportedException($"'{call}': a comparer for the key must also implement System.Collections.IComparer here (StringComparer does). Call AsEnumerable() or ToList() first to use any comparer."),
        };
    }

    // Min(comparer) and Max(comparer); null when the call has none.
    private static IComparer<TSource>? Comparer(MethodCallExpression call)
        => call.Arguments.Count > 1 ? Constant<IComparer<TSource>?>(call, 1) : null;

    // FirstOrDefault(), FirstOrDefault(predicate), FirstOrDefault(defaultValue), FirstOrDefault(predicate, defaultValue).
    private static TSource? OrDefault(
        MethodCallExpression call,
        IEnumerable<TSource> source,
        Func<IEnumerable<TSource>, Func<TSource, bool>, TSource, TSource> withPredicate,
        Func<IEnumerable<TSource>, TSource, TSource> withoutPredicate)
    {
        var args = call.Arguments;
        if (Arg(args, 1) is Expression<Func<TSource, bool>>)
        {
            return withPredicate(source, Predicate(call), args.Count > 2 ? Constant<TSource>(call, 2) : default!);
        }

        return withoutPredicate(source, args.Count > 1 ? Constant<TSource>(call, 1) : default!);
    }

    // GroupBy(key): the result type names the key type, which is only known at run time here. Value-type keys go through
    // the switch below, compiled ahead of time; reference-type keys through GroupByReference<TKey>.
    private static IEnumerable<TResult> GroupBy<TResult>(MethodCallExpression call, IEnumerable<TSource> source)
    {
        if (Arg(call.Arguments, 1) is not LambdaExpression { Parameters.Count: 1 } lambda)
        {
            throw InMemoryQueryProvider.Unsupported(call);
        }

        var keyType = lambda.ReturnType;
        var groups = keyType.IsValueType ? GroupByValueKey(keyType, call, source) : GroupByReferenceKey(keyType, call, source);
        return groups as IEnumerable<TResult> ?? throw InMemoryQueryProvider.Unsupported(call);
    }

    private static object GroupByValueKey(Type keyType, MethodCallExpression call, IEnumerable<TSource> source) => keyType switch
    {
        _ when keyType == typeof(int) => Group<int>(call, source),
        _ when keyType == typeof(int?) => Group<int?>(call, source),
        _ when keyType == typeof(long) => Group<long>(call, source),
        _ when keyType == typeof(long?) => Group<long?>(call, source),
        _ when keyType == typeof(short) => Group<short>(call, source),
        _ when keyType == typeof(short?) => Group<short?>(call, source),
        _ when keyType == typeof(byte) => Group<byte>(call, source),
        _ when keyType == typeof(byte?) => Group<byte?>(call, source),
        _ when keyType == typeof(bool) => Group<bool>(call, source),
        _ when keyType == typeof(bool?) => Group<bool?>(call, source),
        _ when keyType == typeof(char) => Group<char>(call, source),
        _ when keyType == typeof(char?) => Group<char?>(call, source),
        _ when keyType == typeof(float) => Group<float>(call, source),
        _ when keyType == typeof(float?) => Group<float?>(call, source),
        _ when keyType == typeof(double) => Group<double>(call, source),
        _ when keyType == typeof(double?) => Group<double?>(call, source),
        _ when keyType == typeof(decimal) => Group<decimal>(call, source),
        _ when keyType == typeof(decimal?) => Group<decimal?>(call, source),
        _ when keyType == typeof(DateTime) => Group<DateTime>(call, source),
        _ when keyType == typeof(DateTime?) => Group<DateTime?>(call, source),
        _ when keyType == typeof(DateTimeOffset) => Group<DateTimeOffset>(call, source),
        _ when keyType == typeof(DateTimeOffset?) => Group<DateTimeOffset?>(call, source),
        _ when keyType == typeof(Guid) => Group<Guid>(call, source),
        _ when keyType == typeof(Guid?) => Group<Guid?>(call, source),
        _ when keyType == typeof(ObjectId) => Group<ObjectId>(call, source),
        _ when keyType == typeof(ObjectId?) => Group<ObjectId?>(call, source),
        _ when keyType == typeof(RealmValue) => Group<RealmValue>(call, source),
        _ => throw new NotSupportedException($"'{call}': GroupBy over values in memory does not support keys of type {keyType}. Call AsEnumerable() or ToList() first and use LINQ to Objects."),
    };

    // A reference-type key (string, a Realm object, an anonymous key): Group<TKey> over it runs the code shared by all
    // reference types, so making the method at run time needs no new code. Group<string> below makes sure that shared
    // code is compiled.
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "The key type is a reference type: Group<TKey> uses the shared code that Group<string> compiles.")]
    [UnconditionalSuppressMessage("Trimming", "IL2060", Justification = "Group is kept by the DynamicDependency below.")]
    [DynamicDependency("Group``1", typeof(InMemoryOperators<>))]
    private static object GroupByReferenceKey(Type keyType, MethodCallExpression call, IEnumerable<TSource> source)
    {
        if (keyType == typeof(string))
        {
            return Group<string?>(call, source);
        }

        var method = typeof(InMemoryOperators<TSource>).GetMethod(nameof(Group), BindingFlags.NonPublic | BindingFlags.Static)!;
        try
        {
            return method.MakeGenericMethod(keyType).Invoke(null, new object[] { call, source })!;
        }
        catch (TargetInvocationException tie)
        {
            throw tie.InnerException ?? tie;
        }
    }

    private static IEnumerable<IGrouping<TKey, TSource>> Group<TKey>(MethodCallExpression call, IEnumerable<TSource> source)
        => source.GroupBy(Lambda<Func<TSource, TKey>>(call, 1));

    // Sum and Average over the values or a selector, by the numeric type, with Enumerable's semantics (checked integer
    // sums, nulls skipped, an empty non-nullable Average throws).
    private static object? Numeric(MethodCallExpression call, IEnumerable<TSource> source)
    {
        IEnumerable<object?> values;
        Type type;
        if (call.Arguments.Count == 1)
        {
            values = source.Select(v => (object?)v);
            type = typeof(TSource);
        }
        else
        {
            values = source.Select(Key(call, 1));
            type = ((LambdaExpression)Arg(call.Arguments, 1)!).ReturnType;
        }

        // Each branch is boxed on its own: "sum ? ints.Sum() : ints.Average()" would convert an int sum to double.
        var sum = call.Method.Name == nameof(Queryable.Sum);
        if (type == typeof(int))
        {
            var ints = values.Select(v => (int)v!);
            return sum ? (object?)ints.Sum() : ints.Average();
        }

        if (type == typeof(int?))
        {
            var ints = values.Select(v => (int?)v);
            return sum ? (object?)ints.Sum() : ints.Average();
        }

        if (type == typeof(long))
        {
            var longs = values.Select(v => (long)v!);
            return sum ? (object?)longs.Sum() : longs.Average();
        }

        if (type == typeof(long?))
        {
            var longs = values.Select(v => (long?)v);
            return sum ? (object?)longs.Sum() : longs.Average();
        }

        if (type == typeof(float))
        {
            var floats = values.Select(v => (float)v!);
            return sum ? (object?)floats.Sum() : floats.Average();
        }

        if (type == typeof(float?))
        {
            var floats = values.Select(v => (float?)v);
            return sum ? (object?)floats.Sum() : floats.Average();
        }

        if (type == typeof(double))
        {
            var doubles = values.Select(v => (double)v!);
            return sum ? (object?)doubles.Sum() : doubles.Average();
        }

        if (type == typeof(double?))
        {
            var doubles = values.Select(v => (double?)v);
            return sum ? (object?)doubles.Sum() : doubles.Average();
        }

        if (type == typeof(decimal))
        {
            var decimals = values.Select(v => (decimal)v!);
            return sum ? (object?)decimals.Sum() : decimals.Average();
        }

        if (type == typeof(decimal?))
        {
            var decimals = values.Select(v => (decimal?)v);
            return sum ? (object?)decimals.Sum() : decimals.Average();
        }

        throw InMemoryQueryProvider.Unsupported(call);
    }
}
