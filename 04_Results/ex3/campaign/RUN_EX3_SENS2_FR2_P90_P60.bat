@echo off
setlocal EnableExtensions
rem ===================================================================
rem O3 fR x2 icin 90 ve 60 TL/kg EK DUYARLILIK (sens2; ek materyal; ana seri DEGIL). IA onayi BEKLER: yeni kosu; baslatmadan once IA onayi gerekir.
rem Hazirlayan: Claude Code, 2026-12-05. IA onayi YOK: bu yeni kosudur; calistirmadan once IA onayi alinmali.
rem Ayni dondurulmus ikili (Ex3RunnerT3AX, SHA listesi), ayni parametreler (--noex 1 --dd 0 --fes 10000 --dop 2),
rem yalniz: ATO, lifli (--fibre 1), 10 kosu (--seed0 5000: tohum 5001-5010), fiyat {90,60} TL/kg x fR olcegi 2.0 = 2 ayar x 10 = 20 kosu.
rem Ciktilar AYRI klasore: 04_Results\ex3\campaign\sens2\out (ana kampanya out\ klasorune YAZILMAZ). Mevcut CSV atlanir (devam edilebilir).
rem Tahmini sure: ~1,5 saat (dop 2; ana kampanyada lifli ATO ~540 s/kosu). Gunlukler YEREL diske, sonda sens2\logs'a kopyalanir.
rem ONKOSUL: Ex3RunnerT3AX.exe calismiyor olmali (ana kampanya / devam bat'i bitmis).
rem Sonuc betimseldir; bulgu degildir; Critic + IA onayi olmadan makaleye girmez.
rem ===================================================================

set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "SRC=%ROOT%\04_Results\ex3\v3c_ax\bin_ax"
set "BIN=C:\ex3_campaign\bin"
set "OUT=%ROOT%\04_Results\ex3\campaign\sens2\out"
set "LOGS=C:\ex3_campaign\logs_sens2"
set "LOGS_DRIVE=%ROOT%\04_Results\ex3\campaign\sens2\logs"
set "DOP=2"
set "SEED0=5000"
set "RUNS=10"
set "FES=10000"

echo Proje koku: %ROOT%
echo Islemci sayisi: %NUMBER_OF_PROCESSORS%   --dop: %DOP% (degistirmek sonuclari degistirmez; yalniz sure. Cekirdeklerin yarisini asmayin)
if not exist "%SRC%\Ex3RunnerT3AX.exe" ( echo HATA: dondurulmus ikili bulunamadi: %SRC% & goto :fail )

tasklist /FI "IMAGENAME eq Ex3RunnerT3AX.exe" /NH 2>nul | find /I "Ex3RunnerT3AX.exe" >nul && ( echo HATA: Ex3RunnerT3AX.exe hala calisiyor. Once bitmesini bekleyin. & goto :fail )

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
echo Plan: ATO lifli, fiyat {90,60} TL/kg x fR 2.0, her ayarda %RUNS% kosu x %FES% FE = 20 kosu (~1,5 saat).
echo Cikti: %OUT%   (mevcut CSV atlanir)
choice /c EH /m "Duyarlilik kosulari baslatilsin mi (E=evet, H=hayir)"
if errorlevel 2 ( echo Iptal edildi. & goto :end )

echo [%DATE% %TIME%] baslangic dop=%DOP% islemci=%NUMBER_OF_PROCESSORS% bilgisayar=%COMPUTERNAME% >> "%LOGS%\start_end_sens2.txt"
for %%F in (2.0) do (
  for %%P in (90 60) do call :runcfg %%F %%P
)
echo [%DATE% %TIME%] bitis >> "%LOGS%\start_end_sens2.txt"

echo.
echo === Ozet (beklenen: 20 CSV) ===
set "NC=0" & set "NE=0"
for /f %%N in ('dir /b "%OUT%\EX3_*.csv" 2^>nul ^| find /c /v ""') do set "NC=%%N"
for /f %%N in ('dir /b "%OUT%\*.ERROR.txt" 2^>nul ^| find /c /v ""') do set "NE=%%N"
echo CSV: %NC%/20   ERROR dosyasi: %NE%
xcopy /Y /Q "%LOGS%\*.*" "%LOGS_DRIVE%\" >nul 2>nul
if not exist "%LOGS_DRIVE%" mkdir "%LOGS_DRIVE%" & xcopy /Y /Q "%LOGS%\*.*" "%LOGS_DRIVE%\" >nul
if "%NC%"=="20" ( echo TAMAM: 20/20. ) else ( echo EKSIK: %NC%/20. Ayni bat'i yeniden calistirin. )
echo Ekrani Claude'a bildirin. Sonuc betimseldir; bulgu degildir.
goto :end

:runcfg
rem %1 = fR olcegi, %2 = lif fiyati (TL/kg)
echo [%TIME%] fR %1 fiyat %2 basliyor
"%BIN%\Ex3RunnerT3AX.exe" --method ATO --fibre 1 --fr %1 --fibreprice %2 --runs %RUNS% --fes %FES% --seed0 %SEED0% --dop %DOP% --noex 1 --dd 0 --out "%OUT%" >> "%LOGS%\stdout_fr%1_fp%2.txt" 2>> "%LOGS%\stderr_fr%1_fp%2.txt"
echo [%TIME%] fR %1 fiyat %2 bitti, cikis kodu %ERRORLEVEL%
exit /b 0

:chk
rem %1=dosya %2=beklenen SHA
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%BIN%\%~1" SHA256`) do if not defined H set "H=%%H"
if /I "%H%"=="%~2" ( echo OK  %~1 ) else ( echo SHA UYUMSUZ %~1 beklenen %~2 bulunan %H% & set "FAIL=1" )
exit /b 0

:fail
echo.
echo Calistirma durduruldu. Kosular baslamadi.
:end
endlocal
pause
