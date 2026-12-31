# Deck d'unité — documentation opérationnelle

**But** : documenter la pile complète du **deck d'unité** de Battle Aces (retail `37822`) : modèle de données, persistance, écran d'édition, sélection d'unité, validation, et surtout **le chargement des objets 3D et des scènes** qui alimentent l'aperçu. Chaque fiche doit permettre d'écrire du code, pas seulement de comprendre.

**Périmètre** : build retail `Battle Aces (Beta) - free`, Unity `2022.3.40f1`, HDRP `17.6`, IL2CPP, D3D11 ; exports `ripped_2022_3_40f1` et `ripped_2026_2_0_0` ; bundles Addressables.

**Avertissement explicite** : les travaux antérieurs du dépôt (projet Unity 6, `MenuController`, `ScreenCatalog`, ébauches de deck) sont des **brouillons incomplets**. Ils ne servent pas de preuve. Cette documentation s'appuie uniquement sur :

- le code décompilé `work\DiffableCs\` ;
- les prefabs/scènes/assets de `unity\ripped_2026_2_0_0\ExportedProject\Assets` ;
- les désassemblages natifs `GameAssembly.dll` (adresses dans `serveur\analysis\names_index.tsv`) ;
- les bundles lus par **UnityPy** ;
- le fichier utilisateur réel `gameconfig-localuser.toml`.

---

## 1. Comment lire cette documentation

Chaque fiche est autonome et suit le même plan :

1. **Rôle** — ce que fait le service, ce qu'il ne fait pas.
2. **Contrat** — champs, offsets, signatures, structures.
3. **Flux** — ordre réel des appels (prouvé par désassemblage quand c'est possible).
4. **Valeurs observées** — ids, GUID, couches, tailles, chemins.
5. **Recette** — code C# ou pseudo-code pour reproduire.
6. **Pièges** — ce qui casse, ce qui est faux dans les brouillons.

Niveaux de preuve :

| Niveau | Signification |
|---|---|
| **Prouvé** | lu dans un asset, un prefab, un dump IL/asm ou un fichier réel |
| **Inféré** | déduit d'un ensemble cohérent, sans preuve directe |
| **Reconstruction** | proposition pour le projet Unity 6, non retail |

---

## 2. Index des fiches

| Fiche | Rôle | Question à laquelle elle répond | État |
|---|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | Sources, outils, niveaux de preuve | où est la vérité, et comment la revérifier ? | Complet |
| [01_cartographie_stack.md](01_cartographie_stack.md) | Tous les composants, modules et systèmes | qui participe au deck, et où ? | Complet |
| [02_flux_execution.md](02_flux_execution.md) | Ordre d'initialisation et d'utilisation | dans quel ordre ça s'exécute ? | Complet |
| [03_modele_de_donnees.md](03_modele_de_donnees.md) | `Deck`, `DeckConfiguration`, `UnitType`, `UnitDefinition` | comment est représenté un deck ? | Complet |
| [04_persistance_et_comptes.md](04_persistance_et_comptes.md) | `LocalDeckStorage`, `ClientDeckSelector`, TOML, compte | où et comment le deck est-il sauvegardé ? | Complet |
| [05_selection_et_validation.md](05_selection_et_validation.md) | `DeckUtil`, `ValidateDeckVM`, slots valides | quelles unités vont dans quels slots ? | Complet |
| [06_ui_edit_deck.md](06_ui_edit_deck.md) | `EditDeckVM`, `DeckVM`, prefab, drag & drop | comment fonctionne l'écran d'édition ? | Complet |
| [07_ui_selection_unite.md](07_ui_selection_unite.md) | `SelectDeckUnitVM` et grille | comment choisir/équiper une unité ? | Complet |
| [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md) | `UIUnit3DRenderer`, `3DUnit`, caméra UI, calques | comment afficher une unité 3D dans le deck ? | Complet |
| [09_scene_hangar_et_preview_rt.md](09_scene_hangar_et_preview_rt.md) | Hangar, `UnitPreviewScene`, `UnitPreviewRT` | comment charger la scène de preview et rendre dans une RT ? | Complet |
| [10_chargement_unites_3d.md](10_chargement_unites_3d.md) | `LoadUnitAsset`, pools, `Unit`, matériaux, cosmétiques | comment charger l'asset 3D d'une unité ? | Complet |
| [11_points_entree_et_extensions.md](11_points_entree_et_extensions.md) | Où intervenir | comment modifier ou étendre le deck ? | Complet |
| [12_recettes.md](12_recettes.md) | Recettes complètes | comment refaire tel comportement ? | Complet |
| [13_pieges_et_limites.md](13_pieges_et_limites.md) | Erreurs, pièges, approches abandonnées, limites | qu'est-ce qui ne marche pas ? | Complet |
| [14_verifications.md](14_verifications.md) | Checklist et commandes | comment vérifier une implémentation ? | Complet |
| [15_contraintes.md](15_contraintes.md) | Unity/rendu, données, assets, limites | quelles contraintes respecter ? | Complet |
| [fonctions/README.md](fonctions/README.md) | **Comportement méthode par méthode** (11 fiches) | à quoi sert chaque fonction, comment elle marche, comment la réécrire ? | Complet |

---

## 3. Résumé en une page

```text
Persistance
  gameconfig-localuser.toml  [account]  decks = "<json>"
        │  JsonUtility (LocalDeckStorage)
        ▼
  LocalDeckStorage { SelectedDeck, Decks[] }
        │
        ▼
  ClientDeckSelector (IDeckSelector)  ── DeckChanged ──┐
        │                                              │
        ▼                                              ▼
  Deck { _units[8], _activeAbilities[4], _name }   EditDeckVM / DeckVM
        │                                              │
        │  GlobalConfig.DeckConfiguration (8 flags) ──┤
        │  UnitDefinition._deckSlotFlags ─────────────┤
        ▼                                              ▼
  DeckUtil.Validate / GetValidUnitsForSlot      UnitDeckSlotVM (×8)
        │                                      AbilityDeckSlotVM (×4)
        ▼                                              │
  SelectDeckUnitVM (écran 7)                      3DUnit (layer 5)
        │                                              │ UIUnit3DRenderer
        ▼                                              ▼
  Deck.UpdateUnitSlot / AutoAssignAbilities     AssetMemoryExtension.LoadUnitAsset
        │                                              │
        ▼                                              ▼
  DeckSelector.SetDeck → sauvegarde               UnitPoolManager.UIPresentationTake
                                                       │
                                                       ▼
                                                  Unit (prefab 3D) + Render3DUnitConfig
