@echo off
rem ============================================================
rem  Deblocage TOTAL (unites + cosmetiques) via Frida, en plus
rem  de la trace protocole.
rem    - AccountService.GetUnitUnlockedFlags -> 0xF
rem      (Cheat|Free|Owned|InRotation)
rem    - SteamInventory.IsOwned             -> 1 (cosmetiques)
rem
rem  Ecrit frontemu\frida_trace.log.
rem  Laisser cette console ouverte ; lancer le jeu ensuite.
rem ============================================================
cd /d "%~dp0"
set BA_UNLOCK=1
node "%~dp0frontemu\ba_trace.mjs" %*
pause
