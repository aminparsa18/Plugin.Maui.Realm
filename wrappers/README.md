# About Wrappers

Wrappers contains all our native code and its interfaces to C#.

It has a reference to the [Realm Core](https://github.com/realm/realm-core) repository as a **git submodule**.

Wrappers also contains a small amount of C++ code which provides the mapping from C# to the Core logic.

## Realm Core fork and local patches

`realm/realm-core` is no longer maintained, so the submodule points at the fork [aminparsa18/realm-core](https://github.com/aminparsa18/realm-core). Patches live on its `maui` branch, as a short series of commits on top of the upstream release `v20.1.2` (`3aba889b`). Keep each patch small and focused, and never change the file format or the transaction logic without a confirmed bug and a passing core test suite.

Patches applied on top of `v20.1.2`:

| Patch | Why |
|---|---|
| Replace OpenSSL with a vendored, minimal Mbed TLS (AES only) for encryption on Android and Linux | OpenSSL was about 3.3 MB of the 7.9 MB library, and the prebuilt copy was frozen with no security updates. See below. |
| Add `FieldValues::reserve` | Creating an object with all its values in one call (`shared_realm_create_object_with_values`) grew the vector once per value. |
| Size a new big blob for its value (`ArrayBlob::create(size_t)`) | Each string over 63 bytes was created at 128 bytes and reallocated to 256 right away: two allocations, a copy and a free per string. The stored bytes are the same. |
| Append a backlink to a single-leaf list directly (`ArrayBacklink::add`) | Every new link built and freed a heap-allocated `BPlusTree<int64_t>` accessor to insert one value; on the host that was about 70% of the backlink cost. Lists with fewer than `REALM_MAX_BPNODE_SIZE` entries in one leaf now take an `Array` on the stack and do the same insert. Other shapes keep the B+tree path. |
| Group `Allocator`'s three versioning counters into one public `VersioningCounters` struct (`get_versioning_counters()`) | The managed read cache (`ObjectReadCache`) checks a table's content, storage and instance counters on every property get, through one pointer and without a native call. Layout is pinned by `static_assert`s; the counters and when they move are unchanged. |
| Ask the system to read the file ahead when it is opened (`util::File::prefetch`, called from `SlabAlloc::attach_file` for files up to 32 MB): `F_RDADVISE` on Apple platforms, `posix_fadvise(POSIX_FADV_WILLNEED)` on Android and Linux, nothing on Windows | On iOS the file is usually no longer in the system's cache when an app starts, so the first query faulted its pages in one by one from storage while the thread waited. On an iPhone 14 Plus with a 2 MB file that was about 100 page faults and 6 ms of waiting in the first query and read; open, first lookup, first query and read went from about 27 to 18 ms. The hint returns immediately and errors are ignored. Larger files are not prefetched, so opening one does not read data that may never be used. |
| Resize an interprocess mutex file only when it is empty (`InterprocessMutex::set_shared_part`, with `REALM_ROBUST_MUTEX_EMULATION` on Apple platforms and Android) | Every open `ftruncate`d each of the three `.mx` files to 1 byte, a metadata write, although only a new file needs it (exFAT gives a file an id once it is not empty) and nothing truncates them again. An `fstat` decides now. On an iPhone 14 Plus the three files went from 0.220 to 0.195 ms per open. |
| Let a `FilterDescriptor` hold a `TableBoundPredicate`, built for the table each execution runs on, which also reports its dependencies and its description; add `Query::init_for_eval()` (public access to `init()`, which `eval_object` needs first) | LINQ `Where` after `Take` or `DistinctBy` needs a filter step after the limit, and core's query filters before every descriptor. A `FilterDescriptor` with a captured `std::function` is copied to the notifier thread and run against another transaction, so it cannot hold a `Query`. The wrapper's `QueryTextPredicate` keeps the query as text and parses it once per execution; `collect_dependencies` lists the tables reached through links so views are run again when they change. Existing `FilterDescriptor` users are unchanged. |
| Add a `ReverseDescriptor` (`DescriptorType::Reverse`, `DescriptorOrdering::append_reverse`), counted by `will_apply_sort()` | LINQ `Reverse` must reverse the results exactly as they come, including ties and the table or list order when nothing sorts; flipping the sort directions kept ties in order and could not reverse an unsorted query. `will_apply_sort()` is core's "the rows are reordered" check (the notifier's table-order flag, `find_first`, `index_of`), so a reverse step counts there. |
| Stop counting at the limit in `Query::do_count` for a query over a list (`m_view`) | The view branch counted every match and ignored the limit, so `Results::size()` of a list query with a `LIMIT` step (LINQ `list.AsRealmQueryable().Take(2)`) reported the list's size while the rows held only the limit, and reading the last indices returned no object. The table branch already stopped at the limit. |

### Native library size (Android)

The library is as small as practical because the project targets MAUI apps, where every MB ships in the APK. Measured on `arm64-v8a` Release, stripped, as shipped:

| Build | Size | Dynamic exports |
|---|---|---|
| Upstream-style build (OpenSSL, default linking) | 10,374,848 bytes | 8,916 |
| + `--exclude-libs,ALL`, `--icf=all` | 7,932,752 bytes | 194 |
| + Mbed TLS instead of OpenSSL | 3,889,632 bytes | 194 |
| Later fork exports (LINQ steps, value reads), same flags | 3,980,048 bytes | 208 |
| + `--pack-dyn-relocs=android` | 3,585,568 bytes | 208 |
| + ThinLTO (`-flto=thin`, still `-Oz`) | 3,153,360 bytes | 206 |
| + no C++ demangler (`src/android_size_stubs.cpp`) | 3,019,632 bytes | 206 |

Where the savings come from:

- **Linker flags** (`wrappers/CMakeLists.txt`). The prebuilt OpenSSL is built with default symbol visibility, so linking it exported about 8,700 extra symbols. Exported symbols are roots for `--gc-sections`, so none of the unused OpenSSL code could be dropped. `--exclude-libs,ALL` keeps only the wrapper's own `REALM_EXPORT` functions exported, and `--icf=all` folds identical functions.
- **Mbed TLS instead of OpenSSL** (core patch). Core only needs AES-256-CBC for encrypted files. SHA-1, SHA-256 and HMAC use the bundled implementations in `realm-core/src/external/sha-1` and `sha-2`, as they already do on Windows. OpenSSL 3 could not be pruned further because its provider tables reference every algorithm it was built with (SM2/SM3, DES, SEED, Blake2, EC curves).
- **Packed relocations** (`wrappers/CMakeLists.txt`). The library has about 19,100 relative relocations, 24 bytes each as plain `RELA`. Android's APS2 format packs them: `.rela.dyn` went from 458,928 to 64,439 bytes. Deflated, as in an APK that compresses native libraries, the gain is smaller (1,409,515 to 1,365,575 bytes), but .NET for Android stores them uncompressed by default and the device keeps the whole file. The loader reads APS2 from API 23 (Android 6.0), which is the library's Android minimum; `build/Plugin.Maui.Realm.targets` warns with `PMREALM002` when an app's `SupportedOSPlatformVersion` is lower. RELR (API 28) would be smaller still.
- **ThinLTO** (`wrappers/CMakeLists.txt`, Release only). Whole-program optimization across core and the wrapper, still at `-Oz`: `.text` went from 2,235,644 to 1,882,656 bytes and `.gcc_except_table` from 153,456 to 104,668. Deflated, the library is about the same size (1,365,575 to 1,370,114 bytes), so the gain is on the device and in APKs that store native libraries uncompressed. LTO used to make the library larger only because it was paired with `-O2`. The two exports that disappeared are libc++ `stringstream` destructors, not `REALM_EXPORT` functions.
- **No C++ demangler** (`src/android_size_stubs.cpp`). libc++abi's `__cxa_demangle` is about 111 KB of code, used only for diagnostics: the default terminate handler logs the type of an uncaught exception, and core's `util::demangle` names the type in "Caught std::exception of type X" errors. The wrapper defines `__cxa_demangle` as "not a mangled name", so the archive member is never linked and both print the mangled name (`St12out_of_range`). With its unwind tables that saves 133,728 bytes (43 KB deflated).

Only the `arm64-v8a` library has been run on a device. `x86_64` packs the same way: 4,231,240 to 3,843,848 bytes; it has not been rebuilt with ThinLTO locally.

Looked at and left alone (arm64, at 3,019,632 bytes; don't retry without a new idea):

| Candidate | Size | Why it stays |
|---|---|---|
| Unwind tables (`.eh_frame`, `.eh_frame_hdr`, `.gcc_except_table`) | 742,580 bytes | Core uses C++ exceptions. `-fno-unwind-tables -fno-asynchronous-unwind-tables` changed nothing (3,020,024 bytes): AArch64 clang emits the tables anyway, and ThinLTO's codegen does too. |
| Intel decimal library (`IntelRDFPMathLib20U2`) | about 169 KB | Backs real features: `add` and `div` for `Sum`/`Average`, comparisons in queries, `to_bid64`/`to_bid32` for compact decimal columns, string conversion for query literals. No large unused block; trimming would be a core patch to decimal semantics for perhaps 20 to 30 KB. |
| libc++ locale and iostream facets (`money_get`, `time_get`, ...) | about 136 KB | `std::locale::__imp` installs every facet once any stream is used, and core uses `std::ostringstream` throughout. Removing them means removing streams from core. |
| S2 geometry | about 43 KB | Geospatial queries (`GeoWithin` with box, circle and polygon) are public API. |

### Encryption (Mbed TLS)

Encrypted Realm files use AES-256-CBC without padding, one 4 KB page at a time, plus an HMAC per page. Apple platforms use CommonCrypto and Windows uses BCrypt. Android and Linux use the vendored Mbed TLS in `realm-core/src/external/mbedtls`:

- Version `v3.6.8` (LTS branch), `Apache-2.0` (`LICENSE` is included). Only five source files are built: `aes.c`, `aesce.c`, `aesni.c`, `constant_time.c` and `platform_util.c`, with the minimal configuration in `include/realm_mbedtls_config.h`.
- Hardware AES is used automatically where available (ARMv8 Crypto Extensions, AES-NI), with a table-based fallback otherwise.
- To update: copy the same files and the `include/` folder from a newer 3.6.x tag, keep `realm_mbedtls_config.h`, rebuild, and run the encryption tests. Watch the [Mbed TLS security advisories](https://github.com/Mbed-TLS/mbedtls/security/advisories) for issues in AES.
- The file format is unchanged. `Tests/Realm.Tests/Database/EncryptionCompatibilityTests.cs` opens a database written by the OpenSSL-based build (`EmbeddedResources/encrypted-openssl-build.realm`), reads it, writes to it, and checks that a wrong key is rejected.

## Downloading Realm Core

### Cloning

If you cloned your `realm-dotnet` repository, you can use a git command to get the submodule:

1. Open a terminal window in the `realm-dotnet` source directory
1. Enter the command `git submodule update --init --recursive`


### Direct Download

If you downloaded a zip of the source, you need to go back to github to identify which version of Core is required. There is no git information in the zip file which specifies this.

1. Look in the github repo [wrappers](https://github.com/aminparsa18/Plugin.Maui.Realm/tree/main/wrappers) and you will see the link to the submodule, eg: `realm-core @ 802aa43`.
1. Click the link to take you to the tree in Core
1. Download a zip using the GitHub download button in that tree, eg `realm-core-fb2ed6aa0073be4cb0cd059cae407744ee883b77.zip`
1. Unpack its contents into `wrappers/src/realm-core`

## Building iOS, tvOS, and macCatalyst wrappers on macOS

Building for iOS required cmake and zlib installed. In case you do not have them installed, you can do it with `brew install cmake zlib`.

You can use `build-apple-platform.ps1` to build for iOS, tvOS, and macCatalyst, specifying one or more of the available platforms, `Device`, `Simulator` or `Catalayst`, and either `Debug` or `Release` configuration.

## Building Android wrappers

Building for Android uses CMake with a toolchain file. You can either configure CMake with an Android toolchain file manually, or build with `build-android.sh`. By default it will build for armeabi-v7a, arm64-v8a, x86, and x86_64. You can specify a single ABI to build by passing `--arch=$ABI`. You can also choose a build configuration by passing `--configuration=$CONFIG`. The script also accepts CMake arguments like `-GNinja`.

You need to have the Android NDK installed, version r10e, and set an environment variable called `ANDROID_NDK_HOME` pointing to its location.

### Native crash symbols

`install/strip` strips the libraries in `wrappers/build/Android`, so native stack frames show only addresses. For Release builds `build-android.sh` also copies the unstripped library (same Build ID) to `wrappers/symbols/Android/Release-<abi>/librealm-wrappers.so`. This folder is git-ignored and deliberately outside `wrappers/build`, so it never ends up in the NuGet package or the app.

CI uploads it as the separate `wrappers-android-symbols` artifact (90 days on branch builds), and the wrappers cache restores it too. Download it for every build you publish; a rebuild produces a different Build ID. To symbolicate a crash log (the `(BuildId: ...)` in each frame must match the library):

    ndk-stack -sym wrappers/symbols/Android/Release-arm64-v8a -dump crash.log

### Building in Docker

If you don't have NDK setup or don't want to set up paths, you can build the wrappers in docker. You can use the [CircleCI android docker image](https://hub.docker.com/r/cimg/android) and build in it:

```ps1
docker pull cimg/android:2023.05.1-ndk
docker run --rm -it -v ${pwd}:/source cimg/android:2023.05.1-ndk /bin/bash
/source/build-android.sh -DCMAKE_TOOLCHAIN_FILE=$ANDROID_NDK_HOME/build/cmake/android.toolchain.cmake
```

## Building Windows wrappers

You need Visual Studio 2017 (or later) with the `C++ Universal Windows Platform tools` and `Visual C++ tools for CMake` components as well as a version of the Windows SDK installed.

Valid Windows platforms (architectures) are `Win32`, `x64`, `ARM` and `ARM64`. You can specify all or a subset to save time when building.

* To build for regular Windows run `.\build.ps1 Windows -Configuration Debug/Release -Platforms Win32, x64`

* To build for Windows Universal run `.\build.ps1 WindowsStore -Configuration Debug/Release -Platforms Win32, x64, ARM`

You can find the CMake-generated Visual Studio project files in `cmake\$Target\$Configuration-$Platform` and use them for debugging.

## Building macOS wrappers

You need Xcode 13 (or later) installed.

* To build a universal (x64 and Arm64) binary, run `./build-macos.sh -c=Debug/Release`.

## Building Linux wrappers

`build-linux.sh` automates configuring and building wrappers with CMake. It accepts CMake arguments like `-GNinja`.

  1. For Linux x64 builds you can just build and run `centos.Dockerfile` if you don't have access to a Linux environment:
     * `docker build . -f centos.Dockerfile -t realm-dotnet/wrappers`
     * `docker run --rm -v $(pwd):/source realm-dotnet/wrappers`
  1. For Linux Arm/Arm64 builds you can build and run `debian-multiarch-arm.Dockerfile`:
     * `docker build . -f debian-multiarch-arm.Dockerfile -t realm-dotnet/wrappers-arm`
     * `docker run --rm -v $(pwd):/source realm-dotnet/wrappers-arm -a=arm64/arm`

## General Notes

All builds steps download the required realm components (core and sync) automatically.

**Note** if you have changed the wrappers source and added, deleted or renamed files, you need to update `src/CMakeLists.txt` for builds to work.
