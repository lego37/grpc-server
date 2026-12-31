# Deck d'unité — comportement par méthode

**Rôle** : pour chaque fonction du deck, répondre à trois questions :
**à quoi elle sert**, **comment elle fonctionne** (prouvé par désassemblage ou IL),
et **comment la remplacer par du code propre**. C'est la couche « comportement »
qui complète les fiches de structure (`../01`…`../13`) et permet d'écrire du code
sans deviner.

**Convention** : chaque entrée suit le même plan :

1. **Signature** exacte (`DiffableCs` + `names_index.tsv`).
2. **Rôle** — ce que fait la méthode, ce qu'elle ne fait pas.
3. **Algorithme** — étapes réelles (adresse VA et preuve).
4. **Code propre** — réimplémentation C# indépendante du retail.
5. **Pièges**.

**Niveau de preuve** :

| Niveau | Sens |
|---|---|
| **Prouvé** | lu dans le désassemblage natif (`il2cpp_disasm.py`) ou l'IL (`asm_tool`) |
| **Contrat** | signature et effets observables prouvés ; le détail interne est reconstruit |
| **Reconstruction** | proposition de code propre, non retail |

Les VA sont `0x180000000 + RVA`. Toutes les fiches ci-dessous ont été vérifiées
sur le build `37822` (mêmes hashes `default` / `Battle Aces (Beta) - free`).

---

## Index des fiches

| Fiche | Service | Méthodes couvertes |
|---|---|---|
| [01_modele_deck.md](01_modele_deck.md) | modèle `Deck` | slots, `Update*`, `Reset*`, `SwapAbilities`, `CopyFromDeck`, doublons |
| [02_abilities_et_validation.md](02_abilities_et_validation.md) | capacités + validation | `GetSelectableAbilities`, `AutoAssignAbilities`, `IsValidSlot`, `GetValidUnitsForSlot`, `CompactDeck`, `TryEquipUnit`, `DeckUtil` |
| [03_serialisation_et_hex.md](03_serialisation_et_hex.md) | sérialisation | `ToProto*`, `FromProto`, `CreateFromSimDeck`, **`ToHexString` / `LoadFromHexString`** |
| [04_persistance_et_compte.md](04_persistance_et_compte.md) | persistance | `LocalDeckStorage`, `ClientDeckSelector`, `AccountService` |
| [05_chargement_assets.md](05_chargement_assets.md) | Addressables | `AssetMemoryExtension.*`, buckets, matériaux, audio |
| [06_pools_et_unite.md](06_pools_et_unite.md) | pools + `Unit` | `UnitPoolManager`, `UnitPool`, `ManagedLifecyclePool`, `Unit.Initialize/…` |
| [07_rendu_3d_ui.md](07_rendu_3d_ui.md) | rendu 3D UI | `UIUnit3DRenderer`, `Unit3DRenderer`, `Render3DUnitConfig` |
| [08_scene_preview.md](08_scene_preview.md) | Hangar + RT | `MenuSceneManager`, `UnitPreviewScene`, `UnitPreviewVM`, `RenderContextId`, RT |
| [09_ui_deck.md](09_ui_deck.md) | écran de deck | `EditDeckVM`, `DeckVM`, `UnitDeckSlotVM`, `AbilityDeckSlotVM` |
| [10_ui_selection.md](10_ui_selection.md) | sélection d'unité | `SelectDeckUnitVM`, `SelectDeckUnitItemVM`, `SelectDeckUnitSlotGridVM` |
| [11_ui_gestion.md](11_ui_gestion.md) | gestion de decks | `LoadSaveDeckVM`, `ImportDeckVM`, `DeckRotationVM`, `DeckRecommendationVM` |

---

## Comment utiliser ces fiches

- Pour **reproduire** un comportement : lire la fiche du service, copier le
  « code propre », puis vérifier avec `../14_verifications.md`.
- Pour **diagnostiquer** : partir de `../02_flux_execution.md`, puis descendre
  dans la fiche du service concerné.
- Pour **étendre** : `../11_points_entree_et_extensions.md` indique le point
  d'entrée ; la fiche de fonction donne le contrat exact à respecter.

> Dans les exemples, `_staticData` désigne `IStaticGameDataProvider`
> (`_staticGameDataProvider` dans le retail), `_clientConfig` désigne
> `ClientGlobalConfigDefinition`, et `data` désigne `StaticGameData`. Les
> champs exacts et leurs offsets sont dans `../01`…`../10` et dans les fiches
> de structure.

---

## Règle anti-régression

Toute méthode documentée ici doit garder :

1. **8 unités + 4 capacités** (`DeckConfiguration.DeckSize` / `ActiveAbilitiesSize`).
2. `_id: 0` = absence, jamais une unité.
3. `SelectedDeck` **jamais remplacé** (`CopyFromDeck` uniquement).
4. `LoadUnitAsset` **avant** `UIPresentationTake`.
5. `3DUnit` layer 5 / `z = -100` / caméra UI mask 32.
6. Hangar : `Render Camera` layer 10 → `UnitPreviewRT`.

Voir `../13_pieges_et_limites.md` pour la liste complète.