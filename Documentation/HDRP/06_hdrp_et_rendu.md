# 06 — HDRP et rendu

**Rôle** : documenter l'installation HDRP du projet Unity 6, les réglages
retail, les caméras, les volumes, les custom passes et l'état réel des shaders.

**Preuves** : `Assets/App/Editor/SetupHdrp.cs`, `Assets/Settings/HDRP.asset`,
`ProjectSettings/GraphicsSettings.asset`, `ProjectSettings/QualitySettings.asset`
(Unity 6) ; `MonoBehaviour/HDRP Medium.asset`, `HDRP High.asset`,
`HDRP Low.asset`, `HDRenderPipelineGlobalSettings.asset`, volumes et prefabs de
lumière (export retail) ; `RGameManagers.unity` (caméras et custom passes) ;
[`../../unity/3D_HDRP_FR.md`](../../unity/3D_HDRP_FR.md) et
[`../../unity/ASSETRIPPER_SHADERS_FR.md`](../../unity/ASSETRIPPER_SHADERS_FR.md).

---

## 1. État du projet Unity 6

| Élément | Valeur prouvée |
|---|---|
| Unity | `6000.6.7f1` |
| HDRP | `17.6.0` (paquet local dans les BuiltInPackages de l'éditeur) |
| Asset pipeline | `Assets/Settings/HDRP.asset` (`m_Version: 26`) |
| `GraphicsSettings.defaultRenderPipeline` | GUID `8210355c1973b74468846e726a34f4a6` → `HDRP.asset` |
| Niveaux de qualité | `Low`, `Medium`, `High`, `Ultra` → tous sur le même `HDRP.asset` |
| Global settings | `m_RenderPipelineGlobalSettingsMap` → GUID `1440628742a14e54096cef10a58e5a11` |
| Script HDRP | `m_Script` GUID `0cf1dab834d4ec34195b920ea7bbf9ec`, classe `HDRenderPipelineAsset` |

Le projet n'utilise pas les assets `HDRP High/Medium/Low` du retail : il a un
asset recréé par `SetupHdrp`, volontairement simple.

---

## 2. `SetupHdrp.cs`

`Assets/App/Editor/SetupHdrp.cs` est un outil éditeur (menu ou batch) qui rend
le projet HDRP fonctionnel.

### 2.1 Étapes

```
SetupHdrp
 1. AssetDatabase.Refresh
 2. charge Assets/Settings/HDRP.asset ; sinon ScriptableObject.CreateInstance<HDRenderPipelineAsset>()
 3. GraphicsSettings.defaultRenderPipeline = asset
 4. pour chaque niveau de qualité : QualitySettings.renderPipeline = asset
 5. GraphicsSettings.GetSettingsForRenderPipeline<HDRenderPipeline>()
    -> si null : CreateGlobalSettings()
 6. AssetDatabase.SaveAssets / Refresh
 7. RegisterGlobalSettings(settings)
 8. écrit E:\BattleAces_hdrp_setup.txt et EditorApplication.Exit(code)
```

Codes de sortie : `0` succès, `2` global settings nul, `3` exception.

### 2.2 Pourquoi pas `HDRenderPipelineGlobalSettings.Ensure`

`HDRenderPipelineGlobalSettings` est **internal** en HDRP 17.6, et `Ensure`
appelle `CoreUtils.LoadAllAssets`, qui parcourt tous les types chargés. Une DLL
retail cassée (`Assets/Plugins/RGame.UI.DoozyRuntime.Bindy.dll`, type
`EnumToValueTransformer<T>`) lève une `TypeLoadException`.

Contournement appliqué :

```csharp
Type settingsType = Type.GetType(
  "UnityEngine.Rendering.HighDefinition.HDRenderPipelineGlobalSettings, Unity.RenderPipelines.HighDefinition.Runtime");

RenderPipelineGlobalSettings created =
  RenderPipelineGlobalSettingsUtils.Create(settingsType, GlobalPath);
```

Puis enregistrement par réflexion :

```csharp
typeof(EditorGraphicsSettings).GetMethod("SetRenderPipelineGlobalSettingsAsset",
  BindingFlags.Public | BindingFlags.Static, null,
  new[] { typeof(Type), typeof(RenderPipelineGlobalSettings) }, null)
  .Invoke(null, new object[] { typeof(HDRenderPipeline), settings });
```

Une fois l'asset créé au chemin par défaut, les appels ultérieurs à `Ensure`
le chargent par chemin et ne passent plus par `LoadAllAssets`.

### 2.3 Pièges connus

| Piège | Effet | Correctif |
|---|---|---|
| `RGame.dll` retail compilé contre HDRP 14 | `IPostProcessComponent` déplacé, `HDCameraUI` supprimé → `TypeLoadException` dans le constructeur HDRP → rendu noir | DLL déplacée hors du projet (`E:\BattleAces_retail_rgame_dll_backup`) |
| DLL retail HDRP/Core/VFX | conflits d'assemblies avec les paquets 17.6 | retirées vers `E:\BattleAces_retail_render_dll_backup` |
| `Unity.Burst`, `Unity.Collections`, `Unity.Profiling.Core`, `Unity.Mathematics` retail | doublons de modules Unity 6.7 | retirés |
| Scripts de post-process retail (`IE.RichFX`) | champs `VolumeParameter` nuls sans initialiseur (export Level2) → `HDRenderPipeline..ctor` échoue | ne pas les charger dans le pipeline ; garder hors du volume global |
| `ProceduralSky` exporté | dérive de `SkySettings` mais copie incomplète | utiliser le `PhysicallyBasedSky` du paquet |

---

## 3. Réglages retail : `HDRP Medium`

Asset de référence : `MonoBehaviour/HDRP Medium.asset` (`m_Script` GUID
`48132c8dbc97f956e52e75e839ab46f9`, HDRP 14).

| Réglage | Valeur | Sens |
|---|---|---|
| `supportShadowMask` | 1 | shadow mask |
| `supportSSR` | 1 | réflexions écran |
| `supportSSRTransparent` | 0 | pas de SSR sur transparent |
| `supportSSAO` | 1 | occlusion ambiante |
| `supportSSGI` | 0 | pas de GI écran |
| `supportSubsurfaceScattering` | 1 | SSS activé |
| `supportVolumetrics` | 1 | volumétriques |
| `supportVolumetricClouds` | 0 | pas de nuages volumétriques |
| `supportLightLayers` | 1 | light layers |
| `supportWater` | 0 | pas d'eau |
| `supportDistortion` | 1 | distorsion |
| `supportTransparentBackface` | 1 | backface transparent |
| `supportTransparentDepthPrepass` | 1 | prepass |
| `supportTransparentDepthPostpass` | 1 | postpass |
| `colorBufferFormat` | 48 | format sérialisé du buffer couleur (HDR) |
| `supportCustomPass` | 1 | custom passes |
| `customBufferFormat` | 12 | format sérialisé du buffer custom |
| `supportedLitShaderMode` | 2 | deferred + forward |
| `supportDecals` | 1 | decals |
| `supportDecalLayers` | 1 | layers de decals |
| `maxDecalsOnScreen` | 512 | — |
| `msaaSampleCount` | 1 | pas de MSAA |
| `supportMotionVectors` | 1 | motion vectors |
| `supportRayTracing` | 0 | pas de ray tracing |
| `maxShadowRequests` | 128 | — |
| `directionalShadowsDepthBits` | 32 | — |
| `shadowAtlasResolution` | 4096 | atlas punctuel |
| `maxLocalVolumetricFogSize` | 32 | — |
| `maxLocalVolumetricFogOnScreen` | 64 | — |

`HDRP High.asset` et `HDRP Low.asset` existent dans l'export mais ne sont pas
la référence : le build retail tourne en **Medium**.

---

## 4. Global settings retail

`HDRenderPipelineGlobalSettings.asset` :

| Champ | Valeur |
|---|---|
| `m_DefaultVolumeProfile` | GUID `ea281ef98b8b099428aa191ba09423db` |
| `m_RenderPipelineResources` | GUID `f00cd7e860c873a4d84f41ec1d40f635` |
| `m_RenderPipelineRayTracingResources` | vide |
| `beforePostProcessCustomPostProcesses` | `Uncapped.FogOfWar.FogOfWarOverlayPass, RGame` |
| `afterPostProcessCustomPostProcesses` | 13 passes `IE.RichFX.*` (CGAFilter, EGAFilter, SketchMotion, PencilSketch, ColorEdges, SimpleOutline, EdgeDetection, Nightvision, LowLightCam, EightColor, RGBSplit, Posterize, Oil) |

`msaaMode: 9` et `materialQuality: 0` dans les frame settings par défaut.

**Conséquence** : le brouillard de guerre retail est un **custom post-process**
(`FogOfWarOverlayPass`), pas un simple shader de matériau. Sans cet assembly,
le FOW ne s'affiche pas correctement même si les volumes de FOW existent.

---

## 5. Caméras retail

`RGameManagers.unity` contient deux caméras principales.

### 5.1 `UI Camera` (fileID 12)

| Composant | Détail |
|---|---|
| `Camera` | perspective (`orthographic: 0`) |
| `HDAdditionalCameraData` (`253357637`) | `clearColorMode: 0`, `backgroundColorHDR: (0.025, 0.07, 0.19, 0)`, `clearDepth: 1`, `antialiasing: 0`, `SMAAQuality: 2`, `stopNaNs: 1` |
| UI compositing (`1511740246`) | `UiLayerMask`, `Priority: 0`, `CameraCompositingMode: 0`, `EnableBloom: 0`, `TargetCameraType: 3`, `TargetCameraObject: fileID 47` |
| `_settings` (`1224099081`) | asset GUID `491fe669efe0acc4e946ad676be99e0a` |
| deux scripts sans champ sérialisé | `343452621`, `-2093461749` |

La `UI Camera` ne rend pas la scène : elle rend les couches UI et les compose
au-dessus de la caméra cible via le script de compositing.

### 5.2 `Main Camera` (fileID 19)

| Composant | Détail |
|---|---|
| `Camera` | perspective |
| `CameraController` (`-247931982`) | `DistanceFromEdgeForPan: 15`, `CameraPanSpeedPerSecond: 50`, `MouseCameraPanSpeedPerSecond: 0.75`, `PanTeleportEase: 18`, `_autoPanDuration: 0.5` ; indices des passes : health 0, spawn worker 1, activation 2, tech 3 |
| `HDAdditionalCameraData` (`253357637`) | `clearColorMode: 0`, fond noir, `antialiasing: 3` (TAA), `SMAAQuality: 0`, `stopNaNs: 1` |
| `CustomPassVolume` (`2141352471`) | `priority: 1`, `injectionPoint: 3`, `useTargetCamera: 0` |
| script `1629627132` | MonoBehaviour issu de `RGame.dll` (GUID `dd44eea2348736c5433002f2f1066f5a`), **sans champ sérialisé** : composant de custom pass, rôle couvert §5.3 |
| blur (`-1597435778`) | `_materialsWithBlur`, `_cpVolume`, `_blurIndex: 5` |
| `_settings` (`1224099081`) | même asset que l'UI |
| copie couleur (`-35043260`) | `_cpVolume`, `_copyIndex: 4` |

### 5.3 Custom passes

Deux `CustomPassVolume` distincts.

**Volume `Highlight_CustomPass`** (priorité 0, `injectionPoint: 1`) :

| Ordre | Type | Détail |
|---:|---|---|
| 0 | `DrawRenderersCustomPass` | `renderQueueType: 2`, `layerMask: 32`, `overrideMaterial` GUID `3ac626bbcb2be804bba0858db89838d6`, `overrideDepthState: 1`, stencil 64/192 |
| 1 | `FullScreenCustomPass` | matériau GUID `f3405c6d9f7320248a3a801b335136d5`, `materialPassName: Custom Pass 0` |

C'est le surlignage de sélection/ciblage.

**Volume caméra joueur** (priorité 1, `injectionPoint: 3`) :

| Index | Type | Nom |
|---:|---|---|
| 0 | `ProgressBarCustomPass` | `Health Pass` |
| 1 | `ProgressBarCustomPass` | `Spawn Worker Progress Pass` |
| 2 | `ProgressBarCustomPass` | `Activation Pass` |
| 3 | `ProgressBarCustomPass` | `Tech Pass` |
| 4 | `SceneCameraCopy` | `Scene Camera Copy` (`UiCamera: fileID 100`) |
| 5 | `BlurCustomPass` | `Blur Custom Pass` (`_radius: 16`, `_sampleCount: 25`) |

Les indices sont **codés en dur** dans `CameraController`
(`_healthbarCustomPass: 0`, `_spawnWorkerProgressBarPassIndex: 1`,
`_activationProgressBarPassIndex: 2`, `_techProgressBarPassIndex: 3`). Changer
l'ordre de la liste casse les barres de vie et de progression.

### 5.4 Conséquence pour Unity 6

Les types `ProgressBarCustomPass`, `BlurCustomPass`, `SceneCameraCopy` et
`FogOfWarOverlayPass` sont dans `RGame` : ils n'existent pas dans le projet
Unity 6. Il faut :

1. soit les réimplémenter comme `CustomPass` HDRP 17.6 ;
2. soit accepter un rendu sans barres de vie ni flou de menu.

Le `DrawRenderersCustomPass` et le `FullScreenCustomPass` du highlight, eux,
sont des types HDRP standard et peuvent être recréés tel quel.

---

## 6. Volumes

| Volume | Composants |
|---|---|
| `RGameDefaultVolume` | `HDShadowSettings`, `ContactShadows`, `AmbientOcclusion`, `Tonemapping`, `Bloom`, `Exposure_0`, `VisualEnvironment_0`, `MotionBlur`, `ScreenSpaceReflection`, `VisualPass`, `PhysicallyBasedSky`, `DiffusionProfileList` |
| `1v1 Volume` | `HDShadowSettings_2`, `AmbientOcclusion_2`, `Exposure_5`, `VisualEnvironment_3`, `HDRISky_0`, `VisualPass_3`, `PhysicallyBasedSky_1`, `ColorAdjustments_0`, `ProceduralSky_0`, `IndirectLightingController_0`, `ShadowsMidtonesHighlights_0` |
| `2v2Volume` | équivalent 2v2 |
| `LensVolume` | lens |
| `Rewind Volume` | rewind |
| `TwitchDarkenVolume` / `SnowglobeDarkenVolume` | assombrissement menu |
| `RGamePlaneLargeVolume` | carte de test |

Valeurs remarquables du `1v1 Volume` :

| Composant | Valeur |
|---|---|
| `Exposure_5` | `mode: 0` (automatique ?), `meteringMode: 2`, `fixedExposure: 10.7`, `compensation: -0.05`, limites `-10..10` |
| `Bloom` | `intensity: 0.114`, `scatter: 0.7` |
| `Tonemapping` | `active: 0` (désactivé dans `RGameDefaultVolume`) |
| `HDShadowSettings_2` | `maxShadowDistance: 500` |

**Piège** : un même volume contient `HDRISky`, `PhysicallyBasedSky` et
`ProceduralSky`. HDRP n'en rend qu'un (le dernier override actif), mais leur
présence simultanée rend le résultat dépendant de l'ordre et du mode. Pour une
nouvelle carte, choisir **un seul** type de ciel.

---

## 7. Éclairage

Prefabs de lumière (export) :

| Prefab | Usage |
|---|---|
| `Game Light 1v1 Day.prefab` | 1v1 jour (référencé par `RMapShared._lightingRigPrefab` GUID `0f8ea96f2705ac94f95e4192dd518d3d`) |
| `Game Light 1v1 Evening.prefab` | 1v1 soir |
| `Game Light 1v1 Night.prefab` | 1v1 nuit |
| `Game Light 2v2 Day.prefab` | 2v2 jour |
| `Game Light Env Template.prefab` | modèle |

Le `RMapShared` de `RGame1v1` référence `Game Light 1v1 Day.prefab`. Chaque
`GameSceneSO` alternatif (`RGame1v1_Evening`, `RGame1v1_Night`) correspond à une
variante de la même scène avec un autre lighting rig.

Skies disponibles : `HDRISky`, `PhysicallyBasedSky`, `GradientSky`,
`ProceduralSky`. Clouds : `VolumetricClouds.asset` (deux tailles). Brouillard
volumétrique : `VolumetricLighting.asset`, `VolumetricFogOfWarRayMarching.asset`,
`VolumetricWarFogSim.asset`, `VolumetricMaterial.asset`, `VolumeVoxelization.asset`.

**Important** : `VolumetricFogOfWarRayMarching.asset` fait 277 376 octets et
`VolumetricWarFogSim.asset` 157 122 octets. Ce sont des assets de **simulation
de brouillard** (textures/volumes), pas de simples profils de post-process.
Leur équivalent Unity 6 n'existe pas.

---

## 8. Shaders : état réel

Mesures du 29/10/2026 (détail dans
[`../../unity/3D_HDRP_FR.md`](../../unity/3D_HDRP_FR.md)) :

| Mesure | Valeur |
|---|---:|
| Shaders dans `Assets` | **729** |
| Dumps (`//DummyShaderTextExporter`) | **729** |
| Shaders dont le corps d’origine est présent | **0** |
| Dumps > 800 octets (métadonnées conservées) | **304** |
| Matériaux (`.mat`) | **1 209** (identique dans les exports 2022 et 2026) |
| Copies de `HDRP/Lit` | **53** (`HDRP_Lit.shader`, `HDRP_Lit_0.shader`, … `HDRP_Lit_51.shader`) |

AssetRipper a été utilisé en `ShaderExportMode.Dummy` : chaque shader garde son
nom et ses propriétés, mais son fragment renvoie une couleur unie.

```hlsl
float4 frag(Vertex_Stage_Output input) : SV_TARGET
{
    return _Color; // RGBA
}
```

Remappage appliqué : les 213 matériaux qui pointaient vers les copies
`HDRP/Lit` exportées ont été redirigés vers le shader du paquet HDRP 17.6
(`render_remap.py`, 1 874 références dans 302 fichiers). Les matériaux sont donc
éclairés correctement, mais les shaders **propres** au jeu (VFX, unités, FOW,
UI) restent des aplats.

**Ce que cela implique** :

- une unité peut être logiquement correcte et visuellement un aplat coloré ;
- le brouillard de guerre ne peut pas être fidèle sans réécrire le shader ;
- les écrans UI fonctionnent parce que leurs shaders TMP sont réels et que les
  couleurs sont réappliquées par code (`MenuController.PrepareScreen`).

**Ce qui ne restaure pas les shaders** : repasser en « niveau 3 ». Le niveau 3
concerne les **scripts** (`ScriptContentLevel`), pas les shaders
(`ShaderExportMode.Decompile`, autre réglage, également premium). Le HLSL
source n'existe pas dans un build Unity.

---

## 9. Recette : rendu d'une nouvelle carte

### Étape 1 — Pipeline

Vérifier que `SetupHdrp` a été exécuté : `GraphicsSettings.defaultRenderPipeline`
et les quatre niveaux de qualité doivent pointer vers `Assets/Settings/HDRP.asset`.

### Étape 2 — Ciel et volume

1. Créer un `Volume` global (priority 0) avec `VisualEnvironment`,
   `PhysicallyBasedSky` (un seul type de ciel), `Exposure`, `HDShadowSettings`.
2. Ne pas empiler `HDRISky` + `PhysicallyBasedSky` + `ProceduralSky`.
3. Ajouter `Bloom` et `Tonemapping` seulement si nécessaire : le défaut retail
   a `Tonemapping.active: 0`.

### Étape 3 — Lumière

1. Partir de `Game Light 1v1 Day.prefab`.
2. Placer le rig aux coordonnées de la carte.
3. Assigner le prefab à `RMapShared._lightingRigPrefab` (ou au champ équivalent
   du composant `Map` reconstruit).

### Étape 4 — Caméras

| Caméra | Réglage |
|---|---|
| main | perspective, TAA, `HDAdditionalCameraData`, volume mask sur le volume de carte |
| UI | perspective ou orthographique selon le HUD, `HDAdditionalCameraData`, compositing au-dessus de la main |

Dans le projet Unity 6, `MenuController` crée déjà une caméra orthographique
pour les menus. Une caméra de jeu est un ajout séparé, pas un remplacement.

### Étape 5 — Custom passes

Pour retrouver le surlignage :

1. créer un `CustomPassVolume` global ;
2. ajouter un `DrawRenderersCustomPass` (layer de sélection, override material) ;
3. ajouter un `FullScreenCustomPass` de composition ;
4. vérifier l'`injectionPoint` (le retail utilise `1` pour le highlight et `3`
   pour les barres).

