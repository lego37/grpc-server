# 07 — Options, variables et configuration

**Rôle** : documenter le système de variables de `RGame`, les fichiers de
configuration, la ligne de commande, les options graphiques et audio, et la
façon dont ces valeurs arrivent jusqu'au jeu.

**Preuves principales** : `RGame.VariableRegister` (18 fichiers),
`RGame.ConfigLoader` (8 fichiers), `VariableRegister.cs`, `Variable.cs`,
`RGameConfig*.cs`, `OptionSettingTable.cs`, `GameSettingsSO.cs`,
`IGraphicSettings.cs`, `ISmokeTestSetting.cs`, `ClientGlobalConfigDefinition.cs`.

**Renvois** : les fichiers réellement lus au démarrage et la priorité des
sources sont observés dans
[`../../demarrage/01_pile_et_versions_FR.md`](../../demarrage/01_pile_et_versions_FR.md)
et [`../../demarrage/04_pannes_et_pieges_FR.md`](../../demarrage/04_pannes_et_pieges_FR.md).

---

## 1. `VariableRegister`

`VariableRegister` est un singleton statique qui centralise **toutes** les
variables de configuration du client.

```csharp
public class VariableRegister :
    IDllConfig,
    IGraphicSettings,
    IGraphicSettingsObserver,
    ISmokeTestSetting,
    ICameraControllerModifier
```

Il expose aussi bien des options utilisateur (volume, résolution, sensibilité)
que des réglages de debug (`_forceCrashGame`, `_unlockAllUnits`,
`_simulationFPS`).

### 1.1 Modèle `Variable`

Une `Variable` porte :

| Champ | Rôle |
|---|---|
| `_name` | nom |
| `_flags` (`Flags`) | portée et persistance |
| `_defaultWriter` (`IDType`) | source par défaut |
| `_defaultVar` | valeur par défaut |
| `_var` | valeur courante |
| `_varToSave` | valeur à sauvegarder |
| `OnChanged` | callback |

Méthodes : `Get<T>`, `Set<T>`, `Value`, `ResetToDefault`, `Clone`,
`AsArray`, `AsTable`, `MakePersistent`, `WriteToStringBuilder`.

### 1.2 `Flags`

| Flag | Valeur | Signification |
|---|---:|---|
| `None` | 0 | aucune |
| `SaveToEditor` | 1 | sauvegardée en éditeur |
| `SaveToGame` | 2 | sauvegardée en jeu |
| `SaveFileOnChange` | 4 | écriture immédiate |
| `RuntimeStatic` | 8 | ne change pas à l'exécution |
| `ResetForFirstTimeReturningPlayer` | 16 | réinitialisée pour un joueur qui revient |

### 1.3 `IDType`

`IDType` identifie la source qui lit ou écrit une variable :

| Valeur | Nom | Source |
|---:|---|---|
| 0 | `None` | aucune |
| 1 | `ConfigDefault` | valeurs par défaut |
| 2 | `ConfigUser` | config utilisateur |
| 4 | `ConfigCmdLine` | ligne de commande |
| 7 | `All` | toutes |

C'est un `[Flags]` : `All = 1 | 2 | 4`.

### 1.4 Tables de variables

| Table | Contenu |
|---|---|
| `OptionsTable` | options utilisateur (graphismes, audio, contrôles) |
| `DebugTable` | debug (`_spawnUnitName`, `_enableFoW`, `_unlockAllUnits`, `_forceCrashGame`) |
| `AccountTable` | compte (`_decks`, `_buildRelease`, `_playIntroCinematic`) |
| `EnvironmentArray` | environnements (`_targetEnvironment`, `_frontOverride`) |
| `SimulationTable` | DLL et profiling (`_simulationDllConfigIndex`, `_aiProgramDllConfigIndex`, `_simulationProfilingEnabled`) |

### 1.5 Variables de smoke test et de lancement

| Propriété | Rôle |
|---|---|
| `SmokeTimeoutSec` | timeout des smoke tests |
| `ReplayFiles` | liste de replays |
| `ReplayStartFrame` / `ReplayEndFrame` | bornes de replay |
| `ReplaySmokeTest` | mode smoke test replay |
| `AISmokeTest` | mode smoke test IA |
| `PerfTest` | test de performance |
| `ProfilingOutput` / `ProfileMarkersInFile` | profilage |
| `PlayModeTest` | test en play mode |
| `DPSTest` | test de DPS |

