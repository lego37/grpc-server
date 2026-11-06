# 11 — Points d'entrée et extensions

**Rôle** : dire où intervenir pour modifier ou étendre le deck, dans quel ordre, et quels fichiers sont concernés. C'est la fiche « je veux ajouter X ».

Chaque entrée indique : **point d'entrée**, **fichiers**, **risque**, **preuve**.

---

## 1. Ajouter une unité au deck

| Étape | Où | Détail |
|---:|---|---|
| 1 | `UnitTable` | ajouter un `UnitType` avec `_name` et `_unitDefinition` |
| 2 | `UnitDefinition_<Nom>.asset` | `UnitType`, `_deckSlotFlags`, `PrefabAsset`, `Render3DUIPosition/Scale`, `PreviewFOVOffset`, `_factoryArmyColors`, abilities |
| 3 | prefab 3D | `Unit` à la racine, sous-meshes, `MaterialPropertyEffectComponent`, `UnitStateEvent[]` |
| 4 | catalogue Addressables | adresse + GUID du prefab |
| 5 | `EntityConfig` | entrée dans `EntityLabelTable` (stats, abilities) |
| 6 | `UnitPreviewTable` | sprite 2D (id = `_unitPreview`) |
| 7 | entitlement | `EntitlementKey` + déblocage compte |
| 8 | `UIPrefabTable` | **rien** : les unités ne sont pas des prefabs UI |

**Point d'entrée code** : `UnitDefinition` et `UnitTable`. Aucun code à modifier si les tables sont cohérentes.

**Risque** : oublier `_deckSlotFlags` → l'unité n'apparaît dans aucun slot. Oublier le prefab → `LoadUnitAsset` échoue silencieusement.

**Preuve** : `UnitDefinition_Gunbot.asset`, `UnitTable`, `UnitDefinition.cs`.

---

## 2. Ajouter un type de slot

| Étape | Où |
|---:|---|
| 1 | `Sim.DeckSlotFlags` (enum `[Flags]`) |
| 2 | `GlobalConfigDefinition._deckConfiguration.Deck[i]` |
| 3 | `UnitSlotClientConfigDefinition._slots` (nom + sprite) |
| 4 | `UnitDefinition._deckSlotFlags` des unités concernées |
| 5 | `SelectDeckUnitVM.AddSlot(...)` si une nouvelle colonne |
| 6 | `BuildRelease`/`IsValidInBuildReleaseForSlot` si le slot dépend de la release |

**Point d'entrée code** : `Deck.IsValidSlot` et `Deck.GetValidUnitsForSlot` lisent déjà `DeckSlotFlags` ; pas de code à changer pour un flag existant.

**Risque** : un flag > `256` n'est pas géré par `UnitSlotClientConfigDefinition` sans nouvelle entrée.

---

## 3. Modifier l'écran de deck

| Objectif | Point d'entrée |
|---|---|
| changer la disposition | `EditDeckScreen.prefab` (8 slots + 4 abilities) |
| changer le comportement | `EditDeckVM` (`Initialize`, `Render3DUnits`, `OnDragAndDropCompleted`) |
| changer un slot | `UnitDeckSlotVM` / `UnitDeckSlot.prefab` |
| changer une capacité | `AbilityDeckSlotVM` / `AbilityDeckSlotDragPreview.prefab` |
| changer le bouton jouer | `ValidateDeckVM`, `GameActivityVM`, `1vAIButton` |

**Risque** : les 8 `UIUnit3DRenderer` sont référencés par `EditDeckVM._unit3dRenderers` ; si vous ajoutez/retirez un slot, mettez à jour le tableau sérialisé.

---

## 4. Modifier l'écran de sélection

| Objectif | Point d'entrée |
|---|---|
| changer les colonnes | `SelectDeckUnitVM.PopulateUnitGrid` / `AddSlot` |
| changer une carte | `SelectDeckUnitItem.prefab` / `SelectDeckUnitItemVM` |
| changer le détail | `UnitVM`, `UnitStatsVM`, `UnitCountersVM`, `UnitTraitsVM` |
| changer les filtres | `BuildingFilterDropDown`, `AirGrid` |

**Risque** : `SelectDeckUnitVM` dépend de `Deck.GetValidUnitsForSlot` ; ne pas dupliquer la validation dans l'UI.

---

## 5. Modifier l'aperçu 3D dans le deck

| Objectif | Point d'entrée |
|---|---|
| changer le layer | `UIRender3DUnitConfig.Layer` + `UI Camera.m_CullingMask` |
| changer les rotations | `UIRender3DUnitConfig.Rotation3DUIEnabled/Disabled` |
| changer les matériaux hologramme | `UIRender3DUnitConfig.HologramMaterialSwaps` |
| changer la position/échelle | `UnitDefinition.Render3DUIPosition/Scale` |
| changer le composant | `UIUnit3DRenderer`, `Unit3DRenderer` |

**Risque** : le layer de la config **doit** être dans le `m_CullingMask` de la caméra UI (`32` = layer 5).

---

## 6. Modifier l'aperçu Hangar

| Objectif | Point d'entrée |
|---|---|
| changer la scène | `HangarScene.asset.SceneAddress` |
| changer la caméra | `Render Camera` de `RGameMenuScene.unity` |
| changer la RT | `UnitPreviewRT` (taille/format) + `camera.targetTexture` |
| changer le look-at | `UnitPreviewScene._lookAtLabel` |
| changer les offsets FOV | `UnitPreviewScene._3dUIFOVOffset`, `UnitDefinition.PreviewFOVOffset` |
| changer l'auto-rotate | `_idleAutoRotateWaitTime`, `_autoRotateDegreesPerSecond` |

