# Systèmes de gameplay managés (`Uncapped.Systems`)

**But** : documenter **toute la pile** des systèmes de gameplay managés du client
retail `37822` : le contrat (`IGameplaySystem` et dérivés), l'ordre
d'initialisation et d'exécution, les 31 systèmes enregistrés, les 2 systèmes non
enregistrés, leurs dépendances, leurs signaux, leurs buffers, leurs points
d'entrée et les recettes pour les reproduire ou les étendre.

**Périmètre** : `DiffableCs/RGame/Uncapped/Systems/` (99 types) +
`Systems/Settings/` (6 types) + `RGameInstance` (`InitSystems`,
`ProcessUpdate`, `ProcessLateUpdate`, `ResetSystems`) + les contrats consommés
(`IGameDependenciesProvider`, `Simulation`, `UnitManager`, `SignalRouter`,
`PresentationTime`, `ITimePresenter`).

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche VFX : `InstancedVFXSystem`, `TracerSystem`,
  `EmoteSystem`, `SpraySystem` sont documentés dans [`../vfx/`](../vfx/README.md) ;
  ici on documente leur **contrat système** et on renvoie ;
- ce n'est pas une deuxième fiche collections : `ComponentBuffer<T>`,
  `SimFrameComponentBuffers`, `EntityIdSet` sont détaillés au lot LOT-02 de la
  feuille de route ; ici on documente **comment les systèmes les lisent** ;
- ce n'est pas une fiche réseau : les deux appels `ProcessUpdate` de
  `ServiceManager` sont traités dans [`../reseau_et_steam/`](../reseau_et_steam/README.md).

**Avertissement** : les corps managés de `RGame.dll` sont des **stubs**. Toute
affirmation de comportement vient du désassemblage de `GameAssembly.dll`
(`serveur/analysis/_extract/`), des assets ou d'une observation runtime. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions d'adresse, pièges | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | tous les composants, modules et systèmes impliqués | **complet** |
| [02_contrat_et_ordre.md](02_contrat_et_ordre.md) | interfaces, `InitSystems`, `ProcessUpdate`, `Reset`, ordre exact | **complet** |
| [03_dependances_et_services.md](03_dependances_et_services.md) | matrice système → service → ce qu'il lit/écrit | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir, comment ajouter un système | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, IL2CPP, Burst/Jobs, HDRP, threading | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles (observer, patcher, reproduire) | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, alias de code, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes de vérification et résultats attendus | **complet** |
| [services/README.md](services/README.md) | index des 31 fiches système + 2 non enregistrés | **complet** |
| [settings/README.md](settings/README.md) | les 6 `*SystemSettings` | **complet** |
| [fonctions/README.md](fonctions/README.md) | comportement par méthode (`InitSystems`, boucles, `GetSystem`) | **complet** |

---

## 2. Résumé en une page

```text
Boot de partie
  RGameSingleton.PlayerGameInstance = new RGameInstance(...)
    RGameInstance.Init(unitManager, simulation, serverManager)
      -> Simulation (0x10), ServerManager (0x18), UnitManager (0x20)
      -> _simFrames = Simulation.SimFrames (0x80)
    RGameInstance.InitSystems(deps)
      -> new 31 systemes (ordre prouve, §02)
      -> _gameplaySystems : List<IGameplaySystem>
      -> _jobUpdateSteps   : IJobUpdate[] tries par MaxSteps
      -> _maxJobSteps      : max(MaxSteps)
      -> _updateSystems    : IUpdateGameSystem[]
      -> _lateUpdateSystems: ILateUpdateGameSystem[]

Chaque frame (Presentation, pas Simulation)
  RGameInstance.ProcessUpdate()
    PresentationTime.Update(Time.deltaTime)     // Now, NowUnmodified, Delta...
    GameServer.ProcessUpdate() ; FrontServer.ProcessUpdate()
    Simulation.PresentAvailableSimFrame()
    pour step in [0, _maxJobSteps-1]:
        pour chaque IJobUpdate: UpdateSteps(step, _maxJobSteps-1)
        JobHandle.ScheduleBatchedJobs()
    pour chaque IUpdateGameSystem: Update()

  RGameInstance.ProcessLateUpdate()
    SelectionCircleSystem.UpdateSelectionAndPreviewCircleVisuals()
    pour chaque ILateUpdateGameSystem: LateUpdate()

Fin de partie / reset
  RGameInstance.ResetSystems(mode)
    pour chaque IGameplaySystem: Reset(mode)
    UnitManager.Reset()
```

