# 08 — Acquisition de cosmétiques via Warpath

**Rôle** : documenter **comment un joueur obtient de nouveaux cosmétiques** via
le Warpath et les systèmes adjacents (coffres de saison, boutique, craft,
doublons), avec le chemin exact entitlement → cosmétique → loadout.

Preuves : `Reward`/`RewardItemEntitlement`, `EntitlementConfig`,
`CosmeticDefinition.EntitlementKey`, `SeasonRuntime.SeasonItemsIntKey`,
`SteamInventory.RunSteamGenerator` `0x183E8A060`,
`SteamInventory.CraftItems` `0x183E84D10`,
`CosmeticsUtils.LoadFromProto`, `Cosmetics.EquipCosmeticAsset`, et
[`../cosmetiques/`](../cosmetiques/README.md).

---

## 1. Les quatre sources de cosmétiques

| Source | Mécanisme | Fiche |
|---|---|---|
| Palier Warpath (gratuit/premium) | `Reward.RewardType = Entitlement` | ce document §2 |
| Coffre de saison (`generator`) | `SteamInventory.RunSteamGenerator` | §3 |
| Boutique (bundle) | `BundleDefinition` ou `StartPurchase`/`CraftItems` | §4 |
| Craft (doublons) | `SteamInventory.CraftItems` | §5 |

Toutes produisent un **`Entitlement`** ; le cosmétique est relié à cet
entitlement par `CosmeticDefinition.EntitlementKey`.

---

## 2. Palier Warpath

### 2.1 Chaîne de données

```text
ProgressionRewardItemDefinition
  └─ Reward
       ├─ RewardType = Entitlement (0)
       └─ RewardItemEntitlement[] { IntKey<Entitlement> Id }
             └─ Entitlement
                  └─ EntitlementConfig
                       ├─ EntitlementItemType = Cosmetic (1)
                       ├─ CosmeticKey : IntKey<CosmeticItem>
                       └─ Rarity
                            └─ CosmeticItem
                                 └─ CosmeticDefinition
                                      └─ EntitlementKey (retour)
```

Quand le joueur atteint le palier, le serveur envoie
`ProgressionItemState.state = Granted` avec `grantedReward`. Le runtime client
expose `ProgressionRewardItemRuntime.Reward` ; l'UI affiche le cosmétique via
`CosmeticItemPreviewVM` (aperçu 3D/vidéo/2D).

### 2.2 Premium

Un palier premium a `RequiresSubscription = true` (voir
[05](05_recompenses_et_claim.md)). Le cosmétique n'est **pas** accordé tant que
`IsSubscribed()` est faux ; il reste visible mais verrouillé.

### 2.3 Cas « unité »

Si `EntitlementConfig.EntitlementItemType = Unit (2)`, l'entitlement débloque
une **unité** (`EntityKey : IntKey<UnitType>`), pas un cosmétique.
`AccountService.IsUnitUnlocked` lit alors les feature flags / entitlements.

---

## 3. Coffre de saison (`generator`)

### 3.1 Données

```text
EntitlementConfig
  ├─ EntitlementType = Generator (2)
  └─ RuntimeGeneratorStats
       └─ GeneratorDefinition
            └─ GeneratorItemDescriptor[] { EntitlementKey, Weight }
```

`SeasonRuntime` met en cache les items de la saison :

```text
SeasonItemsIntKey          : HashSet<IntKey<Entitlement>>
_legendarySeasonItemsIntKey: HashSet<IntKey<Entitlement>>
```

`IsSeasonItem(key)` teste l'appartenance ; `OwnedSeasonItemCount()` et
`SeasonItemCount()` alimentent la progression de collection.

### 3.2 Ouverture

```text
UI (ShopLootBoxVM / UIShopOpenLootBoxVM)
  -> SteamInventory.RunSteamGenerator(context)       // 0x183E8A060
       -> InventoryDef.GenerateItemAsync(n)
       -> PostGeneratorTaskAsync
       -> OnSteamInventoryUpdated
       -> FinalizeGeneratorContext
            -> ContinuationResults (coffres imbriqués)
            -> SteamInventoryUpdatedSignal
```

Le résultat est un ensemble d'items Steam ; les entitlements cosmétiques
correspondants apparaissent dans l'inventaire. Voir
[`../steam/05_generators_et_lootbox.md`](../steam/05_generators_et_lootbox.md).

### 3.3 Probabilités

`SeasonRuntime.GetCachedCategorizedChestProbabilityItems(chest)` retourne les
`ProbabilityItemModel` catégorisés par `CosmeticSlotLabel` (le panneau
« probabilités » de la boutique). `MockSeasonChestData` fournit des données de
test quand le serveur n'en envoie pas.

---

## 4. Boutique (bundle)

### 4.1 Bundle

```text
EntitlementConfig
  ├─ EntitlementType = Bundle (1)
  └─ RuntimeBundle
       └─ BundleDefinition
            └─ BundleItemDescriptor[] { EntitlementKey, Quantity }
```