**Risque** : la caméra du Hangar a un `m_CullingMask` = `1024` (layer 10) ; changer le layer sans changer le mask rend l'unité invisible.

---

## 7. Modifier la persistance

| Objectif | Point d'entrée | Risque |
|---|---|---|
| changer le fichier | `RGameLocalUserConfigTomlLoader.GetFileLocation()` | casse les profils existants |
| changer le format | `LocalDeckStorage.Load/Save` | migration nécessaire |
| ajouter un champ au deck | `Deck` + `DeckStorage` + migration | JSON existant sans le champ |
| changer la synchro | `AccountService.SaveDecks` / `SaveSelectedDeck` | protobuf |
| changer le partage | `Deck.ToHexString` / `LoadFromHexString` | format documenté : [`fonctions/03`](fonctions/03_serialisation_et_hex.md) ; garder la compatibilité |

**Point d'entrée code** : `LocalDeckStorage` et `ClientDeckSelector`. Ne pas écrire directement dans le TOML sans passer par `VariableRegister` si le jeu tourne.

---

## 8. Brancher un nouveau service

Le deck consomme `IMenuDependenciesProvider`. Pour ajouter un service :

1. ajouter la propriété à `IMenuDependenciesProvider` ;
2. l'implémenter dans `RGameSingleton` ;
3. l'injecter dans `EditDeckVM.Inject(IMenuDependenciesProvider)` ;
4. l'utiliser dans `Initialize`.

**Risque** : `RGameSingleton` est un `MonoBehaviour` unique ; toute dépendance ajoutée doit être disponible avant `EditDeckVM.Initialize`.

---

## 9. Signaux utiles

| Signal | Émetteur | Récepteur |
|---|---|---|
| `SelectUnitDeckSlotSignal` | `UnitDeckSlotVM` | `EditDeckVM.OnSelectUnitDeckSlot` |
| `PointerStartHoverUnitDeckSlotSignal` | UI | `UnitDeckSlotVM` |
| `PointerEndHoverUnitDeckSlotSignal` | UI | `UnitDeckSlotVM` |
| `PointerStartHoverActiveAbilitySignal` | UI | `UnitDeckSlotVM` |
| `PointerStopHoverActiveAbilitySignal` | UI | `UnitDeckSlotVM` |
| `SteamInventoryUpdatedSignal` | Steam | `SelectDeckUnitVM`, `UnitVM` |
| `MatchmakingStatusSignal` | matchmaking | `ValidateDeckVM`, `LoadSaveDeckVM`, `ImportDeckVM` |
| `BuildReleaseChanged` | config | `SelectDeckUnitVM` |
| `UXTailoringStatusChangedSignal` | UX | `UnitVM` |
| `ResetSystemsAndManagersSignal` | reset | `UIUnit3DRenderer` |

Voir aussi [`../ui_menus/services/09_flow_graph_service.md`](../ui_menus/services/09_flow_graph_service.md) pour les signaux de navigation.

---

## 10. UI Events (`UIEventConfigList`)

`EditDeckVM` et `SelectDeckUnitVM` déclenchent des `UIEventConfigList` :

| Champ | Moment |
|---|---|
| `_onEquipUnit` | après `EquipUnit` |
| `_onSwapUnit` | après `SwapUnit` |
| `_onRemoveUnit` | après `RemoveUnit` |
| `_onDeckSaved` | après sauvegarde |
| `_onDeckLoaded` | après chargement |

Ces listes contiennent des `ModyAction`/`UnityEvent` configurés dans le prefab. C'est le point d'extension **sans code** pour ajouter un son, une animation ou un signal.

---

## 11. Ce qu'il ne faut pas modifier

- les builds du jeu (`Battle Aces (Beta) - free`) ;
- `prompt_en_cours.txt` ;
- les `_tmp_*` archivés sans manifeste ;
- les DLL d'origine (`GameAssembly.dll`, `RGame.dll`) sans sauvegarde ;
- les assets Addressables du build (le catalogue est signé/versionné).

---

## 12. Checklist d'extension

1. Le type est-il dans la bonne table (`UnitTable`, `DeckSlotFlags`, `GlobalConfig`) ?
2. L'asset est-il dans le catalogue Addressables avec le bon GUID ?
3. Le prefab a-t-il un `Unit` racine + `MaterialPropertyEffectComponent` ?
4. Le `Render3DUnitConfig` est-il cohérent avec la caméra (layer/mask) ?
5. Le `DeckSlotFlags` de l'unité couvre-t-il le slot visé ?
6. Le `UnitSlotClientConfig` a-t-il un visuel pour ce flag ?
7. La sauvegarde existante reste-t-elle lisible (migration) ?
8. Les 8 `UIUnit3DRenderer` sont-ils toujours référencés ?

---

## 13. Voir aussi

- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Écran : [06_ui_edit_deck.md](06_ui_edit_deck.md)
- 3D : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)
- Hangar : [09_scene_hangar_et_preview_rt.md](09_scene_hangar_et_preview_rt.md)
- Chargement : [10_chargement_unites_3d.md](10_chargement_unites_3d.md)