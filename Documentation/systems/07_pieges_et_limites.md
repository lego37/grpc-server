# 07 — Pièges et limites

**Rôle** : regrouper les erreurs déjà payées ou probables, et les limites
explicites de cette documentation.

---

## 1. Pièges de contrat

| Piège | Réalité | Preuve |
|---|---|---|
| « tous les systèmes ont un `Update` » | 7 seulement ; 18 n'ont que `Reset` | `02` §1.4 |
| « `LateUpdate` est utilisé par tous les `ILateUpdateGameSystem` » | `RepresentativeSystem`, `DirectionalSectorSystem` et `LargeGroupAudioSystem` ont un `LateUpdate` **vide** | `0x186AF170` |
| « `IJobUpdate.MaxSteps` est propre à chaque système » | `_maxJobSteps` est le **max global** ; les autres tournent en pas vides | `02` §4.1 |
| « `GetSystem<T>` est O(1) » | parcours linéaire, premier match | `0x181583420` |
| « `SetTimeScale` propage » | il écrit seulement `PresentationTime.TimeScale` | `0x183DE3A00` |
| « `Reset` est idempotent » | plusieurs systèmes ne lisent pas le mode | fiches 05, 06, 08, 12 |

---

## 2. Pièges d'ordre

| Piège | Réalité |
|---|---|
| « les jobs tournent après les `Update` » | ils tournent **avant** |
| « on itère les systèmes en externe, les pas en interne » | l'inverse : pas externe, systèmes internes |
| « `ScheduleBatchedJobs` une fois à la fin » | après **chaque** pas |
| « `SelectionCircleSystem` est dans `_lateUpdateSystems` » | non, appel explicite en premier |
| « `PresentationLabelsSystem` est disponible immédiatement » | il est 30e ; les consommateurs voient la frame précédente |
| « `MapSystem` est prêt au constructeur » | il s'initialise à la première frame |

---

## 3. Pièges de mémoire

| Piège | Réalité |
|---|---|
| oublier `PoolObject<T>.Release` | fuite de pool |
| oublier `ComputeBuffer.Dispose` | fuite GPU (`RangePreviewSystem`) |
| modifier un `TransformAccessArray` pendant un job | crash |
| `NativeArray` sans `Dispose` | fuite native, avertissement Unity |
| garder un `_pendingRelease` après `Reset` | objets jamais rendus (`DeathSpawnPrefabSystem`) |

---

## 4. Pièges de données

| Piège | Réalité |
|---|---|
| lire `SimFrame` sans `PresentAvailableSimFrame` | frame périmée |
| confondre `FrameUpdatedEventArgs` et `GameCreatedEventArgs` | les handlers ne sont pas interchangeables |
| supposer que `MapSystem.TryGetMapBaseFund` réussit | log d'erreur silencieux côté HUD |
| croire que `BalanceOfPower.Reset` réarme | il est vide |
| modifier `GlobalConfig` après `InitSystems` | les systèmes ont déjà lu leurs settings |

---

## 5. Pièges d'outillage

| Piège | Réalité |
|---|---|
| lire un dump UTF-16 comme UTF-8 | `;=` invisible, 0 annotation |
| conclure depuis une VA partagée | *identical code folding* |
| compter les méthodes par nom de classe | les méthodes d'interface sont préfixées `Uncapped.Systems.IGameplaySystem.` |
| utiliser `names_index` seul | il ne donne pas le corps |

---

## 6. Limites explicites

| Sujet | Statut | Raison |
|---|---|---|
| deux appels `ProcessUpdate` de `ServiceManager` | **prouvé** | slot `+0x228` lu à l'exécution (`frida_vtable3.log`) |
| `MaxSteps` de `DirectionalSectorSystem` | **prouvé** | `mov eax, 3 ; ret` (`0x1806F8B00`) |
| `MaxSteps` de `UnitInterpolationSystem` | **prouvé** | `mov eax, 2 ; ret` (`0x1806F7C10`) |
| taille de `_rayHitCache` | **prouvé** | `new RaycastHit[1]` |
| ordre des lumières à priorité égale | **prouvé (non garanti)** | `PriorityQueue<,>` ne stocke aucun numéro d'insertion (`Arity=4`, `_nodes`, `_size`, `_version`) |
| formule de vie | **prouvé** | `percent = current / max` (`divss`) |
| déclencheur de `ProfilingSystem` | **prouvé (négatif)** | aucun site de construction |
| payload des signaux consommés | **résolu** | table [`03_dependances_et_services.md`](03_dependances_et_services.md) §2.1 |

Ces limites portent sur des **valeurs d'exécution**, pas sur le contrat ni sur
l'ordre ; elles n'empêchent pas de reproduire la pile.

---

## 7. Erreurs à ne pas répéter (à ajouter au LEDGER)

1. **Ne pas** conclure « pas de `LateUpdate` » depuis l'absence dans
   `_lateUpdateSystems` : le système peut être appelé en dur.
2. **Ne pas** supposer que `Reset(SoftReset)` et `Reset(HardReset)` diffèrent :
   vérifier le corps.
3. **Ne pas** modifier `_gameplaySystems` en cours de frame.
4. **Ne pas** se fier au nom d'une méthode extraite : vérifier la VA dans
   `names_index.tsv`.

---

## 8. Voir aussi

- [`../../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
- [`../vfx/14_pieges_et_limites.md`](../vfx/14_pieges_et_limites.md)
- [`08_verifications.md`](08_verifications.md)