# 01 — Inventaire des assemblies et packages

Toutes les valeurs viennent de `_lot22_inventory.py` (croisement table
`MonoScript`, instances posées, `ScriptingAssemblies.json`).

Colonnes :

- **#scripts** : nombre de classes `MonoScript` de l'assembly présentes dans le
  joueur (⇒ assembly compilée, voir [`00`](00_sources_et_preuves.md) §4) ;
- **#cls. posées / #inst.** : classes réellement attachées à un asset et
  nombre total d'instances ;
- **verdict** : `assets` (composants), `code` (types référencés par le code de
  jeu), `code+assets`, `éditeur`, `non` (aucun usage prouvé), `?` = assembly du
  jeu / Unity générique (hors périmètre).

## 1. Bibliothèques tierces

| Assembly | Version (indic.) | #scripts | #cls. posées | #inst. | Verdict |
|---|---|---:|---:|---:|---|
| `Animancer` | 0.25 / 8.x | 116 | 2 | 935 | **assets** (LOT-06/21) |
| `DoozyRuntime` | 4.x | 454 | 47 | 14 377 | **code+assets** (LOT-12/21) |
| `Flexalon` | 4.x | 28 | 3 | **1 253** | **assets** — *nouveau* |
| `MagicaClothV2` | 2.x | 89 | 5 | **21** | **assets** — *nouveau* |
| `Febucci.TextAnimator.Runtime` | 1.x | 72 | 16 | 57 | **assets** (LOT-21) |
| `Febucci.TextAnimator.TMP.Runtime` | 1.x | 2 | 1 | 22 | **assets** (LOT-21) |
| `Tayx.Graphy` | 1.x | 23 | 16 | 16 | **assets** — *outil dev* |
| `SimpleFileBrowser.Runtime` | 1.0.0.0 | 16 | 11 | 12 | **assets** — *outil dev* |
| `CommandTerminal` | 1.x | 7 | 1 | 1 | **code+assets** |
| `UI.Compass` | 1.x | 4 | 4 | 14 | **code+assets** — *nouveau* |
| `UnityUIExtensions` | 3.x | 153 | 2 | 125 | **assets** |
| `VolumetricWarFogRuntime` | 1.x | 6 | 2 | 12 | **code+assets** (LOT-09) |
| `Vuplex.WebView` | 4.x | 88 | 8 | 14 | **assets** (LOT-21) |
| `Vuplex.WebViewDemos` | 4.3 | 8 | 1 | 1 | **assets** — *démo livrée* |
| `DOTween.dll` | 1.2.x | 2 | 1 | 1 | **assets** (settings) |
| `Sirenix.Serialization.Config.dll` | 4.7.1 | 1 | 1 | 1 | **assets** (settings) |
| `Bugsnag` | 7.x | 2 | 1 | 1 | **assets** (settings) |
| `MEC` | 2.x | 1 | 0 | 0 | **code** (`CoroutineHandle`) |
| `Tommy` | 3.x | 2 | 0 | 0 | **code** (TOML) |
| `Facepunch.Steamworks.Win64` | 1.52 | — | — | — | **code** (LOT : `steam/`) |
| `ALINE` | 1.7.x | 9 | 0 | 0 | **code** (`Drawing.CommandBuilder`) |
| `UltEvents` | 3.x | 27 | 0 | 0 | **code marginal** (`PersistentArgument`) |
| `HonkPerf.NET.Core` / `.RefLinq` | 1.0 | 0 | 0 | 0 | **non** |
| `Silk.NET.Maths` | 2.9 | 0 | 0 | 0 | **indirect** (Unity) |
| `GoogleApiFree` | — | 1 | 0 | 0 | **non** |
| `CsvUtil` | — | 1 | 0 | 0 | **non** (éditeur) |
| `com.hextantstudios.utilities` | — | 1 | 0 | 0 | **non** (éditeur) |
| `UniversalRenameTool` | — | 4 | 0 | 0 | **non** (éditeur) |
| `AutoTranslateUI` | — | 1 | 0 | 0 | **non** (éditeur) |
| `SimpleInterfaceTranslateApi` | — | 1 | 0 | 0 | **non** |
| `Sirenix.Serialization.dll` / `.Utilities.dll` | 4.7.1 | 3 / 2 | 0 | 0 | **éditeur** (attributs) |
| `Sirenix.OdinInspector.Modules.UnityLocalization` | 4.7.1 | 1 | 0 | 0 | **éditeur** |

