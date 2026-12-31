# 13 — Vérifications

**Rôle** : commandes et résultats attendus pour revérifier chaque affirmation, et
checklist pour valider une implémentation.

---

## 1. Vérifier les tables

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Get-Content 'CosmeticSlotLabelTable.asset' | Select-String '_id|Name'
Get-Content 'CosmeticSlotTable.asset' | Select-String '_id|Label|DefaultItem'
(Select-String -Path 'CosmeticItemTable.asset' -Pattern '^  - _id:').Count
```

Attendu :

- 12 labels ;
- 17 slots ;
- **107 items**.

---

## 2. Vérifier une définition

```powershell
Get-Content 'RGame\ScriptableObject\CosmeticDefinitions\Portrait\Cosmetic_Portrait_001.asset'
```

Attendu : `Label: {_id: 2}`, `_devName: Portrait_001`, `Metadata` avec
`CosmeticItemAssetReferenceSprite`, `CosmeticItemAssetReferenceAnimation`,
`CosmeticItemPortraitEmotions` dans `references.RefIds`.

---

## 3. Vérifier les 12 slots de la config

```powershell
Select-String -Path 'ClientGlobalConfigDefinition.asset' `
  -Pattern 'Fatality|ArmyColor|HQSkin|ExpansionSkin|WorkerSkin|Portrait|Banner|Emote|Spray' -Context 0,2
```

Attendu (ids) : `Fatality=4`, `ArmyColor=5`, `HQSkin=1`, `ExpansionSkin=2`,
`WorkerSkin=3`, `Portrait=6`, `Banner=7`, `Emote1..4=9,10,11,12`, `Spray=8`.

---

## 4. Vérifier le proto

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs\RGame.Generated\CommonPb'
Select-String -Path 'CosmeticLoadout.cs' -Pattern 'FieldNumber|private Cosmetic'
```

Attendu : 12 champs (`Fatality` à `Spray`) + `Cosmetic { int id = 1 }`.

---

## 5. Vérifier la persistance

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E2CE60   # LoadProfileData
python -u il2cpp_disasm.py 0x183CC05B0   # LoadFromProto
python -u il2cpp_disasm.py 0x183CC0940   # ToProto
python -u il2cpp_disasm.py 0x183E40D00   # SaveCosmetic
```

Attendu : `LoadFromProto`, `TryResetInvalidCosmeticsToDefault`, `ToProto`,
`SaveCosmeticLoadout`, abonnement `Changed`.

---

## 6. Vérifier l'équipement

```powershell
python -u il2cpp_disasm.py 0x183CBFCB0   # EquipCosmeticAsset
python -u il2cpp_disasm.py 0x183CBF9F0   # TryGetEquippedCosmetic
python -u il2cpp_disasm.py 0x183CBF5E0   # TryResetInvalidCosmeticsToDefault
```

Attendu : `SavedCosmetic`, `CosmeticChangedEvent`, `GetEquippedCosmetic`,
`SteamInventory.IsOwned`.

---

## 7. Vérifier l'écran

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Select-String -Path 'SelectCosmeticScreen.prefab' -Pattern '_itemContainers' -Context 0,20
Select-String -Path 'Category-_ItemContainersIndex.asset' -Pattern 'Id|Value'
```

Attendu :

- 4 conteneurs `PrefabType` `30`, `28`, `86`, `116` ;
- transformeur `7→1`, `6→2`, `9/10/11/12→3`, défaut `0`.

---

## 8. Vérifier les RT et la vidéo

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_rendertextures.py --filter Cosmetic --refs
```

Attendu :

```text
CosmeticPreviewRenderTexture  2fa2…bundle  1440x1440  fmt=8  aa=1
UnitPreviewRT                 8779b5…bundle 1024x1024 fmt=52 aa=4
```

```powershell
Select-String -Path 'CosmeticItemPreview.prefab' -Pattern 'm_TargetTexture|m_Texture'
```

