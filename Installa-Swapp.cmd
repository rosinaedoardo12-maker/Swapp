@echo off
setlocal
cd /d "%~dp0"
title Installazione di Swapp
echo.
echo  === Swapp: installazione ===
echo.

rem Serve il .NET SDK 10 (o successivo) per compilare Swapp da questo codice sorgente.
where dotnet >nul 2>&1
if errorlevel 1 goto nosdk
dotnet --list-sdks | findstr /r /c:"^1[0-9]\." >nul
if errorlevel 1 goto nosdk

echo [1/2] Compilo Swapp (la prima volta richiede qualche minuto)...
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Build.ps1"
if errorlevel 1 goto fail

echo.
echo [2/2] Installo Swapp per il tuo utente...
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Install.ps1"
if errorlevel 1 goto fail

echo.
echo [OK] Swapp e installato e avviato. Lo trovi anche sul Desktop e nel Menu Start.
pause
exit /b 0

:nosdk
echo Per installare Swapp da questo codice serve il .NET SDK 10 (gratuito, di Microsoft).
echo.
where winget >nul 2>&1
if errorlevel 1 goto manual
choice /c SN /m "Vuoi che lo installi ora con winget (S = si, N = no)"
if errorlevel 2 goto manual
winget install --id Microsoft.DotNet.SDK.10 -e --accept-package-agreements --accept-source-agreements
echo.
echo Fatto. CHIUDI questa finestra e riapri Installa-Swapp.cmd per continuare.
pause
exit /b 0

:manual
echo Scaricalo da: https://dotnet.microsoft.com/download/dotnet/10.0
echo Poi riapri Installa-Swapp.cmd.
start "" "https://dotnet.microsoft.com/download/dotnet/10.0"
pause
exit /b 1

:fail
echo.
echo [ERRORE] Installazione non completata. Controlla il messaggio sopra.
echo Se Swapp e aperto, chiudilo dall'icona nell'area di notifica e riprova.
pause
exit /b 1
