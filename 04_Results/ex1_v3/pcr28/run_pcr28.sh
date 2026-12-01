#!/bin/bash
# PCR-28a + PCR-29a offline re-evaluation (analysis copy Ex1ShearFix); run from program_work/Ex1ShearFix
L=../../../04_Results/ex1_v3/selection/all_runs.csv; O=../../../04_Results/ex1_v3/pcr28
bin/RunFrozen/Ex1ShearFixRunFrozen.exe --list $L --out $O/r_frozen.csv --dop 6 > $O/log_frozen.txt
bin/Run/Ex1ShearFixRun.exe --list $L --mode legacy --jt legacy --out $O/r_fix_legacy_legacy.csv --dop 6 > $O/log_ll.txt
bin/Run/Ex1ShearFixRun.exe --list $L --mode member --jt legacy --out $O/r_28a.csv --dop 6 > $O/log_28a.txt
bin/Run/Ex1ShearFixRun.exe --list $L --mode legacy --jt etabs --out $O/r_29a.csv --dop 6 > $O/log_29a.txt
bin/Run/Ex1ShearFixRun.exe --list $L --mode member --jt etabs --out $O/r_28a_29a.csv --dop 6 > $O/log_28a_29a.txt
echo done > $O/run_done.txt
