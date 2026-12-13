////////////////////////////////////////////////////////////////////////////
//
// Copyright 2022 Realm Inc.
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

namespace Realms.Extensions;

[Preserve(AllMembers = true)]
internal static class RealmObjectExtensions
{
    public static ObjectHandle? GetObjectHandle(this IRealmObjectBase iro)
    {
        return (iro.Accessor as ManagedAccessor)?.ObjectHandle;
    }

    public static Metadata? GetObjectMetadata(this IRealmObjectBase iro)
    {
        return (iro.Accessor as ManagedAccessor)?.Metadata;
    }

    public static RealmResults<T> GetBacklinksForHandle<T>(this IRealmObjectBase iro, string propertyName, ResultsHandle resultsHandle)
        where T : IRealmObjectBase
    {
        return ((ManagedAccessor)iro.Accessor).GetBacklinksForHandle<T>(propertyName, resultsHandle);
    }

    public static void CreateAndSetAccessor(this ISettableManagedAccessor iro,
        ObjectHandle handle, Realm realm, Metadata metadata,
        bool copyToRealm = false, bool update = false, bool skipDefaults = false, RealmValue[]? creationValues = null)
    {
        var accessor = metadata.Helper.CreateAccessor() ?? new GenericManagedAccessor();
        accessor.Initialize(realm, handle, metadata);
        if (creationValues == null)
        {
            iro.SetManagedAccessor(accessor, copyToRealm ? metadata.Helper : null, update, skipDefaults);
            return;
        }

        // The object was created with these values (Realm.AddInternal); the generated copy code skips them.
        accessor.CreationValues = creationValues;
        try
        {
            iro.SetManagedAccessor(accessor, copyToRealm ? metadata.Helper : null, update, skipDefaults);
        }
        finally
        {
            accessor.CreationValues = null;
        }
    }
}
