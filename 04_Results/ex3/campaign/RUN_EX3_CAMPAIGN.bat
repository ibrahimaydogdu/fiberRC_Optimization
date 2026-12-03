@echo off
setlocal EnableExtensions
rem ===================================================================
rem O3 (3B 42 eleman) KAMPANYASI: YAKO / BTO / ATO / RAND x lifsiz / lifli
rem 30 kosu x 10000 FE; tohum 5001-5030 (seed0 = 5000); K2 acik (--noex 1), K4 kapali (--dd 0)
rem Hazirlayan: Claude Code, 2026-12-03 (IA onayi: "a ile devam, kampanyayi diger PC'de baslatacagim").
rem ETABS GEREKMEZ (yalniz FEM). Toplam 2,4 M FE; bu makinede olculen 0,0432 s/FE ile
rem --dop 2 icin yaklasik 14,4 saat (diger PC hizi OLCULMEDI). Kesintide ayni bat'i yeniden
rem calistirin: mevcut CSV atlanir, kalanlar kosulur. Makine UYUMAMALI, pencere kapatilmamali.
rem Dondurulmus ikili: 04_Results\ex3\v3c_ax\bin_ax (SHA listesi asagida; dondurma commit bcff70a4).
rem ===================================================================

set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "SRC=%ROOT%\04_Results\ex3\v3c_ax\bin_ax"
set "BIN=C:\ex3_campaign\bin"
set "OUT=%ROOT%\04_Results\ex3\campaign\out"
set "LOGS=%ROOT%\04_Results\ex3\campaign\logs"
set "DOP=2"
set "SEED0=5000"
set "RUNS=30"
set "FES=10000"

echo Proje koku: %ROOT%
echo Islemci sayisi: %NUMBER_OF_PROCESSORS%   --dop: %DOP% (degistirmek sonuclari degistirmez; yalniz sure. Cekirdeklerin yarisini asmayin)
if not exist "%SRC%\Ex3RunnerT3AX.exe" ( echo HATA: dondurulmus ikili bulunamadi: %SRC% & goto :fail )

rem --- ikiliyi yerel diske kopyala (Drive kilitlerinden kacin) ve SHA dogrula ---
if not exist "%BIN%" mkdir "%BIN%"
xcopy /Y /Q "%SRC%\*.*" "%BIN%\" >nul
set "FAIL=0"
call :chk Ex2Model.dll f7207d660edbf8f1542d2671bc0b9b33ee72d2ba83bc9f21cb122fcf23c666bb
call :chk Ex3Model.dll 0828f28fe8f91e9227ea211b805605fb2530d25c5554ff40fd02a3e181a23477
call :chk Ex3RunnerT3AX.exe 8bcc277ff906fab3dc1666d74f9f407553f648af8898e9238a6f76fa1b8362e1
call :chk FemCore.dll 8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8
call :chk FemRcModel.dll c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9
call :chk MathNet.Numerics.dll 85cbaa2c0a37b8d5517c33930027be26c53df056abc89bf6e7718693720ba254
call :chk RcCore.dll 14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef
call :chk System.ValueTuple.dll ad95c2b972a0bdd45513e26813ecd397b9cc557e66e9fe26ce5633a695c41d1a
if not "%FAIL%"=="0" ( echo HATA: ikili SHA dogrulanamadi. Durduruldu. & goto :fail )
echo Ikili SHA-256 listesi dogrulandi (8 dosya).

if not exist "%OUT%" mkdir "%OUT%"
if not exist "%LOGS%" mkdir "%LOGS%"
echo.
echo Plan: lifsiz (fibre 0) sonra lifli (fibre 1); her biri 4 yontem x %RUNS% kosu x %FES% FE.
echo Mevcut CSV dosyalari atlanir. Cikti: %OUT%
choice /c EH /m "Kampanya baslatilsin mi (E=evet, H=hayir)"
if errorlevel 2 ( echo Iptal edildi. & goto :end )

echo [%DATE% %TIME%] baslangic dop=%DOP% islemci=%NUMBER_OF_PROCESSORS% bilgisayar=%COMPUTERNAME% >> "%LOGS%\start_end.txt"
call :runfibre 0
call :runfibre 1
echo [%DATE% %TIME%] bitis >> "%LOGS%\start_end.txt"

echo.
echo === Ozet (beklenen: 240 CSV = 8 hucre x 30; 0 ERROR) ===
set "NC=0" & set "NE=0"
for /f %%N in ('dir /b "%OUT%\EX3_*.csv" 2^>nul ^| find /c /v ""') do set "NC=%%N"
for /f %%N in ('dir /b "%OUT%\*.ERROR.txt" 2^>nul ^| find /c /v ""') do set "NE=%%N"
echo CSV sayisi: %NC%   ERROR dosyasi: %NE%
for %%F in (0 1) do for %%S in ("%LOGS%\stderr_fibre%%F.txt") do echo stderr fibre%%F bayt: %%~zS
if "%NC%"=="240" ( echo TAMAM: 240/240. ) else ( echo EKSIK: %NC%/240. Ayni bat'i yeniden calistirin; kalanlar kosulur. )
echo Cikti ve bu ekrani Claude'a bildirin. Kampanya sonucu henuz bulgu degildir.
goto :end

:runfibre
rem %1 = 0 (lifsiz) / 1 (lifli)
echo [%TIME%] fibre %1 basliyor
"%BIN%\Ex3RunnerT3AX.exe" --method ALL --fibre %1 --runs %RUNS% --fes %FES% --seed0 %SEED0% --dop %DOP% --noex 1 --dd 0 --out "%OUT%" >> "%LOGS%\stdout_fibre%1.txt" 2>> "%LOGS%\stderr_fibre%1.txt"
echo [%TIME%] fibre %1 bitti, cikis kodu %ERRORLEVEL%
exit /b 0

:chk
rem %1=dosya %2=beklenen SHA
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%BIN%\%~1" SHA256`) do if not defined H set "H=%%H"
if /I "%H%"=="%~2" ( echo OK  %~1 ) else ( echo SHA UYUMSUZ %~1 beklenen %~2 bulunan %H% & set "FAIL=1" )
exit /b 0

:fail
echo.
echo Calistirma durduruldu. Kampanya baslamadi.
:end
endlocal
pause
