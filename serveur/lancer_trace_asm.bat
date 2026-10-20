@echo off
rem ============================================================
rem  Trace ASSEMBLEUR horodatee a la milliseconde (3e type de log).
rem
rem  Ecrit frontemu\frida_asm.log (relatif au depot : plus aucun
rem  chemin absolu, le script peut etre deplace).
rem
rem  Mode par defaut = hooks cibles (frontemu\asm_hooks.json) :
rem  une ligne ASM par appel avec t en ms, duree, appelant,
rem  arguments et valeur de retour.
rem  Les adresses GameAssembly sont resolues des que la DLL est
rem  chargee (au demarrage du jeu elle ne l'est pas encore).
rem
rem  frida-node est cherche dans %BA_FRIDA_HOME% (voir
rem  analysis\frida_common.mjs). Laisser cette console ouverte,
rem  puis lancer le jeu normalement.
rem ============================================================
cd /d "%~dp0"
node "%~dp0frontemu\ba_trace_asm.mjs" %*
pause
