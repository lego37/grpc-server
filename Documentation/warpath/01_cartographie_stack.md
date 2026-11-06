# 01 — Cartographie de la stack Warpath

**Rôle** : lister tous les composants du battle pass, des données statiques à
l'UI, avec leur rôle et leur dépendance.

---

## 1. Couches

```text
Données (ScriptableObjects + tables)
  SeasonTable / SeasonSource / SeasonDefinition
  BattlePassDefinition / BattlePassProgressionDefinition
  ProgressionTable / ProgressionItem / ProgressionDefinition
  ProgressionRewardItemDefinition / BattlePassItemSource
  Reward / RewardItemEntitlement / RewardItemFeatureUnlock / RewardItemStat
  ProgressionCriteria / Criterion
  ProgressionManagementConfigDefinition / SeasonManagementConfigDefinition
  GeneratorDefinition / BundleDefinition (coffres et bundles)

Runtime (managé)
  SeasonRuntime
    ├─ BattlePassRuntime : ProgressionRuntime
    │     ├─ free : ProgressionRuntime (track gratuite)
    │     └─ paid : ProgressionRuntime (track premium)
    ├─ MockSeasonChestData (coffres de saison)
    └─ SeasonItemsIntKey / _legendarySeasonItemsIntKey
  ProgressionRuntime (abstrait)
    ├─ _rewardItems : List<ProgressionRewardItemRuntime>
    ├─ CurrentLevel / CurrentTotalProgress / seuils
    └─ ProgressionRewardItemRuntime (par palier)
  AccountService (agrégateur : profil, saison, quêtes)

Protos (RGame.Generated)
  BattlePassConfig / BattlePassState / BattlePassRuntimeState
  ProgressionConfig / ProgressionState / ProgressionRuntimeState / ProgressionKey
  ProgressionItemConfig / ProgressionItemState / Reward / RewardState
  PlayerSeasonalProgression / SeasonRuntimeState
  GrantedNewReward / EndOfGameProgressionReward
  ReconcileProgressionRequest/Response, LockProgressionRequest/Response
  EndOfGameRequest / EndOfGameResponse

Services gRPC
  FrontService   (login, profil, save, reconcile progression, debug)
  RewardService  (RewardConnection : EndOfGame / Reconcile / ServiceEvent)
  AccountService (profil, progression, ratings, feature flags)

UI
  BattlepassMainScreenVM : ProgressionVM
  ProgressionRewardItemVM / ProgressionRewardItemPagerVM
  BattlepassPostGameVM / BattlepassFinalRewardVM / BattlePassItemConfirmationVM
  UIShopBPPurchaseVM / UIBattlepassPurchaseLevelsVM
  SeasonProgressVM / SeasonStatsVM / SeasonBadgesVM
  UIBattlepassSeasonWelcomeVM / UIBattlepassSeasonEndVM

Jeu / acquisition
  SteamInventory (générateurs, achat, craft)
  Cosmetics / CosmeticsUtils (loadout 12 slots)
```

---

## 2. Types et responsabilités

| Type | Fichier | Rôle |
|---|---|---|
| `SeasonDefinition` | `SeasonDefinition.cs` | porte `BattlePassDefinition` |
| `SeasonSource` | `SeasonSource.cs` | entrée de table (`IntKey<SeasonSource>`), `ToProto → SeasonConfig` |
| `SeasonRuntime` | `SeasonRuntime.cs` | runtime de saison : battle pass, coffres, items de saison |
| `BattlePassDefinition` | `BattlePassDefinition.cs` | clés free/paid/entitlement, `ToProto → BattlePassConfig` |
| `BattlePassProgressionDefinition` | `BattlePassProgressionDefinition.cs` | `ProgressionDefinition` (marqueur) |
| `BattlePassItemSource` / `BattlePassItemRuntime` | `BattlePassItemSource.cs` | spécialisations d'item de progression |
| `BattlePassRuntime` | `BattlePassRuntime.cs` | `ProgressionRuntime` du pass |
| `ProgressionItem` / `ProgressionTable` | `ProgressionItem.cs` | entrée de table de progression |
| `ProgressionDefinition` | `ProgressionDefinition.cs` | liste de `ProgressionRewardItemDefinition` |
| `ProgressionRewardItemDefinition` | `ProgressionRewardItemDefinition.cs` | `{ Id, Reward, Criteria }` |
| `Reward` | `Reward.cs` | `Entitlement[]`, `FeatureUnlock[]`, `Stat[]` |
| `ProgressionCriteria` | `ProgressionCriteria.cs` | seuil (stat + opérateur) |
| `ProgressionRuntime` | `UI/ProgressionRuntime.cs` | niveaux et paliers |
| `ProgressionRewardItemRuntime` | `UI/ProgressionRewardItemRuntime.cs` | palier runtime (état, récompense) |
| `ProgressionManagementConfigDefinition` | `ProgressionManagementConfigDefinition.cs` | conf globale (saison, quêtes, daily) |
| `SeasonManagementConfigDefinition` | `SeasonManagementConfigDefinition.cs` | saison courante |

