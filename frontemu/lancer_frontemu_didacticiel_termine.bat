@echo off
rem ============================================================
rem  FrontEmu avec DIDACTICIEL DECLARE TERMINE
rem
rem  Le didacticiel de Battle Aces avance par statistiques de
rem  compte ("Proving Grounds" : victoires), pas par simple
rem  drapeau. On sert donc :
rem    --pg-wins 99   : stats 18/19/20 (PG gagnees/jouees, parties
rem                     FTUE) = 99 -> niveau maximum atteint
rem    --pg-items 5   : config de 5 niveaux cotes serveur (le vrai
rem                     serveur fournit cette config ; sans elle le
rem                     client voit 0 niveau)
rem    --feature-flags 15 : drapeaux PROVING_GROUNDS|TUTORIAL01|
rem                     TUTORIAL02|ONBOARDING termines
rem
rem  Objectif : passer le controle client
rem    "[Account] - Checking to see if completed Tutorial: True"
rem  puis arriver au menu principal normal (parties classiques /
rem  personnalisees) au lieu de relancer TUTO1/TUTO2.
rem
rem  Le reste des arguments peut etre ajoute a la ligne de commande,
rem  ex. :  lancer_frontemu_didacticiel_termine.bat --game-address 192.168.1.42
rem ============================================================
cd /d "%~dp0"
set PY=C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe
"%PY%" front_emu.py --port 10148 --bind 0.0.0.0 --game-address 127.0.0.1 --game-port 10148 --pg-wins 99 --pg-items 5 --feature-flags 15 %*
echo.
echo (journal complet : %~dp0front_emu.log)
pause
