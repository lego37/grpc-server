# 12 — Audit des compteurs (mesuré le 2026-11-19)

**But** : chaque nombre affirmé dans la documentation doit pouvoir être
**recalculé**. Ce registre donne, pour chaque compteur structurant, la valeur
mesurée, la méthode et le fichier de preuve. Un chiffre absent d'ici est un
chiffre à vérifier avant réutilisation.

**Règle** : un compteur se définit **avant** d'être comparé (voir §3 pour les
cas qui ont produit de faux écarts).

---

## 1. Compteurs vérifiés

| Objet | Valeur mesurée | Méthode / preuve |
|---|---:|---|
| Fiches `.md` de `Documentation/` | **973** | `os.walk` + filtre `.md` |
| Liens cassés / tableaux irréguliers / fences impaires | **0 / 0 / 0** | `doccheck_repo.py` |
| Domaines couvrant les 6 aspects | **35 / 35** | [`11`](11_matrice_conformite_par_domaine.md) |
| Shaders exportés | **729** | `os.walk` sur `ExportedProject/Assets` |
| Shaders = dumps (`DummyShaderTextExporter`) | **729 / 729** | lecture intégrale de chaque fichier |
| Shaders > 800 octets (métadonnées conservées) | **304** | `stat().st_size` |
| Noms de shader distincts | **540** | `^Shader "([^"]+)"` |
| Familles de shader | **10** | [`../shaders_globaux/07`](../shaders_globaux/07_inventaire_export.md) |
| `UnitDefinition_*.asset` | **64** | fichiers d'export |
| Prefabs d'unité résolus | **64** (63 adresses + 1 chemin) | [`../HDRP/13`](../HDRP/13_unites_addressables.md) |
| Prefabs d'UI (`UIPrefabTable`) | **131** | `_uiprefab_table.json` (131 clés) |
| Prefabs exportés (tous) | **1 635** | `os.walk` sur `Assets` (2022 et 2026 identiques) |
| Matériaux (`.mat`) | **1 209** | idem |
| Fichiers de police (`.ttf` / `.otf`) | **41 + 9 = 50** | idem ; les *font assets* TMP sont des `.asset` |
| Dialogues secondaires | **22** | `_bind_dialogs_full.json` → `totals.prefabs = 22` |
| Services gRPC | **11** | `RGame.Generated/**/*.cs` → `__ServiceName` |
| `MonoScript` du joueur | **5 560** | `UnityPy.load(globalgamemanagers.assets)` |
| Assemblages distincts (`m_AssemblyName`) | **82** | idem |
| Tables requises (`RGameRequiredTables`) | **50** | 50 champs `AssetReferenceT<>` (`0x18`→`0x1A0`) |
| Assets de table dans les bundles | **59** | `_retail_tables.json` (50 requis + 9 non requis) |
| Systèmes de gameplay enregistrés | **31** | [`../systems/02`](../systems/02_contrat_et_ordre.md) §4.2 |
| Fiches système | **33** | 31 enregistrés + 2 non enregistrés |
| Signaux (types) | **86** | `_signals_report.u8.tsv` : 86 lignes |
| Conditions (types) | **135** | `_cond_types.txt` : 135 lignes |
| Collections de localisation | **29** | `_count_loc_exact.py` |
| Entrées de localisation (`m_Id` bruts) | **1 506** | idem |
| `m_Id` distincts | **1 504** | 2 IDs dupliqués (`UnitLocalization`) |
| Clés = couples `(collection, m_Key)` | **1 503** | `ExpansionBuilt` ×4 → 1 clé (2 IDs) |
| Locales | **16** | `_count_loc_exact.py` |
| Traductions | **13 973** | idem |
| Atlas / pages / sprites UI | **5 / 18 / 813** | 44 + 135 + 7 + 399 + 228 = **813** |
| `MenuSpriteAtlas` | **228** sprites / 13 pages | `_spriteatlas_menu.json` |
| Paramètres vérifiés des primitives `Fixed` | **3 tables / 4 primitives** | [`../IA_Navigation_Collisions/fonctions/00`](../IA_Navigation_Collisions/fonctions/00_math_fixed.md) §5 |

---

## 2. Commandes de reproduction

