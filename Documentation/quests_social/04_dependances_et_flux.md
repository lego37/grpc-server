# 04 — Dépendances et flux

**Rôle** : dépendances des types quêtes/alertes/social et flux.

---

## 1. Dépendances

```text
UnityEngine (GameObject, Vector3, Color, UnityEvent, Sprite, DateTime)
      ▲
Uncapped (QuestRuntimeState, IQuestFilter, AlertEvent, EventContext, SimPlayer,
      PlayerHandleWithName, ArmySetup, ArmyConfig, ArmyResources, SignalRouter,
      TailoredUXManager, IAudioProperty)
      ▲
20 types quêtes/alertes/social
      ▲
Services : Simulation, ServiceManager, TechSystem, UnitManager, AnnouncerManager,
      FrontServerIntegration, Cosmetics, ClientGlobalConfigDefinition
```

| Type | Dépend de | Utilisé par |
|---|---|---|
| `QuestUtil` | `QuestRuntimeState`, `IQuestFilter` | UI de quêtes |
| `QuestItem` | `QuestDefinition`, `QuestConfig` | conversion proto |
| `AlertEventCreator` | `Simulation`, `TechSystem`, `UnitManager`, `AnnouncerManager`, `SignalRouter`, `AlertEventRequirementElement` | alertes in-game |
| `AlertContext` | `GenericPool<AlertContext>`, `AlertEvent` | affichage d'alerte |
| `AlertManagerEventConfig` | `IAudioProperty`, `AlertEvent`, `TransformLabel` | audio/alerte |
| `AlertPrefab` / `AlertPrefabsConfig` | `AlertType`, `GameObject` | prefabs d'alerte |
| `PingType` | `ICastableCondition`, `AbilityGroup`, `AlertEventRequirementElement`, `ICastPositionResolver` | pings |
| `LocalPlayerInfoCache` | `MatchmakingLeague`, `Reward`, `EndOfGameProgressionReward` | écrans post-partie |
| `PlayerMatchEntry` | `SimPlayer` | suivi de match |
| `PartyInvite` | `PlayerHandleWithName`, `PartyType`, `GameMode` | social/party |
| `ArmyToProto` / `FTUEArmyToProto` | `ArmySetup`, `DynamicGameConfig`, `Cosmetics` | config d'armée |
| `TailoredUXResponseHandler` | `SignalRouter`, `TailoredUXManager` | UX adaptative |
| `UIPlayerFunds` | `ArmyResources`, `UITween`, `ServiceManager` | HUD fonds |

## 2. Flux alertes

```text
AlertEventCreator.Initialize          0x183B220F0
  -> GameCreatedEvent / SimulationShutdownEvent
  -> (par événement) AlertEventRequirementElement (LOT-11)
  -> AlertContext.Create(alertEvent, pos)   0x183B24450  (pool)
  -> AlertManagerEventConfig.Trigger        0x183B25330
  -> AlertPrefabsConfig -> prefab (AlertType)
  -> signaux : AlertPingSignal / PlayerPingSignal
```

## 3. Flux quêtes

```text
QuestDefinition -> QuestItem.ToProto       0x183DD9D80 -> QuestConfig
QuestRuntimeState[] + IQuestFilter
  -> QuestUtil.GetResultCount              0x183DD6750
  -> QuestProgressModel / QuestProgressVM (ui_vm)
  -> QuestFilterManager (conditions/)
```

## 4. Flux fin de partie

```text
LocalPlayerInfoCache (Rating/League/WonMatch/NewRewards)
PlayerMatchEntry (Player/PlayerWonMatch)
  -> UIGameCompletedContent / PostGameRewardItemVM (ui_vm)
```

## 5. Voir aussi

- [`02_alertes_et_pings.md`](02_alertes_et_pings.md)
- [`03_donnees_joueur.md`](03_donnees_joueur.md)
- [`../conditions/services/05_filtres_quete.md`](../conditions/services/05_filtres_quete.md)