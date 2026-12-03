@echo off
setlocal EnableExtensions
rem ===================================================================
rem N2 CD3 ust-bant TESHIS oturumu (post-hoc teshis; program/esik DEGISMEZ)
rem Hazirlayan: Claude Code, 2026-12-03. ETABS'te DENENMEDI.
rem Amac: N2-B/D/F kolon D/C farkinin (program/ETABS 1,11-1,50; en buyuk C3 grubu)
rem nedenini ETABS PMM zarfi, tasarim kuvvetleri ve tercihlerle gostermek.
rem Her tasarim icin 2 satir: C3 (en yuksek ETABS D/C) ve C2 (kontrol).
rem Kosucu: EtabsEx3Dh --mode t2diag (--colelem, --colcombo; yalniz G oturumu).
rem Cikti: 04_Results\ex3\n2_plan\diag_cd3\<ad>\ ; DONE bayragi.
rem ETABS 22.6.0.4035 gerekir. Diger ETABS ornekleri acik olabilir (kapatmayin).
rem ===================================================================

set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "EXE=%ROOT%\03_Code_Execution\program_work\EtabsEx3Dh\bin\Release\net472\EtabsEx3Dh.exe"
set "GATES=%ROOT%\04_Results\ex3\v2e\GATES_V5.md"
set "OUT=%ROOT%\04_Results\ex3\n2_plan\diag_cd3"
set "ETABSEXE=C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe"
set "WORKBASE=C:\etabs_v3_work"
set "EXPECT_ETABS=22.6.0.4035"
set "EXPECT_GATES=c7ee72df603861fcb3903b5505acbbe30e348c578ed86a858914b571c33cd258"
set "EXPECT_EXE=c5e651cc2533d29c93b37412fe206911dc5b989529e425f0b61fb64f81791757"

echo Proje koku: %ROOT%
if not exist "%EXE%" ( echo HATA: EtabsEx3Dh.exe bulunamadi: %EXE% & goto :fail )
if not exist "%GATES%" ( echo HATA: GATES_V5.md bulunamadi: %GATES% & goto :fail )
if not exist "%ETABSEXE%" ( echo HATA: ETABS 22 kurulu degil: %ETABSEXE% & goto :fail )

set "EV="
for /f "usebackq delims=" %%V in (`powershell -NoProfile -Command "(Get-Item '%ETABSEXE%').VersionInfo.FileVersion"`) do set "EV=%%V"
echo ETABS.exe surumu: %EV%
if /I not "%EV%"=="%EXPECT_ETABS%" ( echo HATA: beklenen ETABS %EXPECT_ETABS%, bulunan %EV%. Durduruldu. & goto :fail )

set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%GATES%" SHA256`) do if not defined H set "H=%%H"
echo GATES_V5.md SHA-256: %H%
if "%H%"=="" ( echo HATA: GATES_V5.md SHA hesaplanamadi. Durduruldu. & goto :fail )
if /I not "%H%"=="%EXPECT_GATES%" ( echo HATA: GATES_V5.md degismis. Durduruldu. & goto :fail )
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%EXE%" SHA256`) do if not defined H set "H=%%H"
echo EtabsEx3Dh.exe SHA-256: %H%
if "%H%"=="" ( echo HATA: EtabsEx3Dh.exe SHA hesaplanamadi. Durduruldu. & goto :fail )
if /I not "%H%"=="%EXPECT_EXE%" ( echo HATA: EtabsEx3Dh.exe SHA farkli. Durduruldu. & goto :fail )

echo.
echo === CD3 teshis basliyor (6 tur, G oturumu, PatLLF 0; her biri bir ETABS modeli) ===
call :run N2-B C3 "3,0,2,2,2,2,4,0,1,3,0,0" E10 G02
call :run N2-B C2 "3,0,2,2,2,2,4,0,1,3,0,0" E13 G20
call :run N2-D C3 "4,0,3,0,2,1,1,1,2,1,1,2" E12 G03
call :run N2-D C2 "4,0,3,0,2,1,1,1,2,1,1,2" E15 G11
call :run N2-F C3 "5,0,3,0,3,3,1,0,1,0,0,1" E18 G07
call :run N2-F C2 "5,0,3,0,3,3,1,0,1,0,0,1" E13 G10

echo.
echo === Bitti. Ozet ===
for %%D in (N2-B_C3_E10_G02 N2-B_C2_E13_G20 N2-D_C3_E12_G03 N2-D_C2_E15_G11 N2-F_C3_E18_G07 N2-F_C2_E13_G10) do (
  if exist "%OUT%\%%D\DONE" ( echo %%D : DONE ) else ( echo %%D : EKSIK/HATALI )
  for %%S in ("%OUT%\%%D\stderr.txt") do if exist %%S echo      stderr bayt: %%~zS
)
echo Cikti klasoru: %OUT%
echo Cikti klasorlerini ve bu pencerenin ekranini Claude'a bildirin.
goto :end

:run
rem %1=tasarim  %2=grup  %3=x  %4=colelem  %5=colcombo
set "TAG=%~1_%~2_%~4_%~5"
set "D=%OUT%\%TAG%"
if exist "%D%\DONE" ( echo ATLANDI: %TAG% zaten DONE. & exit /b 0 )
if not exist "%D%" mkdir "%D%"
echo [%TIME%] %TAG% basliyor (x=%~3)
"%EXE%" --mode t2diag --design "x:%~3" --patllf 0 --colelem %~4 --colcombo %~5 --combos %~5 --tag "%TAG%" --gates "%GATES%" --out "%D%" --work "%WORKBASE%\n2diag_%TAG%" > "%D%\stdout.txt" 2> "%D%\stderr.txt"
set "RC=%ERRORLEVEL%"
echo [%TIME%] %TAG% bitti, cikis kodu %RC%
echo exit code %RC% > "%D%\exitcode.txt"
if "%RC%"=="0" ( echo done> "%D%\DONE" ) else ( echo HATA: %TAG% basarisiz; DONE yazilmadi. Sonraki tura geciliyor. )
exit /b 0

:fail
echo.
echo Calistirma durduruldu. Hicbir cikti uretilmedi.
:end
endlocal
pause
