# Warpath (battle pass) — documentation opérationnelle

**But** : documenter **Warpath**, le battle pass de Battle Aces (retail
`37822`) : modèle de données (`SeasonDefinition`, `BattlePassDefinition`,
`ProgressionDefinition`, `Reward`), progression (`ProgressionRuntime`,
`BattlePassRuntime`, `SeasonRuntime`), récompenses (gratuit/premium), claim,
achat du pass premium et achat de niveaux, écrans (`BattlepassMainScreen`,
post-partie, saison), persistance proto, et **comment reproduire** le tout côté
serveur et côté émulateur Steam.

**Périmètre** : Unity `2022.3.40f1`, IL2CPP ; client `Default` livré ; API
`RGame.Generated.Theme` (protos `CommonPb`, `RewardPb`, `AccountPb`,
`FrontPb`).

**Important — vocabulaire**. « Warpath » est le nom **in-game** du battle pass.
Preuve par localisation (`serveur/analysis/_loc_all.json`) :

| Clé | en-US | Notes |
|---|---|---|
| `Battlepass` | `Warpath` | nom affiché |
| `BattlepassRewardsTitle` | `Warpath Rewards` | titre du panneau |
| `BattlepassFeature` | `Warpath (Battle Pass)` | équivalence explicite |
| `PurchaseBPText` / `PurchaseBattlepassTitle` | `Purchase Warpath` | achat |
| `PurchaseBPNow` | `Purchase Warpath Now!` | promo |
| `RequiresBattlePass` | `Requires purchase of Warpath` | récompense premium |
| `BattlepassRequired` | `Warpath Required` | verrou |
| `AvailableOnlyInBattlepass` | `Available only in the Warpath` | unité |
| `UnitAvailableInBattlepass` | `This unit is available in the Warpath` | unité |
| `GoToBattlepass` | `Go To Warpath` | navigation |
| `SeasonDialogPurchaseText` | `Purchase Warpath and get premium rewards!` | saison |
| `BattlepassRewardsPostGame` | `Claim rewards now by purchasing the Warpath!` | post-partie |
| `ClosedBetaTooltip` | `All premium Warpath rewards are free to claim during Closed Beta ...` | CBT |

**Avertissement** : les ébauches du dépôt (frontemu, shim) ne servent pas de
preuve du comportement retail. Cette documentation s'appuie sur le code
décompilé `work\DiffableCs\`, les protos `RGame.Generated`, le désassemblage
natif (`GameAssembly.dll`, `names_index.tsv`), les assets (localisation, tables)
et les journaux.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, preuves | Complet |
| [01_cartographie_stack.md](01_cartographie_stack.md) | tous les composants/modules | Complet |
| [02_flux_execution.md](02_flux_execution.md) | ordre d'init et cycle de vie | Complet |
| [03_modele_de_donnees.md](03_modele_de_donnees.md) | saison, battle pass, tracks, récompenses | Complet |
| [04_progression_et_niveaux.md](04_progression_et_niveaux.md) | XP, niveaux, calcul, seuils | Complet |
| [05_recompenses_et_claim.md](05_recompenses_et_claim.md) | `RewardState`, claim, `GrantedNewReward` | Complet |
| [06_premium_et_achat_de_niveaux.md](06_premium_et_achat_de_niveaux.md) | abonnement, prix, achat de niveaux | Complet |
| [07_ui_et_scenes.md](07_ui_et_scenes.md) | `BattlepassMainScreen`, post-partie, saison, scènes | Complet |
| [08_acquisition_cosmetiques.md](08_acquisition_cosmetiques.md) | obtenir des cosmétiques via Warpath | Complet |
| [09_recettes.md](09_recettes.md) | recettes complètes (serveur + client) | Complet |
| [10_pieges_et_limites.md](10_pieges_et_limites.md) | erreurs, pièges, limites | Complet |
| [11_verifications.md](11_verifications.md) | commandes de vérification | Complet |
| [12_donnees_reelles_battlepass.md](12_donnees_reelles_battlepass.md) | paliers réels CBT2 (9 free + 11 paid), entitlements, seuils, intégration FrontEmu | Complet |
| [12_points_entree_et_contraintes.md](12_points_entree_et_contraintes.md) | points d'entrée, contraintes | Complet |
| [fonctions/README.md](fonctions/README.md) | comportement par méthode (5 fiches) | Complet |

---

## 2. Résumé en une page

```text
Données (ScriptableObjects)
  SeasonTable       -> SeasonSource(id, SeasonDefinition)
  SeasonDefinition  -> BattlePassDefinition
  BattlePassDefinition {
      FreeBattlePass  : IntKey<ProgressionItem>
      PaidBattlePass  : IntKey<ProgressionItem>
      PaidBattlePassEntitlement : IntKey<Entitlement>
  }
  ProgressionTable  -> ProgressionItem(id, ProgressionDefinition)
  ProgressionDefinition -> ProgressionRewardItemDefinition[]
  ProgressionRewardItemDefinition { Id, Reward, ProgressionCriteria }
  Reward { RewardType, Entitlement[], FeatureUnlock[], Stat[] }

