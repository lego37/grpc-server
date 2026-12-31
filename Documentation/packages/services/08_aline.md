# ALINE

**Identité** : **ALINE** (Advanced Line Renderer, `ALINE.dll`, 9 classes
`MonoScript`, **715 méthodes** dans `GameAssembly.dll`) — **prouvé** (code de
jeu), **0 composant**.
**Sources** : `Assets/Plugins/ALINE.dll` ; `DiffableCs/ALINE/**` ;
`RGame/Uncapped/{AIManager,DebugDrawingJob}.cs`.

## 1. Rôle et frontière

ALINE est une bibliothèque de **tracé de lignes/objets debug** très performante
(Burst). Le jeu l'utilise **dans des jobs Burst** pour dessiner des points,
vecteurs et formes de debug IA.

Le jeu **possède** la collecte des données (positions, couleurs, durées) et le
schedule des jobs ; ALINE **possède** le `CommandBuilder` (construction des
commandes) et le rendu.

## 2. Cartographie

### 2.1 Types référencés par le jeu

| Type | Où |
|---|---|
| `ALINE.Drawing.CommandBuilder` | champ `Builder` de `Uncapped.DebugDrawingJob` et `Uncapped.AIManager+DebugPointsDrawingJob` |
| `ALINE.Drawing.Draw` | (nom homonyme d'une méthode de jeu — **non retenu**) |

### 2.2 `Uncapped.DebugDrawingJob : IJob` (prouvé)

| Champ | Type | Offset |
|---|---|---:|
| `Builder` | `ALINE.Drawing.CommandBuilder` | 0x00 |
| `PayLoad0` | `NativeArray<float3>` | 0x18 |
| `PayLoad1` | `NativeArray<float3>` | 0x28 |
| `Color` | `NativeArray<Color>` | 0x38 |
| `ShapeType` | `NativeArray<ShapeType>` | 0x48 |
| `Text` | `NativeArray<FixedString128Bytes>` | 0x58 |
| `ExpireTime` | `NativeArray<float>` | 0x68 |
| `TimeNow` | `float` | 0x78 |
| `Label` | `int` | 0x7C |
| `LineWidth` | `float` | 0x80 |
| `ActiveLabels` | `NativeArray<int>` | 0x88 |
| `BatchDone` | `NativeArray<bool>` | 0x98 |
| `PerspectiveFlipped` | `bool` | 0xA8 |

`Uncapped.AIManager+DebugPointsDrawingJob : IJob` : `Builder`
(`CommandBuilder`), `Points` (`NativeArray<float2>`), `Colors`
(`NativeArray<Color>`).

### 2.3 Méthodes de `CommandBuilder` (extrait, `ALINE.dll`)

`Arc(center, start, end[, color])`, `Arrow(from, to[, up, headSize][, color])`,
`Arrowhead(center, direction[, up], radius[, color])`,
`ArrowheadArc(origin, direction, offset[, width][, color])`,
`get_BufferSize()/set_BufferSize()`, `Next(...)`, `GetSize(UnsafeAppendBuffer)`.

## 3. Flux d'exécution

```
AIManager (debug IA)
  -> remplit PayLoad0 / PayLoad1 / Color / ShapeType / Text / ExpireTime
  -> new DebugDrawingJob { Builder = builder, ... }.Schedule()
  -> DebugDrawingJob.Execute()  (Burst)  ->  Builder.Arc / Arrow / Arrowhead ...
  -> ALINE accumule les commandes -> rendu en une passe
```

`DebugDrawingJob.Execute()` est bien compilé et exécuté :
`Unity.Jobs.IJobExtensions+JobStruct<Uncapped.DebugDrawingJob>.ExecuteJobFunction`
est présent (`0x1816DF840`), ainsi que `BurstCompiler.HashCode64` associé.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `DebugDrawingJob.Execute` | `ALINE.Drawing` + `Unity.Burst` | `NativeArray<float3>` | commandes de dessin |
| `DebugPointsDrawingJob.Execute` | idem | `NativeArray<float2>` | points |
| `AIManager` | `ALINE.Drawing.CommandBuilder` | état IA | debug visuel |

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| tracer une ligne debug | remplir les `NativeArray` de `DebugDrawingJob` puis `Builder.Arc/Arrow` dans `Execute` |
| ajouter une forme | `ShapeType` (enum de `Uncapped`) + branche dans `Execute` |
| activer/désactiver | `AIManager.SetNeedAIDebugInfo(bool)` (`0x1808F26D0`) |

## 6. Contraintes

- `CommandBuilder` est un **struct Burst** : il ne peut être utilisé que dans un
  job `[BurstCompile]`, pas sur le thread principal avec des objets managés.
- Les types `float3`/`Color` proviennent de `Unity.Mathematics`/`UnityEngine`.
- Le debug n'est **pas** piloté par le joueur : `SetNeedAIDebugInfo` l'active.
- **Aucun composant** ALINE sur un asset : pas de ligne « statique » en scène.

## 7. Exemples techniques

```csharp
[BurstCompile]
public struct DebugDrawingJob : IJob
{
    public ALINE.Drawing.CommandBuilder Builder;
    [ReadOnly] public NativeArray<float3> PayLoad0;
    [ReadOnly] public NativeArray<float3> PayLoad1;

    public void Execute()
    {
        for (int i = 0; i < PayLoad0.Length; i++)
            Builder.Arrow(PayLoad0[i], PayLoad1[i], Color.white);
    }
}
```

## 8. Recettes

```powershell
python -u _lot22_asm_refs.py ALINE
python -u _lot22_whois_type.py CommandBuilder   # -> ALINE.dll/Drawing/CommandBuilder (unique)
python -u find_group.py "ALINE/Drawing" | Select-Object -Last 1
python -u find_group.py "DebugDrawingJob" | Select-Object -First 4
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `CommandBuilder` est un champ de `DebugDrawingJob`/`DebugPointsDrawingJob` | **prouvé** | stubs `RGame/**` + `_lot22_asm_refs.txt` |
| `CommandBuilder` n'existe que dans `ALINE.dll` | **prouvé** | `_lot22_whois_type.py` |
| `DebugDrawingJob.Execute` est compilé/exécuté | **prouvé** | `find_group.py` : `JobStruct<DebugDrawingJob>.ExecuteJobFunction` `0x1816DF840` |
| 0 composant posé | **prouvé** | `_audit_prefab_scripts.json` |

**État** : complet.