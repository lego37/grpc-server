# AssetRipper et les shaders

Statut : analyse faite le 29/10/2026 sur `Other Tools\AssetRipper-src`.
But : comprendre pourquoi 710 shaders sortent en aplat et ce qu'un export
« niveau 3 » changerait reellement.

## Ce que fait l'export actuel

Le projet a ete exporte avec `ShaderExportMode.Dummy` (valeur par defaut).

`DummyShaderTextExporter` :

1. ecrit `Shader "<nom retail>"` et recopie les **proprietes** serialisees
   (`ParsedForm.PropInfo`) : noms, types, valeurs par defaut ;
2. choisit un **template generique** via `TemplateList.GetBestTemplate` ;
3. ecrit le corps du template, precede de `//DummyShaderTextExporter` ;
4. recopie le `Fallback` et le `CustomEditor`.

Les quatre templates sont dans
`Source/AssetRipper.Export.UnityProjects/Shaders/Templates/` :

| Template | Proprietes requises | Rendu |
| --- | --- | --- |
| `Default` | aucune | aplat |
| `SingleTexture` | `_MainTex` (Texture) | texture non eclairee |
| `SingleColor` | `_Color` (Color) | aplat colore |
| `TransparentDiffuse` | `_MainTex` + `_Color` | texture + alpha |

La selection prend le template qui matche le plus de proprietes requises.
Un shader Shader Graph comme `Shader Graphs/AfterBurnerShader` ne correspond
a aucun template specifique : il tombe sur `SingleColor` ou `Default`, d'ou le
`return _Color; // RGBA` observe dans les 710 shaders du projet.

## Les trois modes d'export

`Source/AssetRipper.Export/Configuration/ShaderExportMode.cs` :

| Mode | Effet | Disponibilite |
| --- | --- | --- |
| `Dummy` | shader generique compilable | gratuit (defaut) |
| `Yaml` | asset Unity brut, pas de `Shader.Find` | gratuit |
| `Decompile` | HLSL decompile depuis le bytecode | **premium** |

`ShaderExportModeDropDownSetting.cs` associe `Decompile` a
`GameFileLoader.Premium`. Dans le code open source,
`ProjectExporter.Overrides.cs` ne traite que `Yaml` et retombe sur `Dummy`
pour tout le reste : **l'exporteur Decompile n'est pas dans le depot public**.

## « Niveau 3 » : scripts, pas shaders

`ScriptContentLevel` a quatre valeurs (`Level0` a `Level3`).
`Level3` est lui aussi associe a `GameFileLoader.Premium`.

- `Level2` (utilise pour ce projet) donne les signatures de methodes : c'est
  pourquoi `RGame.dll` ne contient que des stubs.
- `Level3` decompilerait le corps des methodes : il pourrait debloquer la
  **simulation de partie**, pas les visuels.
- Les shaders dependent d'un **autre** reglage (`ShaderExportMode.Decompile`),
  egalement premium.

Conclusion : re-ripper en « niveau 3 » n'a de sens que pour le code de jeu, et
seulement avec une licence premium. Cela ne restaure pas les shaders.

## Pourquoi les shaders ne sont pas recuperables tels quels

Un build Unity stocke les shaders **compiles** : bytecode GPU par plateforme
(DXBC/DXIL, SPIR-V, Metal) plus une forme analysee (`ParsedForm`) qui decrit
les proprietes, les passes et les etats de rendu. Le HLSL source n'est pas
dans le build, et un shader Shader Graph n'existe que sous forme compilee.

Sans decompilateur de bytecode GPU, le graphe d'origine est perdu. C'est une
limite du format, pas un bug d'AssetRipper.

## Remappage pragmatique (applique le 29/10/2026)

Deux constats ont change la strategie :

1. AssetRipper a exporte **52 copies** de `HDRP/Lit` (`Assets/Shader/HDRP_Lit.shader`,
   `HDRP_Lit_0.shader` ... `HDRP_Lit_51.shader`), toutes nommees `HDRP/Lit`.
   Les 213 materiaux pointent vers ces copies, pas vers le shader du paquet.
2. Les materiaux `SG_ArmyColorMaster` (120), `SG_ArmyColorEnv` (81),
   `SG_ArmyColorGlass` (17) et `SG_ArmyColorHQ` (11) ont ete serialises par un
   Shader Graph HDRP Lit : ils portent deja `_BaseColor`, `_MaskMap`,
   `_NormalMap`, `_EmissiveColorMap`, `_SurfaceType`, `_AlphaCutoffEnable`,
   `_RenderQueueType`, etc. Seul l'albedo s'appelle `_MainTex` au lieu de
   `_BaseColorMap`.

Outils ecrits et **appliques le 29/10/2026** :

- `serveur/analysis/shader_remap.py` : remappe les copies exportees vers les
  shaders du paquet par **nom** (`HDRP/Lit`, `HDRP/Unlit`, `HDRP/Decal`).
  Resultat : **225 materiaux** reecrits (213 `HDRP/Lit`, 11 `HDRP/Unlit`,
  1 `HDRP/Decal`), sauvegarde `E:\BattleAces_shader_remap_backup`.
- `serveur/analysis/hdrp_material_fix.py` : pour les familles `SG_ArmyColor*`,
  duplique l'entree `_MainTex` en `_BaseColorMap` puis remplace `m_Shader` par
  le vrai `HDRP/Lit` du paquet. Resultat : **229 materiaux** reecrits
  (120 Master, 81 Env, 17 Glass, 11 HQ), sauvegarde
  `E:\BattleAces_hdrp_mat_backup`.

Preuve editeur : la sonde `SceneProbe3D` sur `AdvancedBlink_Model.prefab`
instancie 7 renderers, dont 6 en `HDRP/Lit` avec `_BaseColorMap`; la geometrie
est rendue par `SubmitRenderRequest`. Le menu HDRP affiche desormais les
vignettes de cartes (avant le remappage elles etaient noires).

Resultat : unites et batiments textures et eclaires avec normal map et
emission, sans ecrire un shader. Les familles `SG_TerrainBlend` (31),
`SG_UI_Portrait` (60), `Sprite Shaders Ultimate` (26) et `Graphy` restent des
aplats : melange multi-textures ou shaders UI sans equivalent HDRP direct.

## Piste d'amelioration concrete

Plutot que de viser une restitution impossible, on peut rendre l'export
**semantiquement correct** :

1. lire `ParsedForm` : nom, proprietes, tags de SubShader, etats de pass
   (`Blend`, `Cull`, `ZWrite`, `ZTest`, `Queue`, `Keywords`) ;
2. classer le shader en famille : lit opaque, lit transparent, unlit,
   additif, VFX ;
3. emettre un shader de la famille avec les **memes proprietes** et les
   **memes etats de rendu** ;
4. conserver les noms de proprietes retail (`_BaseColor`, `_MainTex`,
   `_EmissionColor`, `_NormalMap`) pour que les 1 211 materiaux existants
   continuent de pointer dessus sans remap.

Resultat attendu : textures, couleurs, transparence et eclairage corrects au
lieu d'aplats, sans toucher aux materiaux ni aux prefabs.

Cette amelioration peut se faire soit dans une fourche d'AssetRipper (nouvel
exporteur C#), soit cote projet Unity (shaders de remplacement + remap des
materiaux par nom de shader d'origine). La seconde option est plus rapide a
valider et ne depend pas d'un re-export complet.

## Fichiers lies

- `3D_HDRP_FR.md` : installation HDRP et etat du rendu.
- `serveur/analysis/render_remap.py` : remappage des references HDRP/Core/VFX.
