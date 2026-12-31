# 06 — Recettes : reproduire n'importe quel shader

**But** : une procédure unique qui marche pour **les 729 shaders**, plus les
cinq cas particuliers de famille. Chaque étape indique la preuve attendue.

**Niveau** : **prouvé** pour les étapes 1 à 6 (structure des bundles, table du
blob, désassemblage) ; **reconstruction** pour la réécriture HLSL.

---

## 1. Prérequis

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -c "import UnityPy, lz4; print(UnityPy.__version__)"   # 1.25.4
Test-Path C:\Windows\System32\d3dcompiler_47.dll              # True
```

Sources :

- export : `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets`
- bundles : `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa`

---

## 2. Recette générique (8 étapes)

### Étape 1 — Partir du matériau, jamais du nom seul

```powershell
Select-String -Path Assets\**\*.mat -Pattern 'm_Shader'
```

On obtient `{fileID: 4800000, guid: <guid>, type: 3}`. Le `guid` est celui de
l'export.

### Étape 2 — GUID → nom du shader

```powershell
Select-String -Path Assets\**\*.shader.meta -Pattern '<guid>'
# puis ouvrir le .shader voisin et lire :  Shader "Nom/Exact"
```

### Étape 3 — Nom → shader du bundle

Charger les objets `Shader` des bundles et garder ceux dont `m_ParsedForm`
porte ce nom. **Ne pas** filtrer par nom avant d'avoir vérifié les passes :
53 objets s'appellent `HDRP/Lit`.

### Étape 4 — Passes et blobs

Pour chaque passe utile :

```text
m_BlobIndex        -> index dans la table du blob
m_State            -> blend, ZTest, stencil, culling
m_CommonParameters -> noms/offsets des cbuffers, textures, samplers
```

### Étape 5 — Décompresser le blob

```python
import lz4.block, struct
raw = lz4.block.decompress(compressed, uncompressed_size=decompressed_len)
count = struct.unpack_from('<I', raw, 0)[0]
entries = []
for i in range(count):
    off, size, _pad = struct.unpack_from('<III', raw, 4 + 12 * i)
    entries.append((off, size))
