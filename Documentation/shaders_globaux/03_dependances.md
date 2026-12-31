# 03 — Dépendances

**But** : lister ce dont dépend l'analyse et la reproduction d'un shader, avec
la version/limite de chaque dépendance.

**Niveau** : **prouvé** (fichiers présents, en-têtes de scripts, versions dans
les assets).

---

## 1. Dépendances d'analyse

| Dépendance | Rôle | Où | Contrainte |
|---|---|---|---|
| `UnityPy` | ouvre les bundles, lit `Shader`/`Material`/`Texture2D` | Python | `1.25.4` installé ; éviter les `MonoBehaviour` sur le bundle `2fa2` (1,1 Go, crash) |
| `lz4` (via UnityPy) | décompresse le blob du `Shader` | Python | le blob est **LZ4**, pas gzip |
| `d3dcompiler_47.dll` | `D3DDisassemble` du DXBC | Windows | présent avec DirectX ; pas d'équivalent Linux |
| export AssetRipper | noms, `Properties`, états de passe | `unity/ripped_2026_2_0_0` | contient **uniquement** des dumps |
| bundles Addressables | code réel (DXBC) | `StreamingAssets/aa` | deux builds, binaires identiques |
| `catalog.json` | résolution adresse ↔ GUID | `StreamingAssets/aa` | nécessaire pour retrouver un bundle |

Scripts de référence (`serveur/analysis/`) :

| Script | Entrée | Sortie |
|---|---|---|
| `_ui_shader_inventory.py` | bundles + export | `_ui_shaders_meta.json`, `_ui_materials_props.json` |
| `_ui_shader_disasm.py` | `Shader` + blob | `_ui_shader_asm_index.json`, `_ui_shader_asm_annotated/*.asm` |
| `_ui_ssu_param_blobs.py` | SSU | layouts de cbuffers SSU |
| `_ui_material_values.py` | matériaux | `_ui_material_values.json` |
| `shader_remap.py` | export + paquet HDRP | remap `m_Shader` des matériaux |
| `material_props_by_shader.py` | export | rapport de compatibilité des propriétés |

---

## 2. Dépendances de rendu (runtime)

| Dépendance | Version / valeur | Conséquence |
|---|---|---|
| Unity | `2022.3.40f1` (retail) | format des assets et des shaders |
| HDRP | paquet du build retail ; reconstruction en `17.6.0` | un shader HDRP retail ne compile pas tel quel en 17.6 |
| API graphique | **D3D11** | DXBC uniquement ; pas de SPIR-V/Metal |
| Shader model | SM 4.x/5.x | instructions et registres bornés |
| TextMeshPro | paquet TMP | `TextMeshPro/Distance Field*` non modifiables sans casser le SDF |
| VFX Graph | paquet VFX | `Hidden/VFX/*` régénérés par le graphe |
| Sprite Shaders Ultimate | asset tiers | 70 sous-programmes, modules par mots-clés |
| RichFX (`InanEvin`) | asset tiers | post-process, `Hidden/InanEvin/RichFX/*` |
| Graphy | asset tiers (debug) | `Graphy/Graph *`, hors rendu de jeu |

---

## 3. Dépendances entre familles

```text
UI  ──► HDRP (HDCanvasSubTarget, HDUnlitSubTarget)
Fog ──► HDRP (full-screen pass) + compute
RichFX ──► HDRP (custom pass volume)
VFX Graph ──► HDRP (lit/unlit particles)
TMP / SSU ──► pipeline UI (canvas), indépendant de HDRP sauf blending
```

Une famille ne se reproduit donc pas « seule » : le **pipeline hôte** impose
les états de rendu et les cbuffers globaux (`ShaderVariablesGlobal`).

---

## 4. Ce qui n'est pas une dépendance

- **`RGame.dll`** : aucune logique de shader, seulement des appels de matériau.
- **Le réseau / backend** : aucun shader n'est téléchargé à l'exécution ; tout
  est dans les bundles.
- **`fuzzylogicai.dll`** : sans rapport (IA), souvent cité à tort.

---

## 5. Voir aussi

- [01_cartographie_stack.md](01_cartographie_stack.md)
- [05_contraintes.md](05_contraintes.md)
- [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md) § « Fichiers d'analyse associés »