Pour les barres de vie, il faut réimplémenter `ProgressBarCustomPass` : le
type retail n'existe pas en 17.6.

### Étape 6 — Validation

| Point | Attendu |
|---|---|
| Pipeline | pas de magenta, pas de noir |
| Ciel | un seul type actif |
| Ombres | `maxShadowDistance` cohérent avec la taille de carte |
| Highlight | contour visible sur une unité sélectionnée |
| FOW | masque présent (même approximatif) |
| UI | texte lisible, pas d'aplat blanc |

---

## 10. Limites

- Les shaders spécifiques au jeu ne sont pas récupérables depuis l’export :
  **729/729** sont des dumps, le code réel est en DXBC dans les bundles
  ([`../shaders_globaux/06_recettes.md`](../shaders_globaux/06_recettes.md)).
- Les custom passes retail (`ProgressBarCustomPass`, `BlurCustomPass`,
  `SceneCameraCopy`, `FogOfWarOverlayPass`) ne sont pas dans HDRP 17.6.
- Le rendu 3D du hangar n'est pas chargé par `MenuController`.
- Les assets de brouillard volumétrique retail n'ont pas d'équivalent direct.
- `HDRP High/Low` retail ne sont pas utilisés par le projet Unity 6 : ne pas
  comparer les captures avec ces profils.

Voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) pour les symptômes déjà
rencontrés (rendu noir, magenta, aplats).

Suite : [07_outils.md](07_outils.md).
