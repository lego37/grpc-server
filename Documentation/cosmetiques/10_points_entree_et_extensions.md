# 10 — Points d'entrée et extensions

**Rôle** : dire où intervenir pour modifier ou étendre les cosmétiques, dans
quel ordre, et quels fichiers sont concernés.

Chaque entrée : **point d'entrée**, **fichiers**, **risque**, **preuve**.

---

## 1. Ajouter un cosmétique

| Étape | Où | Détail |
|---:|---|---|
| 1 | `CosmeticDefinition_*.asset` | `Label`, `_devName`, `Faction`, `ExplicitRarity`, `EntitlementKey`, `Metadata` |
| 2 | `CosmeticItemTable.asset` | ajouter `_id` + `_definition` (GUID) |
| 3 | `Metadata` | ajouter les blocs nécessaires (sprite, matériau, animation, vidéo, emote, army colors, event collection) |
| 4 | `CosmeticSlotTable.asset` | vérifier que le slot accepte ce label |
| 5 | entitlement | `EntitlementKey` + déblocage Steam |
| 6 | catalogue Addressables | GUID des assets référencés |

**Point d'entrée code** : aucun si les tables sont cohérentes.

**Risque** : oublier `Label` → l'item n'apparaît dans aucun slot ; oublier le
GUID → carte vide.

---

## 2. Ajouter une catégorie (label)

| Étape | Où |
|---:|---|
| 1 | `CosmeticSlotLabelTable.asset` : nouvel `_id` + `Name` |
| 2 | `CosmeticSlotTable.asset` : nouveau slot avec `Label` |
| 3 | `ClientGlobalConfigDefinition` : nouveau champ si le slot doit être persisté (et ajouter un champ au proto `CosmeticLoadout`) |
| 4 | `CosmeticItemPreviewVM` : router l'aperçu (setup method) |
| 5 | `Category-_ItemContainersIndex.asset` : mapper vers un conteneur |
| 6 | `SelectCosmeticScreen.prefab` : ajouter un `CosmeticSlotItemVM` si catégorie navigable |

**Risque** : toute nouvelle catégorie persistée **allonge le proto** ; les
anciens clients ne la verront pas.

---

## 3. Ajouter un slot d'emote

| Étape | Où |
|---:|---|
| 1 | `CosmeticSlotTable.asset` : slot `18` (ou suivant) label `5` (`Emote`) |
| 2 | `ClientGlobalConfigDefinition` : nouveau `EmoteCosmeticSlotN` |
| 3 | proto `CosmeticLoadout` : nouveau champ (si persistant) |
| 4 | `SelectCosmeticScreen.prefab` : onglet `CosmeticSlotItem` |
| 5 | `UICosmeticAbilities` : `UIPerformEmoteButton` supplémentaire |

**Risque** : les emotes sont limitées à 4 dans l'UI in-game ; ajouter un slot
sans bouton le rend invisible en partie.

---

## 4. Modifier l'écran de sélection

| Objectif | Point d'entrée |
|---|---|
| changer les catégories | `SelectCosmeticScreen.prefab` (`_itemContainers`, onglets) |
| changer le filtre | `FilterCosmetics` + `PassesOwnershipFilter` |
| changer les cartes | prefabs `30/28/86/116` |
| changer l'ordre | `SelectCosmeticItemComparer` |
| changer l'équipement | `SelectCosmeticVM.EquipCosmetic` |

**Risque** : `_itemContainersIndex` dépend du transformeur
`Category->ItemContainersIndex` ; changer le nombre de conteneurs casse le
mapping.

---

## 5. Modifier l'aperçu

| Objectif | Point d'entrée |
|---|---|
| changer la scène 3D | `MenuSceneManager._unitPreviewSceneAsset` (`HangarScene`) |
| changer la RT 3D | `UnitPreviewRT` + `Render Camera.m_TargetTexture` |
| changer la vidéo | `CosmeticPreviewRenderTexture` + `VideoPlayer.m_TargetTexture` |
| changer les 2D | `CosmeticItemVM` (matériau/sprite) |
| changer les emotes | `EmoteDisplayVM` |
| changer le FOV | `UnitDefinition.InGamePreviewFOVOffset` / `CosmeticDefinition.InGamePreviewFOVOffset` |

**Risque** : la caméra du Hangar a un `m_CullingMask = 1024` (layer 10) ; changer
le layer sans changer le mask rend l'unité invisible.

---

## 6. Modifier les couleurs d'armée

