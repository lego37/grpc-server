# 00 — Sources et preuves

## 1. Build de référence

| Élément | Valeur |
|---|---|
| Build | retail `37822` (Unity `2022.3.40f1`, IL2CPP) |
| Dossier scanné | `E:\Battle Aces (Beta)\default\Battle Aces_Data` (installation **non modifiée**) |
| Équivalent moddé | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free` — **mêmes tailles** pour les 5 fichiers de données et les 133 bundles (comparé le 2026-11-08) |
| Scène de build | `Assets/RGame/Scenes/System/RGameInit.unity` (**unique** entrée de `BuildSettings`) |
| Données principales | `globalgamemanagers`, `globalgamemanagers.assets`, `resources.assets`, `sharedassets0.assets`, `level0` |
| Bundles Addressables | `StreamingAssets/aa/StandaloneWindows64/*.bundle` — **133 fichiers, 6 722 831 443 octets** |
| Catalogue | `StreamingAssets/aa/catalog.json` (+ `_catalog_guid_addr.tsv`, 18 295 entrées guid→adresse) |
| DLL livrées | `Assets/Plugins/*.dll` de l'export `unity/ripped_2022_3_40f1` |
| Assemblies dans le build | `Battle Aces_Data/ScriptingAssemblies.json` (169 entrées) |

**VA** : `VA = 0x180000000 + RVA` (aucune VA n'est utilisée dans cette fiche :
tout passe par UnityPy et par les `group` d'`il2cpp.json`).

## 2. Outils LOT-22 (tous dans `serveur/analysis/`)

| Outil | Rôle | Commande |
|---|---|---|
| `_audit_prefab_scripts.py` | scan complet : `MonoBehaviour` → `MonoScript` → classe, par source | `python -u _audit_prefab_scripts.py [--main|--bundles] [--root <dir>]` |
| `_lot22_report.py` | agrégation classe → assembly | `python -u _lot22_report.py` |
| `_lot22_locations.py` | emplacements (bundle, GameObject) | `python -u _lot22_locations.py [Package ...]` |
| `_lot22_bundle_info.py` | contenu (`AssetBundle.m_Container`) des bundles des packages surveillés | `python -u _lot22_bundle_info.py` |
| `_lot22_asm_refs.py` | preuve « code » : types de l'assembly cible cités par les sources de jeu | `python -u _lot22_asm_refs.py [Assembly ...]` |
| `_lot22_inventory.py` | inventaire final (version, #scripts, #classes posées, verdict) | `python -u _lot22_inventory.py` |
| `_lot22_whois_type.py` | homonymes : quels assemblies définissent un nom de type | `python -u _lot22_whois_type.py <Type ...>` |
| `_prefab_probe.py` | introspection d'un bundle (structure `BundleFile`/`SerializedFile`) | `python -u _prefab_probe.py <bundle>` |
| `find_group.py` | méthodes d'un `group` `il2cpp.json` | `python -u find_group.py <motif>` |

Artefacts produits (non versionnés) :

```
serveur/analysis/_audit_prefab_scripts.json    # resultat complet (attached, tables, sources, details)
serveur/analysis/_lot22_scan.txt               # log du scan
serveur/analysis/_lot22_report.txt             # agregat par assembly
serveur/analysis/_lot22_locations.txt          # emplacements par package
serveur/analysis/_lot22_bundles_clean.txt      # contenu des bundles surveilles
serveur/analysis/_lot22_asm_refs.txt           # preuve code
serveur/analysis/_lot22_inventory.tsv          # inventaire final
```

## 3. Nature des preuves

| Niveau | Sens dans cette fiche |
|---|---|
| **prouvé** | lecture directe des octets d'un asset/`MonoScript` (`m_Class` / `m_ClassName`) ou citation d'un type dans une source de jeu |
| **observé** | `il2cpp.json` (`group`, présence de méthodes), `ScriptingAssemblies.json`, chaîne de version dans une DLL |
| **négatif prouvé** | 0 occurrence après un scan exhaustif de **toutes** les sources (aucune hypothèse résiduelle) |

Aucune conclusion de cette fiche ne repose sur une hypothèse non vérifiée :
chaque verdict croise au moins **deux** sources indépendantes (assets **et**
code, ou assets **et** table `MonoScript`).

## 4. Ce que la table `MonoScript` du joueur ne prouve PAS

`globalgamemanagers.assets` contient **5 560 `MonoScript`** (82 assemblies) —
mesure 2026-11-19 : `UnityPy.load(...).objects` filtré sur `MonoScript`,
5 560 objets, tous avec `m_ClassName` non vide, 82 `m_AssemblyName` distincts —
**y compris des scripts d'éditeur** (`AnimancerComponentEditor`,
`UltEventDrawer`, `GraphyDebugger`) et des scripts de **démos** (`ChromaLines`,
`CanvasWebViewDemo`). La présence d'un `MonoScript` prouve **seulement** que
l'assembly est compilée dans le build (Unity ne strippe pas), **pas** que la
classe est utilisée.

⇒ La preuve d'usage est le nombre d'**instances posées** (`MonoBehaviour` dont
`m_Script` pointe vers ce `MonoScript`) — c'est l'objet de
[`02_methode_de_preuve.md`](02_methode_de_preuve.md).

## 5. Limites matérielles

- Les DLL livrées n'ont **pas** de ressource de version Win32 exploitable ; les
  versions de [`01`](01_inventaire_packages.md) sont **indicatives** (chaîne
  trouvée dans le tas de métadonnées managées).
- `Library/unity default resources` et `Resources/unity_builtin_extra` ne sont
  pas livrés séparément : les `MonoScript` qui y vivent ne sont pas résolubles
  depuis le disque (voir [`08`](08_pieges_et_limites.md) §3).
- Courbes `AnimationCurve`, graphes `.vfx`, shaders des packages : hors sujet
  (on prouve l'**usage**, pas le contenu interne des bibliothèques).
