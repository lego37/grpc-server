# 3D et HDRP - etat et faisabilite

Statut : **HDRP installe, premier rendu menu en cours de validation**. Ce
document fige les mesures faites apres le build #14 pour decider de la suite.

## Mesures verifiees (29/10/2026)

| Mesure | Valeur |
| --- | --- |
| Shaders dans `Assets` | 728 |
| Shaders factices AssetRipper | **710** (marqueur `//DummyShaderTextExporter`) |
| Shaders reels | **18**, uniquement les shaders TMP (`TMP_SDF*`, `TMP_Bitmap*`, `TMP_Sprite`) |
| Materiaux | 1 211 |
| Package HDRP local | **present** : `com.unity.render-pipelines.high-definition` **17.6.0**, 321,9 Mo, dans `...\6000.6.7f1\Editor\Data\Resources\PackageManager\BuiltInPackages` |
| `Packages/manifest.json` | aucun package de render pipeline declare |

## Ce que font les shaders factices

AssetRipper n'exporte pas le corps des shaders. Chaque shader garde son nom et
ses proprietes, mais son `frag` renvoie une couleur unie :

```hlsl
float4 frag(Vertex_Stage_Output input) : SV_TARGET
{
    return _Color; // RGBA
}
```

Consequence : toutes les unites, le terrain, les VFX et les projectiles
s'affichent en aplats de couleur. Ce n'est pas un probleme de pipeline, c'est
un probleme de **corps de shader absent**.

## Installation HDRP 17.6.0 (29/10/2026)

Etapes appliquees, dans cet ordre :

1. **Sauvegardes** : `Packages/manifest.json`, `ProjectSettings/GraphicsSettings.asset`
   et `QualitySettings.asset` copies sur `E:\` avant modification.
2. **Dump des references** : `ScriptRefDump` etendu aux `.asset`
   (`SCRIPTREF_ASSETSCAN=1`) ; 856 references distinctes, dont 69 venant des
   DLL de rendu retail.
3. **Remappage** : `render_remap.py` reecrit 1 874 references dans 302
   fichiers vers les scripts des paquets (`fileID: 11500000`). Sauvegarde
   dans `E:\BattleAces_renderref_backup`.
4. **Retrait des DLL retail** vers `E:\BattleAces_retail_render_dll_backup` :
   HDRP Runtime, Core Runtime, HDRP Config, VisualEffectGraph.
5. **Manifest** : ajout de `com.unity.render-pipelines.high-definition`,
   `-config`, `core`, `shadergraph`, `visualeffectgraph` en 17.6.0
   (tous presents dans les BuiltInPackages de l'editeur).
6. **Conflits d'assemblies** : Unity 6.7 fournit Burst, Collections,
   Profiling.Core et Mathematics en modules/paquets. Les copies retail
   `Unity.Burst.dll`, `Unity.Burst.Unsafe.dll`, `Unity.Collections.dll`,
   `Unity.Collections.LowLevel.ILSupport.dll`, `Unity.Profiling.Core.dll` et
   `Unity.Mathematics.dll` ont ete retirees (meme sauvegarde).
7. **Asset HDRP** : `SetupHdrp.cs` cree `Assets/Settings/HDRP.asset` et
   l'affecte a `GraphicsSettings.defaultRenderPipeline` et aux niveaux de
   qualite. `HDRenderPipelineGlobalSettings` est **internal** en 17.6 ; il est
   cree par HDRP lui-meme, avec repli par reflexion sur `Ensure`.

### Pieges rencontres

- `HDRenderPipelineGlobalSettings.Ensure` echoue dans ce projet :
  `RenderPipelineGlobalSettingsUtils.TryEnsure` appelle
  `CoreUtils.LoadAllAssets`, qui parcourt **tous les types charges**. Une DLL
  retail cassee (`Assets/Plugins/RGame.UI.DoozyRuntime.Bindy.dll`, type
  `EnumToValueTransformer`1`) leve une `TypeLoadException`, qui remonte en
  `TargetInvocationException`. Contournement : creer l'asset au chemin par
  defaut d'HDRP (`Assets/HDRPDefaultResources/HDRenderPipelineGlobalSettings.asset`)
  via `RenderPipelineGlobalSettingsUtils.Create(Type, path)`, puis
  l'enregistrer avec `EditorGraphicsSettings.SetRenderPipelineGlobalSettingsAsset`.
  Les appels suivants a `Ensure` chargent alors l'asset par chemin et ne
  passent plus par `LoadAllAssets`.
- `RGame.dll` (retail) est compile contre HDRP 14 et reference
  `UnityEngine.Rendering.HighDefinition.IPostProcessComponent` (deplace dans
  Core en 17.6) et `HDCameraUI` (supprime). Son chargement pendant
  l'initialisation d'HDRP leve une `TypeLoadException` et casse le
  constructeur de `HDRenderPipeline` (rendu noir). Il a ete deplace dans
  `E:\BattleAces_retail_rgame_dll_backup`. Les builds player excluaient deja
  les `RGame*.dll` et l'application n'utilise aucun de leurs types.
