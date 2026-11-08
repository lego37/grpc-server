# 03 — Données joueur et social

**Rôle** : décrire les types de données joueur et de social.

---

## 1. `LocalPlayerInfoCache`

| Offset | Champ |
|---:|---|
| `0x10` | `Rating` (int) |
| `0x14` | `PrevRating` (int) |
| `0x18` | `League` (`MatchmakingLeague`) |
| `0x1C` | `PrevLeague` (`MatchmakingLeague`) |
| `0x20` | `WonMatch` (bool) |
| `0x21` | `IsPlayerAFK` (bool) |
| `0x22` | `IsFeatureJustUnlocked` (bool) |
| `0x28` | `NewRewards` (`List<Reward>`) |
| `0x30` | `NewProgressionRewards` (`List<EndOfGameProgressionReward>`) |

`Reset()` (`0x183DB6C80`) vide le cache entre deux parties.

## 2. `PlayerMatchEntry`

| Offset | Champ |
|---:|---|
| `0x10` | `Player` (`SimPlayer`) |
| `0x18` | `PlayerWonMatch` (bool) |

`Reset()` (`0x180974980`).

## 3. `PartyInvite`

| Offset | Champ |
|---:|---|
| `0x10` | `Sender` (`PlayerHandleWithName`) |
| `0x18` | `InviteExpiry` (`DateTime`) |
| `0x20` | `PartyType` |
| `0x24` | `GameMode` |

`PartyInvite(PlayerHandleWithName sender, PartyType partyType, GameMode gameMode,
long unixTimeMilliseconds)` construit l'invitation ; `Equals`/`GetHashCode`
sont surchargés (comparaison par valeur).

## 4. Conversions d'armée

| Type | Construction | Champs |
|---|---|---|
| `ArmyToProto` | `ToProto(ArmySetup)` | — |
| `FTUEArmyToProto` | `ToProto(ArmySetup)` (`0x183DB0A70`) + `UpdateDynamicConfig(DynamicGameConfig, FrontServerIntegration, Cosmetics)` (`0x183DAFE50`) | `_clientGlobalConfig`@`0x18`, `PlayerDeck`@`0x20`, `PlayerCosmetics`@`0x28`, `EnemyPlayerName`@`0x30`, `EnemyDeck`@`0x38`, `EnemyCosmetics`@`0x40` |

`FTUEArmyToProto.Inject(ClientGlobalConfigDefinition)` configure le FTUE ;
`UpdateDynamicConfig` filtre les unités (`<>c` predicates) pour produire un
`ArmyConfig`.

## 5. `TailoredUXResponseHandler`

| Offset | Champ |
|---:|---|
| `0x38` | `_signalRouter` (`SignalRouter`) |
| `0x40` | `_tailoredUXManager` (`TailoredUXManager`) |
| `0x48` | `_handledType` (`UXTailoringType`) |
| `0x50` | `_activeResponse` (`UnityEvent`) |
| `0x58` | `_inactiveResponse` (`UnityEvent`) |

`Initialize()` / `Release()` : abonne l'`UnityEvent` actif/inactif selon l'état
du `TailoredUXManager` (réactions d'UX adaptative).

## 6. `UIPlayerFunds`

| Offset | Champ |
|---:|---|
| `0x78` | `_supplyCapMaxed` (`Color`) |
| `0x88` | `_supplyCapDefault` (`Color`) |
| `0x98` | `_notEnoughPrimaryFundTween` (`UITween`) |
| `0xA0` | `_notEnoughSecdonaryFundTween` (`UITween`) |
| `0xA8` | `_notEnoughSupplyTween` (`UITween`) |
| `0xB0` | `_notEnoughAnyFundTween` (`UITween`) |
| `0xB8` | `_signalRouter` (`SignalRouter`) |
| `0xC0` | `_serviceManager` (`ServiceManager`) |

`UpdateFunds(ArmyResources)` (`0x183EAE890`) met à jour l'affichage des fonds
(ressources primaires/secondaires, supply) et déclenche les tweens « fonds
insuffisants ».

---

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_quest_api.txt` |
| `Reset` (cache/match) | prouvé | `0x183DB6C80` / `0x180974980` |
| `FTUEArmyToProto.ToProto`/`UpdateDynamicConfig` | prouvé | `0x183DB0A70` / `0x183DAFE50` |
| `UIPlayerFunds.UpdateFunds` | prouvé | `0x183EAE890` |

**État** : complet.

---

## 8. Voir aussi

- [`services/03_social_et_joueur.md`](services/03_social_et_joueur.md)
- [`../ui_vm/10_models_et_reglages.md`](../ui_vm/10_models_et_reglages.md)
