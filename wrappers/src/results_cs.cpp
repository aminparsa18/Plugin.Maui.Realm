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

#include <algorithm>
#include <cmath>
#include <limits>

#include <realm/parser/query_parser.hpp>

#include <realm.hpp>
#include <realm/object-store/object_accessor.hpp>
#include <realm/object-store/thread_safe_reference.hpp>
#include <realm/object-store/results.hpp>

#include "error_handling.hpp"
#include "filter.hpp"
#include "marshalling.hpp"
#include "notifications_cs.hpp"
#include "object_cs.hpp"
#include "schema_cs.hpp"
#include "realm_export_decls.hpp"

using namespace realm;
using namespace realm::binding;

namespace {

// Whether adding up an integer column over the query's rows can leave the int64 range. Every value lies within
// max(|min|, |max|), so the sum does too once multiplied by the number of rows. This costs a few column scans and
// lets the common case use core's own (wrapping) sum.
bool int_sum_may_overflow(const Query& query, ColKey col)
{
    const auto min = query.min(col);
    if (!min || min->is_null())
        return false; // no non-null values

    const auto max = query.max(col);
    auto magnitude = [](int64_t v) { return v == std::numeric_limits<int64_t>::min() ? std::numeric_limits<int64_t>::max() : std::abs(v); };
    const int64_t bound = std::max(magnitude(min->get_int()), magnitude(max->get_int()));
    int64_t total;
    return __builtin_mul_overflow(bound, int64_t(query.count()), &total);
}

struct ExactIntSum {
    int64_t sum = 0;
    size_t count = 0;
    bool overflow = false;
};

// Adds up an integer column over the rows of the results, stopping at the first overflow.
ExactIntSum exact_int_sum(Results& results, ColKey col)
{
    ExactIntSum result;
    TableView view = results.get_tableview();
    for (size_t i = 0; i < view.size(); i++) {
        if (!view.is_obj_valid(i))
            continue;

        const Mixed item = view.get_object(i).get_any(col);
        if (item.is_null())
            continue;

        if (__builtin_add_overflow(result.sum, item.get_int(), &result.sum)) {
            result.overflow = true;
            break;
        }

        result.count++;
    }

    return result;
}

} // anonymous namespace

extern "C" {

REALM_EXPORT void results_destroy(Results* results)
{
    delete results;
}

REALM_EXPORT void results_get_value(Results& results, size_t ndx, realm_value_t* value, NativeException::Marshallable& ex)
{
    handle_errors(ex, [&]() {
        results.get_realm()->verify_thread();

        const size_t count = results.size();
        if (ndx >= count)
            throw IndexOutOfRangeException("Get from RealmResults", ndx, count);

        if ((results.get_type() & ~PropertyType::Flags) == PropertyType::Object) {
            if (auto obj = results.get<Obj>(ndx)) {
                *value = to_capi(obj, results.get_realm());
            }
            else {
                *value = realm_value_t{};
            }
        }
        else {
            auto val = results.get_any(ndx);
            if (!val.is_null() && val.get_type() == type_TypedLink) {
                *value = to_capi(val.get<ObjLink>(), results.get_realm());
            }
            else {
                *value = to_capi(std::move(val));
            }
        }
    });
}

// The key of the object at ndx in results of objects, without creating a native Object for it: the managed row handle
// keeps the key and creates the Object (shared_realm_get_object_by_key) only when something needs it. Returns false,
// leaving *obj_key untouched, when the row no longer exists (in a snapshot).
REALM_EXPORT bool results_get_object_key(Results& results, size_t ndx, int64_t* obj_key, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() -> bool {
        results.get_realm()->verify_thread();

        const size_t size = results.size();
        if (ndx >= size)
            throw IndexOutOfRangeException("Get from RealmResults", ndx, size);

        auto obj = results.get<Obj>(ndx);
        if (!obj)
            return false;

        *obj_key = obj.get_key().value;
        return true;
    });
}

// results_get_object_key plus the row's cacheable values for the managed read cache in the same call (see
// object_get_values for property_ndxs, out, counters and the return value). A row that no longer exists (in a
// snapshot) sets *obj_key to -1 (the null key), leaves out untouched and returns 0.
REALM_EXPORT uint64_t results_get_object_values(Results& results, size_t ndx, int64_t* obj_key,
                                                const size_t* property_ndxs, size_t count, realm_value_t* out,
                                                const Allocator::VersioningCounters** counters,
                                                NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() -> uint64_t {
        results.get_realm()->verify_thread();

        const size_t size = results.size();
        if (ndx >= size)
            throw IndexOutOfRangeException("Get from RealmResults", ndx, size);

        auto obj = results.get<Obj>(ndx);
        if (!obj) {
            *obj_key = ObjKey().value;
            return 0;
        }

        *obj_key = obj.get_key().value;
        return get_cacheable_values(obj, results.get_object_schema(), property_ndxs, count, out, counters);
    });
}

