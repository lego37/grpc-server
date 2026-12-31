# RGame — cartographie de l'assembly managée du client retail

**Rôle** : documenter `RGame.dll`, l'assembly managée centrale du client
retail `37822`, et ses assemblys satellites : ce qu'ils contiennent, comment
ils sont composés, quels sous-systèmes ils portent et comment ils s'articulent
avec le moteur, la simulation native et les services.

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche « menus » : les écrans, prefabs et flux UI
  sont dans [`../ui_menus/`](../ui_menus/README.md) ;
- ce n'est pas une deuxième fiche « partie » : le boot, les scènes, les cartes,
  le HDRP et la simulation native sont dans [`../HDRP/`](../HDRP/README.md) ;
- ce n'est pas le journal du démarrage retail : il est dans
  [`../../demarrage/README_FR.md`](../../demarrage/README_FR.md) ;
- ce n'est pas la reconstruction Unity 6 : elle est dans
  [`../../unity/README_FR.md`](../../unity/README_FR.md).

Cette documentation est une **cartographie par sous-systèmes**. Elle dit où
chercher, ce qui est prouvé, et ce qui reste inféré. Elle ne recopie pas les
détails déjà établis ailleurs : elle renvoie vers la fiche qui fait autorité.

**Pour approfondir l'IA et la physique** : le moteur de décision
(`aiprogram.dll`), les règles floues, les profils, le pathfinding et les
collisions sont documentés dans
[`../IA_Navigation_Collisions/README.md`](../IA_Navigation_Collisions/README.md).

**Pour écrire du code à partir des méthodes managées** : le comportement
méthode par méthode (boot/init, FSM, pont `Simulation`, carte, réseau client,
gameplay, replay, données, plateforme) est dans
[`fonctions/README.md`](fonctions/README.md).

---

## 1. Niveaux de preuve

Les mêmes niveaux que dans le reste du dépôt :

| Niveau | Signification | Exemple |
|---|---|---|
| **prouvé** | lu dans un binaire, un asset ou un dump, ou observé en exécution | champ `_mainFSM` à `0x2B0` dans `GameAssembly.dll` |
| **inféré** | déduction à partir de plusieurs faits concordants, sans observation directe | **aucun cas dans ce dossier** : les transitions FSM sont prouvées ([`12`](12_echecs_limites_et_questions.md) §3.1–3.2) |
| **reconstruction** | code du projet Unity 6, pas le retail | `ripped_2026_2_0_0_level2_u6` |

**Limite majeure** : le `RGame.dll` exporté disponible dans
`serveur/analysis/uint32_test/RGame.dll` est une assembly .NET dont les corps
de méthodes sont des **stubs**. Les signatures, champs, offsets, attributs et
types sont exploitables ; l'**exécution** ne l'est pas. Toute preuve de
comportement vient de `GameAssembly.dll` désassemblé (adresses `0x18...`) ou
d'observations du client retail.

---

## 2. Chiffres clés

| Mesure | Valeur | Source |
|---|---:|---|
| Fichiers `.cs` dans `DiffableCs/RGame` | 2 125 | inventaire du 30/10/2026 |
| Fichiers `.cs` dans `RGame/Uncapped` | 2 109 | idem |
| Types dans `RGame/Uncapped` | 2 109 (1 669 classes, 217 structs, 136 interfaces, 87 enums) | idem |
| `MonoBehaviour` | 147 | idem |
| `ScriptableObject` | 92 | idem |
| ViewModels (`: ViewModel`) | 163 | idem |
| Fichiers UI (`Uncapped/UI`) | 511 | idem |
| Fichiers protobuf/gRPC générés (`RGame.Generated`) | 816 | idem |
| Signaux (`Uncapped/Signals`) | 84 | idem |
| Systèmes de gameplay (`Uncapped/Systems`) | 56 | idem |
| Fichiers IA (`Uncapped/AI`) | 22 | idem |
| Fichiers FTUE/objectifs (`Uncapped/ObjectiveFramework`) | 92 | idem |
| Tables Addressables requises | 50 | `RGameRequiredTables.cs` |
| États FSM de haut niveau | 14 | `RGameSingleton.cs` |

