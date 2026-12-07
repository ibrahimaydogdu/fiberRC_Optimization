@echo off
setlocal EnableExtensions
rem ===================================================================
rem V3 kolon el hesabi, Adim 0: ETABS TEK-KOLON turu (71 vaka)
rem Hazirlayan: Claude Code, 2026-12-06. Analizler baska bilgisayarda kosulur.
rem Bu dosya 04_Results\ex3\v3_plan\ klasorunde calisir; proje kokunu kendi konumundan bulur (v3_plan -> ex3 -> 04_Results -> kok).
rem Gereken: ETABS 22.6.0.4035, proje klasorunun tamami (program_work\EtabsColSingle ve EtabsEx3De_dll\t dahil).
rem ONKAYIT: 04_Results\ex3\v3_plan\handcalc\V3_HANDCALC_REPORT.md Bolum 6 (ETABS sonucundan once yazildi). Vaka listesi DONDURULDU (SHA asagida).
rem Arac ETABS ile DAHA ONCE DENENMEDI: once smoke testi (vaka 4) yapilir; geri okunan kuvvet = girilen degilse DURUN ve bildirin.
rem Hicbir vaka ETABS sonucuna gore degistirilmez. Diger projelerin ETABS orneklerini KAPATMAYIN (arac kendi ornegini acar).
rem ===================================================================

set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "TOOLDIR=%ROOT%\03_Code_Execution\program_work\EtabsColSingle"
set "EXE=%TOOLDIR%\bin\Release\net472\EtabsColSingle.exe"
set "CASES=%ROOT%\04_Results\ex3\v3_plan\handcalc\etabs_single_column_cases.csv"
set "OUTBASE=%ROOT%\04_Results\ex3\v3_plan\colsingle"
set "ETABSEXE=C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe"
set "WORKBASE=C:\etabs_colsingle"
set "EXPECT_ETABS=22.6.0.4035"
set "EXPECT_CASES=fd75cb1dfd042dac3c61b18e9f955e287635951920c5f4d541f5d47b0a51e929"

echo Proje koku: %ROOT%
if not exist "%CASES%" ( echo HATA: vaka listesi bulunamadi: %CASES% & goto :fail )
if not exist "%ETABSEXE%" ( echo HATA: ETABS 22 kurulu degil: %ETABSEXE% & goto :fail )

rem --- ETABS surumu ---
set "EV="
for /f "usebackq delims=" %%V in (`powershell -NoProfile -Command "(Get-Item '%ETABSEXE%').VersionInfo.FileVersion"`) do set "EV=%%V"
echo ETABS.exe surumu: %EV%
if /I not "%EV%"=="%EXPECT_ETABS%" ( echo HATA: beklenen ETABS %EXPECT_ETABS%, bulunan %EV%. Durduruldu. & goto :fail )

rem --- vaka listesi SHA (donmus olmali) ---
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%CASES%" SHA256`) do if not defined H set "H=%%H"
echo Vaka listesi SHA-256: %H%
if "%H%"=="" ( echo HATA: SHA hesaplanamadi. Durduruldu. & goto :fail )
if /I not "%H%"=="%EXPECT_CASES%" ( echo HATA: vaka listesi degismis - beklenen %EXPECT_CASES%. Durduruldu. & goto :fail )

rem --- arac yoksa derle (ETABS 22 ETABSv1.dll gerekir) ---
if not exist "%EXE%" (
  echo EtabsColSingle.exe yok; derleniyor...
  pushd "%TOOLDIR%"
  dotnet build -c Release
  popd
)
if not exist "%EXE%" ( echo HATA: EtabsColSingle.exe bulunamadi/derlenemedi: %EXE% & goto :fail )
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%EXE%" SHA256`) do if not defined H set "H=%%H"
echo EtabsColSingle.exe SHA-256: %H% (bilgi; kayda gecer, yeniden derlemede degisebilir)

echo.
echo Not: Bu bilgisayarda baska ETABS ornekleri acik olabilir; arac kendi ornegini acar, digerlerine dokunmaz.
tasklist /FI "IMAGENAME eq ETABS.exe" /NH

echo.
echo === ADIM 1: smoke testi (vaka 4; yaklasik 1-2 dk) ===
"%EXE%" --cases "%CASES%" --ids 4 --out "%OUTBASE%\smoke" --work "%WORKBASE%\smoke" --lu 1.0 --sdc 1
if errorlevel 1 ( echo HATA: smoke testi basarisiz. & goto :fail )
echo.
echo Smoke testi bitti. Kontrol edin: %OUTBASE%\smoke\console_colsingle.txt
echo   - "ETABS ERROR" satiri OLMAMALI
echo   - FEM-KUVVET satirlarinda P = -368.686 (basinc), M3 = 46.221 kN.m (M2 = 0) okunmali (girilen = okunan)
echo   - ETABS-OZET ratio satiri gelmeli (beklenen mertebe 0.5-0.6; bu bir on kayit degildir)
echo.
choice /C EH /M "Smoke testi uygun, 71 vakalik tam tur baslatilsin mi"
if errorlevel 2 ( echo Tam tur BASLATILMADI. & goto :end )

echo.
echo === ADIM 2: tam tur (71 vaka; yaklasik 20-40 dk) ===
"%EXE%" --cases "%CASES%" --out "%OUTBASE%\full" --work "%WORKBASE%\full" --lu 1.0 --sdc 1
if errorlevel 1 ( echo HATA: tam tur hata ile bitti; %OUTBASE%\full\console_colsingle.txt dosyasini kontrol edin. & goto :fail )
echo.
echo BITTI. Sonuclar: %OUTBASE%\full\etabs_single_col_results.csv, etabs_single_col_tables.csv, console_colsingle.txt
echo Bu klasoru (colsingle\) proje klasorune geri tasiyin / Gemini commit etsin; yorumlama Claude Code + Critic + IA onayi ile.
goto :end

:fail
echo.
echo *** DURDURULDU ***
pause
exit /b 1

:end
pause
endlocal
