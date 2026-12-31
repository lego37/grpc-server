# 06 — Types de présence d'un package

Tous les packages ne se manifestent pas de la même façon. Cette fiche donne la
**grille de lecture** utilisée dans [`03`](03_resultats_et_verdicts.md), avec un
exemple prouvé pour chaque catégorie.

## 1. Grille

| Type de présence | Composants sur assets | Type référencé par le code | Exemple |
|---|---:|---:|---|
| **A. Composants** | oui | non | `MagicaClothV2`, `Flexalon` |
| **B. Composants + code** | oui | oui | `DoozyRuntime`, `VolumetricWarFogRuntime`, `CommandTerminal`, `UI.Compass` |
| **C. Code seulement** | non | oui | `MEC`, `Tommy`, `Facepunch.Steamworks` |
| **D. Configuration seulement** | 1 asset de config | non | `DOTweenSettings`, `GlobalSerializationConfig`, `BugsnagSettingsObject` |
| **E. Éditeur seulement** | non | non | `Sirenix.*`, `CsvUtil`, `Hextant`, `UniversalRenameTool` |
| **F. Indirect** | non | ambigu | `Silk.NET.Maths` (transitif de `Unity.RenderPipelines`) |
| **G. Démo / échantillon** | prefab de démo | non | `Vuplex.WebViewDemos`, `SamplesShowcase` |
| **H. Inerte** | non | non | `HonkPerf.*`, `GoogleApiFree`, `SimpleInterfaceTranslateApi` |

## 2. Catégorie C — usage par le code uniquement

### 2.1 `MEC` (coroutines)

- Type porteur : `MEC.CoroutineHandle` (le seul `MonoScript` de l'assembly est
  `Timing`, qui n'est **pas** un `MonoBehaviour`) → 0 composant attendu.
- Preuve : `CoroutineHandle` cité dans **49 fichiers** de jeu. Points d'appel
  structurants : `RGameInit.cs`, `RGameSingleton.cs`, `AudioManager.cs`,
  `MenuSceneManager.cs`, `MinimapManager.cs`, `InGameTimelineController.cs`,
  `ManagedLifecyclePoolManager`3.cs`, `CommandPanel.cs`, `AIPlayerProcess.cs`,
  `EventHandleManager.cs`.
- API : `Timing.RunCoroutine*`, `Timing.RunCoroutineLate`, `Timing.KillCoroutines`
  (désassemblé LOT-21 : `UISelectableColorAnimatorBindReceiver.Initialize`
  `0x183D6D1A0` appelle `Timing.RunCoroutineLate`).

### 2.2 `Tommy` (TOML)

- Types porteurs : `Tommy.TomlTable`, `TomlNode`, `TomlArray`, `TomlString`.
- Preuve : `RGame.ConfigLoader/Uncapped/RGameConfigTomlLoaderBase.cs`
  (`TomlTable`, `TomlNode`) et
  `RGame.VariableRegister/Uncapped/VarSerializationExtensions.cs`
  (`TomlArray`, `TomlString`).
- Usage : chargement des `*.toml` de configuration
  (`frontconfig-client.toml`, `gameconfig-client.toml`,
  `gameconfig-server.toml`) et sérialisation des variables.

### 2.3 `Facepunch.Steamworks.Win64`

- 0 composant ; types `SteamId`, `InventoryDef`, `InventoryItem`,
  `InventoryDefId`, `InventoryItemId`, `InventoryRecipe`, `AuthTicket`,
  `AppId`, `Friend`/`SteamFriends`, `ConnectionStatus` référencés par `RGame`.
- La couche Steam du jeu (`UncappedSteamManager`, `SteamInventory`) est
  documentée par LOT `steam/` et `reseau_et_steam/`.

## 3. Catégorie D — assets de configuration

Un unique asset de config apparaît « posé » (1 instance) parce qu'il est un
`ScriptableObject` du package :

| Package | Asset | Emplacement |
|---|---|---|
| `DOTween` | `DOTweenSettings` | `resources.assets` (`Assets/Resources/DOTweenSettings.asset`) |
| `Sirenix.Serialization.Config` | `GlobalSerializationConfig` | `resources.assets` |
| `Bugsnag` | `BugsnagSettingsObject` | `resources.assets` |

Ces assets prouvent que le package est **initialisé** au démarrage (DOTween
lit ses réglages, Odin sa config de sérialisation, Bugsnag son `apiKey`), mais
pas qu'un composant de gameplay l'utilise. `Bugsnag` est un **rapporteur de
crash** : son seul effet runtime est l'envoi de rapports.

## 4. Catégorie G — démos livrées

| Classe | Package | Preuve |
|---|---|---|
| `CanvasWebViewDemo` | `Vuplex.WebViewDemos` | GO `Scripting API Example` dans `2fa2b6e7…` |
| `SamplesShowcase` | HDRP (via `Assembly-CSharp`) | GO `Volumetric Samples Collection` dans `DATA` |
| `ShowOneButtonPopup` | Doozy (via `Assembly-CSharp`) | GO `Two Buttons Popup` dans `DATA` |
| `GraphyDebugger` | `Tayx.Graphy` | dans `Graphy.prefab` |

Ces assets sont livrés **tels quels** (souvent parce que sous
`Assets/Resources` ou dépendances de scènes), ce qui ne signifie pas qu'ils
soient activés en jeu.

## 5. Renvois

- Détail des usages réels : [`04`](04_packages_utilises.md).
- Exclusions : [`05`](05_packages_non_utilises.md).
- Bibliothèques déjà documentées ailleurs : `DoozyRuntime` (LOT-12/21),
  `Animancer` (LOT-06/21), `Vuplex`/`Febucci`/`DOTween` (LOT-21),
  `VolumetricWarFogRuntime` (LOT-09), `Facepunch.Steamworks` (`steam/`).
