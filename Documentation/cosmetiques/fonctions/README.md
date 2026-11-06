# Cosmétiques — comportement par méthode

**Rôle** : pour chaque fonction cosmétique, répondre à **à quoi elle sert**,
**comment elle fonctionne** (prouvé par désassemblage/IL) et **comment la
remplacer par du code propre**.

Chaque entrée : **signature**, **rôle**, **algorithme** (VA), **code propre**,
**pièges**.

Niveaux de preuve : **Prouvé** (asm/IL), **Contrat** (signature + effets
observables), **Reconstruction** (code propre).

---

## Index

| Fiche | Service | Méthodes |
|---|---|---|
| [01_modele_cosmetic.md](01_modele_cosmetic.md) | modèle | `Cosmetics`, `CosmeticDefinition`, métadonnées, tables |
| [02_persistance_loadout.md](02_persistance_loadout.md) | persistance | `EquipCosmeticAsset`, `TryGet…`, `TryReset…`, `LoadFromProto`, `ToProto`, `LoadProfileData`, `SaveCosmetic` |
| [03_ui_select_cosmetic.md](03_ui_select_cosmetic.md) | UI sélection | `SelectCosmeticVM`, `CosmeticsSlotItemVM`, `SelectCosmeticItemVM`, `CosmeticItemVM` |
| [04_apercu_cosmetic.md](04_apercu_cosmetic.md) | aperçu | `CosmeticItemPreviewVM`, `SelectArmyColorPreviewUnitVM`, `SelectUnitCosmeticPreviewVM`, `CosmeticVideoPreviewVM`, `EmoteDisplayVM` |
| [05_couleurs_d_armee.md](05_couleurs_d_armee.md) | couleurs | `ArmyColorsManager`, `MapArmyColors`, `LightArmyColorComponent` |
| [06_emotes_sprays.md](06_emotes_sprays.md) | in-game | `EmoteSystem`, `SpraySystem`, `SprayGroundCaster`, `SprayFadeController`, `UICosmeticAbilities` |
| [07_collection_et_entrees.md](07_collection_et_entrees.md) | entrées | `CosmeticsSlotItemModel/VM`, collection, rewards |
| [08_assets_et_entitlements.md](08_assets_et_entitlements.md) | assets | `CosmeticItemVM` asset load, `SteamInventory`, BI, `CosmeticAssetExtensions` |

---

## Règle anti-régression

1. 12 labels, 17 slots, **12 persistés**.
2. `CosmeticSlot` / `CosmeticSlotLabel` = tables (`IntKey`), pas des enums.
3. Loadout = **profil serveur**, jamais le TOML.
4. `EquipCosmeticAsset` → `CosmeticChangedEvent` → `SaveCosmetic`.
5. Aperçu 3D = **Hangar** → `UnitPreviewRT` (1024).
6. Vidéo = `VideoPlayer` → `CosmeticPreviewRenderTexture` (1440).
7. `SteamInventory.IsOwned` avant d'équiper.
8. Slots 13–17 hors loadout.

Voir `../12_pieges_et_limites.md`.