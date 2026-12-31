# services/05 — Enums, états et données

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 6.

| Type | Genre | Membres | Rôle |
|---|---|---|---|
| `AIDifficultyCategory` | enum | `Losing=0`, `Easy=1`, `Normal=2`, `Hard=3` | catégorie de difficulté |
| `AIType` | enum | `Code=0`, `SmokeTest=1`, `DONothing=2`, `Dll=3` | type de joueur IA |
| `AIStatus` | enum | `Connecting=0`, `Joining=1`, `WaitingForLocalPlayer=2`, `WaitingForHQ=3`, `Playing=4` | état de connexion |
| `AIS_EnabledConfig` | struct | `TimeLimit`@`0x0`, `PayLimit`@`0x1`, `TrackingReport`@`0x2`, `SocialAuthZ`@`0x3` | flags de service |
| `AIUnitDataFloat` | class (`IAIUnitData`) | `DataType`@`0x10` (`AIUnitDataFloatType`), `Value`@`0x14` | donnée flatbuffer |
| `AIUnitDataTag` | class (`IAIUnitData`) | `DataType`@`0x10` (`AIUnitDataTagType`) | donnée flatbuffer |

---

## Comportement

- `AIType.Dll` est le mode utilisé par le moteur natif (`AIProgram`) ; les
  autres modes sont du code managé/smoke test.
- `AIStatus` suit le cycle `Connecting → Joining → WaitingForLocalPlayer →
  WaitingForHQ → Playing`.
- `AIS_EnabledConfig.FromProto(AIS_EnabledConf)` / `Reset()`.
- `AIUnitDataFloat`/`AIUnitDataTag` sont sérialisés par `BuildFlatBuffer`
  (`CreateAIUnitDataFloat` `0x1839F5FE0`, `CreateAIUnitDataTag` `0x1839F6180`).

## Réimplémentation

```csharp
public enum AIType { Code = 0, SmokeTest = 1, DONothing = 2, Dll = 3 }
public enum AIStatus { Connecting = 0, Joining = 1, WaitingForLocalPlayer = 2,
                       WaitingForHQ = 3, Playing = 4 }
public enum AIDifficultyCategory { Losing = 0, Easy = 1, Normal = 2, Hard = 3 }

[Serializable]
public struct AIS_EnabledConfig
{
    public bool TimeLimit, PayLimit, TrackingReport, SocialAuthZ;
    public void FromProto(AIS_EnabledConf proto) { /* ... */ }
    public void Reset() => this = default;
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| valeurs d'enums | prouvé | `.cs` |
| création flatbuffer | prouvé | `0x1839F5FE0` / `0x1839F6180` |
| `AIS_EnabledConfig` | prouvé | `AIS_EnabledConfig.cs` |

**État** : complet.

---

## Voir aussi

- [`../11_lien_natif.md`](../11_lien_natif.md)
- [`../01_cartographie_stack.md`](../01_cartographie_stack.md)