# 00 — Sources, outils et preuves

**Rôle** : dire exactement d'où vient chaque affirmation cosmétique, comment la
revérifier, et pourquoi les ébauches existantes ne sont pas une source.

---

## 1. Les cinq sources

| # | Source | Chemin | Ce qu'on y trouve | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `E:\Battle Aces (Beta)\work\DiffableCs\` | classes, champs, offsets, signatures | corps souvent vides (`cpp2il`) |
| S2 | Export Unity 2026 | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\` | prefabs, scènes, `CosmeticDefinition`, tables, RT | aplati ; `SerializeReference` en `references.RefIds` |
| S3 | Bundles Addressables | `...\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\` | RT et assets absents de S2 | noms = hash ; lecture ciblée |
| S4 | Désassemblage natif | `GameAssembly.dll` + `names_index.tsv` + `il2cpp.json` | vrai corps des méthodes | pas de noms de variables |
| S5 | Profil réel + proto | `gameconfig-localuser.toml`, `CommonPb.CosmeticLoadout` | format réseau, slots | profil local ne contient pas les cosmétiques |

Le dump IL managé (`asm_tool`) est une sixième source.

---

## 2. Outils réutilisables

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis\`.

| Outil | Usage | Exemple |
|---|---|---|
| `asm_tool dump` | IL managé (Cecil) | `asm_tool.exe dump uint32_test\RGame.dll Cosmetics EquipCosmeticAsset` |
| `il2cpp_disasm.py` | désassemblage natif annoté | `python -u il2cpp_disasm.py 0x183CBF9F0` |
| `_il2cpp_type_refs.py` | qui référence un `TypeInfo` | `python -u _il2cpp_type_refs.py CosmeticDefinition` |
| `unity_bindy_dump.py` | liaisons Bindy | `--path Cosmetics` |
| `_ui_rendertextures.py` | RenderTextures des bundles | `--filter Cosmetic --refs` |
| `_ui_showuiobject_refs.py` | qui ouvre quel `UIPrefabType` | `12 53 54` |
| `_check_ui_links.py` | liens relatifs des docs | `--root cosmetiques` |

Sondes ponctuelles (dans `%TEMP%\opencode\`) : `sig.py`, `scanfields.py`,
`showcomp.py`, `show_by_id.py`, `splitdis.py`, `cosmo_tables.py`,
`cosmo_items.py`. Elles ne sont pas versionnées ; les recréer si besoin.

### 2.1 Adresse native

`VA = 0x180000000 + RVA`. Exemple : `Cosmetics.TryGetEquippedCosmetic` RVA
`3cbf9f0` → VA `0x183CBF9F0`.

### 2.2 Lire une `CosmeticDefinition`

Les `SerializeReference` sont dans le même fichier, sous `references.RefIds` :

```yaml
Metadata:
- rid: 68171174539690003
references:
  RefIds:
  - rid: 68171174539690003
    type: {class: CosmeticItemArmyColorsReference, ns: Uncapped, asm: RGame}
    data:
      ArmyColors: {fileID: 11400000, guid: ..., type: 2}
