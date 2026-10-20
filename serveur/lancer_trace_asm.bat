@echo off
rem Trace ASSEMBLEUR horodatee a la milliseconde (3e type de log).
rem Ecrit E:\Battle Aces (Beta)\work\serveur\frontemu\frida_asm.log
rem
rem v2 : plus de Stalker (il faisait planter le jeu, exception single-step).
rem Mode par defaut = hooks cibles (asm_hooks.json) : une ligne ASM par appel
rem avec t en ms, duree, appelant, arguments et valeur de retour.
rem Les adresses GameAssembly sont resolues des que la DLL est chargee
rem (au demarrage du jeu elle ne l'est pas encore).
rem
rem Laisser cette console ouverte ; lancer le jeu normalement ensuite.
cd /d "%~dp0"
copy /y "E:\Battle Aces (Beta)\work\serveur\frontemu\frida_asm.js"      "C:\Users\lego37\AppData\Local\Temp\opencode\frida-install\frida_asm.js" >nul
copy /y "E:\Battle Aces (Beta)\work\serveur\frontemu\asm_hooks.json"     "C:\Users\lego37\AppData\Local\Temp\opencode\frida-install\asm_hooks.json" >nul
copy /y "E:\Battle Aces (Beta)\work\serveur\frontemu\ba_trace_asm.mjs"   "C:\Users\lego37\AppData\Local\Temp\opencode\frida-install\ba_trace_asm.mjs" >nul
cd /d C:\Users\lego37\AppData\Local\Temp\opencode\frida-install
node ba_trace_asm.mjs
pause
