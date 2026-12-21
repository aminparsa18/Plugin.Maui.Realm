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
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Realms.Helpers;

namespace Realms;

// Note: we need ICollection<T> implementation to allow Results to be used for RealmDictionary.Keys, RealmDictionary.Values.
// The regular array implements ICollection<T> so we're not doing anything particularly unusual here.
internal class RealmResults<T> : RealmCollectionBase<T>, IOrderedQueryable<T>, IQueryableCollection, ICollection<T>, ILiveSequenceSource, IGroupBySource
{
    private readonly ResultsHandle? _handle;

    // Set for realm.All<T>(): all rows of the table, with no sort, limit, skip or distinct steps.
    private readonly bool _isWholeTable;

    // The indexer (this[int], IList.this[int], which a MAUI CollectionView uses) fills the read cache while it
    // materializes a row, like the enumerator (see GetValueForEnumerator), when the rows it returned last are being read.
    // A CollectionView looks some rows up twice in a row: on iOS (Items2 handler), and on Android with a
    // DataTemplateSelector, the first lookup picks the template and the second one is the object the bindings read.
    // Filling on the first lookup would fill an object nobody reads, so once a lookup repeats the previous index, only
    // repeated lookups fill. "Being read" looks at the last two objects returned, because on those platforms the last one
    // is the template lookup of the current row.
    // The plain path reads no thread-static: the hint comes from the Realm's own cache (OwnerReadCache), and
    // ObjectReadCache.For confirms it before a fill. These fields are only hints, so a frozen RealmResults shared
    // between threads races on them harmlessly.
    // Both paths build the object from its handle with the results' metadata: recovering the handle from an object
    // made through RealmValue (an interface cast and call in shared generic code) cost about 10% of a bare lookup.
    private ObjectHandle? _lastIndexed;
    private ObjectHandle? _beforeLastIndexed;
    private int _lastIndex = -1;
    private bool _lookupsRepeat;

    internal ResultsHandle ResultsHandle => (ResultsHandle)Handle.Value;

    public Type ElementType => typeof(T);

    public Expression Expression { get; }

    public IQueryProvider Provider { get; }

    public override bool IsReadOnly => true;

    internal RealmResults(Realm realm, Metadata? metadata, RealmResultsProvider realmResultsProvider, Expression? expression) : base(realm, metadata)
    {
        Provider = realmResultsProvider;
        Expression = expression ?? Expression.Constant(this);
    }

    internal RealmResults(Realm realm, ResultsHandle handle, Metadata? metadata)
        : this(realm, metadata, new RealmResultsProvider(realm, metadata), expression: null)
    {
        _handle = handle;
    }

    internal RealmResults(Realm realm, Metadata metadata)
        : this(realm, realm.SharedRealmHandle.CreateResults(metadata.TableKey), metadata)
    {
        _isWholeTable = true;
    }

    public QueryHandle GetQuery() => ResultsHandle.GetQuery();

    public SortDescriptorHandle GetSortDescriptor() => ResultsHandle.GetSortDescriptor();

    public bool MayHaveSteps => !_isWholeTable;

    internal override RealmCollectionBase<T> CreateCollection(Realm realm, CollectionHandleBase handle) => new RealmResults<T>(realm, (ResultsHandle)handle, Metadata);

    internal override CollectionHandleBase GetOrCreateHandle()
    {
        if (_handle != null)
        {
            return _handle;
        }

        // do all the LINQ expression evaluation to build a query
        var qv = ((RealmResultsProvider)Provider).MakeVisitor();
        qv.Visit(RealmResultsProvider.PrepareExpression(Expression));
        return qv.MakeResultsForQuery();
    }

    protected override T GetValueAtIndex(int index)
    {
        if (Metadata is not { } metadata)
        {
            return ResultsHandle.GetValueAtIndex(index, Realm).As<T>();
        }

        var realm = Realm;
        var repeat = index == _lastIndex;
        _lookupsRepeat |= repeat;
        _lastIndex = index;

        var readCache = realm.OwnerReadCache;
        var handle = (repeat || !_lookupsRepeat) && IsBeingRead(readCache) && ObjectReadCache.For(realm) == readCache
            ? readCache.FillFromResults(ResultsHandle, index, metadata, realm)
            : ResultsHandle.GetObjectHandleAtIndex(index, metadata, realm);

        _beforeLastIndexed = _lastIndexed;
        _lastIndexed = handle;
        return handle is null ? default! : (T)realm.MakeObject(metadata, handle);
    }

