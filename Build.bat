@echo off
setlocal
cd /d "%~dp0"

rem ---------------------------------------------------------------
rem  QuickBox - build script
rem  Requires .NET 10 SDK  (https://dotnet.microsoft.com/download)
rem  ASCII only on purpose: batch files must not depend on code page.
rem ---------------------------------------------------------------

where dotnet >nul 2>nul
if errorlevel 1 goto nodotnet

rem The exe is locked while QuickBox is running -> close it first.
rem Settings are saved instantly, nothing is lost.
taskkill /F /IM QuickBox.exe >nul 2>nul
ping -n 2 127.0.0.1 >nul

echo.
echo   Building QuickBox [Release] ...
echo.
dotnet build "App\QuickBox.csproj" -c Release -o "Run" --nologo
if errorlevel 1 goto failed

echo.
echo   [OK] Build finished
echo        exe    : %~dp0Run\QuickBox.exe
echo        data   : %~dp0Run\data.json
echo        icons  : %~dp0Run\icons
echo.
echo   Next time just double-click Start.bat
echo.
pause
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
echo   [x] Build failed. Read the error message above.
echo.
pause
exit /b 1
