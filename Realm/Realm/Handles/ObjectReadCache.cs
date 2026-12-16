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
using Realms.Native;

namespace Realms;

/// <summary>
/// A per-thread cache of the property values of the rows read last, so that reading several properties of an object
/// costs one native call instead of one per property.
/// </summary>
/// <remarks>
/// <para>
/// The first get on an object goes to native as before (an object read for one property costs no more than it did).
/// The second get on the same object reads all its cacheable properties (see <see cref="Metadata.CachedPropertyIndices"/>)
/// in one call (object_get_values) into one of two entries, which are then served from here. Two entries keep
/// alternating reads of two objects (comparisons) cached. The buffers are reused, so a hit or a refill allocates
/// nothing but the strings it copies.
/// </para>
/// <para>
/// Enumerating results can fill an entry while it materializes a row (<see cref="FillFromResults"/>, one native call
/// for the row and its values), so that the first read of the row is a hit too. The enumerator does that only after
/// the previous row was read at least twice (<see cref="WasReadTwice"/>), so loading rows without reading them costs
/// nothing extra.
/// </para>
/// <para>
/// An entry is valid while the sum of core's versioning counters for the object's table is the one it was filled at
/// (Allocator::VersioningCounters): every write to the table's rows moves the content counter, an advance or rollback
/// of the Realm moves the storage counter, and a detach of the table (closing the Realm) moves the instance counter.
/// The counters only grow, and core never frees a table accessor, so the pointer stays readable. The caller checks
/// that the Realm is open, that this is the Realm's own thread (or the Realm is frozen), and that no managed write
/// transaction is open.
/// </para>
/// </remarks>
internal sealed unsafe class ObjectReadCache
{
    /// <summary>
    /// The type object_get_values gives a value it leaves to object_get_value (a <see cref="RealmValue"/> that holds a
    /// link, a collection or binary data). Outside <see cref="RealmValueType"/>'s range on purpose.
    /// </summary>
    private const RealmValueType NotCachedType = (RealmValueType)0xFF;

    [ThreadStatic]
    private static ObjectReadCache? _current;

    private readonly Entry _first = new();
    private readonly Entry _second = new();
    private Entry _nextToReplace;

    // The object read once (through native) since the last fill. A second get on it fills an entry.
    private ObjectHandle? _readOnce;

    private ObjectReadCache()
    {
        _nextToReplace = _first;
    }

    /// <summary>
    /// Gets the calling thread's cache. Its identity also tells a Realm whether it is being used on its own thread
    /// (see Realm.OwnerReadCache).
    /// </summary>
    public static ObjectReadCache Current => _current ??= new ObjectReadCache();

    /// <summary>
    /// Gets the calling thread's cache if objects of <paramref name="realm"/> may be served from it: the Realm is frozen,
    /// or this is its own thread and no managed write transaction is open (nearly every write moves the counters).
    /// Other threads go to native, which throws as before.
    /// </summary>
    public static ObjectReadCache? For(Realm realm)
    {
        var current = Current;
        return realm.IsFrozen || (realm.OwnerReadCache == current && !realm.HasActiveTransaction) ? current : null;
    }

    /// <summary>
    /// Gets a cached value of <paramref name="handle"/>'s property at <paramref name="slot"/> (see
    /// <see cref="Metadata.GetPropertyIndex(string, out int)"/>), filling the cache when the object is read the second time.
    /// </summary>
    /// <returns><c>false</c> when the caller must read the property through native.</returns>
    public bool TryGet(ObjectHandle handle, Metadata metadata, int slot, out PrimitiveValue value, out string? stringValue)
    {
        var entry = ReferenceEquals(_first.Handle, handle) ? _first : ReferenceEquals(_second.Handle, handle) ? _second : null;
        if (entry is null)
        {
            if (!ReferenceEquals(_readOnce, handle))
            {
                _readOnce = handle;
                value = default;
                stringValue = null;
                return false;
            }

            entry = TakeNextEntry();
            Fill(entry, handle, metadata);
            entry.Reads = 1; // the read that went to native
        }
        else if (entry.CurrentToken() != entry.Token)
        {
            Fill(entry, handle, metadata);
        }

        entry.Reads++;

        value = entry.Values[slot];
        stringValue = entry.Strings[slot];
        return value.Type != NotCachedType;
    }

