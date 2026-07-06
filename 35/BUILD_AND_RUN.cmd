@echo off
setlocal
set "TEMP=%~dp0TEMP"
set "TMP=%~dp0TEMP"
set "NUGET_PACKAGES=%~dp0PROJECT\.packages"
if not exist "%TEMP%" mkdir "%TEMP%"
cd /d "%~dp0PROJECT"

dotnet restore SportManager.sln --configfile NuGet.Config
if errorlevel 1 goto error
dotnet build SportManager.sln -c Debug --no-restore
if errorlevel 1 goto error
start "" "SportManager\bin\Debug\net9.0-windows\SportManager.exe"
exit /b 0

:error
echo.
echo BUILD FAILED. Use START_SPORT_MANAGER.cmd to run the ready application.
pause
exit /b 1