| Objectif | Point d'entrée |
|---|---|
| ajouter une palette | `CosmeticArmyColors` asset + `CosmeticItemArmyColorsReference` |
| changer les perspectives | `UIPerspectiveArmyColors.asset` |
| changer l'application | `MapArmyColors.UpdateArmyColors`, `LightArmyColorComponent` |
| changer l'UI | `CosmeticArmyColors.UIColor` |

**Risque** : `ShaderParams` doivent correspondre aux propriétés des shaders
d'unité ; une propriété inconnue est ignorée silencieusement.

---

## 7. Modifier la persistance

| Objectif | Point d'entrée | Risque |
|---|---|---|
| changer le proto | `CommonPb.CosmeticLoadout` + `CosmeticsUtils` | incompatibilité serveur |
| changer le stockage local | **impossible** : le loadout est serveur | — |
| ajouter un champ | proto + `LoadFromProto`/`ToProto` | migration |
| changer la réparation | `TryResetInvalidCosmeticsToDefault` | perte de cosmétiques |
| changer la synchro | `FrontServerIntegration.SaveCosmetic` | rate-limit serveur |

**Point d'entrée code** : `Cosmetics` (mémoire), `CosmeticsUtils` (proto),
`AccountService` (profil).

---

## 8. Brancher un nouveau service

Le cosmétique consomme `IMenuDependenciesProvider` (UI) et
`IGameDependenciesProvider` (jeu). Pour ajouter un service :

1. ajouter la propriété à l'interface ;
2. l'implémenter dans `RGameSingleton` ;
3. l'injecter dans la VM ou le système ;
4. l'utiliser.

**Risque** : `RGameSingleton` est unique ; la dépendance doit être prête avant
`AccountService.Init`.

---

## 9. Signaux utiles

| Signal | Émetteur | Récepteur |
|---|---|---|
| `CosmeticSlotSelectedSignal` | onglet de catégorie | `SelectCosmeticVM.OnCosmeticSlotSelected` |
| `SelectCosmeticItemSignal` | carte | `SelectCosmeticVM.OnSelectItem` |
| `ConfirmSelectCosmeticItemSignal` | carte (double-clic) | `SelectCosmeticVM.OnSelectAndConfirm` |
| `CosmeticChangedEvent` | `Cosmetics` | `SelectCosmeticVM`, `FrontServer.SaveCosmetic` |
| `CosmeticArmyColorsLoadedSignal` | chargement | UI d'armée |
| `SelectedArmyColorUnitSignal` | sélecteur d'unité | `SelectArmyColorPreviewUnitVM` |
| `EmoteSignal` | bouton | `EmoteSystem.TriggerEmote` |
| `RegisterEmoteSignal` / `UnregisterEmoteSignal` | système | `EmoteSystem` |
| `SpraySignal` | caster | `SpraySystem.OnSpray` |
| `SprayStartInputSignal` / `SprayCooldownSignal` | input | `UICosmeticAbilities` |
| `PerspectiveArmyColorsChangedSignal` | armée locale | UI |

---

## 10. UI Events (`UIEventConfigList`)

`SelectCosmeticVM` et `SelectCosmeticItemVM` déclenchent `_onEquipCosmetic`
(`UIEventConfigList`) après équipement. C'est le point d'extension **sans code**
pour un son, une animation ou un signal.

---

## 11. Ce qu'il ne faut pas modifier

- les builds du jeu (`Battle Aces (Beta) - free`) ;
- `prompt_en_cours.txt` ;
- les assets Addressables du build ;
- le proto `CosmeticLoadout` sans coordination serveur ;
- les GUID des RenderTextures référencées par les prefabs.

---

## 12. Checklist d'extension

1. Le label existe-t-il dans `CosmeticSlotLabelTable` ?
2. Le slot existe-t-il dans `CosmeticSlotTable` et accepte-t-il ce label ?
3. L'item pointe-t-il un `CosmeticDefinition` valide ?
4. Les `Metadata` couvrent-ils l'aperçu attendu (sprite/matériau/vidéo/…)?
5. Le slot est-il persisté (1–12) ou hors loadout (>12) ?
6. L'entitlement est-il débloqué / possédé ?
7. Le conteneur d'items est-il mappé (`Category->ItemContainersIndex`) ?
8. L'aperçu 3D a-t-il une RT et une caméra cohérentes ?
9. La sauvegarde (`CosmeticChangedEvent`) est-elle branchée ?
10. Les anciens profils restent-ils lisibles (proto) ?

---

## 13. Voir aussi

- Modèle : [03](03_modele_de_donnees.md)
- Persistance : [04](04_persistance_et_compte.md)
- UI : [05](05_ui_selection_cosmetic.md)
- Aperçu : [06](06_apercu_et_rendu.md)