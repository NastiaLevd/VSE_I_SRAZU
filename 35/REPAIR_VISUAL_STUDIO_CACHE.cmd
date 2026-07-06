@echo off
echo Close Visual Studio before continuing.
pause
taskkill /IM devenv.exe /F >nul 2>nul
for /d %%D in ("%LOCALAPPDATA%\Microsoft\VisualStudio\17.0_*") do (
  if exist "%%~fD\ComponentModelCache" rd /s /q "%%~fD\ComponentModelCache"
)
set "VS=%ProgramFiles%\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe"
if exist "%VS%" "%VS%" /ResetSkipPkgs
echo Visual Studio cache reset completed.
pause
