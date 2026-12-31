# 04 — Runtime et boucles d'exécution

**Rôle** : décrire **ce qui s'exécute à chaque frame**, dans quel ordre, et sur
quel thread. C'est le chaînon entre le boot (`01`) et les systèmes.

## 1. Points d'entrée

| Élément | VA | Rôle |
|---|---:|---|
| `RGameSingleton.ProcessUpdate` | `0x183DE5970` | coroutine (`_ProcessUpdate_d__315`) |
| `RGameSingleton.ProcessLateUpdate` | `0x183DE5A10` | coroutine |
| `RGameInstance.ProcessUpdate` | `0x183DE3A20` | `IJobUpdate` + `IUpdateGameSystem` |
| `RGameInstance.ProcessLateUpdate` | `0x183DE3CC0` | `ILateUpdateGameSystem` |
| `RGameSingleton.OnApplicationQuit` | `0x183DE5510` | arrêt propre |

## 2. Ordre d'une frame (prouvé par désassemblage)

```text
Unity Update
  -> RGameSingleton.ProcessUpdate (coroutine)
       -> RGameInstance.ProcessUpdate (0x183DE3A20)
            [1] PresentAvailableSimFrame (0x183E65C70)   // présentation
            [2] pour chaque IJobUpdate (trié par MaxSteps) :
                    UpdateSteps(step, last)
                -> ScheduleBatchedJobs (0x18501C230)      // Burst/Jobs
            [3] pour chaque IUpdateGameSystem :
                    Update()
Unity LateUpdate
  -> RGameSingleton.ProcessLateUpdate
       -> RGameInstance.ProcessLateUpdate (0x183DE3CC0)
            -> pour chaque ILateUpdateGameSystem : LateUpdate()
Unity OnApplicationQuit
  -> RGameSingleton.OnApplicationQuit (0x183DE5510)
```

Preuves :

- `0x183DE3A31` → `call 0x183E65C70` (`PresentAvailableSimFrame`) ;
- `0x183DE3B90` charge `TypeInfo:IJobUpdate` puis `0x183DE3BA7` appelle
  `ScheduleBatchedJobs` ;
- `0x183DE3BFA` charge `TypeInfo:IUpdateGameSystem` ;
- `RGameInstance.ProcessLateUpdate` ne référence que `ILateUpdateGameSystem`.

## 3. Deux niveaux de boucle

| Niveau | Type | Où |
|---|---|---|
| Frame Unity | `MonoBehaviour` / coroutines | `RGameSingleton` |
| Partie | `IJobUpdate`, `IUpdateGameSystem`, `ILateUpdateGameSystem` | `RGameInstance` |

Les 31 systèmes (`systems/`) sont enregistrés par `InitSystems`
(`0x183DE1510`) et répartis dans ces trois interfaces.

## 4. Temps

- La simulation avance en **fixed64** (`GameTimeConversion.FloatTimeToFixed64Time`,
  `0x183AFE3F0`), pas en `float`.
- `TimeSystem` publie le temps de présentation ; les systèmes de présentation
  interpolent (`UnitInterpolationSystem`, `MaxSteps = 2`).
- `IJobUpdate.MaxSteps` : `3` pour `DirectionalSectorSystem`, `2` pour
  `UnitInterpolationSystem` (prouvé : `mov eax, 3` / `mov eax, 2`).

## 5. Threads

| Travail | Thread |
|---|---|
| boucles Unity (`Update`/`LateUpdate`) | **principal** |
| callbacks Steam | **principal** (mesuré : `ba_thread.js`, tid 10116) |
| jobs Burst (`ScheduleBatchedJobs`) | workers du Job System |
| gRPC (réception) | threads gRPC → file → traitement principal |

> Conséquence : un système ne doit pas bloquer le thread principal ; les
> messages réseau sont marshalés sur la file puis traités dans `Update`.

## 6. Points d'entrée pour étendre

| Objectif | Où |
|---|---|
| Ajouter un système de jeu | implémenter `IUpdateGameSystem`/`ILateUpdateGameSystem` + `InitSystems` |
| Ajouter un job | `IJobUpdate` (tri par `MaxSteps`) |
| Changer la cadence | `TimeSystem`, `DynamicResolutionSystem`, `FrameRateLimiterSystem` |
| Instrumenter | Frida sur `RGameInstance.ProcessUpdate` (`0x183DE3A20`) |

## 7. Contraintes

- Ne pas allouer dans `Update` (GC) ; les buffers de composants sont natifs.
- Les jobs ne peuvent pas toucher aux objets managés (Unity) : passer par des
  `NativeArray`.
- L'ordre des systèmes est **fixe** (liste d'`InitSystems`).
- `ProcessUpdate` est une **coroutine** : elle peut être suspendue.

## 8. Exemples techniques

```csharp
// boucle de partie (pseudo-code derive du desassemblage)
public void ProcessUpdate()
{
    PresentAvailableSimFrame();                 // 0x183E65C70
    foreach (var job in _jobUpdates)            // tries par MaxSteps
        job.UpdateSteps(stepIndex, isLast);
    ScheduleBatchedJobs();                      // 0x18501C230
    foreach (var s in _updateSystems)
        s.Update();
}
```

## 9. Recette

```powershell
python -u serveur\analysis\il2cpp_disasm.py 0x183DE3A20 0x183DE3CC0
node serveur\analysis\frida_run.mjs serveur\analysis\ba_thread.js frontemu\frida_thread.log
```

## 10. Limites

Aucune : l'ordre et les interfaces sont prouvés ; le détail de chaque système
est dans [`../systems/`](../systems/README.md).