    private bool IsBeingRead(ObjectReadCache readCache) =>
        (_lastIndexed is { } last && readCache.WasReadTwice(last)) ||
        (_beforeLastIndexed is { } beforeLast && readCache.WasReadTwice(beforeLast));

    // Once the previous row was read at least twice through the read cache, rows are materialized together with their
    // values (see ObjectReadCache.FillFromResults): one native call instead of three (the row, the first read, the
    // fill). Rows loaded without reads, or read once, take the plain path.
    // The cheap check comes first: WasReadTwice is two reference compares, ObjectReadCache.For reads a thread-static.
    // readCache is only a hint (the thread the enumerator was created on); For decides whether it may be used.
    internal override T GetValueForEnumerator(int index, ref ObjectHandle? previous, ObjectReadCache readCache)
    {
        if (index < 0 || Metadata is not { } metadata)
        {
            return base.GetValueForEnumerator(index, ref previous, readCache);
        }

        var realm = Realm;
        var handle = previous is not null && readCache.WasReadTwice(previous) && ObjectReadCache.For(realm) == readCache
            ? readCache.FillFromResults(ResultsHandle, index, metadata, realm)
            : ResultsHandle.GetObjectHandleAtIndex(index, metadata, realm);
        previous = handle;
        return handle is null ? default! : (T)realm.MakeObject(metadata, handle);
    }

    public override int IndexOf(T? value)
    {
        var realmValue = Operator.Convert<T?, RealmValue>(value!);

        if (realmValue.Type == RealmValueType.Object && !realmValue.AsIRealmObject().IsManaged)
        {
            return -1;
        }

        return ResultsHandle.Find(realmValue);
    }

    /// <inheritdoc/>
    public override string ToString() => $"RealmResults: {ResultsHandle.Description}";

    int ILiveSequenceSource.Count => Count;

    bool ILiveSequenceSource.IsValid => IsValid;

    System.Collections.IEnumerable ILiveSequenceSource.Items => this;

    object ILiveSequenceSource.GetItem(int index) => this[index]!;

    IDisposable ILiveSequenceSource.Subscribe(Action<ChangeSet?> onChange, KeyPathsCollection keyPaths)
        => SubscribeForNotifications((_, changes) => onChange(changes), keyPaths);

    IQueryable<TGrouping> IGroupBySource.GroupBy<TGrouping>(Expression sourceExpression, LambdaExpression keySelector, GroupKeyPart[] parts, System.Reflection.ConstructorInfo? anonymousKey)
        => RealmGroupBy<T>.Create<TGrouping>(Realm, Metadata!, (RealmResultsProvider)Provider, sourceExpression, keySelector, parts, anonymousKey);

    void ICollection<T>.Add(T item) => throw new NotSupportedException("Adding elements to the Results collection is not supported.");

    bool ICollection<T>.Remove(T item) => throw new NotSupportedException("Removing elements from the Results collection is not supported.");
}

/// <summary>
/// IQueryableCollection exposes a method to create QueryHandle without forcing the caller to infer the type of the objects contained in the results.
/// </summary>
internal interface IQueryableCollection
{
    /// <summary>
    /// Creates a query handle for the results.
    /// </summary>
    /// <returns>The query handle.</returns>
    QueryHandle GetQuery();

    /// <summary>
    /// Creates a sort descriptor handle for the results.
    /// </summary>
    /// <returns>The sort descriptor handle.</returns>
    SortDescriptorHandle GetSortDescriptor();

    /// <summary>
    /// Gets a value indicating whether the results may carry sort, limit, skip or distinct steps (they come from
    /// Filter, a list, a freeze...). False only for all rows of a table, which saves asking native code.
    /// </summary>
    bool MayHaveSteps { get; }
}