---

## 3. Protos

| Message | Champs | Rôle |
|---|---|---|
| `BattlePassConfig` | 1 `battlePassFreeProgressionId`, 2 `battlePassPaidProgressionId`, 3 `battlePassEntitlementId` | config |
| `BattlePassState` | 1 `battlePassFree`, 2 `battlePassPaid` (`ProgressionState`) | état joueur |
| `BattlePassRuntimeState` | 1 `battlePassFree`, 2 `battlePassPaid` (`ProgressionRuntimeState`), 3 `battlePassEntitlementId` | état runtime |
| `ProgressionConfig` | 1 `id`, 2 `items` (`ProgressionItemConfig`) | config |
| `ProgressionRuntimeState` | 1 `progressionConfig`, 2 `progressionState`, 3 `optionalStatSource` | runtime |
| `ProgressionState` | 1 `key`, 2 `items`, 3 `sourceType` | état |
| `ProgressionItemConfig` | 1 `id`, 2 `reward`, 3 `criteria` | config d'item |
| `ProgressionItemState` | 1 `id`, 2 `state`, 3 `grantedReward`, 4 `steamRequestId`, 5 `unixTimeSeconds` | état d'item |
| `ProgressionKey` | 1 `seasonId`, 2 `progressionId` | clé |
| `PlayerSeasonalProgression` | 1 `seasonId`, 2 `battlePass`, 3 `statSource`, 4 `weeklyQuests` | progression saison |
| `SeasonRuntimeState` | 1 `battlePass`, 2 `seasonId`, 3 `seasonStatSource`, 4 `weeklyQuests` | runtime saison |
| `EndOfGameProgressionReward` | 1 `key`, 2 `rewardState` | récompense de fin de partie |
| `GrantedNewReward` | oneof 10 `progressionReward` / 11 `gamePlayedReward` / 12 `questReward` / 13 `dailyLoginReward` / 14 `socialLinkReward` | récompense accordée |

---

## 4. Dépendances

```text
SeasonRuntime
  ├─> BattlePassDefinition.ToProto -> BattlePassConfig (envoyé au serveur)
  ├─> BattlePassRuntime (free + paid)
  │     ├─> ProgressionRuntime.FromProto(ProgressionRuntimeState, isFree)
  │     ├─> ProgressionRewardItemRuntime.FromProto(config, state, isFree)
  │     └─> SteamInventory.IsOwned(BattlePassEntitlementKey)   [premium]
  └─> GeneratorDefinition / SeasonRuntime coffres -> SteamInventory.RunSteamGenerator

AccountService
  ├─> SeasonRuntime.UpdateState(PlayerSeasonalProgression, quests, source)
  ├─> GameServerIntegration.EndOfGameRequest  -> EndOfGameResponse
  └─> FrontServerIntegration.ReconcileProgressionRequest -> ReconcileProgressionResponse

UI (ProgressionVM)
  └─> ProgressionRuntime.CurrentLevel / RewardItems / ProgressionUpdated
```

---

## 5. Ce qui n'est **pas** dans la stack

- pas de calcul de progression côté client (le serveur envoie les états) ;
- pas de claim manuel par le joueur (le serveur accorde) ;
- pas de stockage local du pass (uniquement le profil serveur) ;
- pas de matchmaking/DLC dédié (le pass fait partie du profil global).

---

## 6. Voir aussi

- [02_flux_execution.md](02_flux_execution.md) — ordre d'exécution.
- [03_modele_de_donnees.md](03_modele_de_donnees.md) — données.
- [`../steam/01_cartographie_stack.md`](../steam/01_cartographie_stack.md) — couche Steam.
