@echo off
start "" /min powershell.exe -NoProfile -Command "for ($i=0; $i -lt 120; $i++) { try { $r=Invoke-WebRequest -UseBasicParsing -TimeoutSec 2 'http://127.0.0.1:5284'; if ($r.StatusCode -eq 200) { Start-Process 'http://127.0.0.1:5284'; break } } catch {} Start-Sleep -Seconds 1 }"
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File "%~dp0Yerelde-Baslat.ps1"
pause
