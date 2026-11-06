# 01 — Cartographie de la stack

**Rôle** : lister **tous** les composants, modules et systèmes qui participent au deck d'unité, avec leur rôle, leur assembly et leur point de contact. C'est la carte à consulter quand on cherche « qui fait quoi ».

**Assembly** : presque tout est dans `RGame.dll` (namespace `Uncapped` / `Uncapped.UI`), sauf Addressables (`Unity.Addressables`), Doozy/Bindy, TextMeshPro, HDRP et les messages générés (`RGame.Generated`).

---

## 1. Couches

```text
Données de jeu        UnitTable / UnitType / UnitDefinition / EntityConfig / GlobalConfig
Modèle de deck        Deck / DeckConfiguration / DeckSlotFlags / DeckUtil / SimDeck
Persistance           LocalDeckStorage / VariableRegister / TOML / AccountService
Sélection             IDeckSelector / ClientDeckSelector / DeckUtil
UI édition            EditDeckScreen / EditDeckVM / DeckVM / UnitDeckSlotVM / AbilityDeckSlotVM
UI sélection          SelectDeckUnitScreen / SelectDeckUnitVM / grille / item
UI gestion            LoadSaveDeckPopup / ImportDeckPopup / DeckRotationDialog / DeckRecommendationDialog
3D dans l'UI          UIUnit3DRenderer / Unit3DRenderer / Render3DUnitConfig / caméra UI
Scène d'aperçu        MenuSceneManager / HangarScene / RGameMenuScene / UnitPreviewScene / UnitPreviewRT
Asset 3D d'unité      AssetMemoryExtension / UnitPoolManager / Unit / matériaux / cosmétiques
HUD en partie         UIPlayerDeck / UIPlayerDeckUnit / DeckPanelContainer
```

---

## 2. Données de jeu

| Élément | Type / fichier | Rôle | Preuve |
|---|---|---|---|
| `UnitTable` | `IntTable<UnitType, UnitTable>` | table des unités | S1 |
| `UnitType` | `IntegerElement<UnitType, UnitTable>` ; `_name`, `_unitDefinition`, `EntitlementKey` | entrée de table, clé `IntKey<UnitType>` | S1 |
| `UnitDefinition` | `ScriptableObject` ; `PrefabAsset`, `_deckSlotFlags`, `Render3DUIPosition/Scale`, `PreviewFOVOffset`, cosmétiques, abilities | fiche complète d'une unité | S1 + S2 |
| `EntityConfig` | `Uncapped` ; `UnitType`, `Attributes`, `Abilities`, `UnitPlacementRules`, `IsHQ` | config **simulation** (pas le visuel) | S1 |
| `ActiveAbilityGroupTable` / `ActiveAbilityGroup` | table + élément | capacités actives du deck | S1 |
| `AbilityTable` / `Ability` | table + élément | définitions d'abilities | S1 |
| `CosmeticItemTable` / `CosmeticItem` | table + élément | couleurs d'armée, skins | S1 |
| `GlobalConfigDefinition` | `ScriptableObject` ; `_deckConfiguration`, `UnitSlotClientConfig`, `UnitCounterClientConfig` | configuration globale du deck | S1 + S2 |
| `ClientGlobalConfigDefinition` | `ScriptableObject` ; `PremadeDecks`, `RecommendedDecks`, `UIRender3DUnitConfig`, `UnitSlotClientConfig` | configuration client | S1 + S2 |

**Point d'entrée** : `StaticTables.GetElement<UnitType>(key)` puis `unitType.UnitDefinition`. Voir [03](03_modele_de_donnees.md).

---

## 3. Modèle de deck

| Élément | Type / fichier | Rôle |
|---|---|---|
| `Deck` | `Uncapped.Deck` ; `_name`, `_units[8]`, `_activeAbilities[4]`, `Changed` | modèle sérialisé du deck |
| `DeckConfiguration` | `_deck[8] : DeckSlotFlags[]` | flags acceptés par chaque slot |
| `DeckSlotFlags` | `[Flags]` : `Core=1`, `AdvancedCore=2`, `Foundry=4`, `AdvancedFoundry=8`, `Starforge=16`, `AdvancedStarforge=32`, `Wild=64`, `WildAnyFoundry=128`, `WildAnyStarforge=256` | type de slot |
| `DeckUtil` | statique : `IsValid`, `ValidateAndFixDeck`, `GetValidUnitsForSlot`, `GetNumActiveAbilities`, `GenerateHashFromDeckUnits` | règles métier |
| `SimDeck` | `Uncapped.SimDeck` | représentation simulation |
| `DeckEntitlements` | `EntitlementKey`, `CosmeticItemKeys[]` | droits attachés au deck |

Voir [03](03_modele_de_donnees.md) et [05](05_selection_et_validation.md).

---

## 4. Persistance et sélection

