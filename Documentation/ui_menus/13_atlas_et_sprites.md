# 13 — Atlas de sprites et découpage

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour les 5 atlas du build retail (inventaire, pages,
découpe, `settingsRaw`, maillages). **Partiel** pour les sprites hors atlas et
les matériaux.

## 1. Réponse courte

Le fichier
`sactx-12-2048x2048-BC7-MenuSpriteAtlas-adeb4853_0.png` est une **page
d'atlas**, pas un sprite. Le découpage n'est ni dans le PNG ni dans son
`.meta` : il est porté par des objets `Sprite` séparés, principalement
`Assets/UI-*.asset`. Ces objets contiennent le rectangle à découper
(`textureRect`), le mode de stockage (`settingsRaw`) et, pour les sprites
tight, le maillage (`m_VertexData` / `m_IndexBuffer`).

Le build retail contient **5 atlas**, **18 pages** et **813 sprites**.
`MenuSpriteAtlas` regroupe **228 sprites sur 13 pages** ; la page 12 en
contient 50, du bouton 48×48 à l'icône de ligue 506×460.

AssetRipper en **level 2 suffit pour les atlas** : les PNG et les `Sprite`
sont des assets natifs, pas des scripts. Ni le level 2 ni le level 3
n'exportent l'objet `SpriteAtlas` ; pour récupérer la liste
`m_PackedSprites` / `m_RenderDataMap`, il faut lire le bundle retail avec
UnityPy (outil `_extract_spriteatlas.py`, voir § 8).

## 2. Inventaire des atlas

| Atlas | Sprites | Pages | Format des pages | Usage |
|---|---:|---:|---|---|
| `MenuSpriteAtlas` | 228 | 13 | 2048×2048 BC7 | menus, boutons, icônes, fonds |
| `InGameSpriteAtlas` | 399 | 2 | 2048×2048 BC7 | HUD et command card en partie |
| `GlobalSpriteAtlas` | 135 | 1 | 2048×2048 BC7 | icônes partagées |
| `DebugSpriteAtlas` | 44 | 1 | 2048×1024 BC7 | outils de debug |
| `MaskSpriteAtlas` | 7 | 1 | 2048×2048 RGBA32 | masques (non compressés) |
| **Total** | **813** | **18** | | |

Les cinq objets `SpriteAtlas` sont dans le bundle
`2fa2b6e70fed51f3d26c422052c7443a.bundle` (1 103 702 661 octets). Les pages
sont des `Texture2D` du même bundle ; AssetRipper les a exportées en PNG.

### 2.1 Pourquoi `MenuSpriteAtlas` a 13 pages

Les pages 0 à 7 contiennent surtout de très grands sprites, une ou deux par
page. Les pages 8 à 12 sont denses et regroupent les petits éléments.

| Page | Sprites | Remplissage | Plus grand sprite | Taille du PNG |
|---:|---:|---:|---|---:|
| 0 | 2 | 73,7 % | `UI-Main-Vignette` 1920×1080 | 2 085 947 o |
| 1 | 3 | 61,7 % | `UI-Battlepass-EmoteBG` 1024×1024 | 1 792 225 o |
| 2 | 2 | 48,4 % | `UI-Main-PlayButton-2v2-Blur` 1421×715 | 2 434 942 o |
| 3 | 2 | 48,4 % | `UI-Main-PlayButton-2vAI-Blur_3` 1421×715 | 2 702 379 o |
| 4 | 2 | 48,4 % | `UI-Main-PlayButton-1vAI-Blur_3` 1421×715 | 3 404 067 o |
| 5 | 2 | 48,4 % | `UI-Main-PlayButton-2vAI-Blur_4` 1421×715 | 2 712 242 o |
| 6 | 2 | 48,4 % | `UI-Main-PlayButton-2vAI-Blur_1` 1421×715 | 2 948 644 o |
| 7 | 2 | 48,4 % | `UI-Main-PlayButton-1vAI-Blur` 1421×715 | 3 219 452 o |
| 8 | 10 | 55,1 % | `UI-Main-PlayButton-1vAI` 1421×702 | 4 429 125 o |
| 9 | 45 | 88,0 % | `UI-Main-PlayButton-1v1` 1421×702 | 5 892 448 o |
| 10 | 43 | 92,6 % | `UI-Main-PlayButton-2vAI_2` 1421×702 | 6 551 179 o |
| 11 | 63 | 92,6 % | `UI-Main-PlayButton-2vAI` 1421×702 | 4 713 725 o |
| 12 | 50 | 93,6 % | `UI-Main-PlayButton-1vAI_2` 1421×702 | 4 054 971 o |