```

Aperçu plein écran :

```text
UnitPreviewVM.PreviewUnit(unitType)
  → MenuSceneManager.ShowPreview(context, params)
      → Addressables.LoadSceneAsync(HangarScene.SceneAddress, Additive)
          → UnitPreviewScene (objet "Hangar Scene" de RGameMenuScene)
              → AssetMemoryExtension.LoadUnitAsset(...)
                  → Unit3DRenderer.RenderUnit(...)
                      → Render Camera (layer 10) → UnitPreviewRT (1024²)
                          → RawImage "Unit3DPreview" dans l'UI
```

---

## 4. Ce qui est prouvé / ce qui reste ouvert

**Prouvé** :

- format réel du deck dans le TOML (`[account] decks = "<json>"`) et structure JSON (`_name`, `_units`, `_activeAbilities`) ;
- `Deck` : 8 unités + 4 capacités, `GlobalConfig.DeckConfiguration` (8 `DeckSlotFlags`), `UnitDefinition._deckSlotFlags` ;
- `EditDeckScreen` id `3`, `SelectDeckUnitScreen` id `7`, `SelectDeckUnitItem` id `8`, `SelectDeckUnitSlotGrid` id `10`, `LoadSaveDeckPopup` id `6`, `ImportDeckPopup` id `9`, `DeckRotationDialog` id `42`, `DeckRecommendationDialog` id `154` ;
- `EditDeckScreen` contient **8 `3DUnit` sur le layer 5**, à `z = -100`, chacun avec `UIUnit3DRenderer` (script fileID `791151114`) ;
- `UIRender3DUnitConfig` : layer 5, mask 16, label 15, rotations, 3 swaps de matériaux ;
- la caméra UI de `RGameManagers` a `m_CullingMask = 32` (layer 5) : c'est elle qui rend les unités 3D du deck ;
- le Hangar est `RGameMenuScene` (`HangarScene.asset`, `SceneAddress` GUID `d5b7d7b2…`), avec `UnitPreviewScene` sur l'objet `Hangar Scene` ;
- la `Render Camera` du Hangar : culling mask `1024` (layer 10), near 30, far 80, FOV `57,285126`, cible `UnitPreviewRT` ;
- `UnitPreviewRT` : 1024×1024, format `52`, AA 4, linéaire, sans mips ;
- `AssetMemoryExtension.LoadUnitAsset` est le seul chargeur d'asset d'unité (prefab + sous-meshes + matériaux + audio) ;
- `UnitPoolManager.UIPresentationTake(unitType, cosmeticEvents)` fournit l'instance `Unit` ;
- `Unit3DRenderer.RenderUnit` applique `Render3DUnitConfig` (layer, rendering layer mask, label, swaps, hide labels) ;
- le **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck`) et la **formule FOV** de `UnitPreviewScene.CalculateViewParams` (voir plus bas).

