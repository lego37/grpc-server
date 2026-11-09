# 00 — Sources et preuves

**Rôle** : dire d'où vient chaque fait et comment le re-vérifier.

## 1. Build

| Élément | Valeur |
|---|---|
| Client | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free` |
| Version | **37822** (`Player.log` : `Build Version: 37822`) |
| Moteur | **Unity 2022.3.40f1**, IL2CPP, non-development (`Player.log`) ; `GameAssembly.dll` ≈ 116 Mo |
| Version non modifiée | `E:\Battle Aces (Beta)\default` (comparaison) |
| Métadonnées | `BattleAces_Data\il2cpp_data\Metadata\global-metadata.dat` |

> Toute VA doit être re-vérifiée si le build change.

## 2. Sources

| Id | Source | Chemin |
|---|---|---|
| S1 | binaire managé AOT | `GameAssembly.dll` |
| S2 | métadonnées IL2CPP | `il2cpp_data\Metadata\global-metadata.dat` |
| S3 | export AssetRipper 2026 | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject` |
| S4 | bundles Addressables | `BattleAces_Data\StreamingAssets\aa\StandaloneWindows64` + `catalog.json` |
| S5 | code décompilé (stubs) | `E:\Battle Aces (Beta)\work\DiffableCs` |
| S6 | journaux | `%TEMP%\ba_retail.log`, `serveur\frontemu\front_emu.log`, relay |
| S7 | configs client | `frontconfig-client.toml`, `gameconfig-client.toml`, `gameconfig-server.toml` |

## 3. Outils

| Outil | Rôle |
|---|---|
| `serveur/analysis/il2cpp_disasm.py <VA>` | désassemblage annoté (strings, TypeInfo, calls, offsets) |
| `serveur/analysis/_method_index.py <Type>` | RVA ↔ nom ↔ signature |
| `serveur/analysis/find_addr.py <VA>` | VA → méthode (`il2cpp.json`) |
| `serveur/analysis/_il2cpp_type_refs.py <Type>` | qui référence un TypeInfo |
| `serveur/analysis/_catalog_parse.py <cle>` | adresse/GUID → asset |
| `serveur/analysis/_bundle_prefabs.py <bundle>` | contenu d'un bundle (UnityPy) |
| `serveur/analysis/ba_*.js` | agents Frida (mesures runtime) |
| `serveur/analysis/_check_ui_links.py` | liens de la doc |

## 4. Méthode

1. **Type** : `_method_index.py <Type>` → liste des méthodes + VAs.
2. **Corps** : `il2cpp_disasm.py <VA>` → lire les `call`, `;= "..."`,
   `TypeInfo:` et les accès `[reg+0xNN]`.
3. **Producteurs/consommateurs** : `_il2cpp_type_refs.py <Type>`.
4. **Runtime** : agent Frida (`frida_run.mjs`) quand la statique ne suffit pas.
5. **Asset** : S3 puis, si absent/aplati, S4 (catalogue + UnityPy).

## 5. Règle de preuve

- Aucun fait marqué « inféré » ne reste : il devient prouvé (VA/asset) ou mesuré
  (journal/Frida), sinon il est retiré.
- Une valeur « reconstruction » est écrite comme telle.
- Un chiffre (compte, taille) doit être **reproductible** par une commande citée.

## 6. Classes d'adresses

| Forme | Signification |
|---|---|
| `0x183E...`, `0x180A...` (dans `names_index.tsv`) | **entrée de méthode** managée |
| `0x1800...` / `0x1801...` | code **natif** (`Simulation.dll`, `GameAssembly.dll`) |
| adresse d'un `call`/`lea` interne | **site** d'appel, pas une entrée |
| `0x186...`, `0x185...` | `TypeInfo` / chaîne `.rdata` |
| getter non indexé | fonction présente mais absente de `names_index` |

`serveur/analysis/_check_doc_vas.py --root Documentation` liste les VAs
managées absentes de `names_index.tsv` ; les adresses natives et les sites y
apparaissent aussi, c'est attendu.
