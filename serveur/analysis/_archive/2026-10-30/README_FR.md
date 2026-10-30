# Manifeste d'archivage — 30/10/2026

## `_dialog_script_map_hc.json`

- **Produit par** : `_map_dialog_scripts.py --prefab Shop_HCPurchaseDialog.prefab`
  (3 064 757 octets, un seul prefab, 244 entrées).
- **Raison de l'archivage** : artefact d'un essai ponctuel sur
  `Shop_HCPurchaseDialog.prefab`. Il contient surtout des corps YAML bruts et
  des candidats de classes issus d'une heuristique de recouvrement de champs ;
  il n'a jamais servi de preuve et n'est pas référencé par la documentation.
- **À ne pas réutiliser** : les noms de classes racines des dialogues viennent
  du champ `type` de `_uiprefab_table.json`, pas de cette heuristique.
- **Pour reproduire un mapping propre** : utiliser
  `_dump_dialog_bindings.py` et `_bind_dialogs_full.json`.

Le fichier est conservé sous son nom d'origine dans ce dossier.
