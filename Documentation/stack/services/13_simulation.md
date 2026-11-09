# 13 — Simulation (moteur natif)

## Rôle

Exécuter la simulation déterministe (fixed-point) et exposer ses buffers de
frame au client managé.

## Cartographie

| Élément | VA |
|---|---|
| `Simulation.CreateGame` (managé) | `0x183DDF07D` |
| `Simulation.TryReadSimView` | `0x183E60840` |
| `Simulation.TryViewRecordedFrame` | `0x183E60D20` |
| `Simulation.TryUpdateSimLabelsBuffer` | `0x183E626D0` |
| `Simulation.get_SimFrames` | `0x183E920D50` |
| `Simulation.GetLocalPlayerPerspective` | `0x183E62AC0` |
| `Simulation.GetSimPlayerByArmyId` | `0x183E62B40` |
| exports natifs `Sim*` | `Hitman`/`Simulation.dll` |

Exports natifs (wrapper → lambda → corps) : `0x18000EF80` (create),
`0x1800105F0` (step), etc. Détail :
[`../../HDRP/12_exports_simulation.md`](../../HDRP/12_exports_simulation.md).

## Flux

```text
GameData --gzip--> client
  -> Simulation.CreateGame(...)          // 0x183DDF07D
  -> boucle : step(fixed64 time)
       -> SimFrameComponentBuffers (buffers de composants)
  -> systems lisent TryReadSimView / SimFrames
  -> présentation interpole les frames
```

## Dépendances

- `Simulation.dll` (natif, fixed-point), `RGame.FMath`.
- `SimFrameComponentBuffers` / `SimFrameCollection` (LOT-02).
- 31 systèmes (`systems/`).

## Points d'entrée

| Objectif | Où |
|---|---|
| Lire l'état | `TryReadSimView` / `SimFrames` |
| Modifier la cadence | `TimeSystem`, `IJobUpdate.MaxSteps` |
| Rejouer | `ReplayFiles` (CLI) |
| Patcher le natif | `Simulation.dll` (hors dépôt) |

## Contraintes

- Déterminisme : temps en **fixed64** (`GameTimeConversion.FloatTimeToFixed64Time`,
  `0x183AFE3F0`), pas de flottant dans la sim.
- Les buffers sont **par frame** : lire la frame courante, pas un index arbitraire.
- Le natif n'a **pas** de symboles : les noms de fonctions internes sont des
  reconstructions (voir `IA_Navigation_Collisions/`).

## Exemples techniques

```csharp
if (sim.TryReadSimView(frame, buffers, out var view)) { ... }
var perspective = sim.GetLocalPlayerPerspective();   // 0x183E62AC0
```

## Recette

```powershell
python -u Documentation\IA_Navigation_Collisions\outils\ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Simulation.dll" 180175890 0x300
```

## Limites

Le corps exact de certaines fonctions natives est prouvé par désassemblage mais
certaines sémantiques de champs restent marquées « reconstruction » dans
`IA_Navigation_Collisions/09_etat_et_limites.md`.