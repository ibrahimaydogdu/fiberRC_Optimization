#!/bin/bash
# N2 aday uretimi: iki bagimsiz surec (run1 dop 2, run2 dop 1), ayni girdi; yalniz FEM (ETABS yok). Cekirdek siniri: dop <= 2.
HERE="$(cd "$(dirname "$0")" && pwd)"
cd "$HERE/../../../03_Code_Execution/program_work"
EXE=./Ex3PlanN2/bin/Release/net472/Ex3PlanN2.exe
OUTW="$(cygpath -w "$HERE")"
$EXE --out "$OUTW\run1" --dop 2 > "$HERE/run1.console.txt" 2>&1
$EXE --out "$OUTW\run2" --dop 1 > "$HERE/run2.console.txt" 2>&1
echo done > "$HERE/runs_done.flag"
