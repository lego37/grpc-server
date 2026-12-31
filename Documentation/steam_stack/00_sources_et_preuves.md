# 00 — Sources et preuves

**Rôle** : dire d'où vient chaque fait, avec le build, les fichiers et les
commandes. Aucune affirmation de ce dossier ne doit reposer sur autre chose.

## 1. Build de référence

| Élément | Valeur |
|---|---|
| Client | `Battle Aces (Beta) - free` (retail) |
| Build | **37822** |
| Moteur | Unity + IL2CPP (GameAssembly.dll, 116 Mo) |
| Manifeste | `BattleAces_Data/il2cpp_data/Metadata/global-metadata.dat` |
| Steam | client Steam réel, AppID forcé **480** par le proxy |

> Vérifier le build avant toute adresse : une VA d'un autre build est fausse.

## 2. Sources

| Id | Source | Chemin | Usage |
|---|---|---|---|
| S1 | `GameAssembly.dll` | `Battle Aces (Beta) - free\GameAssembly.dll` | tout le code managé compilé (AOT) |
| S2 | export AssetRipper 2026 | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets` | assets (ScriptableObjects, prefabs, matériaux) |
| S3 | bundles Addressables | `BattleAces_Data\StreamingAssets\aa\StandaloneWindows64\*.bundle` + `catalog.json` | assets absents de S2, catalogue |
| S4 | code décompilé | `E:\Battle Aces (Beta)\work\DiffableCs` | signatures, champs, énumérations (stubs IL) |
| S5 | journaux | `%LOCALAPPDATA%\BattleAcesRelay\steam_api64_relay.log`, `%TEMP%\ba_retail.log`, `serveur\frontemu\front_emu.log` | preuves d'exécution |
| S6 | outils | `serveur\analysis\*.py` | désassemblage, audits, génération |
| S7 | proxy | `E:\Battle Aces (Beta)\relay\shim\src\proxy.c` | code natif que nous contrôlons |

## 3. Outils de preuve

| Outil | Rôle |
|---|---|
| `il2cpp_disasm.py <VA>` | désassemblage annoté (string literals, TypeInfo, calls) |
| `_method_index.py <Type>` | RVA ↔ nom ↔ signature pour un type |
| `find_addr.py <VA>` | VA → méthode via `il2cpp.json` |
| `_il2cpp_type_refs.py <Type>` | qui référence un TypeInfo (producteurs/consommateurs) |
| `_catalog_parse.py <cle>` | résout adresse/GUID → asset via `catalog.json` |
| `_catalog_dump.py` | régénère `_catalog_guid_path.tsv` |
| `_bundle_prefabs.py <bundle>` | liste prefabs/matériaux d'un bundle (UnityPy) |
| `ba_entcache.js` | dump de `SteamInventory.EntitlementCache` (Frida + API IL2CPP) |
| `ba_entcfg_fields.js` | champs d'`EntitlementConfig` (`_rarity`, `_entitlementType`, …) |
| `ba_getprop.js` | valeurs d'`InventoryDef.GetProperty` reçues par le client |
| `ba_unlock.js` | `GetUnitUnlockedFlags` + `IsOwned` |
| `_steam_inventory_gen.py` | génère `steam_inventory.txt` |
| `_shim_inventory_patch.py` | patche `proxy.c` + `overrides.txt` |

## 4. Règle

1. Un fait sur le **comportement** se prouve dans S1 (désassemblage) ou par une
   mesure S5/Frida.
2. Un fait sur un **asset** se prouve dans S2, et se vérifie dans S3 quand S2
   est aplati ou incomplet.
3. Un fait sur le **proxy** se lit dans S7 et se vérifie dans S5.
4. Une valeur « reconstruction » (nous la choisissons) est marquée comme telle.

Voir les erreurs de méthode en [`07_pieges_et_limites.md`](07_pieges_et_limites.md).