Le « remplissage » est la somme des surfaces des `textureRect` divisée par
2048². Il ne tient pas compte des marges du packer : c'est un ordre de
grandeur, pas une mesure de fragmentation.

Les pages 9 à 12 sont donc de vrais atlas d'éléments d'interface : un grand
bouton de menu (1421×702) cohabite avec 43 à 63 petits sprites. C'est
pourquoi une page peut sembler presque vide autour d'un petit bouton : le
sprite est quelque part dans une page de 2048², pas dans un fichier à sa
taille.

## 3. Nommage et doublons

### 3.1 Lire un nom de page

```
sactx-12-2048x2048-BC7-MenuSpriteAtlas-adeb4853_0.png
│     │  │          │   │                │        │
│     │  │          │   │                │        └─ copie n° 0 dans l'export
│     │  │          │   │                └────────── hash du build
│     │  │          │   └─────────────────────────── nom de l'atlas
│     │  │          └─────────────────────────────── format (BC7)
│     │  └────────────────────────────────────────── taille de la page
│     └───────────────────────────────────────────── index de page
└─────────────────────────────────────────────────── texture de cache SpriteAtlas
```

`12` est l'**index de page dans `MenuSpriteAtlas`**, pas le douzième atlas.
Les pages ne sont pas numérotées par ordre d'importance : la page 12 est une
page dense, la page 0 contient la vignette 1920×1080.

### 3.2 Deux copies dans l'export

L'export contient deux familles de fichiers :

| Famille | Page référencée | Sprite | Références dans les prefabs |
|---|---|---|---|
| racine | `..._0.png` | `Assets/UI-*.asset` | 192 / 228 sprites Menu |
| `Sprite/` | `...png` | `Assets/Sprite/UI-*.asset` | 10 / 228 sprites Menu |

Les 26 PNG de `MenuSpriteAtlas` sont **13 pages × 2 copies**, et les paires
sont octet pour octet identiques (même SHA-256). Les deux familles de
`Sprite` sont aussi équivalentes : pour les 228 sprites Menu, `m_Rect` est
identique et pointe vers la même page (avec un GUID différent).

Pour reconstruire l'UI, prendre la **copie racine** (`Assets/UI-*.asset` +
`..._0.png`) : c'est celle que les prefabs référencent majoritairement. Si un
sprite n'est pas référencé dans la copie racine, vérifier `Sprite/` ou
l'atlas ; les pixels sont les mêmes.

## 4. Où est l'information

| Fichier / objet | Contenu | Rôle |
|---|---|---|
| `Assets/Texture2D/sactx-..._0.png` | pixels de la page | fournit l'image, pas le découpage |
| `..._0.png.meta` | GUID, importer, un sprite plein cadre `..._0_0` | ne liste **pas** les sprites individuels |
| `Assets/UI-*.asset` | objet `Sprite` | `textureRect`, `settingsRaw`, maillage |
| `Assets/Sprite/UI-*.asset` | deuxième copie du `Sprite` | équivalente, à ignorer par défaut |
| bundle `2fa2…` | `SpriteAtlas` | `m_PackedSprites`, `m_RenderDataMap`, noms |
| `Assets/Texture2D/*.meta` | GUID de la page | relie `m_RD.texture` au PNG |

