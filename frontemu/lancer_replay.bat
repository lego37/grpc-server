@echo off
rem ============================================================
rem  Lance un replay Battle Aces (build 37822)
rem
rem  Usage :  lancer_replay.bat
rem           lancer_replay.bat "C:\chemin\vers\fichier.rep"
rem
rem  Prerequis : FrontEmu doit tourner (login obligatoire avant que le
rem  jeu n'evalue les variables de replay).
rem
rem  Le .rep est copie dans
rem    Battle Aces_Data\StreamingAssets\SmokeTestReplay\
rem  le jeu est lance via SmartSteamLoader, puis un petit patch Frida
rem  force l'etat "RGameReplaySmokeTestState" (les options -replayfiles
rem  de la ligne de commande sont inertes dans ce build).
rem ============================================================
cd /d "%~dp0"
set PY=C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe
"%PY%" replay_launch.py %*
echo.
pause
