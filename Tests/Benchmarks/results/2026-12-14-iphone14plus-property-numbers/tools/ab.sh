#!/bin/bash
# A/B on the iPhone: alternate launches of two builds of Benchmarks.Maui (A, B, A, B, ...); each launch runs the
# given benchmark classes and its results are copied back to $AB_OUT/<name>/<name>-<A|B>-<round>.
# Usage: ab.sh <name> "<Class1> [Class2 ...]" <rounds> <appA> <appB>    (classes without the "Comparison." prefix)
# Set AB_DEVICE to the phone's devicectl id. Summarise with abnorm.py.
set -u
set -f
D=${AB_DEVICE:-7EAD532A-299C-50AC-8770-2D4D6CBCD44C}; B=io.realm.mauitests
name=$1; cls=$2; rounds=$3; A=$4; Bapp=$5
filters=""; for c in $cls; do filters="$filters --filter *Comparison.$c.*"; done
OUT=${AB_OUT:-./phone}/$name; mkdir -p $OUT
for r in $(seq 1 $rounds); do
  for side in A B; do
    app=$A; [ $side = B ] && app=$Bapp
    run="$name-$side-$r"
    xcrun devicectl device install app --device $D "$app" > $OUT/install.log 2>&1 || { echo "INSTALL FAILED $run"; exit 1; }
    xcrun devicectl device process launch --device $D --console --terminate-existing $B --headless --job default --run $run --thermal-wait $filters > $OUT/$run.log 2>&1
    grep -qE "BENCHMARKS FAILED|Unhandled|ERROR:" $OUT/$run.log && echo "RUN FAILED $run"
    xcrun devicectl device copy from --device $D --domain-type appDataContainer --domain-identifier $B --source Documents/benchmarks/$run --destination $OUT/$run > /dev/null 2>&1
    echo "$(date +%T) done $run"
  done
done
echo "AB FINISHED $name"
