////////////////////////////////////////////////////////////////////////////
//
// Copyright 2021 Realm Inc.
//
// Licensed under the Apache License, Version 2.0 (the "License")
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
using Realms.Helpers;

namespace Realms.Schema;

/// <summary>
/// A base class for the schema builders exposed by Realm.
/// </summary>
/// <typeparam name="T">The type of the elements contained in the builder.</typeparam>
public abstract class SchemaBuilderBase<T> : IEnumerable<T>
{
    // The elements in the order they were added, in an array rather than a Dictionary<string, T>: the builders hold a few
    // to a few dozen elements, and ObjectSchema.Builder is built over the Property struct, so a dictionary would be one
    // more generic instantiation over a value type, which Mono sets up the first time a process uses it (every generated
    // model schema goes through this builder when the first Realm is opened). Lookups by name are linear.
    private T[] _items = new T[8];
    private int _count;
    private int _version;

    /// <summary>
    /// Gets or sets an element in the builder by name.
    /// </summary>
    /// <param name="name">The name of the element.</param>
    /// <returns>The element with the specified name.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="name"/> is <c>null</c>.</exception>
    /// <exception cref="KeyNotFoundException">Thrown by the getter if the builder doesn't contain an element with the specified <paramref name="name"/>.</exception>
    public T this[string name]
    {
        get
        {
            var index = IndexOf(name);
            return index >= 0 ? _items[index] : throw new KeyNotFoundException($"The given key '{name}' was not present in the dictionary.");
        }

        set
        {
            Argument.NotNull(name, nameof(name));
            Argument.NotNull(value, nameof(value));

            if (name != GetKey(value))
            {
                throw new ArgumentException($"The name of the element ('{GetKey(value)}') doesn't match the provided name ('{name}'). ", nameof(name));
            }

            var index = IndexOf(name);
            if (index >= 0)
            {
                _items[index] = value;
                _version++;
            }
            else
            {
                Append(value);
            }
        }
    }

    /// <summary>
    /// Gets the number of elements the builder contains.
    /// </summary>
    /// <value>The number of elements in the builder.</value>
    public int Count => _count;

    /// <summary>
    /// Adds an element to the builder, replacing any existing element with the same key.
    /// </summary>
    /// <param name="item">The element to add.</param>
    protected void Add(T item)
    {
        Argument.NotNull(item, nameof(item));

        var key = GetKey(item);
        if (IndexOf(key) >= 0)
        {
            throw new ArgumentException($"This builder already contains an item with the name '{key}'", nameof(item));
        }

        Append(item);
    }

    /// <summary>
    /// Removes an element from the builder.
    /// </summary>
    /// <param name="item">The element to remove.</param>
    /// <returns><c>true</c> if the element was found and removed; <c>false</c> otherwise.</returns>
    public bool Remove(T item)
    {
        var index = IndexOf(GetKey(item));
        if (index < 0 || !EqualityComparer<T>.Default.Equals(_items[index], item))
        {
            return false;
        }

        RemoveAt(index);
        return true;
    }

    /// <summary>
    /// Removes an element from the builder by name.
    /// </summary>
    /// <param name="name">The name of the element to remove.</param>
    /// <returns><c>true</c> if the element was found and removed; <c>false</c> otherwise.</returns>
    public bool Remove(string name)
    {
        var index = IndexOf(name);
        if (index < 0)
        {
            return false;
        }

        RemoveAt(index);
        return true;
    }

    /// <summary>
    /// Checks if the builder contains the provided element.
    /// </summary>
    /// <param name="item">The item to check for existence.</param>
    /// <returns><c>true</c> if the builder contains the specified item; <c>false</c> otherwise.</returns>
    public bool Contains(T item)
    {
        var index = IndexOf(GetKey(item));
        return index >= 0 && EqualityComparer<T>.Default.Equals(_items[index], item);
    }

    /// <summary>
    /// Checks if the builder contains the provided element by name.
    /// </summary>
    /// <param name="name">The name of the element being searched for.</param>
    /// <returns><c>true</c> if the builder contains the specified item; <c>false</c> otherwise.</returns>
    public bool Contains(string name) => IndexOf(name) >= 0;

    private protected abstract string GetKey(T item);

    // The element with this name, for the derived builders.
    private protected bool TryGetValue(string name, out T value)
    {
        var index = IndexOf(name);
        value = index >= 0 ? _items[index] : default!;
        return index >= 0;
    }

    // A copy of the elements in order, for Build.
    private protected T[] ToArray()
    {
        var result = new T[_count];
        Array.Copy(_items, result, _count);
        return result;
    }

    /// <inheritdoc/>
    public IEnumerator<T> GetEnumerator()
    {
        var version = _version;
        for (var i = 0; i < _count; i++)
        {
            if (version != _version)
            {
                throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
            }

            yield return _items[i];
        }
    }

    /// <inheritdoc/>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private int IndexOf(string name)
    {
        Argument.NotNull(name, nameof(name));

        for (var i = 0; i < _count; i++)
        {
            if (string.Equals(GetKey(_items[i]), name, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    private void Append(T item)
    {
        if (_count == _items.Length)
        {
            // Not Array.Resize<T>: a generic method over the Property struct is another instantiation.
            var grown = new T[_items.Length * 2];
            Array.Copy(_items, grown, _count);
            _items = grown;
        }

        _items[_count++] = item;
        _version++;
    }

    private void RemoveAt(int index)
    {
        _count--;
        Array.Copy(_items, index + 1, _items, index, _count - index);
        _items[_count] = default!;
        _version++;
    }
}