## 2. Packages Unity officiels

| Assembly | Version | #scripts | #cls. posées | #inst. |
|---|---|---:|---:|---:|
| `UnityEngine.UI` | 1.0 | 78 | 24 | 52 339 |
| `Unity.TextMeshPro` | 3.0 | 54 | 8 | 6 742 |
| `Unity.Localization` | 1.5.2 | 144 | 7 | 5 198 |
| `Unity.RenderPipelines.HighDefinition.Runtime` | 14.0.11 | 268 | 34 | 1 747 |
| `Unity.Timeline` | 1.7.6 | 61 | 10 | 438 |
| `Unity.InputSystem` | 1.7.0 | 313 | 5 | 181 |
| `Unity.RenderPipelines.Core.Runtime` | 14.0.11 | 152 | 34 | 121 |
| `Unity.VisualEffectGraph.Runtime` | 14.0.11 | 46 | 2 | 104 |
| `Unity.Splines` | 2.6.1 | 32 | 1 | 6 |
| `Unity.VisualScripting.Core/.Flow/.State` | 1.9.4 | 323/357/25 | 2/1/2 | 6/2/4 |
| `Unity.Postprocessing.Runtime` | — | 50 | 2 | 5 |
| `Unity.Addressables` / `ResourceManager` | 1.21.21 | 24 / 42 | 0 | 0 |
| `Unity.Burst` / `Unity.Collections` / `Unity.Mathematics` | 1.8 / 2.4 / 1.3 | 27/46/75 | 0 | 0 |
| `Unity.AI.Navigation`, `Unity.Profiling.Core`, `Unity.ScriptableBuildPipeline`, `Unity.InternalAPIEngineBridge.013` | — | 2–5 | 0 | 0 |
| `Unity.Postprocessing.Runtime` | — | 50 | **0** | **0** |
| `Autodesk.Fbx`, `Unity.Formats.Fbx.Runtime` | — | 114 / 1 | 0 | 0 |
| `Unity.MemoryProfiler`, `Unity.Recorder` | — | 1 | 0 | 0 |

> **`Unity.Postprocessing.Runtime`** : 50 classes compilées mais **aucun**
> composant posé — les effets (Bloom, Vignette, Fog, MotionBlur,
> ChromaticAberration) utilisés sont ceux de **HDRP**
> (`Unity.RenderPipelines.HighDefinition.Runtime`), pas du stack
> PostProcessing. Même nom de classe (`Bloom`, `Vignette`, …), assembly
> différente : c'est exactement le cas que la clé `assembly|classe` tranche.

## 3. Assemblies du jeu (hors périmètre tiers, pour référence)

| Assembly | #scripts | #cls. posées | #inst. |
|---|---:|---:|---:|
| `RGame` | 1 577 | **597** | 25 347 |
| `RGame.UI.DoozyRuntime.Bindy` | 33 | 16 | 198 |
| `RGame.Util` | 45 | 5 | 107 |
| `RGame.ObjectiveFramework` | 15 | 5 | 6 |
| `Assembly-GraphicMaterialOverride` | 11 | 5 | 5 437 |
| `Assembly-CSharp` | 84 | 7 | 11 |
| `RGame.Collections`, `RGame.FMath`, `RGame.Generated`, `RGame.Interfaces`, `RGame.ConfigLoader`, `RGame.VariableRegister`, `RGame.Const`, `RGame.Instrumentation`, `RGame.OdinInspector.Attributes`, `UnityEngineExtensions`, `Assembly-CSharp-firstpass`, `FbxBuildTestAssets` | 1–58 | 0 | 0 |

## 4. Totaux

| Mesure | Valeur |
|---|---:|
| `MonoBehaviour` résolus | **114 857** |
| Non résolus | **23** (21 « missing script » + 2 ressources *builtin*) |
| Classes distinctes posées | **886** (887 avec `<unresolved>`) |
| Classes `MonoScript` du joueur | **5 302** |
| Assemblies avec ≥ 1 classe posée | **35** sur 82 |
