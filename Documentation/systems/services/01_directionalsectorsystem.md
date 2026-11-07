# 01 — `DirectionalSectorSystem`

**Identité** : `Uncapped.Systems.DirectionalSectorSystem`, assembly `RGame`,
fichier `DiffableCs/RGame/Uncapped/Systems/DirectionalSectorSystem.cs`.
**Niveau de preuve** : **prouvé** (désassemblage), sauf mention contraire.

**Interfaces** : `IGameplaySystem`, `IDirectionalSectorQuery`, `IJobUpdate`,
`ILateUpdateGameSystem`.

**Adresses** : constructeur `0x183C1AB10`, `Simulation_FrameUpdatedEvent`
`0x183C1B030`, `UpdateSteps` `0x183C1E160`, `JobStep1` `0x183C1E190`,
`JobStep2` `0x183C1F620`, `JobStep3` `0x183C20180`, `GetReps` `0x183C20D30`,
`GetRepSituationHash` `0x183C209B0`, `GetSectorFilterHash` `0x183C206B0`,
`GetSectorInfoStateCount` `0x183C1CD60`, `Reset` `0x183C1CBC0`,
`Dispose` `0x183C1CAA0`, `LateUpdate` `0x186AF170` (**vide**).

**État** : **complet**.

---

## 1. Rôle et frontière

Le système découpe le champ de bataille en **secteurs directionnels** autour de
la caméra, regroupe les unités par **situation** (type + aptitude + mouvement),
élit un **représentant** par groupe et secteur, et expose des requêtes
(`IDirectionalSectorQuery`) aux autres systèmes (audio de secteur, UI).

Il **possède** : les secteurs, les groupes de situation, l'élection des
représentants, les positions moyennes pondérées.
Il **ne possède pas** : la décision de promotion d'un représentant
(`RepresentativeSystem`), le rendu (VFX/audio), la sélection.

---

## 2. Cartographie

### 2.1 Champs (offsets prouvés)

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `+0x10` | `_presentationTime` | `IPresentationTime` | temps présenté |
| `+0x18` | `_unitManager` | `UnitManager` | unités vivantes |
| `+0x20` | `_simulation` | `Simulation` | frames de simulation |
| `+0x28` | `_presentationBuffers` | `PresentationComponentBuffers` | buffers de présentation |
| `+0x30` | `_clientGlobalConfig` | `ClientGlobalConfigDefinition` | tuning |
| `+0x38` | `_camera` | `Camera` | centre et direction des secteurs |
| `+0x40` | `_rayHitCache` | `RaycastHit[1]` | raycast sol (un seul hit) |
| `+0x48` | `_lastGroundDistance` | `float` | distance sol |
| `+0x4C` | `_lookAtPos` | `float2` | centre des secteurs |
| `+0x58` | `_memberClusterIdMap` | `NativeParallelMultiHashMap<int, SectorMember>` | unités par secteur |
| `+0x68` | `_sectorMemeberToBeSplitUp` | `NativeArray<SectorMember>` | tampon de travail |
| `+0x78` | `_electedRepresentativePerSector` | `NativeParallelMultiHashMap<uint, Rep>` | représentants |
| `+0x88` | `_electedRepresentativeAddedSituation` | `ComponentBuffer<uint>` | situations déjà couvertes |
| `+0x90` | `_situationPerSectorCount` | `NativeHashMap<uint, int>` | comptage par situation |
| `+0x98` | `_goalWeightedAvgPosition` | `NativeHashMap<uint, float2>` | position moyenne |
| `+0xA0` | `_settings` | `DirectionalSectorSystemSettings` | `SectorCount`, `RepresentativePerSituation`, `MaxRepresentativeDistance`, `InnerRadius`, `OutterRadius`, `SampleRate`, `MinSampleSize`, `DebugFontSize` |
| `+0xA8` | `_groupingRequirement` | `List<IDirectionalSectorRequirement>` | filtres de regroupement |
| `+0xB0` | `_assignSectorIdJobHandle` | `JobHandle` | job 1 |
| `+0xC0` | `_centersTempJob` | `NativeArray<float2>` | centres calculés |
| `+0xD0` | `_situationCalcJobHandle` | `JobHandle` | job 2 |
| `+0xE0` | `_situationKeyValueMemberTempJob` | `NativeKeyValueArrays<int, SectorMember>` | résultats job 1 |
| `+0x100` | `_situationEntityIdsTempJob` | `NativeArray<uint>` | entités |
| `+0x110` | `_situationHashesTempJob` | `NativeArray<uint>` | hash de situation |
| `+0x120` | `_lastProcessedSimFrame` | `int` | garde de frame |

### 2.2 Types imbriqués

| Type | Attribut | Rôle |
|---|---|---|
| `AssignSectorIDJob` | `[BurstCompile] IJobParallelFor` | range chaque `SectorMember` dans un secteur → `OutputGroupBySectorID` |
| `CalculateSituationSumJob` | `[BurstCompile] IJob` | compte les situations par secteur et calcule la position moyenne pondérée |
| `DebugDrawingClusterMemberJob` | `[BurstCompile] IJob` | dessine les clusters (debug, `CommandBuilder`) |
| `SectorMember` | struct | `{ float2 Position; int Index; }` |
| `Rep` | struct | `{ uint EntityId; bool IsNewToSituation; }` |