REALM_EXPORT void results_clear(Results& results, SharedRealm& realm, NativeException::Marshallable& ex)
{
    handle_errors(ex, [&]() {
        if (results.get_realm() != realm) {
            throw ObjectManagedByAnotherRealmException("Can only delete results from the Realm they belong to.");
        }

        results.get_realm()->verify_in_write();

        results.clear();
    });
}

REALM_EXPORT size_t results_count(Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        results.get_realm()->verify_thread();

        return results.size();
    });
}

// Sum, Min, Max or Average of one property over the results, computed by core instead of reading every object from
// managed code. op: 0 = Sum, 1 = Min, 2 = Max, 3 = Average. Returns 0 when there is no value (no non-null value for
// Min, Max and Average), 1 when *value was set, and 2 when an integer Sum or Average overflows 64 bits. Core adds
// integers with wrap-around (its average divides that sum too), while LINQ throws an OverflowException, which the
// managed side does for code 2.
REALM_EXPORT int32_t results_get_aggregate(Results& results, size_t property_ndx, int32_t op, realm_value_t* value, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() -> int32_t {
        results.get_realm()->verify_thread();
        if (op < 0 || op > 3)
            throw std::invalid_argument("Unknown aggregate operation");

        const ColKey col = results.get_object_schema().persisted_properties[property_ndx].column_key;
        const bool int_sum_or_average = col.get_type() == col_type_Int && (op == 0 || op == 3);
        const auto& ordering = results.get_descriptor_ordering();

        // Without DISTINCT, LIMIT, SKIP or filter steps the order does not change which rows count, so core can
        // aggregate while it runs the query, without building a TableView.
        const bool use_query = !ordering.will_apply_distinct() && !ordering.will_apply_limit() &&
                               !ordering.will_apply_skip() && !ordering.will_apply_filter();
        util::Optional<Query> query;
        if (use_query)
            query = results.get_query();

        if (int_sum_or_average && (!use_query || int_sum_may_overflow(*query, col))) {
            const auto exact = exact_int_sum(results, col);
            if (exact.overflow)
                return 2;

            if (op == 3 && exact.count == 0)
                return 0;

            *value = to_capi(op == 0 ? Mixed(exact.sum) : Mixed(double(exact.sum) / double(exact.count)));
            return 1;
        }

        util::Optional<Mixed> result;
        switch (op) {
            case 0:
                result = use_query ? query->sum(col) : results.sum(col);
                break;
            case 1:
                result = use_query ? query->min(col) : results.min(col);
                break;
            case 2:
                result = use_query ? query->max(col) : results.max(col);
                break;
            case 3:
                result = use_query ? query->avg(col) : results.average(col);
                break;
        }

        if (!result || result->is_null())
            return 0;

        *value = to_capi(*result);
        return 1;
    });
}

REALM_EXPORT ManagedNotificationTokenContext* results_add_notification_callback(Results* results, void* managed_results,
    key_path_collection_type type, void* managedCallback, realm_string_t* keypaths, size_t keypaths_len, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [=]() {
        auto keypath_array = build_keypath_array(results, type, keypaths, keypaths_len);
        std::shared_ptr<Results> shallow_results;
        if (type == key_path_collection_type::SHALLOW) {
            shallow_results = make_unshared_for_shallow(results);
        }
        auto target = shallow_results ? shallow_results.get() : results;
        return subscribe_for_notifications(managed_results, [target, keypath_array](CollectionChangeCallback callback) {
            return target->add_notification_callback(callback, keypath_array);
        }, type, managedCallback, nullptr, shallow_results);
    });
}

REALM_EXPORT Query* results_get_query(Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return new Query(results.get_query());
    });
}

REALM_EXPORT DescriptorOrdering* results_get_descriptor_ordering(Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return new DescriptorOrdering(results.get_descriptor_ordering());
    });
}

REALM_EXPORT Results* results_get_filtered_results(const Results& results, uint16_t* query_buf, size_t query_len, query_argument* arguments, size_t args_count, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return get_filtered_results(results.get_realm(), results.get_table(), results.get_query(), query_buf, query_len, arguments, args_count, results.get_descriptor_ordering());
    });
}

REALM_EXPORT Results* results_append_filter(const Results& results, uint16_t* query_buf, size_t query_len, query_argument* arguments, size_t args_count, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return get_results_with_filter_step(results, query_buf, query_len, arguments, args_count);
    });
}

