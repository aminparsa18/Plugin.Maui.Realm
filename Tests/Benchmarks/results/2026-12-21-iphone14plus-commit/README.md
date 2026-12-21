# Why a Realm commit is slower than SQLite's, and what could change it

Measured on 2026-12-21 on the same iPhone 14 Plus as the earlier rounds (iPhone14,8, iOS 26.7.1), plugged in, Release build of `Benchmarks.Maui` on `net10.0-ios`, starting from commit `879bf124`. Android was not measured (see [Android](#android-reasoned-not-measured)).

## Summary

- A small Realm commit costs about **3 ms** on this phone. SQLite (WAL, `synchronous=FULL`, `fullfsync`) costs about **1.1 ms**.
- About **80% of Realm's commit is waiting for storage**: three `msync` calls and two `F_BARRIERFSYNC` barriers. The CPU work (`write_group`) is about 0.12 ms and the managed side about 0.03 ms. Nothing outside the commit protocol is worth optimizing.
- The cost comes from how Realm stores data: it writes **through a memory mapping** and commits by **shadow paging**, which needs two ordered flushes per commit. SQLite appends to a log and needs one.
- **Dropping `msync` on iOS is not safe.** The barrier does not always write pages changed through the mapping (measured, below).
- **Not writing through the mapping would not help much either.** Encrypted files already write with `pwrite`, and their commits are slower, not faster (3.8 against 3.0 ms). The two barriers alone cost about 1.9 ms.
- **The biggest win needs no core change.** Core already has *grouped asynchronous commits*, which the .NET wrapper switches off (`allow_grouping` is hard-coded to `false`). With grouping on, a burst of 200 `WriteAsync` calls took **0.98 ms per write instead of 4.07**: **1 flush round instead of 200**. Each awaited task still completes only after its data is on storage.

| Option | Saves | Durability | Core or file-format change | Recommendation |
|---|---|---|---|---|
| [1. Group async commits](#1-group-async-commits-measured) | 4× throughput for bursts of `WriteAsync` (4.07 → 0.98 ms/write) | Unchanged: await still means durable | None (one wrapper flag) | **Do it** |
| [2. Batch changes into one `Write`](#2-batch-changes-measured) | Per row: 2.97 → 0.35 (10 rows) → 0.05 ms (100 rows) | Unchanged | None (documentation) | **Document it** |
| [3. `WriteAsync` as shipped](#3-writeasync-as-shipped-measured) | UI thread waits 0.84 ms instead of ~3 ms | Unchanged | None | Already available; document it |
| [4. Android: drop `msync` before `fsync`](#android-reasoned-not-measured) | Up to 4 of about 6 device flushes per commit (not measured) | Unchanged by Linux's documented semantics | Commit path, Android only | **Measure first**, then decide |
| [5. Opt-in deferred durability](#5-opt-in-deferred-durability-not-built) | Most of the 3 ms (SQLite's equivalent: 0.05 ms) | Last commits can be lost on OS crash or power loss; never corrupt | Core commit path; new API | Decide only if apps need it |
| [6. Drop `msync` on iOS](#6-drop-msync-on-ios-measured-rejected) | 3.9 → 1.7 ms | **Not safe** (measured) | Commit protocol | **Rejected** |
| [7. Write with `pwrite` instead of the mapping](#7-write-with-pwrite-instead-of-the-mapping-measured-by-proxy) | Little: the barriers stay | Unchanged | Large `GroupWriter` rewrite | Not worth it |
| [8. One barrier per commit (checksummed header)](#8-one-barrier-per-commit-not-built) | ~0.95 ms (one barrier) | Unchanged if done right | **File format** and recovery | Not now |
| [9. Log-structured storage (like SQLite WAL)](#9-a-log-structured-storage-engine-not-built) | Down to one flush per commit | Unchanged | Replaces the storage engine | Out of scope |

## How Realm writes a commit

Realm does not `write()` its data file. It maps the file into memory and changes the bytes in place, so a change first lives only in RAM, as *dirty pages*. A commit never overwrites live data (shadow paging, as in LMDB): it writes the changed arrays to free space, then switches a one-bit *slot selector* in the file header to point at the new root (the *top ref*).

```
 Data file                                   Header (first page)
 +------------------------------------+      +--------------------------+
 | old arrays | free | NEW arrays     |      | top_ref[0] | top_ref[1]  |
 +------------------------------------+      | flags: select bit        |
                         ^                   +--------------------------+
                         |                              |
                         +---- after the commit, the selected slot points here
```

For the switch to be crash-safe, the new arrays must be on storage **before** the header that points to them, and the header must be on storage before `Write` returns. That needs two ordered flushes:

```
 Write() on the calling thread                                      ms (median)
 ---------------------------------------------------------------------------
 write_group        copy changed arrays into mapped free space       0.12
 msync data         write the data pages, wait                       0.36
 msync header       (header page, unchanged yet)                      0.06
 F_BARRIERFSYNC     flush; nothing after it may land before it       0.97  <- order
 flip select bit    in the mapped header
 msync header       write the header page, wait                       0.07
 F_BARRIERFSYNC     flush again                                       0.93  <- durable
 ---------------------------------------------------------------------------
 total commit                                                         2.92
```

`GroupWriter::sync_according_to_durability` and `GroupCommitter::commit` in `realm-core/src/realm/group_writer.cpp`, called from `DB::low_level_commit` in `db.cpp`.

### What the system calls do

| Call | What it does | Waits for the device? |
|---|---|---|
| `msync(MS_SYNC)` | Writes the dirty pages of a memory mapping to the file and waits for the writes. The only call that is guaranteed to find pages changed through a mapping. | iOS: no device cache flush. Linux/Android: it runs `fdatasync` on the range, which flushes the device cache. |
| `fsync` | Writes the file's dirty data. On Apple it does **not** flush the drive's cache. | Linux: yes. Apple: no. |
| `F_BARRIERFSYNC` (Apple) | `fsync`, plus a barrier: I/O issued after it cannot land before I/O issued before it. Cheaper than a full flush. | Orders writes; the cheaper of the two Apple options. |
| `F_FULLFSYNC` (Apple) | `fsync`, plus a full flush of the drive's cache. | Yes. This is what SQLite uses with `fullfsync=ON`. |

Core switched from `F_FULLFSYNC` to `F_BARRIERFSYNC` in 2022 (core commit `5f2a1c06c`, "Partially fix a regression in write performance on Apple platforms"). The two-step order (data, then header) is the design itself and goes back at least to 2016.

### Why SQLite needs one flush

In WAL mode SQLite appends the changed pages, with a checksum in each frame, to the end of a log file, then flushes once. Checksums let it find a torn write when it opens the file, so it does not need the data on storage before a separate "commit" write. Realm's header switch has no checksum, so it relies on ordering instead, and ordering costs a second flush.

## Measurements

One app launch per table, interleaved where it says so. Medians of the number of commits shown; p10 and p90 are in `raw/`. Commit times move by up to about 30% between launches on this phone (2.83, 3.91 and 2.97 ms for the same plain insert in three launches), so compare numbers within one table.

### Single-row commits, interleaved (launch 3, 300 each)

| Operation | ms |
|---|---|
| Realm insert | 2.97 |
| Realm insert, encrypted | 3.79 |
| SQLite, WAL, `synchronous=FULL`, `fullfsync` (durable) | 1.12 |
| SQLite, WAL, `synchronous=FULL`, plain `fsync` (SQLite's default on Apple; not flushed to flash) | 0.14 |
| SQLite, WAL, `synchronous=NORMAL` (no flush per commit; last commits can be lost on power loss) | 0.05 |

Where Realm's plain insert spends its 2.92 ms of native commit time:

| Phase | ms | Share |
|---|---|---|
| `write_group` (CPU) | 0.12 | 4% |
| `msync` data windows (2 or 3 per commit) | 0.36 | 12% |
| `msync` header, twice | 0.13 | 4% |
| First `F_BARRIERFSYNC` | 0.97 | 33% |
| Second `F_BARRIERFSYNC` | 0.93 | 32% |
| Everything else | 0.42 | 14% |

"Everything else" is mostly this probe's own `mincore` calls around the barriers; history, versions and bookkeeping together are under 0.01 ms. Launch 1 (no `mincore`) split the same way (2.78 ms commit: `msync` 0.85, barriers 0.77 and 0.82, `write_group` 0.14). The managed parts of `Write` (begin, add) were 0.03 ms.

## The options

### 1. Group async commits (measured)

Core's `Realm::async_commit_transaction(done, allow_grouping)` makes the commit visible at once and leaves the flush to a background thread. With `allow_grouping`, a commit made while an earlier flush is running joins a group, and **one flush round covers the whole group**. Core's contract: "In case of a platform crash, either none or all of the commits in a group will reach stable storage", and each completion callback runs only after its commit is on stable storage.

The .NET wrapper calls it with `allow_grouping` hard-coded to `false` (`shared_realm_commit_transaction_async` in `wrappers/src/shared_realm_cs.cpp`). For this test a temporary switch turned it on. 200 `WriteAsync` calls were started together, then awaited:

| Grouping | ms per write | Flush rounds for 200 commits |
|---|---|---|
| Off (as shipped) | 4.07, 4.12 | 200, 200 |
| On | 0.98, 1.12 | 1, 1 |

All 200 rows of each burst were in the file afterwards (the total row count matched every write). What is left in the 0.98 ms is the part that still runs on the calling thread for each commit: `write_group` and the data `msync`.

What it changes for an app: nothing in the API, and `await WriteAsync(...)` still completes only once the data is durable. Sequential awaited writes (await one, then start the next) gain nothing, because there is never a commit waiting to join a group. What needs checking before shipping: core's grouping path is reached here from outside its own write callback loop (`run_writes()` in `async_commit_transaction`), and the full test suite has not been run with it on. Upstream may have left it off for a reason not written down; nothing in the wrapper's history says why.

### 2. Batch changes (measured)

The flush cost is per commit, not per row:

| Rows per `Write` | ms per commit | ms per row | SQLite `fullfsync`, ms per row |
|---|---|---|---|
| 1 | 2.97 | 2.97 | 1.12 |
| 10 | 3.47 | 0.35 | 0.11 |
| 100 | 4.90 | 0.05 | 0.02 |

This is the cheapest lever an app has, and the docs should say so where they describe `Write`.

### 3. `WriteAsync` as shipped (measured)

| | ms |
|---|---|
| Waiting for the write lock (`BeginWriteAsync`) | 0.04 |
| Calling thread blocked inside `CommitAsync` (`write_group` + data `msync`) | 0.84 |
| Until the awaited task completes (durable) | 3.19 |

The latency is the same as `Write`, but the UI thread is free for about 2.3 of the 3.2 ms. For a MAUI app that writes from the UI thread this already matters, and it is available today.

### 4. Android (reasoned, not measured)

See [Android](#android-reasoned-not-measured) below.

### 5. Opt-in deferred durability (not built)

The SQLite equivalent is `synchronous=NORMAL`: 0.05 ms per commit here, against 1.12 for `FULL`. A commit is then safe against an **app** crash (the data is in the OS cache) but the last commits can be lost on an **OS crash or power loss**; the file is never corrupted.

| Failure | `Durability.Full` today | Deferred |
|---|---|---|
| App crash, killed by the OS | Nothing lost | Nothing lost |
| OS crash, power loss, battery pulled | Nothing lost | Last commits lost; file consistent |

Realm could offer it as a configuration option: commit with `commit_to_disk=false` and flush every N ms or on backgrounding. Core does not support it as is: the data `msync` still runs on the calling thread for every commit (`sync_according_to_durability` for `Durability::Full`), so this needs a core change to the commit path. Core's existing `Durability::Unsafe` skips all flushes and is not the same thing: without the barriers there is no ordering, and a power loss can leave a header pointing at data that never reached storage.

### 6. Drop `msync` on iOS (measured, rejected)

Same launch, the two variants alternating commit by commit, 300 each:

| | With `msync` (shipped) | Without |
|---|---|---|
| Insert | 3.91 ms | 1.68 ms |
| Update | 3.08 ms | 1.02 ms |
| Commits with dirty data pages left after the first barrier (`mincore`) | 0 of 300 | 22 of 300 (up to 2 pages) |
| Second barrier | 1.05 ms | 0.10 ms |

A dirty page after the first barrier means data may land on storage after the header that points at it: after a power loss, the file would be corrupted. The second barrier becoming ten times cheaper while it has a page to write suggests it no longer flushes the header at all. On Apple, `fsync` and the barriers are not guaranteed to find pages changed through a mapping; `msync` is.

### 7. Write with `pwrite` instead of the mapping (measured by proxy)

Writing commits with `pwrite` would let the barrier see every changed byte, so `msync` would go away safely. Encrypted files already do this: `EncryptedFileMapping` encrypts pages into a buffer and writes them with `pwrite`, then `fsync`. Their commits were **slower** (3.79 against 2.97 ms): the data step cost 0.98 against 0.36 ms (encryption, IV table writes and a plain `fsync`), and **the two barriers stayed at 0.95 and 0.89 ms**. Even a perfect `pwrite` path saves at most the 0.5 ms of `msync`, against a rewrite of how `GroupWriter` lays out and writes arrays. Not worth it.

### 8. One barrier per commit (not built)

Put a checksum of the new top-level structures next to the top ref, and write data and header with a single barrier. On open, a header whose checksum fails would fall back to the other slot. That saves one barrier (about 0.95 ms, a third of the commit), but changes the **file format** and the open and recovery logic, which CLAUDE.md rules out without a confirmed need. Every older file would need a migration path. Not now.

### 9. A log-structured storage engine (not built)

Append changes to a log, flush once, apply them to the main file later (SQLite WAL, most LSM stores). This is a different storage engine, not a change to Realm's: readers would have to merge the log into what they see, and zero-copy reads from the mapping would no longer be possible. Out of scope.

## Android (reasoned, not measured)

On Linux, `msync(MS_SYNC)` on a shared file mapping runs `vfs_fsync_range`, so **every `msync` is a full `fdatasync`, device cache flush included**. An Android commit therefore does about 6 device flushes, not 2:

```
 msync data windows   2-3 flushes
 msync header         1 flush
 fsync (barrier)      1 flush
 msync header         1 flush
 fsync (barrier)      1 flush
```

Unlike Apple's, Linux's `fsync` is documented to write pages that were changed through a shared mapping. So on Android the `msync` calls are redundant with the `fsync` right after them, and dropping them keeps the same ordering and durability. That could bring an Android commit from about 6 flushes to 2: possibly a larger gain than anything on iOS. It needs, in order:

1. The Android catch-up from CLAUDE.md first. The arm64 wrapper in `wrappers/build/Android/` predates keys-only handles, so nothing can be measured with current code until it is rebuilt.
2. The same probe on the S23 (the timers work on Android; `mincore` dirty counts are Apple-only).
3. Approval, because it changes the commit path, even though the order of writes stays the same.

## Grouped async commits, as built

**Dropped on 2026-12-21, not committed.** It does not make a commit faster, only overlapping `WriteAsync` calls, so it
was left out. The measurements below are kept for reference; `AsyncWrites.cs` and the code were removed with it.

After this report, option 1 was built: `shared_realm_commit_transaction_async` takes `allow_grouping`, and
`SharedRealmHandle.CommitTransactionAsync` passes `true` for up to 19 commits in a row, then `false`, which makes core
flush. Core's own cap of 20 only counts commits inside its write loop, which `WriteAsync` leaves after every lock
notification, so without this cap a steady stream of `WriteAsync` calls would never flush. The full suite passed on the
iPhone with it (5,464 tests, 0 failed, 11 skipped).

Measured with a temporary `--headless --cold-start async-writes` mode (removed):
A is the committed code (`879bf124`, wrapper and managed code built together), B the change. 12 launches: three pairs
with A first, then three with B first, to separate the change from launch order. Medians of the 6 launch medians, ms:

| Scenario | A | B | B / A |
|---|---|---|---|
| Burst of 200 `WriteAsync` started together, per write | 3.42 | 0.77 | 0.23 |
| Burst of 20, per write | 3.59 | 0.89 | 0.25 |
| First write of a burst of 200, until its task completes | 5.08 | 14.39 | 2.83 |
| First write of a burst of 20, until its task completes | 4.06 | 17.82 | 4.39 |
| `WriteAsync` awaited one at a time | 2.66 | 2.21 | see below |
| `Write` (synchronous) | 2.15 | 2.88 | see below |

- Bursts are about 4 times faster in all 12 launches (per write: A 3.27 to 3.65, B 0.65 to 0.90).
- The cost: the first write of a burst now completes when its group is flushed, after the whole group (about 18 ms for
  a burst of 20) instead of after its own commit (about 4 ms). Grouping trades the latency of early writes for
  throughput. Nothing is less durable: a task still completes only once its commit is on storage.
- `WriteAsync` awaited one at a time is not changed: B was faster in the pairs where it ran second and slower in those
  where it ran first (B 2.12, 2.25, 2.14 second; 2.18, 3.02, 3.54 first).
- `Write` is not on the changed path (it never calls the async commit), yet B was slower in 5 of the 6 pairs (A 1.92 to
  3.11, B 2.30 to 3.88). Single-commit latency spreads from about 1.9 to 3.7 ms within one launch, so this is not
  shown to be real, but it is not shown to be noise either. Re-measure it before release: many launches of only the
  `Write` section, alternating.

Raw launches: `raw/grouping-ab/` (`A1`..`A6`, `B1`..`B6`; each value `[median, p10, p90, mean, n]`, `rows_ok` checks that
every write is in the file).

## Recommendation

1. **Turn on grouped async commits** (option 1): pass `allow_grouping = true` from the wrapper, run the full suite on both phones, and add a test that a burst of `WriteAsync` calls completes, persists every write and survives reopening the file. No core or file-format change; the API and its durability promise stay the same.
2. **Document batching and `WriteAsync`** (options 2 and 3) in the `Write` docs: one `Write` per user action, not per object; `WriteAsync` from the UI thread.
3. **Measure Android** (option 4) as part of the Android catch-up, then decide on dropping `msync` there.
4. **Leave the iOS commit protocol as it is.** The one cheap change (option 6) is unsafe, and the safe ones (7, 8, 9) cost far more than they save.
5. Consider **deferred durability** (option 5) only if an app needs many small synchronous writes and accepts losing the last ones on power loss.

## Method and caveats

- Temporary timers in core (`std::chrono::steady_clock`) around each commit phase, read and reset after every commit through a temporary export; dirty pages counted with Darwin's `mincore` (`MINCORE_MODIFIED`) before and after each barrier. Not committed; the patches are in `tools/`.
- `mincore` counts are meaningless for encrypted files (the mapping holds decrypted copies, written with `pwrite`); they are in `raw/` but not used.
- Grouping was switched with a temporary wrapper flag; the shipped wrapper still passes `false`.
- One launch per table. The phone was plugged in and not checked for thermal state between sections.
- Not measured: Android, the iOS simulator, large commits (only 1, 10 and 100 rows), and power-loss behavior itself (no way to cut power under test).

## Files

- `raw/1-commit-split.json`: launch 1, single inserts and updates with phase timers, against SQLite.
- `raw/2-msync-ab.json`: launch 2, with and without `msync`, alternating, with `mincore` counts (`A_` shipped, `B_` without `msync`).
- `raw/3-alternatives.json`: launch 3, interleaved single inserts (plain, encrypted, SQLite in three modes), batching, `WriteAsync`, bursts with grouping off and on. Each value is `[median, p10, p90, mean, max, n]` (launches 1 and 2 have no `n`).
- `tools/`: the temporary core, wrapper and app patches, and the probe (`CommitProbe.cs.txt`). Run it with `--headless --cold-start commit-split`.
