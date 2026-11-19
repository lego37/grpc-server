# 08 — Pièges et limites

**But** : consigner les erreurs déjà payées sur les shaders, pour qu'aucune
session ne les refasse. Chaque piège a un **correctif** et, quand c'est
possible, la **mesure** qui l'a révélé.

**Niveau** : **prouvé** (mesuré sur l'export et les bundles).

---

## 1. Confondre un nom avec un shader

**Piège** : chercher « `HDRP/Lit` » et prendre la première occurrence.

**Réalité** : 53 fichiers portent ce nom (`HDRP_Lit.shader` … `HDRP_Lit_51.shader`),
un par variante de bundle exportée. Même chose pour les 63 noms HDRP.

**Correctif** : passer par le **matériau** (GUID → nom) puis vérifier les passes
et les propriétés ; ne jamais dédupliquer par nom.

---

## 2. Déduire la complexité d'un shader depuis la taille du dump

**Piège** : « ce fichier fait 35 Ko, donc le shader est gros ».

**Réalité** : **729/729** fichiers sont des dumps ; les plus gros conservent
`Properties` et `SubShader`. `Sprite Shaders Ultimate/Additive GUI SSU` fait
35 Ko de métadonnées et **aucun HLSL d'origine**.

**Correctif** : vérifier la présence de `DummyShaderTextExporter` avant toute
conclusion.

---

## 3. Croire qu'un export « complet » contient le code

**Piège** : ouvrir `SG_ArmyColorMaster.shader`, voir un `frag` qui compile, et
croire que c'est le shader du jeu.

**Réalité** : le dumper écrit un corps **synthétisé** (souvent
`_MainTex.Sample`) ; il compile mais ne fait pas l'effet d'origine. Le code
réel n'existe que dans le bundle, en DXBC.

**Correctif** : [06](06_recettes.md) §2.

---

## 4. Chercher un HLSL dans les bundles

**Piège** : `grep -r "float4 main" bundles/`.

**Réalité** : le blob est **LZ4**, puis une table `(offset, taille, 0)`, puis du
**bytecode DXBC**. Aucune chaîne HLSL.

**Correctif** : décompresser puis désassembler ([06](06_recettes.md) §2.5–2.6).

---

## 5. Fusionner les cbuffers vertex et fragment

**Piège** : `cb0` = `$Globals` partout.

**Réalité** : les slots sont **propres à chaque étape**. Dans `SG_UI_Portrait` :
vertex `cb0=$Globals`, `cb1=ShaderVariablesGlobal`, `cb2=UnityPerDraw` ;
fragment `cb0=ShaderVariablesGlobal`, `cb1=UnityPerMaterial`.

**Correctif** : garder deux tables distinctes.

---

## 6. Prendre un fallback pour un shader de jeu

**Piège** : documenter `Hidden/Core/FallbackError` (53 occurrences) comme un
effet.

**Réalité** : c'est le shader magenta d'erreur. 176 fichiers, 63 noms, tous des
fallbacks (`Hidden/Core/*`, `Hidden/HDRP/*`, `Hidden/Shader Graph/*`).

**Correctif** : [06](06_recettes.md) §4.2.

---

## 7. Réécrire un shader VFX Graph

**Piège** : éditer `Hidden/VFX/Bomber_Splash_VFG/System (3)/Output Particle Quad.shader`.

**Réalité** : 287 fichiers sont des sorties de compilation VFX Graph. Toute
édition est écrasée à la recompilation.

**Correctif** : modifier l'asset VFX Graph.

---

## 8. Réécrire un shader TMP

**Piège** : « optimiser » `TextMeshPro/Distance Field`.

**Réalité** : il dépend de l'atlas SDF et des mots-clés TMP ; le réécrire casse
les glyphes.

**Correctif** : [`../ui_menus/shaders/08_tmp_sdf.md`](../ui_menus/shaders/08_tmp_sdf.md).

---

## 9. Charger les MonoBehaviours d'un gros bundle

**Piège** : parcourir tous les objets du bundle `2fa2` (1,1 Go).

**Réalité** : UnityPy plante sur les `MonoBehaviour` de ce bundle.

**Correctif** : ne lire que `Shader`, `Material`, `Texture2D` — c'est ce que fait
`_ui_shader_inventory.py`.

---

## 10. Croire qu'une texture manquante est un bug de shader

**Piège** : l'hologramme est « cassé », donc la texture manque.

**Réalité** : `_Hologram_Noise` **existe** — c'est `scanline_distorted.png`
(GUID export 2022 `31a687e3…`, copie addressable `60dca22f…`, bundle
`c072a1a9…`). Un scan des bundles par **nom de propriété** ne trouve rien :
les bundles ne stockent pas les GUID ni les noms d'asset, seulement des
`path_id`. La résolution passe par le matériau + le `.meta`
([`../ui_menus/shaders/03`](../ui_menus/shaders/03_sg_ui_hologram.md) §3.1).

---

## 11. Supposer qu'un matériau référence le shader du paquet

**Piège** : `m_Shader` pointe vers `HDRP_Lit_23.shader` et on croit que c'est
le shader HDRP.

**Réalité** : c'est une **copie d'export**. Le shader du paquet a un autre GUID.

**Correctif** : `shader_remap.py` (nom → GUID du paquet).

---

## 12. Oublier les mots-clés

**Piège** : le shader reconstruit ne réagit pas à `_ALPHATEST_ON`.

**Réalité** : la variante est choisie par `m_ValidKeywords` du matériau ; sans
le mot-clé déclaré dans le shader, il ne se passe rien.

**Correctif** : recopier les `pragma multi_compile` / `shader_feature` observés.

---

## 13. Comparer deux rendus sans contrôle

**Piège** : « ça a l'air pareil ».

**Réalité** : un blend ou un `ZTest` différent ne se voit pas sur une capture
unique.

**Correctif** : protocole de [06](06_recettes.md) §5 (même caméra, même scène,
histogrammes).

---

## 14. Confondre « absent de l'export » et « absent du build »

**Piège** : un GUID ne résout pas dans l'export → l'asset est perdu.

**Réalité** : les références pointent souvent vers des entrées Addressables non
extraites. Les 64 unités se résolvent toutes par le catalogue
([`../HDRP/13`](../HDRP/13_unites_addressables.md)).

**Correctif** : croiser `_catalog_guid_addr.tsv` et `_catalog_guid_path.tsv`.

---

## 15. Limites assumées

| Limite | Nature | Pourquoi elle est indépassable ici |
|---|---|---|
| Pas de source HLSL | le build ne contient que du bytecode | aucun symbole de haut niveau |
| Pas de désassemblage hors Windows | `D3DDisassemble` est dans `d3dcompiler_47` | outil Microsoft |
| Portage hors D3D11 impossible tel quel | DXBC | il faut réécrire, cf. [06](06_recettes.md) §4.3 |
| Shader Graph/VFX Graph non récupérables comme code | générés | reconstruire la source |

Ces limites sont **structurelles**, pas un manque de recherche : les sources
n'existent pas dans le build livré.

---

## 16. Voir aussi

- [05_contraintes.md](05_contraintes.md)
- [06_recettes.md](06_recettes.md)
- [`../ui_menus/shaders/12_pieges_et_limites.md`](../ui_menus/shaders/12_pieges_et_limites.md)