**Ouvert / inféré** : **aucun point de documentation**. Les anciennes limites
sont résolues : `_Hologram_Noise` = `scanline_distorted.png` (présent dans le
bundle `c072…`) ; la scène cockpit n'est **pas** dans le catalogue Addressables,
donc le repli `UIMenuCanvas` est le chemin livré (reconstruction documentée
en [09](09_scene_hangar_et_preview_rt.md) §5.9). Il reste des **mesures
externes** (ticket Steam réel), documentées dans
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md) §2–3.

**Résolu depuis la première rédaction** :

- **repli du deck vide** (`ClientDeckSelector.GetSelectedDeck`, `0x183CD0190`) : décodé par IL, sans inférence (`PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis sauvegarde) ;
- **formule FOV** de `UnitPreviewScene.CalculateViewParams` (`0x183B73E30`) : `fov = 2·asin(\|bounds.extents\| / \|camera.position − lookAt\|)·(180/π)`, puis `camera.fieldOfView = _3dUIFOVOffset + fov + InGamePreviewFOVOffset(unite) + InGamePreviewFOVOffset(cosmétique)` ;
- **layout réel des 8 slots** : `_deck` de `GlobalConfigDefinition.asset` (identique 2022/2026) = 2 Core, Foundry, Starforge, AdvancedFoundry, AdvancedStarforge, 2 wildcards ;
- **format hexadécimal** (`ToHexString`/`LoadFromHexString`) : `u0-u1_..._a0-a1`, hex majuscule sans padding, `-` et `_`, slots de fin coupés ;
- **`RenderContextId`** : c'est `context.GetInstanceID()` (clé d'identité du demandeur), pas un index de scène ;
- **assignation de `UnitPreviewRT`** : sérialisée dans la scène et les prefabs, aucune assignation runtime ;
- **comportement par méthode** : 11 fiches dans [`fonctions/`](fonctions/README.md), chacune avec algorithme prouvé + code propre.

---

## 5. Conventions

- `id` : `IntegerElement._id` (unités, slots, flags).
- `DeckSlotFlags` : voir [03](03_modele_de_donnees.md), valeurs `1..256`.
- `layer 5` : unités 3D rendues **dans l'UI** (`UIRender3DUnitConfig.Layer`).
- `layer 10` : unités 3D rendues par la **caméra du Hangar** (`PreviewRender3DUnitConfig.Layer`).
- `layer 8` : objet racine `Hangar Scene`.
- `fileID` de script : identifiant stable entre exports.
- GUID : toujours préciser **export** (AssetRipper) ou **catalogue** (Addressables).

---

## 6. Fiches existantes à ne pas dupliquer

| Sujet déjà traité | Fiche |
|---|---|
| Structure Bindy des 8 slots et 4 capacités de `EditDeckScreen` | [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §3 |
| Canvas, `CanvasType`, ordre de tri | [`../ui_menus/services/12_canvas_et_rendu.md`](../ui_menus/services/12_canvas_et_rendu.md) |
| Addressables, buckets, `AssetMemoryManager` | [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md) |
| `UILifecycleOwner`, `UIObject`, `ShowUIObject` | [`../ui_menus/services/07_uilifecycleowner_et_viewmodels.md`](../ui_menus/services/07_uilifecycleowner_et_viewmodels.md) |
| Pools d'UI | [`../ui_menus/services/06_uipoolmanager_et_pools.md`](../ui_menus/services/06_uipoolmanager_et_pools.md) |
| Shaders et rendu | [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md) |
| Unités et données (vue générale) | [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md) |

Cette documentation **complète** ces fiches ; elle ne les remplace pas. Le
**comportement par méthode** est dans [`fonctions/README.md`](fonctions/README.md).

---

## 7. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire le modèle et la sauvegarde | 03 → 04 → 05 → `fonctions/01` → `fonctions/03` → `fonctions/04` |
| Refaire l'écran de deck | 06 → 07 → 11 → `fonctions/09` → `fonctions/10` |
| Refaire l'aperçu 3D dans le deck | 08 → 10 → 13 → `fonctions/06` → `fonctions/07` |
| Refaire l'aperçu plein écran / Hangar | 09 → 10 → 12 → `fonctions/08` |
| Comprendre une fonction précise | `fonctions/README.md` (index méthode → fiche) |
| Diagnostiquer un écran vide ou une unité invisible | 13 → 14 |