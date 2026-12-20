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
using System.Runtime.InteropServices;
using Realms.Exceptions;
using Realms.Extensions;
using Realms.Helpers;
using Realms.Native;
using Realms.Schema;

namespace Realms;

internal class ObjectHandle : NotifiableObjectHandleBase
{
    private static class NativeMethods
    {
#pragma warning disable IDE0049 // Naming Styles

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_is_valid", CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.U1)]
        public static extern bool get_is_valid(ObjectHandle objectHandle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_destroy", CallingConvention = CallingConvention.Cdecl)]
        public static extern void destroy(IntPtr objectHandle);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_value", CallingConvention = CallingConvention.Cdecl)]
        public static extern void get_value(ObjectHandle handle, IntPtr propertyIndex, out PrimitiveValue value, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_values", CallingConvention = CallingConvention.Cdecl)]
        public static extern unsafe ulong get_values(ObjectHandle handle, IntPtr* propertyIndices, IntPtr count, PrimitiveValue* values, out ulong* versioningCounters, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_set_value", CallingConvention = CallingConvention.Cdecl)]
        public static extern void set_value(ObjectHandle handle, IntPtr propertyIndex, PrimitiveValue value, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_set_collection_value", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr set_collection_value(ObjectHandle handle, IntPtr propertyIndex, RealmValueType type, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_create_embedded", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr create_embedded_link(ObjectHandle handle, IntPtr propertyIndex, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_parent", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_parent(ObjectHandle handle, out TableKey tableKey, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_list", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_list(ObjectHandle handle, IntPtr propertyIndex, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_set", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_set(ObjectHandle handle, IntPtr propertyIndex, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_dictionary", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_dictionary(ObjectHandle handle, IntPtr propertyIndex, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_add_int64", CallingConvention = CallingConvention.Cdecl)]
        public static extern Int64 add_int64(ObjectHandle handle, IntPtr propertyIndex, Int64 value, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_remove", CallingConvention = CallingConvention.Cdecl)]
        public static extern void remove(ObjectHandle handle, SharedRealmHandle realmHandle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_equals_object", CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.U1)]
        public static extern bool equals_object(ObjectHandle handle, ObjectHandle otherHandle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_hashcode", CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 get_hashcode(ObjectHandle handle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_backlinks", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_backlinks(ObjectHandle objectHandle, IntPtr property_index, out NativeException nativeException);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_backlinks_for_type", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_backlinks_for_type(ObjectHandle objectHandle, TableKey table_key, IntPtr source_property_index, out NativeException nativeException);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_thread_safe_reference", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_thread_safe_reference(ObjectHandle objectHandle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_add_notification_callback", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr add_notification_callback(ObjectHandle objectHandle, IntPtr managedObjectHandle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_backlink_count", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr get_backlink_count(ObjectHandle objectHandle, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_freeze", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr freeze(ObjectHandle handle, SharedRealmHandle frozen_realm, out NativeException ex);

        [DllImport(InteropConfig.DLL_NAME, EntryPoint = "object_get_schema", CallingConvention = CallingConvention.Cdecl)]
        public static extern void get_schema(ObjectHandle objectHandle, IntPtr callback, out NativeException ex);

#pragma warning restore IDE0049 // Naming Styles
    }

    // A handle made from a row's keys (rows of results, Realm.Find, and every link native hands out: elements of lists
    // and sets, link properties, dictionary and RealmValue links; see the keys constructor) has no native object at first: most
    // rows are only loaded, or read through the read cache, which needs none. Creating one per row (a heap object that
    // holds a reference to the Realm) and destroying it again after the finalizer ran made up about half the cost of
    // materializing a row. Reads go to native by the row's keys (shared_realm_get_value_by_key and _values_by_key),
    // which needs no native object either. Anything else (writes, collections, notifications, thread-safe references)
    // creates it first, in EnsureNative. If the row was deleted by then, the handle stays without one and behaves like
    // a native object of a deleted row: IsValid is false and everything else throws the same exception.
    private const int HasNative = 0;
    private const int KeysOnly = 1;
    private const int RowGone = 2;

    // _objKey is -1 (core's null key) in a handle made from a native object: it has no keys. 16 bytes per handle.
    private readonly TableKey _tableKey;
    private volatile int _state;
    private readonly long _objKey;

    public bool IsValid
    {
        get
        {
            if (IsClosed || Root?.IsClosed == true)
            {
                return false;
            }

            if (!TryEnsureNative())
            {
                return false;
            }

            var result = NativeMethods.get_is_valid(this, out var nativeException);
            nativeException.ThrowIfNecessary();
            return result;
        }
    }

    [Preserve]
    public ObjectHandle(SharedRealmHandle root, IntPtr handle) : base(root, handle)
    {
        _objKey = -1;
    }

    /// <summary>
    /// Initializes a handle of the row with <paramref name="objKey"/> in the table, without a native object until a call
    /// needs one (see <see cref="EnsureNative"/>).
    /// </summary>
    public ObjectHandle(SharedRealmHandle root, TableKey tableKey, long objKey) : base(root, IntPtr.Zero)
    {
        _tableKey = tableKey;
        _objKey = objKey;
        _state = KeysOnly;

        // Nothing to release until the native object exists (CreateNative registers the finalizer again). A finalizer
        // that runs for nothing still cost about 200 ns per row.
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Creates the native object if this handle has only its row's keys so far.
    /// </summary>
    /// <exception cref="RealmInvalidObjectException">The row no longer exists, as a native call on a deleted object throws.</exception>
    internal void EnsureNative()
    {
        if (_state != HasNative && !CreateNative())
        {
            throw new RealmInvalidObjectException("Attempted to access detached row");
        }
    }

    private bool TryEnsureNative() => _state == HasNative || CreateNative();

    // Returns false when the row no longer exists. Locks because a frozen object can be used from several threads.
    private bool CreateNative()
    {
        lock (this)
        {
            if (_state == KeysOnly)
            {
                var ptr = Root!.GetObjectByKey(_tableKey, _objKey);
                if (ptr == IntPtr.Zero)
                {
                    _state = RowGone;
                }
                else
                {
                    SetHandle(ptr);
                    GC.ReRegisterForFinalize(this);
                    _state = HasNative;
                }
            }

            return _state == HasNative;
        }
    }

    public bool ObjEquals(ObjectHandle other)
    {
        EnsureIsOpen();

        // Like object_equals_object, a deleted row equals nothing.
        if (!TryEnsureNative() || !other.TryEnsureNative())
        {
            return false;
        }

        var result = NativeMethods.equals_object(this, other, out var nativeException);
        nativeException.ThrowIfNecessary();

        return result;
    }

    public int GetObjHash()
    {
        EnsureIsOpen();

        if (_objKey >= 0)
        {
            // The formula of object_get_hashcode, so that both kinds of handle of the same row hash alike.
            unchecked
            {
                var hashCode = -986587137;
                hashCode = (hashCode * -1521134295) + (int)_tableKey.Value;
                hashCode = (hashCode * -1521134295) + (int)_objKey;
                return hashCode;
            }
        }

        var result = NativeMethods.get_hashcode(this, out var nativeException);
        nativeException.ThrowIfNecessary();

        return result;
    }

    public override void Unbind() => NativeMethods.destroy(handle);

    public RealmValue GetValue(string propertyName, Metadata metadata, Realm realm)
    {
        EnsureIsOpen();

        var propertyIndex = metadata.GetPropertyIndex(propertyName, out var slot);
        return GetValue(propertyIndex, slot, metadata, realm);
    }

    /// <summary>
    /// Gets a property by the number the model class gives it (see <see cref="Metadata.GetNumberedProperty"/>).
    /// </summary>
    public RealmValue GetValue(int propertyNumber, string propertyName, Metadata metadata, Realm realm)
    {
        EnsureIsOpen();

        var property = metadata.GetNumberedProperty(propertyNumber, propertyName);
        return GetValue(property.Index, property.Slot, metadata, realm);
    }

    private RealmValue GetValue(IntPtr propertyIndex, int slot, Metadata metadata, Realm realm)
    {
        // The read cache (see ObjectReadCache): a row whose properties are read more than once is read in one native
        // call and served from the thread's cache while core's versioning counters for its table are unchanged (see
        // ObjectReadCache.For for when the cache is used).
        if (slot >= 0)
        {
            if (ObjectReadCache.For(realm) is { } readCache &&
                readCache.TryGet(this, metadata, slot, out var cachedValue, out var cachedString))
            {
                return cachedValue.Type == RealmValueType.String
                    ? cachedString!
                    : new RealmValue(cachedValue, realm, this, propertyIndex);
            }
        }

        // A row held by its keys is read by key: creating its native object only to read it costs more than the read.
        if (_state != HasNative)
        {
            return new RealmValue(Root!.GetValueByKey(_tableKey, _objKey, propertyIndex), realm, this, propertyIndex);
        }

        NativeMethods.get_value(this, propertyIndex, out var result, out var nativeException);
        nativeException.ThrowIfNecessary();

        return new RealmValue(result, realm, this, propertyIndex);
    }

    /// <summary>
    /// Reads the properties at <paramref name="propertyIndices"/> into <paramref name="values"/> in one native call
    /// (object_get_values). String values point into the Realm file: copy them before the next call into the Realm.
    /// </summary>
    /// <returns>The current sum of the table's versioning counters; <paramref name="versioningCounters"/> points at them.</returns>
    public unsafe ulong GetValues(IntPtr[] propertyIndices, PrimitiveValue[] values, out ulong* versioningCounters)
    {
        if (_state != HasNative)
        {
            return Root!.GetValuesByKey(_tableKey, _objKey, propertyIndices, values, out versioningCounters);
        }

        ulong token;
        fixed (IntPtr* indicesPtr = propertyIndices)
        fixed (PrimitiveValue* valuesPtr = values)
        {
            token = NativeMethods.get_values(this, indicesPtr, (IntPtr)propertyIndices.Length, valuesPtr, out versioningCounters, out var nativeException);
            nativeException.ThrowIfNecessary();
        }

        return token;
    }

    public RealmSchema GetSchema()
    {
        EnsureIsOpen();
        EnsureNative();

        RealmSchema? result = null;
        Action<Native.Schema> callback = (nativeSmallSchema) => result = RealmSchema.CreateFromObjectStoreSchema(nativeSmallSchema);
        var callbackHandle = GCHandle.Alloc(callback);

        try
        {
            NativeMethods.get_schema(this, GCHandle.ToIntPtr(callbackHandle), out var nativeException);
            nativeException.ThrowIfNecessary();
        }
        finally
        {
            callbackHandle.Free();
        }

        return result!;
    }

    public void SetValue(string propertyName, Metadata metadata, in RealmValue value, Realm realm)
    {
        EnsureIsOpen();

        SetValue(metadata.GetPropertyIndex(propertyName), propertyName, metadata, value, realm);
    }

    /// <summary>
    /// Sets a property by the number the model class gives it (see <see cref="Metadata.GetNumberedProperty"/>).
    /// </summary>
    public void SetValue(int propertyNumber, string propertyName, Metadata metadata, in RealmValue value, Realm realm)
    {
        EnsureIsOpen();

        SetValue(metadata.GetNumberedProperty(propertyNumber, propertyName).Index, propertyName, metadata, value, realm);
    }

    // propertyName is the name of the property at propertyIndex, for embedded objects and error messages.
    private void SetValue(IntPtr propertyIndex, string propertyName, Metadata metadata, in RealmValue value, Realm realm)
    {
        EnsureNative();

        // We need to special-handle objects because they need to be managed before we can set them.
        if (value.Type == RealmValueType.Object)
        {
            switch (value.AsIRealmObject())
            {
                case IRealmObject { IsManaged: false } realmObj:
                    realm.Add(realmObj);
                    break;
                case IEmbeddedObject embeddedObj:
                    if (embeddedObj.IsManaged)
                    {
                        NativeMethods.get_value(this, propertyIndex, out var existingValue, out var ex);
                        ex.ThrowIfNecessary();
                        if (existingValue.TryGetObjectHandle(realm, out var existingObjectHandle) &&
                            embeddedObj.GetObjectHandle()!.ObjEquals(existingObjectHandle))
                        {
                            // We're trying to set an object to the same value - treat it as a no-op.
                            return;
                        }

                        throw new RealmException($"Can't link to an embedded object that is already managed. Attempted to set {value} to {metadata.Schema.Name}.{propertyName}");
                    }

                    if (GetProperty(propertyName, metadata).Type.IsRealmValue())
                    {
                        throw new NotSupportedException($"A RealmValue cannot contain an embedded object. Attempted to set {value} to {metadata.Schema.Name}.{propertyName}");
                    }

                    var embeddedHandle = CreateEmbeddedObjectForProperty(propertyName, metadata);
                    realm.ManageEmbedded(embeddedObj, embeddedHandle);
                    return;
            }
        }
        else if (value.Type.IsCollection())
        {
            var collectionPtr = NativeMethods.set_collection_value(this, propertyIndex, value.Type, out var collNativeException);
            collNativeException.ThrowIfNecessary();

            switch (value.Type)
            {
                case RealmValueType.List:
                    CollectionHelpers.PopulateCollection(realm, new ListHandle(Root!, collectionPtr), value);
                    break;
                case RealmValueType.Dictionary:
                    CollectionHelpers.PopulateCollection(realm, new DictionaryHandle(Root!, collectionPtr), value);
                    break;
            }

            return;
        }

        var (primitive, handles) = value.ToNative();
        NativeMethods.set_value(this, propertyIndex, primitive, out var nativeException);
        handles?.Dispose();
        nativeException.ThrowIfNecessary();
    }

    public long AddInt64(IntPtr propertyIndex, long value)
    {
        EnsureIsOpen();
        EnsureNative();

        var result = NativeMethods.add_int64(this, propertyIndex, value, out var nativeException);
        nativeException.ThrowIfNecessary();
        return result;
    }

    public void SetValueUnique(string propertyName, Metadata metadata, in RealmValue value)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);

        NativeMethods.get_value(this, propertyIndex, out var result, out var nativeException);
        nativeException.ThrowIfNecessary();

        // Objects can't be PKs, so realm: null is fine.
        var currentValue = new RealmValue(result, realm: null, this, propertyIndex);

        if (!currentValue.Equals(value))
        {
            throw new InvalidOperationException($"Once set, primary key properties may not be modified. Current primary key value: {currentValue}, new value: {value}");
        }
    }

    public void RemoveFromRealm(SharedRealmHandle realmHandle)
    {
        EnsureIsOpen();
        EnsureNative();

        NativeMethods.remove(this, realmHandle, out var nativeException);
        nativeException.ThrowIfNecessary();
    }

    public RealmList<T> GetList<T>(Realm realm, string propertyName, Metadata metadata, string? objectType)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);
        var listPtr = NativeMethods.get_list(this, propertyIndex, out var nativeException);
        nativeException.ThrowIfNecessary();

        var listHandle = new ListHandle(Root!, listPtr);
        var objectMetadata = objectType == null ? null : realm.Metadata[objectType];
        return new RealmList<T>(realm, listHandle, objectMetadata);
    }

    public RealmSet<T> GetSet<T>(Realm realm, string propertyName, Metadata metadata, string? objectType)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);
        var setPtr = NativeMethods.get_set(this, propertyIndex, out var nativeException);
        nativeException.ThrowIfNecessary();

        var setHandle = new SetHandle(Root!, setPtr);
        var objectMetadata = objectType == null ? null : realm.Metadata[objectType];
        return new RealmSet<T>(realm, setHandle, objectMetadata);
    }

    public RealmDictionary<TValue> GetDictionary<TValue>(Realm realm, string propertyName, Metadata metadata, string? objectType)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);
        var dictionaryPtr = NativeMethods.get_dictionary(this, propertyIndex, out var nativeException);
        nativeException.ThrowIfNecessary();

        var dictionaryHandle = new DictionaryHandle(Root!, dictionaryPtr);
        var objectMetadata = objectType == null ? null : realm.Metadata[objectType];
        return new RealmDictionary<TValue>(realm, dictionaryHandle, objectMetadata);
    }

    public ObjectHandle CreateEmbeddedObjectForProperty(string propertyName, Metadata metadata)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);
        var objPtr = NativeMethods.create_embedded_link(this, propertyIndex, out var ex);
        ex.ThrowIfNecessary();
        return new ObjectHandle(Root!, objPtr);
    }

    public ObjectHandle GetParent(out TableKey tableKey)
    {
        EnsureIsOpen();
        EnsureNative();

        var parentObjPtr = NativeMethods.get_parent(this, out tableKey, out var nativeException);
        nativeException.ThrowIfNecessary();

        return new ObjectHandle(Root!, parentObjPtr);
    }

    public ResultsHandle GetBacklinks(string propertyName, Metadata metadata)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);
        var resultsPtr = NativeMethods.get_backlinks(this, propertyIndex, out var nativeException);
        nativeException.ThrowIfNecessary();

        return new ResultsHandle(Root!, resultsPtr);
    }