Le `.meta` de la page ne contient qu'un sprite nommé
`sactx-12-..._0_0`, de la taille de la page (2048×2048), avec un pivot
`(0,0)`. Ce n'est pas un sprite d'UI : c'est l'image entière exposée comme
un sprite unique par l'importeur. Les vrais sprites sont les `.asset`
séparés.

### 4.1 Anatomie d'un `Sprite`

Exemple réel, `Assets/UI-commonButton_Base.asset` (extrait) :

```yaml
Sprite:
  m_Name: UI-commonButton_Base
  m_Rect:
    x: 610
    y: 1991
    width: 48
    height: 48
  m_Border: {x: 10, y: 10, z: 10, w: 10}
  m_Pivot: {x: 0.5, y: 0.5}
  m_PixelsToUnits: 100
  m_RD:
    texture: {fileID: 2800000, guid: 598454b89fee85b4fa7161e45d0eef13, type: 3}
    textureRect:
      x: 610
      y: 1991
      width: 48
      height: 48
    textureRectOffset: {x: 0, y: 0}
    atlasRectOffset: {x: 610, y: 1991}
    settingsRaw: 67
    uvTransform: {x: 100, y: 634, z: 100, w: 2015}
    m_IndexBuffer: 030000000100020001000000
    m_VertexData:
      m_VertexCount: 4
      _typelessdata: …
  m_IsPolygon: 0
```

| Champ | Sens | Usage |
|---|---|---|
| `m_Rect` | rectangle du sprite dans la page | identique à `textureRect` pour les 228 sprites Menu |
| `m_RD.texture` | GUID de la page | retrouver le PNG via son `.meta` |
| `m_RD.textureRect` | rectangle tight dans la page | **source du crop** |
| `m_RD.atlasRectOffset` | repère entier du packer | ne pas utiliser pour le crop (voir § 5.3) |
| `m_RD.settingsRaw` | bits packed / mode / rotation / mesh | voir § 6 |
| `m_RD.uvTransform` | échelle et centre du maillage | calcul des UV, pas du crop |
| `m_RD.m_VertexData` | positions et UV des vertices | maillage tight |
| `m_RD.m_IndexBuffer` | triangles | maillage tight |
| `m_Border` | bordures 9-slice | `Image.type = Sliced` |
| `m_Pivot` | pivot | placement du `RectTransform` |
| `m_PixelsToUnits` | 100 en général | conversion unités ↔ pixels |
| `m_IsPolygon` | 0 pour les sprites UI | pas un indicateur de tight |

Pour un sprite packed, `m_Rect` et `m_RD.textureRect` sont égaux dans cet
export. Un script générique doit néanmoins lire `m_RD.textureRect` : c'est
le champ que Unity utilise pour le rendu et celui qui reste correct si un
sprite n'est pas packé de la même façon.

## 5. Découper une page

### 5.1 Coordonnées

Unity stocke les rectangles de texture avec une origine **en bas à gauche**
et l'axe Y vers le haut. Les PNG exportés par AssetRipper sont en orientation
**haut-gauche**, comme une image classique.

Pour une page de hauteur `H` et un rectangle `(x, y, w, h)` :

```
left   = floor(x)
right  = ceil(x + w)
top    = floor(H - (y + h))
bottom = ceil(H - y)
```

Le `floor` / `ceil` est important pour les rectangles fractionnaires des
sprites tight : arrondir au plus proche peut couper une ligne de pixels.

### 5.2 Exemples vérifiés

`UI-commonButton_Base` :

```
x=610  y=1991  w=48  h=48  H=2048
top = 2048 - (1991 + 48) = 9
crop = (610, 9, 658, 57)  → 48×48
```

`UI-Icon-League-Bronze` :

```
x=510.0761  y=1414.0762  w=505.8478  h=459.8478  H=2048
left=510  right=1016  top=174  bottom=634
crop = (510, 174, 1016, 634)  → 506×460
```