**Attention** : dans le build `37822`, les options `-replayfiles`,
`-replaysmoketest`, `-replaystartframe` et `-replayendframe` sont **inertes**
— elles sont déclarées mais ne déclenchent pas le chemin de replay attendu.
Voir [`09_replay.md`](09_replay.md) et
[`../HDRP/10_replays.md`](../HDRP/10_replays.md).

### 1.6 Cycle

```text
RGameConfig.Init()                 [RuntimeInitializeOnLoadMethod]
  -> VariableRegister.Init()
       -> crée les tables et les variables
       -> enregistre les IReaderWriter
       -> Load()
            -> chaque reader charge sa source
       -> RegisterCallbacks()
  -> les consommateurs lisent VariableRegister.Instance
```

`Load`, `Write(IDType)`, `GetAllVariables`, `RecurseAllLeafVariables`,
`ResetLaunchOptions`, `CleanUp`, `ShouldDeleteProfileBeforeLogin` sont les
points d'entrée publics.

---

## 2. Les lecteurs / écrivains

`IReaderWriter` (imbriqué dans `VariableRegister`) est implémenté par :

| Classe | Assembly | Source |
|---|---|---|
| `RGameConfigTomlLoader` | `RGame.ConfigLoader` | `gameconfig-client.toml` |
| `RGameLocalUserConfigTomlLoader` | `RGame.ConfigLoader` | config utilisateur locale |
| `RGameConfigCommandLineLoader` | `RGame.ConfigLoader` | ligne de commande |

### 2.1 `RGameConfigTomlLoader`

- `Instance` statique ;
- `ConfigFileLocations` (chemins candidats) ;
- `GetConfigFileLocation(out string)` ;
- `Load()` / `Save(bool)` ;
- `RegisterReaderWriter()`.

Le fichier `gameconfig-client.toml` est la configuration par défaut du client.
**Important** : l'adresse du front n'y est pas prioritaire ; `-frontoverride`
gagne. Voir
[`../../demarrage/04_pannes_et_pieges_FR.md`](../../demarrage/04_pannes_et_pieges_FR.md).

### 2.2 `RGameLocalUserConfigTomlLoader`

- fichier utilisateur séparé ;
- clés de résolution (`Screenmanager Resolution Width/Height`,
  `Screenmanager Fullscreen mode`) ;
- `GetConfigFileLocation`, `GetFileLocation` ;
- `ResetAllUserSettings`, `ResetReturningPlayerUserSettings`,
  `ResetUserGraphicsSettings`.

C'est ce lecteur qui porte les réglages d'écran persistants.

### 2.3 `RGameConfigCommandLineLoader`

- `_variableArgsTable` : dictionnaire des arguments ;
- `_args` : arguments bruts ;
- `ParseAliases`, `ParseVariableArguments`, `ReadVariables` ;
- `ResetUserConfig` ;
- `RegisterReaderWriter`.

Les arguments sont de la forme `-nom valeur`. Les alias sont résolus avant
lecture.

### 2.4 `RGameConfigTomlLoaderBase`

Socle commun :

- `Root = "_root_"` ;
- `Title` ;
- `_rootVar` ;
- `Load` / `LoadInternal` / `LoadTable` ;
- `Save(string, TomlTable)` / `Save(bool)` ;
- `Assign`, `BuildNodeForVariables`, `Read`, `SetValue`.

