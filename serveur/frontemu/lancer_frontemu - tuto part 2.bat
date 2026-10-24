@echo off
rem ============================================================
rem  Lance le FrontEmu (serveur front maison) pour Battle Aces
rem  Usage :  lancer_frontemu.bat
rem           lancer_frontemu.bat --game-address 192.168.1.42
rem ============================================================
cd /d "%~dp0"
set PY=C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe
"%PY%" front_emu.py --port 10148 --bind 0.0.0.0 --game-address 127.0.0.1 --game-port 10148 --feature-flags 2 %*
echo.
echo (journal complet : %~dp0front_emu.log)
pause
