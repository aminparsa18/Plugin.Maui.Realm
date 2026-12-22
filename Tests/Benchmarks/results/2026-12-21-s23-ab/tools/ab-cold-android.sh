#!/bin/bash
# Cold start A/B on an Android device: alternate fresh launches of two APKs of Benchmarks.Maui (A, B, A, B, ...), each one
# `--cold-start <mode>` (open, first lookup and first query in a new process). The COLDSTART line of every launch is appended
# to $AB_OUT/<name>/<A|B>.jsonl. Each APK gets `--cold-start prepare` (creates its database files) after it is installed.
# Usage: ab-cold-android.sh <name> <mode> <rounds> <apkA> <apkB>      (mode: realm, realm-encrypted, sqlite-net, mds)
# Keep the phone awake and unlocked.
set -u
ADB=${ADB:-/usr/local/share/android-commandlinetools/platform-tools/adb}
P=io.realm.mauibenchmarks
name=$1; mode=$2; rounds=$3; A=$4; Bapk=$5
OUT=${AB_OUT:-./phone}/$name; mkdir -p $OUT; : > $OUT/A.jsonl; : > $OUT/B.jsonl

launch() { # <mode>: prints the COLDSTART json
  $ADB logcat -c; $ADB shell am force-stop $P
  $ADB shell am start -n $P/$P.MainActivity --es args "'--headless --cold-start $1'" > /dev/null
  for i in $(seq 1 120); do
    sleep 1
    l=$($ADB logcat -d -s DOTNET:I | grep -m1 "COLDSTART " | sed 's/.*COLDSTART //')
    if [ -n "$l" ]; then echo "$l"; break; fi
  done
  sleep 1; $ADB shell am force-stop $P
}

$ADB shell input keyevent KEYCODE_WAKEUP > /dev/null 2>&1
for side in A B; do
  apk=$A; [ $side = B ] && apk=$Bapk
  $ADB install -r -d "$apk" > $OUT/install-$side.log 2>&1 || { echo "INSTALL FAILED $side"; exit 1; }
  launch prepare > /dev/null
done
for r in $(seq 1 $rounds); do
  for side in A B; do
    apk=$A; [ $side = B ] && apk=$Bapk
    $ADB install -r -d "$apk" > $OUT/install-$side.log 2>&1 || { echo "INSTALL FAILED $side"; exit 1; }
    sleep 3   # let package setup settle; the database files stay in the page cache
    line=$(launch $mode)
    if [ -z "$line" ]; then echo "NO RESULT $side $r"; else echo "$line" >> $OUT/$side.jsonl; fi
    echo "$(date +%T) done $side $r"
  done
done
echo "AB FINISHED $name"
