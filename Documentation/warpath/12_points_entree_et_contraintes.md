# 12 — Points d'entrée et contraintes

**Rôle** : synthèse transversale de Warpath (sections 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris des fiches
`01`–`11`.

**Niveau** : `prouvé` / `contrat` / `reconstruction` (voir [README](README.md) §4).

---

## 1. Points d'entrée

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Initialiser la saison | `BattlePassRuntime.Init` (`0x180845F80`) écrit `_accountService` (`+0x78`) | [`00`](00_sources_et_preuves.md) §2.3 |
| Mettre à jour la progression | `ProgressionRuntime.UpdateProgressionLevel` (`0x183D2F510`), `AssignProgressionRequiredLevel` (`0x183D317C0`) | [`04`](04_progression_et_niveaux.md) |
| Ordonner les récompenses | `InterleaveFreeAndPaidRewardItems` (`0x183E25630`), `MergeRewardsByRequiredProgress` (`0x183D312E0`) | [`05`](05_recompenses_et_claim.md) |
| Lire/écrire une récompense | `ProgressionRewardItemRuntime.FromProto/UpdateState` (`0x183D2D470`/`0x183D2D570`) | [`05`](05_recompenses_et_claim.md) |
| Vérifier l'abonnement premium | `BattlePassRuntime.IsSubscribed()` → `SteamInventory.IsOwned` (`0x183E259C0`) | [`06`](06_premium_et_achat_de_niveaux.md) |
| Connaître le prix | `SubscriptionPrice()` → `EntitlementExchangeCost.CostAmount` (`0x183E25A20`) | [`06`](06_premium_et_achat_de_niveaux.md) |
| Acheter le pass premium | `SteamInventory.CraftItems(BattlePassEntitlementKey, currency, price)` | [`06`](06_premium_et_achat_de_niveaux.md) |
| Acheter des niveaux | `UIBattlepassPurchaseLevelsVM` → `count × PricePerLevel` (contrôle + dialogue, **pas** de transaction) | [`06`](06_premium_et_achat_de_niveaux.md) |
| Ouvrir l'écran | `BattlepassMainScreen` (prefab `40`, `BattlepassMainScreenVM`) | [`07`](07_ui_et_scenes.md) |
| Obtenir un cosmétique | `08_acquisition_cosmetiques.md` (4 sources) | [`08`](08_acquisition_cosmetiques.md) |

---

## 2. Contraintes

1. **Le serveur accorde, le client affiche** : `RewardState` = `None`(0) /
   `Pending`(1) / `Granted`(2) ; le client ne fait pas passer une récompense à
   `Granted`.
2. **Premium** : `RequiresSubscription = !isFree` ; le verrou dépend de
   `IsSubscribed()` (`SteamInventory.IsOwned`).
3. **Achat de niveaux inachevé** : `UpgradeBattlePassLevel` calcule le prix mais
   ne réalise **aucune transaction** (IL + natif) — ne pas supposer un achat.
4. **Progression serveur** : `LoginResponse.ProfileData.playerProgression` /
   `playerSeasonalProgression` et `ReconcileProgressionResponse` viennent du
   backend ; sans lui, l'état n'est pas observable (`LEDGER/04` §2).
5. **Protos** : `BattlePassConfig`, `BattlePassRuntimeState`, `ProgressionState`
   (`RGame.Generated.Theme`) ; respecter les champs (LOT-15).
6. **Steam** : l'entitlement premium et les récompenses passent par
   `SteamInventory`/`Entitlement` (voir `steam/`).
7. **IL2CPP** : adresses partagées par *identical code folding* ; toujours
   vérifier que `il2cpp_disasm.py <VA>` affiche le bon nom.
8. **Build** : Unity `2022.3.40f1`, IL2CPP.

---

## 3. Preuves et état

| Affirmation | Preuve |
|---|---|
| Warpath = battle pass | localisations (`README` §3) |
| `UpgradeBattlePassLevel` sans transaction | `06` §3.5–3.6 |
| État | **complet** |