---

## 3. Les assemblys

| Assembly | Fichiers | Rôle | Référencé par `RGame.dll` |
|---|---:|---|---|
| `RGame` | 2 125 | coeur : FSM, UI, gameplay, replay, services | — |
| `RGame.Generated` | 816 | protobuf et clients gRPC générés | oui |
| `RGame.Collections` | 76 | collections natives, sparse sets, buffers | oui |
| `RGame.Util` | 56 | FSM générique, extensions, helpers | oui |
| `RGame.UI.DoozyRuntime.Bindy` | 40 | bindings et transformers UI | oui |
| `RGame.ObjectiveFramework` | 24 | assembly séparée du framework d'objectifs | oui |
| `RGame.Interfaces` | 18 | interfaces partagées | oui |
| `RGame.VariableRegister` | 18 | variables, options, configuration | oui |
| `RGame.FMath` | 15 | math fixe (non utilisée par `RGame.dll`) | non |
| `RGame.OdinInspector.Attributes` | 10 | attributs editor (doublon source) | non |
| `RGame.ConfigLoader` | 8 | chargement TOML / ligne de commande | oui |
| `RGame.Const` | 4 | constantes partagées | oui |
| `RGame.Instrumentation` | 4 | timings profiler | oui |

Les 92 fichiers `Uncapped/ObjectiveFramework` du dossier `RGame` sont le
**runtime** des objectifs ; l'assembly `RGame.ObjectiveFramework` (24 fichiers)
est une assembly séparée qui porte les types générés et quelques helpers. Ne
pas confondre les deux.

---

## 4. Plan des fiches

| Fiche | Contenu | État |
|---|---|---|
| [01_identite_et_structure.md](01_identite_et_structure.md) | identité du binaire, assemblys, namespaces, types, dépendances | première version |
| [02_cycle_de_vie_et_etats.md](02_cycle_de_vie_et_etats.md) | `RGameInit`, `RGameSingleton`, FSM à 14 états, arrêt | FSM prouvée |
| [03_services_et_composition.md](03_services_et_composition.md) | `ServiceManager`, `ServiceIntegration`, providers, signaux | première version |
| [04_reseau_front_et_game.md](04_reseau_front_et_game.md) | gRPC, front, matchmaking, connexion de partie, inputs | première version |
| [05_partie_simulation_et_gameplay.md](05_partie_simulation_et_gameplay.md) | `Simulation`, `RGameInstance`, systèmes, unités, IA | première version |
| [06_donnees_tables_et_progression.md](06_donnees_tables_et_progression.md) | tables Addressables, `StaticGameData`, progression, inventaire | première version |
| [07_options_variables_et_config.md](07_options_variables_et_config.md) | `VariableRegister`, TOML, ligne de commande, options | variables et CLI prouvées |
| [08_ui_et_viewmodels.md](08_ui_et_viewmodels.md) | architecture UI, ViewModels, contrôleurs, pools, bindings | première version |
| [09_replay.md](09_replay.md) | API `Replay`, FSM de lecture, intégration, renvoi HDRP | FSM et coroutine prouvées |
| [10_plateforme_audio_et_telemetrie.md](10_plateforme_audio_et_telemetrie.md) | Steam, audio, télémétrie, crash reporting | première version |
| [11_debug_outils_et_smoke_tests.md](11_debug_outils_et_smoke_tests.md) | terminal, commandes, smoke tests, profiling | smoke tests prouvés |
| [12_echecs_limites_et_questions.md](12_echecs_limites_et_questions.md) | échecs, pièges, questions ouvertes | vivant |

---