### 2.3 Dépendances

`UnitManager`, `Simulation`, `PresentationComponentBuffers`,
`Camera.main`-like, `Physics.RaycastNonAlloc` (layer masqué),
`NativeParallelMultiHashMap`/`NativeHashMap`/`NativeArray` (Unity Collections),
`DirectionalSectorSystemSettings` (via `GlobalConfig`).

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C1AB10`

```text
DirectionalSectorSystem(deps):
    _presentationTime     = deps.PresentationTime
    _unitManager          = deps.UnitManager
    _simulation           = deps.Simulation
    _presentationBuffers  = deps.PresentationComponentBuffers
    _clientGlobalConfig   = deps.ClientGlobalConfig
    _camera               = Camera (deps)
    _rayHitCache          = new RaycastHit[32]      // taille exacte non prouvée
    _electedRepresentativeAddedSituation = new ComponentBuffer<uint>()
    _groupingRequirement  = new List<IDirectionalSectorRequirement>()
    deps.Simulation.FrameUpdatedEvent += Simulation_FrameUpdatedEvent
    InitNativeMemory()
```

`InitNativeMemory` (`0x183C1C8B0`) alloue les containers natifs
(`Allocator.Persistent`) et appelle `UpdateDirection()`.

### 3.2 `UpdateDirection` — `0x183C1C4E0`

Calcule `_lookAtPos` et le tableau statique `Directions` :

- part de la position caméra (`Camera`), projette un rayon vers le sol
  (`Physics.RaycastNonAlloc`) ;
- si pas de hit, avance de `_lastGroundDistance * facteur` ;
- si hit, prend le point d'impact et met à jour `_lastGroundDistance` ;
- applique la rotation caméra (`Quaternion * Vector3`) pour obtenir les
  directions des `SectorCount` secteurs.

`GetSectorCenter` renvoie `(_lookAtPos.x, _lookAtPos.y)` (`+0x4C`, `+0x50`).

### 3.3 Par frame : `Simulation_FrameUpdatedEvent` — `0x183C1B030`

Le handler ne calcule pas les jobs : il **prépare les entrées** et planifie.

```text
Simulation_FrameUpdatedEvent(sender, args):
    if args.Frame <= _lastProcessedSimFrame: return
    _lastProcessedSimFrame = args.Frame

    positions = frame.Positions           // IReadOnlyNativeSparseDataSet<Vector3>
    commands  = frame.Commands            // IReadOnlyComponentArrayBuffer<SimCommand>
    states    = frame.EntityStates        // IReadOnlyNativeSparseDataSet<EntityState>

    pour chaque unité vivante:
        hash = GetRepSituationHash(entityId, frame)
        si le hash a changé ou l'unité est morte:
            RemoveRepresentative(entityId)

    // remplit _memberClusterIdMap et _situationEntityIdsTempJob
    Schedule(job1)
```

**Preuve** : appels `GetRepSituationHash` (`0x183C209B0`),
`RemoveRepresentative` (`0x183C1C230`), lecture de
`IReadOnlyComponentArrayBuffer<SimCommand>` et
`IReadOnlyNativeSparseDataSet<Vector3>`.

### 3.4 Les trois pas (`IJobUpdate`)

`UpdateSteps(step, lastStep)` (`0x183C1E160`) est une **machine à trois états** :

```csharp
if (step == 0)            JobStep1_AssignEntityToSector();
else if (step == 1)       JobStep2_CalculateSizeOfSituationGroup();
else if (step == lastStep) JobStep3_CalculateAvgPositionOfEachSituationGroup();
else return;              // pas de travail pour les autres pas
```

Preuve : `test edx,edx` → step 0 ; `cmp edx,1` → step 1 ; `cmp edx,r8d` →
`JobStep3` ; sinon `ret`.

`MaxSteps` : getter `0x1806F8B00` — **prouvé** : `mov eax, 3 ; ret`.
La boucle de jobs exécute donc exactement trois pas.

| Pas | Méthode | Ce qu'elle fait | Types lus |
|---:|---|---|---|
| 0 | `JobStep1_AssignEntityToSector` | projette chaque membre dans un secteur (angle par rapport à `Directions`), écrit `OutputGroupBySectorID` | `Vector3`, `SimCommand`, `EntityState` |
| 1 | `JobStep2_CalculateSizeOfSituationGroup` | compte les situations par secteur, calcule `GetSectorFilterHash` | `EntityState`, `IReadOnlySparseSet` |
| 2 | `JobStep3_CalculateAvgPositionOfEachSituationGroup` | position moyenne pondérée, élit les représentants | `NativeKeyValueArrays`, `Rep` |

Chaque pas appelle son `StepN_CompleteAndCleanUp()` (`0x183C1F510`,
`0x183C1FFA0`) qui `Complete()` le `JobHandle` et libère les temporaires.

Le `ProcessUpdate` de `RGameInstance` appelle `ScheduleBatchedJobs()` **après
chaque pas** (voir [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md) §5.3).

### 3.5 `LateUpdate`

`0x186AF170` : corps **vide** partagé (même adresse que de nombreux stubs).
Le dessin de debug (`DebugDrawUpdateByClusterMemeber` `0x183C1D030`) est
`[Conditional("UNITY_EDITOR")][Conditional("DEVELOPMENT_BUILD")]` : les appels
sont supprimés en retail.

---

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Simulation_FrameUpdatedEvent` | `Simulation` | `FrameUpdatedEventArgs` | entrées de jobs |
| `GetRepSituationHash` | ce système + `PresentationComponentBuffers` | `entityId`, frame | `uint` hash |
| `GetSectorFilterHash` | ce système + `UnitManager` | `entityId` | `uint` hash de filtre |
| `GetReps` | ce système + `IDirectionalSectorRequirement` | `unitType`, buffer de `Rep` | représentants |
| `AddGroupingFilter` | appelants | `IDirectionalSectorRequirement` | filtre ajouté |
| `UpdateDirection` | `Camera`, `Physics` | — | `Directions`, `_lookAtPos` |

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le nombre de secteurs | `DirectionalSectorSystemSettings.SectorCount` (`Range(1,16)`) |
| changer le nombre de représentants par situation | `RepresentativePerSituation` |
| changer les rayons | `InnerRadius`, `OutterRadius` (`GetSectorInfoStateCount`) |
| ajouter un critère de regroupement | implémenter `IDirectionalSectorRequirement` puis `AddGroupingFilter` |
| lire les secteurs | `IDirectionalSectorQuery` via `IGameDependenciesProvider.DirectionalSectorQuery` |
| instrumenter | `DebugDrawUpdateByClusterMemeber` (editor/dev uniquement) |

