@echo off
setlocal EnableExtensions
rem ===================================================================
rem V3 hold-out ETABS oturumu (5 tasarim x P00/P75 = 10 tur; seri)
rem Hazirlayan: Claude Code, 2026-12-05. N2 v4 bat'inin uyarlamasi (x vektoru tirnakli). Secim kaydi: v3_plan\V3_SELECTION_RECORD.md (commit edilmeden BASLATMAYIN).
rem Bu dosya 04_Results\ex3\v3_plan\ klasorunde calisir; proje kokunu
rem kendi konumundan bulur (v3_plan -> ex3 -> 04_Results -> kok).
rem Gereken: ETABS 22.6.0.4035 (bu bilgisayarda), proje klasorunun tamami.
rem Hicbir tasarim ETABS sonucuna gore degistirilmez.
rem ===================================================================

set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "EXE=%ROOT%\03_Code_Execution\program_work\EtabsEx3Dh\bin\Release\net472\EtabsEx3Dh.exe"
set "GATES=%ROOT%\04_Results\ex3\v2e\GATES_V5.md"
set "OUT=%ROOT%\04_Results\ex3\v3_plan\etabs"
set "ETABSEXE=C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe"
set "WORKBASE=C:\etabs_v3_hold"
set "EXPECT_ETABS=22.6.0.4035"
set "EXPECT_GATES=c7ee72df603861fcb3903b5505acbbe30e348c578ed86a858914b571c33cd258"
set "EXPECT_EXE=c5e651cc2533d29c93b37412fe206911dc5b989529e425f0b61fb64f81791757"

echo Proje koku: %ROOT%
if not exist "%EXE%" ( echo HATA: EtabsEx3Dh.exe bulunamadi: %EXE% & goto :fail )
if not exist "%GATES%" ( echo HATA: GATES_V5.md bulunamadi: %GATES% & goto :fail )
if not exist "%ETABSEXE%" ( echo HATA: ETABS 22 kurulu degil: %ETABSEXE% & goto :fail )

rem --- ETABS surumu ---
set "EV="
for /f "usebackq delims=" %%V in (`powershell -NoProfile -Command "(Get-Item '%ETABSEXE%').VersionInfo.FileVersion"`) do set "EV=%%V"
echo ETABS.exe surumu: %EV%
if /I not "%EV%"=="%EXPECT_ETABS%" ( echo HATA: beklenen ETABS %EXPECT_ETABS%, bulunan %EV%. Durduruldu. & goto :fail )

rem --- SHA kontrolleri (kapilar dondurulmus olmali) ---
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

rem --- Acik ETABS sayisi: sadece bilgi, DURDURMAZ. Kosucu her turda KENDI ETABS ornegini baslatir.
rem --- Diger projelerin ETABS orneklerini KAPATMAYIN.
echo.
echo Not: Bu bilgisayarda baska ETABS ornekleri acik olabilir; V3 kendi ornegini acar, digerlerine dokunmaz.
tasklist /FI "IMAGENAME eq ETABS.exe" /NH

echo.
echo === V3 kosusu basliyor (10 tur; toplam yaklasik 45-50 dk) ===
call :run V3-1 "5,0,3,0,1,1,2,1,0,0,0,1" P00 0
call :run V3-1 "5,0,3,0,1,1,2,1,0,0,0,1" P75 0.75
call :run V3-2 "5,0,3,0,1,1,3,1,0,0,0,1" P00 0
call :run V3-2 "5,0,3,0,1,1,3,1,0,0,0,1" P75 0.75
call :run V3-3 "5,0,3,0,0,3,2,1,0,0,1,3" P00 0
call :run V3-3 "5,0,3,0,0,3,2,1,0,0,1,3" P75 0.75
call :run V3-4 "6,0,3,0,1,1,1,2,0,1,1,3" P00 0
call :run V3-4 "6,0,3,0,1,1,1,2,0,1,1,3" P75 0.75
call :run V3-5 "4,0,3,0,5,1,4,0,0,0,0,3" P00 0
call :run V3-5 "4,0,3,0,5,1,4,0,0,0,0,3" P75 0.75

echo.
echo === Bitti. Ozet ===
for %%D in (V3-1_P00 V3-1_P75 V3-2_P00 V3-2_P75 V3-3_P00 V3-3_P75 V3-4_P00 V3-4_P75 V3-5_P00 V3-5_P75) do (
  if exist "%OUT%\%%D\DONE" ( echo %%D : DONE ) else ( echo %%D : EKSIK/HATALI )
  for %%S in ("%OUT%\%%D\stderr.txt") do if exist %%S echo      stderr bayt: %%~zS
)
echo Cikti klasoru: %OUT%
echo Cikti klasorlerini ve bu pencerenin ekranini Claude'a bildirin.
goto :end

:run
rem %1=ad  %2=x  %3=P00/P75  %4=patllf
set "TAG=%~1_%~3"
set "D=%OUT%\%TAG%"
if exist "%D%\DONE" ( echo ATLANDI: %TAG% zaten DONE. Tekrar kosmak icin klasoru elle tasiyin. & exit /b 0 )
if not exist "%D%" mkdir "%D%"
echo [%TIME%] %TAG% basliyor (x=%~2, patllf=%~4)
"%EXE%" --mode dc --design "x:%~2" --patllf "%~4" --models G,W --tag "%TAG%" --gates "%GATES%" --out "%D%" --work "%WORKBASE%\%TAG%" > "%D%\stdout.txt" 2> "%D%\stderr.txt"
set "RC=%ERRORLEVEL%"
echo [%TIME%] %TAG% bitti, cikis kodu %RC%
echo exit code %RC% > "%D%\exitcode.txt"
if "%RC%"=="0" ( echo done> "%D%\DONE" ) else ( echo HATA: %TAG% basarisiz; DONE yazilmadi. Sonraki tura geciliyor. )
exit /b 0

:fail
echo.
echo Calistirma durduruldu. Hicbir V3 ciktisi uretilmedi.
:end
endlocal
pause
