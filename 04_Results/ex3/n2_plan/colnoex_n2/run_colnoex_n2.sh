#!/bin/bash
# T5-b (2026-12-02): N2 tasarimlari (B, D, F) icin muafiyetsiz kolon D/C (colnoex) + kiris uc Vu (beamvu), FEM-only, ETABS YOK.
# Arac: 03_Code_Execution/program_work/Ex3ColNoExT3 (Ex3ColNoEx kopyasi; T3 DLL; --campaign = NoNonSwayExemption ACIK, IncludeDD KAPALI; kopya, mevcut ikililere dokunulmadi).
# Tasarim x vektorleri: run2_Fposthoc/runA/N2_CANDIDATES.csv (N2-F POST-HOC; B ve D run1 = run2 = run2_Fposthoc ile ayni x).
cd "$(dirname "$0")"
E=../../../../03_Code_Execution/program_work/Ex3ColNoExT3/bin/Release/net472/Ex3ColNoExT3.exe
$E files "N2-B=3,0,2,2,2,2,4,0,1,3,0,0" "N2-D=4,0,3,0,2,1,1,1,2,1,1,2" "N2-F=5,0,3,0,3,3,1,0,1,0,0,1" --campaign
