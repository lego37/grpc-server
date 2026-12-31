# Feuille de route — ce qui reste à documenter

**Rôle** : dire **exactement** ce qui n'est pas encore documenté dans Battle Aces,
pourquoi c'est important pour l'exécution du jeu, dans quel ordre le traiter, et
comment savoir qu'un sujet est terminé.

**Statut** : proposition — l'ordre d'exécution doit être validé avant de
commencer un lot.

**Dernière mesure** : 2026-11-08, build retail `37822`, après LOT-22 (commit
`0e58771`).

**Ce document ne documente rien** : il planifie. Chaque lot produit ses propres
fiches, selon le contrat [`00_contrat_de_documentation.md`](00_contrat_de_documentation.md).

---

## 0. Comment utiliser ce document

1. Lire §2 pour connaître l'écart réel.
2. Choisir un lot dans §5 (ou valider l'ordre du
   §10).
3. Ouvrir la fiche détaillée du lot (`§6` à `§9`) : elle liste le code, l'état
   actuel, les livrables et les preuves à produire.
4. Utiliser l'annexe A pour la liste **exhaustive** des types à couvrir.
5. Cocher le lot dans §15 quand il est terminé.

---

## 1. Ce que « documenté » veut dire ici

Un sujet est **documenté** quand une fiche permet d'**écrire du code** sans
relire le binaire : rôle, cartographie, flux, dépendances, points d'entrée,
contraintes, signatures, recettes, preuves. C'est le contrat
[`00_contrat_de_documentation.md`](00_contrat_de_documentation.md).

Trois niveaux sont distingués dans toute la feuille de route :

| Niveau | Sens | Exemple |
|---|---|---|
| **complet** | fiche conforme au contrat, reproduite et vérifiée | `vfx/`, `warpath/`, `steam/` |
| **partiel** | sujet cité, parfois décrit, mais pas de fiche actionnable | `RGame/05` pour les 31 systèmes |
| **absent** | le nom du type n'apparaît nulle part | `ObjectiveFramework` (5 % des types) |

La mesure automatique de `§2` compte les types **mentionnés** : c'est un
**majorant** de la couverture. Un type cité dans un tableau de famille compte
comme « mentionné » alors qu'il n'est pas documenté. Les deux chiffres à retenir
sont donc : **74 % mentionnés**, et **beaucoup moins réellement documentés**.

---

## 2. Tableau de bord mesuré

### 2.1 Volumétrie

| Mesure | Valeur |
|---|---:|
| Fichiers `.cs` dans `DiffableCs` | 15 240 |
| Dossiers d'assemblies (tous) | 137 |
| Assemblies **de jeu** (`RGame*`, `Assembly-CSharp*`) | 15 |
| Types dans les assemblies de jeu | **3 764** |
| Namespaces de jeu | **58** |
| Types mentionnés dans `Documentation/` | 3 720 (**99 %**) |
| Types jamais mentionnés | **35**, tous hors périmètre (voir §13) |

### 2.2 Couverture par namespace (extrait)

Mesuré par [`serveur/analysis/_audit_doc_coverage.py`](../../serveur/analysis/_audit_doc_coverage.py).

> Le corpus de mesure est `Documentation/` **hors `LEDGER/`** : le LEDGER
> (journal, registre, feuille de route) cite des types sans les documenter.
> L'inclure rendrait la mesure instable et auto-réalisatrice.

| Namespace | Fichiers | Types | Mentionnés | % | Verdict |
|---|---:|---:|---:|---:|---|
| `Uncapped` | 1 406 | 1 607 | 1 297 | **81 %** | partiel (capacités + objectifs + animation + audio + données + visibilité + IA + conditions + carte/entrées + quêtes/social) |
| `Uncapped.UI` | 485 | 508 | 508 | **100 %** | **complet** (LOT-12) |
| `Uncapped.ObjectiveFramework` | 112 | 119 | 119 | **100 %** | **complet** (LOT-05) |
| `Uncapped.Systems` | 50 | 99 | 99 | **100 %** | **complet** (LOT-01) |
| `Uncapped.Signals` | 84 | 86 | 86 | **100 %** | **complet** (LOT-03) |
| `Uncapped.Collections` | 34 | 56 | 56 | **100 %** | **complet** (LOT-02) |
| `Uncapped.Collections.ComponentBuffers` | 19 | 21 | 21 | **100 %** | **complet** (LOT-02) |
| `IE.RichFX` | 46 | 63 | 24 | 38 % | absent |
| `Uncapped.FogOfWar` | 8 | 9 | 9 | **100 %** | **complet** (LOT-09) |
| `Uncapped.AI` | 22 | 22 | 22 | **100 %** | **complet** (LOT-10) |
| `Uncapped.Extensions` | 16 | 19 | 4 | 21 % | absent |
| `(global)` (`Assembly-CSharp`) | 54 | 92 | 15 | 16 % | absent |
| `GameManagerPb` | 11 | 21 | 10 | 48 % | partiel |
| `MatchmakingPb` | 4 | 9 | 3 | 33 % | partiel |
| `Uncapped.UI.Doozy.Runtime.Bindy.Transformers` | 39 | 42 | 21 | 50 % | partiel |
| `Uncapped.Flatbuffers` | 89 | 89 | 89 | 100 % | **complet** |
| `CommonPb` / `GamePb` / `FrontPb` | 504 | 527 | 491 | 93 % | quasi complet |

> `Uncapped.Flatbuffers` est déjà couvert par
> [`../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md`](../reseau_et_steam/rgame_generated/06_sim_et_flatbuffers.md) :
> ne pas le recompter comme manque.

### 2.3 Ce que la mesure ne dit pas

- elle ne mesure pas la **qualité** d'une fiche : `RGame/05` cite 31 systèmes
  dans un tableau, ce qui les fait compter comme « mentionnés » ;
- elle ne couvre pas les **assets** (objets, prefabs, tables) : ils sont comptés
  séparément dans les lots ;
- elle ne couvre pas le **natif** (`Simulation.dll`, `GameAssembly.dll`) : il est
  traité par [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md)
  et [`../HDRP/`](../HDRP/README.md).

---

## 3. Déjà complet — ne pas refaire

| Domaine | Dossier | Volume | Ce qui est couvert |
|---|---|---:|---|
| Deck d'unité | [`../deck_unite/`](../deck_unite/README.md) | 16 fiches + 11 fonctions | slots, flags, loadout, 3D UI, Hangar, chargement |
| Cosmétiques | [`../cosmetiques/`](../cosmetiques/README.md) | 15 fiches + 9 fonctions | slots, labels, items, couleurs, emotes/sprays, aperçus |
| Steam | [`../steam/`](../steam/README.md) | 16 fiches + 5 fonctions | inventaire, craft, achat, Cloud, microtransactions |
| Warpath (battle pass) | [`../warpath/`](../warpath/README.md) | 13 fiches + 5 fonctions | modèle, progression, récompenses, premium |
| VFX | [`../vfx/`](../vfx/README.md) | 16 fiches + 5 fonctions | événements, manager/pool, GPU instancié, tracers, décalques |
| UI / menus | [`../ui_menus/`](../ui_menus/README.md) | 15 fiches + 13 services + 12 shaders | écrans, navigation, lifecycle, canvas, shaders |
| HDRP / scènes / unités | [`../HDRP/`](../HDRP/README.md) | 13 fiches | pipeline, cartes, unités, replays, dépendances/entrées |
| Réseau / backend | [`../reseau_et_steam/`](../reseau_et_steam/README.md) | 10 fiches + 11 services | contrats, protos, gRPC, flatbuffers |
| IA / navigation / collisions | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) | 11 fiches + 14 fonctions | moteur natif, fuzzy, profils, commandes |
| `RGame` (cartographie) | [`../RGame/`](../RGame/README.md) | 12 fiches + 9 fonctions | structure, cycle de vie, services, simulation |

**Règle** : un lot ci-dessous ne doit **pas** re-documenter ces domaines ; il
peut les compléter par des renvois.

---

## 4. Partiel — à compléter, pas à refaire

| Sujet | Fiche existante | Ce qui manque |
|---|---|---|
| Systèmes de gameplay | [`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md) §2.1 | comportement, ordre, `Reset`, jobs, dépendances |
| ViewModels | [`../RGame/08_ui_et_viewmodels.md`](../RGame/08_ui_et_viewmodels.md) | 154 VM non énumérés, flux par écran |
| Profils IA | [`../IA_Navigation_Collisions/03_profils_et_assets_ia.md`](../IA_Navigation_Collisions/03_profils_et_assets_ia.md) | lien avec `AIProfileObject` managé et les règles HQ |
| Fog of War | [`../RGame/05`](../RGame/05_partie_simulation_et_gameplay.md) §5.2, [`../ui_menus/shaders/05_sg_ui_minimap.md`](../ui_menus/shaders/05_sg_ui_minimap.md) | `FogOfWarManager`, compute, overlay pass |
| Protos secondaires | [`../reseau_et_steam/rgame_generated/`](../reseau_et_steam/rgame_generated/README.md) | champs/oneofs de `GameManagerPb`, `MatchmakingPb`, `DiscoveryPb`, `PartyPb`, `RewardPb` |
| Replay | [`../HDRP/10_replays.md`](../HDRP/10_replays.md) | spectateur, `SpectatedPlayerOption`, `SpectatorPlaybackScalar` |
| Modèle de données | [`../RGame/12_echecs_limites_et_questions.md`](../RGame/12_echecs_limites_et_questions.md) Q19–Q20 | format `IntegerElement`, `GlobalConfigDefinition → GameConfig` |

---

## 5. Vue d'ensemble des lots

`Charge` : S ≤ 1 session · M = 2–4 · L = 5–10 · XL > 10 sessions.

### Phase 1 — P0, socle d'exécution

| Lot | Sujet | Types | Charge | Débloque |
|---|---|---:|---|---|
| LOT-01 | Systèmes de gameplay (31 enregistrés) | 105 | XL | la boucle de partie, l'ordre d'update, `Reset` — **terminé** : [`../systems/`](../systems/README.md) |
| LOT-02 | Collections + component buffers | 77 | L | lecture/écriture de l'état de simulation |
| LOT-03 | Catalogue des 86 signaux | 86 | M | câblage services ↔ systèmes, flux de boot — **terminé** : [`../signals/`](../signals/README.md) |
| LOT-04 | Capacités, ciblage, coûts, statuts | ~91 | XL | cast, cooldowns, HUD d'aptitudes, règles IA — **terminé** : [`../abilities/`](../abilities/README.md) |

### Phase 2 — P1, contenu de partie

| Lot | Sujet | Types | Charge | Débloque |
|---|---|---:|---|---|
| LOT-05 | `ObjectiveFramework` + 207 assets | 119 | XL | FTUE, tutoriels, Proving Grounds — **terminé** : [`../objectives/`](../objectives/README.md) |
| LOT-06 | Animation, Animancer, events | 47 | L | animation d'unités, triggers synchronisés — **terminé** : [`../animation/`](../animation/README.md) |
| LOT-07 | Audio (containers, mixers, announcer) | 36 | L | pipeline audio — **terminé** : [`../audio/`](../audio/README.md) |
| LOT-08 | `EntityConfig`, prédicats, valeurs | 69 | L | données, valeurs, tables, conversion — **terminé** : [`../entity_config/`](../entity_config/README.md) |
| LOT-09 | Fog of War + minimap | 9 | M | visibilité, minimap, overlay — **terminé** : [`../fog_of_war/`](../fog_of_war/README.md) |
| LOT-10 | IA managée (profils, règles) | 22 | M | profils, règles, lien natif — **terminé** : [`../ai_managed/`](../ai_managed/README.md) |
| LOT-11 | Conditions, exigences, labels | 135 | L | tout le système de conditions — **terminé** : [`../conditions/`](../conditions/README.md) |

### Phase 3 — P2, présentation et méta

| Lot | Sujet | Types | Charge | Débloque |
|---|---|---:|---|---|
| LOT-12 | ViewModels restants | 202 | XL | écrans secondaires, dialogues — **terminé** : [`../ui_vm/`](../ui_vm/README.md) |
| LOT-13 | Map, caméra, entrées | 13 | M | caméra, minimap, contrôles — **terminé** : [`../world_input/`](../world_input/README.md) |
| LOT-14 | Quêtes, alertes, social | 20 | M | daily/weekly, pings, party — **terminé** : [`../quests_social/`](../quests_social/README.md) |
| LOT-15 | Protos secondaires | 248 | M | champs/oneofs/services complets — **terminé** : [`../reseau_et_steam/rgame_generated/annexes/README.md`](../reseau_et_steam/rgame_generated/annexes/README.md) |
| LOT-16 | Replay / spectateur | 3 | S | observation, replay UI — **terminé** : [`../replay/`](../replay/README.md) |

### Phase 4 — P3, annexes et intégrations

| Lot | Sujet | Types | Charge | Débloque |
|---|---|---:|---|---|
| LOT-17 | `Assembly-CSharp` global | 92 | M | colorblind, fullscreen, réglages — **terminé** : [`../assembly_csharp/`](../assembly_csharp/README.md) |
| LOT-18 | `IE.RichFX` | 63 | M | effets d'image — **terminé** : [`../richfx/`](../richfx/README.md) |
| LOT-19 | Fixed-point et maths | 17 | S | déterminisme, conversions — **terminé** : [`../fixed_point/`](../fixed_point/README.md) |
| LOT-20 | Utilitaires et extensions | 48 | M | helpers transverses — **terminé** : [`../utils/`](../utils/README.md) |
| LOT-21 | Intégrations tierces utilisées | 96 | M | DOTween, Bindy, WebView, TextAnimator, Odin — **terminé** : [`../integrations/`](../integrations/README.md) |
| LOT-22 | Packages non référencés | 82 assemblies | S | preuve asset+code — **terminé** : [`../packages/`](../packages/README.md) |
| LOT-23 | Types `Uncapped` restants | 276 | M | types non rattachés — **terminé** : [`../uncapped_reste/`](../uncapped_reste/README.md) |

**Total des types non mentionnés couverts par les lots** : ~1 397 (les lots se
recoupent : un type de `Uncapped.Systems` peut aussi être cité par LOT-02).

---

## 6. Phase 1 — P0 (socle d'exécution)

> Ces quatre lots sont **prioritaires** parce que tous les autres en dépendent :
> sans eux, on ne peut ni lire l'état de simulation, ni savoir dans quel ordre
> les systèmes tournent, ni reproduire une partie.

### LOT-01 — Systèmes de gameplay managés (P0)

**Volume** : `Uncapped.Systems` 99 types + `Uncapped.Systems.Settings` 6 types,
56 fichiers. **Charge : XL.**

**Code** : `DiffableCs/RGame/Uncapped/Systems/` et
`DiffableCs/RGame/Uncapped/Systems/Settings/`.

**État actuel** : un tableau de familles dans
[`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md) §2.1
(4 lignes regroupant 31 systèmes). Seuls les 4 systèmes VFX/tracer ont une fiche
complète ([`../vfx/`](../vfx/README.md)).

