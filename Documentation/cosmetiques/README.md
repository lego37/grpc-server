# Cosmétiques — documentation opérationnelle

**But** : documenter la pile complète des **cosmétiques** de Battle Aces (retail
`37822`) : données (slots, labels, items, définitions, métadonnées), persistance
(loadout 12 slots via le profil), écran de sélection, aperçus (2D, 3D, vidéo),
couleurs d'armée, emotes/sprays en jeu, et **tout ce qui est chargé** (assets,
RenderTextures, scènes).

**Périmètre** : Unity `2022.3.40f1`, HDRP `17.6`, IL2CPP, D3D11 ; exports
`ripped_2022_3_40f1` et `ripped_2026_2_0_0` ; bundles Addressables.

**Avertissement** : les ébauches du dépôt (projet Unity 6, `MenuController`,
`ScreenCatalog`) sont **incomplètes** et ne servent pas de preuve. Cette
documentation s'appuie uniquement sur :

- `work\DiffableCs\` (code décompilé) ;
- `unity\ripped_2026_2_0_0\ExportedProject\Assets` (assets, prefabs, scènes) ;
- désassemblage natif (`GameAssembly.dll`, `names_index.tsv`) ;
- bundles Addressables (UnityPy) ;
- le profil réel (`gameconfig-localuser.toml`) et le proto `CommonPb`.

---

## 1. Comment lire cette documentation

Chaque fiche suit le même plan :

1. **Rôle** — ce que fait le service, ce qu'il ne fait pas.
2. **Contrat** — champs, offsets, signatures, structures.
3. **Flux** — ordre réel des appels (VA quand c'est prouvé).
4. **Valeurs observées** — ids, GUID, tailles, chemins.
5. **Recette** — code C# ou pseudo-code pour reproduire.
6. **Pièges** — ce qui casse.

Niveaux de preuve :

| Niveau | Signification |
|---|---|
| **Prouvé** | lu dans un asset, un dump IL/asm ou un fichier réel |
| **Contrat** | signature et effets observables prouvés ; détail interne reconstruit |
| **Reconstruction** | proposition de code propre, non retail |

---

## 2. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, preuves | Complet |
| [01_cartographie_stack.md](01_cartographie_stack.md) | tous les composants/modules | Complet |
| [02_flux_execution.md](02_flux_execution.md) | ordre d'init et d'usage (C0–C10) | Complet |
| [03_modele_de_donnees.md](03_modele_de_donnees.md) | slots, labels, items, définitions, métadonnées | Complet |
| [04_persistance_et_compte.md](04_persistance_et_compte.md) | `CosmeticLoadout` 12 slots, compte, Steam | Complet |
| [05_ui_selection_cosmetic.md](05_ui_selection_cosmetic.md) | `SelectCosmeticScreen`, catégories, cartes, filtres | Complet |
| [06_apercu_et_rendu.md](06_apercu_et_rendu.md) | aperçus 2D/3D/vidéo, RT, scènes | Complet |
| [07_couleurs_d_armee.md](07_couleurs_d_armee.md) | `ArmyColorsManager`, perspectives, application | Complet |
| [08_emotes_et_sprays.md](08_emotes_et_sprays.md) | emotes/sprays en jeu | Complet |
| [09_collection_et_entrees.md](09_collection_et_entrees.md) | collection, rewards, battlepass, FTUE | Complet |
| [10_points_entree_et_extensions.md](10_points_entree_et_extensions.md) | où intervenir | Complet |
| [11_recettes.md](11_recettes.md) | recettes complètes | Complet |
| [12_pieges_et_limites.md](12_pieges_et_limites.md) | erreurs, pièges, limites | Complet |
| [13_verifications.md](13_verifications.md) | commandes de vérification | Complet |
| [14_contraintes.md](14_contraintes.md) | Unity/rendu, données, assets, limites | Complet |
| [fonctions/README.md](fonctions/README.md) | comportement par méthode (8 fiches) | Complet |

---

## 3. Résumé en une page

```text
Données
  CosmeticSlotLabelTable  12 labels (ArmyColor, ProfileAvatar, ProfileBanner,
                          Spray, Emote, GameAnnouncer, CoreSkin, ExpansionSkin,
                          WorkerSkin, FatalitySkin, Sticker, MenuAnnouncer)
  CosmeticSlotTable       17 slots (1..12 persistés, 13..17 hors loadout)
  CosmeticItemTable       107 items ; chaque item -> CosmeticDefinition (GUID)
  CosmeticDefinition      Label, Faction, Rarity, EntitlementKey, Metadata[]
      Metadata = AssetReference / Sprite / Animation / Video / Material /
                 ArmyColors / EventCollection / PortraitEmotions / Emote / Announcer