Acheter un bundle accorde **tous** ses items (unités, cosmétiques, monnaie).

### 4.2 Achat

Deux primitives (voir [06](06_premium_et_achat_de_niveaux.md) §5) :

- `SteamInventory.StartPurchase` (argent réel / overlay) ;
- `SteamInventory.CraftItems` (consommation de monnaie Steam).

Les offres de la boutique utilisent `ShopPurchaseItemVM.FinalizePurchaseWithSteam`
→ `CraftItems` pour la monnaie du jeu, et `StartPurchase` pour les bundles
payants.

---

## 5. Craft et doublons

`SteamInventory.ConvertDuplicatesToCurrency` convertit automatiquement les
cosmétiques en double en monnaie de rareté (voir
[`../steam/06_craft_et_doublons.md`](../steam/06_craft_et_doublons.md)).
`CraftItems` permet ensuite de fabriquer un cosmétique ciblé à partir de cette
monnaie.

```text
OnSteamInventoryUpdated
  -> ConvertDuplicatesToCurrency(items)
       -> SplitStacksIfNecessary
       -> échange par rareté (RarityExchangeItemDefId)
       -> FinalizeConvertDuplicates
```

La rareté vient de `EntitlementConfig.Rarity` (ou `CosmeticDefinition.ExplicitRarity`).

---

## 6. De l'entitlement au loadout

```text
Entitlement (Steam)
  -> CosmeticDefinition.EntitlementKey
  -> CosmeticItem (table, 107 items)
  -> CosmeticSlot (17 slots, 1..12 persistés)
  -> Cosmetics.EquipCosmeticAsset(slot, item)
  -> CosmeticChangedEvent(slot, ancien, nouveau)
  -> FrontServerIntegration.SaveCosmetic
  -> SaveCosmeticLoadoutRequest (champ 27)
  -> ProfileData.CosmeticLoadout (champ 18, 12 champs)
```

Le loadout est documenté en détail dans
[`../cosmetiques/04_persistance_et_compte.md`](../cosmetiques/04_persistance_et_compte.md)
et [`../cosmetiques/03_modele_de_donnees.md`](../cosmetiques/03_modele_de_donnees.md).

### 6.1 Les 12 slots persistés

| # | Slot |
|---:|---|
| 1 | `Fatality` |
| 2 | `ArmyColor` |
| 3 | `HqSkin` |
| 4 | `ExpansionSkin` |
| 5 | `WorkerSkin` |
| 6 | `Portrait` |
| 7 | `Banner` |
| 8 | `Emote1` |
| 9 | `Emote2` |
| 10 | `Emote3` |
| 11 | `Emote4` |
| 12 | `Spray` |

---

## 7. Recette « obtenir un cosmétique via Warpath »

### 7.1 Serveur

```python
# 1. le joueur atteint un palier
state = progression_item_state(id=reward_item.id, state="GRANTED",
                               granted_reward=reward, unix_time_seconds=now)

# 2. le cosmétique est un entitlement
for item in reward.items:
    entitlement = item.id
    profile.inventory.add(entitlement, 1)

# 3. renvoyer l'état dans ReconcileProgressionResponse / EndOfGameResponse
response.new_rewards.append(GrantedNewReward(
    progression_reward=EndOfGameProgressionReward(
        key=progression_key, reward_state=state)))
```

### 7.2 Client

```csharp
// Le runtime applique l'état et signale la nouveauté
item.UpdateState(state);        // _justAcquired = true si Granted
// Le cosmétique est désormais possédé
bool owned = SteamInventory.IsOwned(entitlementKey);
// Le joueur peut l'équiper
cosmetics.EquipCosmeticAsset(slot, cosmeticItem);
```

### 7.3 Vérification

| Vérification | Attendu |
|---|---|
| `SteamInventory.IsOwned(entitlement)` | `true` |
| `ProgressionRewardItemRuntime.State` | `Granted` |
| `CosmeticItemPreviewVM` | affiche le cosmétique |
| `Cosmetics.SavedCosmetics[slot]` | le nouveau cosmétique |
| `ProfileData.CosmeticLoadout` | slot mis à jour après sauvegarde |

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| l'entitlement **est** le cosmétique | non : `CosmeticDefinition.EntitlementKey` fait le lien |
| un palier = un cosmétique | un `Reward` peut contenir plusieurs entitlements |
| premium accordé localement | il faut `IsSubscribed()` (Steam) |
| coffre = cosmétique direct | un coffre peut rendre un autre coffre (`ContinuationResults`) |
| doublons perdus | conversion en monnaie de rareté |
| loadout local | persisté via le profil serveur (12 slots) |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E8A060 0x183E84D10 0x183E88B00
Select-String -Path names_index.tsv -Pattern 'CosmeticsUtils|EquipCosmeticAsset'
```

Voir aussi : [`../cosmetiques/09_collection_et_entrees.md`](../cosmetiques/09_collection_et_entrees.md),
[`../cosmetiques/11_recettes.md`](../cosmetiques/11_recettes.md),
[09_recettes.md](09_recettes.md).