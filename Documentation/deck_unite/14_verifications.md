# 14 — Vérifications

**Rôle** : fournir les commandes et les résultats attendus pour revérifier chaque affirmation de cette documentation, et une checklist pour valider une implémentation.

---

## 1. Vérifier le deck réel

```powershell
$f = Join-Path $env:USERPROFILE 'AppData\LocalLow\Uncapped Games\Battle Aces\gameconfig-localuser.toml'
(Get-Item $f).Length
Select-String -Path $f -Pattern '^decks'
```

Attendu : une ligne `decks = "{\"SelectedDeck\":...}"`, 8 `_units`, 4 `_activeAbilities`.

---

## 2. Vérifier le modèle

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped'
Select-String -Path Deck.cs -Pattern '_units|_activeAbilities|DeckSlot0|AbilitySlot1'
Select-String -Path DeckConfiguration.cs -Pattern 'DeckSize|ActiveAbilitiesSize'
Select-String -Path '..\RGame.Generated\Sim\DeckSlotFlags.cs' -Pattern 'DeckSlot'
```

Attendu : `DeckSize = 8`, `ActiveAbilitiesSize = 4`, 9 flags.

---

## 3. Vérifier la persistance

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path names_index.tsv -Pattern 'LocalDeckStorage\.(Load|Save)|ClientDeckSelector\.(SetDeck|GetSelectedDeck)'
```

Attendu :

```text
3dac3b0 LocalDeckStorage.Load
3dac4b0 LocalDeckStorage.Save
3cd03a0 ClientDeckSelector.SetDeck
3cd0190 ClientDeckSelector.GetSelectedDeck
```

Puis :

```powershell
python -u il2cpp_disasm.py 0x183DAC3B0
python -u il2cpp_disasm.py 0x183DAC4B0
```

Attendu : appels à `JsonUtility.FromJson/ToJson` et `VariableRegister`.

---

## 4. Vérifier l'écran de deck

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Select-String -Path 'EditDeckScreen.prefab' -Pattern '_unitRoot' -Context 1,3
```

Attendu : 8 occurrences de `_unitRoot`, chacune sur un `3DUnit`.

```powershell
Select-String -Path 'EditDeckScreen.prefab' -Pattern 'm_Layer: 5' | Measure-Object
```

Attendu : au moins 8.

```powershell
python -u 'C:\Users\lego37\AppData\Local\Temp\opencode\scanfields.py' "$PWD" '_renderConfig'
```

> Le script `scanfields.py` est une sonde locale ; si elle n'existe plus, chercher `_unitRoot` et `_renderConfig` avec `Select-String`.

---

## 5. Vérifier le layer et la caméra UI

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
python -u 'C:\Users\lego37\AppData\Local\Temp\opencode\show_by_id.py' 'RGameManagers.unity' 50
```

Attendu : `m_CullingMask.m_Bits: 32` (layer 5).

```powershell
python -u 'C:\Users\lego37\AppData\Local\Temp\opencode\showcomp.py' 'EditDeckScreen.prefab' '_unitRoot'
```

Attendu : `UIUnit3DRenderer`, script `791151114`, `_unitRoot` assigné.

---

## 6. Vérifier le Hangar

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Get-Content 'HangarScene.asset' | Select-String 'SceneAddress|d5b7d7b2'
python -u 'C:\Users\lego37\AppData\Local\Temp\opencode\show_by_id.py' 'RGame\Scenes\Maps\RGameMenuScene\RGameMenuScene.unity' 167
```

Attendu :

- `HangarScene.asset` → `d5b7d7b2f15831d42885da01b95beced` ;
- `Render Camera` : `field of view 57.285126`, `near 30`, `far 80`, `m_Bits 1024`, `m_TargetTexture` GUID `86f2a700…`.

---

## 7. Vérifier `UnitPreviewRT`

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_rendertextures.py --filter Preview --refs
```

Attendu :

```text
UnitPreviewRT  8779b549…bundle  1024x1024  fmt=52  aa=4 mips=False sRGB=False
CosmeticPreviewRenderTexture 2fa2…bundle 1440x1440 fmt=8 aa=1 ...
MinimapFogOfWar ... 256x256 ...
```

---