    public ResultsHandle GetBacklinksForType(TableKey tableKey, string propertyName, Metadata metadata)
    {
        EnsureIsOpen();
        EnsureNative();

        var propertyIndex = metadata.GetPropertyIndex(propertyName);
        var resultsPtr = NativeMethods.get_backlinks_for_type(this, tableKey, propertyIndex, out var nativeException);
        nativeException.ThrowIfNecessary();

        return new ResultsHandle(Root!, resultsPtr);
    }

    public int GetBacklinkCount()
    {
        EnsureIsOpen();
        EnsureNative();

        var result = NativeMethods.get_backlink_count(this, out var nativeException);
        nativeException.ThrowIfNecessary();
        return (int)result;
    }

    public override ThreadSafeReferenceHandle GetThreadSafeReference()
    {
        EnsureIsOpen();
        EnsureNative();

        var result = NativeMethods.get_thread_safe_reference(this, out var nativeException);
        nativeException.ThrowIfNecessary();

        return new ThreadSafeReferenceHandle(result);
    }

    public NotificationTokenHandle AddNotificationCallback(IntPtr managedObjectHandle)
    {
        EnsureIsOpen();
        EnsureNative();
        var result = NativeMethods.add_notification_callback(this, managedObjectHandle, out var nativeException);
        nativeException.ThrowIfNecessary();

        return new NotificationTokenHandle(Root!, result);
    }

    public ObjectHandle Freeze(SharedRealmHandle frozenRealmHandle)
    {
        EnsureIsOpen();

        // The frozen Realm is at the version this Realm reads, so the same keys name the same row there (or none, if it
        // was deleted, as object_freeze gives an invalid object for a deleted row).
        if (_state != HasNative)
        {
            return new ObjectHandle(frozenRealmHandle, _tableKey, _objKey);
        }

        var result = NativeMethods.freeze(this, frozenRealmHandle, out var nativeException);
        nativeException.ThrowIfNecessary();
        return new ObjectHandle(frozenRealmHandle, result);
    }

    private static Property GetProperty(string propertyName, Metadata metadata)
    {
        if (metadata.Schema.TryFindProperty(propertyName, out var result))
        {
            return result;
        }

        throw new MissingMemberException(metadata.Schema.Name, propertyName);
    }
}
