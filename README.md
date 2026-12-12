<picture>
    <source srcset="./media/logo-dark.svg" media="(prefers-color-scheme: dark)" alt="realm">
    <img src="./media/logo.svg" alt="realm">
</picture>

# Plugin.Maui.Realm

[![NuGet](https://img.shields.io/nuget/v/Plugin.Maui.Realm.svg)](https://www.nuget.org/packages/Plugin.Maui.Realm)

A local object database for .NET MAUI apps, built on [Realm Core](https://github.com/realm/realm-core).

This is a community-maintained fork of [realm-dotnet](https://github.com/realm/realm-dotnet),
which MongoDB deprecated in September 2024. It is reshaped as a **local-only,
MAUI-only** library: Atlas Device Sync, the Fody weaver, the `RealmObject` base
classes, the MongoDB.Bson dependency, and support for Xamarin, Unity, UWP and
Avalonia have been removed. It is not affiliated with or endorsed by MongoDB.

## Features

* **Objects, not tables:** define your data as `partial` C# classes; a source
  generator implements them. No ORM or mapping layer.
* **Live data:** objects and query results update automatically and implement
  `INotifyPropertyChanged` / `INotifyCollectionChanged`, so you can bind them
  directly to MAUI controls.
* **Queries:** use LINQ, or the Realm Query Language for aggregates, subqueries,
  and backlinks.
* **Relationships, embedded objects, lists, sets, dictionaries, mixed values,
  full-text search, and geospatial queries.**
* **Encryption, migrations, and change notifications.**

```csharp
public partial class Item : IRealmObject
{
    [PrimaryKey]
    public partial ObjectId Id { get; set; }
    public partial string Name { get; set; }
    public partial bool IsComplete { get; set; }

    public Item()
    {
        Id = ObjectId.GenerateNewId();
        Name = string.Empty;
    }
}

var realm = await Realm.GetInstanceAsync();
await realm.WriteAsync(() => realm.Add(new Item { Name = "Try Realm" }));
var open = realm.All<Item>().Where(i => !i.IsComplete);
```

## Platform Support

The library targets `net10.0` and requires C# 13 or later.

|Platform|Status|
| --- | --- |
|Android|`arm64-v8a`, `x86_64`|
|iOS|`arm64` device and simulator|
|Windows|Not yet: no native build. A Windows build of an app that references the package reports warning `PMREALM001`.|
|Mac Catalyst|Not supported|

See [Platform and Framework Compatibility](https://aminparsa18.github.io/Plugin.Maui.Realm/guides/compatibility.html) for details.

## Compared with sqlite-net

[sqlite-net](https://github.com/praeclarum/sqlite-net) (`sqlite-net-pcl`) is the most common local database in MAUI apps. It is a thin ORM over SQLite, so the two libraries make different trade-offs. Neither is better everywhere; this table says where each one wins.

| | Plugin.Maui.Realm | sqlite-net-pcl |
| --- | --- | --- |
| **Engine** | Realm Core (object store, MVCC, memory-mapped file) | SQLite (relational, SQL) |
| **Model classes** | `partial class X : IRealmObject`, implemented by a source generator | Plain classes with attributes, mapped by reflection |
| **Objects you get back** | Live and lazy: read from the file on access, updated when data changes | Copies: plain objects, stale until you query again |
| **UI binding** | Objects and query results implement `INotifyPropertyChanged` and `INotifyCollectionChanged` | No change notifications; you re-query or build your own |
| **Query language** | LINQ and Realm Query Language (subqueries, backlinks, aggregates) | LINQ subset and raw SQL |
| **LINQ** | `Where`, `OrderBy`, `Take`, `Sum`, `Average`, `Min`, `Max`, `DistinctBy`, `Count`. No `Skip`, `GroupBy` or `Join` yet | `Where`, `OrderBy`, `Skip`, `Take`, `ElementAt`, `First`, `Count`. No joins or aggregates in LINQ (use SQL) |
| **Joins, group by, arbitrary SQL** | No. Relations are links; there is no join or group by | Yes, through raw SQL |
| **Relationships** | Links, lists, sets, dictionaries, embedded objects, backlinks | Foreign key columns you manage yourself; no navigation properties |
| **Full-text search** | Built in | SQLite FTS5 through raw SQL, not wrapped by the library |
| **Geospatial queries** | Built in | Not wrapped (SQLite has R*Tree) |
| **Encryption** | Built in (AES-256; Mbed TLS on Android) | Separate package `sqlite-net-sqlcipher`, which uses SQLCipher instead of plain SQLite |
| **Schema changes** | Schema version and migration callback | `CreateTable` adds missing columns; anything else is manual SQL |
| **Threads** | Objects are thread-confined; use `ThreadSafeReference` or `Freeze()` to pass data between threads | One connection per thread, or `SQLiteAsyncConnection` |
| **Async API** | `GetInstanceAsync`, `WriteAsync`, `RefreshAsync` | `SQLiteAsyncConnection` |
| **Trimming / NativeAOT** | `IsTrimmable` and `IsAotCompatible`, no IL warnings; verified on Android only | Reflection-based mapping; check your own trim settings |
| **File format** | Realm's own format, readable with Realm tools only | SQLite: readable by any SQLite tool on any platform |
| **Native library, Android arm64** | `librealm-wrappers.so`: 3.9 MB on disk, 1.4 MB compressed in the APK | `libe_sqlite3.so`: 1.8 MB on disk, 0.9 MB compressed in the APK |
| **Native library, iOS arm64** | `realm-wrappers.framework`: 5.2 MB binary, shipped with the app | None: uses the system SQLite |
| **Platforms** | Android, iOS. **No Windows or Mac Catalyst yet** | Android, iOS, Windows, Mac Catalyst and others |
| **Project state** | First release is 0.1.0, community fork of a library MongoDB deprecated in 2024 | Mature, but the latest stable release is 1.9.172 (March 2024). Newer work ships only as prereleases (1.11.285, July 2026) |
| **Known vulnerabilities** | None published. Realm Core has no SQLite code, and its native dependencies are vendored (Mbed TLS) | The stable `sqlite-net-pcl` 1.9.172 pulls in `SQLitePCLRaw.bundle_green` 2.1.x, whose SQLite is older than 3.50.2 and affected by [CVE-2025-6965](https://github.com/advisories/GHSA-2m69-gcr7-jv3q) (CVSS 9.8, memory corruption). NuGet reports it as `NU1903` on `SQLitePCLRaw.lib.e_sqlite3.android` and `.ios` 2.1.11 and below, and those packages have no patched release. The 1.11 prereleases use `SourceGear.sqlite3` 3.53.3 instead |

### Speed

Measured on an iPhone 14 Plus, Release build, 10,000 rows, mean per operation. Both sides flush every commit to flash (`F_FULLFSYNC`). Lower is better; the faster side is in bold.

| Operation | Plugin.Maui.Realm | sqlite-net-pcl |
| --- | --- | --- |
| Insert 10,000 rows in one transaction | 72 ms | **28 ms** |
| Insert one row and commit | 2.9 ms | **1.3 ms** |
| Find by primary key | **5.3 µs** | 34 µs |
| Count rows matching a filter | **30 µs** | 704 µs |
| Filter, order, `ToList` | **4.7 ms** | 4.9 ms |
| Load all rows (not reading columns) | **15.6 ms** | 27.7 ms |
| Load all rows and read every column | 34.5 ms | **31.1 ms** |
| Change one field of one row | 3.4 ms | **1.2 ms** |
| `Average` over 1,000 rows | 1.15 ms | **0.05 ms** |
| First use in a fresh process (open and first queries) | 34 ms | **16 ms** |

Realm is faster at lookups and counts and lazy loading; SQLite is faster at writes, aggregates and starting up. Realm's `Sum`, `Average`, `Min` and `Max` run in managed code over every matching row, while SQLite computes them inside the engine, so that gap is real and grows with the row count.

These are iOS numbers only; nothing has been measured on Android yet. Realm objects are live and sqlite-net-pcl returns copies, so some rows are not like-for-like. The [full results and method](Tests/Benchmarks/results/2026-12-12-iphone14plus/README.md) list every caveat.

**Choose Plugin.Maui.Realm** if you bind lists to MAUI controls and want them to update on their own, your data is a graph of objects, or you want encryption and full-text search without extra packages.
**Choose sqlite-net** if you need Windows today, need joins, group by or hand-written SQL, want a file other tools can open, or have a large existing SQLite database.

## Getting Started

Install the package in your MAUI app project, and in every project that declares Realm models:

```bash
dotnet add package Plugin.Maui.Realm
```

The package includes the source generator and the native library for each supported platform.
The API lives in the `Realms` namespace, as in the original SDK:

```csharp
using Realms;
```

Then follow the [Quick Start](https://aminparsa18.github.io/Plugin.Maui.Realm/guides/quick-start.html). Coming from the original `Realm` package?
Read [Migrating from the Realm package](https://aminparsa18.github.io/Plugin.Maui.Realm/guides/migrating-from-realm.html) first. Do not install both
packages in the same project.

## Documentation

Full documentation: **[https://aminparsa18.github.io/Plugin.Maui.Realm/](https://aminparsa18.github.io/Plugin.Maui.Realm/)**

- [User guides](https://aminparsa18.github.io/Plugin.Maui.Realm/guides/README.html)
- [API reference](https://aminparsa18.github.io/Plugin.Maui.Realm/api/)
- [Changelog](https://aminparsa18.github.io/Plugin.Maui.Realm/CHANGELOG.html)

To build the site yourself, see [Docs/Readme.md](Docs/Readme.md).

## Building from Source

Prerequisites:

* .NET 10 SDK or later with the MAUI workload (the test and example apps target .NET 11).
* For Android: the Android NDK.
* For iOS: Xcode and CMake.

Steps:

1. Clone with submodules: `git clone --recurse-submodules https://github.com/aminparsa18/Plugin.Maui.Realm.git`.
1. Build the Android native libraries as described in [`wrappers/README.md`](wrappers/README.md):
   `./wrappers/build-android.sh --ARCH=arm64-v8a --configuration=Release` and
   `./wrappers/build-android.sh --ARCH=x86_64 --configuration=Release`.
1. Build the library: `dotnet build Realm/Realm/Realm.csproj`.

### Running the Tests

- Source generator tests run without native code:
  `dotnet test --project Tests/SourceGenerators/Realm.SourceGenerator.Tests`.
- The main test suite (`Tests/Realm.Tests`) needs the native library, so it runs on a
  device through the `Tests/Tests.Maui` app. On Android:

  ```bash
  dotnet build Tests/Tests.Maui/Tests.Maui.csproj -f net11.0-android -c Release -t:Install
  adb shell am instrument -w io.realm.mauitests/.TestRunner
  ```

  Results are printed when the run ends; per-test output goes to logcat under the `DOTNET` tag.

## Examples

* [QuickJournal](examples/QuickJournal): a small journaling MAUI app that uses Realm with MVVM and data binding.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

This fork, Realm .NET, and [Realm Core](https://github.com/realm/realm-core) are published
under the [Apache License 2.0](LICENSE). Realm is a trademark of MongoDB, Inc.
