#!/bin/bash
# Runs the Realm-vs-SQLite comparison classes on a connected Android device, one class per app launch, and copies the results to
# <output folder>/run. The device must be cool and have enough charge before every class (see wait_ready), because a throttled
# or battery-saving phone gives numbers that are not comparable. The app also records thermal status and power-save mode in its
# environment-*.txt files, so a run that had to continue anyway is visible afterwards.
#
# Usage: run-android-comparison.sh <adb serial> <run name> <output folder> [job: default|short|dry]
# Env:   CLASSES (space-separated subset, to resume a run), ADB (path to adb), MIN_BATTERY (default 20), READY_TIMEOUT seconds (default 1200), CLASS_TIMEOUT seconds (default 3000)
set -u
serial="$1"; run="$2"; out="$3"; job="${4:-default}"
ADB="${ADB:-/usr/local/share/android-commandlinetools/platform-tools/adb}"
MIN_BATTERY="${MIN_BATTERY:-20}"; READY_TIMEOUT="${READY_TIMEOUT:-1200}"; CLASS_TIMEOUT="${CLASS_TIMEOUT:-3000}"
pkg=io.realm.mauibenchmarks
adb() { "$ADB" -s "$serial" "$@"; }
mkdir -p "$out/logs"

default_classes="BulkInsertComparison SingleInsertComparison ReadByKeyComparison QueryFilterOrderComparison QueryTopComparison CountComparison \
UpdateComparison DeleteOneComparison DeleteManyComparison EnumerateAllComparison RelationComparison OpenComparison \
AggregateComparison TakeDistinctComparison EncryptionComparison EncryptedBulkInsertComparison"
classes="${CLASSES:-$default_classes}"

thermal_status() { adb shell dumpsys thermalservice | grep -m1 "Thermal Status:" | sed 's/.*: *//' | tr -d '\r'; }
battery_level() { adb shell dumpsys battery | grep -m1 "level:" | sed 's/.*: *//' | tr -d '\r'; }

# Thermal status: 0 none, 1 light, 2 moderate, 3 severe. Wait for none or light and for the battery to reach MIN_BATTERY.
wait_ready() {
  local waited=0 thermal level
  while true; do
    thermal=$(thermal_status); level=$(battery_level)
    if [ "${thermal:-9}" -le 1 ] && [ "${level:-0}" -ge "$MIN_BATTERY" ]; then return; fi
    if [ "$waited" -ge "$READY_TIMEOUT" ]; then echo "$(date +%T) WARNING: continuing with thermal status $thermal, battery $level%"; return; fi
    echo "$(date +%T) waiting: thermal status $thermal, battery $level% (need thermal <= 1, battery >= $MIN_BATTERY%)"
    sleep 30; waited=$((waited + 30))
  done
}

adb shell svc power stayon usb >/dev/null 2>&1
for cls in $classes; do
  wait_ready
  echo "$(date +%T) $cls"
  adb shell am force-stop "$pkg"
  adb logcat -c
  adb shell am start -n "$pkg/io.realm.mauibenchmarks.MainActivity" \
    --es args "'--headless --job $job --run $run --thermal-wait --filter *Comparison.$cls.*'" > /dev/null
  waited=0
  while [ -n "$(adb shell pidof "$pkg" | tr -d '\r')" ]; do
    if [ "$waited" -ge "$CLASS_TIMEOUT" ]; then echo "FAILED (timeout): $cls"; adb shell am force-stop "$pkg"; break; fi
    sleep 10; waited=$((waited + 10))
  done
  adb logcat -d -v brief DOTNET:I AndroidRuntime:E libc:F DEBUG:F '*:S' > "$out/logs/$cls.log"
  grep -qE "BENCHMARKS FINISHED" "$out/logs/$cls.log" || echo "FAILED: $cls (no BENCHMARKS FINISHED line)"
  grep -E "BENCHMARKS FAILED|Unhandled|FATAL" "$out/logs/$cls.log" | head -3
done

rm -rf "$out/run"
adb pull "/sdcard/Android/data/$pkg/files/benchmarks/$run" "$out/run"
echo "$(date +%T) finished"
