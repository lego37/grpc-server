# services/06 — Debug

**Namespace** : `Uncapped` / `GamePb`. **État** : **complet**. **Types** : 2.

| Type | Namespace | Base | Champs (offset) | Rôle |
|---|---|---|---|---|
| `DebugModifyFogOfWarCommand` | `Uncapped` | `ICommand` | `_enableFogOfWar`@`0x10` | commande de debug |
| `DebugModifyFogOfWarCommand` | `GamePb` | message protobuf | `enableFogOfWar_`@`0x18` | DTO (champ n° 1) |

---

## Comportement

- `Uncapped.DebugModifyFogOfWarCommand(bool enableFogOfWar)` construit la
  commande ; `ToProto()` (`override`) renvoie un `GamePb.DebugModifyFogOfWarCommand`.
- `GamePb.DebugModifyFogOfWarCommand` : `EnableFogOfWar` (`FieldNumber = 1`),
  `MergeFrom`/`WriteTo`/`CalculateSize`/`Clone` standard protobuf.

## Réimplémentation

```csharp
public sealed class DebugModifyFogOfWarCommand : ICommand
{
    private bool _enableFogOfWar;   // 0x10

    public DebugModifyFogOfWarCommand(bool enableFogOfWar)
        => _enableFogOfWar = enableFogOfWar;

    public override InputAction ToProto()
        => new InputAction
        {
            DebugModifyFogOfWar = new GamePb.DebugModifyFogOfWarCommand
            {
                EnableFogOfWar = _enableFogOfWar,
            }
        };
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `EnableFogOfWar` n° 1 | prouvé | `GamePb/DebugModifyFogOfWarCommand.cs` |
| `ToProto` | prouvé | signature |

**État** : complet.

---

## Voir aussi

- [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md)
- [`../09_fogofwar_manager.md`](../09_fogofwar_manager.md)