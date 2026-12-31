# 05 — Contraintes

**But** : lister les limites dures qui s'appliquent à **tous** les shaders du
build, et la conséquence pratique de chacune.

**Niveau** : **prouvé** (mesures, en-têtes de scripts, structure des bundles).

---

## 1. Contraintes de plateforme

| Contrainte | Valeur | Conséquence |
|---|---|---|
| API graphique | **Direct3D 11** | le code récupéré est du **DXBC** ; non portable tel quel en SPIR-V/Metal |
| Shader model | SM 4.x/5.x | registres `cbN`, `tN`, `sN` bornés |
| Désassemblage | `D3DDisassemble` (`d3dcompiler_47.dll`) | outil Windows uniquement |
| Unity retail | `2022.3.40f1` | les shaders ciblent ce pipeline |
| Reconstruction | HDRP `17.6.0` (Unity 6) | un shader HDRP retail ne compile pas tel quel |

---

## 2. Contraintes de récupération

| Contrainte | Preuve | Conséquence |
|---|---|---|
| **729 / 729** `.shader` exportés sont des dumps | marqueur `DummyShaderTextExporter` dans chaque fichier | aucun HLSL **d'origine** dans l'export (corps synthétisé) |
| La taille ne prouve rien | 304 dumps > 800 octets (jusqu'à 35 Ko) | ne pas trier par taille |
| Les noms sont dupliqués | 53 × `HDRP/Lit`, 63 noms HDRP | toujours vérifier le contenu, pas le nom |
| Le code est en **bytecode** | blob LZ4 → DXBC | pas de source, seulement de l'assembleur |
| Les noms de registres viennent de `m_CommonParameters` | [`03`](03_dependances.md) | sans lui, `cb0[3].x` reste anonyme |
| Certains bundles font 1,1 Go | `2fa2` | UnityPy crashe sur les `MonoBehaviour` : ne lire que `Shader`/`Material`/`Texture2D` |

---

## 3. Contraintes de reproduction

| Contrainte | Conséquence |
|---|---|
| Les cbuffers globaux HDRP (`ShaderVariablesGlobal`) ne sont pas modifiables | un shader reconstruit doit **lire** les mêmes slots |
| Le layout d'un cbuffer est **par étape** (vertex ≠ fragment) | ne jamais fusionner les deux tables |
| Les mots-clés déterminent la variante compilée | un mot-clé inconnu n'ajoute pas de branche |
| TMP dépend d'un atlas SDF | réécrire le shader casse les glyphes |
| Les shaders VFX Graph sont générés | le shader n'est pas la source |
| Un shader de paquet (HDRP) n'est pas modifiable | on le **paramètre** via le matériau |

---

## 4. Contraintes d'assets

| Contrainte | Preuve | Conséquence |
|---|---|---|
| Textures résolues par le matériau, pas par leur nom | `_Hologram_Noise` = `scanline_distorted.png` (GUID 2022 `31a687e3…`, catalogue `60dca22f…`) | ne pas conclure « absente » depuis un scan de nom |
| 3 GUID UI = RenderTextures runtime | `ui_menus/07` §3.2 | à créer par code |
| Certains matériaux pointent vers des entrées non extraites | export incomplet | passer par le catalogue |

---

## 5. Ce qui n'est **pas** une contrainte

- La licence des shaders : ils sont dans le build livré ; la reproduction est
  une réécriture, pas une copie ([06](06_recettes.md) §4.3).
- Le réseau : aucun shader n'est téléchargé à l'exécution.
- Le déterminisme de simulation : sans rapport avec le rendu.

---

## 6. Voir aussi

- [03_dependances.md](03_dependances.md)
- [08_pieges_et_limites.md](08_pieges_et_limites.md)
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) §10