Le crop du bouton donne un carré arrondi bleu clair, cohérent avec un
bouton 9-slice (`m_Border = 10`). Le crop de l'icône de ligue donne le
blason bronze sur fond transparent ; les coins transparents sont normaux,
le sprite est tight.

Code minimal avec Pillow :

```python
import math
from PIL import Image

H = 2048
x, y, w, h = 610, 1991, 48, 48
page = Image.open("sactx-12-2048x2048-BC7-MenuSpriteAtlas-adeb4853_0.png")
box = (
    math.floor(x),
    math.floor(H - (y + h)),
    math.ceil(x + w),
    math.ceil(H - y),
)
page.crop(box).save("UI-commonButton_Base.png")
```

### 5.3 Ne pas utiliser `atlasRectOffset` pour le crop

`atlasRectOffset` est un repère entier du packer. Il coïncide avec l'origine
de `textureRect` pour **175 des 228** sprites Menu, mais pas pour les 53
autres. L'icône bronze est le contre-exemple typique :

| Champ | Valeur |
|---|---|
| `textureRect` | `(510,0761, 1414,0762, 505,8478, 459,8478)` |
| `atlasRectOffset` | `(507, 1388)` |

Un crop à `(507, 2048-(1388+460))` décale l'image de quelques pixels et
inclut une bande bleue du sprite voisin en bas. Le crop à `textureRect` est
propre. Règle : **`textureRect` pour les pixels, `atlasRectOffset` pour
comprendre le placement du packer, jamais pour découper.**

### 5.4 Sprite tight : rectangle ou masque

Un crop rectangulaire suffit pour afficher le sprite dans une `Image` : les
pixels transparents autour du dessin ne se voient pas. Pour obtenir la
silhouette exacte (par exemple pour mesurer le sprite ou le compositeur sur
un fond), il faut appliquer le maillage.

`UI-Icon-League-Bronze` a :

- 51 vertices ;
- 162 indices ;
- `settingsRaw = 67` (mesh tight) ;
- des UV de vertex toutes à zéro.

Les UV ne sont donc pas dans `m_VertexData` : elles sont reconstruites avec
`uvTransform`, qui vaut ici `(100, 763, 100, 1644)`. La formule est :

```
u_px = vertex.x * uvTransform.x + uvTransform.y
v_px = vertex.y * uvTransform.z + uvTransform.w
```

Pour le bouton, `vertex.x = ±0,24`, `uvTransform = (100, 634, 100, 2015)` :

```
u_px = ±24 + 634 = 610 … 658
v_px = ±24 + 2015 = 1991 … 2039
```

On retrouve exactement `textureRect`. Pour l'icône bronze, les bornes des
vertices donnent le rectangle tight à l'arrondi près. `uvTransform` décrit
le **centre du maillage** dans la page, pas forcément le centre du rectangle
tight : ne pas l'utiliser comme rectangle de crop.

Le plus simple pour un sprite tight est d'utiliser UnityPy, qui fait le
crop, applique la rotation éventuelle, masque le maillage et remet l'image
en orientation haut-gauche :

```python
from UnityPy.export.SpriteHelper import get_image_from_sprite

image = get_image_from_sprite(sprite)  # sprite = objet UnityPy
image.save("sprite.png")
```

L'outil `_extract_spriteatlas.py` applique déjà cette fonction à tous les
sprites d'un atlas (voir § 8).

## 6. Décoder `settingsRaw`

`settingsRaw` est un entier 32 bits. Les bits utiles sont :

| Bits | Champ | Valeurs |
|---:|---|---|
| 0 | `packed` | 0 = sprite hors atlas, 1 = sprite packé |
| 1 | `packingMode` | 0 = `Tight`, 1 = `Rectangle` |
| 2–5 | `packingRotation` | 0 = aucune, 1 = flip H, 2 = flip V, 3 = 180°, 4 = 90° |
| 6 | `meshType` | 0 = `FullRect`, 1 = `Tight` |
| 7+ | réservé | — |