    /// <summary>
    /// Gets whether <paramref name="handle"/> is cached and was read at least twice since it was cached (counting the
    /// read that preceded the fill). Tells an enumerator that the rows it materializes are being read.
    /// </summary>
    public bool WasReadTwice(ObjectHandle handle)
    {
        var entry = ReferenceEquals(_first.Handle, handle) ? _first : ReferenceEquals(_second.Handle, handle) ? _second : null;
        return entry?.Reads >= 2;
    }

    /// <summary>
    /// Gets whether <paramref name="handle"/> has an entry (filled, possibly stale). For tests of when entries are filled.
    /// </summary>
    internal bool Contains(ObjectHandle handle) => ReferenceEquals(_first.Handle, handle) || ReferenceEquals(_second.Handle, handle);

    /// <summary>
    /// Materializes the object at <paramref name="index"/> of <paramref name="results"/> (results of objects of
    /// <paramref name="metadata"/>'s type) and fills an entry with its values, in one native call.
    /// </summary>
    /// <returns>The object's handle, or <c>null</c> if the row no longer exists.</returns>
    public ObjectHandle? FillFromResults(ResultsHandle results, int index, Metadata metadata, Realm realm)
    {
        var entry = TakeNextEntry();
        _readOnce = null;
        entry.Clear();

        var indices = metadata.CachedPropertyIndices;
        EnsureCapacity(entry, indices.Length);

        var token = results.GetObjectWithValues(index, out var objKey, indices, entry.Values, out var counters);
        if (objKey == -1)
        {
            return null;
        }

        var handle = new ObjectHandle(realm.SharedRealmHandle, metadata.TableKey, objKey);

        CopyStrings(entry, indices.Length);

        entry.Counters = counters;
        entry.Token = token;
        entry.Handle = handle;
        return handle;
    }

    /// <summary>
    /// Drops the thread's references to cached objects (when a Realm is disposed, so that none is kept alive).
    /// </summary>
    public static void Clear()
    {
        var current = _current;
        if (current is not null)
        {
            current._first.Clear();
            current._second.Clear();
            current._readOnce = null;
        }
    }

    private void Fill(Entry entry, ObjectHandle handle, Metadata metadata)
    {
        _readOnce = null;
        entry.Clear();

        var indices = metadata.CachedPropertyIndices;
        EnsureCapacity(entry, indices.Length);

        var token = handle.GetValues(indices, entry.Values, out var counters);
        CopyStrings(entry, indices.Length);

        entry.Counters = counters;
        entry.Token = token;
        entry.Handle = handle;
    }

    private Entry TakeNextEntry()
    {
        var entry = _nextToReplace;
        _nextToReplace = entry == _first ? _second : _first;
        return entry;
    }

    private static void EnsureCapacity(Entry entry, int count)
    {
        if (entry.Values.Length < count)
        {
            entry.Values = new PrimitiveValue[count];
            entry.Strings = new string?[count];
        }
    }

    // Copies the strings before anything else calls into the Realm: they point into the file.
    private static void CopyStrings(Entry entry, int count)
    {
        var values = entry.Values;
        var strings = entry.Strings;
        for (var i = 0; i < count; i++)
        {
            strings[i] = values[i].Type == RealmValueType.String ? values[i].AsString() : null;
        }
    }

    private sealed class Entry
    {
        public ObjectHandle? Handle;
        public ulong* Counters;
        public ulong Token;

        // Reads served for Handle since it was cached (see WasReadTwice).
        public int Reads;
        public PrimitiveValue[] Values = Array.Empty<PrimitiveValue>();
        public string?[] Strings = Array.Empty<string?>();

        // Plain reads are enough: the counters only change inside native calls on this thread. A table accessor that
        // was detached and recycled into another thread's transaction is written by that thread, but the detach
        // already moved the counters this entry saw.
        public ulong CurrentToken() => Counters[0] + Counters[1] + Counters[2];

        public void Clear()
        {
            Handle = null;
            Counters = null;
            Token = 0;
            Reads = 0;
        }
    }
}
