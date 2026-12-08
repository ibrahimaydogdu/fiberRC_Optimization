@echo off
setlocal
rem V3-4 H1-H3 kolonlari: ETABS PMM zarfi kuvvetleri (V2f yontemi; EtabsEx3Dg --mode t2diag --colelem). ETABS 22 gerekli. Cikti: pmm_h\H1, H2, H3
set "HERE=%~dp0"
for %%I in ("%HERE%..\..\..") do set "ROOT=%%~fI"
set "EXE=%ROOT%\03_Code_Execution\program_work\EtabsEx3Dg\bin\Release\net472\EtabsEx3Dg.exe"
set "OUT=%ROOT%\04_Results\ex3\v3_plan\pmm_h"
set "WORKBASE=C:\etabs_v3_work\pmm_h"
set "X=x:6,0,3,0,1,1,1,2,0,1,1,3"
set "ETABSEXE=C:\Program Files\Computers and Structures\ETABS 22\ETABS.exe"
if not exist "%EXE%" ( echo HATA: EtabsEx3Dg.exe yok: %EXE% & goto :fail )
if not exist "%ETABSEXE%" ( echo HATA: ETABS 22 kurulu degil & goto :fail )
set "H="
for /f "usebackq skip=1 delims=" %%H in (`certutil -hashfile "%EXE%" SHA256`) do if not defined H set "H=%%H"
echo EtabsEx3Dg.exe SHA-256: %H%
echo Beklenen EtabsEx3Dg.exe SHA-256: 81ca0b5be60f393c824dbddf5e195a6b35c16fbbaaad49cd9c82c4b40f3fa583
tasklist /FI "IMAGENAME eq ETABS.exe" /NH
echo Baska projenin ETABS ornegini KAPATMAYIN. Devam icin bir tusa basin.
pause
call :one H1 E10 G13
call :one H2 E5 G01
call :one H3 E15 G11
echo.
echo Bitti. Kontrol: her console_*.txt icinde "DIAG-D ETABS-OZET" satirinda (findstr /C:"ratio" console*.txt) ratio H1 0.4242, H2 0.4296, H3 0.5627 olmali.
echo %OUT% klasorunu geri gonderin.
goto :end
:one
if exist "%OUT%\%1\DONE" ( echo %1 zaten tamam & goto :eof )
if not exist "%OUT%\%1" mkdir "%OUT%\%1"
echo === %1: kolon %2 kombinasyon %3
"%EXE%" --mode t2diag --design "%X%" --tag "V3-4_P00_%1" --sdc 1 --patllf 0 --combos %3 --beamdiag 0 --colelem %2 --colcombo %3 --out "%OUT%\%1" --work "%WORKBASE%\%1" > "%OUT%\%1\stdout.txt" 2> "%OUT%\%1\stderr.txt"
set "RC=%ERRORLEVEL%"
echo exit code %RC% > "%OUT%\%1\exitcode.txt"
if "%RC%"=="0" ( echo done> "%OUT%\%1\DONE" ) else ( echo HATA: %1 basarisiz; DONE yazilmadi. Yeniden calistirinca bu kolon tekrar denenir. )
goto :eof
:fail
echo DURDURULDU.
:end
pause