---

## 6. Contraintes

- **Burst** : les trois jobs sont `[BurstCompile]` ; les types qu'ils lisent
  doivent rester *blittable* (`float2`, `int`, `uint`, `NativeArray`).
- **Allocator** : containers `Persistent` ; `Dispose()` doit être appelé
  (`RGameInstance.Dispose` le fait).
- **Physique** : `Physics.RaycastNonAlloc` sur un layer masqué ; sans collider de
  sol, `_lookAtPos` dérive (`_lastGroundDistance * facteur`).
- **Threading** : les jobs s'exécutent sur les worker threads ; aucune API
  managée Unity n'est autorisée dans `Execute`.
- **Ordre** : `JobStep3` n'est exécuté que si `step == lastStep` ; un
  `MaxSteps` différent de 3 casserait l'élection.

---

## 7. Exemples techniques

### 7.1 Lire les secteurs

```csharp
IDirectionalSectorQuery q = deps.DirectionalSectorQuery;

float2 center = q.GetSectorCenter;          // _lookAtPos
float2[] dirs = q.GetSectorDirections;      // Directions (statique)

int count = q.GetSectorInfoStateCount(filter, sector: 2, out float2 avg);
```

### 7.2 Récupérer les représentants d'un type

```csharp
var reps = new ComponentBuffer<Rep>();      // fourni par l'appelant
q.GetReps(unitTypeId, reps, requiredAbilities);

foreach (var rep in reps)
    if (rep.IsNewToSituation)
        /* nouvelle situation pour cette entité */;
```

### 7.3 Hash de situation

```csharp
uint hash = q.GetRepSituationHash(entityId, frame);   // frame = IReadOnlySimFrameComponentBuffers
uint filter = q.GetSectorFilterHash(entityId);
```

---

## 8. Recettes

**Observer les secteurs** : lancer un build `DEVELOPMENT_BUILD`, activer
`DebugRenderFlags` (via `VariableRegister`), le système dessine les clusters
`G[{0}]` et `REP - G[{0}]` (`0x183C1D030`).

**Désactiver le système** : il n'est pas retirable de `InitSystems` sans patch ;
le plus simple est de vider `_groupingRequirement` et de mettre
`SectorCount = 1` dans les settings, ce qui neutralise le regroupement.

**Reproduire l'élection** :

1. allouer les containers décrits en §2.1 ;
2. par frame : remplir `_memberClusterIdMap` (entité → secteur) ;
3. `JobStep1` → `JobStep2` → `JobStep3` ;
4. publier `_electedRepresentativePerSector` et `_goalWeightedAvgPosition`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 3 pas, `step==lastStep` pour l'étape 3 | prouvé | `0x183C1E160` |
| `GetSectorCenter` lit `+0x4C/+0x50` | prouvé | `0x183C1AAF0` |
| `Reset` remet `_lastProcessedSimFrame=0` et, en hard, libère le natif | prouvé | `0x183C1CBC0` |
| `LateUpdate` vide | prouvé | `0x186AF170` |
| `MaxSteps == 3` | prouvé | `mov eax, 3 ; ret` (`0x1806F8B00`) |
| taille de `_rayHitCache` | prouvé | `new RaycastHit[1]` : `mov edx, 1` avant `il2cpp_array_new` |

**État** : complet. Voir [`../08_verifications.md`](../08_verifications.md).