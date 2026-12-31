# Shaders retail dans le client Unity — état de la reconstruction

Ce fichier suit l'import des shaders retail dans le projet Unity 6
(`Assets/Shader/`). La **spécification** (algorithmes, constant buffers, valeurs
par matériau) reste dans `work/Documentation/ui_menus/shaders/` ; ici, seul
l'état d'avancement de la reconstruction et les écarts constatés.

## Pourquoi

Les `.shader` exportés par AssetRipper contiennent le **bloc `Properties`
complet** (dons les noms de propriétés et les mots-clés que les matériaux
utilisent) mais un corps factice (`//DummyShaderTextExporter`) qui dessine un
aplat. C'est ce qui obligeait `MenuController.NormalizeMaterials` à neutraliser
les matériaux additifs : sans cela, les 128 images qui les utilisent
s'affichaient en blanc.

Reconstruire le corps suffit donc : le `Properties` d'origine est conservé, les
26 matériaux `UI_AddColor_*` gardent leurs valeurs, et les mots-clés de chaque
matériau sélectionnent les modules.

## Avancement

| Shader | Fichier | État | Modules implémentés |
|---|---|---|---|
| `Sprite Shaders Ultimate/GUI SSU` | `Assets/Shader/Sprite Shaders Ultimate_GUI SSU.shader` | **Fait** | AddColor (+ contraste, + masque), InnerOutline, PingPongGlow, Shine (+ Brightness, + masque), Hologram (distorsion bruit + scanlines), Glitch (distorsion + masque + teinte), Pixelate, Saturation |
| `Sprite Shaders Ultimate/Additive SSU` | `Assets/Shader/Sprite Shaders Ultimate_Additive SSU.shader` | **Fait** | AddColor, PingPongGlow, SineScale (vertex), sortie prémultipliée |
| `UI/Glow` | `Assets/Shader/UI_Glow.shader` | **Fait** | terme additif `tex.a * _GlowColor` |
| `SG_UiBlur` | `Assets/Shader/Shader Graphs_SG_UiBlur.shader` | à faire | compositeur screen-space ; dépend du `BlurCustomPass` absent |
| `SG_UIHologram` | (matériau `UIHologram.mat`) | à faire | bruit world-space ; `_Hologram_Noise` absente des bundles |
| `SG_UI_Portrait` | (2 matériaux utilisés) | à faire | 7 textures ; nos portraits utilisent nos propres images |
| `SG_UiMinimap` | — | hors périmètre | HUD in-game, absent du client reconstruit |
| `TextMeshPro/Distance Field` | déjà présent | inchangé | ne pas réécrire TMP (fiche 08) |

Effet au chargement du menu : `shaders retail conserves=128` (images rendues
par les vrais shaders), `materiaux additifs neutralises=54` (matériaux encore
factices, hors familles traitées).

## Ce qui a changé dans le code

- `NormalizeMaterials` **ne touche plus** une image dont le matériau utilise un
  des shaders reconstruits (`HasRetailShader`). Les autres restent neutralisées.
- `StyleRetailFrames` n'écrase plus la couleur ni le matériau des images
  concernées.
- `TuneMenuBackground` **ne force plus** les alphas de `Grid`,
  `Grid_Crosses`, `Glow` et `BottomFlair` : ces valeurs (0,004 à 0,039) sont
  celles du prefab, et le shader les amplifie. La correction précédente
  (0,18 / 0,26 / 0,55 / 0,90) ne compensait que les matériaux neutralisés.
- `AppButtonHover` masque au repos les fonds de lueur à matériau retail
  (au lieu de les teinter) : c'est l'état du prefab, animé par Doozy au survol.

## Sauvegarde des corps d'origine

Les `.shader` exportés sont modifiés **en place** : leurs corps d'origine
(`//DummyShaderTextExporter`) sont archivés en `.txt` dans
`Assets/App/Shaders/` (voir le README du dossier), pour ne pas perdre la
référence des 483 / 474 propriétés et des 122 / 120 mots-clés.

## Pièges rencontrés (et corrigés)
1. **Matrices SRP interdites dans un shader Canvas.** `TransformObjectToWorld`
   et `TransformWorldToHClip` (SpaceTransforms.hlsl) réclament `UNITY_MATRIX_M`,
   absent hors SRP batcher : `undeclared identifier 'UNITY_MATRIX_M'`. Solution :
   déclarer `unity_ObjectToWorld` / `unity_MatrixVP` et faire
   `mul(unity_MatrixVP, mul(unity_ObjectToWorld, positionOS))`, comme le shader
   exporté. Pour le clip rect, passer la position **objet** (`_ClipRect` est
   dans cet espace, cf. `UI-Default`).
2. **`line` est un mot réservé HLSL** (type de primitive geometry shader) :
   `float line = ...` échoue avec `unexpected token 'line'`. Renommer
   (`scanline`).
3. **`_Time` n'est pas fourni** par `Common.hlsl` seul : il faut le déclarer
   (`float4 _Time;`) sinon `undeclared identifier '_Time'`.
4. **Ne pas se fier au nom du shader pour retrouver un matériau** : les
   matériaux référencent un GUID, et l'export contient des doublons. Ici on
   modifie le shader **en place**, donc aucune renumérotation n'est nécessaire.

## Suites

- Le rendu du menu depend encore de l'**exposition** de la caméra HDRP : les
  couleurs des matériaux sont HDR (jusqu'à 27) et le retail compose l'UI avec
  bloom coupé et une exposition fixe. À calibrer avec la capture retail.
- Les états de repos animés par Doozy (données perdues à l'export, cf.
  `11_animations_et_transitions.md`) sont reproduits par le code pour les cas
  observables (fonds de lueur des boutons de menu) ; le reste suit les valeurs
  sérialisées du prefab.
- `SG_UiBlur` + `BlurCustomPass` : le hangar 3D retail n'existe pas dans la
  reconstruction, le fond est un aplat + grille. À reprendre si la scène 3D
  arrive.

Dernière mise à jour : 2026-11-06.
