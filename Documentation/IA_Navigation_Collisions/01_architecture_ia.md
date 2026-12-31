# 01 — Architecture de l'IA

**Rôle** : décrire la chaîne complète de l'IA de combat, du chargement de la
DLL à la production d'une commande, et l'ordonnancement exact des systèmes du
monde IA.

**Preuves** : exports PE de `aiprogram.dll` ; enregistrement des systèmes
`0x18007A410` → `0x18007A668` ; constructeurs et vtables des 7 systèmes ;
`AIStep` `0x1800504D0` ; `AIUpdateSimFrame` `0x180053530` ;
`GetAIInputAction` `0x18000D5A0` → cœur `0x18004A3C0` ; `AICreateWorld`
`0x18000D140` ; `AIDestroyWorld` `0x18000D810` ; monde IA `0x23B48`,
constructeur `0x180039000` ; `AIManager.cs`, `AIPlayerProcess.cs`,
`AIProgram.cs`, `AIManager.cs` (offsets managés) ; `RGameConsts`.

---

## 1. Trois couches, trois responsabilités

| Couche | Binaire | Rôle | Partage d'état |
|---|---|---|---|
| Orchestrateur managé | `RGame.dll` (`AIManager`, `AIPlayerProcess`) | crée le monde IA, pousse les `SimFrame`, lit les `InputAction`, injecte les commandes dans la partie | connaît les deux mondes, ne les fusionne pas |
| Décision | `aiprogram.dll` | analyse la situation, applique les règles floues, choisit unité/action/groupe, émet des `SimCommand` | registre EnTT **propre**, composants `FuzzyLogicAI::*` |
| Exécution | `Simulation.dll` | déplace, pathfind, collide, applique les dégâts | registre EnTT de la simulation, composants `Uncapped::*` |

**Point clé** : le monde IA **n'est pas** un système de la simulation. C'est un
second monde EnTT, avec son propre registre, ses propres composants et sa
propre boucle. Il ne voit la simulation que par des **copies** sérialisées en
flatbuffer (`SimFrame`), et n'agit que par des **commandes** sérialisées
(`InputAction`).

C'est ce qui explique qu'on puisse :

- remplacer l'IA par du script (`AIType.Code`) sans toucher à la simulation ;
- espionner une armée (`AISpyOnSimFrame`) sans lui donner de commandes ;
- tester une IA sur un replay sans relancer une partie.

---

## 2. Les 14 exports de `aiprogram.dll`

| Export | Signature | Implémentation | Rôle |
|---|---|---|---|
| `AIInit` | `int AIInit(bool enableProfiling)` | à mapper | initialisation globale (profiling, log) |
| `AIDestroy` | `int AIDestroy()` | à mapper | arrêt global |
| `AICreateWorld` | `int AICreateWorld(out byte[] buffer, uint bytes, ref ulong handle, in IntPtr mapFrame, uint mapFrameSize)` | `0x18000D140` | crée un monde IA, rend un buffer de sérialisation et un handle |
| `AIDestroyWorld` | `int AIDestroyWorld(ulong handle)` | `0x18000D810` | détruit le monde |
| `AIAddAIArmyId` | `int AIAddAIArmyId(ulong world, uint armyId)` | à mapper | déclare une armée pilotée par l'IA |
| `AIRemoveAIArmyId` | `int AIRemoveAIArmyId(ulong world, uint armyId)` | à mapper | retire une armée |
| `AIUpdateSimFrame` | `int AIUpdateSimFrame(ulong world, uint armyId, in IntPtr buffer, uint size)` | `0x180053530` | pousse un `SimFrame` (observation) |
| `AISpyOnSimFrame` | `int AISpyOnSimFrame(ulong world, uint armyId, in IntPtr buffer, uint size)` | à mapper | pousse un `SimFrame` d'armée ennemie (espionnage) |
| `AIStep` | `int AIStep(ulong world, int gameTimeMS)` | `0x1800504D0` | fait tourner les 7 systèmes IA |
| `GetAIInputAction` | `int GetAIInputAction(ulong world, uint armyId, in IntPtr buffer, uint size)` | `0x18000D5A0` → `0x18004A3C0` | récupère les commandes produites |
| `AIUpdateRule` | `int AIUpdateRule(ulong world, uint armyId, in IntPtr buffer, uint size)` | `0x180051640` | remplace les règles d'une armée à chaud |
| `AIUpdateLabel` | `int AIUpdateLabel(ulong world, uint labelType, in IntPtr buffer, uint size)` | à mapper | met à jour les labels de présentation |
| `AISetLogCallBack` | `int AISetLogCallBack(LogCallBack cb)` | à mapper | branche le log natif sur le log managé |
| `AISetLogFlags` | `int AISetLogFlags(uint flags)` | à mapper | filtre de log |