**Prouvé** : classes, méthodes, clés. **Inféré** : ordre de priorité exact
entre les trois lecteurs (la ligne de commande semble écraser le TOML, mais
le code IL n'est pas disponible).

---

## 3. Options utilisateur

### 3.1 `OptionSettingTable` / `OptionSettingElement`

`OptionSettingTable` est une table Addressables d'options. Chaque
`OptionSettingElement` porte :

| Champ | Rôle |
|---|---|
| `Name` | nom de l'option |
| `OptionSettingItemModel` | modèle de l'option |
| `MetaData` (`IOptionSettingMeta`) | métadonnées |

`IOptionSettingMeta` est une interface marqueur ; les modèles concrets
(`AnnouncerVolumeSettingModel`, `AntiAliasingSettingModel`,
`CameraScrollSpeedSettingModel`, `CursorSizeSettingModel`,
`AudioQualitySettingModel`, `AutoControlGroupSettingModel`, etc.)
implémentent les réglages.

### 3.2 Réglages graphiques

`VariableRegister` implémente `IGraphicSettings` :

```csharp
public interface IGraphicSettings
{
    Tuple<int, int> Resolution { get; set; }
}
```

Variables associées :

- `GraphicQuality`, `AutoDetectGraphicsQuality`,
- `LevelOfDetail`, `ShaderQuality`, `ShadowQuality`,
- `AntiAliasingMethod`, `TextureQuality`, `FogOfWarQuality`,
- `VSyncCount`, `ScreenPercentage`, `UpscalingMethod`,
- `CapFrameRateInMenus`, `DefaultResolution`, `UserRefreshRate`,
- `UserFullScreenMode`, `VSyncExternalControl`.

Les enums `GameGraphicQuality`, `ShaderQuality`, `ShadowQuality`,
`TextureQuality`, `MeshQuality`, `FogOfWarQuality`, `VSyncCount` sont dans
`RGame.VariableRegister`.

### 3.3 Réglages audio

Variables :

- `MasterVolume`, `DialogueVolume`, `AnnouncerVolume`, `UnitVolume`,
- `SFXVolume`, `EnvironmentVolume`, `UnitMovementVolume`, `MusicVolume`,
- `DeselectedPlaylistTrackIds`, `SpeakerConfiguration`, `AudioQuality`,
- `EnableAudioInBackground`.

Les valeurs par défaut sont dans `RGameConsts.Sound` (`MasterVolumeDefault`,
`DialogueVolumeDefault`, etc.).

### 3.4 Réglages de contrôle

Variables :

- `MouseSensitivity`, `ScrollSpeedMultiplier`,
  `ScrollMousePanSpeedMultiplier`, `MouseCursorSize`,
- `HotkeyBindOverride`, `IsMousePanInverted`, `AutoControlGroupScheme`,
- `Region`.

`InputBindManager` et `PlayerInputHandler` consomment ces valeurs.

### 3.5 Réglages de jeu

`GameSettingsSO` (dans `RGame.Util`) ne porte qu'un champ
`LoadActiveEditorScene`. Les réglages de partie réels sont dans
`GlobalConfigDefinition` et `ClientGlobalConfigDefinition` (voir
[`06_donnees_tables_et_progression.md`](06_donnees_tables_et_progression.md)).
`GameSettings` est une simple structure `Scene` + `MatchMakingMode` +
`GameMode`.

---

## 4. `ISmokeTestSetting`

```csharp
public interface ISmokeTestSetting
{
    float SmokeTimeoutSecond { get; }
}
```

`VariableRegister` l'implémente via `SmokeTimeoutSec`. C'est le timeout utilisé
par `RGameInit.SmokeTestTimeout` et par les états de smoke test.

---

## 5. Priorité des sources

Le modèle est **à trois niveaux** :

```text
ConfigDefault  (1)   valeurs par défaut du code / TOML
ConfigUser     (2)   fichier utilisateur
ConfigCmdLine  (4)   ligne de commande
```

Une variable peut être lue depuis plusieurs sources ; `IDType` indique
lesquelles. `DefaultWriter` détermine la source d'écriture par défaut.

**Prouvé** : l'existence des trois `IDType` et des trois lecteurs.
**Inféré** : la règle exacte « la ligne de commande gagne » — elle est
cohérente avec les observations du démarrage, mais le corps de `Load()` n'est
pas disponible.

---

## 6. Ce qui est réellement lu au démarrage

D'après les observations du client retail (voir
[`../../demarrage/`](../../demarrage/README_FR.md)) :

| Élément | Source | Priorité |
|---|---|---|
| Adresse du front | `-frontoverride` | prioritaire sur le TOML |
| Port du front | `-frontoverride` ou config serveur | le TOML client ne suffit pas |
| Environnement | `-targetenvironment` / `VariableRegister` | — |
| Résolution | config utilisateur | — |
| Options graphiques | `OptionsTable` | — |
| Replays | `-replayfiles` | **inerte** dans `37822` |
| Smoke tests | `-aismoketest`, `-replaysmoketest` | selon le mode |

**Piège** : `gameconfig-client.toml` ne contrôle pas l'adresse du front. Le
client peut afficher un menu et échouer au login si l'on modifie le mauvais
fichier. Voir
[`../../demarrage/04_pannes_et_pieges_FR.md`](../../demarrage/04_pannes_et_pieges_FR.md).

---

## 7. Limites

- Les corps de `Load`, `Save` et `ReadVariables` sont des stubs dans
  `RGame.dll`.
- Les chemins exacts de `ConfigFileLocations` ne sont pas visibles dans le
  dump (tableau statique initialisé dans le constructeur).
- La liste complète des variables dépasse la centaine ; cette fiche décrit
  les familles, pas chaque variable.
- Les options de replay sont déclarées mais inertes : ne pas conclure qu'elles
  fonctionnent parce qu'elles existent.
- `VariableRegister` est aussi utilisé par le mode éditeur ; certaines
  variables n'ont pas de sens en retail.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
