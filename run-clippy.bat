@echo off
setlocal

set "CLIPPY_PROJECT=%~dp0ClippyPlus.App\ClippyPlus.App.csproj"
set "CLIPPY_OUTPUT=%~dp0ClippyPlus.App\bin\Release\net10.0"
set "CLIPPY_EXE=%CLIPPY_OUTPUT%\ClippyPlus.App.exe"

tasklist /FI "IMAGENAME eq ClippyPlus.App.exe" /NH | findstr /I /B /L /C:"ClippyPlus.App.exe" >nul
if not errorlevel 1 (
    echo ClippyPlus is already running. Exit it from the tray, then run this script again.
    pause
    exit /b 1
)

echo Building ClippyPlus from current source...
dotnet build "%CLIPPY_PROJECT%" -c Release -o "%CLIPPY_OUTPUT%" --no-incremental --disable-build-servers
if errorlevel 1 (
    echo.
    echo Build failed.
    pause
    exit /b 1
)

if not exist "%CLIPPY_EXE%" (
    echo Build output not found at "%CLIPPY_EXE%".
    pause
    exit /b 1
)

echo.
echo Starting ClippyPlus...
start "ClippyPlus" /D "%CLIPPY_OUTPUT%" "%CLIPPY_EXE%"
if errorlevel 1 (
    echo Could not start ClippyPlus.
    pause
    exit /b 1
)

exit /b 0
