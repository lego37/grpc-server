# 01 — Identité et structure de `RGame`

**Rôle** : établir ce qu'est matériellement `RGame.dll`, quels assemblys
l'entourent, comment le code est réparti et quelles dépendances il porte.

**Preuves principales** : `serveur/analysis/uint32_test/RGame.dll` (assembly
managée exportée), en-tête PE/CLR, table des assemblys référencés, inventaire
des 2 125 fichiers `.cs` de `DiffableCs/RGame`, dump de `GameAssembly.dll`.

---

## 1. Identité du binaire

| Propriété | Valeur | Preuve |
|---|---|---|
| Nom | `RGame` | `AssemblyName` |
| Version | `0.0.0.0` | `AssemblyName` |
| Culture | neutre | `AssemblyName` |
| Architecture | `MSIL` | `AssemblyName` |
| Format | PE32 avec en-tête CLR | inspection PE |
| Taille exportée | 8 375 808 octets | `serveur/analysis/uint32_test/RGame.dll` |
| Emplacement retail | `Battle Aces_Data/Managed/RGame.dll` | arborescence du player |
| Build de référence | `37822`, Unity `2022.3.40f1`, IL2CPP | journaux et binaire |

**Distinction capitale** : dans le player retail, `GameAssembly.dll` contient
le code IL2CPP compilé en C++. Le `RGame.dll` présent à côté est une assembly
managée de **métadonnées** dont les corps de méthodes sont des stubs. Elle
sert à la réflexion, aux attributs et au chargement de types, pas à exécuter
la logique.

```text
Battle Aces.exe
  -> UnityPlayer.dll
       -> GameAssembly.dll          (code IL2CPP réel)
       -> Battle Aces_Data/Managed/RGame.dll   (métadonnées, stubs)
       -> Plugins/x86_64/Simulation.dll        (simulation native)
       -> Plugins/x86_64/aiprogram.dll         (IA native)
       -> Plugins/x86_64/fuzzylogicai.dll      (IA floue)
```

Conséquence pour l'analyse : les **signatures**, **champs**, **offsets**,
**attributs** et **relations de types** de `RGame.dll` sont fiables. Les
**comportements** doivent être lus dans `GameAssembly.dll`, par désassemblage
ou par observation du client.

---

## 2. Les assemblys satellites

`RGame.dll` référence dix assemblys `RGame.*` :

| Assembly | Fichiers `.cs` | Type de contenu | Référencé |
|---|---:|---|---|
| `RGame.Generated` | 816 | protobuf, clients gRPC, tables générées | oui |
| `RGame.Collections` | 76 | sparse sets, buffers natifs, vues | oui |
| `RGame.Util` | 56 | `FSM<T>`, extensions, helpers | oui |
| `RGame.UI.DoozyRuntime.Bindy` | 40 | bindings, converters, transformers | oui |
| `RGame.ObjectiveFramework` | 24 | assembly d'objectifs séparée | oui |
| `RGame.Interfaces` | 18 | interfaces partagées | oui |
| `RGame.VariableRegister` | 18 | variables, options, environment | oui |
| `RGame.ConfigLoader` | 8 | TOML, ligne de commande | oui |
| `RGame.Const` | 4 | constantes globales | oui |
| `RGame.Instrumentation` | 4 | `ProfilerTimings` | oui |

Deux assemblys ne sont **pas** référencés par `RGame.dll` :

- `RGame.FMath` (15 fichiers) : math fixe (`F32`, `F64`, `Fixed32`, `Fixed64`,
  vecteurs, quaternions). Il est utilisé par la simulation ou par d'autres
  assemblys, pas par le code managé de `RGame`.
- `RGame.OdinInspector.Attributes` (10 fichiers) : attributs editor
  (`CaptureParentValues`, `HexNumeric`, `ShowTranslation`, etc.). `RGame.dll`
  référence à la place `Sirenix.OdinInspector.Attributes`. Le dossier
  `DiffableCs/RGame.OdinInspector.Attributes` est donc un **doublon source**
  ou une assembly editor, pas une dépendance runtime.

### 2.1 Le cas `RGame.ObjectiveFramework`

Il existe deux ensembles distincts :

- `DiffableCs/RGame/Uncapped/ObjectiveFramework/` : **92 fichiers**,
  namespace `Uncapped.ObjectiveFramework`, runtime des objectifs (FTUE,
  tutoriels, conditions, actions). Ils sont compilés dans `RGame.dll`.
- `DiffableCs/RGame.ObjectiveFramework/` : **24 fichiers**, assembly séparée
  référencée par `RGame.dll`. Elle porte les types générés et quelques
  helpers.

Ne pas déduire le contenu de l'un du contenu de l'autre.

---

## 3. Répartition des namespaces

Inventaire des 2 109 fichiers de `DiffableCs/RGame/Uncapped` :

| Namespace | Fichiers |
|---|---:|
| `Uncapped` | 1 306 |
| `Uncapped.UI` | 476 |
| `Uncapped.ObjectiveFramework` | 92 |
| `Uncapped.Signals` | 84 |
| `Uncapped.Systems` | 50 |
| `Uncapped.AI` | 22 |
| `Uncapped.UI.Doozy.Runtime.Bindy.Transformers` | 19 |
| `Uncapped.FuzzyLogicAI.Debug` | 14 |
| `Uncapped.UI.Signals` | 10 |
| `Uncapped.FogOfWar` | 8 |
| `Uncapped.Systems.Settings` | 6 |
| `Uncapped.Collections` | 5 |
| `Uncapped.UI.DragAndDrop` | 4 |
| `Uncapped.Utils` | 4 |
| `Uncapped.Extensions` | 3 |
| `Uncapped.Collections.ComponentBuffers` | 2 |
| `Uncapped.UI.Doozy.Runtime` | 2 |
| `Uncapped.OdinInspector` | 1 |
| `Uncapped.Assets.RGame.Scripts.Decks` | 1 |

