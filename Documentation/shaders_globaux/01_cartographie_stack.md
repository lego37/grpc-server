# 01 — Cartographie de la pile shader

**But** : situer chaque couche qui intervient entre « un matériau dans un
prefab » et « des pixels à l'écran », et dire ce que chaque couche permet — ou
non — de récupérer.

**Niveau** : **prouvé** (fichiers, tailles, marqueur d'export, structure des
bundles telle que lue par les scripts d'analyse).

---

## 1. Les couches

```text
[1] AssetRipper 2026  ->  Assets/**/*.shader            dump "DummyShaderTextExporter"
[2] Bundles Addressables -> objet Shader                m_ParsedForm + blob LZ4
[3] Blob décompressé    ->  table 12 octets/entrée      (offset, taille, 0)
[4] Entrée              ->  programme DXBC | paramètres
[5] DXBC                ->  SM 4.x/5.x, D3D11
[6] Paquet HDRP / TMP / SSU / VFX Graph  ->  shaders réels non-joués
```

| Couche | Ce qu'elle contient | Ce qu'on peut en tirer | Ce qu'elle ne contient **pas** |
|---|---|---|---|
| [1] Export | `Shader "Nom"`, `Properties`, `SubShader`/`Pass` (états), et un corps **synthétisé** | noms exacts, propriétés, blends, `ZTest`, stencil, mots-clés déclarés | **aucun HLSL d'origine** (729/729 dumps) |
| [2] Bundle | objet `Shader` complet : `m_ParsedForm`, passes, `m_BlobIndex`, `m_CommonParameters` | correspondance passe ↔ blob, noms de cbuffers/textures/samplers | source HLSL (seulement du bytecode) |
| [3] Blob | table d'entrées de 12 octets `(offset, taille, 0)` | découpage exact des programmes | sémantique de haut niveau |
| [4] Entrée | programme DXBC ou blob de paramètres | code assembleur désassemblable | noms de variables (sauf via [2]) |
| [5] DXBC | instructions SM4/SM5 | **l'algorithme réel** | portable hors D3D11 |
| [6] Paquets | shaders génériques fournis par Unity/HDRP | comportement documenté par l'éditeur | le code custom du jeu |

---

## 2. Pourquoi l'export est inutilisable comme source

Tous les `.shader` exportés contiennent `DummyShaderTextExporter`. Le dumper
**remplace** le corps par un passage générique, qui ne correspond pas au
shader annoncé. Exemple réel (`TMP_SDF Overlay.shader`) :

```hlsl
//DummyShaderTextExporter
SubShader{
  Pass {
    HLSLPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    float4 frag(Fragment_Stage_Input input) : SV_TARGET
    {
        return _MainTex.Sample(sampler_MainTex, input.uv.xy);
    }
    ENDHLSL
  }
}
```

Autrement dit : le fichier **compile**, mais il ne fait pas ce que le shader
d'origine faisait. C'est le piège le plus coûteux du domaine
([08](08_pieges_et_limites.md) §3).

Conséquences :

- un fichier de **35 Ko** (`Sprite Shaders Ultimate/Additive GUI SSU`) reste un
  dump : la taille vient des `Properties` et des passes ;
- les 304 fichiers > 800 octets ne sont **pas** plus « réels » que les 425
  autres ;
- conclure « ce shader est simple » depuis la taille du dump est une erreur
  déjà payée ([08](08_pieges_et_limites.md) §2).

---

## 3. Ce que contient réellement un bundle

D'après `serveur/analysis/_ui_shader_disasm.py` (en-tête du script) :

```text
Shader (objet Unity)
 ├─ m_ParsedForm
 │   ├─ m_SubShaders[].m_Passes[]
 │   │    ├─ m_BlobIndex        -> entrée du blob
 │   │    ├─ m_State            -> blend, ZTest, stencil, culling
 │   │    └─ m_CommonParameters -> cbuffers, textures, samplers (noms + offsets)
 │   └─ m_KeywordNames / m_ValidKeywords
 └─ blob LZ4
      └─ décompressé : count, puis count × (offset u32, taille u32, 0)
           ├─ DXBC (programme vertex/pixel/compute…)
           └─ parameter blob (layouts)
```

C'est cette structure qui rend la récupération possible : `m_BlobIndex` relie
une passe à un programme, et `m_CommonParameters` donne les **noms** des
registres, donc l'algorithme devient lisible.

---

## 4. Où chaque famille est documentée

| Famille | Fiche de référence | Nature |
|---|---|---|
| UI (SG_Ui*, `UI/Glow`, SSU, TMP) | [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md) | DXBC annoté, valeurs, recettes HLSL |
| Fog of War | [`../fog_of_war/annexes/shaders_et_kernels.md`](../fog_of_war/annexes/shaders_et_kernels.md) | full-screen pass + compute |
| RichFX | [`../richfx/README.md`](../richfx/README.md) | post-process (bloom, blur, glitch) |
| VFX Graph | [`../vfx/08_materiaux_et_shader_properties.md`](../vfx/08_materiaux_et_shader_properties.md) | shaders générés, propriétés de matériaux |
| HDRP | [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) | pipeline, volumes, custom passes |
| Paquets (Graphy, Autodesk) | [`../packages/04_packages_utilises.md`](../packages/04_packages_utilises.md) | usage réel des paquets |

Les familles sans fiche dédiée (Shader Graph projet, HLSL projet, fallbacks)
sont traitées par la recette générique de [06](06_recettes.md).

---

## 5. Point d'entrée matériau

Un shader ne se choisit jamais seul : c'est un **matériau** qui le référence.

```yaml
# Assets/.../MonMateriau.mat (extrait)
Material:
  m_Shader: {fileID: 4800000, guid: <guid shader>, type: 3}
  m_SavedProperties:
    m_Floats: { _Intensity: 2.5 }      # valeurs par matériau
    m_TexEnvs: { _MainTex: {m_Texture: {guid: ...}} }
  m_ValidKeywords: [ _ALPHATEST_ON ]    # variantes actives
```

Chaîne : `m_Shader.guid` → nom du shader (via l'export) → objet `Shader` du
bundle → passes → DXBC. Détail : [02_flux_execution.md](02_flux_execution.md).

---

## 6. Voir aussi

- [02_flux_execution.md](02_flux_execution.md) — trajet complet
- [07_inventaire_export.md](07_inventaire_export.md) — les 540 noms classés
- [`../ui_menus/shaders/01_pipeline_et_compositing.md`](../ui_menus/shaders/01_pipeline_et_compositing.md) — caméras et custom passes