## 5. Par où commencer

- **Comprendre le démarrage** : `02_cycle_de_vie_et_etats.md`, puis
  [`../HDRP/01_pile_et_boot.md`](../HDRP/01_pile_et_boot.md).
- **Comprendre une partie** : `05_partie_simulation_et_gameplay.md`, puis
  [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md).
- **Comprendre l'UI** : `08_ui_et_viewmodels.md`, puis
  [`../ui_menus/README.md`](../ui_menus/README.md).
- **Comprendre les replays** : `09_replay.md`, puis
  [`../HDRP/10_replays.md`](../HDRP/10_replays.md).
- **Comprendre le réseau** : `04_reseau_front_et_game.md`, puis
  [`../../demarrage/README_FR.md`](../../demarrage/README_FR.md) et
  [`../../serveur/frontemu/README_FR.md`](../../serveur/frontemu/README_FR.md).

---

## 6. Conventions

- Les chemins de code sont relatifs à `DiffableCs/`.
- Les adresses `0x3...` des fiches `RGame` sont des **RVA** de
  `GameAssembly.dll`, telles que listées dans
  `serveur/analysis/names_index.tsv`. L'adresse absolue vaut
  `0x180000000 + RVA` ; les fiches `HDRP` utilisent directement l'adresse
  absolue (`0x183...`).
- Les offsets `0x...` entre parenthèses sont des offsets de champ dans les
  classes managées, tels que produits par le dump.
- Un « stub » désigne un corps de méthode vide dans `RGame.dll` exporté ; il
  ne prouve rien sur l'exécution.

---

## 7. Corrections récentes (30/10/2026)

- **FSM principale** : les transitions `Initial`, `MainMenu`,
  `PredictJoining`, `Joining`, `Loading`, `LoadingGameUI`, `InGame` et
  `PostGame` sont désormais **prouvées** par désassemblage de
  `GameAssembly.dll` ; les modes transitent dans des `Nullable<int>`
  (voir `02`).
- **Replay** : l'affirmation « options inertes » est **retirée**.
  `ReplayFiles`, `ReplaySmokeTest`, `ReplayStartFrame`, `ReplayEndFrame`,
  `PerfTest`, `ProfilingOutput` et `ProfileMarkersInFile` sont lus par le
  code retail ; `ShouldCapture` valide les bornes, `RunSmokeTestReplayUpdate`
  écrit un CSV en mode capture et lit à 16× sinon (voir `09`).
- **Ligne de commande** : `ParseVariableArguments` ne retient que
  `--nom valeur` ; `ParseAliases` ne reconnaît que `-frontoverride`, par
  comparaison **sensible à la casse**. Les noms exacts (`ReplayFiles`,
  `ReplayStartFrame`, `ReplayEndFrame`, `ReplaySmokeTest`) sont prouvés par
  `global-metadata.dat` (littéraux 13952, 13955, 13951, 13954) (voir `07`).
- **Smoke tests** : `RunSmokeTestReplayUpdate` a deux appelants prouvés
  (`RGameReplayFileState` et `RGameReplaySmokeTestState`) ; le build livré
  contient un `.rep` dans `StreamingAssets/SmokeTestReplay/` (voir `11`).

**Ce qui n'a pas marché** :

- `RGameConfigCommandLineLoader.ReadVariables` (`0x6AF170`) est un stub
  partagé `ret 0` ; le nom exact des arguments est néanmoins prouvé par
  `global-metadata.dat` + la comparaison case-sensitive de `ParseAliases`
  (voir `07`).
- Ghidra via MCP est trop lent sur `GameAssembly.dll` (timeout 330 s) ; les
  preuves de code viennent de `serveur/analysis/il2cpp_disasm.py`.
- Les corps IL de `RGame.dll` exporté restent des stubs : aucune preuve
  d'exécution ne peut en venir.

---

Dernière mise à jour : **30/10/2026**.
