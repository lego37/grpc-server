@echo off
rem ============================================================
rem  Trace PROTOCOLE (frida_hooks.js) -> frontemu\frida_trace.log
rem
rem  Attache le jeu des qu'il apparait, journalise chaque
rem  requete/reponse protobuf, les dumps de config client, etc.
rem
rem  Chemins relatifs au depot ; frida-node est cherche dans
rem  %BA_FRIDA_HOME% (analysis\frida_common.mjs).
rem ============================================================
cd /d "%~dp0"
node "%~dp0frontemu\ba_trace.mjs" %*
pause
