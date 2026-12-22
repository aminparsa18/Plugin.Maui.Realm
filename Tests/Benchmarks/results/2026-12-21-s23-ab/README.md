# Android catch-up: reads on a Samsung S23 Ultra, before and after

Measured on 2026-12-21/22 on the S23 Ultra (SM-S918B, Android 17, arm64, plugged in), Release build of `Benchmarks.Maui` on `net10.0-android` (Mono), BenchmarkDotNet 0.15.8, sqlite-net-pcl and Microsoft.Data.Sqlite.

- **A** is the managed code and the native wrapper of commit `b1007770` (before the read cache, keys-only row handles, keys-only links and `Find`, the read-ahead patches and the cold-start work), built together: wrapper from that commit's core (`61aa45b48`), arm64 Release.
- **B** is the current tree with the current arm64 wrapper (3.98 MB).

## Method

Same as the [iPhone 14 Plus read-cache run](../2026-12-14-iphone14plus-read-cache/README.md): launches alternate A, B, A, B, A, B ([tools/ab-android.sh](tools/ab-android.sh), the `adb` port of `ab.sh`), each waits for a cool device, then runs 3 warm-up and 10 measured iterations per case. Each Realm mean is divided by the mean of the matching sqlite-net case from the same launch to cancel drift, and A and B are compared on the median of those ratios ([tools/abnorm.py](tools/abnorm.py)). 3 rounds, classes `EnumerateAllComparison` and `ReadByKeyComparison`. Thermal state was "None" at the start of every launch but `reads-B-3`, which started at "Light" (still counted as cool).

## Results, B relative to A (below 1.00 = faster now)

| Operation | Rows | A | B | raw B/A | normalized B/A |
|---|---|---|---|---|---|
| Load all rows (`ToList`, no reads) | 1,000 | 3.48 ms | 1.19 ms | 0.34 | **0.34** |
| | 10,000 | 27.4 ms | 11.3 ms | 0.41 | **0.41** |
| Load all rows and read every column | 1,000 | 6.02 ms | 4.36 ms | 0.72 | **0.73** |
| | 10,000 | 55.4 ms | 43.9 ms | 0.79 | **0.80** |
| Find by key (reads one column) | 1,000 | 7 µs | 5 µs | 0.68 | **0.69** |
| | 10,000 | 7 µs | 5 µs | 0.68 | **0.69** |

The sqlite-net and Microsoft.Data.Sqlite cases moved by at most 1.3% between A and B (`raw B/A` 0.97 to 1.01, `summary.txt`), so the device was stable across launches and the changes are the library's.

## What this says

- On Android the gain is much larger than on the iPhone (iPhone, same comparison but only the read cache: 0.93 to 0.97). Here it covers the read cache **and** keys-only row handles: loading rows no longer creates a native `Object` per row, which is what made load-without-reads 2.4 to 2.9 times faster. On this device a native call is evidently dearer than on the iPhone, so the calls removed are worth more.
- Against SQLite (same launch): Realm's load is now about 5 times faster, and load plus reading every column about 1.3 times faster; in A the load was 1.7 times faster and reading every column was 1.0 times, no faster.
- Absolute times in this run are about 40% above the single solo run in [2026-12-21-s23-enumerate](../2026-12-21-s23-enumerate/README.md) (Realm and SQLite alike: 4.3 ms against 5.9 ms for sqlite-net at 1,000 rows), so compare only within a run or by ratio.
- Allocations were not compared here; `raw/reads/*/results/*.csv` has them.

## Cold start

Each launch is a fresh process (`--headless --cold-start realm`, [ColdStart.cs](../../PerformanceTests/Comparison/ColdStart.cs)) after one `--cold-start prepare` per build: open a file with 10,000 rows, `Find`, build, translate and run a filtered and sorted query, read its rows. 8 launches per side, alternating, each after a fresh install of that build ([tools/ab-cold-android.sh](tools/ab-cold-android.sh)); the database files are in the page cache, so this is a cold process, not a cold disk. Medians, ms (minimum to maximum in brackets):

