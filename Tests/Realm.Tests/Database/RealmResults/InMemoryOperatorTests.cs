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
using Xunit;

namespace Realms.Tests.Database;

/// <summary>
/// Query operators applied after Select, GroupBy or DefaultIfEmpty run in memory, without reflection over Enumerable.
/// Expectations are computed with LINQ to Objects over the same rows.
/// </summary>
[Preserve(AllMembers = true)]
public class InMemoryOperatorTests : RealmInstanceTest
{
    private static readonly (string Name, int Age)[] Data =
    {
        ("Rex", 1), ("Fido", 5), ("Spot", 9), ("Rover", 5), ("Max", 1), ("Bella", 9), ("Zed", 3),
    };

    private static readonly int[] MoreAges = { 7, 8 };

    private static readonly int[] OnlyZero = { 0 };

    protected override void CustomSetUp()
    {
        base.CustomSetUp();

        _realm.Write(() =>
        {
            foreach (var (name, age) in Data)
            {
                _realm.Add(new Dog { Name = name, Age = age });
            }
        });
    }

    private IQueryable<int> Ages => _realm.All<Dog>().Select(d => d.Age);

    private IQueryable<string?> Names => _realm.All<Dog>().Select(d => d.Name);

    private static IEnumerable<int> ExpectedAges => Data.Select(d => d.Age);

    private static IEnumerable<string> ExpectedNames => Data.Select(d => d.Name);

    [Fact]
    public void SequenceOperators_OverValueTypes()
    {
        Assert.Equal(ExpectedAges.Where(a => a > 1), Ages.Where(a => a > 1).ToArray());
        Assert.Equal(ExpectedAges.Where((a, i) => i % 2 == 0), Ages.Where((a, i) => i % 2 == 0).ToArray());
        Assert.Equal(ExpectedAges.Select(a => a * 2), Ages.Select(a => a * 2).ToArray());
        Assert.Equal(ExpectedAges.Select((a, i) => a + i), Ages.Select((a, i) => a + i).ToArray());
        Assert.Equal(ExpectedAges.Distinct(), Ages.Distinct().ToArray());
        Assert.Equal(ExpectedAges.OrderBy(a => a), Ages.OrderBy(a => a).ToArray());
        Assert.Equal(ExpectedAges.OrderByDescending(a => a), Ages.OrderByDescending(a => a).ToArray());
        Assert.Equal(ExpectedAges.Take(3), Ages.Take(3).ToArray());
        Assert.Equal(ExpectedAges.Skip(3), Ages.Skip(3).ToArray());
        Assert.Equal(ExpectedAges.TakeLast(2), Ages.TakeLast(2).ToArray());
        Assert.Equal(ExpectedAges.SkipLast(2), Ages.SkipLast(2).ToArray());
        Assert.Equal(ExpectedAges.TakeWhile(a => a < 9), Ages.TakeWhile(a => a < 9).ToArray());
        Assert.Equal(ExpectedAges.SkipWhile(a => a < 9), Ages.SkipWhile(a => a < 9).ToArray());
        Assert.Equal(ExpectedAges.Reverse(), Ages.Reverse().ToArray());
        Assert.Equal(ExpectedAges.Append(42), Ages.Append(42).ToArray());
        Assert.Equal(ExpectedAges.Prepend(42), Ages.Prepend(42).ToArray());
        Assert.Equal(ExpectedAges.Concat(MoreAges), Ages.Concat(MoreAges).ToArray());
        Assert.Equal(ExpectedAges.Select(a => (long)a), Ages.Select(a => (long)a).ToArray());
        Assert.Equal(OnlyZero, Ages.Where(a => a > 100).DefaultIfEmpty().ToArray());
        Assert.Equal(new[] { -1 }, Ages.Where(a => a > 100).DefaultIfEmpty(-1).ToArray());
    }

