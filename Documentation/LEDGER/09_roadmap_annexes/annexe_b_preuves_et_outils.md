# Annexe B — Preuves, outils et méthode d'audit

**Rôle** : rendre la feuille de route
[`../09_roadmap_documentation.md`](../09_roadmap_documentation.md) **vérifiable** :
chaque chiffre annoncé ici est reproductible par une commande, et chaque méthode
d'identification d'asset est justifiée.

**Règle** : ce document décrit la **mesure**, pas la documentation des sujets.
Si un chiffre change, c'est que le code ou la doc a changé — pas la méthode.

---

## 1. Les trois scripts d'audit

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis`, exécutables sans
argument, sans dépendance externe (hors `paths.py`).

| Script | Rôle | Sortie |
|---|---|---|
| [`_audit_doc_coverage.py`](../../../serveur/analysis/_audit_doc_coverage.py) | couverture par namespace | tableau `files types inDoc %` |
| [`_audit_roadmap_types.py`](../../../serveur/analysis/_audit_roadmap_types.py) | liste des types d'un lot | `DOC` / absent, fichier source |
| [`_audit_asset_signatures.py`](../../../serveur/analysis/_audit_asset_signatures.py) | comptage d'assets par signature | nb d'assets par famille |

### 1.1 Couverture

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _audit_doc_coverage.py
python -u _audit_doc_coverage.py --top 60
python -u _audit_doc_coverage.py --missing Uncapped.Signals
```

Attendu (build `37822`, HEAD `00ed1f7`) :

```text
58 namespaces de jeu, 3764 types, 2142 mentionnes (57%)
```

### 1.2 Inventaire d'un lot

```powershell
python -u _audit_roadmap_types.py
python -u _audit_roadmap_types.py Uncapped.Systems Uncapped.Signals
python -u _audit_roadmap_types.py Uncapped.ObjectiveFramework --full
```

Attendu sur les namespaces par défaut :

```text
Uncapped.ObjectiveFramework : 112 fichiers, 119 types, 113 absents
Uncapped.Systems            :  50 fichiers,  99 types,  46 absents
Uncapped.Systems.Settings   :   6 fichiers,   6 types,   4 absents
Uncapped.Collections        :  34 fichiers,  56 types,  40 absents
...ComponentBuffers          :  19 fichiers,  21 types,  13 absents
Uncapped.Signals            :  84 fichiers,  86 types,  45 absents
Uncapped.AI                 :  22 fichiers,  22 types,   2 absents
Uncapped.FogOfWar           :   8 fichiers,   9 types,   5 absents
Uncapped.Extensions         :  16 fichiers,  19 types,  16 absents
TOTAL 459 types, 286 absents
```

### 1.3 Assets

```powershell
python -u _audit_asset_signatures.py
python -u _audit_asset_signatures.py --class ObjectiveDefinition
python -u _audit_asset_signatures.py --fileid 868490889
```

Attendu :

```text
assets .asset scannes : 14064

-- par fileID de m_Script (exact) --
    1  ObjectiveController                      fileID=1646351328
    1  MissionDefinition                        fileID=1070452320
  136  ObjectiveDefinition                      fileID=868490889
    1  OpponentObjectiveDefinition              fileID=-1104367014
    2  OpponentObjectiveDefinition (FTUE)       fileID=-1457404357
   22  MenuObjectiveStepDefinition              fileID=-444890791
   26  DynamicTutorialTipDefinition             fileID=501694324
   16  DynamicTutorialTipGroupDefinition        fileID=579520227
    2  ProvingGroundsDefinition                 fileID=-569478085
    1  EventCollectionTable                     fileID=848339417
   35  EventConfigAsset                         fileID=385062202

-- par champs signature (approximatif) --
  137  ObjectiveDefinition
   33  MenuObjectiveStepDefinition
    1  EventCollection
   35  EventConfigAsset
```

> La méthode par **champ** surestime (`MenuObjectiveStepDefinition` : 33 au lieu
> de 22, `ObjectiveDefinition` : 137 au lieu de 136). Les chiffres cités dans
> une fiche doivent venir du **`fileID`**.

---

## 2. Matrice de couverture complète (58 namespaces)

Mesure `_audit_doc_coverage.py`, triée par nombre de types.

