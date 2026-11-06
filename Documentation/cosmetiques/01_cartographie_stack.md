# 01 — Cartographie de la stack cosmétique

**Rôle** : lister tous les composants, modules et systèmes qui participent aux
cosmétiques, avec leur rôle et leur point de contact.

**Assembly** : `RGame.dll` (namespaces `Uncapped` / `Uncapped.UI` /
`Uncapped.Extensions`), `RGame.Generated` (protobuf `CommonPb`, `FrontPb`,
`GamePb`), Addressables, Steamworks, TextMeshPro, URP/HDRP.

---

## 1. Couches

```text
Données           CosmeticSlot / CosmeticSlotLabel / CosmeticItem / CosmeticDefinition
                  CosmeticSlotTable / CosmeticItemTable / CosmeticSlotLabelTable
Persistance       Cosmetics / CosmeticLoadout / CosmeticsUtils / AccountService
                  FrontServerIntegration / SteamInventory / Entitlements
UI sélection      SelectCosmeticScreen / SelectCosmeticVM / CosmeticsSlotItemVM
                  SelectCosmeticPagerVM / SelectCosmeticItemVM / CosmeticItemVM
UI aperçu         CosmeticItemPreviewVM / SelectArmyColorPreviewUnitVM
                  SelectUnitCosmeticPreviewVM / CosmeticVideoPreviewVM / EmoteDisplayVM
Scène 3D          MenuSceneManager / UnitPreviewScene / Hangar (RGameMenuScene)
Couleurs d'armée  ArmyColorsManager / AllArmyColors / MapArmyColors / LightArmyColorComponent
En jeu            EmoteSystem / SpraySystem / SprayGroundCaster / UICosmeticAbilities
                  UIEmoteDisplay / UIPerformEmoteButton
Assets            AssetMemoryExtension / Addressables / AssetReferences cosmétiques
```

---

## 2. Données

| Élément | Type / fichier | Rôle | Preuve |
|---|---|---|---|
| `CosmeticSlotLabelTable` | `IntTable<CosmeticSlotLabel, …>` | 12 labels (ArmyColor, Emote, …) | S2 |
| `CosmeticSlotLabel` | `IntegerElement` ; `Name` | catégorie lisible | S1/S2 |
| `CosmeticSlotTable` | `IntTable<CosmeticSlot, …>` | 17 slots | S2 |
| `CosmeticSlot` | `IntegerElement` ; `Label`, `Metadata`, `DefaultItem`, `LabelFilter` | slot concret (army color, emote 1, …) | S1 |
| `CosmeticItemTable` | `IntTable<CosmeticItem, …>` | 107 items | S2 |
| `CosmeticItem` | `IntegerElement` ; `_definition`, `EntitlementKey` | item achetable/équipable | S1 |
| `CosmeticDefinition` | `ScriptableObject` ; `Label`, `Faction`, `ExplicitRarity`, `_devName`, `Metadata[]`, `InGamePreviewFOVOffset`, `ArmyColors` | fiche visuelle et méta | S1/S2 |
| `ICosmeticItemMetadata` | interface | blocs de métadonnées | S1 |
| `ICosmeticSlotMetadata` | interface | métadonnées de slot (`CosmeticSlotUnitKey`) | S1 |
| `CosmeticArmyColors` | `ScriptableObject` ; `UIColor`, `ShaderParams` | palette d'armée | S1 |
| `AllArmyColors` | `ScriptableObject` ; perspectives self/ally/enemy | couleurs par perspective | S1/S2 |

### 2.1 Métadonnées d'item

| Classe | Données |
|---|---|
| `CosmeticItemAssetReference` | `AssetReference` générique |
| `CosmeticItemAssetReferenceSprite` | `AssetReferenceSprite` |
| `CosmeticItemAssetReferenceAnimation` | `AssetReferenceT<AnimationClip>` |
| `CosmeticItemAssetReferenceVideo` | `AssetReferenceT<VideoClip>` |
| `CosmeticItemMaterialAssetReference` | `AssetReferenceT<Material>` |
| `CosmeticItemArmyColorsReference` | `CosmeticArmyColors` |
| `CosmeticItemEventCollectionKey` | `IntKey<EventCollection>` |
| `CosmeticItemPortraitEmotions` | `PortraitEmotion[]` (émotion → matériau) |
| `CosmeticEmoteAssetReference` | `Emotion`, `Text`, `LifeTime`, `IsTypeWriter`, `TextEffects`, `Animation`, `Vfx` |
| `CosmeticAnnouncerAssetReference` | `AnnouncerReference`, `AnnouncerDemoAudioReference` |