**Ce qui manque** :

- le **contrat** exact : `IGameplaySystem.Reset(ResetMode)`,
  `IUpdateGameSystem.Update()`, `ILateUpdateGameSystem.LateUpdate()`,
  `IJobUpdate.MaxSteps` / `UpdateSteps(stepIndex, lastStep)` ;
- l'**ordre d'enregistrement** (prouvé : `RGameInstance.InitSystems`
  `0x183DE1510`, 31 systèmes, liste en
  [annexe A §A.1](09_roadmap_annexes/annexe_a_inventaire_types.md)) ;
- l'**ordre d'exécution** réel (tableaux `_updateSystems` / `_lateUpdateSystems`,
  jobs triés par `MaxSteps`) ;
- le comportement de chacun des 27 systèmes non VFX : `FundSystem`,
  `CapacitySystem`, `ActivationSystem`, `HealthSystem`, `TechSystem`,
  `SpawnWorkerSystem`, `ExpansionCreatedSystem`, `UnitInterpolationSystem`,
  `FixedRotationSystem`, `RepresentativeSystem`, `DirectionalSectorSystem`,
  `SelectionCircleSystem`, `RangePreviewSystem`, `UnitFadeSystem`,
  `LightSystem`, `LightLimiterSystem`, `KillStreakSystem`, `BalanceOfPowerSystem`,
  `TimelineSystem`, `TimeSystem`, `MapSystem`, `ConditionStatsTrackingSystem`,
  `DeathSpawnPrefabSystem`, `PresentationLabelsSystem`, `DynamicResolutionSystem`,
  `FrameRateLimiterSystem`, `LargeGroupAudioSystem` ;
- les **2 systèmes non enregistrés** (`DebugDrawSystem`, `ProfilingSystem`) :
  pourquoi ils existent, qui les instancie ;
- `ResetSystems(ResetMode)` et ce que « soft » et « hard » remettent à zéro.

**Débloque** :

- répondre aux questions 9–12 de
  [`../RGame/12_echecs_limites_et_questions.md`](../RGame/12_echecs_limites_et_questions.md)
  (cadence, seuil de rattrapage, checksums) ;
- comprendre pourquoi une unité « saute » ou « tourne mal » à la reconstruction
  (`UnitInterpolationSystem`, `FixedRotationSystem`) ;
- reproduire une partie sans le client : ordre des systèmes et dépendances ;
- documenter LOT-02, LOT-03, LOT-08 et LOT-11 (ils consomment ces systèmes).

**Dépend de** : LOT-02 (buffers), LOT-03 (signaux).

**Livrables** : `Documentation/systems/`
— `README.md`, `00_sources_et_preuves.md`, `01_contrat_et_ordre.md`,
`02_economie.md`, `03_combat_et_etats.md`, `04_presentation_et_rendu.md`,
`05_temps_et_cadence.md`, `06_jobs_et_parallelisme.md`,
`07_systemes_non_enregistres.md`, `08_points_entree.md`, `09_recettes.md`,
`10_pieges_et_limites.md`, `11_verifications.md`, `fonctions/` (1 fiche par
système non VFX).

**Preuves à produire** : `il2cpp_disasm.py` sur chaque `Reset`/`Update`/
`LateUpdate`, `_il2cpp_type_refs.py` pour les appelants, ordre réel via
`InitSystems` + `_updateSystems`.

---

### LOT-02 — Collections et component buffers (P0)

> **Statut : terminé (2026-11-07)** — livrables dans [`../collections/`](../collections/README.md).
> Couverture : `Uncapped.Collections` + `Uncapped.Collections.ComponentBuffers`
> = **77 types, 0 absent**. Toutes les affirmations sont **prouvées** par
> désassemblage (concrete instantiations pour les génériques) ; les limites
> restantes sont explicites dans
> [`../collections/07_pieges_et_limites.md`](../collections/07_pieges_et_limites.md).

**Volume** : `Uncapped.Collections` 56 types + `ComponentBuffers` 21 types,
53 fichiers. **Charge : L.**

**Code** : `DiffableCs/RGame/Uncapped/Collections/`,
`DiffableCs/RGame.Collections/Uncapped/Collections/`,
`.../Collections/ComponentBuffers/`.

