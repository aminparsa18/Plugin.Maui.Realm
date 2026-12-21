////////////////////////////////////////////////////////////////////////////
//
// Copyright 2021 Realm Inc.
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

#include <realm/object-store/keypath_helpers.hpp>
#include <realm/table_ref.hpp>
#include <realm/query.hpp>

#include "marshalling.hpp"

namespace realm::binding {

inline Results* get_empty_results()
{
    Results results = {};
    results.set_update_policy(realm::Results::UpdatePolicy::Never);
    return new Results(std::move(results));
}

// Parses a query string and its arguments against `table`.
inline Query parse_query(const SharedRealm& realm, const ConstTableRef table, uint16_t* query_buf, size_t query_len,
                         query_argument* arguments, size_t args_count)
{
    Utf16StringAccessor query_string(query_buf, query_len);

    query_parser::KeyPathMapping mapping;
    realm::populate_keypath_mapping(mapping, *realm);

    std::vector<Mixed> mixed_args;
    mixed_args.reserve(args_count);
    
    std::vector<Geospatial> geo_store;
    geo_store.reserve(args_count);

    for (size_t i = 0; i < args_count; ++i) {
        switch (arguments[i].type) {
        case query_argument_type::PRIMITIVE: {
            auto primitive = arguments[i].primitive;
            if (primitive.type != realm_value_type::RLM_TYPE_LINK) {
                mixed_args.push_back(from_capi(primitive));
            }
            else {
                mixed_args.push_back(from_capi(primitive.link.object, true));
            }
        } break;
        case query_argument_type::BOX:
            geo_store.push_back(from_capi(arguments[i].box));
            mixed_args.push_back(Mixed(&geo_store.back()));
            break;
        case query_argument_type::CIRCLE:
            geo_store.push_back(from_capi(arguments[i].circle));
            mixed_args.push_back(Mixed(&geo_store.back()));
            break;
        case query_argument_type::POLYGON:
            geo_store.push_back(from_capi(arguments[i].polygon));
            mixed_args.push_back(Mixed(&geo_store.back()));
            break;
        }
    }

    return table->query(query_string, mixed_args, mapping);
}

// A filter step that runs after a limit, a distinct or a sort (Where after Take in LINQ). The descriptor is copied to
// the notifier thread, so it keeps the query as text, with its arguments written into it by Query::get_description(),
// and parses it again against the table of each execution (once per run, not per object).
class QueryTextPredicate final : public TableBoundPredicate {
public:
    explicit QueryTextPredicate(std::string text)
        : m_text(std::move(text))
    {
    }

    std::function<bool(const Obj&)> bind(const Table& table) const override
    {
        auto query = std::make_shared<Query>(table.query(m_text));
        query->init_for_eval();
        return [query](const Obj& obj) {
            return query->eval_object(obj);
        };
    }

    void collect_dependencies(const Table& table, std::vector<TableKey>& table_keys) const override
    {
        TableVersions versions;
        table.query(m_text).get_outside_versions(versions);
        for (auto& version : versions) {
            table_keys.push_back(version.first);
        }
    }

    std::string get_description() const override
    {
        return "FILTER(" + m_text + ")";
    }

private:
    std::string m_text;
};

inline Results* get_results_with_filter_step(const Results& results, uint16_t* query_buf, size_t query_len,
                                             query_argument* arguments, size_t args_count)
{
    auto table = results.get_table();
    if (!table) {
        return get_empty_results();
    }

    Query parsed_query = parse_query(results.get_realm(), table, query_buf, query_len, arguments, args_count);
    if (auto parsed_ordering = parsed_query.get_ordering(); parsed_ordering && !parsed_ordering->is_empty()) {
        throw InvalidArgument("A filter step cannot contain SORT, DISTINCT or LIMIT.");
    }

    DescriptorOrdering ordering = results.get_descriptor_ordering();
    ordering.append_filter(FilterDescriptor(std::make_shared<QueryTextPredicate>(parsed_query.get_description())));
    return new Results(results.get_realm(), results.get_query(), std::move(ordering));
}

inline Results* get_filtered_results(const SharedRealm& realm, const ConstTableRef table,
                                        Query query, uint16_t* query_buf, size_t query_len,
                                        query_argument* arguments, size_t args_count, DescriptorOrdering new_order)
{
    if (!table) {
        return get_empty_results();
    }

    Query parsed_query = parse_query(realm, table, query_buf, query_len, arguments, args_count);
    if (auto parsed_ordering = parsed_query.get_ordering()) {
        new_order.append(*parsed_ordering);
    }

    return new Results(realm, query.and_query(std::move(parsed_query)), std::move(new_order));
}
} // namespace realm::binding