```python
# shaders
import os, re
assets = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
files = [os.path.join(dp, f) for dp, _, fs in os.walk(assets) for f in fs if f.endswith(".shader")]
dumps = [p for p in files if "DummyShaderTextExporter" in open(p, encoding="utf-8", errors="replace").read()]
print(len(files), len(dumps), sum(1 for p in files if os.path.getsize(p) > 800))
# -> 729 729 304
```

```python
# MonoScript / assemblages
import collections, UnityPy
env = UnityPy.load(r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\globalgamemanagers.assets")
n, a = 0, collections.Counter()
for o in env.objects:
    if o.type.name == "MonoScript":
        n += 1
        a[o.read().m_AssemblyName] += 1
print(n, len(a))
# -> 5560 82
```

```python
# tables requises vs assets
import re
t = open(r"E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\RGameRequiredTables.cs", encoding="utf-8").read()
print(len(re.findall(r"AssetReferenceT<", t)))
# -> 50
```

```python
# localisation
import os, re
root = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\RGame\Localization"
raw = ids = 0
keys = set()
for d in os.listdir(root):
    p = os.path.join(root, d)
    if not os.path.isdir(p):
        continue
    sh = [f for f in os.listdir(p) if "Shared Data" in f and f.endswith(".asset")]
    if not sh:
        continue
    t = open(os.path.join(p, sh[0]), encoding="utf-8", errors="replace").read()
    for m in re.finditer(r"- m_Id:\s*(\d+)\s*\n\s*m_Key:\s*(.*)", t):
        raw += 1
        ids += 1
        keys.add((d, m.group(2).strip()))
print(raw, len(keys))
# -> 1506 1503
```

---

## 2bis. Compteurs de types : fichier de preuve par lot

Chaque « N types » d'un domaine est adossé à un fichier figé de
`serveur/analysis/` ; le nombre de lignes non vides **est** le compteur.

| Lot | Fichier de preuve | Lignes |
|---|---|---:|
| Capacités / combat | `_abilities_types.txt` | **118** |
| IA managée | `_ai_types.txt` | **57** |
| Animation | `_anim_types.txt` | **51** |
| Assembly-CSharp | `_asm_types.txt` | **13** |
| Audio | `_audio_types.txt` | **79** |
| Conditions | `_cond_types.txt` | **135** |
| EntityConfig | `_entityconfig_types.txt` | **89** |
| Fixed-point | `_fixed_types.txt` | **17** |
| Fog of War | `_fog_types.txt` | **33** |
| Objectifs / FTUE | `_objectives_types.txt` | **119** |
| Quêtes / social | `_quest_types.txt` | **20** |
| Replay | `_replay_types.txt` | **3** |
| RichFX | `_richfx_types.txt` | **60** |
| ViewModels | `_uivm_types.txt` | **202** |
| Carte / entrées | `_world_types.txt` | **13** |
| Signaux | `_signals_report.u8.tsv` | **86** |
| Systèmes | `_audit_roadmap_types.py Uncapped.Systems Uncapped.Systems.Settings` | **99 + 6 = 105** |
| Collections | `... Uncapped.Collections Uncapped.Collections.ComponentBuffers` | **56 + 21 = 77** |
| Utilitaires | 19 (`Uncapped.Extensions`) + 4 (`Uncapped.Utils`) + 6 (`Uncapped.Instrumentation`) + 14 (`FuzzyLogicAI.Debug`) + 5 (`Folder` + `FolderInternal`) | **48** |
| Intégrations (lot) | `_audit_roadmap_types.py <3 ns>` : 8 + 42 + 8 = **58** ; `_integ_coverage_check.py` : **38** | **96** (ensembles disjoints) |

---

## 2ter. Assets : compteurs mesurés dans l'export

Les exports **2022** et **2026** donnent exactement les mêmes nombres :

| Type de fichier | 2026 | 2022 |
|---|---:|---:|
| `.shader` | 729 | 729 |
| `.prefab` | 1 635 | 1 635 |
| `.mat` | 1 209 | 1 209 |
| `.ttf` + `.otf` | 50 (41 + 9) | 50 |
| files `.png/.tga/.jpg` | 2 430 | 2 430 |
| `Tomorrow-*` dans `Assets/Material` | **13** (`10` noms + `3` `_0`) | 13 |
| Atlas : 5 atlas / pages / sprites | 5 / 13+2+1+1+1 = **18** / 228+399+135+44+7 = **813** | idem |