## 8. Vérifier le chargement d'unité

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path names_index.tsv -Pattern 'AssetMemoryExtension\.(LoadUnitAsset|GetLoadedUnitAsset)|UnitPoolManager\.(UIPresentationTake|PoolByKey)|UnitPool\.UIPresentationTake'
```

Attendu :

```text
3b1cb60 AssetMemoryExtension.LoadUnitAsset
3be9650 UnitPoolManager.UIPresentationTake
3be9370 UnitPoolManager.PoolByKey
3be9090 UnitPool.UIPresentationTake
```

Puis :

```powershell
python -u il2cpp_disasm.py 0x183BE9370
```

Attendu : appel à `GetLoadedUnitAsset` et `new UnitPool()`.

---

## 9. Vérifier `Unit3DRenderer`

```powershell
Select-String -Path names_index.tsv -Pattern 'Unit3DRenderer\.(RenderUnit|CleanupUnit|UpdateRenderUnitArmyColor)'
python -u il2cpp_disasm.py 0x183D3D010
```

Attendu : `UIPresentationTake`, `Initialize`, `TriggerAnimationsForState`, `TriggerTimelineSingleLabelEventWithContextData`, `ChangeRendererMaterial`, `CopyCustomShaderProperties`, `SetCosmeticArmyColors`.

---

## 10. Checklist d'implémentation

### Données

- [ ] 8 unités, 4 capacités.
- [ ] `_id: 0` = vide.
- [ ] `DeckConfiguration` lu depuis `GlobalConfig`.
- [ ] `_deckSlotFlags` respecté.

### Persistance

- [ ] lecture du TOML `[account] decks`.
- [ ] écriture via `VariableRegister`/JSON.
- [ ] `SelectedDeck` non remplacé.
- [ ] `SetDeck` → `DeckChanged` → sauvegarde.

### UI deck

- [ ] 8 `UnitDeckSlotVM` + 4 `AbilityDeckSlotVM`.
- [ ] `InitializeBindings` avant `Render3DUnits`.
- [ ] `UpdateCameraFor3DUnitsIn2DUI`.
- [ ] bouton jouer = `ValidateDeckVM` + `GameActivityVM`.

### Sélection

- [ ] 1 ou 2 colonnes selon le flag du slot (pas 3).
- [ ] `GetValidUnitsForSlot`.
- [ ] `Equip`/`Swap`/`Remove`.
- [ ] `AutoAssignAbilities` après modification.

### 3D UI

- [ ] `3DUnit` layer 5, z = -100.
- [ ] caméra UI mask 32.
- [ ] `UIRender3DUnitConfig`.
- [ ] `LoadUnitAsset` avant `UIPresentationTake`.

### Hangar

- [ ] `HangarScene.asset` → `RGameMenuScene`.
- [ ] `UnitPreviewScene` sur `Hangar Scene`.
- [ ] caméra mask 1024, cible `UnitPreviewRT`.
- [ ] `CheckDone` avant `RenderUnit`.

---

## 11. Résultat de la campagne

| Fait | Statut | Preuve |
|---|---|---|
| deck 8+4 | Prouvé | S1/S2/S5 |
| format TOML | Prouvé | S5 |
| sauvegarde locale | Prouvé | S1/S4 |
| sélection | Prouvé | S1/S4 |
| écran de deck | Prouvé | S2/S4 |
| 8 `3DUnit` layer 5 | Prouvé | S2 |
| caméra UI mask 32 | Prouvé | S2 |
| config 3D UI | Prouvé | S2 |
| Hangar = RGameMenuScene | Prouvé | S2/catalogue |
| `UnitPreviewRT` | Prouvé | S3 |
| chargement d'unité | Prouvé | S1/S4 |
| pool 3D | Prouvé | S1/S4 |
| formule FOV exacte | Prouvé | S4 (`_dis_ups_calcview.txt`, constante `57,29578`) |
| repli deck vide | Prouvé | S4 (IL `ClientDeckSelector.GetSelectedDeck`) |
| layout des 8 slots | Prouvé | S2 `GlobalConfigDefinition.asset._deckConfiguration._deck` |
| format hex | Prouvé | S4 `Deck.ToHexString` / `LoadFromHexString` |
| `RenderContextId` | Prouvé | S4 `GetInstanceID` + `TryGetPreviewInstanceIndex` |
| assignation `UnitPreviewRT` | Prouvé | S2 (prefabs + scène, sérialisé) |
| comportement par méthode | Prouvé/Contrat | [`fonctions/`](fonctions/README.md) |

---

## 12. Voir aussi

- Sources : [00_sources_et_preuves.md](00_sources_et_preuves.md)
- Pièges : [13_pieges_et_limites.md](13_pieges_et_limites.md)
- Outils : [`../ui_menus/10_outils.md`](../ui_menus/10_outils.md)