**État actuel** : cités 26 fois, jamais décrits. Les fiches
[`../RGame/05`](../RGame/05_partie_simulation_et_gameplay.md) et
[`../deck_unite/10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md)
les mentionnent sans contrat.

**Ce qui manque** :

- `ComponentBuffer<T>` / `ComponentArrayBuffer<T>` /
  `IReadOnlyComponentBuffer<T>` : indexation par `entityId`, trous, `Valid` ;
- `EntityComponentBuffers` et `SimFrameComponentBuffers` : quels buffers existent,
  qui les remplit, à quel frame ;
- `NativeSparseDataSet<T>`, `NativeSparseSet`, `EntityIdSet`,
  `AbstractSparseSet` : sparse set, `LookupResult`, itération ;
- `UnitSelectionSet` / `UnitSet` / `LedUnitSet` : sélection, contrôle ;
- `FixedCapacityArray<T>`, `FixedCapacityArrayView<T>`, `OrderedDictionary` ;
- `SimFrameCollection`, `ComponentLookup`, `HitByEventData`, `StatusEffectData`,
  `SelfDestructAuthorizationData` ;
- `SimFrameComponentBufferUsageMetrics` (métriques d'usage).

**Débloque** :

- **lire l'état de simulation** (PV, position, vélocité, statuts, capacité,
  tech) sans deviner les offsets ;
- écrire un système compatible (LOT-01) ;
- comprendre les buffers de présentation utilisés par VFX et l'interpolation ;
- débloquer LOT-04 (statuts), LOT-08 (stats), LOT-09 (vision).

**Dépend de** : rien (couche basse).

**Livrables** : `Documentation/collections/` — `README.md`,
`01_sparse_sets.md`, `02_componentbuffers.md`, `03_entityid_et_selection.md`,
`04_buffers_natifs_et_jobs.md`, `05_simframe_buffers.md`, `06_recettes.md`,
`07_pieges_et_limites.md`, `fonctions/` (5 fiches).

**Preuves à produire** : signatures, offsets, `_il2cpp_type_refs.py` pour les
producteurs/consommateurs, tests de lecture sur une capture de frame.

---

### LOT-03 — Catalogue des signaux (P0)

> **Statut : terminé (2026-11-07)** — livrables dans [`../signals/`](../signals/README.md).
> Couverture : `Uncapped.Signals` = **86 types, 0 absent**. Le mécanisme, l'ordre
> de distribution (ex-« inféré »), le cycle d'abonnement et la carte
> producteurs/abonnés sont **prouvés** par désassemblage + `il2cpp.json`.
> Limites explicites : [`../signals/07_pieges_et_limites.md`](../signals/07_pieges_et_limites.md).

**Volume** : `Uncapped.Signals` 86 types, 84 fichiers ; + `Uncapped.UI.Signals`
10 (lot UI). **Charge : M.**

**Code** : `DiffableCs/RGame/Uncapped/Signals/`.

**État actuel** : **complet** — le mécanisme `SignalRouter` est documenté
([`../signals/services/01_signalrouter.md`](../signals/services/01_signalrouter.md))
et les **86 types** le sont dans
[`../signals/services/`](../signals/services/README.md) ; la carte
producteurs/abonnés est en
[`../signals/fonctions/04`](../signals/fonctions/04_carte_producteurs_consommateurs.md).

**Ce qui manque** : pour chaque signal — champs, type, émetteur(s), abonné(s),
thread, moment du cycle de vie.

Signaux critiques non documentés (extrait) :

| Signal | Ce qu'il porte | À vérifier |
|---|---|---|
| `CapacityInitializedSignal` | capacité d'une armée | qui l'émet, qui l'écoute |
| `CapacityReleaseSignal` | libération de capacité | idem |
| `HealthComponentInitializedSignal` | PV présentés | `HealthSystem` ↔ HUD |
| `MapLoadedSignal` | carte prête | ordre de boot |
| `ReadyToPlaySignal` | partie prête | entrée en jeu |
| `StartFTUESignal` / `QuitFTUESignal` | FTUE | `ObjectiveFramework` |
| `PlayerCanIssueInputCommandsSignal` | input | `TogglePlayerInputState` |
| `InsufficientResourcesSignal` | coût | HUD |
| `InvalidUnitPlacementSignal` | placement | HUD |
| `ExpansionBuiltSignal` | expansion | `ExpansionCreatedSystem` |
| `CountdownFinishedSignal` | décompte | intro de partie |
| `RegisterKillStreakSignal` / `RegisterTimelineSignal` | enregistrement | `KillStreakSystem`, `TimelineSystem` |
| `ControlGroupChangedSignal` | groupes | UI / input |
| `ReturnedToMainMenuSignal` | sortie de partie | cleanup |
| `ResetSystemsAndManagersSignal` | reset | `RGameInstance` |

**Débloque** :

- répondre aux questions 1–4 de
  [`../RGame/12`](../RGame/12_echecs_limites_et_questions.md) (flags de
  prédiction, transitions de tutoriel) ;
- reconstruire le **flux de boot** et les transitions de menu sans inférence ;
- documenter LOT-01, LOT-05, LOT-11, LOT-12 (chaque système/écran est câblé par
  signal).

**Dépend de** : rien ; **débloque** : presque tout.

**Livrables** : `Documentation/signals/` — `README.md`,
`01_mecanisme_et_contrat.md`, `02_signaux_jeu.md`, `03_signaux_presentation.md`,
`04_signaux_ui_et_menu.md`, `05_signaux_reseau_et_session.md`,
`06_tableau_emetteur_abonne.md`, `07_recettes.md`, `08_verifications.md`.

**Preuves à produire** : `_il2cpp_type_refs.py <Signal>` pour chaque struct
(émetteurs), `Subscribe<...>` / `Publish(...)` dans les désassemblages.

---

### LOT-04 — Capacités et combat (P0)

**Volume** : ~91 types de `Uncapped` (heuristique) + protos `GamePb`
(`AbilityConfig`, `ProjectileConfig`, …). **Charge : XL.**

> **Statut : terminé (2026-11-07)** — livrables dans [`../abilities/`](../abilities/README.md).
> Couverture : **118 types** `Uncapped` + **57 messages** `GamePb` (0 absent).
> Mapping `CastType` → caster, ordre du composite, `MetCost`/`CanCast` et
> conversions proto↔runtime **prouvés** par désassemblage ; limites explicites :
> [`../abilities/07_pieges_et_limites.md`](../abilities/07_pieges_et_limites.md).

**Code** : `DiffableCs/RGame/Uncapped/Ability*.cs`, `.../Condition*Ability*.cs`,
`RGame.Generated/GamePb/AbilityConfig.cs`.

**État actuel** : partiel. `../deck_unite/` couvre les **slots** d'aptitudes,
pas le **cast**. `../IA_Navigation_Collisions/` couvre les règles IA qui
utilisent les aptitudes.

**Ce qui manque** :

- `AbilityDefinition` / `AbilityConfig` / `AbilityGroup` : hiérarchie, champs,
  `AbilityGroupType`, `AbilityGroupUIVisibilityState` ;
- cast : `ActivateAbility`, `AbilityCostResult`, `AlwaysCastable`,
  `CastAbilityCondition`, `CastAbilityNearLatestUnitCondition` ;
- ciblage : `AbilityButtonActivationStatus`, `AbilitySlotEditorAttribute`,
  `BestPositionResult`, `IUnitTargetInputData` ;
- statuts : `ApplyStatusEffectAbilityDefinition`,
  `ApplyStatusEffectsAbilityConfig` (lié à `StatusEffect`,
  `StatusEffectDefinition`, `StatusEffectTable`) ;
- aptitudes spécifiques : `AttackAbilityDefinition`, `BuildExpansionAbilityConfig`,
  `BuildUnitFromDeckAbilityDefinition`, `AttachUnitArmyAbilityDefinition` ;
- coûts et répétition : `AbilityRepeatTimeElement`, `AbilityRepeatTimeTable`.

**Débloque** :

- comprendre **comment une aptitude est castée** (validation, coût, ciblage,
  cooldown) : prérequis pour le HUD et pour l'IA ;
- relier `GamePb.AbilityConfig` aux assets `AbilityDefinition` ;
- débloquer LOT-08 (stats) et LOT-10 (règles IA).

**Dépend de** : LOT-02, LOT-08.

**Livrables** : `Documentation/abilities/` — `README.md`,
`01_modele_de_donnees.md`, `02_chargement_et_assets.md`, `03_cast_et_validation.md`,
`04_ciblage_et_indicateurs.md`, `05_couts_et_cooldowns.md`, `06_statuts.md`,
`07_aptitudes_specifiques.md`, `08_points_entree.md`, `09_recettes.md`,
`10_pieges_et_limites.md`, `fonctions/` (6 fiches).

**Preuves à produire** : désassemblage de `AbilityCasterFactory`,
`ContextualAbilityCaster`, `AbilityCaster`, `AbilityGroup` ; inventaire des
assets `AbilityDefinition`/`AbilityGroup` par `fileID` de `m_Script`.

---

## 7. Phase 2 — P1 (contenu de partie)

### LOT-05 — ObjectiveFramework (FTUE et Proving Grounds) (P1)

> **Statut : terminé (2026-11-07)** — livrables dans [`../objectives/`](../objectives/README.md).
> Couverture : **119 types, 0 absent** + **207 assets** (dont 2 StateGraph
> Visual Scripting). Le modèle, le flux, les unités de graphe et les états sont
> documentés et prouvés (désassemblage + JSON des graphes). Limites explicites :
> [`../objectives/07_pieges_et_limites.md`](../objectives/07_pieges_et_limites.md).

**Volume** : 119 types (112 fichiers) + **207 assets** structurants.
**Charge : XL.**

**Code** : `DiffableCs/RGame/Uncapped/ObjectiveFramework/` (92 fichiers) +
`DiffableCs/RGame.ObjectiveFramework/` (24 fichiers : `ObjectiveStatus`,
`ObjectiveMetaID`, `IContextValue`, `IObjectiveMeta`,
`IObjectiveContextProvider`, `ObjectiveUIController`, `UITutorialTipController`,
`CounterUIController`, contextes UI).

**État actuel** : **5 %** des types mentionnés (6 sur 119). Aucune fiche.
`../RGame/01` signale les deux assemblies ; `../RGame/12` §4.4 signale les deux
`ObjectiveFramework`.

**Découverte structurante** : les missions sont des **graphes Unity Visual
Scripting** sérialisés dans les `.asset` (`Unity.VisualScripting.FlowState` +
unités personnalisées `Uncapped.ObjectiveFramework.*`). La logique n'est donc
pas dans le C# seul : elle est dans les assets. Toute fiche doit décrire les
**unités** et la **façon dont les graphes les enchaînent**.

**Assets identifiés par `fileID` de `m_Script`** (voir
[annexe A §A.15](09_roadmap_annexes/annexe_a_inventaire_types.md)) :

| Classe | Assets |
|---|---:|
| `ObjectiveDefinition` | 136 |
| `DynamicTutorialTipDefinition` | 26 |
| `MenuObjectiveStepDefinition` | 22 |
| `DynamicTutorialTipGroupDefinition` | 16 |
| `OpponentObjectiveDefinition` | 3 |
| `ProvingGroundsDefinition` | 2 |
| `ObjectiveController` | 1 |
| `MissionDefinition` | 1 |

**Ce qui manque** :

- modèle : `ObjectiveDefinition`, `MissionDefinition`,
  `DynamicObjectiveDefinition`, `OpponentObjectiveDefinition`,
  `MenuObjectiveStepDefinition`, `TargetPopupUIDefinition`,
  `DynamicTutorialTipDefinition`, `DynamicTutorialTipGroupDefinition` ;
- exécution : `ObjectiveController` (`Init`, `StartMission`, `ProcessLateUpdate`),
  `ObjectiveOwner` (`LoadAsset`, `PreEnterCleanUp`, `EnterObjective`,
  `ExitObjective`, `UpdateActiveTask`, `CleanUpTaskHistory`), `ObjectiveStatus` ;
- méta/exécutables : `IObjectiveMeta`, `IExectuableMeta`, `ConditionalExectuable`,
  et les ~60 unités (`ArmyBuildExpansion`, `ArmyTechUp`,
  `AttackMoveArmyToMarker`, `HighlightDeckEdit`, `HighlightMainMenuButton`,
  `SpawnUnitTypeOnMarker`, `WaitForArmyWin`, `WaitForUnitSpawn`, `ZipTie`…) ;
- contexte UI : `IObjectiveContextProvider`, `IContextValue`,
  `UIFocusContextValue(s)`, `WorldFocusContextValue`,
  `UIFloatingKeyboardContextValue`, `LocStringArgsContextValue` ;
- liens avec le reste : `MenuObjectiveOwner`, `ObjectiveUIController`,
  `RGameObjectiveUIController`, `TargetedPopupUITrigger`,
  `FocusFirePopupUITrigger`, `GuardianShieldPopupUITrigger`.

**Débloque** :

- FTUE, tutoriels menu et **Proving Grounds** (seul contenu solo) ;
- répondre aux questions 3–4 de [`../RGame/12`](../RGame/12_echecs_limites_et_questions.md)
  (`RGameTutorial02State` vs `RGameLegacyTutorial02State`) ;
- fournir un **modèle de mission reproductible** (asset + graphe + conditions).

**Dépend de** : LOT-03 (signaux), LOT-11 (conditions), LOT-08 (données).

**Livrables** : `Documentation/objectives/` — `README.md`,
`01_modele_de_donnees.md`, `02_cycle_de_vie_objectif.md`,
`03_objective_owner.md`, `04_objective_controller.md`,
`05_unites_visual_scripting.md`, `06_conditions_et_meta.md`,
`07_ui_et_highlights.md`, `08_tutoriels_menu.md`,
`09_proving_grounds.md`, `10_assets_et_graphes.md`, `11_recettes.md`,
`12_pieges_et_limites.md`, `fonctions/` (8 fiches).

**Preuves à produire** : désassemblage `ObjectiveController.Init/StartMission`,
`ObjectiveOwner.*`, `ConditionalExectuable`, `ObjectiveUpdateNode` ; extraction
des graphes Visual Scripting (types d'unités utilisés, transitions).

---

### LOT-06 — Animation et événements d'animation (P1)

> **Statut : terminé (2026-11-07)** — livrables dans [`../animation/`](../animation/README.md).
> Couverture : **51 types, 0 absent** (fichiers `Uncapped` d'animation). Le pont
> Animancer, le choix single/random, les marqueurs de timeline et la
> synchronisation sim sont **prouvés** par désassemblage. Limites explicites :
> [`../animation/07_pieges_et_limites.md`](../animation/07_pieges_et_limites.md).

**Volume** : 47 types de `Uncapped` + 14 fichiers liés à Animancer.
**Charge : L.**

**Code** : `DiffableCs/RGame/Uncapped/Animation*.cs`, `.../Anim*.cs`,
`RGame/Uncapped/Animancer*.cs`.

**État actuel** : 5 mentions éparses. Aucune fiche.

**Ce qui manque** :

- `AnimancerComponent` et le pont jeu ↔ Animancer (`AnimancerComponentClip`,
  `AnimancerPerfRig`, `AnimancerTestRig`) ;
- événements : `AnimationEventRunTime`, `AnimationEventSingleRunTime`,
  `AnimationEventRandomRunTime`, `AnimationEventPostUpdater`,
  `AnimationEventHandle`, `AnimationEventLabelDelegate` ;
- synchro : `AnimationSyncPostUpdater`, `AnimationSyncTriggerEventConfig`,
  `AnimationSyncTriggerEventHandle`, `AnimationSimSyncMode` ;
- triggers : `AnimationTriggerEventConfig`, `AnimationTriggerEventHandle` ;
- clips : `ClipConfig`, `ClipConfigRandom`, `ClipSelection`, `ClipSelectionRandom`,
  `BaseClipConfig`, `AnimationMaskFadeProperties`, `AnimationTimeLine` ;
- audio playable : `AudioContainerPlayable`, `AudioContainerPlayableAsset`.

**Débloque** :

- déclenchement correct des VFX/impacts **synchronisés sur l'animation** ;
- compréhension des `AnimationEvent*EventConfig` déjà rencontrés dans
  [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) ;
- reconstruction visuelle des unités dans le projet Unity 6.

**Dépend de** : LOT-01 (`UnitInterpolationSystem`), LOT-05 pour les triggers.

**Livrables** : `Documentation/animation/` — `README.md`,
`01_cartographie.md`, `02_animancer.md`, `03_evenements.md`,
`04_synchronisation.md`, `05_clips_et_masques.md`, `06_recettes.md`,
`07_pieges_et_limites.md`, `fonctions/` (4 fiches).

---

### LOT-07 — Audio (P1)

> **Statut : terminé (2026-11-08)** — livrables dans [`../audio/`](../audio/README.md).
> Couverture : **79 types, 0 absent** (le périmètre réel dépasse l'estimation de
> 36). Le flux `PlayAudio`, le dispatch des conteneurs, le pool de sources, les
> canaux/limites, le mixage, l'announcer et la musique sont **prouvés** par
> désassemblage.

**Volume réel** : 79 types de `Uncapped` + assets `AudioContainer`/
`SoundCollection`/announcer. **Charge : L → XL.**

**Code** : `DiffableCs/RGame/Uncapped/Audio*.cs`, `.../Sound*.cs`,
`.../Announcer*.cs`, `.../Mixer*.cs`, `.../MusicManager.cs`,
`.../Localized*`, `.../Loop*/Parallel*/Random*/Sequence*Container*.cs`.

**Faits structurants** :

- `AudioManager.PlayAudio` (`0x183B3A090`) est le **point unique** de lecture :
  `CanPlaySoundEvent` (`0x183B38A20`) puis `TryGetPlaybackContext`
  (`0x183B3A7C0`, contexte **poolé**) ;
- `AudioManager.LateUpdate` (`0x183B392C0`) met à jour sources + canaux ; toute
  exception logge « AUDIO CRASHED » et fait `set_enabled(false)` ;
- 6 états de conteneur : `Loop` `0x183B2DCE0`, `Parallel` `0x183B30530`,
  `Random` `0x183B31F00`, `Sequence` `0x183B32500`, `Mixer` `0x183B2EEF0`,
  `Null` `0x183B2FA20` ;
- `AudioSourceManager.MaxAudioObjectCount = 512` ;
- `SoundCollectionState.GetNextSoundClip` (`0x183CBD0C0`) =
  `ResetState` + `RandomCollection.GetNextItem(RandomStyle)` ;
- `AudioEventConfig.Trigger` (`0x183BAB0D0`) délègue au pipeline d'événements ;
  `Play` (`0x183BAB180`) applique les `IAudioProperty` puis `PlayAudio` ;
- `MusicManager` joue des `AudioContainer` via un `AudioOwner` dédié.

**Débloque** : tout le son du jeu (unités, announcer, musique, mixage), et les
`AudioEventConfig` du pipeline d'événements.

**Dépend de** : LOT-03, LOT-06 (Timeline/playables), LOT-11.

**Livrables** : `Documentation/audio/` — `README.md`, `00_sources_et_preuves.md`,
`01_cartographie_stack.md`, `02_flux_execution.md`, `03_dependances.md`,
`04_points_entree_et_extensions.md`, `05_contraintes.md`, `06_recettes.md`,
`07_pieges_et_limites.md`, `08_verifications.md`, `09_modele_de_donnees.md`,
`10_chargement_et_assets.md`, `11_mixage_et_canaux.md`,
`12_announcer_et_musique.md`, `13_composants_et_evenements.md`,
`services/` (10 fiches), `fonctions/` (6 fiches).

---

### LOT-08 — `EntityConfig`, données et prédicats (P1)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../entity_config/`](../entity_config/README.md). Couverture : **89 types,
> 0 absent** (le périmètre réel dépasse l'estimation de 69). `FromProto`,
> attributs, prédicats, modificateurs, tables `IntKey`/`IntTable` et conversion
> `GlobalConfig` sont **prouvés** par désassemblage.

**Volume réel** : 89 types (`Uncapped` + `GamePb`). **Charge : L → XL.**

**Code** : `DiffableCs/RGame/Uncapped/EntityConfig*.cs`, `.../IEntityConfig*.cs`,
`.../IntegerElement`2.cs`, `.../IntTable`2.cs`, `.../IntKey`1.cs`,
`.../*LabelFilter*.cs`, `.../GlobalConfig*.cs`, `.../GameDataConverter.cs`,
`.../*ToProto.cs`, `.../*Definition.cs` (32), `RGame.Generated/GamePb/`.

**Faits structurants** :

- `EntityConfig.FromProto` (`0x183E6CB70`) construit le runtime : labels →
  `SparseSet`, abilities via `StaticTables.GetAbilityConfig` (`0x183E722D0`),
  `AttackConfig.FromProto` (`0x1837AFAD0`) ; warning si `UnitType` introuvable ;
- `EntityConfig.GetAttributeValue` (`0x183E6DD90`) renvoie `0` si absent ;
- `IntegerElement` : `_edit`@`0x10`, `_id`@`0x14` ; `IntKey` : `0` invalide,
  `0xFFFFFFFF` custom ;
- prédicats : `AlwaysFails` = `false`, `DoesSplashDamage` =
  `AttrSplashDamageRadius > 0`, `HasLabel` = `PassCriteria` (au moins un / tous) ;
- modificateurs : `ConditionalValueMultiplier`, `PerCost`, `PerSupply`,
  `OverrideUnitRange` ;
- `GlobalConfigToProto.ToProto` (`0x183DB25E0`) : temps float →
  `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`) ; `FromProto`
  (`0x183E6F820`) copie les `long` en `int` et convertit 3 `LabelFilter`.

**Débloque** :

- calculer les **dégâts, portées, multiplicateurs** sans le client ;
- répondre à Q19–Q20 (`IntegerElement`, `GlobalConfigDefinition → GameConfig`) ;
- débloquer LOT-04 (aptitudes) et LOT-10 (IA).

> **Repéré par LOT-11** : l'enum `TraitsFilter` (`All=0`, `DomainSpecific=1`,
> `NonDomainSpecific=2`, `RGame/Uncapped/TraitsFilter.cs`) n'a pas été inclus
> dans les 89 types ; il relève des traits d'entité. À intégrer lors d'une
> passe de complétion de LOT-08.

**Dépend de** : LOT-02, LOT-04 (abilities/attack/unit).

**Livrables** : `Documentation/entity_config/` — `README.md`,
`00_sources_et_preuves.md`, `01_cartographie_stack.md`, `02_flux_execution.md`,
`03_dependances.md`, `04_points_entree_et_extensions.md`, `05_contraintes.md`,
`06_recettes.md`, `07_pieges_et_limites.md`, `08_verifications.md`,
`09_modele_entityconfig.md`, `10_valeurs_calculees_et_predicats.md`,
`11_tables_et_integer_element.md`, `12_conversion_config.md`,
`13_definitions_transverses.md`, `14_assets_et_chargement.md`,
`services/` (8 fiches), `fonctions/` (6 fiches).

---

### LOT-09 — Fog of War et minimap (P1)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../fog_of_war/`](../fog_of_war/README.md). Couverture : **33 types,
> 0 absent** (le périmètre réel dépasse l'estimation de 9 : Fog of War,
> minimap **et** plugin volumétrique). `Init`, `TrackUnits`, compute de
> visibilité, blur, overlay HDRP, minimap et simulation LBM sont **prouvés**
> par désassemblage.

**Volume réel** : 33 types (`Uncapped.FogOfWar`, `Uncapped`, `LQT`, `GamePb`).
**Charge : M → L.**

**Code** : `DiffableCs/RGame/Uncapped/FogOfWar/`, `.../Minimap*.cs`,
`.../ArmyMinimapColors.cs`, `.../DebugModifyFogOfWarCommand.cs`,
`RGame.VariableRegister/Uncapped/FogOfWarQuality.cs`,
`VolumetricWarFogRuntime/LQT/`, `RGame.Generated/GamePb/DebugModifyFogOfWarCommand.cs`.

**Faits structurants** :

- `FogOfWarManager.Init` (`0x183D9E680`) crée `VisibilityRendererCompute` +
  `Blur`, s'abonne aux événements/signaux ; compute shader requis
  (`"Visibility compute shader missing on FogOfWarManager"`) ;
- `VisibilityRendererCompute` dessine le masque (`MaxFoWUnitCount = 2000`,
  thread group 8), `Blur.Apply` (`GAUSSIAN3/5`, `ANTIALIAS`, `_BlurAmount`) ;
- `FogOfWarOverlayPass.Render` (`0x183DA2050`) fait `HDUtils.DrawFullScreen` ;
- `FogOfWarQuality` : `Overlay=0`, `VolumetricLow=1`, `VolumetricHigh=2` ;
  `ShouldUseOverlay` = `quality == 0`, `ShouldUseVolumetric` = `quality != 0` ;
- `MinimapManager.Initialize` (`0x183B4CB80`) + `RegisterNewUnits`
  (`0x183B52080`) + `MinimapComputeLayer` ;
- plugin `LQT` : `VolumetricFogOfWar.OnEnable` (`0x1854A0430`) +
  `VolumetricWarFogSimulation.DoSimulation` (`0x18549BD40`, LBM D3Q19/D3Q27).

**Débloque** : visibilité réelle des unités, minimap, brouillard volumétrique ;
sans cela, toute reconstruction affiche l'armée ennemie.

**Dépend de** : LOT-02 (buffers), LOT-03 (signaux), LOT-13 (caméra/entrées).

**Livrables** : `Documentation/fog_of_war/` — `README.md`,
`00_sources_et_preuves.md`, `01_cartographie_stack.md`, `02_flux_execution.md`,
`03_dependances.md`, `04_points_entree_et_extensions.md`, `05_contraintes.md`,
`06_recettes.md`, `07_pieges_et_limites.md`, `08_verifications.md`,
`09_fogofwar_manager.md`, `10_visibility_compute.md`, `11_overlay_et_blur.md`,
`12_volumetrique.md`, `13_minimap.md`, `14_modele_de_donnees.md`,
`services/` (6 fiches), `fonctions/` (5 fiches),
`annexes/shaders_et_kernels.md` (interface des compute shaders extraite des bundles).

---

### LOT-10 — IA managée (P1)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../ai_managed/`](../ai_managed/README.md). Couverture : **57 types,
> 0 absent** (le périmètre réel dépasse l'estimation de 22 : règles + runtime +
> bridge natif). Le lien `AIFuzzyTuning` → `BuildFlatBuffer` → `AIProgram` est
> **prouvé** par désassemblage.

**Volume réel** : 57 types (`Uncapped.AI` + runtime/authoring `Uncapped`).
**Charge : M → L.**

**Code** : `DiffableCs/RGame/Uncapped/AI/`, `.../AIProfile*.cs`,
`.../AIFuzzyTuning.cs`, `.../AIManager.cs`, `.../AIPlayer*.cs`,
`.../AIProgram.cs`, `.../AIDeck*.cs`, `.../AICharacter*.cs`,
`.../AICheatModifier*.cs`, `.../AIManagementConfigDefinition.cs`,
`.../RuleEntry`1.cs`, `.../RulesList`1.cs`.

**Faits structurants** :

- `AIFuzzyTuning.Rules` = `[SerializeReference] IRuleOrganizer[]` ;
  `GetAllRules` énumère Unit → HQ → UnitAbility → Tactical (`0x1837B7B90`) ;
- `HQRule.get_Rules` (`0x183DA6D00`) concatène `RuleInputs` +
  `SharedRuleInputs` ;
- `AIManager.UpdateAIRuleData` (`0x183B96720`) → `BuildFlatBuffer`
  (`0x183B94650`) → `byte[]` épinglé → `AIProgram.AIUpdateRule` ;
- `BuildFlatBuffer` sérialise `FuzzySet`, `CrispWeightValue`,
  `AIUnitDataFloat/Tag` (`0x1839F5BA0`, `0x1839F5FE0`, `0x1839F6180`,
  `0x1839F72A0`) ;
- `AIProgram` = 15 delegates P/Invoke (`AIInit`, `AIStep`, `AIUpdateRule`,
  `GetAIInputAction`, `AICreateWorld`, ...) ;
- `AIProfile.ToProto` (`0x183E1C5B0`) → `AIConfigDefinition.ToProto`
  (`0x183DFFB30`) ; `AIManagementConfigDefinition.ToProto` (`0x183E0C640`).

**Débloque** : comprendre la difficulté adaptative, remplacer un profil, relier
`GamePb.AIPlayerAssignment*` aux assets.

**Dépend de** : LOT-04 (aptitudes), LOT-08 (stats), LOT-11 (labels, à venir).

**Livrables** : `Documentation/ai_managed/` — `README.md`,
`00_sources_et_preuves.md`, `01_cartographie_stack.md`, `02_flux_execution.md`,
`03_dependances.md`, `04_points_entree_et_extensions.md`, `05_contraintes.md`,
`06_recettes.md`, `07_pieges_et_limites.md`, `08_verifications.md`,
`09_modele_de_donnees.md`, `10_regles_et_organizers.md`, `11_lien_natif.md`,
`12_runtime_aiplayer.md`, `services/` (6 fiches), `fonctions/` (5 fiches).

> **Ne pas dupliquer** le moteur fuzzy/natif : renvoyer à
> [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md).

---

### LOT-11 — Conditions, exigences et labels (P1)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../conditions/`](../conditions/README.md). Couverture : **135 types, 0
> absent** (le périmètre réel dépasse l'estimation de ~85 : le lot couvre aussi
> les exigences, les caches et les filtres de quête).

**Volume réel** : 135 types (`Uncapped` + `Uncapped.Collections`).
**Charge : L.**

**Code** : `DiffableCs/RGame/Uncapped/*Condition*.cs`, `.../ICondition`1.cs`,
`.../*Requirement*.cs`, `.../*Label*.cs`, `.../EventRequirement*.cs`,
`.../GenericLabelFilter`1.cs`, `RGame.Collections/Uncapped/PresentationLabelCache.cs`.

**Faits structurants** :

- `Condition` (abstrait) porte `LogicOperator` (`+0x10`) et
  `Evaluate(EventContext)` ; `FetchContextValue` remplit l'UI ;
- `GroupCondition.Evaluate` (`0x183BC31F0`) et `NotCondition.Evaluate`
  (`0x183BC4140`) délèguent au combineur AND/OR
  `EvaluateRequirement` (`0x183BD1650`) ;
- les conditions de labels passent par `CheckCurrentSimFrameLabelRequirement`
  (`0x183BD0D30`) → `PassesSimFrameLabels` (`0x183BD12B0`) ;
- `PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) mappe les sets
  `SimPresentationLabelType` → `PresentationLabelType` ;
- `EventRequirementElement.MeetRequirement` (`0x183E1CFB0`) = `Requirement` ET
  `EvaluateRequirement(Conditions)` ;
- `EventRequirementConditional.ResolveEventRequirement` (`0x183BDA680`) :
  table (`+0x10`) ou `CustomRequirement` (`+0x18`) ;
- `AIManager.UpdateLabelBufferFromSim` (`0x183B972B0`) →
  `Simulation.TryUpdateSimLabelsBuffer` (`0x183E626D0`) → `AIProgram`.

**Débloque** : tout l'`EventCollection`/`UnitStateEvent` (déjà documenté côté
VFX) devient **utilisable**. Débloque LOT-05 (objectifs), LOT-10 (IA),
LOT-12 (UI).

**Dépend de** : LOT-02, LOT-08.

**Livrables** : `Documentation/conditions/` — `README.md`,
`00_sources_et_preuves.md`, `01_cartographie_stack.md`, `02_flux_execution.md`,
`03_dependances.md`, `04_points_entree_et_extensions.md`, `05_contraintes.md`,
`06_recettes.md`, `07_pieges_et_limites.md`, `08_verifications.md`,
`09_contrat_conditions.md`, `10_conditions_par_domaine.md`,
`11_labels_et_caches.md`, `12_exigences_evenement.md`, `services/` (6 fiches),
`fonctions/` (5 fiches).

---

## 8. Phase 3 — P2 (présentation et méta)

### LOT-12 — ViewModels et écrans restants (P2)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../ui_vm/`](../ui_vm/README.md). Couverture : **202 types, 0 absent**
> (`Uncapped.UI` atteint **100 %**). Les types cités en exemple
> (`BreakingNewsDialogVM`, `CBTReturningPlayerDialogVM`, `BundlePreviewVM`,
> `BattlepassProgressVM`, `FogOfWarSettingModel`, `BindableBoolLogicOperator`,
> `Uncapped.UI.DragAndDrop`) étaient **déjà** couverts par `ui_menus/` ; LOT-12
> documente les 202 restants.

**Volume réel** : 202 types (`Uncapped.UI`). **Charge : XL.**

**Faits structurants** :

- les ViewModels (`*VM`) suivent `Initialize` → `Inject` → `RefreshViewModel`
  → `Release` ; certains injectent menu **et** jeu (`InGamePlayerProfileVM`) ;
- les models observables notifient via `IModelObserver` ;
- les `*SettingModel` suivent `CreateModel` → `LoadSetting` → `ApplyChange`
  → `ResetSetting` (± `RevertSetting`) ;
- opérateurs de binding prouvés : `BindableIntSumOperator` `a+b` (`0x183C7AAA0`),
  `BindableIntDifferenceOperator` `a-b` (`0x183C7AA50`),
  `TagTextWithColorOperator` `<color=#HEX>text</color>` (`0x183C7AAF0`) ;
- `UIGameCompletedContent` arrête la simulation (`Coroutine_EndSimulation`) ;
- `FullScreenModeSettingModel.UncappedToUnityScreenMode` (`0x183D0F570`).

**Débloque** : reproduire les écrans secondaires, les dialogues et les
comportements de données ; verrouille définitivement la carte UI.

**Dépend de** : LOT-11, LOT-03 (`Uncapped.UI.Signals`).

**Livrables** : `Documentation/ui_vm/` — `README.md`,
`00_sources_et_preuves.md`, `01_cartographie_stack.md`, `02_flux_execution.md`,
`03_dependances.md`, `04_points_entree_et_extensions.md`, `05_contraintes.md`,
`06_recettes.md`, `07_pieges_et_limites.md`, `08_verifications.md`,
`09_viewmodels.md`, `10_models_et_reglages.md`,
`11_binding_et_convertisseurs.md`, `12_composants_ui_et_accessors.md`,
`services/` (6 fiches), `fonctions/` (5 fiches).

---

### LOT-13 — Map, caméra et entrées (P2)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../world_input/`](../world_input/README.md). Couverture : **13 types, 0
> absent**. Les types principaux de la roadmap (`MapSystem`, `MapMarkerDef`,
> `CameraController`, `CameraFrustumRenderer`, `CameraOnLocation`,
> `PlayerInputHandler`, `MinimapInputHandler`, `CursorElement`,
> `FilteredInputActionListener`, `TimeMarker`) étaient **déjà** couverts par
> `systems/`/`ui_menus/` ; LOT-13 documente les 13 restants.

**Volume réel** : 13 types (`Uncapped`). **Charge : M.**

**Faits structurants** :

- `MapMarkerDefExtension.FindMarker` (`0x183B174D0`) résout un `Marker` via
  `Predicate<Marker>` + `UnitHitTestUtility` ; message d'échec
  `"map require MapMarkerList for MoveTo script node to function"` ;
- `MapEventOwner` : `Init(uint armyId)` (`0x183DBAA80`),
  `TriggerEvent(IUnitEventData)` (`0x183DBAF00`) ;
- `CameraShakeEventData.Trigger` (`0x183BBC350`) ;
- `SignalInputAction.Subscribe` (`0x183B7EF50`) /
  `Unsubscribe` (`0x183B7F020`) ; `SignalInputSubscriber`
  (`IPlayerInputSubscriber`) ;
- `BindButtonToInputAction.PerformButtonDown/Up` (`0x183E9AC00` / `0x183E9AC30`) ;
- `ColliderFilter.Flags` = `Click|Drag|MeleeVfx|RangedVfx` (`AllFlags = 15`).

**Débloque** : contrôles, caméra, marqueurs de carte, entrées remappables.

**Dépend de** : LOT-03.

**Livrables** : `Documentation/world_input/` — `README.md`,
`00_sources_et_preuves.md`, `01_carte_et_marqueurs.md`, `02_camera.md`,
`03_entrees_et_bindings.md`, `04_dependances_et_flux.md`, `05_recettes.md`,
`06_pieges_et_limites.md`, `07_verifications.md`, `services/` (3 fiches),
`fonctions/` (2 fiches).

---

### LOT-14 — Quêtes, alertes et social (P2)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../quests_social/`](../quests_social/README.md). Couverture : **20 types,
> 0 absent**.

**Volume réel** : 20 types (`Uncapped`). **Charge : M.**

**Faits structurants** :

- `QuestUtil.GetResultCount(List<QuestRuntimeState>, IQuestFilter)`
  (`0x183DD6750`) filtre via `IQuestFilter` ; `QuestItem.ToProto`
  (`0x183DD9D80`) → `QuestConfig` ;
- `AlertContext.Create` (`0x183B24450`) recycle via
  `GenericPool<AlertContext>` ; `AlertEventCreator.Initialize`
  (`0x183B220F0`) s'abonne à `GameCreatedEvent`/`SimulationShutdownEvent` ;
- `AlertType` (24 valeurs) / `AlertPriority` (`QueuePlay`/`ImmediatePlay`) ;
- `PingType : IntegerElement<PingType, PingTable>` (`Cadences`,
  `DisplayVariants`, `DetermineCastPosition`) ;
- `LocalPlayerInfoCache`/`PlayerMatchEntry` (`Reset`) ;
- `FTUEArmyToProto.ToProto` (`0x183DB0A70`) / `UpdateDynamicConfig`
  (`0x183DAFE50`) ; `UIPlayerFunds.UpdateFunds` (`0x183EAE890`).

> Rappel : `QuestFilterManager`, `IQuestFilter`,
> `Active/All/Completed/CurrentQuestsFilter` et `QuestFilterType` sont dans
> LOT-11 ([`../conditions/services/05_filtres_quete.md`](../conditions/services/05_filtres_quete.md)).

**Débloque** : daily/weekly, pings, alertes in-game, données joueur.

**Dépend de** : LOT-03, LOT-11.

**Livrables** : `Documentation/quests_social/` — `README.md`,
`00_sources_et_preuves.md`, `01_quetes_et_filtres.md`, `02_alertes_et_pings.md`,
`03_donnees_joueur.md`, `04_dependances_et_flux.md`, `05_recettes.md`,
`06_pieges_et_limites.md`, `07_verifications.md`, `services/` (3 fiches),
`fonctions/` (2 fiches).

---

### LOT-15 — Protos secondaires (P2)

> **Statut : terminé (2026-11-08)** — annexes régénérées dans
> [`../reseau_et_steam/rgame_generated/annexes/`](../reseau_et_steam/rgame_generated/annexes/README.md).
> Couverture : **248 types, 0 absent** sur les 9 namespaces secondaires
> (`GameManagerPb`, `MatchmakingPb`, `DiscoveryPb`, `PartyPb`, `RewardPb`,
> `ExternalPb`, `AccountPb`, `DataPb`, `BusinessIntelligencePb`).

**Volume réel** : 248 types (9 namespaces), 596 messages, 81 énumérations,
11 services. **Charge : M.**

**Faits structurants** :

- le générateur `serveur/analysis/rgame_generated_inventory.py` rend
  désormais, par namespace : **messages** (champs + `oneof` + **usage client**),
  **énumérations**, **énumérations `oneof`** (`*OneofCase`), **services**
  (`*Service` + RPC duplex), **infrastructure gRPC** (`*ServiceBase`,
  `*ServiceClient`, `*PbReflection`, `__Helper_MessageCache`) et un
  **inventaire exhaustif des types** ;
- chaque RPC est en flux **duplex** (`stream` en entrée et en sortie) ; les
  messages sont des champs d'un `oneof` dans les enveloppes
  `*ServerConsumer`/`*ClientConsumer` ;
- l'**usage client** est déduit de la présence du type dans les consumers
  (`*ClientConsumer` = reçu, `*ServerConsumer` = envoyé) ;
- les libellés d'enums C# perdent le préfixe proto (`BUILD_RECOVERED` →
  `Recovered`) : comparer par **numéro**.

**Débloque** : décoder une capture réseau sans deviner, compléter l'émulateur
front.

**Dépend de** : rien.

**Livrables** : `Documentation/reseau_et_steam/rgame_generated/annexes/` —
9 annexes de namespace complétées (`GameManagerPb`, `MatchmakingPb`,
`DiscoveryPb`, `PartyPb`, `RewardPb`, `ExternalPb`, `AccountPb`, `DataPb`,
`BusinessIntelligencePb`) + `README.md`, `index_messages.md`,
`index_enums.md`, `index_services.md`, `sans_descripteur.md`,
`Sim_et_Flatbuffers.md`, `FrontPb.md`, `GamePb.md`, `CommonPb.md`.
Preuves brutes : `Documentation/reseau_et_steam/preuves/2026-11-08/rgame_generated/`.

---

### LOT-16 — Replay et spectateur (P2)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../replay/`](../replay/README.md). Couverture : **3 types, 0 absent**.
> Le reste du replay (`Replay`, `ReplayFrameAllocator`, `GamePb.Replay`,
> `UIInGameReplayController`, format `.rep`) était **déjà** couvert par
> [`../RGame/09_replay.md`](../RGame/09_replay.md) et
> [`../HDRP/10_replays.md`](../HDRP/10_replays.md) ; LOT-16 les relie et
> documente les types manquants.

**Volume réel** : 3 types (`SpectatorPlaybackScalar`, `SpectatedPlayerOption`,
`UIObserverContent`). **Charge : S.**

**Faits structurants** :

- `SpectatorPlaybackScalar.GetScaledValue` (`0x183DE1290`) : linéaire 1:1 en
  slo-mo si `UseTruePlaybackScalingInSloMo` (`+0x14`), sinon échelle
  logarithmique bornée par `LogScalar` (`[Range(0.05,1)]`) ;
- `SpectatorPlaybackSettings` assemble 5 scalars (Sfx, Music, Animation, Vfx,
  Distortion) entre `MinPlaybackSpeed`/`MaxPlaybackSpeed` ;
- `SpectatedPlayerOption` = record (`Name`, `ArmyId`, `IEquatable`), classe
  imbriquée de `UIInGameReplayController` ;
- `UIObserverContent.UpdateSpectatorCount` (`0x183B76E60`) écrit `"{0}"`
  (`0x186B51450`) via `TMP_Text.SetText` (`0x184D95270`) ;
- `LockedSpectatorCamera` suit l'armée spectatée (`UpdatePresentationCamera`
  `0x183DDA830`, `PeekFrame` `0x183DDB200`).

**Débloque** : mode spectateur, replay UI.

**Dépend de** : LOT-13.

**Livrables** : `Documentation/replay/` — `README.md`,
`00_sources_et_preuves.md`, `01_spectateur.md`, `02_replay_ui.md`,
`03_dependances_et_flux.md`, `04_recettes.md`, `05_pieges_et_limites.md`,
`06_verifications.md`, `services/` (2 fiches), `fonctions/` (2 fiches).

---

## 9. Phase 4 — P3 (annexes et intégrations)

---

### LOT-17 — `Assembly-CSharp` global (P3)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../assembly_csharp/`](../assembly_csharp/README.md). Couverture :
> **92 types, 0 absent** (`(global)` = **100 %**), via **13 noms uniques**
> (les 15 `MonoScriptData` et 51 `__StaticArrayInitTypeSize` sont dupliqués par
> assembly).

**Volume réel** : 92 types (13 noms uniques). **Charge : M.**

**Faits structurants** :

- `Colorblindness` (post-process HDRP) : `Setup` (`0x1807CE4A0`) charge
  `HDRPSamples/ColorblindFilter` et loggue une erreur si absent ; `Render`
  (`0x1807CE680`) règle `_Intensity` et active un keyword `_TYPE_*` par type ;
- `FullscreenSamplesEffectSelection` : sélecteur de démo plein écran
  (`InstantiateNewEffect` `0x1807CFA50`) ;
- `SamplesShowcase`, `InteractiveSquishSSU`, `LinkDirectionalToCustomNightSky`,
  `CustomizeHighlightColor` : scripts de scène ;
- types générés (compilateur Unity/DOTS) : `MonoScriptData`,
  `__StaticArrayInitTypeSize`, `__JobReflectionRegistrationOutput__<hash>` —
  documentés une fois, jamais édités.

**Débloque** : options d'accessibilité (colorblind), effets plein écran.

**Livrables** : `Documentation/assembly_csharp/` — `README.md`,
`00_sources_et_preuves.md`, `01_scripts_globaux.md`, `02_colorblindness.md`,
`03_fullscreen.md`, `04_infrastructure_generee.md`,
`05_dependances_et_flux.md`, `06_recettes.md`, `07_pieges_et_limites.md`,
`08_verifications.md`, `services/` (2 fiches), `fonctions/` (2 fiches).

---

### LOT-18 — `IE.RichFX` (P3)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../richfx/`](../richfx/README.md). Couverture : **63 occurrences, 0 absent**
> (**60 noms uniques** : `ShaderIDs` est imbriqué dans 4 fichiers).

**Volume réel** : 60 types (55 effets + 5 utilitaires). **Charge : M.**

**Faits structurants** :

- chaque effet est un `CustomPostProcessVolumeComponent` chargé par le shader
  `Hidden/InanEvin/RichFX/<Effet>` (`Shader.Find` + `new Material`, ou
  `CoreUtils.CreateEngineMaterial` pour `BloomStreak` — `0x1807EA150`) ;
- paramètres `VolumeParameter` à partir de `+0x48` (`ClampedFloatParameter`,
  `ColorParameter`, `TextureParameter`, `GradientParameter`, ...) ;
- `BloomStreak` maintient un `Dictionary<int, StreakPyramid>` de mips
  (`RTHandle`) ;
- familles : bloom/streaks (3), couleur (17), blur/déformation (18),
  glitch/cadrage/overlay (19), gradient/utilitaires (3) ;
- `Glitch` est stateful (état temporel + graine pseudo-aléatoire).

**Débloque** : reproduire les effets d'image (bloom, blur directionnel, chroma),
utilisés dans les cinématiques et l'UI.

**Livrables** : `Documentation/richfx/` — `README.md`,
`00_sources_et_preuves.md`, `01_cartographie.md`, `02_bloom_et_streaks.md`,
`03_filtres_couleur.md`, `04_blur_et_deformation.md`, `05_glitch_et_cadrage.md`,
`06_gradient_et_utilitaires.md`, `07_dependances_et_flux.md`, `08_recettes.md`,
`09_pieges_et_limites.md`, `10_verifications.md`, `services/` (5 fiches),
`fonctions/` (2 fiches).

---

### LOT-19 — Fixed-point et maths (P3)

> **Statut : terminé (2026-11-08)** — livrables dans
> [`../fixed_point/`](../fixed_point/README.md). Couverture : **17 types,
> 0 absent**.

**Volume réel** : `FixMath` 9 + `FixPointCS` 3 + `FTS` 5 = 17 types.
**Charge : S.**

**Faits structurants** :

- **Q16.16** (`F32`/`Fixed32`, `Shift=16`, `One=65536`) et **Q32.32**
  (`F64`/`Fixed64`, `Shift=32`, `One=4294967296`) ;
- `F32.Raw` = `int`, `F64.Raw` = `long` ; vecteurs `RawX/...` ; `F64Quat` 4 `long` ;
- `FixedUtil` = approximations polynomiales/LUT (`*Poly*Lut*`, `Qmul29/30`) ;
- **temps de simulation** = `long` fixed64 via
  `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`) ;
- les `F32`/`F64` ne sont référencés que dans `RGame.FMath` (bibliothèque
  autonome) ; l'API de simulation utilise les `long` fixes bruts ;
- `FTS` = `NativePluginLoader` (`LoadLibrary`/`GetProcAddress`),
  `PluginAttr`, `PluginFunctionAttr`, `SystemLibrary`,
  `NativePluginLoadException` ; `LoadByPluginClassType` (`0x3B79CA70`).

**Débloque** : rejouer une simulation de façon déterministe.

**Livrables** : `Documentation/fixed_point/` — `README.md`,
`00_sources_et_preuves.md`, `01_representation.md`,
`02_vecteurs_et_quaternions.md`, `03_fonctions_math.md`, `04_conversions.md`,
`05_usage_simulation.md`, `06_ftes_native_plugins.md`,
`07_dependances_et_flux.md`, `08_recettes.md`, `09_pieges_et_limites.md`,
`10_verifications.md`, `services/` (2 fiches), `fonctions/` (2 fiches).

---

### LOT-20 — Utilitaires et extensions (P3)

**Volume** : `Uncapped.Extensions` 19 (16 non mentionnés) +
`Uncapped.Utils` 4 + `Uncapped.Instrumentation` 6 +
`Uncapped.FuzzyLogicAI.Debug` 14 = ~47. **Charge : M.**

**Ce qui manque** : namespace `Folder` (`Assembly-CSharp-firstpass` :
`ArrayExtensions`, `FolderAttribute`, `FolderInfo`, `StringExtensions`) ;
`ArrayExtensions`, `GeometryUtilityExtensions`,
`MathfExtensions`, `CRC32`, `RefLinqExtensions`, `TimelineExtensions`,
`JobExtension`, `CommonPbExtensions`, `CosmeticAssetExtensions` ;
`RGameMainListenerStack` / `AbstractListenerStack` ; instrumentation.

**Débloque** : helpers utilisés partout (CRC32 pour les checksums, géométrie
pour les collisions, jobs).

**Livrables** : `Documentation/utils/` — `README.md` + `00`…`10` +
`services/` (12 fiches) + `fonctions/` (5 fiches). **Terminé** :
48/48 types (audit `0 absent`), commit `b7ac1c6`.

---

### LOT-21 — Points d'intégration tiers (P3)

**Volume** : ~70 fichiers concernés. **Charge : M.**

**État** : les bibliothèques sont hors périmètre, mais **leurs points
d'intégration dans le jeu** ne le sont pas.

| Bibliothèque | Références dans les assemblies de jeu | Où |
|---|---:|---|
| DOTween | 11 fichiers | `UITween.cs`, `IUITween.cs`, `UITweenRectTransform*`, `TweenTransformScale` |
| Animancer | 14 fichiers | `Animation*`, `CommandPanel` (voir LOT-06) |
| Doozy / Bindy | 31 + 23 fichiers | `Uncapped.UI.Doozy.Runtime.Bindy.Transformers` (42 types) |
| `IE.RichFX` | 47 fichiers | voir LOT-18 |
| WebView (Vuplex) | 2 fichiers | `KoreanComplianceDialogVM`, `KRComplianceInjectedMessage` |
| TextAnimator (Febucci) | 1 fichier | `EmoteDisplayVM` |
| Volumetric War Fog (Tencent LQT) | 8 fichiers | `VolumetricWarFogRuntime/LQT/*` (voir LOT-09) |
| DLL IA floue (`AIProgram`) | 1 fichier + DLL | `AIProgram.cs`, `?aiprogramDllPathIdxStandAlone` (voir LOT-10) |

**Mesure LOT-21** (`_integ_inventory.py`, assemblies de jeu strictes) : DOTween
**8** fichiers, Animancer **5** (+1 rig `Assembly-CSharp`), Doozy/Bindy **58**
fichiers, Vuplex **1** intégration (détectée par type `CanvasWebViewPrefab`),
Febucci **1** intégration (`TAnimCore`), Sirenix **8** attributs. Les écarts
avec la colonne précédente viennent du périmètre (fichiers vs types, assembly
`Assembly-CSharp` inclus ou non).

**Ce qui manque** : comment le jeu **utilise** ces bibliothèques (contrat, pas
l'implémentation) : `IUITween`/`UITween*` (durée, easing, cible), les
`*Transformer` Bindy (42 types de conversion valeur → affichage), `WebView`
(conformité coréenne), `TextAnimator` (emotes), le **Volumetric War Fog**
(kernels, cbuffers, presets — l'interface est extraite dans
[`../fog_of_war/annexes/shaders_et_kernels.md`](../fog_of_war/annexes/shaders_et_kernels.md) ;
le **corps HLSL** reste non récupérable, bytecode DXBC compilé).

**Débloque** : reproduire les tweens UI et les bindings sans réimplémenter Doozy.

**Livrables** : `Documentation/integrations/` — `README.md` + `00`…`09` +
`services/` (13 fiches) + `fonctions/` (6 fiches). **Terminé** :
**96 types, 0 absent** (`_audit_roadmap_types.py` → 58, `_integ_coverage_check.py`
→ 38), commit `6dcfd33`.

---

### LOT-22 — Vérification des packages non référencés (P3) — **terminé**

**Volume** : 82 assemblies présents dans la table `MonoScript` du joueur, 133
bundles Addressables (6,7 Go), 114 880 `MonoBehaviour`. **Charge : S.**

**Problème (résolu)** : une absence de référence C# **ne prouve pas**
l'absence d'usage (un composant peut être posé sur un prefab), et un package
peut être utilisé **uniquement par code** (aucun composant). L'export
AssetRipper ne permet pas de trancher (GUID de script factice).

**Méthode** : deux preuves indépendantes croisées.
1. **assets** : scan de la data principale + des 133 bundles ; résolution de
   `m_Script` (PPtr, externe inter-bundle compris) vers le `MonoScript` réel.
2. **code** : recherche des noms de types de l'assembly cible dans les sources
   de jeu (les `using` sont perdus à la décompilation, pas les types).

**Résultat** :

| Package | Verdict | Preuve |
|---|---|---|
| `MagicaClothV2` | **UTILISÉ** (assets) | 5 classes / **21** composants — unités **Kraken** et **RecallShocker** |
| `Flexalon` | **UTILISÉ** (assets) | 3 classes / **1 253** composants |
| `VolumetricWarFogRuntime` | **UTILISÉ** | 2 classes / 12 composants + référence C# |
| `UI.Compass`, `Tayx.Graphy`, `SimpleFileBrowser`, `CommandTerminal`, `UnityUIExtensions` | **UTILISÉS** | composants posés |
| `ALINE`, `MEC`, `Tommy`, `Facepunch.Steamworks` | **UTILISÉS (code)** | types cités (0 composant) |
| `Sirenix` (Odin) | **éditeur** | 0 composant, 1 asset de config |
| `UltEvents`, `HonkPerf.*`, `GoogleApiFree`, `CsvUtil`, `Hextant`, `UniversalRenameTool`, `AutoTranslateUI`, `SimpleInterfaceTranslateApi` | **NON UTILISÉS** | 0 composant **et** 0 type |

**Livrables** : `Documentation/packages/` — `README.md` + `00`…`09` +
`services/` (11 fiches) + `fonctions/` (4 fiches) ; script
`serveur/analysis/_audit_prefab_scripts.py` ; section
[`04_points_ouverts.md`](04_points_ouverts.md) §5d. Commit `0e58771`.

---

### LOT-23 — Types `Uncapped` restants (P2) — **terminé**

**Problème** : le contrôle de couverture `_audit_doc_coverage.py` a révélé
**276 types** du namespace catch-all `Uncapped` qui n'étaient rattachés à aucun
lot (le namespace est déclaré dans 7 assemblies : `RGame` 228,
`RGame.Util` 25, `RGame.Collections` 8, `RGame.Const` 6,
`RGame.VariableRegister` 5, `RGame.Interfaces` 2, `Assembly-CSharp` 2).

**Méthode** : inventaire généré depuis les stubs (`_lot23_inventory.py`) puis
fiches générées (`_lot23_generate.py`) donnant pour **chaque** type :
déclaration exacte, champs + offset, valeurs d'énumération, signatures, usage
(fichiers de jeu citants + `group` `il2cpp.json`).

**Preuves de comportement** (désassemblage + constantes `.rdata`) :

| Type | Méthode | Résultat |
|---|---|---|
| `AudioUtil` | `ConvertDecibelToGainMultiplier` | `dB <= -96 ? 0 : 10^(dB/20)` |
| `AudioUtil` | `ConvertSemitoneToPlayspeedMultiplier` | `2^(s/12)` |
| `AudioUtil` | `ConvertPlayspeedMultipliterToSemitone` | `12·log2(m)` |
| `BitOperations` | `TrailingZeroCount` | De Bruijn `0x077CB531`, `>> 27` |

**Livrables** : `Documentation/uncapped_reste/` — `README` + `00`–`04` +
`services/` (8 fiches, 276 types) ; commit `0df3547`.

**Couverture** : 3 720 / 3 764 (**99 %**) ; les 35 restants sont hors
périmètre prouvé (§13).

---

## 10. Dépendances et ordre d'exécution

```text
LOT-02 (collections) ─┬─> LOT-01 (systèmes) ─┬─> LOT-06 (animation)
                      │                      ├─> LOT-08 (entity config)
                      │                      └─> LOT-11 (conditions)
LOT-03 (signaux) ─────┼─> LOT-04 (aptitudes) ─┬─> LOT-10 (IA)
                      │                       └─> LOT-12 (UI VM)
                      ├─> LOT-05 (objectifs)
                      ├─> LOT-07 (audio)
                      └─> LOT-13 (map/input)
LOT-08 ───────────────┴─> LOT-09 (fog of war)
```

**Ordre recommandé** (si aucun impératif utilisateur) :

1. **LOT-03** — signaux (M) : le meilleur rapport déblocage/coût, et il éclaire
   le câblage de tous les autres lots.
2. **LOT-02** — collections (L) : sans la lecture des buffers, LOT-01 reste
   descriptif.
3. **LOT-01** — systèmes (XL) : cœur de l'exécution.
4. **LOT-11** — conditions (L) : rend utilisables les événements déjà documentés.
5. **LOT-08** — entity config (L) : débloque combat et IA.
6. **LOT-04** — aptitudes (XL).
7. **LOT-05** — objectifs (XL).
8. **LOT-06**, **LOT-07**, **LOT-09**, **LOT-10**.
9. **LOT-12**, **LOT-13**, **LOT-14**, **LOT-15**, **LOT-16**.
10. **LOT-17** à **LOT-22**.

**Justification de l'ordre** : il suit la dépendance technique, pas la visibilité.
`LOT-03` puis `LOT-02` donnent les deux clés (qui parle à qui, où est l'état)
qui rendent les autres lots documentables sans ré-inférence.

---

## 11. Ce que chaque lot débloque

| Question ouverte actuelle | Lot qui la résout |
|---|---|
| « dans quel ordre les systèmes tournent-ils ? » | LOT-01 |
| « où sont les PV / la position / les statuts ? » | LOT-02 |
| « qui déclenche quoi ? » | LOT-03 |
| « comment une aptitude est-elle castée ? » | LOT-04 |
| « comment marchent FTUE et Proving Grounds ? » | LOT-05 |
| « pourquoi une animation déclenche-t-elle un VFX ? » | LOT-06 |
| « pourquoi n'y a-t-il pas de son ? » | LOT-07 |
| « comment sont calculés dégâts et portées ? » | LOT-08 |
| « pourquoi voit-on l'ennemi ? » | LOT-09 |
| « comment est choisie la difficulté IA ? » | LOT-10 |
| « quand un événement se déclenche-t-il ? » | LOT-11 |
| « quel VM pour quel écran ? » | LOT-12 |
| « comment bouge la caméra ? » | LOT-13 |
| « où sont les quêtes et les pings ? » | LOT-14 |
| « quel champ pour quel message ? » | LOT-15 |
| « comment fonctionne le spectateur ? » | LOT-16 |
| Q3–Q4 de `RGame/12` (tutoriels) | LOT-05 |
| Q9–Q12 de `RGame/12` (cadence, checksums) | LOT-01 + LOT-02 |
| Q19–Q20 de `RGame/12` (tables, config) | LOT-08 |

---

## 12. Définition de « terminé »

Un lot est **terminé** quand :

- [ ] chaque type de l'annexe A du lot est soit documenté, soit explicitement
      classé « hors périmètre » avec preuve ;
- [ ] chaque fiche suit
      [`00_contrat_de_documentation.md`](00_contrat_de_documentation.md)
      (9 sections) ;
- [ ] chaque affirmation est marquée **prouvé / observé / inféré / reconstruction** ;
- [ ] les signatures et structures suffisent à écrire du code ;
- [ ] une **recette** reproductible existe (commande, patch, asset à créer) ;
- [ ] les **vérifications** sont exécutables et donnent le résultat annoncé ;
- [ ] les **échecs et limites** sont dans
      [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md) et
      [`04_points_ouverts.md`](04_points_ouverts.md) ;
- [ ] `README.md` du domaine + [`../README.md`](../README.md) +
      [`06_matrice_services.md`](06_matrice_services.md) sont à jour ;
- [ ] `_check_ui_links.py` renvoie `broken 0` et les fences sont paires ;
- [ ] le lot est coché dans §15 et daté dans
      [`01_journal_des_sessions.md`](01_journal_des_sessions.md).

---

## 13. Hors périmètre (prouvé)

| Catégorie | Preuve |
|---|---|
| BCL, `System.*`, `mscorlib`, `Mono.Security` | aucune connaissance du jeu |
| `UnityEngine.*`, `Unity.*` (sauf intégration HDRP/Addressables/Input/VFX) | moteur |
| `Facepunch.Steamworks`, `Google.Protobuf`, `Grpc.*`, `Newtonsoft.Json` | infrastructure |
| `DoozyRuntime`, `DOTween`, `Sirenix`, `Febucci`, `Vuplex`, `Flexalon`, `MagicaClothV2`, `ALINE`, `Bugsnag`, `CommandTerminal` | bibliothèques tierces — **sauf** leurs points d'intégration (LOT-21) |
| démos/tests de `Assembly-CSharp` (`IE.RichFX` samples, `Doozy` sandbox, `SpriteShadersUltimate` + `.Demo`) | code de démonstration d'un pack de shaders tiers (`DiffableCs/Assembly-CSharp/SpriteShadersUltimate/**`) |
| `System.Runtime.CompilerServices` (6 types) | polyfills BCL |

**Décompte exact des types absents** (mesuré le 2026-11-19 par
`_audit_doc_coverage.py --top 60` puis `--missing <namespace>`) :

**44 mentions** (type × assembly), **41 noms distincts**, **12 namespaces** :

| Namespace(s) | Mentions | Nature |
|---|---:|---|
| `SpriteShadersUltimate` (13) + `SpriteShadersUltimate.Demo` (13) | 26 | démo d'un pack de shaders tiers |
| `System.Runtime.CompilerServices` | 6 | polyfills BCL (2 noms présents dans 2 assemblies) |
| `Doozy.Sandbox.Bindy` | 3 | sandbox Doozy |
| `Doozy._Examples.*` (E22, E24, E25, `Common.Runtime`) | 4 | exemples Doozy |
| `Microsoft.CodeAnalysis` | 2 | `EmbeddedAttribute` (×2 assemblies) |
| `UnityEngine.Rendering.HighDefinition` | 1 | `ProceduralSkyRenderer` (script de template HDRP) |
| `IE.RichFX.UnityTemplateProjects` | 1 | `SimpleCameraController` (template Unity) |
| `Unity.VisualScripting.Generated.Aot` | 1 | `AotStubs` (généré) |
| **Total** | **44** | dont **41 noms distincts** |

> Les 3 noms comptés deux fois sont `NullableAttribute`,
> `NullableContextAttribute` et `EmbeddedAttribute` (présents dans deux
> assemblies). `44 − 3 = 41`.
>
> **Aucun type du jeu** n'est dans cette liste : ce sont des démos de packs, des
> polyfills BCL, des exemples/sandbox Doozy, deux attributs de compilateur, deux
> scripts de template et un stub AOT. Le total du tableau de couverture
> (3 720 / 3 764) est inchangé et **mesuré** ; l'ancien « 35 types / 4
> namespaces » était incomplet.


**Réserve** : `MagicaCloth2`, `Flexalon`, `Sirenix`, `VolumetricWarFog` n'ont
**aucune référence** dans les assemblies de jeu, mais l'export ne permet pas de
prouver l'absence de composants dans les prefabs → LOT-22.

---

## 14. Risques et pièges d'audit

| Risque | Réalité | Parade |
|---|---|---|
| conclure depuis `RGame.dll` | corps IL = **stubs** | désassembler `GameAssembly.dll` |
| confondre deux `ObjectiveFramework` | `RGame.ObjectiveFramework` (assembly) ≠ `Uncapped.ObjectiveFramework` (namespace) | toujours préciser l'assembly |
| compter les assets par nom de champ | `Highlighter:` matche 33 assets pour 22 vrais `MenuObjectiveStepDefinition` | identifier par `fileID` de `m_Script` |
| croire qu'un type cité est documenté | 63 % « mentionnés » ≠ 63 % documentés | lire la fiche, pas la mesure |
| `names_index.tsv` ambigu | plusieurs méthodes partagent une VA (`identical code folding`) | vérifier le corps |
| attribuer un type à un mauvais namespace | `Uncapped.UI` est séparé de `Uncapped` | vérifier `namespace` dans le fichier |
| oublier la base d'adresse | VA = `0x180000000` + RVA | vérifier avec `il2cpp_disasm.py` |
| prendre un graphe Visual Scripting pour du C# | la logique des missions est dans les assets | LOT-05 |
| mesurer la couverture avec le LEDGER | auto-réalisateur : journal et feuille de route citent des types | scripts excluent tout `LEDGER/` |

---

## 15. Suivi d'avancement

Statuts : `à faire` / `en cours` / `terminé` / `bloqué`.

### Phase 1 — P0

| Lot | Statut | Démarré | Terminé | Commit |
|---|---|---|---|---|
| LOT-01 systèmes | terminé | 2026-11-07 | 2026-11-07 | `70792eb` (105/105 types) |
| LOT-02 collections | terminé | 2026-11-07 | 2026-11-07 | `463b89e`→`db96258` (77/77 types) |
| LOT-03 signaux | terminé | 2026-11-07 | 2026-11-07 | `9bb6635` (86/86 types) |
| LOT-04 aptitudes | terminé | 2026-11-07 | 2026-11-07 | `9f14293` (118 types + 57 protos) |

### Phase 2 — P1

| Lot | Statut | Démarré | Terminé | Commit |
|---|---|---|---|---|
| LOT-05 objectifs | terminé | 2026-11-07 | 2026-11-07 | `7d59ff8` (119 types + 207 assets) |
| LOT-06 animation | terminé | 2026-11-07 | 2026-11-07 | `fdd52e4` (51 types) |
| LOT-07 audio | terminé | 2026-11-08 | 2026-11-08 | `17b7486` (79 types) |
| LOT-08 entity config | terminé | 2026-11-08 | 2026-11-08 | `6f37cf8` (89 types) |
| LOT-09 fog of war | terminé | 2026-11-08 | 2026-11-08 | `abc740c` (33 types) |
| LOT-10 IA managée | terminé | 2026-11-08 | 2026-11-08 | `9ac11fc` (57 types) |
| LOT-11 conditions | terminé | 2026-11-08 | 2026-11-08 | `6b9f579` (135 types) |

### Phase 3 — P2

| Lot | Statut | Démarré | Terminé | Commit |
|---|---|---|---|---|
| LOT-12 view models | terminé | 2026-11-08 | 2026-11-08 | `b76a0a6` (202 types) |
| LOT-13 map/caméra/input | terminé | 2026-11-08 | 2026-11-08 | `d154f06` (13 types) |
| LOT-14 quêtes/alertes | terminé | 2026-11-08 | 2026-11-08 | `d5bd488` (20 types) |
| LOT-15 protos | terminé | 2026-11-08 | 2026-11-08 | `329be8f` (248 types, 9 annexes) |
| LOT-16 replay | terminé | 2026-11-08 | 2026-11-08 | `9b62e62` (3 types) |

### Phase 4 — P3

| Lot | Statut | Démarré | Terminé | Commit |
|---|---|---|---|---|
| LOT-17 assembly-csharp | terminé | 2026-11-08 | 2026-11-08 | `7891640` (92 types → 100 %) |
| LOT-18 richfx | terminé | 2026-11-08 | 2026-11-08 | `2bfb07e` (60 noms uniques) |
| LOT-19 fixed-point | terminé | 2026-11-08 | 2026-11-08 | `2497955` (17 types) |
| LOT-20 utilitaires | terminé | 2026-11-08 | 2026-11-08 | `b7ac1c6` (48 types) |
| LOT-21 intégrations | terminé | 2026-11-08 | 2026-11-08 | `6dcfd33` (96 types) |
| LOT-22 packages non référencés | terminé | 2026-11-08 | 2026-11-08 | `0e58771` (82 assemblies) |
| LOT-23 types `Uncapped` restants | terminé | 2026-11-08 | 2026-11-08 | `0df3547` (276 types) |

---

## 18. Lots ouverts (2026-11-09) — manques d'implémentation

Ces lots ne sont **pas** des manques de documentation : les fiches existent.
Ce sont des fonctionnalités d'émulation/reconstruction à compléter.

| Lot | Sujet | État | Débloque |
|---|---|---|---|
| LOT-24 | Émulation des services backend `data`, `external`, `game manager`, `matchmaking`, `party`, `reward` | **terminé (2026-11-09)** | `serveur/frontemu/backend_services.py` (8 servicers) + `smoke_backend_services.py` → **9/9** ; fiche `stack/services/15` |
| LOT-25 | Achat et consommation **réels** dans le pont Steam (mutation de `g_inventory_items`, 4701+4702) | **terminé (2026-11-09)** | `relay/shim/src/proxy.c` (`inventory_grant`/`consume`) + `smoke_steam_inventory.py` + `ba_purchase_test.js` (achat def 12 → cache client) |
| LOT-26 | Rareté retail et `EntitlementDefinition` (mécanisme inconnu, `_rarity`=0) | **terminé (2026-11-09)** | mécanisme **prouvé** (`tags` → `RarityType`) ; **raretés réelles** extraites des caches Steam C:/D: (`_steam_itemdefs_real.json`, 168 itemdefs) : 8 Legendary / 15 Epic / 8 Rare / 6 Common ; menu groupé comme en retail |
| LOT-27 | Multijoueur réel (2 comptes Steam) : party, matchmaking, custom game, join | **terminé (2026-11-09)** | backend validé par 6 suites multi-clients (2–4 identités distinctes, hôte Unity réel) : `smoke_lan`/`smoke_party`/`smoke_lobby`/`smoke_lobby_actions`/`smoke_lobby_capacity`/`smoke_backend_services` ; fiche [`stack/services/16`](../stack/services/16_multijoueur_validation.md) ; 2 instances Unity / 2 comptes Steam = limite d'environnement documentée (`16` §7) |
| LOT-28 | Audit de complétude des 23 lots de domaine (remplacer les ébauches par des fiches conformes au contrat) | **terminé (2026-11-09)** | `_audit_lot28.py` : **34/34 domaines OK** sur les 10 thèmes du contrat ; 10 fiches transverses ajoutées (cartographie/points d'entrée/contraintes) |
| LOT-29 | Warpath (battle pass) rempli avec les **paliers réels** CBT2 (assets) | **terminé (2026-11-10)** | `_battlepass_from_assets.py` → `_battlepass_real.json` ; `front_emu.fill_battle_pass` sert 9 paliers gratuits + 11 payants (entitlements/seuils réels), premium débloqué ; fiche [`warpath/12`](../warpath/12_donnees_reelles_battlepass.md) |
| LOT-30 | Boutique utilisable + grant d'achat dans le proxy (`ExchangeItems`) | **terminé (2026-11-10)** | `MockShopData` 10/10 résolvable (12/13/14/25 en `type=Bundle`) ; proxy `ExchangeItems` + expansion des bundles ; `inventory_probe.exe` OK, `ba_exchange_test.js` `present25=true` ; fiche [`steam_stack/services/12`](../steam_stack/services/12_boutique.md) |
| LOT-31 | Persistance de la sélection cosmétique | **terminé (2026-11-10)** | `save_cosmetic_loadout_request` fusionné et écrit dans `cosmetic_loadout.json`, re-servi au login ; `smoke_cosmetic_loadout.py` 3/3, `smoke_cosmetic_live.py` 2/2 ; [`cosmetiques/04`](../cosmetiques/04_persistance_et_compte.md) §7.4 |
| LOT-32 | Achat d'une **unité pour le deck** avec la monnaie du jeu | **terminé (2026-11-10)** | `PurchaseUnitVM` → `ItemPurchaseModel(unitEntitlement, 3|2, 1)` → `CraftItems` → `ExchangeItems` ; 5 unités servies achetables (dont `87` Artillery) ; en jeu `target=87 present=true, SC 65535→64035` ; [`steam_stack/services/05_monnaie.md`](../steam_stack/services/05_monnaie.md) §6 |
| LOT-33 | Piste **Proving Grounds réelle** (fin du bug `18446744073709551615/0` après un 1v1) | **terminé (2026-11-10)** | `_provinggrounds_from_assets.py` (6 paliers, max 5) ; `_pg_fill_real` rend `MaxLevelProgress=5` → `ShowProvingGroundsPostGameUI` faux ; daily login 7 jours (`track_id=1`) ; `smoke_proving_grounds.py` 4/4 ; [`steam_stack/services/13`](../steam_stack/services/13_proving_grounds_et_daily_login.md) |
| LOT-34 | **RewardService** : XP, quêtes (jour + hebdo), notes, login quotidien, idempotence, persistance | **terminé (2026-11-10)** | `reward_service.py` + `_quests_from_assets.py` (65 quêtes, 21 jours, 3 semaines) ; `smoke_reward_service.py` 6/6 ; login live : 4 quêtes + 5 hebdo + XP + `service_event_notification` ; [`reseau_et_steam/services/12`](../reseau_et_steam/services/12_reward_service_mise_en_oeuvre.md) |

## 16. Annexes
## 16. Annexes

| Annexe | Contenu |
|---|---|
| [A — inventaire des types](09_roadmap_annexes/annexe_a_inventaire_types.md) | liste exhaustive par namespace, ordre des 31 systèmes, assets d'objectifs, 797 types `Uncapped` groupés |
| [B — preuves et outils](09_roadmap_annexes/annexe_b_preuves_et_outils.md) | scripts d'audit, commandes, chiffres reproductibles, méthode |

---

## 17. Mise à jour de ce document

- Une ligne de `§15` change **dans le même commit** que la fiche terminée.
- Un lot qui révèle un nouveau sujet crée un **nouveau lot** (LOT-23, …), jamais
  une note en marge.
- Les chiffres de `§2` sont **re-mesurés** à chaque fin de phase avec
  `_audit_doc_coverage.py` ; s'ils ne correspondent plus, c'est le document qui
  est faux, pas la mesure.
- Les décisions d'ordre prises par l'utilisateur sont consignées dans
  [`01_journal_des_sessions.md`](01_journal_des_sessions.md).