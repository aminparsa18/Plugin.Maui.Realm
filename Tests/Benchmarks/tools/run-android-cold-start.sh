#!/bin/bash
# Measures first use of each database in a freshly started app process on a connected Android device: native library load, open,
# first lookup, first filtered query. One app launch per measurement; the order of the engines rotates between rounds. The files are
# created by a "prepare" launch first, so this is a cold process, not a cold disk.
#
# Usage: run-android-cold-start.sh <adb serial> <output folder> [rounds, default 7]
# Env:   ADB (path to adb)
set -u
serial="$1"; out="$2"; rounds="${3:-7}"
ADB="${ADB:-/usr/local/share/android-commandlinetools/platform-tools/adb}"
pkg=io.realm.mauibenchmarks
adb() { "$ADB" -s "$serial" "$@"; }
mkdir -p "$out"
modes=(realm realm-encrypted sqlite-net mds)

# Starts the app in the given mode, waits for it to exit and prints the COLDSTART line.
launch() {
  local waited=0
  adb shell am force-stop "$pkg"
  adb logcat -c
  adb shell am start -n "$pkg/io.realm.mauibenchmarks.MainActivity" --es args "'--headless --cold-start $1'" > /dev/null
  while [ -n "$(adb shell pidof "$pkg" | tr -d '\r')" ]; do
    if [ "$waited" -ge 90 ]; then adb shell am force-stop "$pkg"; break; fi
    sleep 1; waited=$((waited + 1))
  done
  adb logcat -d -v brief DOTNET:I '*:S' | grep "COLDSTART" | sed 's/.*COLDSTART //' | tr -d '\r'
}

launch prepare > "$out/prepare.log"
for ((round = 0; round < rounds; round++)); do
  for ((i = 0; i < ${#modes[@]}; i++)); do
    mode="${modes[$(((i + round) % ${#modes[@]}))]}"
    line=$(launch "$mode")
    if [ -z "$line" ]; then echo "no result for $mode, retrying"; line=$(launch "$mode"); fi
    echo "$line" >> "$out/cold-start.jsonl"
  done
  echo "$(date +%T) round $((round + 1)) of $rounds"
done
