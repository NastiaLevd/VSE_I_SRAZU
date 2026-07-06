@echo off
setlocal
set "TEMP=%~dp0TEMP"
set "TMP=%~dp0TEMP"
set "NUGET_PACKAGES=%~dp0PROJECT\.packages"
if not exist "%TEMP%" mkdir "%TEMP%"

set "VS=%ProgramFiles%\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe"
if exist "%VS%" (
  start "" "%VS%" "%~dp0PROJECT\SportManager.sln"
) else (
  start "" "%~dp0PROJECT\SportManager.sln"
)
endlocal
