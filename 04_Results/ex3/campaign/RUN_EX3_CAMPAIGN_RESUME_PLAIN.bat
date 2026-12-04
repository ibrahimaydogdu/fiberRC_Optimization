@echo off
setlocal EnableExtensions
rem ===================================================================
rem O3 KAMPANYASI: EKSIK LIFSIZ KOSULAR icin DEVAM bat'i (--fibre 0 YALNIZ)
rem Hazirlayan: Claude Code, 2026-12-04 (IA istegi: kalan lifsiz analizler icin ayri bat,
rem tum analiz bitince calistirilacak). Ana bat'in (RUN_EX3_CAMPAIGN.bat) AYNI komutu,
rem AYNI ikili, AYNI parametreler (--seed0 5000 --runs 30 --fes 10000 --dop 2 --noex 1 --dd 0).
rem Fark: yalniz lifsiz tur; mevcut CSV atlanir; gunlukler YEREL diske yazilir (Drive
rem kesintisi 12-04 ~02:03'te gunluk yazimini bozmustu) ve sonda campaign\logs'a kopyalanir.
rem ONKOSUL: ana kampanya (lifli tur) BITMIS olmali; Ex3RunnerT3AX.exe calisirken bu bat baslamaz.
rem Beklenen eksikler: lifsiz BTO run24-30 (7) ve RAND run25-30 (6) = 13 kosu.
rem ===================================================================

set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "SRC=%ROOT%\04_Results\ex3\v3c_ax\bin_ax"
set "BIN=C:\ex3_campaign\bin"
set "OUT=%ROOT%\04_Results\ex3\campaign\out"
set "LOGS=C:\ex3_campaign\logs_resume_plain"
set "LOGS_DRIVE=%ROOT%\04_Results\ex3\campaign\logs"
set "DOP=2"
set "SEED0=5000"
set "RUNS=30"
set "FES=10000"

echo Proje koku: %ROOT%
echo Islemci sayisi: %NUMBER_OF_PROCESSORS%   --dop: %DOP% (degistirmek sonuclari degistirmez; yalniz sure. Cekirdeklerin yarisini asmayin)
if not exist "%SRC%\Ex3RunnerT3AX.exe" ( echo HATA: dondurulmus ikili bulunamadi: %SRC% & goto :fail )

tasklist /FI "IMAGENAME eq Ex3RunnerT3AX.exe" /NH 2>nul | find /I "Ex3RunnerT3AX.exe" >nul && ( echo HATA: Ex3RunnerT3AX.exe hala calisiyor. Ana kampanya bitmeden bu bat baslatilmaz. & goto :fail )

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
echo Plan: YALNIZ lifsiz (fibre 0), 4 yontem x %RUNS% kosu x %FES% FE; mevcut CSV atlanir (beklenen yapilacak: 13 kosu).
echo Mevcut CSV dosyalari atlanir. Cikti: %OUT%
choice /c EH /m "Kampanya baslatilsin mi (E=evet, H=hayir)"
if errorlevel 2 ( echo Iptal edildi. & goto :end )

echo [%DATE% %TIME%] baslangic dop=%DOP% islemci=%NUMBER_OF_PROCESSORS% bilgisayar=%COMPUTERNAME% >> "%LOGS%\start_end_resume_plain.txt"
call :runfibre 0
echo [%DATE% %TIME%] bitis >> "%LOGS%\start_end_resume_plain.txt"

echo.
echo === Ozet (beklenen: lifsiz 120 CSV; ana kampanya bittiyse toplam 240) ===
set "NP=0" & set "NC=0" & set "NE=0"
for /f %%N in ('dir /b "%OUT%\EX3_*_plain_*.csv" 2^>nul ^| find /c /v ""') do set "NP=%%N"
for /f %%N in ('dir /b "%OUT%\EX3_*.csv" 2^>nul ^| find /c /v ""') do set "NC=%%N"
for /f %%N in ('dir /b "%OUT%\*.ERROR.txt" 2^>nul ^| find /c /v ""') do set "NE=%%N"
echo Lifsiz CSV: %NP%/120   Toplam CSV: %NC%/240   ERROR dosyasi: %NE%
for %%S in ("%LOGS%\stderr_fibre0_resume.txt") do echo stderr bayt: %%~zS
xcopy /Y /Q "%LOGS%\*.*" "%LOGS_DRIVE%\" >nul
if "%NP%"=="120" ( echo TAMAM: lifsiz 120/120. ) else ( echo EKSIK: lifsiz %NP%/120. Ayni bat'i yeniden calistirin. )
echo Ekrani Claude'a bildirin. Kampanya sonucu henuz bulgu degildir.
goto :end

:runfibre
rem %1 = 0 (lifsiz) / 1 (lifli)
echo [%TIME%] fibre %1 basliyor
"%BIN%\Ex3RunnerT3AX.exe" --method ALL --fibre %1 --runs %RUNS% --fes %FES% --seed0 %SEED0% --dop %DOP% --noex 1 --dd 0 --out "%OUT%" >> "%LOGS%\stdout_fibre%1_resume.txt" 2>> "%LOGS%\stderr_fibre%1_resume.txt"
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
