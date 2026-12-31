# 02 — Flux d'exécution (du matériau au pixel)

**But** : décrire l'ordre exact dans lequel un shader est choisi, compilé,
varié et exécuté — côté éditeur (analyse) et côté jeu (runtime).

**Niveau** : **prouvé** pour la structure (`m_ParsedForm`, `m_BlobIndex`,
`m_CommonParameters`, `m_ValidKeywords`) ; **reconstruction** pour les étapes
GPU internes au pipeline HDRP.

---

## 1. Chaîne d'analyse (ce que fait l'outillage)

```text
1. Matériau (.mat)
     m_Shader: {guid}            ─────────────► 2
2. Export .shader.meta
     guid -> nom du shader       ─────────────► 3
3. Bundle Addressables
     objet Shader (m_ParsedForm) ─────────────► 4
4. Passes
     m_BlobIndex + m_State       ─────────────► 5
5. Blob LZ4 décompressé
     table (offset, taille, 0)   ─────────────► 6
6. Entrée = DXBC
     D3DDisassemble              ─────────────► 7
7. .asm annoté
     cbN[i] nommé via m_CommonParameters
```

Chaque flèche est une étape vérifiable et rejouable ([06](06_recettes.md)).

### 1.1 Pourquoi passer par le nom

Les GUID d'export ne correspondent pas aux GUID du paquet HDRP : AssetRipper
duplique chaque variante de bundle en un shader distinct (`HDRP_Lit.shader`,
`HDRP_Lit_0.shader` … `HDRP_Lit_51.shader`, tous nommés `HDRP/Lit`). Le **nom**
est le seul identifiant stable pour relier export et paquet — c'est la méthode
de `serveur/analysis/shader_remap.py`.

---

## 2. Chaîne runtime (ce que fait le jeu)

```text
Matériau instancié (Renderer)
  └─ HDRP sélectionne le ShaderPass
       ├─ mots-clés du matériau (m_ValidKeywords)
       ├─ variante de pipeline (qualité, platform)
       └─ état de passe (blend/ZTest/stencil/cull)
            └─ draw call
                 ├─ vertex  : transformation, skinning, VFX Graph
                 ├─ fragment: éclairage, textures, bruit, UI
                 └─ custom pass (BlurCustomPass, FogOfWar, post-process)
```

| Étape runtime | Détermine | Source documentaire |
|---|---|---|
| Sélection de passe | quelle passe HDRP s'exécute | [`../HDRP/06`](../HDRP/06_hdrp_et_rendu.md) §5 |
| Variantes par mots-clés | quelle branche du shader | `m_ValidKeywords` du matériau |
| État de rendu | transparence, profondeur, stencil | `m_State` de la passe |
| Custom passes | flou, fog, post-process | [`../ui_menus/shaders/01`](../ui_menus/shaders/01_pipeline_et_compositing.md) |

---

## 3. Ordre de résolution d'un nom

Quand deux shaders portent le même nom (cas général), l'ordre à appliquer est :

1. le **matériau** donne le GUID d'export ;
2. le `.shader.meta` de l'export donne le **nom** ;
3. le paquet cible (HDRP, TMP, SSU) est cherché par ce **nom** ;
4. s'il existe, on remappe ; sinon (Shader Graph retail), on garde le shader du
   bundle et on applique [06](06_recettes.md) §4.4.

`material_props_by_shader.py` ajoute un critère de sûreté : un remap vers
`HDRP/Lit` n'est sans perte que si les **noms de propriétés** coïncident ; les
familles qui utilisent `_MainTex` comme albedo doivent être dupliquées en
`_BaseColorMap`.

---

## 4. Cas des shaders générés

| Générateur | Ce qui est exécuté | Ce qu'on modifie réellement |
|---|---|---|
| VFX Graph | `Hidden/VFX/<asset>/<system>/Output Particle *` | l'asset **VFX Graph** (pas le shader) |
| Shader Graph | passes générées par le sous-graphe | le **`.shadergraph`** ou sa recette HLSL |
| TextMeshPro | `TextMeshPro/Distance Field*` | le matériau et l'atlas SDF |
| Sprite Shaders Ultimate | `Sprite Shaders Ultimate/*` | les modules activés du matériau |

Conséquence : pour ces familles, « reproduire le shader » signifie
**reconstruire la source**, pas réécrire le DXBC ([06](06_recettes.md) §4.5).

---

## 5. Ordre des passes observé (UI, pour référence)

Le domaine UI a mesuré, par famille, le nombre de passes et l'état appliqué :

| Famille | Passes utiles | Mélange |
|---|---:|---|
| `SG_UiBlur`, `SG_UiMinimap` | 5 (0–4) | `_SrcBlend`/`_DstBlend` sur `ForwardOnly` |
| `SG_UIHologram`, `SG_UI_Portrait` | 1 (`Default`) | SrcAlpha / OneMinusSrcAlpha |
| `UI/Glow`, SSU | 1 (`Default`) | SrcAlpha / OneMinusSrcAlpha ou One |

Détail et valeurs : [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md).

---

## 6. Voir aussi

- [01_cartographie_stack.md](01_cartographie_stack.md) — les couches
- [03_dependances.md](03_dependances.md) — outils nécessaires
- [06_recettes.md](06_recettes.md) — la procédure complète