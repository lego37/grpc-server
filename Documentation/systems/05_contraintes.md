# 05 — Contraintes

**Rôle** : lister les contraintes techniques qui pèsent sur les systèmes :
Unity, IL2CPP, Burst, threading, HDRP, ordre, mémoire.

---

## 1. Unity et pipeline

| Contrainte | Détail | Systèmes concernés |
|---|---|---|
| Unity `2022.3.40f1` | API `TransformAccessArray`, `PlayableDirector`, `ComputeBuffer` | tous |
| HDRP | `CustomPass`, `RenderGraph`, `DynamicResolutionHandler` | `SpawnWorkerSystem`, `ActivationSystem`, `HealthSystem`, `TechSystem`, `RangePreviewSystem`, `DynamicResolutionSystem` |
| SRP | `RenderPipelineManager.beginContextRendering` | `LightLimiterSystem` |
| Burst | jobs `[BurstCompile]` | `DirectionalSectorSystem`, `UnitInterpolationSystem`, `LargeGroupAudioSystem` |
| Jobs | `JobHandle`, `ScheduleBatchedJobs` | `ProcessUpdate` |
| Physique | `Physics.RaycastNonAlloc` | `DirectionalSectorSystem` |
| Entrées | `PlayerInputHandler`, `UnitSelector` | `SelectionCircleSystem` |

---

## 2. IL2CPP et code managé

| Contrainte | Conséquence |
|---|---|
| corps IL = **stubs** | toute affirmation de comportement doit venir du natif |
| `[BurstCompile]` sur des méthodes managées | attribut décoratif (ex. `ConditionStatsTrackingSystem`) ; n'implique pas de job |
| code fusionné (`identical code folding`) | plusieurs méthodes partagent une VA ; vérifier le corps |
| génériques | `GetSystem<T>` passe par un `Func<IGameplaySystem,bool>` |

---

## 3. Ordre et cycle de vie

| Contrainte | Conséquence |
|---|---|
| `InitSystems` construit dans un ordre **fixe** | déplacer un système change l'ordre des tableaux |
| `OfType` conserve l'ordre | `_updateSystems` = ordre d'insertion |
| `ProcessUpdate` : temps → services → frame → jobs → `Update` | un `Update` qui lit la simulation voit la frame courante |
| `ProcessLateUpdate` : cercles → `LateUpdate` | `SelectionCircleSystem` passe avant tous |
| `ResetSystems` : tous les `Reset` puis `UnitManager.Reset()` | un `Reset` qui ne vide pas laisse des caches |
| `Dispose` : frames sim → interpolation → secteur | l'ordre de libération est imposé |

---

## 4. Threading

| Contrainte | Détail |
|---|---|
| jobs sur worker threads | pas d'API Unity managée dans `Execute` |
| `TransformAccessArray` | ne pas modifier pendant un job (`EnsureJobsComplete`) |
| `NativeArray`/`NativeHashMap` | `Allocator.Persistent`, libération obligatoire |
| `ScheduleBatchedJobs` | après **chaque** pas (pas une fois à la fin) |
| `ProcessSimulationUpdate` | doit précéder `UpdateSteps` |

---

## 5. Mémoire

| Contrainte | Détail |
|---|---|
| pools | `PoolObject<T>`, `UnsafeGenericPool<T>`, `ObjectPool<T>` : `Release` obligatoire |
| `ComponentBuffer<T>` | indexé par entité ; un id absent est un trou |
| `SparseDataSet<T>` | croissance dynamique ; `Clear` ne libère pas la mémoire |
| `ComputeBuffer` | `Dispose` obligatoire (`RangePreviewSystem`) |
| `NativeEntityIdSet` | `Dispose` obligatoire |

---

## 6. Données

| Contrainte | Détail |
|---|---|
| FlatBuffers | lecture par `__offset`/`GetUint`/`GetShort`/`GetFloat` ; un schéma décalé casse silencieusement |
| `EntityConfig` | source des rayons/types pour l'interpolation et les conditions |
| `GlobalConfigDefinition` | settings lus **au constructeur** |
| `ClientGlobalConfigDefinition` | tuning (secteurs, sprays) |
| `StaticGameData` | types d'unités/aptitudes |
| `PresentationLabelCache` | mis à jour par `PresentationLabelsSystem` (30e) ; les consommateurs voient la frame précédente |

---

## 7. Réseau et services

| Contrainte | Détail |
|---|---|
| `ProcessUpdate` appelle `GameServer.ProcessUpdate` puis `FrontServer.ProcessUpdate` | **avant** la présentation de la frame |
| `EmoteSystem` dépend de `GameServerIntegration` | une emote sans connexion n'arrive pas |
| `BalanceOfPowerSystem` dépend de `AnnouncerManager` | sans annonceur, pas d'alerte |
| `LargeGroupAudioSystem` dépend d'Addressables | table asynchrone |

---

## 8. Ce qui est impossible sans le client

| Objectif | Pourquoi |
|---|---|
| exécuter les systèmes hors Unity | dépendances `Transform`, `Camera`, `Physics`, `RenderPipeline` |
| rejouer une partie sans `Simulation` | les systèmes lisent `SimFrame` |
| mesurer le frame time exact | dépend du GPU et de `PerformanceDataKey` |
| garantir l'ordre des `Reset` internes | dépend de l'implémentation de chaque système |

---

## 9. Voir aussi

- [`02_contrat_et_ordre.md`](02_contrat_et_ordre.md)
- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md)