| Namespace | Fichiers | Types | Mentionnés | % |
|---|---:|---:|---:|---|
| `Uncapped` | 1406 | 1607 | 810 | 50% |
| `Uncapped.UI` | 485 | 508 | 296 | 58% |
| `CommonPb` | 258 | 260 | 248 | 95% |
| `GamePb` | 145 | 158 | 139 | 88% |
| `Uncapped.ObjectiveFramework` | 112 | 119 | 6 | 5% |
| `FrontPb` | 101 | 109 | 99 | 91% |
| `Uncapped.Systems` | 50 | 99 | 53 | 54% |
| `(global)` | 54 | 92 | 15 | 16% |
| `Uncapped.Flatbuffers` | 89 | 89 | 89 | 100% |
| `Uncapped.Signals` | 84 | 86 | 41 | 48% |
| `IE.RichFX` | 46 | 63 | 23 | 37% |
| `Uncapped.Collections` | 34 | 56 | 16 | 29% |
| `DataPb` | 48 | 53 | 48 | 91% |
| `AccountPb` | 41 | 47 | 40 | 85% |
| `BusinessIntelligencePb` | 46 | 47 | 39 | 83% |
| `Uncapped.UI.Doozy.Runtime.Bindy.Transformers` | 39 | 42 | 19 | 45% |
| `ExternalPb` | 24 | 30 | 22 | 73% |
| `Uncapped.AI` | 22 | 22 | 20 | 91% |
| `Uncapped.Collections.ComponentBuffers` | 19 | 21 | 8 | 38% |
| `GameManagerPb` | 11 | 21 | 10 | 48% |
| `Uncapped.Extensions` | 16 | 19 | 3 | 16% |
| `PartyPb` | 11 | 16 | 10 | 62% |
| `Uncapped.FuzzyLogicAI.Debug` | 14 | 14 | 6 | 43% |
| `RewardPb` | 9 | 14 | 8 | 57% |
| `SpriteShadersUltimate` | 13 | 13 | 0 | 0% |
| `SpriteShadersUltimate.Demo` | 13 | 13 | 0 | 0% |
| `DiscoveryPb` | 6 | 11 | 6 | 55% |
| `Uncapped.UI.Signals` | 10 | 10 | 10 | 100% |
| `Sim` | 10 | 10 | 10 | 100% |
| `Uncapped.Flatbuffers.Debug` | 10 | 10 | 10 | 100% |
| `Uncapped.FogOfWar` | 8 | 9 | 4 | 44% |
| `FixMath` | 9 | 9 | 2 | 22% |
| `MatchmakingPb` | 4 | 9 | 3 | 33% |
| `Uncapped.OdinInspector` | 8 | 8 | 0 | 0% |
| `Uncapped.UI.Doozy.Runtime.Bindy` | 8 | 8 | 5 | 62% |
| `System.Runtime.CompilerServices` | 6 | 6 | 0 | 0% |
| `Uncapped.Systems.Settings` | 6 | 6 | 2 | 33% |
| `Uncapped.Instrumentation` | 1 | 6 | 3 | 50% |
| `FTS` | 5 | 5 | 3 | 60% |
| `Folder` | 4 | 4 | 0 | 0% |
| `Uncapped.UI.DragAndDrop` | 4 | 4 | 4 | 100% |
| `Uncapped.Utils` | 4 | 4 | 2 | 50% |
| `Uncapped.Lifecycle` | 4 | 4 | 4 | 100% |
| `Doozy.Sandbox.Bindy` | 3 | 3 | 0 | 0% |
| `FixPointCS` | 3 | 3 | 2 | 67% |
| `IE.RichFX.UnityTemplateProjects` | 1 | 2 | 0 | 0% |
| `UnityEngine.Rendering.HighDefinition` | 2 | 2 | 1 | 50% |
| `Microsoft.CodeAnalysis` | 2 | 2 | 0 | 0% |
| `Uncapped.UI.Doozy.Runtime` | 2 | 2 | 0 | 0% |
| `Doozy.Runtime.UIManager.Doozy._Examples.E25___Toggle___UIToggle_Animators` | 1 | 1 | 0 | 0% |
| `Doozy._Examples.Common.Runtime` | 1 | 1 | 0 | 0% |
| `Doozy._Examples.E22___Popup___without_Buttons` | 1 | 1 | 0 | 0% |
| `Doozy._Examples.E23___Popup___with_One_Button` | 1 | 1 | 0 | 0% |
| `Doozy._Examples.E24___Popup___with_Two_Buttons` | 1 | 1 | 0 | 0% |
| `Unity.VisualScripting.Generated.Aot` | 1 | 1 | 0 | 0% |
| `FolderInternal` | 1 | 1 | 1 | 100% |
| `Uncapped.Assets.RGame.Scripts.Decks` | 1 | 1 | 1 | 100% |
| `Uncapped.ComponentBuffers` | 1 | 1 | 1 | 100% |
| **TOTAL** | **3319** | **3764** | **2142** | **57%** |

