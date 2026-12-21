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
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;

namespace Realms;

/// <summary>
/// The result of <c>Select(d => d.Property)</c>, <c>GroupBy(d => d.Property)</c> or <c>DefaultIfEmpty()</c> over a Realm query: a live, read-only list
/// over the query's results. Count and the indexer read the results as they are now, and <see cref="CollectionChanged"/>
/// and <see cref="PropertyChanged"/> follow the results' change notifications, so a MAUI CollectionView or Picker bound
/// to it stays up to date. It is not a Realm collection: operators applied to it run in memory (see
/// <see cref="InMemoryQueryProvider"/>), over the values at the time they are enumerated.
/// </summary>
/// <typeparam name="T">The type of the values.</typeparam>
/// <remarks>
/// Generic over the value type only, with the query's results behind <see cref="ILiveSequenceSource"/>: the projection
/// is created where the results' object type is only known at run time, and making a generic type over it there would
/// need code generated at run time (NativeAOT).
/// </remarks>
internal sealed class LiveSequence<T> : IQueryable<T>, IInMemoryQueryable, IReadOnlyList<T>, IList, INotifyCollectionChanged, INotifyPropertyChanged
{
    private readonly ILiveSequenceSource _source;
    private readonly Func<object, T> _project;

    // The properties whose changes change a value: the projected key path. Null when values are the objects themselves,
    // whose own changes are not changes of this list.
    private readonly KeyPathsCollection? _keyPaths;

    private readonly bool _defaultIfEmpty;
    private readonly T _defaultValue;

    // The source subscription, while anyone listens to the events.
    private IDisposable? _token;
    private NotifyCollectionChangedEventHandler? _collectionChanged;
    private PropertyChangedEventHandler? _propertyChanged;

    // The source's count when the last event was raised, to tell when a DefaultIfEmpty list switches between its rows
    // and the default.
    private int _lastSourceCount;

    private LiveSequence(ILiveSequenceSource source, Func<object, T> project, KeyPathsCollection? keyPaths, bool defaultIfEmpty, T defaultValue)
    {
        _source = source;
        _project = project;
        _keyPaths = keyPaths;
        _defaultIfEmpty = defaultIfEmpty;
        _defaultValue = defaultValue;
        Expression = Expression.Constant(this);
    }

    /// <summary>
    /// <paramref name="project"/> applied to each object of <paramref name="source"/>; a value changes when one of
    /// <paramref name="keyPaths"/> (C# property names) changes.
    /// </summary>
    internal static LiveSequence<T> Projection(ILiveSequenceSource source, Func<object, T> project, KeyPathsCollection keyPaths)
        => new(source, project, keyPaths, defaultIfEmpty: false, default!);

    /// <summary>The objects of <paramref name="source"/>, or <paramref name="defaultValue"/> alone when there are none.</summary>
    internal static LiveSequence<T> DefaultIfEmpty(ILiveSequenceSource source, T defaultValue)
        => new(source, item => (T)item, keyPaths: null, defaultIfEmpty: true, defaultValue);

    public int Count
    {
        get
        {
            var count = _source.Count;
            return count == 0 && _defaultIfEmpty ? 1 : count;
        }
    }

    public T this[int index]
    {
        get
        {
            if (_defaultIfEmpty && index == 0 && _source.Count == 0)
            {
                return _defaultValue;
            }

            return _project(_source.GetItem(index));
        }
    }

    public IEnumerator<T> GetEnumerator() => Values().GetEnumerator();

    // A plain iterator over the values as they are now; the in-memory operators run over it.
    private IEnumerable<T> Values()
    {
        var any = false;
        foreach (var item in _source.Items)
        {
            any = true;
            yield return _project(item);
        }

        if (!any && _defaultIfEmpty)
        {
            yield return _defaultValue;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public Type ElementType => typeof(T);

    public Expression Expression { get; }

    // Operators applied to this list run in memory over its current values.
    public IQueryProvider Provider => InMemoryQueryProvider.Instance;

    IQueryable<TResult> IInMemoryQueryable.CreateQuery<TResult>(MethodCallExpression call) => InMemoryOperators<T>.CreateQuery<TResult>(Values(), call);

    TResult IInMemoryQueryable.Execute<TResult>(MethodCallExpression call) => InMemoryOperators<T>.Execute<TResult>(Values(), call);

    public event NotifyCollectionChangedEventHandler? CollectionChanged
    {
        add
        {
            _collectionChanged += value;
            UpdateSubscription();
        }

        remove
        {
            _collectionChanged -= value;
            UpdateSubscription();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged
    {
        add
        {
            _propertyChanged += value;
            UpdateSubscription();
        }

        remove
        {
            _propertyChanged -= value;
            UpdateSubscription();
        }
    }

    private void UpdateSubscription()
    {
        var listening = _collectionChanged != null || _propertyChanged != null;
        if (listening && _token == null)
        {
            _lastSourceCount = _source.Count;
            _token = _source.Subscribe(OnSourceChanged, _keyPaths ?? KeyPathsCollection.Shallow);
        }
        else if (!listening && _token != null)
        {
            _token.Dispose();
            _token = null;
        }
    }

    private void OnSourceChanged(ChangeSet? changes)
    {
        var isValid = _source.IsValid;
        var count = isValid ? _source.Count : 0;
        var wasEmpty = _lastSourceCount == 0;
        _lastSourceCount = count;

        // The first call has no change set: the list may have changed since it was read, so it is read again. The same
        // when the results became invalid, and when a DefaultIfEmpty list switches between its rows and the default.
        NotifyCollectionChangedEventArgs args;
        if (changes == null || !isValid || (_defaultIfEmpty && (wasEmpty || count == 0)))
        {
            args = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset);
        }
        else
        {
            args = CollectionChangedEvents.ToArgs(changes, i => this[i]);
        }

        _collectionChanged?.Invoke(this, args);
        _propertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
        _propertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
    }

    object? IList.this[int index]
    {
        get => this[index];
        set => throw ReadOnly();
    }

    bool IList.IsReadOnly => true;

    bool IList.IsFixedSize => false;

    bool ICollection.IsSynchronized => false;

    object ICollection.SyncRoot => this;

    int IList.Add(object? value) => throw ReadOnly();

    void IList.Clear() => throw ReadOnly();

    void IList.Insert(int index, object? value) => throw ReadOnly();

    void IList.Remove(object? value) => throw ReadOnly();

    void IList.RemoveAt(int index) => throw ReadOnly();

    bool IList.Contains(object? value) => ((IList)this).IndexOf(value) >= 0;

    int IList.IndexOf(object? value)
    {
        var comparer = EqualityComparer<T>.Default;
        var index = 0;
        foreach (var item in this)
        {
            if (value is T typed ? comparer.Equals(item, typed) : value == null && item == null)
            {
                return index;
            }

            index++;
        }

        return -1;
    }

    void ICollection.CopyTo(Array array, int index)
    {
        foreach (var item in this)
        {
            array.SetValue(item, index++);
        }
    }

    private static NotSupportedException ReadOnly() => new("The result of Select, GroupBy or DefaultIfEmpty over a Realm query is read-only.");
}

/// <summary>The query results a <see cref="LiveSequence{T}"/> reads, without their object type.</summary>
internal interface ILiveSequenceSource
{
    int Count { get; }

    bool IsValid { get; }

    IEnumerable Items { get; }

    object GetItem(int index);

    IDisposable Subscribe(Action<ChangeSet?> onChange, KeyPathsCollection keyPaths);
}
