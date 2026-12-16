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

#pragma once

#include "shared_realm_cs.hpp"
#include "error_handling.hpp"
#include "marshalling.hpp"

#include <realm/object-store/object_accessor.hpp>

using namespace realm;
using namespace realm::binding;

namespace realm {
    inline void verify_can_get(const Object& object) {
        if (object.realm()->is_closed())
            throw RealmClosedException();

        if (!object.is_valid())
            throw RowDetachedException();

        object.realm()->verify_thread();
    }

    inline void verify_can_set(const Object& object) {
        if (object.realm()->is_closed())
            throw RealmClosedException();

        if (!object.is_valid())
            throw RowDetachedException();

        object.realm()->verify_in_write();
    }

    inline const Property& get_property(const Object& object, const size_t property_index) {
        return object.get_object_schema().persisted_properties[property_index];
    }

    inline const ColKey get_column_key(const Object& object, const size_t property_index) {
         return get_property(object, property_index).column_key;
    }

    namespace binding {
        // Reads the cacheable properties of obj for the managed read cache (ObjectReadCache); see object_get_values.
        uint64_t get_cacheable_values(const Obj& obj, const ObjectSchema& schema, const size_t* property_ndxs, size_t count,
                                      realm_value_t* out, const Allocator::VersioningCounters** counters);

        // Reads one property of obj; see object_get_value.
        void get_value(const Obj& obj, const ObjectSchema& schema, const SharedRealm& realm, size_t property_ndx, realm_value_t* value);
    }
}