Persistance (serveur)
  ProfileData.CosmeticLoadout (field 18)
     12 champs : Fatality, ArmyColor, HqSkin, ExpansionSkin, WorkerSkin,
                 Portrait, Banner, Emote1..4, Spray
         │  CosmeticsUtils.LoadFromProto / ToProto
         ▼
  Cosmetics { List<SavedCosmetic>, Changed }
         │  EquipCosmeticAsset(slot, item)
         ▼
  FrontServerIntegration.SaveCosmetic(event)
     → SaveCosmeticLoadoutRequest (AccountService, champ 27)
     → BI ClientCosmeticsModified

UI
  CollectionScreen / CosmeticsSlotItemVM
     → SelectCosmeticScreen (id 12, SelectCosmeticVM)
         → SelectCosmeticPagerVM (4 conteneurs : generic/banner/avatar/emote)
         → SelectCosmeticItemVM → CosmeticItemVM
         → CosmeticItemPreviewVM
              ├─ armée / skin : MenuSceneManager.ShowPreview (Hangar) → UnitPreviewRT
              ├─ portrait / bannière / spray : matériau + sprite
              ├─ emote : EmoteDisplayVM
              └─ vidéo : VideoPlayer → CosmeticPreviewRenderTexture

En jeu
  EmoteSystem.TriggerEmote / SpraySystem.OnSpray
  UICosmeticAbilities / UIPerformEmoteButton / UIEmoteDisplay
  ArmyColorsManager → MapArmyColors / lumières / VFX
```

---

## 4. Ce qui est prouvé

- 12 labels, 17 slots, **12 slots persistés** (ids 1–12) et **107 items** ;
- le mapping id de slot → label → item par défaut (`CosmeticSlotTable.asset`) ;
- les 12 clés de slots de `ClientGlobalConfigDefinition` (ids 1–12) ;
- le proto `CosmeticLoadout` : 12 champs (`Cosmetic.id`) ;
- `AccountService.LoadProfileData` charge le loadout, répare les cosmétiques
  invalides, resauvegarde, et abonne `Changed` à `FrontServer.SaveCosmetic` ;
- `Cosmetics.EquipCosmeticAsset` remplace l'entrée et lève
  `CosmeticChangedEvent(slot, précédent, nouveau)` ;
- l'écran `SelectCosmeticScreen` (id 12) et ses 4 conteneurs (prefabs 30/28/86/116) ;
- le transformeur `Category -> ItemContainersIndex` (7→1, 6→2, 9–12→3, défaut 0) ;
- `CosmeticItemPreview` : `Cosmetic3DPreview` → `UnitPreviewRT` (1024),
  `VideoPreview` → `CosmeticPreviewRenderTexture` (1440), `VideoPlayer` en mode
  RenderTexture ;
- l'aperçu 3D passe par le **Hangar** (`RGameMenuScene`) et `MenuSceneManager`;
- `ArmyColorsManager` applique `CosmeticArmyColors` aux `MapArmyColors`,
  lumières et VFX ;
- les systèmes in-game `EmoteSystem` / `SpraySystem` et leur UI.

---

## 5. Conventions

- `id` : `IntegerElement._id` (slots, labels, items).
- `CosmeticSlot` : **classe/table**, pas un enum ; `IntKey<CosmeticSlot>`.
- `CosmeticSlotLabel` : classe/table ; `Name` en clair (`ArmyColor`, …).
- `layer 10` : couche de la caméra du Hangar (`PreviewRender3DUnitConfig`).
- `UnitPreviewRT` : 1024², format 52, AA 4, linéaire.
- `CosmeticPreviewRenderTexture` : 1440², format 8, AA 1.
- GUID : préciser **export** (AssetRipper) ou **catalogue** (Addressables).

---

## 6. Fiches existantes à ne pas dupliquer

| Sujet déjà traité | Fiche |
|---|---|
| Couleurs d'armée dans le deck | [`../deck_unite/08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md) |
| Hangar, `UnitPreviewScene`, `UnitPreviewRT` | [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) |
| `LoadUnitAsset`, pools, `Unit` | [`../deck_unite/10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md) |
| Bindy `EditDeckScreen` / battlepass | [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) |
| RenderTextures (UnityPy) | [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §6 |
| Shaders `SG_UI_Portrait` | [`../ui_menus/shaders/04_sg_ui_portrait.md`](../ui_menus/shaders/04_sg_ui_portrait.md) |
| Addressables / `AssetMemoryManager` | [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md) |
| Entitlements / Steam | [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md) |

Cette documentation **complète** ces fiches ; elle ne les remplace pas.

---

## 7. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire le modèle et la sauvegarde | 03 → 04 → `fonctions/01` → `fonctions/02` |
| Refaire l'écran de sélection | 05 → `fonctions/03` |
| Refaire les aperçus (3D, vidéo, 2D) | 06 → `fonctions/04` |
| Refaire les couleurs d'armée | 07 → `fonctions/05` |
| Refaire emotes/sprays | 08 → `fonctions/06` |
| Brancher collection / rewards | 09 → `fonctions/07` |
| Diagnostiquer un cosmétique invisible/vide | 12 → 13 |