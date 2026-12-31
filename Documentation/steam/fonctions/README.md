# Fonctions Steam — index

**Rôle** : comportement **par méthode** des fonctions centrales de
`SteamInventory`, avec signature, algorithme prouvé, appelants et pièges.

| Fiche | Méthodes | VA |
|---|---|---|
| [01_init_et_callbacks.md](01_init_et_callbacks.md) | `Init`, `Reset`, `RunCallbacks`, `OnSteamServersConnected/Disconnected`, `OnSteamDefinitionsUpdated` | `0x183E7E6F0`, `0x183E7F470`, `0x183E7FCA0`, `0x183E82780`, `0x183E828F0`, `0x183E812B0` |
| [02_inventaire.md](02_inventaire.md) | `OnSteamInventoryUpdated`, `UpdateInventoryFromSteam`, `IsOwned`, `TryGetEntitlementConfig`, `ForceRefresh` | `0x183E80F10`, `0x183E85C60`, `0x183E86920`, `0x183E865C0`, `0x183E89F80` |
| [03_generators.md](03_generators.md) | `RunSteamGenerator`, `FinalizeGeneratorContext` | `0x183E8A060`, `0x183E8A790` |
| [04_craft_et_doublons.md](04_craft_et_doublons.md) | `CraftItems`, `ConvertDuplicatesToCurrency`, `FinalizeConvertDuplicates`, `SplitStacksIfNecessary` | `0x183E84D10`, `0x183E88B00`, `0x183E89B70`, `0x183E89D30` |
| [05_achat_et_microtxn.md](05_achat_et_microtxn.md) | `StartPurchase`, `PostPurchaseTaskAsync`, `OnSteamMicroTxnAuthorizationResponse` | `0x183E85710`, `0x183E86330`, `0x183E82560` |

---

## Conventions

- `VA = 0x180000000 + RVA`.
- **Prouvé** : lu dans le désassemblage.
- Les constantes sont celles de `SteamInventory`.

---

## Voir aussi

- [../02_initialisation_et_callbacks.md](../02_initialisation_et_callbacks.md)
- [../04_inventaire_et_entitlements.md](../04_inventaire_et_entitlements.md)
- [../13_recettes.md](../13_recettes.md)