`AIProgram` charge la DLL via `[PluginAttr("?aiprogramDllPathIdxStandAlone")]`
et `SetFuzzyLogicDll(int)` permet de basculer entre `aiprogram.dll` et
`fuzzylogicai.dll` (les deux exposent la même API de haut niveau ; seule
`aiprogram.dll` est utilisée en retail).

---

## 3. Cycle de vie côté managé

### 3.1 Démarrage

```
AIProgram.BeforeScene()          [RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]
  └─ charge aiprogram.dll
     ├─ AIInit(enableProfiling)
     └─ AISetLogCallBack / AISetLogFlags

AIManager.Init(deps, menuDeps, clientGlobal, globalConfig, mapMan)
AIManager.InitForGame(playerSimulation, serverManager)
  ├─ abonnement GameCreatedEvent
  └─ abonnement SimulationShutdownEvent

GameCreatedEvent
  └─ AICreateWorld(buffer, bytes, ref _aiWorld, mapFrame, mapFrameSize)   // offset monde 0x23B48
       └─ AIAddAIArmyId(_aiWorld, armyId) pour chaque armée IA
```

`AIManager` conserve :

| Champ | Offset | Rôle |
|---|---|---|
| `_aiPlayers` | `0x50` | liste des `AIPlayerProcess` |
| `_hasDllAI` | `0x60` | au moins une armée pilotée par la DLL |
| `_spyOnArmy` | `0x68` | armées dont on reçoit le `SimFrame` sans les piloter |
| `_simFrameTempBuffers` | `0x78` | buffers de sérialisation réutilisés |
| `_armyAIFuzzyTuningPerArmy` | `0xB8` | tuning effectif par armée (override debug inclus) |
| `_aiWorld` | `0xC0` | handle du monde IA |
| `_lastUpdatedFrame` | `0xC8` | dernier tick de simulation poussé |

### 3.2 Boucle par frame

```
AIManager.ProcessUpdate()
  └─ si tick de simulation nouveau :
       AIUpdateSimData()
         ├─ pour chaque armée : BuildFlatBuffer(SimFrame)      // 33 buffers
         ├─ AIUpdateSimFrame(_aiWorld, armyId, buffer, size)
         └─ si spy : AISpyOnSimFrame(...)

AIManager.ProcessLateUpdate()
  └─ AIUpdateSimData() restant + GetAIInputAction par armée
```

`AIManager.AIUpdateSimData()` est aussi appelé par `AIPlayerProcess` ; les deux
chemins convergent. La période est fixée par
`RGameConsts.AIUpdateSimFrameRateMS = 250` ms, indépendamment du tick de
simulation à 50 ms (défaut ; le pas effectif mesuré est 25 ms, cf. `05_collisions.md` §5.2). **L'IA raisonne donc plusieurs fois moins vite que la simulation.**

### 3.3 `AIPlayerProcess`

