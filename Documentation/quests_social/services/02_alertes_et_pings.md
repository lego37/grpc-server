# services/02 — Alertes et pings (10)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 10.

| Type | Genre | Champs (offset) | Preuve |
|---|---|---|---|
| `AlertContext` | class | `Type`@`0x10`, `Priority`@`0x14`, `AudioChannelType`@`0x18`, `Position`@`0x1C`, `FireTime`@`0x28`, `Radius`@`0x2C`, `RadiusCooldown`@`0x30`, `Age`@`0x34`, `ShouldCreateMinimapPing`@`0x38`, `ShouldCreateOnScreenPing`@`0x39`, `ShouldAlertInScreen`@`0x3A` | `Create` `0x183B24450` |
| `AlertEventCreator` | class | 24 `IntKey<AlertEventRequirementElement>` (`0x20`–`0x78`), `_simulation`@`0x80`, `_techSystem`@`0x88`, `_unitManager`@`0x90`, `_serviceManager`@`0x98`, `_announcerManager`@`0xA0`, `_signalRouter`@`0xA8` | `Initialize` `0x183B220F0`, `Inject` `0x183B21E10` |
| `AlertManagerEventConfig` | class | `AttachTo`@`0x18`, `AlertEvent`@`0x1C`, `Properties`@`0x20` | `Trigger` `0x183B25330` |
| `AlertPrefab` | class | `_alertType`@`0x10`, `_prefab`@`0x18` | `_quest_api.txt` |
| `AlertPrefabsConfig` | class | `_alertPrefabs`@`0x18` | `OnValidate` `0x183E1F8E0` |
| `AlertPriority` | enum | `QueuePlay=0`, `ImmediatePlay=1` | source |
| `AlertType` | enum | 24 valeurs (`None`…`PingTechAdvancedStarforge=23`) | source |
| `AlertPingSignal` | struct | `Type` (`AlertType`), `Position` (`Vector3`) | `_quest_api.txt` |
| `PingType` | class (`IntegerElement<PingType, PingTable>`) | `Name`@`0x18`, `Cadences`@`0x20`, `CastableCondition`@`0x28`, `DisplayVariants`@`0x30` | `PingType.cs` |
| `PlayerPingSignal` | struct | `Player`, `Position`, `Type` (`IntKey<PingType>`) | `_quest_api.txt` |

## Comportement prouvé

- `AlertContext.Create` (`0x183B24450`) : `GenericPool<AlertContext>`
  (`0x186AED6D0`) → instance recyclée.
- `AlertEventCreator.Initialize` (`0x183B220F0`) : `add_GameCreatedEvent`
  (`0x183E5FA90`), `add_SimulationShutdownEvent` (`0x183E60230`).
- `AlertManagerEventConfig.Trigger` (`0x183B25330`).
- `PingType.DetermineCastPosition(Simulation, MapSystem, Vector3)` →
  `Vector3?` ; `PingType.CadenceType` = flags (`None=0`, `Global=2`,
  `Additional=4`).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| pooling d'alerte | prouvé | `0x183B24450` |
| abonnements | prouvé | `0x183B220F0` |
| `AlertType`/`AlertPriority` | prouvé | sources |
| `PingType` | prouvé | `PingType.cs` |

**État** : complet.

---

## Voir aussi

- [`../02_alertes_et_pings.md`](../02_alertes_et_pings.md)