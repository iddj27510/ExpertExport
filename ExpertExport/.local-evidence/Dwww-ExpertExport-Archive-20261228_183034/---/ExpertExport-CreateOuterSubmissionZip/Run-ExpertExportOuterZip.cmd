@echo off
setlocal
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Create-OuterSubmissionZip.ps1"
echo.
pause