| Champ | Offset | Rôle |
|---|---|---|
| `_game` | `0x10` | `IGameInstance` |
| `_joiningStatus` | `0x18` | `AIStatus` |
| `_localPlayer` | `0x20` | `SimPlayer` local |
| `_aiManager` | `0x28` | retour vers le manager |
| `_aiScript` | `0x40` | `ScriptGraphAsset` pour `AIType.Code` |
| `_aiType` | `0x50` | `AIType` |
| `_aiplayer` | `0x58` | `AIPlayer` (hôte) |
| `_isPaused` | `0x60` | pause debug |
| `_buildOrderIndex` | `0x64` | avancement du build order scripté |
| `_currentResources` | `0x70` | ressources lues du frame |
| `_entityMemory` | `0x80` | mémoire d'entités |
| `_inputActionReaderMemPtr` | `0x88` | pointeur natif du buffer de commandes |
| `_inputActionReadBuffer` | `0x90` | buffer managé de 4 096 octets |
| `_simFrameTempBuffers` | `0x98` | buffers d'observation |
| `_requestedAsArmyId` | `0xA0` | armée demandée |

Constantes :

- `InputActionMemoryBufferSize = 4096` : taille maximale d'un lot de
  commandes pour une armée et un tour.
- `AICastAbilityIntervalSecond = 5` : intervalle minimal entre deux lancements
  d'aptitude active par l'IA.

Coroutines : `ProcessEnteringGame`, `TimeOut`, `UpdateAI`, `ReadAIInputAction`,
`PendingTargetGroundAbility`. `ReadAIInputAction` boucle sur
`GetAIInputAction`, désérialise le flatbuffer `InputAction` et l'injecte dans
`IGameInstance` comme une entrée joueur.

`AIPlayerProcess` fournit aussi des helpers de commande directe, utilisés par
`AIType.Code` et par les tutoriels :

- `AICastActiveAbility(gameInstance, entityId, ActiveAbilityGroup[])`
- `TargetGroundAbility(gameInstance, units, position, AbilityGroup)`
- `TimedTargetGroundAbility(..., float commandDelay)`
- `SelectAllAliveCombatUnit(staticGameData, simFrame, armyId)`

---

## 4. Le monde IA

### 4.1 Taille et création

| Élément | Valeur | Preuve |
|---|---:|---|
| Taille du monde IA | `0x23B48` | `AICreateWorld` alloue cette taille |
| Constructeur | `0x180039000` | appelé par `AICreateWorld` |
| Registre EnTT | dans le monde | `entt::registry` |
| Vecteur de systèmes | `world + 0x22970` / `+0x22978` | boucle `AIStep` |
| Échelle de temps | `world + 0x22968` | `AIStep` multiplie `gameTimeMS` |
| Temps courant | `world + 0x22960` | résultat du produit |
| Seed RNG | `0x1571` | initialisation du monde |

### 4.2 Les 7 systèmes et leur ordre

L'ordre est **fixe** et prouvé par la fonction d'enregistrement
`0x18007A410` → `0x18007A668` : chaque système est alloué, construit, puis
poussé dans le vecteur. Il n'y a **pas** de système d'indice `0x64`.

| # | Système | Taille | Vtable | `Step` | Rôle |
|---:|---|---:|---|---|---|
| 1 | `SystemCalculateIntel` | `0x28` | `0x1802AB2E0` | `0x1800D21A0` | digère le `SimFrame`, met à jour les composants miroirs (position, santé, type, armée, menaces, groupes) |
| 2 | `SystemFuzzyInput` | `0x40` | `0x1802A6250` | `0x18007EED0` | calcule les valeurs floues de tous les inputs (`HQFuzzyInput`, `UnitGroupInput`, `TacticalGroupInput`) |
| 3 | `SystemDefuzzify` | `0x18` | `0x1802A5A20` | `0x18007C0E0` | agrège les règles et produit les sorties crisp (poids, décisions, seuils) |
| 4 | `SystemIssueCommand` | `0x40` | `0x1802A6F28` | `0x18009DC80` | transforme les décisions en `SimCommand` (construire, attaquer, défendre, recall, aptitude) |
| 5 | `SystemTacticalGroup` | `0x70` | `0x1802A8D08` | `0x1800C6120` | gère les groupes tactiques : formation, engage/retreat, harass, défense, composition |
| 6 | `SystemEmote` | `0x28` | `0x1802AA740` | `0x1800CF610` | emotes contextuelles (rage quit, recall, défense) |
| 7 | `SystemCreateDebugView` | `0x28` | `0x1802A7F38` | `0x1800AA390` | vue debug (labels, cercles, lignes) |

