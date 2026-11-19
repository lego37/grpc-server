# IA, pathfinding et collisions — documentation fragmentée

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**But** : documenter la pile complète qui fait *décider*, *déplacer* et
*heurter* les unités de Battle Aces retail `37822` :

1. le **moteur de décision** (`aiprogram.dll`) : profils, règles floues,
   choix d'unité, choix d'action, groupes tactiques ;
2. le **pathfinding** (`Simulation.dll`) : données de carte, `MapFrame`,
   service de cheminement, validation, waypoints, steering local ;
3. les **collisions** (`Simulation.dll`) : terrain, entités, bâtiments
   ancrés, filtrage, broadphase, résolution.

La documentation doit permettre d'écrire du code pour :

- de **nouveaux tutoriels** (scripter une IA ou une unité dans une mission) ;
- de **nouveaux types de cartes** (grille de pathfinding, bords, air,
  composantes connexes) ;
- de **nouvelles unités** (rayon, footprint, tags IA, puissance, deck).

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche « simulation » : la création du monde, les
  41 systèmes, le protobuf `GameData` et les DLL sont dans
  [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) ;
- ce n'est pas une deuxième fiche « unités » : `UnitDefinition`,
  `EntityConfig` et la recette d'ajout d'unité sont dans
  [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md) ;
- ce n'est pas une deuxième fiche « cartes » : `MapMeta`, scènes et recette de
  carte sont dans [`../HDRP/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md) ;
- ce n'est pas une deuxième fiche « assembly » : `AIManager`,
  `AIPlayerProcess`, `Simulation` et les services sont dans
  [`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md).

Ici on **descend d'un niveau** : décision, grille, chemin, contact.

---

## 1. Niveaux de preuve

Mêmes conventions que le reste du dépôt :

| Niveau | Signification | Exemple dans ce dossier |
|---|---|---|
| **prouvé** | lu dans un binaire, un asset, un dump, ou observé en exécution | ordre des 7 systèmes IA dans `aiprogram.dll` |
| **limite** | déduction à partir de plusieurs faits concordants, sans observation directe | sémantique exacte de `OperatorMode.Or_Post` |
| **reconstruction** | code du projet Unity 6, pas le retail | non utilisé ici sauf mention explicite |

**Adresses** : sauf mention contraire, ce sont des adresses virtuelles
absolues des DLL retail, chargées à `0x180000000` :

- `Simulation.dll` → `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll`
- `aiprogram.dll` → même dossier
- `fuzzylogicai.dll` → même dossier
- `GameAssembly.dll` → racine du build retail

**Limite majeure** : les DLL natives sont **strippées**. Aucun nom de fonction
interne n'est exporté. Les noms de systèmes, composants et services viennent
des chaînes RTTI (`.?AV...@Uncapped@@`) et des `basic_storage` d'EnTT. Les
adresses de `Step` viennent des **vtables** : le pointeur RTTI (COL) est à
`vtable-8`, `vtable[0]` est le destructeur, **`Step` est `vtable[1]`**
(offset `+8`).

**Limite secondaire** : les corps IL de `RGame.dll` exporté sont des stubs.
Les signatures, champs et offsets sont fiables ; le comportement ne l'est pas.
Toute affirmation d'exécution vient de `GameAssembly.dll` ou des DLL natives.

---

## 2. Chiffres clés

| Mesure | Valeur | Source |
|---|---:|---|
| Exports de `aiprogram.dll` | 14 | table d'exports PE |
| Systèmes du monde IA | 7 | registre `0x18007A410` → `0x18007A668` |
| Systèmes du monde simulation | 41 | registre `0x18008EA30` |
| Sous-monde physique de `SystemPathing` | 10 systèmes | constructeur `0x1800F8E80` → `0x1800F9100` |
| `FuzzySetId` | 176 valeurs | `FuzzySetId.cs` |
| `HQFuzzyInput` | 76 valeurs | `HQFuzzyInput.cs` |
| `UnitGroupInput` | 33 valeurs | `UnitGroupInput.cs` |
| `TacticalGroupInput` | 44 valeurs | `TacticalGroupInput.cs` |
| `HQDecisionOutputs` | 63 valeurs | `HQDecisionOutputs.cs` |
| `UnitMutuallyExclusiveOutput` | 11 valeurs | `UnitMutuallyExclusiveOutput.cs` |
| `TacticalGroupOutput` | 14 valeurs | `TacticalGroupOutput.cs` |
| `UnitGroupAbilityOutput` | 5 valeurs | `UnitGroupAbilityOutput.cs` |
| `CrispWeight` | 45 valeurs | `CrispWeight.cs` |
| Assets `HQRule` | 105 | export AssetRipper 2026 (comptage par `m_Script`) |
| Assets `TacticalGroupRule` | 89 | idem |
| Assets `UnitRule` | 45 | idem |
| Assets `UnitAbilityRule` | 3 | idem |
| Assets `AIConfig` | 60 | idem |
| Assets `AIFuzzyTuning` | 13 | idem |
| Profils dans `AIProfileTable` | 63 (`_id` 1..64) | `AIProfileTable.asset` |
| `InputActionMemoryBufferSize` | 4 096 | `AIPlayerProcess` |
| Période `AIUpdateSimFrame` | 250 ms | `RGameConsts.AIUpdateSimFrameRateMS` |
| Tick simulation | 50 ms (20 Hz) — **défaut** ; effectif mesuré 25 ms | `GameServerIntegration.DefaultSimTickRate` |
| `MapMeta.CellSize` retail | 0,5 m | `MapMeta.asset` |

