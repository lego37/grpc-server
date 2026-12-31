# Fonctions Warpath — index

**Rôle** : comportement **par méthode**, avec signature, algorithme prouvé,
appelants et pièges. Chaque fiche est autonome et renvoie à la fiche thématique
correspondante.

| Fiche | Méthodes | VA |
|---|---|---|
| [01_fromproto.md](01_fromproto.md) | `SeasonRuntime.FromProto`, `BattlePassRuntime.FromProto`, `ProgressionRuntime.FromProto`, `ProgressionRewardItemRuntime.FromProto` | `0x183E279C0`, `0x183E25390`, `0x183D30E60`, `0x183D2D470` |
| [02_updateprogressionlevel.md](02_updateprogressionlevel.md) | `UpdateProgressionLevel`, `AssignProgressionRequiredLevel` | `0x183D2F510`, `0x183D317C0` |
| [03_interleave_rewarditems.md](03_interleave_rewarditems.md) | `InterleaveFreeAndPaidRewardItems`, `MergeRewardsByRequiredProgress`, `GetRewardItemForLevel`, `GetAllLockedItemsToLevel`, `WereAdditionalRewardsGranted`, `GetNewlyGrantedAdditionalReward` | `0x183E25630`, `0x183D312E0`, `0x183D302C0`, `0x183D300D0`, `0x183D30370`, `0x183D30780` |
| [04_premium_prix.md](04_premium_prix.md) | `IsSubscribed`, `SubscriptionPrice`, `UpdatePaidBattlepassPrice`, `CraftItems` | `0x183E259C0`, `0x183E25A20`, `0x183E25B00`, `0x183E84D10` |
| [05_ui_progressionvm.md](05_ui_progressionvm.md) | `ProgressionVM.RefreshViewModel`, `AutoSelectItem`, `BattlepassMainScreenVM.OnPurchaseLevelClicked`, `BattlepassPostGameVM` | contrat UI |

---

## Conventions

- `VA = 0x180000000 + RVA`.
- **Prouvé** : lu dans le désassemblage.
- **Contrat** : signature et effets observables.
- `CurrentLevel` est **0-based** ; `RequiredLevel` est **1-based**.

---

## Voir aussi

- [../02_flux_execution.md](../02_flux_execution.md)
- [../04_progression_et_niveaux.md](../04_progression_et_niveaux.md)
- [../05_recompenses_et_claim.md](../05_recompenses_et_claim.md)