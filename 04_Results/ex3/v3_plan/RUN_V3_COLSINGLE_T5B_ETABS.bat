@echo off
setlocal
rem V3 ETABS tek-kolon T5 turu (narin kolon, delta_ns): T5b turu: vaka 10 (T9) ve 11 (T8); lu = 4,0 / 5,0 m. ETABS 22 gerekli. Cikti: colsingle\t5b\lu4, lu5
set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "EXE=%ROOT%\03_Code_Execution\program_work\EtabsColSingle\bin\Release\net472\EtabsColSingle.exe"
set "CASES=%ROOT%\04_Results\ex3\v3_plan\handcalc\etabs_single_column_cases.csv"
set "OUT=%ROOT%\04_Results\ex3\v3_plan\colsingle\t5b"
set "ETABSEXE=C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe"
if not exist "%EXE%" ( echo HATA: EtabsColSingle.exe yok & goto :fail )
if not exist "%CASES%" ( echo HATA: vaka dosyasi yok & goto :fail )
if not exist "%ETABSEXE%" ( echo HATA: ETABS 22 kurulu degil & goto :fail )
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%EXE%" SHA256`) do if not defined H set "H=%%H"
echo EtabsColSingle.exe SHA-256: %H%
echo Beklenen: daf461051b61fb300e12eea71340decaed6d701811304df8a60e1f7b3a89d3c4
if /I not "%H%"=="daf461051b61fb300e12eea71340decaed6d701811304df8a60e1f7b3a89d3c4" goto :shabad
tasklist /FI "IMAGENAME eq ETABS.exe" /NH
echo Baska projenin ETABS ornegini KAPATMAYIN. Devam icin bir tusa basin.
pause
call :one lu4 4.0
call :one lu5 5.0
echo.
echo Bitti. %OUT% klasorunu geri gonderin. Her lu klasorunde DONE dosyasi olmali.
goto :end
:one
if exist "%OUT%\%1\DONE" ( echo %1 zaten tamam & goto :eof )
if not exist "%OUT%\%1" mkdir "%OUT%\%1"
echo === %1: lu %2 m
"%EXE%" --cases "%CASES%" --ids 10,11 --out "%OUT%\%1" --work "C:\etabs_colsingle\t5b_%1" --lu %2 --sdc 1 > "%OUT%\%1\stdout.txt" 2> "%OUT%\%1\stderr.txt"
set "RC=%ERRORLEVEL%"
echo exit code %RC% > "%OUT%\%1\exitcode.txt"
if not "%RC%"=="0" goto :bad
findstr /C:"EXCEPTION" "%OUT%\%1\console_colsingle.txt" > nul 2>&1
if not errorlevel 1 goto :bad
if not exist "%OUT%\%1\etabs_single_col_results.csv" goto :bad
findstr /C:"ANAL" "%OUT%\%1\etabs_single_col_results.csv" > nul 2>&1
if not errorlevel 1 goto :bad
findstr /C:"BITTI: 2 vaka" "%OUT%\%1\console_colsingle.txt" > nul 2>&1
if errorlevel 1 goto :bad
echo done> "%OUT%\%1\DONE"
goto :eof
:bad
echo HATA: %1 basarisiz veya eksik; DONE yazilmadi. Yeniden calistirinca tekrar denenir.
goto :eof
:shabad
echo HATA: EtabsColSingle.exe SHA-256 beklenenle ayni degil; durduruldu.
:fail
echo DURDURULDU.
:end
pause