---

## 3. Plan des fiches

| Fiche | Contenu | État |
|---|---|---|
| [01_architecture_ia.md](01_architecture_ia.md) | exports, `AIManager`, `AIPlayerProcess`, boucle `AIInit`→`AICreateWorld`→`AIStep`→`GetAIInputAction`, 7 systèmes IA | prouvé |
| [02_moteur_fuzzy.md](02_moteur_fuzzy.md) | inputs, sets, opérateurs, règles, crisp outputs, défuzzification, tables d'enums | prouvé + limite |
| [03_profils_et_assets_ia.md](03_profils_et_assets_ia.md) | graphe d'assets, champs, inventaire, recettes d'ajout de profil et de deck | prouvé |
| [04_pathfinding.md](04_pathfinding.md) | `MapData`, `MapFrame`, `CellShape`, `PathfindService`, `SystemPathfind`/`Pathing`/`PathValidation` | prouvé + limite |
| [05_collisions.md](05_collisions.md) | composants, événements, `SystemCollision`, broadphase, sous-monde physique, rayon/footprint | prouvé + limite |
| [06_flux_commandes_et_authoring.md](06_flux_commandes_et_authoring.md) | IA → `InputAction` → `EntityCommands`/`SimCommand` → simulation ; recettes tuto/carte/unité | prouvé |
| [07_outils_et_methodes.md](07_outils_et_methodes.md) | REA, scripts d'analyse, RTTI, hash FNV-1a, flatbuffers, assets | prouvé |
| [08_echecs_et_pieges.md](08_echecs_et_pieges.md) | crash `aiprogram`, stubs IL, faux positifs, pièges de mesure | vivant |
| [09_etat_et_limites.md](09_etat_et_limites.md) | ce qui est prouvé, limite, résolu ; limites de méthode | vivant |
| [10_annexe_enums.md](10_annexe_enums.md) | tables complètes des enums et des hashs résolus | prouvé |
| [11_dependances_et_points_entree.md](11_dependances_et_points_entree.md) | graphe de dépendances, ordre d'exécution, points d'entrée par objectif, contraintes dures | prouvé |

**Outils** : les scripts d'analyse réutilisables sont archivés dans
[`outils/`](outils/) — voir [07_outils_et_methodes.md](07_outils_et_methodes.md).

---

## 4. Par où commencer

- **Comprendre comment l'IA choisit** : `01_architecture_ia.md`, puis
  `02_moteur_fuzzy.md`, puis `03_profils_et_assets_ia.md`.
- **Comprendre comment une unité se déplace** : `04_pathfinding.md`, puis
  `05_collisions.md`.
- **Écrire un tutoriel** : `06_flux_commandes_et_authoring.md` §5.
- **Créer une carte** : `04_pathfinding.md` §2 et §8, puis
  `../HDRP/03_scenes_et_cartes.md`.
- **Créer une unité** : `06_flux_commandes_et_authoring.md` §7, puis
  `../HDRP/04_unites_et_donnees.md`.
- **Reproduire une mesure** : `07_outils_et_methodes.md`.
- **Éviter les erreurs déjà commises** : `08_echecs_et_pieges.md`.

---

## 5. Vue en une page

```
                 ┌──────────────────────────┐
                 │  RGame.dll (managé)      │
                 │  AIManager               │
                 │   ├ BuildFlatBuffer      │
                 │   ├ AIUpdateSimFrame 250ms
                 │   └ GetAIInputAction     │
                 └───────┬──────────┬───────┘
                         │          │
        SimFrame flatbuf │          │ InputActionQueue protobuf
                         ▼          ▲
                 ┌──────────────────┴───────┐
                 │  aiprogram.dll (IA)      │
                 │  7 systèmes, dans l'ordre│
                 │   Intel → FuzzyInput →   │
                 │   Defuzzify → IssueCommand
                 │   → TacticalGroup →      │
                 │   Emote → DebugView      │
                 └──────────┬───────────────┘
                            │ SimCommand (AbilityId, Position, Target)
                            ▼
                 ┌──────────────────────────┐
                 │  Simulation.dll          │
                 │  41 systèmes, dont       │
                 │   Pathfind → PathValidation
                 │   → Pathing (10 sous-sys)│
                 │   → Collision → Position │
                 └──────────────────────────┘
```

Le monde IA est **séparé** du monde simulation : il reçoit des copies
(`SimFrame`) et rend des commandes. Il ne partage ni registre EnTT ni
composants avec la simulation ; il a ses propres composants
`FuzzyLogicAI::*`.

---

## 6. Conventions de nommage

- Les types natifs sont écrits tels que la RTTI les expose :
  `Uncapped::SystemPathfind`, `Uncapped::PathStateComponent`,
  `Uncapped::FuzzyLogicAI::SystemDefuzzify`.
- Les composants EnTT sont identifiés par un **hash FNV-1a 32 bits** de
  `"struct Uncapped::<Nom>"`. Les hashs résolus sont dans
  [10_annexe_enums.md](10_annexe_enums.md) §5.
- Les offsets de champs managés sont ceux de `DiffableCs` (assembly retail
  décompilée), pas ceux d'une reconstruction.
- « RVA » = offset dans l'image ; « VA » = `0x180000000 + RVA` pour ces DLL.