---

## 3. Identifier une classe d'asset sans `m_Script` exploitable

**Problème** : dans l'export AssetRipper, tous les `ScriptableObject` du jeu
partagent le même GUID de script factice
`dd44eea2348736c5433002f2f1066f5a`. Impossible d'utiliser `m_Script.guid`.

**Solution prouvée** : le **`fileID`** de `m_Script` est propre au `MonoScript`
d'assembly. Deux assets de la même classe partagent le même `fileID`, deux
classes différentes non.

```yaml
# ObjectiveDefinition (136 assets)
m_Script: {fileID: 868490889, guid: dd44eea2348736c5433002f2f1066f5a, type: 3}

# MenuObjectiveStepDefinition (22 assets)
m_Script: {fileID: -444890791, guid: dd44eea2348736c5433002f2f1066f5a, type: 3}
```

**Procédure** :

1. choisir un asset dont la classe est certaine (nom explicite) ;
2. relever son `fileID` ;
3. compter tous les `.asset` qui portent ce `fileID` ;
4. vérifier la classe en lisant les champs sérialisés.

**Piège vérifié** : compter `Highlighter:` donne 33 assets pour
`MenuObjectiveStepDefinition` (22 réels) — une autre classe utilise le même nom
de champ.

**Limite** : deux classes sans aucun asset ne peuvent pas être mappées ainsi.

---

## 4. Chaîne d'outils pour prouver un comportement

| Étape | Outil | Commande |
|---|---|---|
| trouver une méthode | `names_index.tsv` | `Select-String -Path names_index.tsv -Pattern 'TracerSystem\.'` |
| désassembler | `il2cpp_disasm.py` | `python -u il2cpp_disasm.py 0x183C62990` |
| trouver les appelants | `_il2cpp_type_refs.py` | `python -u _il2cpp_type_refs.py --all VisualEffectManager` |
| catalogue d'assets | `_catalog_guid_addr.tsv` | `Select-String -Path _catalog_guid_addr.tsv -Pattern '/VFX/'` |
| asset → bundle | `assets_map.json` | `Select-String -Path assets_map.json -Pattern 'VFX_'` |
| scènes | export 2026 | `Select-String -Path *.unity -Pattern '!u!2083052967'` |

**Convention d'adresse** : `VA = 0x180000000 + RVA`. Exemple :
`TracerSystem.LateUpdate` RVA `3c62990` → VA `0x183C62990`.

**Piège** : `names_index.tsv` peut lister plusieurs noms pour une même VA
(`identical code folding`). Toujours vérifier le corps désassemblé avant de
conclure.

---

## 5. Comment vérifier un lot terminé

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# 1. plus aucun type absent pour le lot
python -u _audit_roadmap_types.py Uncapped.Systems

# 2. liens et fences
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'

# 3. fences (script local)
python -u C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py
```

Attendu : `TOTAL ... 0 absents`, `broken 0`, `odd_fences 0`.

> `_check_fences.py` n'est pas versionné ; il compte les lignes commençant par
> trois backticks par fichier et vérifie la parité. Un script équivalent peut
> être recréé en quelques lignes.

---

## 6. Ce que la mesure ne prouvera jamais

| Limite | Conséquence |
|---|---|
| les corps IL de `RGame.dll` sont des stubs | seul le natif prouve un comportement |
| l'export ne contient pas les `MonoScript` réels | une classe d'asset se déduit par `fileID` ou par champs |
| les prefabs référencent un GUID de script générique | l'usage d'un composant tiers ne se prouve pas dans l'export (LOT-22) |
| `names_index.tsv` fusionne du code identique | un nom peut être un alias |
| un type « mentionné » n'est pas documenté | le chiffre de 57 % est un majorant |
| le LEDGER cite des types sans les documenter | tout `LEDGER/` est exclu du corpus de mesure |

---

## 7. Journal des mesures

| Date | HEAD | Namespaces | Types | Mentionnés | % |
|---|---|---:|---:|---:|---:|
| 2026-11-06 | `00ed1f7` | 58 | 3 764 | 2 142 | 57 % |

**Prochaine mesure** : à la fin de la phase 1, puis à chaque fin de phase.