# chaque entrée commence par 'DXBC' (sinon : blob de paramètres)
```

C'est exactement la structure décrite par
`serveur/analysis/_ui_shader_disasm.py` (`parse_blob_table`, `entry_dxbc`).

### Étape 6 — Désassembler

```python
# squelette : D3DDisassemble via ctypes (d3dcompiler_47.dll)
asm = D3DDisassemble(dxbc_bytes)          # -> texte SM4/SM5
```

Puis annoter `cbN[i]` avec `m_CommonParameters` : `cb1[2].xyz` devient
`_BaseColor.xyz`.

### Étape 7 — Choisir la stratégie de reproduction

| Ce que dit l'étape 3 | Aller à |
|---|---|
| `HDRP/*`, `Hidden/HDRP/*` | §4.1 |
| `Hidden/Core/*`, `Hidden/*/FallbackError` | §4.2 |
| `Hidden/VFX/*` | §4.5 |
| `Shader Graphs/*` | §4.4 |
| `Hidden/InanEvin/RichFX/*` | [`../richfx/`](../richfx/README.md) |
| `FogOfWar/*`, `VolumetricWarFog*` | [`../fog_of_war/annexes/`](../fog_of_war/annexes/shaders_et_kernels.md) |
| `Sprite Shaders Ultimate/*`, `TextMeshPro/*`, `UI/Glow`, `SG_Ui*` | [`../ui_menus/shaders/`](../ui_menus/shaders/README.md) |
| autre | §4.3 |

### Étape 8 — Valider

Voir §5.

---

## 3. Squelette de code complet

```python
"""Extrait le DXBC d'un shader d'un bundle Addressables.
Squelette d'apres _ui_shader_disasm.py (meme structure de blob)."""
import UnityPy, lz4.block, struct

def dxbc_of_shader(bundle_path: str, shader_name: str):
    env = UnityPy.load(bundle_path)
    for obj in env.objects:
        if obj.type.name != 'Shader':
            continue
        d = obj.read()
        pf = getattr(d, 'm_ParsedForm', None)
        if not pf or getattr(pf, 'm_Name', '') != shader_name:
            continue
        blob = bytes(d.compressedBlob or b'')
        raw = lz4.block.decompress(blob, uncompressed_size=d.decompressedSize)
        count = struct.unpack_from('<I', raw, 0)[0]
        for i in range(count):
            off, size, _ = struct.unpack_from('<III', raw, 4 + 12 * i)
            chunk = raw[off:off + size]
            k = chunk.find(b'DXBC')
            if k >= 0:
                yield shader_name, i, chunk[k:]
```

> Les noms d'attributs UnityPy varient selon la version : vérifier
> `compressedBlob` / `decompressedSize` sur votre installation avant de vous y
> fier. Le principe (LZ4 + table 12 octets) est, lui, prouvé.

---

## 4. Recettes par famille

### 4.1 Shaders HDRP (paquet)

**Ne pas réécrire.** Ils appartiennent au paquet et changent avec sa version.

1. identifier le nom (`HDRP/Lit`, `HDRP/Unlit`, `HDRP/Decal`, `HDRP/TerrainLit`) ;
2. remapper les matériaux : `python shader_remap.py --assets ... --apply` ;
3. vérifier les propriétés : `python material_props_by_shader.py --assets ...` ;
4. si une famille utilise `_MainTex` comme albedo, dupliquer en `_BaseColorMap`.

**Preuve du besoin** : AssetRipper exporte 53 copies de `HDRP/Lit`, une par
variante de bundle, et les 213 matériaux HDRP/Lit pointent vers ces copies.

### 4.2 Fallbacks (magenta)

`Hidden/Core/FallbackError`, `Hidden/HDRP/FallbackError`,
`Hidden/Shader Graph/FallbackError` : ce sont les shaders d'erreur du moteur.
Ils s'affichent quand un shader manque.

**Recette** : rien à reproduire. Si vous les voyez en jeu, c'est qu'un shader
ou une variante n'a pas été chargé — corriger la cause.

### 4.3 Shader projet (HLSL)

1. extraire le DXBC (§2) et le désassembler ;
2. relever les cbuffers par étape (vertex vs fragment) ;
3. réécrire en HLSL en conservant **les mêmes slots et sémantiques** ;
4. conserver l'état de passe (`m_State`) tel quel ;
5. valider avec §5.

Gabarit :

```hlsl
// Recette : structure deduite du DXBC, corps reecrit.
CBUFFER_START(UnityPerMaterial)
    float4 _BaseColor;
    float  _Intensity;
CBUFFER_END

TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);

float4 Frag(Varyings i) : SV_Target
{
    float4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * _BaseColor;
    return float4(c.rgb * _Intensity, c.a);
}
```

> Le nom `UnityPerMaterial` est celui du cbuffer HDRP associé à `cb1` dans les
> shaders UI mesurés ; vérifier le vôtre dans `m_CommonParameters` avant de
> copier.

### 4.4 Shader Graph projet

1. le shader compilé ne se réécrit pas : il se **régénère** ;
2. reconstruire le graphe (nœuds déduits du DXBC et des propriétés) ;
3. si le graphe d'origine est absent, livrer un HLSL équivalent (§4.3) et
   conserver les noms de propriétés pour ne pas casser les matériaux.

### 4.5 VFX Graph

1. le shader `Hidden/VFX/<asset>/<system>/Output Particle *` est une **sortie
   de compilation** ;
2. reconstruire l'asset VFX Graph (systèmes, spawn, output) ;
3. les propriétés de matériau visibles sont listées dans
   [`../vfx/08_materiaux_et_shader_properties.md`](../vfx/08_materiaux_et_shader_properties.md).

**Ne jamais** éditer le `.shader` généré : il est écrasé à la recompilation.

### 4.6 UI, TMP, SSU, RichFX, Fog

Ces familles ont déjà leur recette complète ; ce domaine ne la duplique pas :

| Famille | Recette |
|---|---|
| `SG_UiBlur`, `SG_UIHologram`, `SG_UI_Portrait`, `SG_UiMinimap`, `UI/Glow`, SSU, TMP | [`../ui_menus/shaders/10_recettes_hlsl_et_shadergraph.md`](../ui_menus/shaders/10_recettes_hlsl_et_shadergraph.md) |
| RichFX (bloom, blur, glitch) | [`../richfx/02_bloom_et_streaks.md`](../richfx/02_bloom_et_streaks.md) … [`05`](../richfx/05_glitch_et_cadrage.md) |
| Fog of War | [`../fog_of_war/06_recettes.md`](../fog_of_war/06_recettes.md) |

---

## 5. Protocole de validation

| Étape | Contrôle | Échec typique |
|---|---|---|
| 1 | le shader se compile sans erreur | cbuffer dupliqué, sémantique manquante |
| 2 | le matériau affiche les mêmes valeurs | propriété renommée |
| 3 | comparaison d'écran avec le retail | blend ou ZTest différent |
| 4 | les variantes par mots-clés existent | mot-clé absent du shader |
| 5 | pas de magenta | shader non trouvé / variante manquante |

Pour une comparaison stricte : capturer la même caméra, même scène, même
résolution ; comparer les histogrammes avant/après.

---

## 6. Voir aussi

- [07_inventaire_export.md](07_inventaire_export.md) — quel shader, quelle famille
- [08_pieges_et_limites.md](08_pieges_et_limites.md) — erreurs à ne pas refaire
- [09_verifications.md](09_verifications.md) — rejouer les mesures