**Fait structurant** : seuls **7** systèmes ont un `Update`, **7** un
`LateUpdate` et **2** (enregistrés) un `IJobUpdate`. Les 18 autres sont
**pilotés par événements** (`Simulation.FrameUpdatedEvent`, `UnitManager.*`,
signaux) et n'exposent que `Reset`.

---

## 3. Les 31 systèmes enregistrés

| # | Système | Interfaces | Rôle court |
|---:|---|---|---|
| 1 | `DirectionalSectorSystem` | Job + Late | secteurs directionnels, représentants, hash de situation |
| 2 | `RepresentativeSystem` | Late + `IRepresentativeQuery` | unité représentante par groupe |
| 3 | `MapSystem` | — | carte, `MapBaseFund`, perspectives |
| 4 | `FundSystem` | — | ressources par armée (`SetRemainingResources`) |
| 5 | `SpawnWorkerSystem` | — | barres de progression de production d'ouvriers |
| 6 | `ExpansionCreatedSystem` | — | détection des expansions construites |
| 7 | `ActivationSystem` | — | barres d'activation / états initiaux |
| 8 | `HealthSystem` | Update | barres de vie, dégâts présentés |
| 9 | `UnitFadeSystem` | — | fondu des unités |
| 10 | `TechSystem` | — | recherche technologique |
| 11 | `SelectionCircleSystem` | — | cercles de sélection |
| 12 | `KillStreakSystem` | — | séries d'éliminations |
| 13 | `UnitInterpolationSystem` | Job + `IDisposable` | interpolation position/rotation, tourelles |
| 14 | `TimeSystem` | — | `ITimePresenter` et `TimeScale` |
| 15 | `TimelineSystem` | Late | `PlayableDirector` synchronisés au time scale |
| 16 | `RangePreviewSystem` | `IDisposable` | aperçu de portée |
| 17 | `BalanceOfPowerSystem` | — | équilibre des forces (HUD) |
| 18 | `FixedRotationSystem` | Update | rotation fixe (tourelles) |
| 19 | `CapacitySystem` | — | capacité de production |
| 20 | `TracerSystem` | Late | tracers/impacts (voir `vfx/06`) |
| 21 | `LightSystem` | Late | lumières d'unités |
| 22 | `InstancedVFXSystem` | Late | VFX GPU instanciés (voir `vfx/05`) |
| 23 | `LargeGroupAudioSystem` | Update + Late | audio de groupes |
| 24 | `EmoteSystem` | — | emotes (voir `vfx/07`) |
| 25 | `SpraySystem` | — | sprays (voir `vfx/07`) |
| 26 | `ConditionStatsTrackingSystem` | — | compteurs de conditions (kill/lost/produced) |
| 27 | `LightLimiterSystem` | — | limitation du nombre de lumières |
| 28 | `DeathSpawnPrefabSystem` | Update | prefabs de mort, débris |
| 29 | `DynamicResolutionSystem` | Update | résolution dynamique (PID) |
| 30 | `PresentationLabelsSystem` | — | labels de présentation |
| 31 | `FrameRateLimiterSystem` | Update + `IDisposable` | limite de frame rate, VSync |

**Non enregistrés dans `InitSystems`** : `DebugDrawSystem` (Job),
`ProfilingSystem` (Update) — voir
[`services/32_debugdrawsystem.md`](services/32_debugdrawsystem.md) et
[`services/33_profilingsystem.md`](services/33_profilingsystem.md).

---

## 4. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire la boucle de jeu | 02 → `fonctions/01_initsystems.md` → `fonctions/02_boucles.md` |
| Comprendre un système précis | `services/NN_<systeme>.md` |
| Ajouter un système | 02 → 04 |
| Diagnostiquer « rien ne bouge » | 02 → 07 |
| Reproduire/observer | 06 → 08 |
| Comprendre les buffers lus | 03 + `../RGame/05_partie_simulation_et_gameplay.md` |

---

## 5. Avancement

| Livrable | État |
|---|---|
| Index + 9 fiches transverses | **complet** |
| 31 fiches système | **complet** |
| 2 fiches systèmes non enregistrés | **complet** |
| 6 settings | **complet** |
| 5 fiches de fonctions | **complet** |
| Preuves (désassemblages) | **complet** : `serveur/analysis/_extract/` |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-01).

---

## 6. Conventions

- `VA = 0x180000000 + RVA` ; les RVA sont ceux de `names_index.tsv`.
- **prouvé** : lu dans un désassemblage, un asset ou un dump.
- **observé** : constaté au runtime (log, capture).
- **inféré** : déduit de plusieurs faits concordants, sans observation directe.
- **reconstruction** : proposition, pas le retail.
- Les offsets de champs (`+0x10`) sont ceux du dump managé (`Field offset`).