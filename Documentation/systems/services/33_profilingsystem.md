# 33 — `ProfilingSystem` (non enregistré)

**Identité** : `Uncapped.Systems.ProfilingSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/ProfilingSystem.cs`.
**Niveau** : **prouvé** (méthodes et absence de site de construction).

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`. `Reset` est **vide**.

**Adresses** : `Update` `0x183C3E3B0`, `Simulation_GameCreatedEvent`,
`Simulation_GameCompletedEvent`, `AddRecorder`,
`GetRecorderFrameAverage`, `Headers`, `Values`, `MaxValue`,
`WriteObjectToLine`, `ToLastValue`, `ToMSValue`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il **profile la partie** : enregistre des `ProfilerRecorder` (CPU time,
snapshots) et écrit un **CSV** à la fin de la partie
(`ProfilingFileLocation`).

Il **possède** : `_cpuTimeRecorders`, `_snapShotRecorders`, `_timingRecord`,
`_recordFrequencyMS`, `_stopWatch`, `_sim`.
Il **ne possède pas** : le profiler Unity, la configuration du build.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_cpuTimeRecorders` | `List<(ProfilerRecorder, DataToCollect<double>)>` |
| `+0x18` | `_snapShotRecorders` | `List<(ProfilerRecorder, DataToCollect<long>)>` |
| `+0x20` | `_timingRecord` | `List<(float, long)>` |
| `+0x28` | `_recordFrequencyMS` | `long` |
| `+0x30` | `_stopWatch` | `Stopwatch` |
| `+0x38` | `_sim` | `Simulation` |

Champs statiques : `ProfilingFileLocation`, `QuotedChars`.

---

## 3. Flux d'exécution

```text
ProfilingSystem(deps):
    _sim = deps.Simulation
    _stopWatch = new Stopwatch()
    _sim.GameCreatedEvent   += Simulation_GameCreatedEvent
    _sim.GameCompletedEvent += Simulation_GameCompletedEvent

Update():
    si la partie est active:
        _timingRecord.Add((stopwatch.Elapsed, frame))
        échantillonner les recorders

Simulation_GameCompletedEvent:
    écrire le CSV à ProfilingFileLocation
    (Headers(), Values(index), MaxValue(), WriteObjectToLine)
```

---

## 4. Dépendances

`Simulation` (`GameCreated`, `GameCompleted`), `ProfilerRecorder`
(`ProfilerCategory`), `Stopwatch`, `TextWriter`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer les métriques | `AddRecorder(category, name, output, sampleCount, reserve, ref list)` |
| changer le fichier | `ProfilingFileLocation` (statique) |
| désactiver | ne pas instancier le système |

---

## 6. Contraintes

- **Non enregistré** : `InitSystems` ne le construit pas. Sans instanciation
  manuelle (ou par l'outillage de test), aucun CSV n'est écrit.
- **Chemin** : `ProfilingFileLocation` est statique et dépend de la plateforme.
- **Fin de partie** : le CSV n'est écrit qu'à `GameCompleted`.
- **`Reset` vide** : le `Stopwatch` n'est pas remis à zéro entre deux parties.

---

## 7. Exemples techniques

```csharp
var profiling = new ProfilingSystem(deps);
// -> écrit ProfilingFileLocation à la fin de la partie
```

---

## 8. Recettes

**Observer** : instancier le système, jouer une partie, récupérer le CSV.

**Reproduire** : mêmes appels `ProfilerRecorder`, même ordre de colonnes
(`Headers`, `Values`, `MaxValue`).

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| écriture CSV en fin de partie | prouvé | `GameCompletedEvent` + `TextWriter` |
| non enregistré | prouvé | `InitSystems` |
| `Reset` vide | prouvé | corps partagé `0x186AF170` |
| aucun site de construction | prouvé (négatif) | `_il2cpp_type_refs.py --all ProfilingSystem` : seules ses 4 méthodes référencent son `TypeInfo` |

**État** : complet.