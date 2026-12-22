#!/bin/bash
# A/B on an Android device: alternate launches of two builds (APKs) of Benchmarks.Maui (A, B, A, B, ...); each launch
# runs the given benchmark classes and its results are copied back to $AB_OUT/<name>/<name>-<A|B>-<round>.
# Usage: ab-android.sh <name> "<Class1> [Class2 ...]" <rounds> <apkA> <apkB>    (classes without the "Comparison." prefix)
# Set ANDROID_SERIAL when several devices are connected. Summarise with abnorm.py. Keep the phone awake and unlocked
# and leave the app open: closing it ends the run.
set -u
set -f
ADB=${ADB:-/usr/local/share/android-commandlinetools/platform-tools/adb}
P=io.realm.mauibenchmarks
name=$1; cls=$2; rounds=$3; A=$4; Bapk=$5
filters=""; for c in $cls; do filters="$filters *Comparison.$c.*"; done
OUT=${AB_OUT:-./phone}/$name; mkdir -p $OUT
DEV=/storage/emulated/0/Android/data/$P/files/benchmarks
$ADB shell input keyevent KEYCODE_WAKEUP >/dev/null 2>&1
for r in $(seq 1 $rounds); do
  for side in A B; do
    apk=$A; [ $side = B ] && apk=$Bapk
    run="$name-$side-$r"
    $ADB install -r -d "$apk" > $OUT/install.log 2>&1 || { echo "INSTALL FAILED $run"; cat $OUT/install.log; exit 1; }
    $ADB logcat -c
    $ADB shell am force-stop $P
    $ADB shell am start -n $P/$P.MainActivity --es args "'--headless --job default --run $run --thermal-wait --filter $filters'" > /dev/null
    # Done when the app logs the end of the run (the app may crash right after on exit; the results are already written).
    for i in $(seq 1 720); do
      sleep 5
      $ADB logcat -d -s DOTNET:I > $OUT/$run.log 2>&1
      grep -qE "BENCHMARKS (FINISHED|FAILED)" $OUT/$run.log && break
      $ADB shell pidof $P > /dev/null || { sleep 3; grep -qE "BENCHMARKS FINISHED" $OUT/$run.log || { echo "APP DIED $run"; break; }; }
    done
    grep -qE "BENCHMARKS FAILED|Unhandled" $OUT/$run.log && echo "RUN FAILED $run"
    $ADB pull $DEV/$run $OUT/$run > /dev/null 2>&1
    echo "$(date +%T) done $run"
  done
done
echo "AB FINISHED $name"
