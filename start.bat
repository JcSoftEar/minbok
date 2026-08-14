@echo off
setlocal enabledelayedexpansion

cd /d "%~dp0"

set "CHOICES="

if "%~1"=="" (
  echo.
  echo   MinBok Launcher
  echo   ============
  echo   1 = API Backend         dotnet run
  echo   2 = Tenant Frontend     npm run dev
  echo   3 = MiniApp H5          npm run dev:h5
  echo   4 = Admin Frontend      npm run dev
  echo.
  echo   Usage:
  echo     start.bat 1 2 3        separate args
  echo     start.bat 123          concatenated
  echo     start.bat 1,2,3        comma separated
  echo.
  set /p "CHOICES=Enter app numbers: "
) else (
  set "CHOICES=%*"
)

if "!CHOICES!"=="" (
  echo No app selected
  pause
  exit /b 1
)

set "CHOICES=!CHOICES:,=!"
set "CHOICES=!CHOICES: =!"

echo Starting: !CHOICES!
echo.

set "STARTED=0"
set "IDX=0"

:loop
call set "CH=%%CHOICES:~!IDX!,1%%"
if "!CH!"=="" goto :done
call :launch "!CH!"
set /a IDX+=1
goto :loop

:done
if "!STARTED!"=="0" (
  echo No valid app number recognized
  pause
)
exit /b 0


:launch
set "KEY=%~1"
if "%KEY%"=="1" (
  echo [1] API Backend
  start "MinBok API" cmd /k "cd /d %~dp0backend\MinBok && dotnet run"
  set "STARTED=1"
  exit /b 0
)
if "%KEY%"=="2" (
  echo [2] Tenant Frontend
  start "Tenant Frontend" cmd /k "cd /d %~dp0frontend-tenant && npm run dev"
  set "STARTED=1"
  exit /b 0
)
if "%KEY%"=="3" (
  echo [3] MiniApp H5
  start "MiniApp H5" cmd /k "cd /d %~dp0minbok-miniapp && npm run dev:h5"
  set "STARTED=1"
  exit /b 0
)
if "%KEY%"=="4" (
  echo [4] Admin Frontend
  start "Admin Frontend" cmd /k "cd /d %~dp0frontend && npm run dev"
  set "STARTED=1"
  exit /b 0
)
echo Skip unknown number: %KEY%
exit /b 0
