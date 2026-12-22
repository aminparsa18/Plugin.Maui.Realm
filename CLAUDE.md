# CLAUDE.md

## What this repo is

A personal fork of `realm-dotnet` (upstream is no longer maintained), reshaped into a **MAUI-only** local database library and published to NuGet as **`Plugin.Maui.Realm`** (same naming as the user's other MAUI plugins). The only target that matters is .NET MAUI on Android and iOS: the library is mobile-only, Windows is out of scope (decided 2026-12-21). If something does not serve MAUI, it is a candidate for removal.

Naming: the NuGet `PackageId` is `Plugin.Maui.Realm`; the namespace stays `Realms` and the assembly stays `Realm` on purpose (source compatibility for people coming from the `Realm` package, and a `Plugin.Maui.Realm` namespace would sit next to the `Realms.Realm` class). Folders (`Realm/Realm`, ...) and project names are unchanged.

Remote: `origin` is `aminparsa18/Plugin.Maui.Realm` (renamed from `realm-dotnet` on 2026-12-12), branch `main`. Docs are published at https://aminparsa18.github.io/Plugin.Maui.Realm/ by `.github/workflows/docs.yml` (Pages source: GitHub Actions).

## Direction and decisions already made

- **Tree-shake aggressively.** Removed so far: Unity, UWP/Windows Store, Xamarin, Avalonia, tvOS, netstandard/net6/net8 targets, the legacy IL weaver (`Realm.Fody`, `Realm.Weaver`, `Tests/Weaver`), and the `RealmObject` / `EmbeddedObject` base classes. Model classes use the source generator style only: `partial class X : IRealmObject` / `IEmbeddedObject`.
- **Target frameworks:** everything is `net10.0` (decided 2026-12-21): `Realm`, `Realm.Tests`, `Tests.Maui` (`net10.0-android;net10.0-ios`), `QuickJournal`, `Benchmarks.Maui` and the generator tests. Apps on .NET 10 and 11 can both use the library. Xcode 26 builds `net10.0-ios`, so nothing needs Xcode 27. The root `global.json` pins the SDK 10.0.1xx band (`rollForward: latestPatch`) and CI installs `10.0.1xx`. A fresh `workload install` resolves the newest iOS pack (27.x), which demands Xcode 27 and fails on the `macos-26` runner (Xcode 26.6 at most), so the iOS CI job installs the workload with `.github/workload-rollback-ios.json`, which pins the iOS manifest to 26.5.10318 like the dev machine (to bump it, take the versions from `dotnet workload list` locally); the MAUI packages are 10.0.x. `Realm.SourceGenerator` must stay `netstandard2.0` (Roslyn requirement). Move to net11 only when there is a reason to.
- **Mac Catalyst is dropped** from the MAUI projects for now.
- **Central package management:** all versions live in `Directory.Packages.props`. Project files use `<PackageReference Include="X" />` with no version. Per-project exceptions use `VersionOverride` (the source generator tests pin NUnit 3.14.0 because the Roslyn testing library breaks on NUnit 5).
- **Analyzers: built-in .NET analyzers only, no StyleCop.** `Directory.Build.props` sets `AnalysisLevel=latest-recommended` and `EnforceCodeStyleInBuild=true`; all rule configuration lives in `.editorconfig` (no `.ruleset` files). Public API must have XML docs (CS1591 is on for `Realm`); members that are public only for generated code use `#pragma warning disable CS1591` with a reason. Test projects suppress CS1591 via `NoWarn`.
- **No MongoDB.Bson dependency.** `ObjectId` is the library's own `Realms.ObjectId` (BSON-compatible 12-byte layout). Decimal properties are `decimal` only; `Helpers/Decimal128Bits.cs` converts to/from the IEEE 754 decimal128 bits Realm Core stores. There is no BSON serialization of Realm objects; System.Text.Json is the supported path.
- **Native core is forked and will be patched.** `wrappers/realm-core` points at `aminparsa18/realm-core`, branch `maui`, on top of upstream `v20.1.2` (`3aba889b`). Changing core is allowed and expected when it serves MAUI (smaller binary, missing query features, platform fixes). Keep each patch small, put it on the `maui` branch and push it to the fork, then commit the new submodule pointer here. Never change the file format or transaction logic without a confirmed bug and a passing test run. Applied so far: OpenSSL replaced by vendored Mbed TLS (AES only) for encryption on Android and Linux. Details and size numbers are in `wrappers/README.md`. Android arm64 went from 10.4 MB to 3.9 MB. The linker flags that cut the size further live in the wrapper build (`wrappers/CMakeLists.txt`), not in core.
- Prefer deleting dead code over keeping it "just in case". Everything is in git.

## Layout

- `Realm/Realm`: the library (managed C# over a native C++ core via P/Invoke).
- `Realm/Realm.SourceGenerator`: generates the model implementation (`*_generated.cs`).
- `Tests/Realm.Tests`: main xUnit v3 suite (needs native wrappers; run it on a device through `Tests.Maui`, see below).
- `Tests/SourceGenerators/*`: generator tests (runnable without native code).
- `Tests/Tests.Maui`, `Tests/Benchmarks/Benchmarks.Maui`, `examples/QuickJournal`: MAUI apps.
- `Tests/Benchmarks/PerformanceTests`: BenchmarkDotNet classes shared with `Benchmarks.Maui`.
- `Realm.Native.InSolution.props`: shared native-library wiring for the MAUI heads.
- `wrappers/`: native wrapper sources and build scripts. `wrappers/realm-core` is an initialized submodule. Built Android wrappers live in `wrappers/build/Android/Release-arm64-v8a/` and `wrappers/build/Android/Release-x86_64/` (Release only).

## Environment limits (do not "fix" these by guessing)

- Native wrappers exist for **Android arm64 and x86_64 Release only**. `Realm.Native.InSolution.props` picks them up by `$(Configuration)`, so Android builds that need native code must use `-c Release`; a Debug build packages no `.so` and fails at the first native call. The iOS arm64 **device** wrapper (Release) is built in `wrappers/build/iphoneos/Release/`, plus whatever simulator build exists. No Windows wrapper is built.
- The native interop surface is upstream 20.1.0's (`a4133ff5`) plus additions by this fork, so the official Realm 20.1.0 `librealm-wrappers` is **no longer** a drop-in fallback: it lacks the added exports and the first call to one fails. Added so far: `results_get_aggregate` (native `Sum`/`Min`/`Max`/`Average`), `shared_realm_create_object_with_values` (`Realm.Add` creates an object with its primitive values in one call), `object_get_values` (fills the per-thread read cache, `ObjectReadCache`: all cacheable properties of a row in one call, plus a pointer to the table's versioning counters), `results_get_object_values` (the same for a row of results, plus the row's key, used by the enumerator and the results indexer once rows are being read), `results_get_object_key` (a row's key without creating a native `Object`: rows of results get a keys-only `ObjectHandle`), `shared_realm_get_value_by_key` and `shared_realm_get_values_by_key` (reads of such a row) `shared_realm_get_object_by_key` (creates its `Object` when a call other than a read first needs it) `results_append_filter` (a filter step after the results' sort, distinct and limit steps, for LINQ `Where` after `Take`/`DistinctBy`) `results_append_reverse` (a reverse step, for LINQ `Reverse`) `results_append_ordering` (SORT/DISTINCT/LIMIT steps without ANDing the parsed `TRUEPREDICATE` into the query, which would add a per-row condition), `results_append_skip` (a skip step, for LINQ `Skip`) `results_append_distinct` (DISTINCT steps that keep rows with a null link on the key path under a null key, for LINQ `DistinctBy` and `GroupBy`) and `sort_descriptor_selects_rows` (whether results carry a LIMIT, SKIP or DISTINCT step, so LINQ over `Filter` results adds its `Where` as a filter step). Changed: links native hands to managed (`realm_link_t` from `to_capi(Obj)`: list, set and dictionary elements, link properties, mixed) carry the row's key instead of a new `Object`, and `shared_realm_get_object_for_primary_key` returns a key, so `Realm.Find` and every such link also get keys-only handles; links managed passes to native still carry the `Object` pointer. Keep additions small and only where the managed side cannot do the job; core internals can change without touching the interop surface.
- This is an Intel Mac with Xcode 26.6. Mac Catalyst and Windows workloads are not installed.
- Only SDKs 9, 10 and 11 are installed. `net8.0` runtimes are absent.
- Validate MAUI projects with `dotnet build <proj> -f net10.0-android` (single TFM). Do not pass `-p:TargetFrameworks=...`: it leaks into referenced projects and breaks restore.

## Running the tests on an Android device

A Samsung S23 Ultra (arm64) is usually connected over USB. `adb` is at `/usr/local/share/android-commandlinetools/platform-tools/adb`.

1. Build and install (background): `dotnet build Tests/Tests.Maui/Tests.Maui.csproj -f net10.0-android -c Release -t:Install`
2. Run headless through the instrumentation (background): `adb shell am instrument -w io.realm.mauitests/.TestRunner`. It prints the xUnit summary and `exit code: N` when the run ends.
3. Filter with xUnit v3 runner arguments: `adb shell am instrument -w -e args "'-class Realms.Tests.Database.AccessTests'" io.realm.mauitests/.TestRunner` (repeat `-class`, or use `-method`).
4. Per-test output (`[FAIL]` lines, assertion messages, stack traces) goes to logcat under the `DOTNET` tag. Capture it to a file during long runs: `adb logcat -c` before the run, then `adb logcat -v brief DOTNET:I AndroidRuntime:E libc:F DEBUG:F '*:S' > run.log`.

The full suite is about 5,160 tests and takes about 3 minutes on the device, plus the build.

## Running the tests on an iOS device

`Tests.Maui` targets `net10.0-ios`, built with Xcode 26.6. CI builds the simulator app on a `macos-26` runner with Xcode 26.6 (`main.yml`/`pr.yml`). Last verified: full suite passed on a physical iPhone 14 Plus (iOS 26.7.1, `net10.0-ios`, 5459 tests, 0 failed, 11 skipped, on 2026-12-21 with the LINQ skip, null-link distinct, filter, reverse and list-count patches, `Filter` after Take/Skip/DistinctBy plus LINQ over such `Filter` results, and the in-memory operator provider after `Select`/`GroupBy`/`DefaultIfEmpty`), which also confirms the native-library resolver fix for [realm-dotnet#3711](https://github.com/realm/realm-dotnet/issues/3711) (`DllImportSearchPath.ApplicationDirectory` in `NativeCommon.Initialize`).

1. **Device wrapper** (background; compiles core from source, long on Intel). There is no `pwsh`, so run the steps of `wrappers/build-apple-platform.ps1 -Configuration Release -Targets Device` by hand: `cmake -S wrappers -B wrappers/cmake/apple-device -DCMAKE_BUILD_TYPE=Release -GXcode -DCMAKE_CXX_FLAGS='-include cstdlib' -DCMAKE_XCODE_ATTRIBUTE_DYLIB_INSTALL_NAME_BASE='@rpath' -DCMAKE_TOOLCHAIN_FILE=wrappers/realm-core/tools/cmake/xcode.toolchain.cmake -DCMAKE_LIBRARY_OUTPUT_DIRECTORY='<abs>/wrappers/build/$(PLATFORM_NAME)/$<CONFIG>' -DCMAKE_INTERPROCEDURAL_OPTIMIZATION=FALSE`, then `xcodebuild -project wrappers/cmake/apple-device/RealmDotnet.xcodeproj -scheme realm-wrappers -configuration Release -destination 'generic/platform=iOS'`. Output: `wrappers/build/iphoneos/Release/realm-wrappers.framework` (arm64, about 5 MB). `Realm.Native.InSolution.props` links it when `RuntimeIdentifier` is `ios-arm64`.
2. **Signing.** The team ID is the certificate's `OU` (`QGCZ2RQFPX` for the picator.technical account), **not** the id in parentheses in the identity name. Xcode must have that account signed in and the phone trusted with Developer Mode on. Create the profile once with a stub Xcode project for bundle id `io.realm.mauitests` and `xcodebuild ... -allowProvisioningUpdates` (generate it with cmake `-GXcode -DCMAKE_SYSTEM_NAME=iOS`, set `XCODE_ATTRIBUTE_DEVELOPMENT_TEAM`). It is stored as "iOS Team Provisioning Profile: io.realm.mauitests" in `~/Library/Developer/Xcode/UserData/Provisioning Profiles`. On the phone, trust the developer under Settings > General > VPN & Device Management. The profile lasts about 7 days: when a launch fails with "invalid code signature ... not been explicitly trusted", check `ExpirationDate` (`security cms -D -i <app>/embedded.mobileprovision`), renew it with the stub project (`-destination 'generic/platform=iOS'` works), rebuild the app, and trust the developer on the phone again.
3. **Build the app with the .NET 10 SDK** (the root `global.json` pins it; the 26.5 iOS pack recommends Xcode 26.6): `dotnet build Tests/Tests.Maui/Tests.Maui.csproj -f net10.0-ios -r ios-arm64 -c Release -p:CodesignKey="Apple Development: <name> (<cert id>)" -p:CodesignProvision="iOS Team Provisioning Profile: io.realm.mauitests"` (background). The app is `Tests/Tests.Maui/bin/Release/net10.0-ios/ios-arm64/Tests.Maui.app`.
4. **Install and run** (`devicectl` ids come from `xcrun devicectl list devices`): `xcrun devicectl device install app --device <id> <Tests.Maui.app>`, then in the background `xcrun devicectl device process launch --device <id> --console --terminate-existing io.realm.mauitests --headless > run.log 2>&1`. Keep the phone unlocked and awake. To filter, put `--` after the bundle id, then the arguments: `... io.realm.mauitests -- --headless -class Realms.Tests.Database.AccessTests` (without `--`, devicectl reads `-class` as its own option; the app ignores the `--`). The log ends with `=== TEST EXECUTION SUMMARY ===` and `exit code: N`; the full suite takes about 6 minutes.

Gotchas: headless runs deliberately skip on-screen updates (the on-screen counters stay at 0), because per-test UI updates backed up the main thread and iOS's watchdog killed the app (`0x8BADF00D`) around 3,800 tests. Crash reports: `xcrun devicectl device info files --device <id> --domain-type systemCrashLogs`, then `device copy from`. When watching the log, do not grep for `rror`: parameter names like `expectedErrorFragment` match it. `GetInstance_RepeatedOpenWriteDispose_DoesNotCrash` takes about a minute; a quiet log is not a hang.

## Releasing to NuGet

`.github/workflows/publish.yml` builds the native wrappers (`wrappers.yml`: Android arm64 + x86_64, iOS device + simulator), packs `Realm/Realm/Realm.csproj`, checks the package contents, and pushes to nuget.org with Trusted Publishing (OIDC, environment `release`, secret `NUGET_USER`), the same setup as the other `Plugin.Maui.*` repos. The nuget.org policy needs: owner `aminparsa18`, repository `Plugin.Maui.Realm`, workflow `publish.yml`, environment `release`.

To release: bump `<VersionPrefix>` in `Realm/AssemblyInfo.props`, rename `[Unreleased]` in `CHANGELOG.md` to the version and date, merge to `main`, then publish a GitHub release tagged `v<version>`. The workflow fails if the tag and the packed version differ, or if any expected native library is missing from the package.

Package layout: `build/Plugin.Maui.Realm.targets` (file name must equal the PackageId) adds the iOS framework as a `NativeReference`, device or simulator by `RuntimeIdentifier`, and warns (`PMREALM001`) on Windows, which is not supported. Android natives are picked up from `runtimes/<rid>/native/` by .NET for Android itself. `Realm.Native.InSolution.props` is the in-repo equivalent used by the test apps. Tests, benchmarks and `main.yml`/`pr.yml` consume the packed nupkg through `-p:UseRealmNupkgsWithVersion=<version>`.

## How to work: long-running tasks (IMPORTANT)

Builds, test runs, restores and anything else that can take more than a few seconds must **never block the conversation**.

1. **Run long tasks in the background and watch them with Monitor.** Use `run_in_background` for the command and the Monitor tool to follow its output. Do not run several long commands in one foreground call, and do not chain a whole matrix of builds and tests into a single `for` loop.
2. **One task at a time.** Start one build or test run, report the result, then start the next. Do not batch.
3. **Report back as you go.** After each task say plainly what ran and what happened (pass/fail, error counts, the first real error), then say what comes next. Short updates between tasks are expected.
4. **Keep foreground calls short.** If a command is likely to exceed ~20 seconds, it belongs in the background with Monitor.
5. If the user interrupts a running command, check the state (`git status`, what changed) and report it before doing anything else. Do not restart the same long work blindly.

## Git and communication

- Commit and push only when asked. Keep commits focused; one concern per commit where the files allow it.
- Commit trailer: `Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>`.
- Be explicit about what was verified and what was not. State plainly when something could not be run (native code, iOS).

## Known leftovers / backlog

- Native size, next candidates (measure with `llvm-size -A` and `llvm-nm -S --size-sort` on `wrappers/symbols/Android/Release-arm64-v8a/librealm-wrappers.so` before and after; keep a change only if it saves real bytes and the device suite passes): `.rela.dyn` is about 0.85 MB, so try `-Wl,--pack-dyn-relocs=android` (minSdk is 24, check the loader supports it); `.eh_frame` plus `.gcc_except_table` is about 0.85 MB; the comment in `wrappers/CMakeLists.txt` says LTO makes Android builds larger, re-test ThinLTO with `-Oz` on the current build; check whether the bundled Intel decimal library (`IntelRDFPMathLib20U2`) and the libc++ pieces can be trimmed; dead code in the wrapper and in core's unused features (confirm each is unused by the managed API first).
- Native size on iOS: apply the same checks to the iOS wrapper (static libraries exported with default visibility, `-dead_strip` and symbol hiding). Apple already uses system crypto, so only the linking side applies.
- Keep the vendored Mbed TLS current: watch the [advisories](https://github.com/Mbed-TLS/mbedtls/security/advisories), update from the 3.6 LTS branch (procedure in `wrappers/README.md`), and run `EncryptionCompatibilityTests` plus the full suite after each update.
- Consider an automated check that the Android wrapper size does not regress (fail CI above a threshold), so a dependency change that re-exports symbols or pulls in a large library is caught.