---

## 2quater. Couverture des types (audit de documentation)

Mesuré par `_audit_doc_coverage.py --top 60` :

| Mesure | Valeur |
|---|---:|
| Namespaces de jeu | **58** |
| Types recensés | **3 764** |
| Types mentionnés dans `Documentation/` | **3 720** |
| Taux | **99 %** |
| Mentions absentes | **44** (dans **12** namespaces) |
| Noms distincts absents | **41** (3 noms présents dans 2 assemblies) |

Les 44 mentions sont **toutes** hors logique de jeu : démo `SpriteShadersUltimate`
(26), polyfills BCL (6), sandbox/exemples Doozy (7), attributs Roslyn (2),
`ProceduralSkyRenderer` (1), `SimpleCameraController` (1), `AotStubs` (1).
Détail et classification : [`09_roadmap_documentation.md`](09_roadmap_documentation.md) §13.

---

## 3. Faux écarts tranchés (ne pas les re-signaler)

| Paire | Pourquoi ce n'est pas une contradiction |
|---|---|
| `50` tables vs `59` assets | 50 = champs **requis** par `RGameRequiredTables` ; 59 = tous les assets `*Table` des bundles (9 non requis, nommés dans [`../RGame/06`](../RGame/06_donnees_tables_et_progression.md) §1) |
| `1 506` / `1 504` / `1 503` | entrées brutes / IDs distincts / couples `(collection, clé)` — pas trois mesures du même objet |
| `55` conditions vs `57` | 55 = sous-classes de `Condition` **comptées** ; 57 = estimation du lot, citée comme telle |
| `729` shaders vs `540` noms | fichiers vs noms distincts (53 copies de `HDRP/Lit`) |
| `813` sprites vs `747` | 813 = sprites des 5 atlas ; 747 = sprites distincts référencés par les 131 prefabs UI |
| `31` systèmes vs `41` | 31 = systèmes **managés** enregistrés ; 41 = systèmes **natifs** de `Simulation.dll` |
| `16` locales vs `9` complètes | 16 présentes, dont 9 complètes (le reste partiel) |

---

## 4. Chiffres corrigés par cet audit

| Où | Avant | Après | Preuve |
|---|---|---|---|
| `packages/00_sources_et_preuves.md` | 5 302 `MonoScript` | **5 560** | UnityPy sur `globalgamemanagers.assets` |
| `ui_menus/07_donnees_et_localisation.md` | `ExpansionBuilt` « deux fois » | **4 fois (2 IDs dupliqués)** | comptage des `(collection, key)` |
| `HDRP/*`, `README`, `LEDGER/02/03/04/07` | 710/728 shaders factices | **729/729 dumps** | marqueur dans chaque fichier |
| `HDRP/06` | 52 copies de `HDRP/Lit` | **53** | `HDRP_Lit.shader` + `_0`…`_51` |
| `HDRP/06` | 18 shaders TMP « réels » | **0** (corps synthétisé) | `TMP_SDF Overlay.shader` contient `_MainTex.Sample` |
| `HDRP/06` | Matériaux 1 211 | **1 209** `.mat` | `os.walk` sur les deux exports |
| `LEDGER/09` §13 | 35 types absents / 4 namespaces | **44 mentions, 41 noms, 12 namespaces** | `_audit_doc_coverage.py --top 60` + `--missing` |
| 6 README + hub | fiches transverses périmées (8/11/7…) | assembly_csharp **10**, fixed_point **12**, quests_social **9**, replay **8**, richfx **12**, world_input **9** | comptage des fichiers racine |
| 5 fiches | `ReadyReplayState.Update` `0x3DDF040` | **`0x3DDEF40`** (l'autre est l'appel `CreateGame` à `0x3DDF07D`) | `names_index.tsv` + désassemblage |

---

## 5. Voir aussi

- [`11_matrice_conformite_par_domaine.md`](11_matrice_conformite_par_domaine.md)
- [`03_preuves_et_versions.md`](03_preuves_et_versions.md) — outils et hashes
- [`04_points_ouverts.md`](04_points_ouverts.md) — ce qui reste externe