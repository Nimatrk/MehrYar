@echo off
cd /d "%~dp0"
powershell.exe -NoProfile -File "%~dp0Accept-MehrYar.ps1"
if errorlevel 1 echo Acceptance failed. Review the errors above.
pause