// These results with the SORT, DISTINCT and LIMIT steps of a query string ("TRUEPREDICATE LIMIT(5)") appended, and
// nothing ANDed into the query: results_get_filtered_results would add the parsed TRUEPREDICATE as a condition, which
// makes core evaluate it on every row and loses the no-condition paths (all keys of the table, count from the size).
REALM_EXPORT Results* results_append_ordering(const Results& results, uint16_t* query_buf, size_t query_len, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        auto table = results.get_table();
        if (!table) {
            return get_empty_results();
        }

        Utf16StringAccessor query_string(query_buf, query_len);
        query_parser::KeyPathMapping mapping;
        realm::populate_keypath_mapping(mapping, *results.get_realm());

        Query parsed_query = table->query(query_string, std::vector<Mixed>{}, mapping);
        DescriptorOrdering ordering = results.get_descriptor_ordering();
        if (auto parsed_ordering = parsed_query.get_ordering()) {
            ordering.append(*parsed_ordering);
        }

        return new Results(results.get_realm(), results.get_query(), std::move(ordering));
    });
}

// These results with the DISTINCT steps of a query string ("TRUEPREDICATE DISTINCT(Owner.Name)") appended, keeping rows
// with a null link on the way to a distinct column as rows with a null value there (LINQ DistinctBy and GroupBy).
// A DISTINCT in a query string the user writes removes those rows, as Realm documents.
REALM_EXPORT Results* results_append_distinct(const Results& results, uint16_t* query_buf, size_t query_len, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        auto table = results.get_table();
        if (!table) {
            return get_empty_results();
        }

        Utf16StringAccessor query_string(query_buf, query_len);
        query_parser::KeyPathMapping mapping;
        realm::populate_keypath_mapping(mapping, *results.get_realm());

        Query parsed_query = table->query(query_string, std::vector<Mixed>{}, mapping);
        DescriptorOrdering ordering = results.get_descriptor_ordering();
        if (auto parsed_ordering = parsed_query.get_ordering()) {
            for (size_t i = 0; i < parsed_ordering->size(); i++) {
                if (parsed_ordering->get_type(i) != DescriptorType::Distinct) {
                    throw std::invalid_argument("results_append_distinct takes DISTINCT steps only");
                }

                DistinctDescriptor distinct(*static_cast<const DistinctDescriptor*>((*parsed_ordering)[i]));
                distinct.set_keep_null_links(true);
                ordering.append_distinct(std::move(distinct));
            }
        }

        return new Results(results.get_realm(), results.get_query(), std::move(ordering));
    });
}

// These results in the opposite order: a step after their sort, distinct, limit and filter steps (LINQ Reverse).
REALM_EXPORT Results* results_append_reverse(const Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        if (!results.get_table()) {
            return get_empty_results();
        }

        DescriptorOrdering ordering = results.get_descriptor_ordering();
        ordering.append_reverse();
        return new Results(results.get_realm(), results.get_query(), std::move(ordering));
    });
}

// The results without their first `count` rows, as a step after their sort, distinct, limit, filter and reverse steps.
REALM_EXPORT Results* results_append_skip(const Results& results, size_t count, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        if (!results.get_table()) {
            return get_empty_results();
        }

        DescriptorOrdering ordering = results.get_descriptor_ordering();
        ordering.append_skip(count);
        return new Results(results.get_realm(), results.get_query(), std::move(ordering));
    });
}

REALM_EXPORT bool results_get_is_valid(const Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return results.is_valid();
    });
}

REALM_EXPORT ThreadSafeReference* results_get_thread_safe_reference(const Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return new ThreadSafeReference(results);
    });
}

REALM_EXPORT Results* results_snapshot(const Results& results, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return new Results(results.snapshot());
    });
}

REALM_EXPORT size_t results_find_value(Results& results, realm_value_t value, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        auto results_type = results.get_type();
        if (value.is_null() && !is_nullable(results_type)) {
            return (size_t)-1;
        }

        if (value.type == realm_value_type::RLM_TYPE_LINK) {
            if (results.get_realm() != value.link.object->realm()) {
                throw ObjectManagedByAnotherRealmException("Can't look up index of an object that belongs to a different Realm.");
            }
            return results.index_of(value.link.object->get_obj());
        }

        return results.index_of(from_capi(value));
    });
}

REALM_EXPORT Results* results_freeze(Results& results, const SharedRealm& realm, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return new Results(results.freeze(realm));
    });
}

REALM_EXPORT size_t results_get_description(Results& results, uint16_t* buffer, size_t buffer_len, NativeException::Marshallable& ex)
{
    return handle_errors(ex, [&]() {
        return stringdata_to_csharpstringbuffer(results.get_query().get_description(), buffer, buffer_len);
    });
}

}   // extern "C"