| Élément | Type / fichier | Rôle |
|---|---|---|
| `LocalDeckStorage` | `SelectedDeck : Deck`, `Decks : List<Deck>`, `Load()`, `Save()` | stockage local sérialisé |
| `VariableRegister` | singleton ; `_decks : Variable`, `Load()`, `Write(IDType)` | registre de variables persistantes |
| `RGameLocalUserConfigTomlLoader` | `IReaderWriter` ; `GetFileLocation()` | lit/écrit `gameconfig-localuser.toml` |
| `AccountService` | `_deckSelector`, `_localDeckStorage`, `SaveDeckAtIndex`, `SaveDecks`, `SaveSelectedDeck` | synchronisation compte |
| `IDeckSelector` | `SelectedDeck`, `DeckChanged` | interface du deck courant |
| `ClientDeckSelector` | `LocalDeckStorage`, `AccountService`, `StaticGameDataProvider` | implémentation client |
| `LocalAIDeckSelector` | `SelectedDeck` | deck IA local |
| `IDeckStorage` | `Uncapped.Assets.RGame.Scripts.Decks` | **stub** (aucun membre) : ne pas l'utiliser |

Voir [04](04_persistance_et_comptes.md).

---

## 5. UI d'édition

| Élément | Prefab / id | Rôle |
|---|---|---|
| `EditDeckScreen` | id `3`, `EditDeckScreen.prefab` | écran racine, canvas `WorldLeft` (5) |
| `EditDeckVM` | racine | orchestre deck, 3D, drag & drop, navigation |
| `DeckVM` | enfant | possède `UnitDeckSlotVM[8]` et `AbilityDeckSlotVM[4]` |
| `UnitDeckSlotVM` | `UnitDeckSlot.prefab` / 8 instances | état d'un slot d'unité |
| `AbilityDeckSlotVM` | 4 blocs `DeckAbility1..4` | état d'un slot de capacité |
| `UnitVM` | sous-composant | données d'unité (nom, sprite, tags, verrou) |
| `AbilityVM` | sous-composant | icône/nom d'ability |
| `InputActionLocalizationVM` | sous-composant | hotkey localisée |
| `DragAndDropVM` | racine | drag & drop des capacités |
| `DraggableVM` / `DropTargetVM` | sous-composants | source/cible de drag |
| `ValidateDeckVM` | `1vAIButton` | validité du deck |
| `GameActivityVM` | `1vAIButton` | file/partie/party |

Détail Bindy : [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) §3. Détail runtime : [06](06_ui_edit_deck.md).

---

## 6. UI de sélection d'unité

| Élément | Prefab / id | Rôle |
|---|---|---|
| `SelectDeckUnitScreen` | id `7` | écran de choix d'unité |
| `SelectDeckUnitVM` | racine | état d'équipement, grille, confirm/remove |
| `SelectDeckUnitSlotGridVM` | `SelectDeckUnitSlotGrid.prefab`, id `10` | une colonne de slots |
| `SelectDeckUnitItemVM` | `SelectDeckUnitItem.prefab`, id `8` | carte d'unité |
| `UnitVM`, `UnitStatsVM`, `UnitCountersVM`, `UnitTraitsVM`, `AbilityVM` | sous-composants | détail de l'unité |
| `UIFunds` | sous-composant | coût |

Voir [07](07_ui_selection_unite.md).

---

## 7. UI de gestion

| Élément | Prefab / id | Rôle |
|---|---|---|
| `LoadSaveDeckVM` | `LoadSaveDeckPopup.prefab`, id `6` | sauvegarder / charger un deck |
| `ImportDeckVM` | `ImportDeckPopup.prefab`, id `9` | importer un code hexadécimal |
| `DeckRotationVM` | `DeckRotationDialog.prefab`, id `42` | rotation de saison |
| `DeckRecommendationVM` | `DeckRecommendationDialog.prefab`, id `154` | decks recommandés |
| `DeckTipVM` | sous-composant | astuces de deck |

Voir [04](04_persistance_et_comptes.md) §5 et [06](06_ui_edit_deck.md) §7.

---

## 8. 3D dans l'UI (deck)

| Élément | Type / fichier | Rôle |
|---|---|---|
| `3DUnit` (×8) | `GameObject` layer 5, `z = -100` | ancrage d'une unité dans un slot |
| `UIUnit3DRenderer` | script fileID `791151114` ; `_unitRoot` sérialisé | wrappe un `Unit3DRenderer` dans l'UI |
| `Unit3DRenderer` | classe simple | crée/libère l'instance `Unit`, applique la config |
| `Render3DUnitConfig` | `ScriptableObject` | layer, mask, label, rotations, swaps, hide labels |
| `UIRender3DUnitConfig.asset` | config utilisée par le deck | layer 5, mask 16, label 15 |
| `HDCameraUI` | `_hdUICamera` de `EditDeckVM` | caméra HDRP de l'UI |
| `CameraController` | `_cameraController` de `EditDeckVM` | contrôle caméra |
| `FeatureToggles` | `Is3DUIEnabled` | bascule 3D/2D |

