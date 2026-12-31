# Archive des outils et preuves

Ce dossier reçoit les fichiers d'analyse qui ne servent plus au quotidien mais
qu'on ne veut pas détruire. La procédure complète est dans
`../OUTILS_FR.md` § 10.

Règle : un sous-dossier par date d'archivage (`AAAA-MM-JJ`), fichiers déplacés
sous leur nom d'origine, et une ligne ici pour expliquer pourquoi.

| Date | Fichier(s) | Raison | Pour réutiliser |
| --- | --- | --- | --- |
| 2026-10-28 | `ba_shop_hook.js`, `ba_shop_activate.js`, `ba_ui_methods.js`, `ba_ui_find_test.js`, `ba_ui_find_names.js` | sondes Frida d'UI abandonnées après échecs IL2CPP et crash de `frida-agent.dll` ; le manifeste documente aussi les restes SmartSteamEmu / CreamAPI, non déplacés | voir [`2026-10-28/README_FR.md`](2026-10-28/README_FR.md) ; ne pas relancer les sondes |
| 2026-10-30 | `_dialog_script_map_hc.json` | dump ponctuel de `Shop_HCPurchaseDialog.prefab` par heuristique de champs, jamais utilisé comme preuve ; les noms fiables viennent de `_uiprefab_table.json` | voir [`2026-10-30/README_FR.md`](2026-10-30/README_FR.md) ; ne pas réutiliser les candidats |