Attendu : `VideoPlayer.m_TargetTexture` = `176aff3f…` ; `VideoPreview.m_Texture`
= `176aff3f…` ; `Cosmetic3DPreview.m_Texture` = `86f2a700…`.

---

## 9. Vérifier les couleurs d'armée

```powershell
python -u il2cpp_disasm.py 0x183E57F70   # ArmyColorsManager.Init
python -u il2cpp_disasm.py 0x183E59320   # SetArmyColorCosmetic
```

Attendu : `LocalArmyChangedSignal`, `GameCreatedEvent`, `IArmyColorsHandler`,
`CosmeticArmyColors`.

---

## 10. Vérifier les emotes/sprays

```powershell
python -u il2cpp_disasm.py 0x183C22D20   # EmoteSystem.TriggerEmote
python -u il2cpp_disasm.py 0x183C4DDC0   # SpraySystem.OnSpray
```

Attendu : `GetArmyEmote`, `EmoteDisplayVM.Show`, `SprayFadeController`,
`SprayMapCommand`.

---

## 11. Checklist d'implémentation

### Données

- [ ] 12 labels, 17 slots, 107 items.
- [ ] 12 slots persistés (1–12).
- [ ] `CosmeticDefinition` + `Metadata` (sprite/matériau/animation/vidéo/emote/army colors).
- [ ] `CosmeticSlotUnitKey` sur les slots de skin.

### Persistance

- [ ] `CosmeticLoadout` 12 champs.
- [ ] `LoadFromProto` / `ToProto`.
- [ ] `EquipCosmeticAsset` → `Changed`.
- [ ] `FrontServer.SaveCosmetic` → `SaveCosmeticLoadoutRequest`.
- [ ] `TryResetInvalidCosmeticsToDefault`.
- [ ] `SteamInventory.IsOwned`.

### UI

- [ ] `SelectCosmeticScreen` id 12.
- [ ] 4 conteneurs (30/28/86/116).
- [ ] mapping catégorie → conteneur.
- [ ] filtres `All`/`Owned`/`Unowned`.
- [ ] équipement/swap/retrait.
- [ ] emotes 9–12 sans doublon.

### Aperçu

- [ ] `UnitPreviewRT` pour l'unité (Hangar).
- [ ] `CosmeticPreviewRenderTexture` pour la vidéo.
- [ ] `VideoPlayer.m_RenderMode` = RenderTexture.
- [ ] `FindSkinCosmeticEvents` pour les skins.
- [ ] `EmoteDisplayVM` pour les emotes.
- [ ] `ArmyColorsManager` pour les couleurs.

### En jeu

- [ ] `EmoteSystem` + `EmoteCommand`.
- [ ] `SpraySystem` + `SprayMapCommand`.
- [ ] `UICosmeticAbilities` / `UIPerformEmoteButton`.

---

## 12. Résultat de la campagne

| Fait | Statut | Preuve |
|---|---|---|
| 12 labels / 17 slots / 107 items | Prouvé | S2 |
| 12 slots persistés | Prouvé | S1/S2 |
| proto `CosmeticLoadout` | Prouvé | S1 |
| `EquipCosmeticAsset` + `Changed` | Prouvé | S4 |
| `LoadFromProto` / `ToProto` | Prouvé | S4 |
| réparation | Prouvé | S4 |
| sauvegarde serveur | Prouvé | S4 |
| écran de sélection + conteneurs | Prouvé | S2/S4 |
| mapping catégorie → conteneur | Prouvé | S2 |
| `UnitPreviewRT` / `CosmeticPreviewRT` | Prouvé | S2/S3 |
| aperçu 3D via Hangar | Prouvé | S4 |
| aperçu vidéo | Prouvé | S2/S4 |
| couleurs d'armée | Prouvé/Contrat | S4 |
| emotes/sprays | Contrat | S1/S4 |
| scène cosmétique dédiée | **aucune** | S2 |

---

## 13. Voir aussi

- Sources : [00](00_sources_et_preuves.md)
- Pièges : [12](12_pieges_et_limites.md)
- Outils : [`../ui_menus/10_outils.md`](../ui_menus/10_outils.md)