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

| Propriété | Offset | Rôle |
|---|---:|---|
| `SmokeTimeoutSec` | `0x278` | timeout des smoke tests |
| `ReplayFiles` | `0x280` | liste de replays (`String[]`) |
| `ReplayStartFrame` / `ReplayEndFrame` | `0x288` / `0x290` | bornes de replay |
| `ReplaySmokeTest` | `0x298` | mode smoke test replay |
| `AISmokeTest` | `0x2A0` | mode smoke test IA |
| `PerfTest` | `0x2A8` | test de performance |
| `ProfilingOutput` / `ProfileMarkersInFile` | `0x2B0` / `0x2B8` | profilage |
| `PlayModeTest` | `0x2C0` | test en play mode |
| `DPSTest` | `0x2C8` | test de DPS |

**Prouvé** : les variables de replay (`ReplayFiles`, `ReplaySmokeTest`,
`ReplayStartFrame`, `ReplayEndFrame`, `PerfTest`, `ProfilingOutput`,
`ProfileMarkersInFile`) sont réellement consommées par la FSM et par la
coroutine de replay (voir [`09_replay.md`](09_replay.md) §6). `ReplayFiles`
est lu comme `String[]`, `ReplayStartFrame` / `ReplayEndFrame` sont validés
par `ShouldCapture`, et `ProfilingOutput` force la vitesse de lecture à 1×.

**Prouvé (résolu le 2026-11-05)** : le nom exact de l'argument de ligne de
commande qui alimente chaque variable. `ReadVariables` (`0x6AF170`) est un
**stub partagé `ret 0`**, mais `global-metadata.dat` contient les littéraux
exacts `ReplayFiles` (index 13952), `ReplayStartFrame` (13955),
`ReplayEndFrame` (13951), `ReplaySmokeTest` (13954), et `ParseAliases`
(`0x37957A0`) compare les arguments **octet par octet, sans ignorer la casse**.
La forme est donc `--ReplayFiles <chemin>`, casse exacte. Les messages
`-replaystartframe` de `ShouldCapture` sont historiques et ne prouvent rien.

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

- `_variableArgsTable` : dictionnaire `string` → `string` des arguments ;
- `_args` : arguments bruts ;
- `ParseAliases`, `ParseVariableArguments`, `ReadVariables` ;
- `ResetUserConfig` ;
- `RegisterReaderWriter`.

`Load` (`0x3795340`) journalise `Command Line Args: ` suivi de
`Environment.GetCommandLineArgs()`.

`ParseVariableArguments` (`0x3795520`) ne retient que les arguments
commençant par `--`, retire les deux premiers caractères, puis prend
l'argument suivant s'il ne commence pas par `-`. Sinon il journalise
`command line arg '<arg>' should have a value following it` et n'ajoute pas
l'entrée. Le résultat est un `Dictionary<string,string>`.

`ParseAliases` (`0x37957A0`) ne traite qu'un alias à un seul tiret :
`-frontoverride` → `VariableRegister[0x140] = args[i+1]`. Aucun autre alias
n'est reconnu. La comparaison est **sensible à la casse** (comparaison des
unités UTF-16 octet par octet).

**Correspondance résolue** : `ReadVariables` (`0x6AF170`) est un stub partagé
`ret 0` ; les noms canoniques sont les littéraux de `global-metadata.dat`
(`ReplayFiles` 13952, `ReplayStartFrame` 13955, `ReplayEndFrame` 13951,
`ReplaySmokeTest` 13954). La clé du dictionnaire est le texte après `--`,
comparé à ces littéraux ; utiliser la casse exacte.

### 2.4 `RGameConfigTomlLoaderBase`

Socle commun :

- `Root = "_root_"` ;
- `Title` ;
- `_rootVar` ;
- `Load` / `LoadInternal` / `LoadTable` ;
- `Save(string, TomlTable)` / `Save(bool)` ;
- `Assign`, `BuildNodeForVariables`, `Read`, `SetValue`.

**Prouvé** : classes, méthodes, clés. **Limite (méthode)** : l'ordre de priorité
entre les lecteurs est celui de `VariableRegister.ReaderWriters` (`+0x10`),
itéré par `LoadInternal` (`0x3B0DB80`) ; l'ordre d'ajout de cette liste n'est pas
énuméré ici.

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

`VariableRegister.LoadInternal` (`0x3B0DB80`) prouve la séquence :
`UnregisterCallbacks()`, chargement des `IReaderWriter`, puis
`RegisterCallbacks()`. En cas d'échec, il journalise
`error in loading configuration, error: {0}`.

**Prouvé** : l'existence des trois `IDType`, des trois lecteurs, et l'ordre
« désabonner → charger → réabonner ». **Limite (méthode)** : la règle exacte
« la ligne de commande gagne » suit l'ordre de
`VariableRegister.ReaderWriters` (`+0x10`) ; l'ordre d'ajout n'est pas énuméré.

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
| Replays | `ReplayFiles` | **prouvé** : littéral `global-metadata.dat` (13952) + `ParseAliases` case-sensitive |
| Smoke tests | `AISmokeTest`, `ReplaySmokeTest` | **prouvé** ; sélectionnés par `RGameInitialState` si `ReplayFiles` est vide |

**Piège** : `gameconfig-client.toml` ne contrôle pas l'adresse du front. Le
client peut afficher un menu et échouer au login si l'on modifie le mauvais
fichier. Voir
[`../../demarrage/04_pannes_et_pieges_FR.md`](../../demarrage/04_pannes_et_pieges_FR.md).

---

## 7. Limites

- Les corps de `Load`, `Save` et `ReadVariables` sont des stubs dans
  `RGame.dll` ; `ReadVariables` pointe en plus vers un stub partagé
  (`0x6AF170`, `ret 0`). La correspondance argument → variable est toutefois
  prouvée par `global-metadata.dat` + la comparaison case-sensitive de
  `ParseAliases`.
- Les chemins exacts de `ConfigFileLocations` ne sont pas visibles dans le
  dump (tableau statique initialisé dans le constructeur).
- La liste complète des variables dépasse la centaine ; cette fiche décrit
  les familles, pas chaque variable.
- Les variables de replay ne sont pas inertes : elles sont lues par la FSM.
  Ne pas confondre « nom d'argument » et « fonctionnalité absente ».

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
