@echo off
rem ============================================================
rem  Joue un replay Battle Aces (build 37822)
rem
rem  Usage :  lancer_replay.bat
rem           lancer_replay.bat "C:\...\mon.rep"
rem
rem  Ce fichier ne passe PLUS par SmartSteamLoader : il delegue au
rem  lanceur unifie, qui repare le registre Steam, demarre FrontEmu,
rem  copie le .rep dans StreamingAssets\SmokeTestReplay et applique
rem  le patch Frida (replay_patch.mjs).
rem
rem  Sans argument : le replay le plus recent de AutoSaveReplays.
rem ============================================================
setlocal
cd /d "%~dp0"
set "REP=%~1"
if "%REP%"=="" set "REP=dernier"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0lancer_battle_aces.ps1" -Replay "%REP%"
echo.
if errorlevel 1 pause
endlocal
