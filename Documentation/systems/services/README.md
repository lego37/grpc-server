# Services — les 31 systèmes enregistrés (+2)

**Rôle** : une fiche par système, dans l'**ordre d'enregistrement** de
`RGameInstance.InitSystems` (prouvé). Chaque fiche suit le contrat
[`../../LEDGER/00_contrat_de_documentation.md`](../../LEDGER/00_contrat_de_documentation.md)
et donne : rôle, cartographie, flux, dépendances, points d'entrée, contraintes,
exemples techniques, recettes, preuves.

**Ordre de lecture** : [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md)
d'abord (contrat + boucle), puis la fiche du système.

| # | Fiche | Interfaces | État |
|---:|---|---|---|
| 01 | [directionalsectorsystem](01_directionalsectorsystem.md) | Job + Late + `IDirectionalSectorQuery` | **complet** |
| 02 | [representativesystem](02_representativesystem.md) | Late + `IRepresentativeQuery` | **complet** |
| 03 | [mapsystem](03_mapsystem.md) | — | **complet** |
| 04 | [fundsystem](04_fundsystem.md) | — | **complet** |
| 05 | [spawnworkersystem](05_spawnworkersystem.md) | — | **complet** |
| 06 | [expansioncreatedsystem](06_expansioncreatedsystem.md) | — | **complet** |
| 07 | [activationsystem](07_activationsystem.md) | — | **complet** |
| 08 | [healthsystem](08_healthsystem.md) | Update | **complet** |
| 09 | [unitfadesystem](09_unitfadesystem.md) | — | **complet** |
| 10 | [techsystem](10_techsystem.md) | — | **complet** |
| 11 | [selectioncirclesystem](11_selectioncirclesystem.md) | — | **complet** |
| 12 | [killstreaksystem](12_killstreaksystem.md) | — | **complet** |
| 13 | [unitinterpolationsystem](13_unitinterpolationsystem.md) | Job + `IDisposable` | **complet** |
| 14 | [timesystem](14_timesystem.md) | — | **complet** |
| 15 | [timelinesystem](15_timelinesystem.md) | Late | **complet** |
| 16 | [rangepreviewsystem](16_rangepreviewsystem.md) | `IDisposable` | **complet** |
| 17 | [balanceofpowersystem](17_balanceofpowersystem.md) | — | **complet** |
| 18 | [fixedrotationsystem](18_fixedrotationsystem.md) | Update | **complet** |
| 19 | [capacitysystem](19_capacitysystem.md) | — | **complet** |
| 20 | [tracersystem](20_tracersystem.md) | Late | **complet** (contrat) |
| 21 | [lightsystem](21_lightsystem.md) | Late | **complet** |
| 22 | [instancedvfxsystem](22_instancedvfxsystem.md) | Late | **complet** (contrat) |
| 23 | [largegroupaudiosystem](23_largegroupaudiosystem.md) | Update + Late | **complet** |
| 24 | [emotesystem](24_emotesystem.md) | — | **complet** (contrat) |
| 25 | [spraysystem](25_spraysystem.md) | — | **complet** (contrat) |
| 26 | [conditionstatstrackingsystem](26_conditionstatstrackingsystem.md) | — | **complet** |
| 27 | [lightlimitersystem](27_lightlimitersystem.md) | — | **complet** |
| 28 | [deathspawnprefabsystem](28_deathspawnprefabsystem.md) | Update | **complet** |
| 29 | [dynamicresolutionsystem](29_dynamicresolutionsystem.md) | Update | **complet** |
| 30 | [presentationlabelssystem](30_presentationlabelssystem.md) | — | **complet** |
| 31 | [frameratelimitersystem](31_frameratelimitersystem.md) | Update + `IDisposable` | **complet** |
| 32 | [debugdrawsystem](32_debugdrawsystem.md) | Job (non enregistré) | **complet** |
| 33 | [profilingsystem](33_profilingsystem.md) | Update (non enregistré) | **complet** |

**Convention** : `—` dans la colonne Interfaces signifie « `IGameplaySystem`
seul », donc piloté par événements (`FrameUpdatedEvent`, `UnitManager.*`,
signaux) et sans `Update`/`LateUpdate`.

**Renvois** : les systèmes `TracerSystem`, `InstancedVFXSystem`, `EmoteSystem`,
`SpraySystem` sont documentés fonctionnellement dans
[`../../vfx/`](../../vfx/README.md) ; leur fiche ici couvre le **contrat
système** (ordre, reset, dépendances) et renvoie pour le détail du rendu.