Le namespace racine `Uncapped` concentre à lui seul 62 % des fichiers : c'est
un flat namespace historique, pas une architecture en couches. Les
sous-dossiers ne correspondent pas toujours à des namespaces.

---

## 4. Répartition des types

Toujours sur `RGame/Uncapped` (2 109 fichiers, un type principal par fichier) :

| Kind | Nombre |
|---|---:|
| `class` | 1 669 |
| `struct` | 217 |
| `interface` | 136 |
| `enum` | 87 |
| **Total** | **2 109** |

Motifs récurrents :

| Motif | Nombre | Exemple |
|---|---:|---|
| `MonoBehaviour` | 147 | `RGameInit`, `UIMenuController`, `AudioManager` |
| `ScriptableObject` | 92 | `RGameRequiredTables`, `GlobalConfigDefinition` |
| `ViewModel` | 163 | `DeckVM`, `MatchResultVM` |
| `FSMState<T>` | 6 fichiers, 21 états internes | `RGameSingleton`, `Replay`, `UIPostGameController` |

Les 163 ViewModels et les 511 fichiers UI sont détaillés dans
[`08_ui_et_viewmodels.md`](08_ui_et_viewmodels.md).

---

## 5. Dépendances

`RGame.dll` référence **68 assemblys**. Les principales familles :

### 5.1 Unity

`UnityEngine.CoreModule`, `UnityEngine.UI`, `UnityEngine.UIModule`,
`UnityEngine.AnimationModule`, `UnityEngine.AudioModule`,
`UnityEngine.DirectorModule`, `UnityEngine.VideoModule`,
`UnityEngine.ParticleSystemModule`, `UnityEngine.VFXModule`,
`UnityEngine.PhysicsModule`, `UnityEngine.TextRenderingModule`,
`Unity.Addressables`, `Unity.ResourceManager`, `Unity.Localization`,
`Unity.InputSystem`, `Unity.TextMeshPro`, `Unity.Timeline`,
`Unity.VisualEffectGraph.Runtime`, `Unity.RenderPipelines.Core.Runtime`,
`Unity.RenderPipelines.HighDefinition.Runtime`, `Unity.Collections`,
`Unity.Burst`, `Unity.Mathematics`, `Unity.Profiling.Core`, `Unity.Splines`,
`Unity.VisualScripting.Core/Flow/State`.

### 5.2 Réseau et données

`Google.Protobuf` (3.15.8), `Grpc.Core` (2.0), `Grpc.Core.Api`,
`Flatbuffers`, `Tommy` (TOML).

### 5.3 Steadfast et plateforme

`Facepunch.Steamworks.Win64`, `Bugsnag`, `BugsnagUnity.Windows`,
`CommandTerminal`, `DoozyRuntime`, `DOTween`, `Animancer` (7.4.2),
`Febucci.TextAnimator.Runtime`, `MEC`, `UltEvents`, `Hextant`, `ALINE`,
`UI.Compass`, `Vuplex.WebView`, `VolumetricWarFogRuntime`,
`HonkPerf.NET.Core`, `HonkPerf.NET.RefLinq`,
`Sirenix.OdinInspector.Attributes`, `Sirenix.Utilities`,
`Assembly-GraphicMaterialOverride`, `UnityEngineExtensions`,
`__Generated`.

### 5.4 Ce que ces dépendances disent de l'architecture

- **gRPC + protobuf** : tout le réseau passe par des messages générés, pas par
  des API REST.
- **Addressables** : les données de jeu (tables, prefabs, scènes) sont
  chargées à la demande, pas embarquées dans l'assembly.
- **Steamworks** : l'identité, l'inventaire et le rich presence sont gérés par
  Steam, mais le client ne dépend pas d'un émulateur Steam pour démarrer.
- **Doozy + Bindy + DOTween** : l'UI est pilotée par un graphe de navigation
  et des bindings, pas par des `Update()` manuels écran par écran.
- **Bugsnag** : les crashes et exceptions sont remontés, avec un enrichissement
  dynamique par contexte de partie.
- **CommandTerminal** : un terminal de debug est embarqué dans le build.

---

## 6. Points d'entrée

| Point d'entrée | Type | Rôle |
|---|---|---|
| `RGameInit` | `MonoBehaviour` | bootstrap de scène : tables, managers, cinématique, transition |
| `RGameSingleton` | `SimpleMonoBehaviourSingleton<RGameSingleton>` | composition root persistant, FSM principale |
| `RGameInstance` | `IGameInstance` | instance d'une partie : systèmes de gameplay |
| `Simulation` | `ISimulation` | pont vers `Simulation.dll` |
| `ServiceManager` | classe simple | agrégation front/game/compte/progression |

`RGameInit` et `RGameSingleton` sont détaillés dans
[`02_cycle_de_vie_et_etats.md`](02_cycle_de_vie_et_etats.md). `Simulation` et
`RGameInstance` sont détaillés dans
[`05_partie_simulation_et_gameplay.md`](05_partie_simulation_et_gameplay.md).

---

## 7. Ce que la structure ne dit pas

- Le découpage en dossiers ne reflète pas les dépendances réelles : beaucoup de
  types du namespace racine dépendent de types UI et inversement.
- Le nombre de fichiers ne mesure pas la complexité : `RGameSingleton.cs`
  (59 ko) et `Simulation.cs` (33 ko) portent à eux seuls une grande partie de
  la logique de haut niveau.
- Les assemblys `RGame.*` ne sont pas des modules autonomes : ils partagent
  les mêmes namespaces `Uncapped` et se référencent mutuellement.

Voir les limites détaillées dans
[`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