### 2.2 Métadonnées de slot

```csharp
public class CosmeticSlotUnitKey : ICosmeticSlotMetadata
{
    public IntKey<UnitType> Key;   // unité concernée
}
```

Un slot de skin (CoreSkin, ExpansionSkin, WorkerSkin) porte un
`CosmeticSlotUnitKey` pour savoir à quelle unité il s'applique.

---

## 3. Persistance et compte

| Élément | Type / fichier | Rôle |
|---|---|---|
| `Cosmetics` | `_savedItems : List<SavedCosmetic>`, `Changed : Action<CosmeticChangedEvent>` | loadout en mémoire |
| `SavedCosmetic` | `{ IntKey<CosmeticSlot> Slot; IntKey<CosmeticItem> Item; }` | une paire slot/item |
| `CosmeticChangedEvent` | `{ Slot, PreviousItem, NewItem }` | notification |
| `CosmeticLoadout` | proto `CommonPb` | 12 champs |
| `Cosmetic` | proto `CommonPb` | `int id = 1` |
| `CosmeticsUtils` | `LoadFromProto`, `ToProto`, `GetCosmeticSlot`, `AddCosmeticsEntitlements` | conversions |
| `AccountService` | `_cosmetics` (+0x88), `LoadProfileData` | chargement profil |
| `FrontServerIntegration` | `SaveCosmetic`, `SaveCosmeticLoadout`, `SendBIClientCosmeticsModifiedTelemetry` | envoi serveur |
| `SteamInventory` | `IsOwned(IntKey<Entitlement>)` | propriété Steam |
| `ProfileData` | `CosmeticLoadout` (field 18) | persistance serveur |
| `SaveCosmeticLoadoutRequest` | `AccountServerConsumer` champ 27 | requête |

Voir [04_persistance_et_compte.md](04_persistance_et_compte.md).

---

## 4. UI de sélection

| Élément | Prefab / id | Rôle |
|---|---|---|
| `CollectionScreen` | id `54` | entrée « collection » |
| `CollectionUnitInfoScreen` | id `53` | détail d'une unité (aperçu 3D) |
| `CosmeticsSlotItemVM` | sous-composant de collection | une catégorie + item équipé |
| `SelectCosmeticScreen` | id `12` | écran de sélection |
| `SelectCosmeticVM` | script `-1984774029` | orchestration |
| `SelectCosmeticPagerVM` | `PagerVM<…>` | pagination par conteneur |
| `SelectCosmeticItemVM` | prefabs `30/28/86/116` | carte d'item |
| `CosmeticItemVM` | `-318385883` | nom, sprite, matériau, animation, entitlement |
| `CosmeticItemPreviewVM` | `-1684978658` | routeur d'aperçu |
| `CosmeticVideoPreviewVM` | `-127999965` | `VideoPlayer` |
| `EmoteDisplayVM` | `581111434` | aperçu d'emote |
| `SelectArmyColorPreviewUnitVM` | `29` / `111` | sélecteur d'unité + aperçu armée |
| `SelectUnitCosmeticPreviewVM` | sous-composant | aperçu skin d'unité |

Voir [05_ui_selection_cosmetic.md](05_ui_selection_cosmetic.md).

---

## 5. Aperçu, scènes et RenderTextures