Valeurs observées :

| Valeur | Binaire | packed | mode | rotation | mesh | Exemple |
|---:|---|---|---|---|---|---|
| `67` | `0b1000011` | 1 | Rectangle | aucune | Tight | les 228 sprites Menu |
| `64` | `0b1000000` | 0 | Tight | aucune | Tight | `2x2_Texture` |
| `3` | `0b0000011` | 1 | Rectangle | aucune | FullRect | `UI-dialogBG` |
| `0` | `0` | 0 | Tight | aucune | FullRect | sprite non packé |

Les 228 sprites de `MenuSpriteAtlas` valent tous `67`. Sur les 813 sprites
des cinq atlas, 811 valent `67` et 2 valent `64` ; **aucun sprite n'est
tourné** (`packingRotation = 0` partout). La rotation est donc documentée
pour être complète, mais elle n'est pas utilisée dans ce build.

Ne pas confondre les deux notions :

- `packingMode` décrit la **disposition dans l'atlas** (rectangle ou tight) ;
- `meshType` décrit le **maillage de rendu** du sprite.

Un sprite peut être packé en rectangle et avoir un maillage tight : c'est le
cas des 228 sprites Menu. Le crop rectangulaire contient alors des marges
transparentes, et le maillage découpe la silhouette.

## 7. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| chercher les sprites dans le `.meta` de la page | un seul sprite plein cadre | lire les `Sprite` `.asset` |
| chercher un `.spriteatlas` dans l'export | 0 fichier, même en level 3 | lire le bundle `2fa2…` |
| utiliser `atlasRectOffset` pour cropper | image décalée, bande voisine | utiliser `textureRect` |
| arrondir `textureRect` au plus proche | ligne de pixels coupée | `floor` / `ceil` |
| oublier le flip Y | sprite à l'envers | `top = H - (y + h)` |
| croire que `sactx-12` = douzième atlas | mauvaise page | c'est la page 12 de `MenuSpriteAtlas` |
| prendre `Sprite/` pour la copie de référence | doublon | prendre `Assets/UI-*.asset` |
| lire tout le bundle `2fa2…` | `access violation` | ne lire que `SpriteAtlas` et ses sprites |
| confondre `packed` et `settingsRaw` | valeurs incompréhensibles | décoder les bits du § 6 |

Le bundle `2fa2…` contient 265 728 objets, dont 95 555 `MonoBehaviour`. Le
scanner pour les en-têtes d'objets est rapide (environ 4 s), mais lire tous
les `MonoBehaviour` d'un coup plante UnityPy. Le script d'atlas ne lit que
les 5 `SpriteAtlas` et leurs `m_PackedSprites`.

## 8. Level 2 ou level 3 ?

### 8.1 Ce que montrent les exports

| Export | Unity | Pages Menu | Sprites dans `Sprite/` | `.spriteatlas` | SHA-256 page 12 |
|---|---|---:|---:|---:|---|
| `ripped_2022_3_40f1` | 2022.3.40f1 | 26 | 445 | 0 | `273F57B1…` |
| `ripped_2026_2_0_0` | 2022.3.40f1 | 26 | 445 | 0 | `273F57B1…` |
| `ripped_2026_2_0_0_level2_u6` | 6000.6.7f1 | 26 | 445 | 0 | `273F57B1…` |

Les 26 PNG sont 13 pages × 2 copies. La page 12 est **octet pour octet
identique** dans les trois exports. Pour `UI-Icon-League-Bronze`, le YAML
des trois exports ne diffère que par le GUID de la texture :

```diff
- texture: {fileID: 2800000, guid: 7056837552b110d4884b4bc6cdebd397, type: 3}
+ texture: {fileID: 2800000, guid: 68cd4cacf0127584a88b50ef3fdca6ba, type: 3}
```

### 8.2 Conclusion