**Conséquence** : une décision produite par `SystemDefuzzify` à l'étape 3 est
consommée par `SystemIssueCommand` à l'étape 4 **dans le même tick IA**, mais
`SystemTacticalGroup` passe après : les décisions de groupe du tick `N` sont
donc appliquées au tick `N+1` (ou par le système suivant au tick suivant).
C'est un décalage d'un tick IA (250 ms), pas d'une frame.

### 4.3 La boucle `AIStep`

`AIStep` (`0x1800504D0`) :

```
time = gameTimeMS * world[0x22968]
world[0x22960] = time
pour chaque sys dans world[0x22970 .. world[0x22978] :
    sys->vtable[1]()          // = Step
```

Il n'y a **ni culling ni condition de temps** dans la boucle IA, contrairement
à la boucle simulation (voir §5). Les 7 systèmes tournent à chaque appel.

> **Comportement détaillé, E/S et réimplémentation** : voir
> [`fonctions/13_ai_native.md`](fonctions/13_ai_native.md) (exports, boucle,
> 7 systèmes, `GetAIInputAction`, squelette de code).

### 4.4 Ce que le monde IA stocke

Le monde IA a ses propres composants, dans le namespace
`Uncapped::FuzzyLogicAI`. Les principaux (107 noms relevés par RTTI) :

**Miroir de la simulation**

`SimAllianceIdComponent`, `SimArmyIdComponent`, `SimPositionComponent`,
`SimHealthComponent`, `SimStateComponent`, `SimTypeComponent`,
`SimCommandComponent`, `SimLabelComponent`, `SimPresentationLabelComponent`,
`SimTechInfoComponent`, `SimOwnerGroup`, `SimLocalSimOwnerGroup`,
`SimHasTargetComponent`, `SimBeingTargetComponent`, `SimInCombatComponent`,
`SimCanStutterAttackComponent`, `SimIsDeployedComponent`,
`SimRequireDeployComponent`, `SimSplashDamagerComponent`,
`SimTacticalDefenseControlledComponent`.

**Tags de classification** (structs vides, posés par `SystemCalculateIntel`)

`SimIsAirUnitComponent`, `SimIsAntiAirUnitComponent`, `SimIsAntiAirOnly`,
`SimIsBigUnitComponent`, `SimIsSmallUnitComponent`, `SimIsCoreUnitComponent`,
`SimIsAntiBigUnitComponent`, `SimIsAntiSmallUnitComponent`,
`SimIsAntiCoreUnitComponent`, `SimIsSuicideUnitComponent`, `SimIsWorker`,
`SimIsWorkerHarasser`, `SimIsThreatToBase`, `SimRushUnit`, `SimSlowUnit`,
`SimMeleeUnit`, `SimAttackWorker`, `SimCanAttack`, `SimCanMove`,
`SimHasBlinkAbility`, `SimHasAbilityCharge`, `SimRealAttackRange`,
`SimStutterStepDelay`, `SimIsOverClocking`, `SimRecallUnit`,
`SimIgnoreThisTarget`, `SimRequireDefense`, `SimIssuedCommand`,
`SimHitBy`, `SimHittedTarget`, `SimLocalAI`.

**Groupes**