Voir [08](08_apercu_3d_dans_ui.md).

---

## 9. Scène d'aperçu (Hangar)

| Élément | Type / fichier | Rôle |
|---|---|---|
| `MenuSceneManager` | `RGameManagers.unity`, `RGame` | gère Hangar + cockpit |
| `HangarScene.asset` | `GameSceneSO` | pointe `RGameMenuScene` |
| `RGameMenuScene.unity` | scène | contient `Hangar Scene` |
| `UnitPreviewScene` | script `-190766049` | rend l'unité dans la scène |
| `UnitPreviewInstance` | struct imbriquée | `RenderContextId` + `UnitPreviewParameters` |
| `UnitPreviewParameters` | struct | `UnitType`, `ArmyColors`, `CosmeticSkin`, `UnitCosmeticEvents`, `ShouldPlayUnitVO` |
| `Render Camera` | `Camera` | culling mask 1024, cible `UnitPreviewRT` |
| `UnitPreviewRT` | `RenderTexture` 1024² | texture de sortie |

Voir [09](09_scene_hangar_et_preview_rt.md).

---

## 10. Chargement de l'asset 3D

| Élément | Type / fichier | Rôle |
|---|---|---|
| `AssetMemoryExtension.LoadUnitAsset` | statique | charge préfab + sous-meshes + matériaux + audio |
| `UnitLoadedResultCache` | `HashSet<IntKey<UnitType>>` | évite les doubles chargements |
| `UnitPoolManager` | `ManagedLifecyclePoolManager<Unit, IntKey<UnitType>, UnitPool>` | pools par type d'unité |
| `UnitPool` | `ManagedLifecyclePool<Unit>` | pool d'un type |
| `Unit` | `MonoBehaviour` de présentation | instance 3D |
| `UnitPresentationFactory` | fabrique | crée/précharge les `Unit` (partie) |
| `PresentationComponentBuffers` | buffers | données de présentation |
| `MaterialPropertyEffectComponent` | composant | matériaux/couleurs |
| `ArmyColorsManager` / `Cosmetics` | gestionnaires | couleurs d'armée/équipés |
| `TransformLabel` / `PresentationLabel` | labels | points d'ancrage et labels de présentation |

Voir [10](10_chargement_unites_3d.md).

---

## 11. HUD en partie (hors écran de deck)

| Élément | Type | Rôle |
|---|---|---|
| `UIPlayerDeck` | `MonoBehaviour` | deck du joueur en jeu (nom, fonds, 8 unités) |
| `UIPlayerDeckUnit` | `MonoBehaviour` | une unité du HUD |
| `DeckPanelContainer` | classe | mapping tech → unités/abilities pour le panneau de build |

Ces éléments ne participent pas à l'édition du deck ; ils lisent `SimDeck`/`Deck`. Voir [`../HDRP/05_menus_et_ui.md`](../HDRP/05_menus_et_ui.md).

---

## 12. Dépendances entre modules

```text
EditDeckVM ──uses──> IDeckSelector ──impl──> ClientDeckSelector ──uses──> LocalDeckStorage
    │                     │                                              └──uses──> VariableRegister
    │                     └──uses──> AccountService ──uses──> FrontServerIntegration
    ├──uses──> StaticGameDataProvider ──> UnitTable / EntityConfig / GlobalConfig
    ├──uses──> IMenuFlowController (navigation)
    ├──uses──> IUIObjectPool (prefabs UI)
    ├──uses──> IMenuSceneManager (Hangar)
    ├──uses──> Cosmetics (couleurs)
    ├──uses──> FeatureToggles (3D UI)
    └──uses──> UIUnit3DRenderer[] (8 slots)
                     └──uses──> Unit3DRenderer ──uses──> UnitPoolManager ──uses──> Unit
                                      └──uses──> AssetMemoryExtension ──uses──> Addressables

MenuSceneManager ──uses──> Addressables (scène) ──> UnitPreviewScene ──uses──> Unit3DRenderer
UnitPreviewVM ──uses──> IMenuSceneManager
SelectDeckUnitVM ──uses──> Deck + StaticGameData + IDeckSelector + IUIObjectPool
```

---

## 13. Ce qui n'est **pas** dans la stack

- `PlayMainScreen` : hérité, non ouvert.
- `CockpitScene` : asset présent, scène absente du catalogue Addressables (`b0e7222a…`), jamais chargée ; repli `UIMenuCanvas` (reconstruction [`09`](09_scene_hangar_et_preview_rt.md) §5.9).
- `IDeckStorage` : stub vide.
- `RemoteDeckStorage` : classe vide ; la sauvegarde distante passe par `AccountService`.
- `CosmeticLoadout` (`RGame.Generated`) : protobuf, sans rapport.

---

## 14. Voir aussi

- Flux d'exécution : [02_flux_execution.md](02_flux_execution.md)
- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Points d'entrée : [11_points_entree_et_extensions.md](11_points_entree_et_extensions.md)