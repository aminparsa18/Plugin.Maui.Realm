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
using System.Globalization;
using System.Linq;

namespace Realms;

/// <summary>
/// Sum, Min, Max and Average over a property of the matching objects. A property of the queried type is aggregated by
/// core (<see cref="ResultsHandle.TryGetAggregate"/>, then <see cref="FromCore"/>). A path through links is read object by
/// object and aggregated with the matching LINQ to Objects operator (<see cref="Compute"/>). Both follow LINQ: nulls are
/// ignored, an empty sequence sums to zero and throws for Min, Max and Average over a non-nullable type, and integer sums
/// throw <see cref="OverflowException"/> when they do not fit. Core ignores NaN in float and double properties, so Sum, Min,
/// Max and Average skip NaN values, where LINQ to Objects would return NaN.
/// </summary>
internal static class AggregateOperators
{
    internal static bool IsAggregate(string methodName) =>
        methodName is nameof(Queryable.Sum) or nameof(Queryable.Min) or nameof(Queryable.Max) or nameof(Queryable.Average);

    /// <summary>
    /// Whether <paramref name="type"/> can be aggregated by <paramref name="op"/>.
    /// </summary>
    internal static bool IsSupported(string op, Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;
        if (op is nameof(Queryable.Min) or nameof(Queryable.Max) && underlying == typeof(DateTimeOffset))
        {
            return true;
        }

        return underlying == typeof(int) || underlying == typeof(long) || underlying == typeof(float) ||
               underlying == typeof(double) || underlying == typeof(decimal);
    }

    internal static AggregateOperation ToOperation(string op) => op switch
    {
        nameof(Queryable.Sum) => AggregateOperation.Sum,
        nameof(Queryable.Min) => AggregateOperation.Min,
        nameof(Queryable.Max) => AggregateOperation.Max,
        nameof(Queryable.Average) => AggregateOperation.Average,
        _ => throw new NotSupportedException($"The aggregate '{op}' is not supported."),
    };

    /// <summary>
    /// Turns the result of a core aggregate into what the LINQ operator returns before the final conversion to the
    /// result type: an empty sum is zero, and Min, Max and Average over no values are <c>null</c> for a nullable property
    /// and throw for a non-nullable one, as LINQ to Objects does.
    /// </summary>
    internal static object? FromCore(string op, Type propertyType, bool hasValue, RealmValue value)
    {
        var underlying = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        if (!hasValue)
        {
            if (op == nameof(Queryable.Sum))
            {
                return Convert.ChangeType(0, underlying, CultureInfo.InvariantCulture);
            }

            if (underlying != propertyType)
            {
                return null;
            }

            throw new InvalidOperationException("Sequence contains no elements");
        }

        return value.Type switch
        {
            RealmValueType.Int => value.AsInt64(),
            RealmValueType.Float => value.AsFloat(),
            RealmValueType.Double => value.AsDouble(),
            RealmValueType.Decimal128 => value.AsDecimal(),
            RealmValueType.Date => value.AsDate(),
            _ => throw new NotSupportedException($"{op} returned an unexpected {value.Type} value."),
        };
    }

    internal static object? Compute(string op, Type propertyType, IEnumerable<RealmValue> values)
    {
        if (propertyType == typeof(int))
        {
            return Numeric(op, values.Select(v => v.As<int>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(int?))
        {
            return Numeric(op, values.Select(v => v.As<int?>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(long))
        {
            return Numeric(op, values.Select(v => v.As<long>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(long?))
        {
            return Numeric(op, values.Select(v => v.As<long?>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(float))
        {
            return Numeric(op, values.Select(v => v.As<float>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(float?))
        {
            return Numeric(op, values.Select(v => v.As<float?>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(double))
        {
            return Numeric(op, values.Select(v => v.As<double>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(double?))
        {
            return Numeric(op, values.Select(v => v.As<double?>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(decimal))
        {
            return Numeric(op, values.Select(v => v.As<decimal>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(decimal?))
        {
            return Numeric(op, values.Select(v => v.As<decimal?>()), Enumerable.Sum, Enumerable.Min, Enumerable.Max, Enumerable.Average);
        }

        if (propertyType == typeof(DateTimeOffset))
        {
            return Ordered(op, values.Select(v => v.As<DateTimeOffset>()));
        }

        if (propertyType == typeof(DateTimeOffset?))
        {
            return Ordered(op, values.Select(v => v.As<DateTimeOffset?>()));
        }

        throw new NotSupportedException($"{op} is not supported for properties of type {propertyType.Name}.");
    }

    private static object? Numeric<T, TSum, TAverage>(
        string op,
        IEnumerable<T> values,
        Func<IEnumerable<T>, TSum> sum,
        Func<IEnumerable<T>, T> min,
        Func<IEnumerable<T>, T> max,
        Func<IEnumerable<T>, TAverage> average) => op switch
        {
            nameof(Queryable.Sum) => sum(values),
            nameof(Queryable.Min) => min(values),
            nameof(Queryable.Max) => max(values),
            nameof(Queryable.Average) => average(values),
            _ => throw new NotSupportedException($"The aggregate '{op}' is not supported."),
        };

    private static object? Ordered<T>(string op, IEnumerable<T> values) => op switch
    {
        nameof(Queryable.Min) => values.Min(),
        nameof(Queryable.Max) => values.Max(),
        _ => throw new NotSupportedException($"{op} is not supported for properties of type {typeof(T).Name}."),
    };
}