`UnitGroup`, `UnitGroupAlly`, `UnitGroupEnemy`, `UnitGroupLocalControlled`,
`UnitGroupNearestThreat`, `UnitGroupPathComponent`, `UnitGroupComponent`,
`UnitGroupComponentOutput`, `UnitGroupAbilityComponentOutput`,
`UnitGroupThreatComponent`, `UnitGroupWithinHQRange`,
`UnitGroupWorldComponentCreated`, `GroupMemberComponent`,
`GroupMemberAttacking`, `GroupMemberDefending`, `GroupMemberIsRetreaing`,
`GroupMemberPathing`, `GroupMemberRelease`, `GroupMemberWasDefending`,
`GroupMemberDoStickyTargeting`, `GroupMemberByPassNextCommandRangeCheck`,
`GroupLeaderComponent`.

**Groupes tactiques**

`TacticalGroupComponent`, `TacticalGroupFormationComponent`,
`TacticalGroupSubGroups`, `TacticalGroupRetreatComponent`,
`TacticalGroupRecallAttacked`, `TacticalGroupKillPathing`,
`DefendBaseGroupTypeComponent`, `DefendHarassGroupTypeComponent`,
`NearestBaseAttackerGroupTypeComponent`, `AirHarassGroupTypeComponent`,
`HarassAttackComponent`.

**Production**

`UnitProducerComponent`, `UnitProducerConcededComponent`,
`UnitProducerExpansionDestroyed`, `UnitProducerRallyPointContext`,
`UnitProducerScheduleDefenseComponent`,
`UnitProducerScheduleExpansionComponent`,
`UnitProducerScheduleSetRallyPoint`, `UnitProducerScheduleSyncWithSim`,
`UnitProducerScheduleTechupComponent`, `ScheduleBuildUnit`,
`WaitForSimSyncComponent`.

**Divers**

`EntityAttachedToSimComponent`, `OwnerArmyIdComponent`,
`EmoteTriggerTimeComponent`, `QueueTriggerEmoteComponent`,
`ClosestEnemyBase`, `EnemyExpansionDestroyed`, `EnemyHQDestroyed`,
`FriendlyHQDestroyed`, `IsDefendingPosition`,
`QualifyAsDefendToken`, `QualifyAsRetreatEmoteToken`.

> Les noms ci-dessus sont les noms de types compilés (`stripped_type_name`).
> Le préfixe `I` visible dans certaines chaînes RTTI (`IUSim...`,
> `IUUnitGroup...`) est un artefact de mangling : le type réel est bien
> `USim...` / `UUnitGroup...`.

---

## 5. Comparaison avec la boucle simulation

| Aspect | Monde IA | Monde simulation |
|---|---|---|
| Systèmes | 7 | 41 |
| Boucle | `AIStep` `0x1800504D0` | `0x180034610`, appelée par `SimStep` `0x1800105F0` |
| Itération | vecteur `world+0x22970/+0x22978` | vecteur `world+0x22980/+0x22988` |
| Condition d'appel | aucune : `vtable[1]` toujours | `sys->vtable[1]` seulement si `time != 0` |
| Hash cumulé | non | si flag `world+0x215D0` : `vtable[2]` + hash dans `+0x22998`, `+0x229A0-8` |
| Post-traitement | aucun | `world+0x22B08` → `0x180019000` |
| Tick | 250 ms | 50 ms |
| Taille du monde | `0x23B48` | `0x22C68` |

La boucle simulation (`0x180034610`) :

```
world[0x22AE8] : pré-update
world[+8]      : compteur de tick
world[0x22B30] : gameTimeMS
world[0x22B28] : temps courant
pour sys dans world[0x22980 .. 0x22988] :
    si temps != 0 : sys->vtable[1]()
    si flag world[0x215D0] :
        sys->vtable[2]()
        hash cumulé += ...
...
jmp 0x180014890
```

---

## 6. Ordre des 41 systèmes de simulation

Prouvé par le registre `0x18008EA30` (pas de `0x440`) :