Runtime
  SeasonRuntime
    ├─ BattlePassRuntime : ProgressionRuntime (track gratuite + track premium)
    ├─ SeasonId, SeasonEndDate
    └─ SeasonItemsIntKey (cosmétiques de la saison)
  BattlePassRuntime (sous-classe)
    ├─ _freeRewardItems / _paidRewardItems
    ├─ _freeBattlePassKey / _paidBattlePassKey (ProgressionKey)
    ├─ BattlePassEntitlementKey = state.battlePassEntitlementId
    ├─ IsSubscribed()      -> SteamInventory.IsOwned(BattlePassEntitlementKey)
    ├─ SubscriptionPrice() -> EntitlementExchangeCost.CostAmount
    └─ EntitlementExchangeCost / PricePerLevel / LevelPurchaseCurrencyType
  ProgressionRuntime
    ├─ _rewardItems (interleave free+paid)
    ├─ CurrentLevel / CurrentTotalProgress / seuil suivant
    ├─ UpdateProgressionLevel(progress, source)
    └─ GetRewardItemForLevel(level)

Persistance (serveur)
  LoginResponse.ProfileData.playerProgression / playerSeasonalProgression
    -> AccountService.HandleProgressionUpdate -> SeasonRuntime.UpdateState
  ReconcileProgressionResponse { playerProgression, newRewards[] }
  EndOfGameResponse { newRewards[] / progression }
  GrantedNewReward = ProgressionReward | GamePlayed | Quest | DailyLogin | SocialLink

Récompenses (claim)
  RewardState = None(0) / Pending(1) / Granted(2)
  Le serveur accorde (Granted) ; le client affiche (BattlepassPostGameVM)
  Premium : RequiresSubscription = !isFree ; verrou si !IsSubscribed()

Achat
  Premium : SteamInventory.CraftItems(BattlePassEntitlementKey, currency, price)
  Niveaux : UIBattlepassPurchaseLevelsVM -> PricePerLevel * n
            (build retail : contrôle + dialogue, PAS de transaction)
```

---

## 3. Ce qui est prouvé

- la correspondance **Warpath = battle pass** (localisations ci-dessus) ;
- le modèle `BattlePassDefinition` / `ProgressionRewardItemDefinition` / `Reward`
  et les protos `BattlePassConfig` / `BattlePassRuntimeState` / `ProgressionState` ;
- `BattlePassRuntime : ProgressionRuntime`, avec `IsSubscribed()` déléguant à
  `SteamInventory.IsOwned` (`0x183E259C0`) et `SubscriptionPrice()` retournant le
  `CostAmount` de `EntitlementExchangeCost` (`0x183E25A20`) ;
- `BattlePassRuntime.Init` (`0x180845F80`) écrit `_accountService` (`+0x78`) ;
  l'adresse est partagée par *identical code folding* (l'IL tranche) ;
- l'achat de niveaux : prix (`count × PricePerLevel`) et solde
  (`EntitlementExchangeCost.EntitlementKey`) prouvés, mais **aucune transaction**
  dans `UpgradeBattlePassLevel` (IL + natif) — fonctionnalité inachevée ;
- `UpdateProgressionLevel` : calcul du niveau par seuils cumulés
  (`0x183D2F510`), `AssignProgressionRequiredLevel` (`0x183D317C0`) ;
- `InterleaveFreeAndPaidRewardItems` (`0x183E25630`) et
  `MergeRewardsByRequiredProgress` (`0x183D312E0`) ;
- `ProgressionRewardItemRuntime.FromProto/UpdateState` (`0x183D2D470`/`0x183D2D570`),
  `RewardState` = None/Pending/Granted ;
- le flux `ReconcileProgressionResponse` → `AccountService` →
  `SeasonRuntime.UpdateState` ;
- l'écran `BattlepassMainScreen` (prefab `40`, VM `BattlepassMainScreenVM`).

---

## 4. Conventions

- VA = `0x180000000 + RVA`. Toujours vérifier que `il2cpp_disasm.py <VA>` affiche
  le bon nom (RVAs aliasés, voir [00](00_sources_et_preuves.md) §2.4).
- `id` = `IntegerElement._id` ; `IntKey<T>` = poignée entière vers une table.
- **Prouvé** : lu dans un dump/désassemblage/proto. **Contrat** : signature +
  effets observables. **Reconstruction** : proposition non retail.

---

## 5. Fiches liées

| Sujet | Fiche |
|---|---|
| Cosmétiques (modèle, loadout, UI) | [`../cosmetiques/README.md`](../cosmetiques/README.md) |
| Steam (inventaire, achat, générateurs) | [`../steam/README.md`](../steam/README.md) |
| Écran battlepass (Bindy) | [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) |
| Dialogues secondaires (achat, loot box, saison) | [`../ui_menus/15_dialogues_secondaires.md`](../ui_menus/15_dialogues_secondaires.md) |
| Contrats front/game | [`../reseau_et_steam/04_contrats_front.md`](../reseau_et_steam/04_contrats_front.md) |
| Implémentation de référence | [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |

---

## 6. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire le modèle de données | 03 → `fonctions/01` |
| Refaire la progression et les niveaux | 04 → `fonctions/02` → `fonctions/03` |
| Refaire les récompenses et le claim | 05 |
| Refaire le premium et l'achat de niveaux | 06 → `fonctions/04` → [`../steam/07_achat_et_microtransactions.md`](../steam/07_achat_et_microtransactions.md) |
| Refaire l'écran Warpath | 07 → [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) |
| Obtenir des cosmétiques | 08 → [`../cosmetiques/11_recettes.md`](../cosmetiques/11_recettes.md) |
| Reproduire de bout en bout | 09 → [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |
| Diagnostiquer un bug | 10 → 11 |
