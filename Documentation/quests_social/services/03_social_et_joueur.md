# services/03 — Données joueur et social (7)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 7.

| Type | Champs (offset) | Méthode |
|---|---|---|
| `LocalPlayerInfoCache` | `Rating`@`0x10`, `PrevRating`@`0x14`, `League`@`0x18`, `PrevLeague`@`0x1C`, `WonMatch`@`0x20`, `IsPlayerAFK`@`0x21`, `IsFeatureJustUnlocked`@`0x22`, `NewRewards`@`0x28`, `NewProgressionRewards`@`0x30` | `Reset` `0x183DB6C80` |
| `PlayerMatchEntry` | `Player`@`0x10`, `PlayerWonMatch`@`0x18` | `Reset` `0x180974980` |
| `PartyInvite` | `Sender`@`0x10`, `InviteExpiry`@`0x18`, `PartyType`@`0x20`, `GameMode`@`0x24` | `Equals`/`GetHashCode` |
| `ArmyToProto` | — | `ToProto(ArmySetup)` |
| `FTUEArmyToProto` | `_clientGlobalConfig`@`0x18`, `PlayerDeck`@`0x20`, `PlayerCosmetics`@`0x28`, `EnemyPlayerName`@`0x30`, `EnemyDeck`@`0x38`, `EnemyCosmetics`@`0x40` | `ToProto` `0x183DB0A70`, `UpdateDynamicConfig` `0x183DAFE50` |
| `TailoredUXResponseHandler` | `_signalRouter`@`0x38`, `_tailoredUXManager`@`0x40`, `_handledType`@`0x48`, `_activeResponse`@`0x50`, `_inactiveResponse`@`0x58` | `Initialize`, `Release` |
| `UIPlayerFunds` | `_supplyCapMaxed`@`0x78`, `_supplyCapDefault`@`0x88`, `_notEnoughPrimaryFundTween`@`0x98`, `_notEnoughSecdonaryFundTween`@`0xA0`, `_notEnoughSupplyTween`@`0xA8`, `_notEnoughAnyFundTween`@`0xB0`, `_signalRouter`@`0xB8`, `_serviceManager`@`0xC0` | `UpdateFunds(ArmyResources)` `0x183EAE890` |

## Comportement prouvé

- `LocalPlayerInfoCache.Reset` (`0x183DB6C80`) et `PlayerMatchEntry.Reset`
  (`0x180974980`) vident l'état entre deux parties.
- `FTUEArmyToProto.UpdateDynamicConfig` (`0x183DAFE50`) filtre les unités
  (`Id`/config) pour construire la config FTUE.
- `UIPlayerFunds.UpdateFunds` (`0x183EAE890`) met à jour les tweens de fonds.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_quest_api.txt` |
| `Reset` | prouvé | `0x183DB6C80` / `0x180974980` |
| `FTUEArmyToProto` | prouvé | `0x183DB0A70` / `0x183DAFE50` |
| `UpdateFunds` | prouvé | `0x183EAE890` |

**État** : complet.

---

## Voir aussi

- [`../03_donnees_joueur.md`](../03_donnees_joueur.md)