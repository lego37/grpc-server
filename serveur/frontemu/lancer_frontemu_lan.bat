@echo off
rem ============================================================
rem  FrontEmu en mode LAN (2 joueurs)
rem
rem  Ce lanceur :
rem    - ecoute sur 0.0.0.0:10148 (joignable depuis un 2e PC)
rem    - annonce l'adresse IPv4 locale comme adresse de PARTIE
rem      (celle que les deux clients doivent joindre)
rem    - declare le didacticiel termine (sinon TUTO1/TUTO2 se relancent)
rem
rem  DEUX FACONS DE JOUER A DEUX :
rem
rem  A) Deux instances sur CE PC
rem      lancer_frontemu_lan.bat
rem      puis deux fois Battle Aces.exe SANS rien changer
rem      (les deux clients visent 127.0.0.1:10148 deja par -frontoverride)
rem      -> si le jeu refuse la 2e instance, utiliser la solution B.
rem
rem  B) Deux PC
rem      1. sur le PC hote : lancer_frontemu_lan.bat  (l'adresse s'affiche)
rem      2. sur le 2e PC : Battle Aces.exe -frontoverride <IP-du-PC-hote>:10148
rem         (+ pare-feu Windows : autoriser python.exe sur le port 10148)
rem
rem  DANS LE JEU (les deux clients) :
rem    menu principal -> "Partie personnalisee" -> mode 1v1
rem    le 2e client qui ouvre son salon REJOINT automatiquement celui du 1er
rem    (aucune invitation Steam n'est utilisee). L'hote voit le 2e joueur
rem    apparaitre, les deux se declarent prets, l'hote lance.
rem
rem  Les identites sont rendues distinctes par le serveur meme si les deux
rem  clients annoncent le meme steam_id (meme emulateur Steam) : sans ca les
rem  deux clients se croiraient joueur 1.
rem
rem  Arguments supplementaires possibles a la fin de la ligne, ex. :
rem    lancer_frontemu_lan.bat --no-ai
rem ============================================================
setlocal
cd /d "%~dp0"
set PY=C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe

rem --- adresse IPv4 locale (celle que le 2e PC doit joindre) -----------
set LANIP=
for /f "usebackq delims=" %%i in (`powershell -NoProfile -Command "(Get-NetIPAddress -AddressFamily IPv4 ^| Where-Object { $_.IPAddress -notlike '127.*' -and $_.IPAddress -notlike '169.254.*' } ^| Sort-Object -Property SkipAsSource,InterfaceMetric ^| Select-Object -First 1).IPAddress" 2^>nul`) do set LANIP=%%i
if "%LANIP%"=="" set LANIP=127.0.0.1

echo ============================================================
echo  FrontEmu LAN
echo    ecoute        : 0.0.0.0:10148
echo    adresse LAN   : %LANIP%
echo.
echo  1er PC : ce serveur (laisser cette fenetre ouverte)
echo  2e PC  : Battle Aces.exe -frontoverride %LANIP%:10148
echo  2 instances sur CE PC : rien a changer (127.0.0.1)
echo ============================================================
echo.

"%PY%" front_emu.py --port 10148 --bind 0.0.0.0 --game-address %LANIP% --game-port 10148 --pg-wins 99 --pg-items 5 --feature-flags 15 %*
echo.
echo (journal complet : %~dp0front_emu.log)
pause