    [Fact]
    public void OrderingAndKeys_OverReferenceTypes()
    {
        Assert.Equal(
            ExpectedNames.OrderBy(n => n.Length).ThenByDescending(n => n, StringComparer.Ordinal),
            Names.OrderBy(n => n!.Length).ThenByDescending(n => n, StringComparer.Ordinal).ToArray());
        Assert.Equal(
            ExpectedNames.OrderBy(n => n, StringComparer.Ordinal).ThenBy(n => n.Length),
            Names.OrderBy(n => n, StringComparer.Ordinal).ThenBy(n => n!.Length).ToArray());
        Assert.Equal(ExpectedNames.DistinctBy(n => n.Length), Names.DistinctBy(n => n!.Length).ToArray());
        Assert.Equal(
            ExpectedNames.Distinct(StringComparer.OrdinalIgnoreCase),
            Names.Append("REX").Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
        Assert.Equal(ExpectedNames.SelectMany(n => n.ToCharArray()), Names.SelectMany(n => n!.ToCharArray()).ToArray());
        Assert.Equal(ExpectedNames.Cast<object>(), Names.Cast<object>().ToArray());
        Assert.Equal(ExpectedNames, Names.OfType<string>().ToArray());
    }

    [Fact]
    public void ScalarOperators()
    {
        Assert.Equal(Data.Length, Ages.Count());
        Assert.Equal(ExpectedAges.Count(a => a > 1), Ages.Count(a => a > 1));
        Assert.Equal(ExpectedAges.LongCount(a => a > 1), Ages.LongCount(a => a > 1));
        Assert.True(Ages.Any());
        Assert.True(Ages.Any(a => a == 9));
        Assert.False(Ages.Any(a => a > 9));
        Assert.True(Ages.All(a => a > 0));
        Assert.Equal(ExpectedAges.First(), Ages.First());
        Assert.Equal(ExpectedAges.First(a => a > 1), Ages.First(a => a > 1));
        Assert.Equal(ExpectedAges.Last(a => a > 1), Ages.Last(a => a > 1));
        Assert.Equal(9, Ages.Where(a => a > 5).Distinct().Single());
        Assert.Equal(0, Ages.FirstOrDefault(a => a > 100));
        Assert.Equal(-1, Ages.FirstOrDefault(a => a > 100, -1));
        Assert.Equal(-1, Ages.Where(a => a > 100).LastOrDefault(-1));
        Assert.Equal(0, Ages.SingleOrDefault(a => a > 100));
        Assert.Null(Names.FirstOrDefault(n => n == "Nobody"));
        Assert.Equal(ExpectedAges.ElementAt(3), Ages.ElementAt(3));
        Assert.Equal(0, Ages.ElementAtOrDefault(100));
        Assert.True(Ages.Contains(9));
        Assert.False(Ages.Contains(4));
        Assert.True(Names.Contains("rex", StringComparer.OrdinalIgnoreCase));
        Assert.Throws<InvalidOperationException>(() => Ages.First(a => a > 100));
    }

    [Fact]
    public void Aggregates()
    {
        Assert.Equal(ExpectedAges.Sum(), Ages.Sum());
        Assert.Equal(ExpectedAges.Average(), Ages.Average());
        Assert.Equal(ExpectedAges.Min(), Ages.Min());
        Assert.Equal(ExpectedAges.Max(), Ages.Max());
        Assert.Equal(ExpectedAges.Sum(a => a * 2L), Ages.Sum(a => a * 2L));
        Assert.Equal(ExpectedAges.Average(a => (double)a / 2), Ages.Average(a => (double)a / 2));
        Assert.Equal(ExpectedAges.Sum(a => (decimal)a), Ages.Sum(a => (decimal)a));
        Assert.Equal(ExpectedAges.Max(a => -a), Ages.Max(a => -a));
        Assert.Equal(ExpectedNames.Min(StringComparer.Ordinal), Names.Min(StringComparer.Ordinal));
        Assert.Equal(ExpectedNames.Max(n => n.Length), Names.Max(n => n!.Length));
        Assert.Equal(ExpectedNames.MinBy(n => n.Length), Names.MinBy(n => n!.Length));
        Assert.Equal(ExpectedNames.MaxBy(n => n.Length), Names.MaxBy(n => n!.Length));

        var nullable = _realm.All<Dog>().Select(d => d.Age > 3 ? (int?)d.Age : null);
        Assert.Equal(ExpectedAges.Where(a => a > 3).Sum(), nullable.Sum());
        Assert.Equal(ExpectedAges.Where(a => a > 3).Average(), nullable.Average());
        Assert.Null(nullable.Where(a => a == null).Average());
        Assert.Throws<InvalidOperationException>(() => Ages.Where(a => a > 100).Average());
        Assert.Throws<OverflowException>(() => Ages.Select(_ => int.MaxValue).Sum());
    }

    [Fact]
    public void Operators_SeeTheValuesWhenTheyRun()
    {
        var adults = Ages.Where(a => a > 4);
        var count = Ages.Where(a => a > 4);
        Assert.Equal(4, adults.Count());

        _realm.Write(() => _realm.Add(new Dog { Name = "Ace", Age = 7 }));
        Assert.Equal(5, adults.Count());
        Assert.Equal(5, count.ToArray().Length);
    }

    [Fact]
    public void AfterGroupByAndDefaultIfEmpty()
    {
        var keys = _realm.All<Dog>().GroupBy(d => d.Age).Select(g => g.Key).OrderByDescending(k => k).ToArray();
        Assert.Equal(ExpectedAges.Distinct().OrderByDescending(a => a), keys);
        Assert.Equal(ExpectedAges.Distinct().Count(), _realm.All<Dog>().GroupBy(d => d.Age).Count(g => g.Any()));

        var none = _realm.All<Dog>().Where(d => d.Age > 100).DefaultIfEmpty();
        Assert.Null(none.Single());
        Assert.Equal(1, none.Count());
    }

    [Fact]
    public void GroupBy_OverValues()
    {
        // A value-type key, a nullable key and reference-type keys (string, an anonymous object).
        Assert.Equal(
            ExpectedAges.GroupBy(a => a % 3).Select(g => $"{g.Key}:{string.Join(",", g)}"),
            Ages.GroupBy(a => a % 3).ToArray().Select(g => $"{g.Key}:{string.Join(",", g)}"));
        Assert.Equal(
            ExpectedAges.GroupBy(a => a > 3 ? (int?)a : null).Select(g => g.Key),
            Ages.GroupBy(a => a > 3 ? (int?)a : null).ToArray().Select(g => g.Key));
        Assert.Equal(
            ExpectedNames.GroupBy(n => n.Substring(0, 1)).Select(g => $"{g.Key}:{string.Join(",", g)}"),
            Names.GroupBy(n => n!.Substring(0, 1)).ToArray().Select(g => $"{g.Key}:{string.Join(",", g)}"));
        Assert.Equal(
            ExpectedNames.GroupBy(n => new { n.Length }).Select(g => g.Key.Length),
            Names.GroupBy(n => new { n!.Length }).ToArray().Select(g => g.Key.Length));
        Assert.Equal(ExpectedAges.GroupBy(a => a).Count(), Ages.GroupBy(a => a).Count());
    }

    [Fact]
    public void UnsupportedOperators_Throw()
    {
        var ex = Assert.Throws<NotSupportedException>(() => Ages.Zip(Ages).ToArray());
        Assert.Contains("AsEnumerable()", ex.Message);
        Assert.Throws<NotSupportedException>(() => Ages.GroupBy(a => a, a => a * 2).ToArray());
        Assert.Throws<NotSupportedException>(() => Ages.Aggregate((a, b) => a + b));

        // LINQ to Objects after AsEnumerable has every operator.
        Assert.Equal(ExpectedAges.GroupBy(a => a).Count(), Ages.AsEnumerable().GroupBy(a => a).Count());
    }
}