| Élément | Valeur | Rôle |
|---|---|---|
| `CosmeticItemPreview` | prefab | conteneur d'aperçu |
| `Cosmetic3DPreview` | `RawImage` → `UnitPreviewRT` | unité 3D (Hangar) |
| `VideoPreview` | `RawImage` → `CosmeticPreviewRenderTexture` | vidéo |
| `UnitPreviewRT` | 1024², format 52, AA 4 | rendu du Hangar |
| `CosmeticPreviewRenderTexture` | 1440², format 8, AA 1 | rendu vidéo |
| `RGameMenuScene` / `Hangar Scene` | `UnitPreviewScene` | scène 3D |
| `Render Camera` | layer 10, near 30, far 80 | caméra du Hangar |
| `VideoPlayer` | `m_RenderMode: 2`, `m_TargetTexture` | écrit la RT vidéo |

Voir [06_apercu_et_rendu.md](06_apercu_et_rendu.md).

---

## 6. Couleurs d'armée

| Élément | Type | Rôle |
|---|---|---|
| `ArmyColorsManager` | classe | résout la couleur d'une armée |
| `AllArmyColors` | `UIPerspectiveArmyColors.asset` | self/ally/enemy |
| `PerspectiveArmyColors` | `MinimapColors`, `HealthbarColor`, `PlayerNameColor` | UI d'armée |
| `CosmeticArmyColors` | `UIColor`, `ShaderParams` | palette cosmétique |
| `MapArmyColors` | `MonoBehaviour` | applique aux renderers/lumières/VFX de la carte |
| `LightArmyColorComponent` | `MonoBehaviour` | applique à une `Light` |
| `IArmyColorsHandler` | interface | contrat d'application |

Voir [07_couleurs_d_armee.md](07_couleurs_d_armee.md).

---

## 7. En jeu

| Élément | Type | Rôle |
|---|---|---|
| `EmoteSystem` | système gameplay | déclenche/affiche les emotes |
| `SpraySystem` | système gameplay | instancie/fade les sprays |
| `SprayGroundCaster` | caster | placement au sol |
| `SprayFadeController` | composant | fondu et release |
| `GroundDecalController` | composant | décalque au sol |
| `UICosmeticAbilities` | `UIObject` | sélecteur emote/spray |
| `UIEmoteDisplay` | `UIObject` | bulles d'emote |
| `UIPerformEmoteButton` | bouton | déclenche `EmoteSignal` |

Voir [08_emotes_et_sprays.md](08_emotes_et_sprays.md).

---

## 8. Dépendances

```text
SelectCosmeticVM ──uses──> Cosmetics ──uses──> StaticTables (Slot/Item/Definition)
    │                        │
    │                        └──uses──> FrontServerIntegration ──> AccountServerConsumer
    ├──uses──> IUIObjectPool (cartes)
    ├──uses──> SteamInventory (propriété)
    ├──uses──> CosmeticsSlotItemVM (catégories)
    └──uses──> CosmeticItemPreviewVM
                    ├──uses──> MenuSceneManager (Hangar) ──> UnitPreviewScene ──> UnitPreviewRT
                    ├──uses──> CosmeticVideoPreviewVM ──> VideoPlayer ──> CosmeticPreviewRT
                    ├──uses──> SelectArmyColorPreviewUnitVM
                    ├──uses──> SelectUnitCosmeticPreviewVM
                    └──uses──> EmoteDisplayVM

ArmyColorsManager ──uses──> AllArmyColors + CosmeticDefinition.ArmyColors
                     └──uses──> MapArmyColors / LightArmyColorComponent / VFX

EmoteSystem / SpraySystem ──uses──> Cosmetics + simulation + UI
```

---

## 9. Ce qui n'est **pas** dans la stack

- Aucune scène cosmétique dédiée : l'aperçu 3D réutilise le **Hangar** ;
- pas de fichier local `cosmetics.json` : le loadout est dans le profil serveur ;
- `CosmeticSlotLabel` n'est pas un enum ;
- les slots 13–17 (GameAnnouncer, Stickers, MenuAnnouncer) ne sont **pas** dans
  les 12 champs du loadout.

---

## 10. Voir aussi

- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Persistance : [04_persistance_et_compte.md](04_persistance_et_compte.md)
- UI : [05_ui_selection_cosmetic.md](05_ui_selection_cosmetic.md)
- Aperçu : [06_apercu_et_rendu.md](06_apercu_et_rendu.md)