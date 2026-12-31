# 00 — Sources, outils et conventions

**Rôle** : dire **exactement** d'où vient chaque affirmation.

---

## 1. Sources

| Source | Contenu | Chemin |
|---|---|---|
| `GameAssembly.dll` | code IL2CPP `37822` | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll` |
| `il2cpp.json` | `addressMap` : méthodes, `MethodInfo`, `TypeInfo` | `serveur/Il2CppInspector_output/il2cpp.json` |
| `names_index.tsv` | RVA + signatures | `serveur/analysis/names_index.tsv` |
| `DiffableCs/RGame/Uncapped/FogOfWar/` | champs + offsets du Fog of War | `work/DiffableCs/` |
| `DiffableCs/RGame/Uncapped/Minimap*.cs` | minimap | `work/DiffableCs/` |
| `DiffableCs/VolumetricWarFogRuntime/` | plugin LQT (Tencent) | `work/DiffableCs/` |
| Export Unity | scènes, matériaux, shaders (factices `Dummy`) | `unity/ripped_2026_2_0_0/ExportedProject/Assets` |
| Bundles Addressables | compute shaders **réels** (interface + DXBC) | `Battle Aces_Data/StreamingAssets/aa/StandaloneWindows64/*.bundle` |

Build : [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Outils

| Outil | Usage | Emplacement |
|---|---|---|
| `il2cpp_disasm.py` | désassemblage managé annoté | `serveur/analysis/` |
| `_dis_fixed.py` | désassemblage d'une **plage fixe** | `serveur/analysis/` |
| `find_group.py` | adresses de méthodes | `serveur/analysis/` |
| `_fog_types.py` | fige les **33 types** dans `_fog_types.txt` | `serveur/analysis/` (nouveau) |
| `_fog_extract.py` | API (champs/offsets, méthodes) → `_fog_api.txt` | `serveur/analysis/` (nouveau) |
| `_fog_table.py` | table Markdown de la cartographie | `serveur/analysis/` (nouveau) |
| `_fog_u8.py` | convertit les preuves UTF-16 en `.u8.*` | `serveur/analysis/` (nouveau) |
| `_fog_shaders.py` | extrait l'interface des compute shaders des bundles (`UnityPy`) | `serveur/analysis/` (nouveau) |
| `_fog_shader_cbuffers.py` | extrait les constant buffers des compute shaders | `serveur/analysis/` (nouveau) |
| `_audit_roadmap_types.py --types-file` | audit de couverture | `serveur/analysis/` |

### 2.1 Découpage du lot

Il n'y a pas de namespace unique : `Uncapped.FogOfWar`, `Uncapped`, `LQT`,
`GamePb`. `_fog_types.py` applique une règle **explicite** : fichiers
`FogOfWar/*.cs`, `Minimap*.cs`, `ArmyMinimapColors.cs`,
`VolumetricWarFogRuntime/LQT/*.cs`, `FogOfWarQuality.cs`,
`DebugModifyFogOfWarCommand.cs` (Uncapped + GamePb), plus 5 types imbriqués
(`FoWUnitData`, `GpuFootprint`, `SGParam`, `SGParamType`, `SimProfileId`).

Résultat : **33 types** (le lot en estimait 9). Le périmètre réel couvre le
Fog of War, la minimap **et** le plugin volumétrique qu'ils pilotent.

---

## 3. Conventions

- `VA = 0x180000000 + RVA`.
- Les shaders sont désignés par leurs **noms de propriété** (`MaskTextureId`,
  `_BlurAmount`, `GAUSSIAN3`, ...) résolus au runtime par `Shader.PropertyToID`.
- Les textures sont des `RenderTexture`/`RTHandle` HDRP ; les buffers sont des
  `ComputeBuffer`.
- **prouvé / observé / inféré / reconstruction** : voir README §5. Aucune
  affirmation « inférée ».

---

## 4. Artefacts de travail

| Fichier | Contenu | Commande |
|---|---|---|
| `_fog_types.txt` | 33 types | `python -u _fog_types.py` |
| `_fog_api.txt` / `.u8.txt` | API | `python -u _fog_extract.py > _fog_api.txt` |
| `_fog_table.md` / `.u8.md` | table | `python -u _fog_table.py` |
| `_dis_fog_core.txt` | `FogOfWarManager.Init/ProcessUpdate/...` | `python -u il2cpp_disasm.py 0x183D9E680 0x183DA0B00 0x183DA0BA0 0x183DA1170 0x183DA12A0 0x183D9FE70 0x183D9FE60 0x18371D710` |
| `_dis_fog_vis.txt` | `VisibilityRendererCompute`, `FogOfWarOverlayPass`, `Blur` | `python -u il2cpp_disasm.py 0x183DA37B0 0x183DA3D10 0x183DA3F50 0x183DA3CF0 0x18345A6C0 0x183DA2050 0x183DA1AF0 0x183D9E150` |
| `_dis_fog_minimap.txt` | `MinimapManager`, `MinimapRenderer` | `python -u il2cpp_disasm.py 0x183B4CB80 0x183B4E9C0 0x183B4EFC0 0x183B4ECE0 0x183B51B00 0x183B52080 0x183B52580` |
| `_dis_fog_vol.txt` | plugin `VolumetricFogOfWar` | `python -u il2cpp_disasm.py 0x1854A0430 0x1854A0200 0x18549FC00 0x18549FD90 0x18549BD40 0x18549B0E0 0x1854915B0` |
| `_fog_shaders.json` / `_fog_shaders.md` | interface des compute shaders | `python -u _fog_shaders.py` |
| `_fog_shader_cbuffers.md` | constant buffers | `python -u _fog_shader_cbuffers.py` |

---

## 5. Voir aussi

- [`01_cartographie_stack.md`](01_cartographie_stack.md)
- [`08_verifications.md`](08_verifications.md)