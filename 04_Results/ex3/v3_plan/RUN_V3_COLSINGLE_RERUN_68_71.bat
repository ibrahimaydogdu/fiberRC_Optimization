@echo off
setlocal
rem V3 ETABS tek-kolon turu: yalniz vaka 68 ve 71 yeniden kosusu (ETABS 22 gerekli). Cikti: colsingle\rerun_68_71
set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "EXE=%ROOT%\03_Code_Execution\program_work\EtabsColSingle\bin\Release\net472\EtabsColSingle.exe"
set "CASES=%ROOT%\04_Results\ex3\v3_plan\handcalc\etabs_single_column_cases.csv"
if not exist "%EXE%" ( echo HATA: EtabsColSingle.exe yok; once ana bat dosyasini calistirin. & goto :end )
tasklist /FI "IMAGENAME eq ETABS.exe" /NH
echo Acik ETABS varsa kapatin; devam icin bir tusa basin.
pause
"%EXE%" --cases "%CASES%" --ids 68,71 --out "%ROOT%\04_Results\ex3\v3_plan\colsingle\rerun_68_71" --work "C:\etabs_colsingle\rerun" --lu 1.0 --sdc 1
echo Bitti. colsingle\rerun_68_71 klasorunu geri gonderin.
:end
pause