```

---

## 3. Preuves des faits majeurs

| Fait | Preuve | Où |
|---|---|---|
| 12 labels | `CosmeticSlotLabelTable.asset` | S2 |
| 17 slots (1..12 persistés) | `CosmeticSlotTable.asset` | S2 |
| 107 items | `CosmeticItemTable.asset` | S2 |
| 12 slots du loadout | `CommonPb.CosmeticLoadout` (champs 1..12) | S1 |
| mapping proto → slot | `CosmeticLoadout` fields + `ClientGlobalConfigDefinition` slots (1..12) | S1/S2 |
| `Cosmetics` en mémoire | `List<SavedCosmetic> _savedItems` (+0x10), `Changed` (+0x18) | S1 |
| équipement | `Cosmetics.EquipCosmeticAsset` (`0x183CBFCB0`) | S4 |
| réparation | `Cosmetics.TryResetInvalidCosmeticsToDefault` (`0x183CBF5E0`) | S4 |
| chargement profil | `AccountService.LoadProfileData` (`0x183E2CE60`) | S4 |
| sauvegarde | `FrontServerIntegration.SaveCosmetic` (`0x183E40D00`) | S4 |
| loadout 12 champs | `CosmeticsUtils.LoadFromProto` (`0x183CC05B0`), `ToProto` (`0x183CC0940`) | S4 |
| écran de sélection | `SelectCosmeticScreen` id `12`, `SelectCosmeticVM` script `-1984774029` | S2 |
| 4 conteneurs | `_itemContainers` : prefabs `30/28/86/116` | S2 |
| catégorie → conteneur | transformeur `Category->ItemContainersIndex` (7→1, 6→2, 9–12→3) | S2 |
| `Cosmetic3DPreview` | RawImage → `UnitPreviewRT` (`86f2a700…`) | S2 |
| `VideoPreview` | RawImage + `VideoPlayer` → `CosmeticPreviewRT` (`176aff3f…`) | S2 |
| aperçu 3D via Hangar | `SelectArmyColorPreviewUnitVM.UpdateUnitPreview` → `IMenuSceneManager` | S4 |
| couleurs d'armée | `ArmyColorsManager.SetArmyColorCosmetic` (`0x183E59320`) | S4 |
| emotes/sprays | `EmoteSystem`, `SpraySystem`, `UICosmeticAbilities` | S1/S4 |

---

## 4. Ne pas faire confiance aux brouillons

| Brouillon / idée reçue | Réalité | Preuve |
|---|---|---|
| les cosmétiques sont un `ScriptableObject` de loadout | loadout = `List<SavedCosmetic>` + proto serveur | S1/S4 |
| le loadout est dans le TOML local | il est dans `ProfileData.CosmeticLoadout` (serveur) | S1/S5 |
| un slot cosmétique = un enum | `CosmeticSlot` est une **table** (`IntegerElement`) | S1 |
| `CosmeticSlotLabel` est un enum | c'est une table, `Name` en clair | S2 |
| 12 slots = toutes les catégories | il y a 17 slots ; 13–17 (announcer menu, stickers) hors loadout | S2 |
| l'aperçu 3D est un `3DUnit` layer 5 | il passe par le Hangar → `UnitPreviewRT` | S2/S4 |
| la vidéo est un sprite animé | c'est un `VideoPlayer` → `CosmeticPreviewRT` | S2 |
| les couleurs d'armée sont un simple `Color` | `CosmeticArmyColors` (ScriptableObject) + shader params | S1/S2 |
| un cosmétique « s'équipe » en modifiant un asset | on modifie `Cosmetics` puis on envoie un proto | S4 |
| `CosmeticItem.Definition` est dans la table | la table pointe un GUID de `CosmeticDefinition` | S2 |

**Règle** : avant de réutiliser une affirmation d'un brouillon, la retrouver
dans S1–S5 ; sinon la marquer **Inféré**.

---

## 5. Comment revérifier une valeur

### 5.1 Une table

```powershell
cd 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
Get-Content 'CosmeticSlotLabelTable.asset' | Select-String '_id|Name'
Get-Content 'CosmeticSlotTable.asset' | Select-String '_id|Label|DefaultItem'
```

### 5.2 Une définition

```powershell
Get-Content 'RGame\ScriptableObject\CosmeticDefinitions\Portrait\Cosmetic_Portrait_001.asset'
```

### 5.3 Une méthode

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path names_index.tsv -Pattern 'Cosmetics\.EquipCosmeticAsset'
python -u il2cpp_disasm.py 0x183CBFCB0
```

### 5.4 Une RenderTexture

```powershell
python -u _ui_rendertextures.py --filter Cosmetic --refs
```

### 5.5 Le proto

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs\RGame.Generated\CommonPb'
Select-String -Path CosmeticLoadout.cs -Pattern 'FieldNumber|private Cosmetic'
```

---

## 6. Pièges de méthode

| Piège | Conséquence | Correctif |
|---|---|---|
| lire `CosmeticDefinition` sans `references.RefIds` | métadonnées invisibles | lire le bloc `references` |
| confondre GUID export et catalogue | asset introuvable | préciser l'espace |
| croire que `CosmeticSlot` est un enum | code qui ne compile pas | c'est `IntKey<CosmeticSlot>` |
| chercher un fichier `cosmetics.json` | inexistant | profil serveur |
| lire `m_Texture` d'un `RawImage` sans la caméra | RT vide | vérifier `VideoPlayer` / `Render Camera` |
| supposer que l'aperçu 3D est dans le canvas | il est dans le Hangar | `MenuSceneManager.ShowPreview` |
| compter les slots par les labels | 12 labels ≠ 17 slots | `CosmeticSlotTable` |

---

## 7. Documents liés

- [README.md](README.md) — index.
- [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) — Hangar/RT.
- [`../ui_menus/services/03_addressables_et_memoire.md`](../ui_menus/services/03_addressables_et_memoire.md) — Addressables.
- [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md) — RenderTextures.