- Les scripts de post-traitement retail (`Assets/Scripts/Assembly-CSharp/IE/RichFX/`,
  40 composants, plus `Colorblindness.cs`) ont ete decompiles **sans
  initialiseurs de champs** par AssetRipper Level2. S'y ajoute une copie
  exportee de `ProceduralSky` (`Assets/Scripts/Assembly-CSharp/UnityEngine/Rendering/HighDefinition/`),
  derivee de `SkySettings`. Or
  `VolumeComponent.FindParameters` appelle `VolumeDebugData.AddVolumeParameterDebugId`
  **avant** de verifier la nullite, sous `UNITY_ENABLE_CHECKS` (donc en
  editeur). Un seul champ `VolumeParameter` nul fait echouer
  `HDRenderPipeline..ctor` :

  ```
  NullReferenceException: VolumeDebugData.AddVolumeParameterDebugId
    <- VolumeComponent.FindParameters
    <- VolumeComponent.OnEnable
    <- VolumeManager.EvaluateVolumeDefaultState
    <- HDRenderPipeline..ctor (HDRPipeline.cs:647)
  ```

  Correctif : `serveur/analysis/fix_volume_params.py` ajoute un initialiseur
  type a chacun des **137 champs** des **42 fichiers** (sauvegarde
  `E:\BattleAces_richfx_backup`). Les valeurs par defaut sont sans effet
  visuel : les profils de volume serialises les ecrasent au chargement ; elles
  servent uniquement a creer un etat par defaut non nul. Deux types ont
  echappe au premier passage : `CGAFilter.colorPalette`
  (`ColorPaletteTypeParam`, suffixe `Param` et non `Parameter`) et
  `ProceduralSky` (base `SkySettings`, pas `VolumeComponent`).
  `Assets/App/Editor/VolumeAudit.cs` instancie les 94 types derives de
  `VolumeComponent` et signale les champs encore nuls : a relancer apres
  toute nouvelle extraction de scripts retail.
- HDRP ignore `Camera.clearFlags` / `Camera.backgroundColor` : il dessine le
  ciel defini par le profil de volume par defaut. Pour garder le fond sombre
  du menu, `MenuController` force par reflexion
  `HDAdditionalCameraData.clearColorMode = Color` et `backgroundColorHDR`
  sur la couleur du menu.
- `Runtime/Deprecated.cs` d'HDRP redeclare des classes partielles
  (`HDAdditionalLightData`, `HDRenderPipelineGlobalSettings`, ...). Un
  remappage par nom de type sans score de fichier associe le mauvais GUID.
  `render_remap.py` privilegie le fichier dont le nom egale le type.
- Les types `UnityEngine.Rendering.UI.DebugUIHandler*` n'existent plus dans
  Core 17.6 : ils restent non resolus et deviennent des scripts manquants dans
  `Assets/Resources/DebugUICanvas.prefab` (outil de debug du renderer, non
  instancie par le jeu).
- `HDCameraUI` (type editor retail, reference par `RGameManagers.unity`) n'a
  pas d'equivalent runtime : composant sans script, sans effet en jeu.
- Les assets retail `Assets/MonoBehaviour/HDRP *.asset` viennent d'HDRP 14
  (Unity 2022) : ils ne sont pas reutilises, un asset neuf est cree.

## Conclusion sur HDRP (29/10/2026)

- HDRP 17.6.0 est installe et actif : `Assets/Settings/HDRP.asset` est affecte
  a `GraphicsSettings` et aux 4 niveaux de qualite.
- Le menu reel est rendu par HDRP. Preuve :
  `E:\BattleAces_hdrp_menu7.png` (fond navy, cartes `1vAI` / `2v2` / `1V1`,
  vignettes texturees). Le ciel HDRP recouvrait le fond sombre ; il est
  desactive par `HDAdditionalCameraData.clearColorMode = Color`.
- Player #17 confirme le meme rendu en 1600x900
  (`E:\BattleAces_p17_menu.png`, `E:\BattleAces_p17_replay.png`) et ne
  journalise plus aucune exception TMP.
- Les 454 materiaux remappes (`shader_remap.py` + `hdrp_material_fix.py`)
  chargent leurs textures : la sonde `SceneProbe3D` rend la geometrie de
  `AdvancedBlink_Model` et `Advancedbot_Model` via `SubmitRenderRequest`.
- Limite connue : une sonde hors Play mode ne rend qu'une frame, donc
  l'exposition automatique HDRP n'a pas le temps de s'adapter. Les images de
  sonde sont soit blanches (materiau clair, bloom), soit tres sombres
  (materiau sombre, EV fixe). En player continu, l'adaptation se fait
  normalement. Ne pas conclure d'un PNG de sonde que l'exposition est cassée.

## Piste pragmatique (conservee pour memoire)

1. Ecrire une petite famille de shaders de remplacement : `Lit`, `Unlit`,
   `Transparent`, `Additive`, `VFX`.
2. Remapper les 1 211 materiaux par famille de nom de shader d'origine
   (les noms retail sont conserves) en gardant `_BaseColor`, `_MainTex`,
   `_EmissionColor`.
3. Verifier le rendu dans la scene de match avant d'envisager HDRP.

Cette etape a ete remplacee par le remappage vers les shaders HDRP du paquet :
elle reste la solution de repli si un materiau n'a pas d'equivalent HDRP.

## Blocage independant du rendu

`RGame.dll` exporte ne contient que des stubs : la simulation de partie reelle
reste impossible. Le rendu 3D peut etre ameliore, mais il affichera des
donnees de replay appliquees par type de commande, pas une simulation exacte.
