@echo off
rem Deblocage TOTAL (unites + cosmetiques) via Frida, en plus de la trace.
rem   - AccountService.GetUnitUnlockedFlags -> 0xF (Cheat|Free|Owned|InRotation)
rem   - SteamInventory.IsOwned               -> 1 (cosmetiques, entitlements)
rem Ecrit la trace habituelle dans frontemu\frida_trace.log.
rem Laisser cette console ouverte ; lancer le jeu ensuite.
cd /d C:\Users\lego37\AppData\Local\Temp\opencode\frida-install
set BA_UNLOCK=1
node ba_trace.mjs
pause
