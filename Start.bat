@echo off
setlocal
cd /d "%~dp0"

rem ---------------------------------------------------------------
rem  QuickBox - launcher
rem  Builds once if needed, then starts the app and exits at once.
rem ---------------------------------------------------------------

set "EXE=%~dp0Run\QuickBox.exe"

if exist "%EXE%" goto run

echo.
echo   First run - building QuickBox ...
echo.
where dotnet >nul 2>nul
if errorlevel 1 goto nodotnet
dotnet build "App\QuickBox.csproj" -c Release -o "Run" --nologo
if errorlevel 1 goto failed
if not exist "%EXE%" goto failed

:run
start "" "%EXE%"
exit /b 0

:nodotnet
echo.
echo   [x] "dotnet" was not found.
echo       Install the .NET 10 SDK first:
echo       https://dotnet.microsoft.com/download
echo.
pause
exit /b 1

:failed
echo.
echo   [x] Build failed. Double-click Build.bat to see the details.
echo.
pause
exit /b 1
