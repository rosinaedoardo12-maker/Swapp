@echo off
setlocal
cd /d "%~dp0"
echo Rimozione di Swapp in corso...
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -Command ^
  "$ErrorActionPreference='Stop';" ^
  "$target = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Programs\Swapp';" ^
  "$exe = Join-Path $target 'Swapp.exe';" ^
  "if (Test-Path -LiteralPath $exe -PathType Leaf) { foreach ($action in '--stop','--disable-startup','--remove-shortcuts','--remove-context-menu') { Start-Process -FilePath $exe -ArgumentList $action -Wait }; Start-Sleep -Milliseconds 700 };" ^
  "$desktopLnk = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'Swapp.lnk';" ^
  "$startLnk = Join-Path ([Environment]::GetFolderPath('StartMenu')) 'Programs\Swapp.lnk';" ^
  "Remove-Item -LiteralPath $desktopLnk,$startLnk -Force -ErrorAction SilentlyContinue;" ^
  "$pandoc = Join-Path $target 'tools\pandoc.exe';" ^
  "$keep = Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'Swapp\Engines\pandoc';" ^
  "if ((Test-Path -LiteralPath $pandoc) -and -not (Test-Path -LiteralPath (Join-Path $keep 'pandoc.exe'))) { New-Item -ItemType Directory -Force -Path $keep | Out-Null; Move-Item -LiteralPath $pandoc -Destination $keep; $notice = Join-Path $target 'licenses\pandoc'; if (Test-Path -LiteralPath $notice) { Copy-Item -LiteralPath $notice -Destination (Join-Path $keep 'licenses') -Recurse -Force } };" ^
  "if (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Recurse -Force };" ^
  "Write-Host 'Swapp disinstallato con successo.' -ForegroundColor Green"
if errorlevel 1 (
  echo.
  echo [ERRORE] Impossibile rimuovere tutti i file: chiudi prima Swapp dall'icona vicino all'orologio e riprova.
  pause
  exit /b 1
)
echo.
pause