- **Pour les atlas et les sprites, le level 2 est suffisant.** Les `Sprite`
  et les `Texture2D` sont des assets natifs : le niveau de décompilation des
  scripts ne change ni leurs pixels ni leurs champs.
- **Le level 3 reste préférable pour les scripts, les prefabs et les champs
  `MonoBehaviour`** qui dépendent des classes décompilées. Ce n'est pas le
  sujet des atlas.
- **Aucun des deux niveaux n'exporte l'objet `SpriteAtlas`.** Il est présent
  dans le bundle retail, pas dans le projet exporté. Le level 3 ne corrige
  donc pas son absence.
- Pour la liste des sprites d'un atlas, leurs noms et `m_RenderDataMap`,
  utiliser `_extract_spriteatlas.py` sur le bundle.

Autrement dit : le couple level 2 + level 3 reste utile pour le projet en
général, mais pour découper `MenuSpriteAtlas`, le level 2 est largement
suffisant.

## 9. Outil d'extraction

`serveur/analysis/_extract_spriteatlas.py` lit le bundle Addressables et
extrait un atlas complet.

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# inventaire des 5 atlas
python -u _extract_spriteatlas.py --list

# 228 PNG du MenuSpriteAtlas
python -u _extract_spriteatlas.py --atlas MenuSpriteAtlas --out C:/temp/menu

# métadonnées JSON (textureRect, settingsRaw, maillage, page)
python -u _extract_spriteatlas.py --atlas MenuSpriteAtlas --json _spriteatlas_menu.json
```

Résultat vérifié :

- 5 atlas listés : 44, 135, 7, 399 et 228 sprites ;
- 228 PNG écrits pour `MenuSpriteAtlas` ;
- `_spriteatlas_menu.json` : 228 entrées, 161 575 octets ;
- les sprites sont nommés d'après `m_Name` ; les noms uniques ne sont pas
  suffixés.

Le JSON contient pour chaque sprite : `name`, `path_id`, `page`,
`page_width`, `page_height`, `texture_rect`, `atlas_rect_offset`,
`uv_transform`, `settings_raw`, `packed`, `packing_mode`,
`packing_rotation`, `mesh_type`, `vertex_count`, `index_count`.

## 10. Vérifications

| Vérification | Résultat |
|---|---|
| atlas dans le bundle `2fa2…` | 5 |
| sprites dans les 5 atlas | 813 |
| pages dans les 5 atlas | 18 |
| sprites `MenuSpriteAtlas` | 228 |
| pages `MenuSpriteAtlas` | 13 |
| `settingsRaw` des 228 sprites Menu | 67 |
| rotation non nulle | 0 / 813 |
| `m_Rect` = `textureRect` (228 sprites Menu) | 228 / 228 |
| `atlasRectOffset` = origine de `textureRect` | 175 / 228 |
| PNG page 12 identique dans les 3 exports | oui (`273F57B1…`) |
| `.spriteatlas` dans les 3 exports | 0 |
| crop bouton | 48×48, bordure 10 px |
| crop bronze | 506×460, blason sur fond transparent |

Commandes :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _extract_spriteatlas.py --list
python -u -c "import json; d=json.load(open('_spriteatlas_menu.json',encoding='utf-8')); print(d['sprite_count'])"
```

Attendu : la liste des 5 atlas, puis `228`.

## 11. Références

- [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md) — prefabs et composants
  `Image`.
- [07_donnees_et_localisation.md](07_donnees_et_localisation.md) — bundles,
  Addressables et polices.
- [09_echecs_et_pieges.md](09_echecs_et_pieges.md) — pièges d'extraction.
- [10_outils.md](10_outils.md) — mode d'emploi des outils.
- `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\Texture2D\`
  — pages PNG.
- `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\UI-*.asset`
  — sprites racine.
- `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle`
  — objets `SpriteAtlas`.
- `serveur/analysis/_spriteatlas_menu.json` — dump des 228 sprites Menu.
- `serveur/analysis/_extract_spriteatlas.py` — extracteur.
