#!/bin/bash
# N2 F post-hoc: iki bagimsiz surec (A dop 2, B dop 1); ayni girdi; yalniz FEM. run1/ ve run2/ klasorlerine DOKUNMAZ. dop <= 2.
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "$HERE/../../../../03_Code_Execution/program_work"
EXE=./Ex3PlanN2/bin/Release/net472/Ex3PlanN2.exe
OUTW="$(cygpath -w "$HERE")"
$EXE --fRule posthoc --out "$OUTW\runA" --dop 2 > "$HERE/runA.console.txt" 2>&1
$EXE --fRule posthoc --out "$OUTW\runB" --dop 1 > "$HERE/runB.console.txt" 2>&1
echo done > "$HERE/runs_done.flag"