1. `SystemAreaApplier`
2. `SystemArmyAbilities`
3. `SystemBehavior`
4. `SystemBroadphase`
5. `SystemCharge`
6. `SystemCircumventUpkeep`
7. `SystemClustering`
8. `SystemCombat`
9. `SystemContainer`
10. `SystemDamage`
11. `SystemEntityDestruction`
12. `SystemEntityInitialization`
13. `SystemFOW`
14. `SystemGameOver`
15. `SystemHQ`
16. `SystemHealing`
17. `SystemHeight`
18. `SystemLabelState`
19. `SystemLingerVision`
20. `SystemLinkedEntities`
21. `SystemModifier`
22. `SystemOutOfCombat`
23. `SystemPathValidation`
24. `SystemPathfind`
25. `SystemPathing`
26. `SystemPerformAction`
27. `SystemPresentationLabels`
28. `SystemProjectile`
29. `SystemRemovePosition`
30. `SystemReplica`
31. `SystemResourceGathering`
32. `SystemRotation`
33. `SystemSetup`
34. `SystemShockwave`
35. `SystemStats`
36. `SystemStatusEffects`
37. `SystemSupply`
38. `SystemTargeting`
39. `SystemTechSpotting`
40. `SystemTeleport`
41. `SystemWorldSpatialHash`

**Lecture importante** : `PathValidation` (23) précède `Pathfind` (24) qui
précède `Pathing` (25). Une demande de chemin déposée pendant le tick `N` est
donc validée au tick `N`, calculée au tick `N`, puis consommée par le
sous-monde physique dans le même tick.

`SystemPathing` n'est pas un système unique : son constructeur
(`0x1800F8E80`) enregistre **10 sous-systèmes**, dans cet ordre :

```
CollisionFilter → SpatialClustering → AreaModifier → EntityVelocity →
LocalSteering → CircumventObstacles → AttackSurround → CirclingBehavior →
Collision → PositionUpdate
```

Les positions sont écrites par le **dernier** de la chaîne,
`SystemPositionUpdate` (voir [04_pathfinding.md](04_pathfinding.md) §5.4 et
[05_collisions.md](05_collisions.md) §1).

---

## 7. Diagramme de séquence d'un tick IA

```
Simulation (50 ms)                AIManager                aiprogram.dll
      │                               │                         │
      │  tick N                       │                         │
      ├──────────────────────────────►│                         │
      │                               │ AIUpdateSimData()       │
      │                               │  BuildFlatBuffer(SimFrame)
      │                               ├─AIUpdateSimFrame───────►│ (copie)
      │                               │                         │
      │        (250 ms plus tard)     │                         │
      │                               │ AIStep(t=gameTimeMS)    │
      │                               ├────────────────────────►│
      │                               │                         │ 1 Intel
      │                               │                         │ 2 FuzzyInput
      │                               │                         │ 3 Defuzzify
      │                               │                         │ 4 IssueCommand
      │                               │                         │ 5 TacticalGroup
      │                               │                         │ 6 Emote
      │                               │                         │ 7 DebugView
      │                               │ GetAIInputAction        │
      │                               │◄────────────────────────┤
      │◄── InputAction (commandes) ───┤                         │
      │                               │                         │
```

---

## 8. Ce qu'il faut retenir pour coder

1. **Ne jamais supposer que l'IA voit la frame courante.** Elle voit la
   dernière `SimFrame` poussée, avec jusqu'à 250 ms de retard.
2. **Le monde IA ne connaît pas les entités de la simulation.** Il manipule
   des identifiants (`EntityId`, `ArmyId`) recopiés dans ses composants
   miroirs.
3. **Toute sortie de l'IA est une commande**, jamais une mutation directe de
   la simulation. C'est ce qui rend les replays et les tests déterministes.
4. **L'ordre des systèmes est fixe.** Un système ajouté doit être enregistré
   dans le vecteur du monde, pas seulement construit.
5. **Le tick IA est 5× plus lent que la simulation.** Les tutoriels qui
   exigent de la réactivité doivent utiliser `AIType.Code` ou des coroutines
   managées, pas la DLL.
