# 05 — Packages livrés mais non utilisés (ou marginaux)

Un package est déclaré **non utilisé** uniquement si **les deux** preuves sont
négatives : aucun composant posé **et** aucun type référencé par les sources de
jeu. Pour chacun, le nombre de classes `MonoScript` rappelle que l'assembly est
bien compilée dans le build (Unity ne strippe pas) — c'est précisément pourquoi
la preuve par assets est nécessaire.

## 1. Non utilisés (0 composant, 0 référence de type) — **13 assemblies**

| Assembly | #scripts | Nature | Rôle prévu | Preuve négative |
|---|---:|---|---|---|
| `HonkPerf.NET.Core` | 0 | lib LINQ sans allocation | accélérateur | 0 type dans le jeu ; aucune `MonoScript` |
| `HonkPerf.NET.RefLinq` | 0 | idem | `RefLinq` | 0 type |
| `GoogleApiFree` | 1 | wrapper API Google | services Google | 0 type |
| `CsvUtil` | 1 | utilitaire CSV (éditeur) | import/export CSV | 0 type |
| `com.hextantstudios.utilities` | 1 | utilitaires éditeur | helpers éditeur | 0 type |
| `UniversalRenameTool` | 4 | outil de renommage éditeur | renommage en masse | 0 type |
| `AutoTranslateUI` | 1 | traduction auto UI | traduction | 0 type |
| `SimpleInterfaceTranslateApi` | 1 | API de traduction | traduction runtime | 0 type |
| `Unity.MemoryProfiler` | 1 | profiler mémoire | debug | 0 type |
| `Unity.Recorder` | 1 | capture vidéo | debug | 0 type |
| `Unity.AI.Navigation` | 5 | NavMesh Unity | pathfinding | 0 composant (pathfinding natif `Simulation.dll`) |
| `Assembly-CSharp-firstpass` | 4 | assembly firstpass | — | 0 type |
| `FbxBuildTestAssets` | 1 | test FBX | — | 0 type |

## 2. `Sirenix` (Odin) — éditeur uniquement

| Assembly | #scripts | #cls. posées | Verdict |
|---|---:|---:|---|
| `Sirenix.OdinInspector.Attributes` | (attributs) | 0 | **éditeur** |
| `Sirenix.OdinInspector.Modules.UnityLocalization` | 1 | 0 | éditeur |
| `Sirenix.Serialization` | 3 | 0 | éditeur |
| `Sirenix.Utilities` | 2 | 0 | éditeur |
| `Sirenix.Serialization.Config` | 1 | **1** | asset `GlobalSerializationConfig` |

- Les 8 attributs maison `Uncapped.OdinInspector.*` sont
  `[Conditional("UNITY_EDITOR")]` → absents du build joueur (LOT-21
  `services/13_odin_sirenix.md`).
- Le seul objet Odin **présent sur un asset** est `GlobalSerializationConfig`
  (asset de configuration dans `resources.assets`), pas un composant de scène.
- **Aucun** `MonoBehaviour` Odin posé ; aucune référence de type Odin dans les
  sources de jeu.

⇒ **Odin est un outil d'éditeur** : il n'a aucun effet à l'exécution.

## 3. `ALINE` et `UltEvents` — référencés mais sans composant

| Assembly | #composants | Référence code | Verdict |
|---|---:|---|---|
| `ALINE` | 0 | `Drawing.CommandBuilder` (champ de `Uncapped.AIManager` et `Uncapped.DebugDrawingJob`) | **utilisé (code)** → [`04`](04_packages_utilises.md) §9 |
| `UltEvents` | 0 | `UltEvents.PersistentArgument` (champ de `Uncapped.CallbackEventLabel`) | **marginal** |

`UltEvents` est un cas **limite** : le nom de type est référencé une seule fois,
comme type d'un champ `[HideInInspector] public PersistentArgument ArgumentRef;`
de la struct `CallbackEventLabel` — vestige de sérialisation d'événement, sans
composant `UltEventHolder` posé (0/27 classes). À considérer comme
**non fonctionnel** dans le build, mais le type est bien présent dans le code.

## 4. `Silk.NET.Maths` — dépendance indirecte

- 0 composant, 0 type référencé **de façon non ambiguë** (`Plane` existe aussi
  dans `UnityEngine.CoreModule`, `Unity.Mathematics` et `System.Numerics` —
  les usages trouvés sont `Plane[] _frustumPlanes`, donc `UnityEngine.Plane`).
- L'assembly est livrée (`Assets/Plugins/Silk.NET.Maths.dll`) et compilée
  (33 777 méthodes `Silk.NET`), mais c'est une **dépendance transitive** de
  `Unity.RenderPipelines.*` (via `Unity.Mathematics`) plutôt qu'un usage direct.
- Verdict : **indirect**, pas un usage de gameplay.

## 5. `Vuplex.WebViewDemos` — démo livrée

- 1 classe posée : `CanvasWebViewDemo` sur le `GameObject`
  `Scripting API Example`, dans `2fa2b6e7…` (bundle UI).
- Conclusion : la **démo** de Vuplex est livrée et posée dans un prefab
  d'exemple, sans lien avec l'écran de conformité coréenne (LOT-21
  `services/10_webview_vuplex.md`).

## 6. Scripts de démonstration posés (hors packages)

| Classe | Assembly | Emplacement |
|---|---|---|
| `SamplesShowcase` | `Assembly-CSharp` | `DATA` — GO `Volumetric Samples Collection` (échantillon HDRP) |
| `ShowOneButtonPopup` | `Assembly-CSharp` | `DATA` — GO `Two Buttons Popup` (exemple Doozy) |
| `ProceduralSky`, `Overlay`, `Glitch`, `Scanlines`, `ScreenFuzz` | `Assembly-CSharp` | bundles de cartes / RichFX (échantillons) |

⇒ des **échantillons de packages** sont livrés dans le build (sans jeu
fonctionnel associé) ; ils ne doivent pas être confondus avec des usages de
gameplay.