| Step | A | B | B/A |
|---|---|---|---|
| open | 23.8 (21.5 to 43.3) | 17.1 (16.0 to 31.4) | **0.72** |
| first `Find` | 4.4 (4.0 to 6.1) | 5.1 (4.9 to 6.3) | 1.15 |
| first query (build, translate, run, read) | 53.8 (49.6 to 58.3) | 30.1 (27.7 to 34.6) | **0.56** |
| **total** | **83.6** (75.0 to 101.8) | **54.8** (48.7 to 68.3) | **0.65** |

- The first query and the open are where the cold-start work went. The first `Find` is about 0.7 ms slower in B (median); the ranges overlap (4.0 to 6.1 against 4.9 to 6.3), and 8 launches are few, so this may be noise. I have not looked into it. The iPhone runs did not show it.
- The `realm-split` mode is not in the baseline commit, so the steps inside the open and the query were not compared.
- The absolute times are about 3.5 times the iPhone's (about 15 ms in total, Mono AOT there). I have not checked whether this Android build is AOT-compiled; if it is not, much of the time is JIT. Only the ratios say something about the changes.

## Encryption (AES-256, vendored Mbed TLS)

One launch of the current build (`EncryptionComparison`, `EncryptedBulkInsertComparison`, `OpenComparison`; 3 warm-up and 10 measured iterations), run with `--job default` on the same S23. Plain and encrypted cases come from the same launch, so the ratios are comparable; there is no repeat launch, so they carry the usual launch-to-launch noise (a few percent in the read runs above). Mean times:

| Operation | Plain | Encrypted | Encrypted / plain |
|---|---|---|---|
| Load 10,000 rows and read every column | 32.5 ms | 40.3 ms | 1.24 |
| Filter, order, read the result | 6.55 ms | 8.35 ms | 1.27 |
| `Find` and read every column | about 4 µs | about 6 µs | about 1.5 (the report rounds to 1 µs) |
| Write one row and commit | 2.43 ms | 4.94 ms | 2.03 |
| Insert 10,000 rows in one transaction | 73.6 ms | 95.6 ms | 1.30 |
| Open, `Find`, close (1,000 rows) | 0.337 ms | 0.676 ms | 2.01 |
| Open, `Find`, close (10,000 rows) | 0.371 ms | 0.697 ms | 1.88 |

For scale, `sqlite-net-pcl` opens, finds and closes in 0.43 to 0.45 ms (unencrypted; encrypted SQLite needs SQLCipher, which is not part of the comparison).

### Is the hardware AES path used?

Checked statically and on the device, not by tracing a run:

- `mbedtls_aes_crypt_ecb` in the shipped wrapper (`wrappers/symbols/Android/Release-arm64-v8a/librealm-wrappers.so`, built 2026-12-21) calls `mbedtls_aesce_crypt_ecb` when `mbedtls_aesce_has_support_impl` returns true. That function reads `getauxval(AT_HWCAP)` once and requires both `HWCAP_AES` and `HWCAP_PMULL` (mask `0xa`); the hardware routine contains 28 `aese`/`aesd` instructions.
- The S23's `/proc/cpuinfo` lists `aes` and `pmull`, so the check passes on it.
- Not shown: that the table-based fallback is never taken during these runs (that needs a profile or a counter), and how much of the overhead is AES and how much is the per-page HMAC (computed with the bundled software SHA, not the ARM SHA instructions). The numbers above are the cost of encryption as a whole: reads about 25% slower, a bulk write 30% slower, and a one-row commit and the open twice as slow.

## Not measured yet

Write, query and relation classes against the baseline, a commit measurement for the open `msync` question (it touches the commit path and needs approval before any change), and a trace that proves the AES instructions run.

## Files

| Path | What it is |
|---|---|
| `tools/ab-android.sh`, `tools/ab-cold-android.sh`, `tools/abnorm.py` | the runners and the summary script |
| `raw/reads/summary.txt` | the output of `abnorm.py` |
| `raw/encryption/` | reports of the encryption run |
| `raw/cold-start/A.jsonl`, `B.jsonl` | one `COLDSTART` line per launch |
| `raw/reads/reads-<A\|B>-<n>/` | BenchmarkDotNet reports and the start environment of each launch |
