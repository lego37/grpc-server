@echo off
rem ============================================================
rem  Lanceur unifie Battle Aces (client retail + FrontEmu + Steam)
rem
rem  Usage :
rem    lancer_battle_aces.bat
rem    lancer_battle_aces.bat -ServeurSeul
rem    lancer_battle_aces.bat -Replay dernier
rem    lancer_battle_aces.bat -Replay "C:\chemin\mon.rep"
rem    lancer_battle_aces.bat -Stop
rem
rem  Voir l'en-tete de lancer_battle_aces.ps1 pour le detail.
rem ============================================================
setlocal
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0lancer_battle_aces.ps1" %*
if errorlevel 1 (
    echo.
    pause
)
endlocal
