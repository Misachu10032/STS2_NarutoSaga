@echo off
rem Card-art job queue: starts ComfyUI if needed, then works through jobs\pending\*.json.
rem Progress: jobs\status.txt and jobs\queue.log. Results: <card folder>\_<prefix>_sheet.jpg
cd /d %~dp0
curl -s -m 3 http://127.0.0.1:8188/queue >nul 2>&1
if errorlevel 1 (
  echo Starting ComfyUI...
  start "ComfyUI" /min cmd /c start_comfyui.bat
  timeout /t 60 /nobreak >nul
)
ComfyUI_windows_portable\python_embeded\python.exe -u run_queue.py %*
pause
