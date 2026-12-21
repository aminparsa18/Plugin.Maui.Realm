LINQ Support - .NET SDK
=============================

To make a query with Realm, you use the [`Realm.All<T>()`](xref:Realms.Realm.All``1) method to get an [`IQueryable<T>`](xref:System.Linq.IQueryable`1) instance. On this you can then apply the operators listed below.


## Restriction Operators
[`Where`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.where) is supported. [`OfType`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.oftype) is not but it would be redundant as a query in Realm will always consist of a collection of the class initially specified.

[`Where`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.where) takes a predicate. To see the supported operations for predicates in Realm queries, refer to the [Predicate Operations](#predicate-operations) section.

Example:

```csharp
var oldDogs = realm.All<Dog>().Where(dog => dog.Age > 8);
```

## Ordering Operators
[`OrderBy`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.orderby), [`OrderByDescending`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.orderbydescending), [`Thenby`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.thenby), and [`ThenByDescending`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.thenbydescending) are all supported. [`Reverse`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.reverse) reverses the results exactly as LINQ to Objects would: after an ordering it returns them last to first, rows that compare equal included. Without an ordering it reverses the order Realm returns them in, which for `realm.All<T>()` is the order the objects were added (so `realm.All<Note>().Reverse()` lists the newest first) and for a list's `AsRealmQueryable()` is the list's order. That order is not guaranteed for every query: a condition on an indexed property can return the matching objects in index order, so use `OrderBy` when the order matters. You can order by persisted properties on the class that you are querying and by persisted properties of linked objects, such as `dogs.OrderBy(dog => dog.Owner.FirstName)`.

Calling `OrderBy` or `OrderByDescending` again replaces the previous ordering; use `ThenBy` or `ThenByDescending` to add a secondary key.

Example:

```csharp
var contacts = realm.All<Person>().OrderBy(p => p.LastName).ThenBy(p => p.FirstName);
```

## Conversion Operators
[`ToArray`](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.toarray), [`ToList`](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolist), [`ToDictionary`](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.todictionary), and [`ToLookup`](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolookup) are all supported. [`Cast`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.cast) isn't, but it would be redundant as a query in Realm will always consist of a collection of the class initially specified.

Example:

```csharp
var phoneBook = realm.All<Person>().ToDictionary(person => person.PhoneNumber);
```

## Element Operators
All of the main element operators are supported:

* [`First`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.first) and [`FirstOrDefault`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.firstordefault)
* [`Last`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.last) and [`LastOrDefault`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.lastordefault)
* [`Single`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.single) and [`SingleOrDefault`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.singleordefault)

These methods take an optional predicate. To see the supported operations for predicates in Realm queries, refer to the [Predicate Operations](#predicate-operations) section.

Access to a single element by an index is supported by [`ElementAt`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.elementat) and [`ElementAtOrDefault`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.elementatordefault).

Note that, as is standard C# behaviour of [default(T)](https://msdn.microsoft.com/en-us/library/xwth0h0d.aspx), the variants `...OrDefault` return a single null [`IRealmObject`](xref:Realms.IRealmObject) if there is no matching element.

[`DefaultIfEmpty`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.defaultifempty) is supported, with or without a default value. It returns the matching objects, or one `null` (or the default you pass) when there are none. Because that `null` cannot be part of a Realm collection, the result is not a Realm collection but a live read-only list over the query: it implements `IReadOnlyList<T>`, `IList`, `INotifyCollectionChanged` and `INotifyPropertyChanged`, so you can bind a MAUI `CollectionView` to it, and it raises the same events as the query, plus a reset when it switches between the default and the matching objects. Operators applied after it run in memory. If you only need the first matching object or `null`, `FirstOrDefault` is simpler.

## Quantifiers
[`Any`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.any) is supported.

[`All`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.all) and [`Contains`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.contains) on the query itself are supported too: `query.All(predicate)` is `true` when every row matches (and for an empty query), and `query.Contains(obj)` tells whether a managed object is among the results; an unmanaged or deleted object is never in them. To check whether a property matches one of several values, use `Contains` on a local collection inside the predicate, see [Matching one of several values](#matching-one-of-several-values).

[`Any`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.any) takes an optional predicate. To see the supported operations for predicates in Realm queries, refer to the [Predicate Operations](#predicate-operations) section.

## Aggregate Operators
[`Count`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.count) is supported.

[`LongCount`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.longcount) is supported like `Count`.

[`Sum`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.sum), [`Min`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.min), [`Max`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.max), and [`Average`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.average) are supported with a selector over a persisted property, or a path through links, of type `int`, `long`, `float`, `double`, `decimal` (and their nullable forms); `Min` and `Max` also accept `DateTimeOffset`:

```csharp
var total = realm.All<Order>().Where(o => o.IsPaid).Sum(o => o.Amount);
var newest = realm.All<Note>().Max(n => n.Created);
```

A property of the queried type is aggregated by Realm Core while it runs the query, without reading the objects. A path through links is read object by object and aggregated with the LINQ to Objects operator. Both follow LINQ's rules: `null` values are ignored, `Sum` of nothing is `0`, `Min`, `Max` and `Average` of nothing throw `InvalidOperationException` for non-nullable types and return `null` for nullable ones, and integer sums (and `Average` of `long`) throw `OverflowException` when the total does not fit. One difference: `NaN` values of `float` and `double` properties are skipped, where LINQ to Objects would return `NaN`. For a property of the queried type, an integer sum throws only when the total does not fit, not when an intermediate sum would. To aggregate a list property of each object instead, use the query string: `Filter("ListOfDogs.@max.Age > 4")`. Computed selectors (`o => o.Price * o.Quantity`) and the overloads without a selector are not supported.

[`Count`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.count) takes an optional predicate. To see the supported operations for predicates in Realm queries, refer to the [Predicate Operations](#predicate-operations) section.

<a name="predicate-operations"> </a>
## Predicate Operations

As a general rule, you can only create predicates with conditions that rely on data in Realm. Imagine a class

```csharp
class Person : RealmObject
{
    // Persisted properties
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Non-persisted property
    public string FullName => FirstName + " " + LastName;
}
```

Given this class, you can create queries with conditions that apply to the `FirstName` and `LastName` properties but not to the `FullName` property. Likewise, properties with the [`[Ignored]`](xref:Realms.IgnoredAttribute) attribute cannot be used.

The property can be on either side of a comparison: `dog.Age > 7` and `7 < dog.Age` are the same query.

### Properties of linked objects
A predicate can read a property of a linked object, including embedded objects, by following the link:

```csharp
var rexOwners = realm.All<Owner>().Where(o => o.TopDog.Name == "Rex");
var notes = realm.All<Note>().Where(n => n.Category != null && n.Category.Name.StartsWith("W"));
```

An object whose link is `null` never matches a comparison on the linked property, so add a `!= null` check when you also want to reason about those rows. Predicates that follow a link are run through Realm's string query language, like the collection predicates below, and combine with everything else on this page.

## Relational Operators
Equality operators can be applied to all property types: [==](https://msdn.microsoft.com/en-us/library/53k8ybth.aspx), [!=](https://msdn.microsoft.com/en-us/library/3tz250sf.aspx)

Furthermore, the following can be used for numerical types: [<](https://msdn.microsoft.com/en-us/library/z5wecxwa.aspx), [<=](https://msdn.microsoft.com/en-us/library/hx063734.aspx), [>](https://msdn.microsoft.com/en-us/library/yxk8751b.aspx), [>=](https://msdn.microsoft.com/en-us/library/a59bsyk4.aspx)

## String Operators
With strings, you can use:
[`Contains`](https://learn.microsoft.com/dotnet/api/system.string.contains), [`StartsWith`](https://learn.microsoft.com/dotnet/api/system.string.startswith), and [`EndsWith`](https://learn.microsoft.com/dotnet/api/system.string.endswith), [`Equals`](https://learn.microsoft.com/dotnet/api/system.string.equals), and [`Like`](xref:Realms.QueryMethods).

Example:

```csharp
var peopleWhoseNameBeginsWithJ = realm.All<Person>.Where(p => p.FirstName.StartsWith("J"));
```

By default, Realm will perform a case-sensitive comparison, but you can provide [`StringComparison.OrdinalIgnoreCase`](https://learn.microsoft.com/dotnet/api/system.stringcomparison) argument to overwrite that. Since there is no overload for `Contains` that accepts `StringComparison` on older .NET frameworks, we've provided a [helper method](xref:Realms.QueryMethods.Contains*) that can be used when querying:

```csharp
var peopleWhoseNameContainsA = realm.All<Person>().Where(p => QueryMethods.Contains(p.FirstName, "a", StringComparison.OrdinalIgnoreCase));
```

The [`Like`](xref:Realms.QueryMethods) query method can be used to compare a string property against a pattern. `?` and `*` are allowed as wildcard characters, where `?` matches 1 character and `*` matches 0 or more characters:
```csharp
var words = realm.All<Word>().Where(p => QueryMethods.Like(p.Value, "?bc*"));

// Matches abc, cbcde, but not bcd
```

When not used in a query expression, `Like` falls back to using RegEx to enforce the same rules.

## Composition
You can use parentheses and the [||](https://msdn.microsoft.com/en-us/library/6373h346.aspx) and [&&](https://msdn.microsoft.com/en-us/library/2a723cdk.aspx) operators to compose queries.

Example:

```csharp
var PuppyRexes = realm.All<Dog>().Where(dog => dog.Age < 2 && dog.Name == "Rex");
```

Parts of a condition that only use local variables are evaluated before the query runs, so you can switch a filter on and off from your own state. This is useful for search boxes and filter toggles:

```csharp
var search = SearchText; // e.g. bound to a search box
var showArchived = ShowArchived;

var notes = realm.All<Note>().Where(n =>
    (string.IsNullOrEmpty(search) || n.Title.Contains(search, StringComparison.OrdinalIgnoreCase)) &&
    (showArchived || !n.IsArchived));
```

When `search` is empty, the first condition matches every note; otherwise only titles containing it. The conditional operator works the same way when its test only uses local values (`byTitle ? n.Title == text : n.Body == text`); a conditional whose test reads a property (`n.IsPinned ? a : b`) is also supported, see [Collections and backlinks](#collections-and-backlinks).

## Matching one of several values
`Contains` on a local collection checks whether a property equals any of the collection's values, like SQL's `IN`. Arrays, `List<T>`, `HashSet<T>` and other `IEnumerable<T>` collections are supported:

```csharp
var tags = new[] { "work", "home" };
var notes = realm.All<Note>().Where(n => tags.Contains(n.Category));

var ownersOfRex = realm.All<Person>().Where(p => favoriteDogs.Contains(p.Dog)); // a list of managed Dog objects
```

The comparison is the same as `==`: case-sensitive for strings, `null` in the collection matches a `null` property, and objects must be managed. An empty collection matches nothing. The item must be a persisted property (not a computed value), and overloads that take an `IEqualityComparer<T>` are not supported.

<a name="take-and-distinctby"> </a>
## Take, Skip and DistinctBy
`Take(n)` limits the results to the first `n` rows, `Skip(n)` drops the first `n` rows, and `DistinctBy(key)` keeps the first row for each value of a persisted property (or link path, or an anonymous key such as `new { p.Category, p.Year }`). They are applied by Realm after filtering and ordering, and the results stay live:

```csharp
// The five most recent notes
var recent = realm.All<Note>().OrderByDescending(n => n.Created).Take(5);

// The newest note per category
var newest = realm.All<Note>().OrderByDescending(n => n.Created).DistinctBy(n => n.Category);

// The third page of 20 notes
var page = realm.All<Note>().OrderByDescending(n => n.Created).Skip(40).Take(20);
```

`Skip(0)` and a negative count keep every row, and skipping past the end gives an empty result, as in LINQ to Objects. Because a Realm query reads its objects only when you access them, a `CollectionView` bound to the whole query does not need paging to stay fast; `Skip` is there for code that pages explicitly.

Any supported operator can follow them (`Where`, ordering, `Reverse`, another `Take`, `Skip` or `DistinctBy`), and Realm applies each step in the order you wrote it, as LINQ to Objects would. The result is still live and raises change notifications:

```csharp
// The five most recent notes, shown by title
var recentByTitle = realm.All<Note>().OrderByDescending(n => n.Created).Take(5).OrderBy(n => n.Title);

// The same five, oldest first
var recentOldestFirst = realm.All<Note>().OrderByDescending(n => n.Created).Take(5).Reverse();

// Those of the five most recent notes that are pinned (not the five most recent pinned notes)
var pinnedRecent = realm.All<Note>().OrderByDescending(n => n.Created).Take(5).Where(n => n.IsPinned);
```

An ordering after `Take`, `Skip` or `DistinctBy` keeps rows that compare equal in the order they arrived, like LINQ's `OrderBy`.

A filter after `Take`, `Skip` or `DistinctBy` (`Where`, or a predicate passed to `Count`, `Any`, `First`, `All`, ...) is checked object by object on the rows those steps keep. It accepts the same predicates as a filter that uses collection operators. When you mean "the first five that match", put the `Where` before the `Take`: that is also faster, because Realm filters with its query engine and indexes there.

<a name="grouping"> </a>
## Grouping
[`GroupBy`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.groupby) is supported with a key selector whose key is a persisted property, a path through links, or an anonymous object of them:

```csharp
var byCategory = realm.All<Note>().OrderBy(n => n.Category).ThenByDescending(n => n.Created).GroupBy(n => n.Category);
var byMonth = realm.All<Note>().GroupBy(n => new { n.Year, n.Month });
var byOwner = realm.All<Dog>().GroupBy(d => d.Owner); // the null group holds the dogs without an owner
```

The groups and the rows inside each group come in the order LINQ to Objects gives them: groups in the order of their first row, rows in the query's order. To list the groups in key order, order by the key before `GroupBy`, as above.

The result is a live read-only list of groups (`IReadOnlyList<IGrouping<TKey, T>>`, `IList`, `INotifyCollectionChanged`, `INotifyPropertyChanged`), so a MAUI `CollectionView` with `IsGrouped="True"` can bind to it directly, with `{Binding Key}` in the group header. Each group is itself a live Realm query of the rows with its key: it raises its own change notifications, and operators applied to a group (`group.Count()`, `group.AsQueryable().OrderBy(...)`) run in Realm. The list of groups raises an add when a new key appears, a remove when the last row of a key goes away, and a replace when the first row of a group changes its key. Reading the same position twice returns the same group object.

Operators applied to the list of groups (`Select(g => new { g.Key, Count = g.Count() })`, `ToDictionary(g => g.Key)`, ...) run in memory over the groups at the time you enumerate the result. The overloads with an element selector, a result selector or a comparer are not supported, nor are computed keys (`d => d.Age / 10`): materialize the query with `ToList()` or `AsEnumerable()` first and group with LINQ to Objects. A non-nullable key over a link that is `null` throws; use the nullable type (`GroupBy(o => (int?)o.TopDog.Age)`).

<a name="projection"> </a>
## Projection
[`Select`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.select) is supported with any selector that takes the object: a persisted property, a path through links, several properties, a computed value, or a view model built from the object.

```csharp
var names = realm.All<Dog>().Where(d => d.Age > 2).OrderBy(d => d.Name).Select(d => d.Name).ToList();
var ages = realm.All<Dog>().Select(d => d.Age).Distinct().OrderBy(a => a);
var ownerNames = realm.All<Owner>().Select(o => o.TopDog.Name); // null where TopDog is null
var rows = realm.All<Order>().Select(o => new { o.Number, Total = o.Price * o.Quantity });
var items = realm.All<Note>().OrderByDescending(n => n.Created).Select(n => new NoteViewModel(n));
```

Filter and sort before the `Select`: those run in Realm. After a `Select` you get a live read-only list of the values, not a Realm collection. It implements `IReadOnlyList<T>`, `IList`, `INotifyCollectionChanged` and `INotifyPropertyChanged`: its count and items always read the database as it is, and it raises the query's add, remove and move events, so a MAUI `CollectionView` or `Picker` bound to it stays up to date. It also raises a replace when a value can have changed:

* When the selector only reads persisted properties of the object and of linked objects (`d => d.Name`, `o => new { o.Number, Total = o.Price * o.Quantity }`, `d => d.Owner.Name.Length`), a replace is raised when one of those properties changes, and changes to other properties raise nothing.
* When the selector passes the object itself somewhere (`n => new NoteViewModel(n)`), reads a linked object or a collection as a whole, or reads a property that is not persisted, a replace is raised for any change of the object.

A selector that reads a single persisted property or path is answered by Realm directly. Any other selector runs on the object each time a value is read, so it should be cheap and must not change the database, and each read returns a new value (a new view model, for example). Every operator you apply after the `Select` (`Distinct`, `OrderBy`, `Where`, `Skip`, `GroupBy`, ...) runs in memory with LINQ to Objects, over the values at the moment you enumerate the result, and is not live. `Select(d => d)` returns the query unchanged. A projection of a non-nullable type over a link that is `null` throws; project to the nullable type (`Select(o => (int?)o.TopDog.Age)`) instead. The overload that takes the index of the row is not supported.

The [select](https://msdn.microsoft.com/en-us/library/bb384087.aspx) and [group](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/group-clause) keywords of the query syntax are supported the same way:
```csharp
var oldDogNames = from d in realm.All<Dog>() where d.Age > 8 select d.Name;
var byAge = from d in realm.All<Dog>() orderby d.Age group d by d.Age;
```

<a name="collections-and-backlinks"> </a>
## Collections and backlinks
Predicates can use operators on a list, set or backlinks property of the object being queried:

```csharp
// Dogs that have at least one owner named Bob (Owners is a [Backlink] property)
var dogs = realm.All<Dog>().Where(d => d.Owners.Any(o => o.Name == "Bob"));

// Owners with exactly two dogs, and with a dog older than 4
var owners = realm.All<Owner>().Where(o => o.Dogs.Count == 2 || o.Dogs.Any(d => d.Age > 4));

// Lists of primitives
var tagged = realm.All<Note>().Where(n => n.Tags.Contains("work"));
```

Supported: `Any()`, `Any(predicate)`, `All(predicate)`, `Count()`, `Count(predicate)`, `Contains(item)`, the `Count` property, and `string.Length`. On a collection of Realm objects the inner predicate can combine conditions with `&&`, `||` and `!`, and use nested collections. On a collection of primitive values (`IList<string>`, ...) the inner predicate for `Any` and `All` must be a single comparison or string operation. `Count(predicate)` is only available for collections of Realm objects.

These predicates are run through Realm's string query language (the same one `Filter` uses), so they combine freely with other `Where` clauses, ordering and the scalar operators (`Count`, `Any`, `First`, ...). A predicate that uses one of them is translated as a whole, with the same case-sensitivity and `null` rules as the rest of this page.

## Unsupported expressions
A predicate that cannot be translated throws `NotSupportedException` when the query runs; no part of it is silently ignored. In particular, these are not supported inside a predicate:

- LINQ operators on a captured query or a collection that is not reachable from the object being queried (`otherQuery.Any()` inside the predicate). Operators on a list or backlinks property of the queried object are supported, see [Collections and backlinks](#collections-and-backlinks).
- Type checks (`d.TopDog is Dog`). Compare the link or nullable property with `null` instead.
- Invoking a delegate (`Where(p => isMatch(p))`). Pass the `Expression<Func<T, bool>>` to `Where` directly.

## A note on liveness

Realm queries are *live*, in the sense that they will continue to represent the current state of the database.

```csharp
realm.Write(() =>
{
    realm.Add(new Person { FirstName = "John" });
    realm.Add(new Person { FirstName = "Peter" });
});

var js = realm.All<Person>().Where(p => p.FirstName.StartsWith("J"));

foreach(var j in js)
{
    Console.WriteLine(j.FirstName); // ==> John
}

realm.Write(() =>
{
    realm.Add(new Person { FirstName = "Joe" });
});

foreach(var j in js)
{
    Console.WriteLine(j.FirstName); // ==> John, Joe
}
```

This differs from the typical behavior of object/relational mappers (ORM's) where the result of a query is fetched and kept in memory as it was.

However, it also differs from the behavior of LINQ to Objects, where every iteration will reevaluate expressions, meaning that changes to both sides of a condition will affect the result. A Realm query will evaluate the right-hand sides of the conditions on the first run. So imagine you have a query like this:

```csharp
var recentLogEntries = realm.All<LogEntry>().Where(l => l.TimeStamp > DateTime.Now.AddHours(-1));
```

Here, the `recentLogEntries` variable will contain all the log entries that have a `TimeStamp` later than one hour before the time when the query was first run (via [foreach](https://msdn.microsoft.com/en-us/library/ttw7t8t6.aspx), [`ToList`](https://learn.microsoft.com/dotnet/api/system.linq.enumerable.tolist) etc.). Newly added log entries will be included on subsequent runs, but the time they are compared to will not be updated.

## Unsupported operators

The following operators are not supported, and throw `NotSupportedException`. To use them, materialize the query first with `ToList()` or `AsEnumerable()` and apply them with LINQ to Objects.

* Set operators: [`Union`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.union), [`Intersect`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.intersect) and [`Except`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.except). Combine the conditions in one `Where` instead (`||` for a union, `&&` for an intersection, `&& !` for a difference). [`Distinct`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.distinct) without a key is accepted and changes nothing, because every Realm object in a query is already distinct; use [`DistinctBy`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.distinctby) to remove duplicates of a property, see [Take, Skip and DistinctBy](#take-and-distinctby).
* Partitioning by a condition: [`TakeWhile`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.takewhile) and [`SkipWhile`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.skipwhile).
* [`SelectMany`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.selectmany) and [`Concat`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.concat). To list the objects of a collection property across several objects, query the element type through its backlinks instead, see [Collections and backlinks](#collections-and-backlinks).
* [`Join`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.join) and [`GroupJoin`](https://learn.microsoft.com/dotnet/api/system.linq.queryable.groupjoin).

Note that joins are less vital when using Realm than when using a relational database and an ORM. Instead of using keys to identify relations, you simply refer to the related object.

So given a class

```csharp
public class Address : RealmObject
{
    public string StreetName { get; set; }
    public int Number { get; set; }
}
```

you can simply use that in another class like so:

```csharp
public class Customer : RealmObject
{
    public string Name { get; set; }
    public Address Address { get; set; }
}
```

This works like an ordinary reference in C# which means that if two `Customer` instances are assigned the same `Address` object, changes to that address will apply to both customer objects.