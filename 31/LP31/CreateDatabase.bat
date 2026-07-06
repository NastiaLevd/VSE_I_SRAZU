@echo off
cd /d "%~dp0"

set SQL_SERVER=

for %%S in ("419-010" ".\SQLEXPRESS" "(localdb)\MSSQLLocalDB") do (
    sqlcmd -S %%~S -Q "SELECT 1" -b >nul 2>nul
    if not errorlevel 1 (
        set SQL_SERVER=%%~S
        goto server_found
    )
)

echo SQL Server was not found.
echo Tried: 419-010, .\SQLEXPRESS, (localdb)\MSSQLLocalDB
pause
exit /b 1

:server_found
echo Using SQL Server: %SQL_SERVER%
echo Creating database StudentPerformanceDatabaseFirstDb from Sql\CreateDatabase.sql
sqlcmd -S "%SQL_SERVER%" -i "Sql\CreateDatabase.sql" -b

if errorlevel 1 (
    echo.
    echo Database creation failed.
    echo Check that SQL Server and sqlcmd are installed.
    pause
    exit /b 1
)

echo.
echo Database StudentPerformanceDatabaseFirstDb is ready.
pause
exit /b 0
