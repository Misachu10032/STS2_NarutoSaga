@echo off
rem Generates card art for every card in cards\card_prompts.json (6 images each).
rem Safe to close and re-run any time: finished cards are skipped.
rem Optional: run_card_batch.bat chidori kamui   -> only those cards
cd /d "%~dp0"
curl -s http://127.0.0.1:8188/system_stats >nul 2>&1
if errorlevel 1 (
  echo ComfyUI is not running - starting it...
  start "ComfyUI" start_comfyui.bat
  timeout /t 60
)
ComfyUI_windows_portable\python_embeded\python.exe batch_cards.py %*
pause
