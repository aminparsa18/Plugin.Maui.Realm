# Enumerate-all on a Samsung S23 Ultra (first Android numbers)

Measured on 2026-12-21 on the S23 Ultra (arm64), Release build of `Benchmarks.Maui` on `net10.0-android` (Mono), BenchmarkDotNet 0.15.8, sqlite-net-pcl and Microsoft.Data.Sqlite. The native wrapper is the arm64 build from the current submodule (3.98 MB), so this includes keys-only handles and the read cache. One launch, 3 warm-up and 10 measured iterations per case. There is **no A/B baseline yet**: these are absolute numbers and ratios against SQLite from the same launch, not a before/after of any change.

| Case | Rows | Realm | sqlite-net-pcl | Microsoft.Data.Sqlite | Realm allocated |
|---|---|---|---|---|---|
| `All().ToList()` (no reads) | 1,000 | 0.83 ms | 4.32 ms (5.2x) | 4.58 ms (5.5x) | 173 KB |
| | 10,000 | 8.1 ms | 43.2 ms (5.3x) | 46.0 ms (5.7x) | 1.7 MB |
| `ToList()` and read every column | 1,000 | 3.27 ms | 4.51 ms (1.38x) | 4.75 ms (1.45x) | 501 KB |
| | 10,000 | 32.9 ms | 44.5 ms (1.35x) | 46.7 ms (1.42x) | 5.0 MB |

The ratios are the SQLite time divided by Realm's. Load-only is about 5x faster than SQLite and load-plus-read about 1.4x, in the same range as the iPhone 14 Plus numbers (see `../2026-12-14-iphone14plus-read-cache/README.md`).

## Notes

- The run finished and wrote its reports (`raw/`). The app then died with a SIGABRT in `RenderThread` right after `BENCHMARKS FINISHED`, the same exit crash the test app's instrumentation avoids; nothing was lost. Headless `Benchmarks.Maui` still ends by exiting the process.
- The two `BenchmarkRun-*` reports that say "no benchmarks found" are empty by-products of the filter and were left out.
- Run with `adb shell am start -n io.realm.mauibenchmarks/io.realm.mauibenchmarks.MainActivity --es args "'--headless --job default --run <name> --thermal-wait --filter *Comparison.EnumerateAllComparison.*'"`; results land in `/sdcard/Android/data/io.realm.mauibenchmarks/files/benchmarks/<name>` (`adb pull`). A first attempt was killed when the USB cable dropped; keep the phone awake and the app open.
