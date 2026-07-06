@echo off
cd /d "%~dp0"

echo Restoring EF Core command line tool...
dotnet tool restore
if errorlevel 1 goto error

echo Creating or updating LocalDB database...
dotnet ef database update
if errorlevel 1 goto error

echo.
echo Database StudentPerformanceCodeFirstDb is ready.
echo The app tries SQL Servers in this order: 419-010, .\SQLEXPRESS, (localdb)\MSSQLLocalDB.
pause
exit /b 0

:error
echo.
echo Failed to create database.
echo Check that .NET 8 SDK, Visual Studio and SQL Server LocalDB are installed.
pause
exit /b 1
