@echo off
echo Starting StarCraft II...
start "" "C:\Program Files (x86)\StarCraft II\SC2_x64.exe"
timeout /t 5 /nobreak >nul
echo Injecting hack...
cd 1_Injector\bin\Release
SC2Injector.exe
pause
