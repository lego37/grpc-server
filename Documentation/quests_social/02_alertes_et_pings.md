# 02 — Alertes et pings

**Rôle** : décrire le système d'alertes et de pings.

---

## 1. `AlertType` (enum)

`None=0`, `Warning=1`, `Confirmation=2`, `PingGeneric=3`, `Emote=4`, `Attack=5`,
`Rally=6`, `MoveTo=7`, `AllyAction=8`, `TechFoundryStarted=9`,
`TechFoundryCompleted=10`, `TechStarforgeStarted=11`, `TechStarforgeCompleted=12`,
`TechAdvancedFoundryStarted=13`, `TechAdvancedFoundryCompleted=14`,
`TechAdvancedStarforgeStarted=15`, `TechAdvancedStarforgeCompleted=16`,
`PingAttack=17`, `PingDefend=18`, `PingExpand=19`, `PingTechFoundry=20`,
`PingTechStarforge=21`, `PingTechAdvancedFoundry=22`,
`PingTechAdvancedStarforge=23`.

## 2. `AlertPriority` (enum)

`QueuePlay=0`, `ImmediatePlay=1`.

## 3. `AlertContext`

| Offset | Champ |
|---:|---|
| `0x10` | `Type` (`AlertType`) |
| `0x14` | `Priority` (`AlertPriority`) |
| `0x18` | `AudioChannelType` |
| `0x1C` | `Position` (`Vector3`) |
| `0x28` | `FireTime` |
| `0x2C` | `Radius` |
| `0x30` | `RadiusCooldown` |
| `0x34` | `Age` |
| `0x38` | `ShouldCreateMinimapPing` |
| `0x39` | `ShouldCreateOnScreenPing` |
| `0x3A` | `ShouldAlertInScreen` |

`AlertContext.Create(AlertEvent alertEvent, Vector3 position)` (`0x183B24450`)
récupère une instance depuis un `GenericPool<AlertContext>`
(`TypeInfo:GenericPool<AlertContext>` `0x186AED6D0`), la remplit et la
renvoie — **pooling obligatoire**.

## 4. `AlertEventCreator`

`AlertEventCreator` porte ~24 `IntKey<AlertEventRequirementElement>`
(`WelcomeBackRequirement`@`0x20` … `InsufficientHealthEventRequirement`@`0x78`)
et les services `_simulation`@`0x80`, `_techSystem`@`0x88`,
`_unitManager`@`0x90`, `_serviceManager`@`0x98`,
`_announcerManager`@`0xA0`, `_signalRouter`@`0xA8`.

```csharp
public override void Initialize();                        // 0x183B220F0
public override void Inject(IGameDependenciesProvider d); // 0x183B21E10
public override void Release();
```

`Initialize` (`0x183B220F0`) s'abonne à `GameCreatedEvent` (`0x183E5FA90`) et
`SimulationShutdownEvent` (`0x183E60230`).

## 5. `AlertManagerEventConfig`

| Offset | Champ |
|---:|---|
| `0x18` | `AttachTo` (`IntKey<TransformLabel>`) |
| `0x1C` | `AlertEvent` (`IntKey<AlertEvent>`) |
| `0x20` | `Properties` (`IAudioProperty[]`) |

Méthodes : `get_IsValid`, `HasProperty<T>()`, `Trigger(EventContext)`
(`0x183B25330`). C'est un événement audio/alerte attaché à un transform.

## 6. Prefabs d'alerte

| Type | Champs (offset) |
|---|---|
| `AlertPrefab` | `_alertType`@`0x10` (`AlertType`), `_prefab`@`0x18` (`GameObject`) |
| `AlertPrefabsConfig` | `_alertPrefabs`@`0x18` (`AlertPrefab[]`) ; `OnValidate()` `0x183E1F8E0` |

## 7. Pings

| Type | Contenu |
|---|---|
| `PingType` | `IntegerElement<PingType, PingTable>` : `Name`@`0x18`, `Cadences`@`0x20` (`CadenceType`), `CastableCondition`@`0x28` (`ICastableCondition`), `DisplayVariants`@`0x30` ; `CanCast(Simulation)`, `DetermineCastPosition(Simulation, MapSystem, Vector3)`, `GetActiveDisplay(Simulation, SimPlayer)` |
| `PingType.DisplayVariant` | `Prerequisite`@`0x10` (`ICastableCondition`), `AbilityGroup`@`0x18`, `DisplayName`@`0x20`, `Icon`@`0x28`, `AlertEvent`@`0x30`, `PositionResolver`@`0x38` |
| `PingType.CadenceType` | `[Flags]` : `None=0`, `Global=2`, `Additional=4` |
| `PlayerPingSignal` (struct) | `Player` (`SimPlayer`), `Position` (`Vector3`), `Type` (`IntKey<PingType>`) |
| `AlertPingSignal` (struct) | `Type` (`AlertType`), `Position` (`Vector3`) |

`PingType.CadenceTypes` (static) liste les cadences valides.

---

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `AlertContext.Create` + pooling | prouvé | `0x183B24450` |
| `AlertEventCreator.Initialize` + abonnements | prouvé | `0x183B220F0` |
| `AlertManagerEventConfig.Trigger` | prouvé | `0x183B25330` |
| `AlertType`/`AlertPriority` | prouvé | sources |
| `PingType` | prouvé | `_quest_api.txt` / `PingType.cs` |

**État** : complet.

---

## 9. Voir aussi

- [`services/02_alertes_et_pings.md`](services/02_alertes_et_pings.md)
- [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)
