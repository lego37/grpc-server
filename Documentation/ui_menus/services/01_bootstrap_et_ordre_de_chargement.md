# 01 — Bootstrap et ordre de chargement

**Rôle** : reproduire la séquence qui va du lancement du binaire à l'affichage de `MainMenu`. C'est le service le plus critique : une étape déplacée produit un écran vide, un texte non localisé ou un `NullReferenceException` silencieux.

**Ce que cette fiche n'est pas** : le récit du boot (voir [`../02_boot.md`](../02_boot.md)) ni la description du flow graph (voir [`../03_flow_graph.md`](../03_flow_graph.md)). Elle ajoute l'**ordre exact des `Task`**, la **répartition des tables** et une **recette exécutable**.

---

## 1. Contrat

### 1.1 `RGameInit`

`MonoBehaviour` de la scène `RGameInit` (fichier `level0`).

| Champ | Type | Offset | Rôle |
|---|---|---:|---|
| `Tables` | `RGameRequiredTables` | `+0x20` | asset des 50 `AssetReferenceT` |
| `_managersSceneSO` | `AssetReferenceT<GameSceneSO>` | `+0x28` | pointe `PersistentManagersSO` |
| `_ftueScenePreloading` | `AssetReference` | `+0x30` | préchargement FTUE |
| `_introFlowController` | `FlowController` (Doozy) | `+0x38` | graphe d'intro |
| `_initCameraAspectRatioLock` | `LockAspectRatioBehaviour` | `+0x40` | verrou d'aspect |
| `_camera` | `Camera` | `+0x48` | caméra d'intro |
| `_introVideoCanvas` | `AssetReference` | `+0x50` | canvas vidéo d'intro |
| `_introVideoCanvasParent` | `RectTransform` | `+0x58` | parent du canvas vidéo |
| `_smokeTestTimeout` | `CoroutineHandle` | `+0x60` | timeout smoke test |
| `_managerSceneHandle` | `AsyncOperationHandle<SceneInstance>` | `+0x68` | handle de scène |
| `_loadingFinish` | `bool` | `+0x88` | barrière de fin |
| `_introVideoHandle` | `AsyncOperationHandle<GameObject>` | `+0x90` | vidéo |
| `_isIntroLoaded` | `bool` | `+0xB0` | état |
| `_triggerUIFinished` | `bool` | `+0xB1` | état |

Méthodes : `Awake`, `Start` (`async void`, state machine `<Start>d__20`), `TryToTransit`, `TriggerUIFinish`, `SetupIntroCinematicOnCondition`, `ReleaseVideo`.

`TriggerUIFinish` lance une coroutine (`Timing.RunCoroutine`) puis `ReleaseVideo` : c'est le signal d'ouverture de l'UI, pas la fin du chargement des tables.

### 1.2 `PersistentManagersSO` et `GameSceneSO`

```csharp
public class PersistentManagersSO : GameSceneSO { }

public class GameSceneSO : DescriptionBaseSO
{
    public enum GameSceneType { Map = 0, Menu = 1, Initialisation = 2, PersistentManagers = 3 }

    private GameSceneType _sceneType;          // +0x28
    public AssetReference SceneAddress;        // +0x30
    public AssetReference MetaData;            // +0x38
    public AssetReferenceT<TimelineAsset> InGameUITimeline; // +0x40
}
```

`RGameInit` ne connaît pas `RGameManagers` : il charge un `GameSceneSO` (`PersistentManagersSO`), puis lit `SceneAddress`. **Ne pas coder `RGameManagers` en dur** dans une reconstruction : garder l'indirection.

---

## 2. Séquence exacte

### 2.1 Avant `Start`

```text
RuntimeInitializeOnLoadMethod(SubsystemRegistration)
  → RGameInit.SubsystemRegistration()
       ├─ StartInitializationRecording("...")
       └─ SmokeTestErrorHandling (hook de logs)

Awake()
  → verrou d'aspect, références caméra, FlowController
```

### 2.2 `RGameInit.Start`

L'ordre ci-dessous vient du désassemblage de `<Start>d__20.MoveNext` et des appels relevés dans `../02_boot.md` §3.

| Ordre | Appel | Attente | Rôle |
|---:|---|---|---|
| 1 | `StartInitializationRecording("Start")` | non | mesure |
| 2 | `_introFlowController.SetFlowGraph(Flow)` | non | graphe d'intro |
| 3 | `UncappedSteamRemoteStorageSync.InitializeAll()` | non | Steam Cloud |
| 4 | destruction de `Timing.Instance` ; `AnimancerState.AutomaticallyClearEvents = false` | non | remise à zéro |
| 5 | `Tables.LoadAllPreMenuTable()` | **oui** (`Task.WhenAll`) | 12 tables indispensables au menu |
| 6 | `Tables.LoadInBackground()` | non | `LargeGroupAudioTable` |
| 7 | `LocalizationSettings.GetInitializationOperation()` | **oui** | localisation |
| 8 | `UIPrefabTable.DebugLoadAllUI()` | **oui** (liste de `Task`) | préchargement des 131 prefabs |
| 9 | `_managersSceneSO.LoadAssetAsync<GameSceneSO>()` | **oui** | résout la scène managers |
| 10 | `AssetMemoryManager.LoadSceneAsset(sceneSO.SceneAddress, bucket, Additive, activate: true, ...)` | **oui** | charge `RGameManagers` |
| 11 | préchargement des `UnitDefinition.PrefabAsset` | non | unités |
| 12 | `Tables.LoadAll()` | **oui** | 37 tables de gameplay |
| 13 | `_loadingFinish = true` | — | barrière |
| 14 | `TryToTransit()` / `TriggerUIFinish()` | — | bascule vers le menu |

**Point important** : `LoadAllPreMenuTable` est **attendu** avant la scène managers ; `LoadAll` peut chevaucher l'affichage du menu. Une reconstruction qui attend `LoadAll` avant d'afficher ajoute plusieurs secondes de splash sans nécessité.

### 2.3 Répartition des 50 tables

**Pré-menu — 12** (`LoadAllPreMenuTable`, ordre IL) :

```text
PlayerInputActionTable          InputActionPanelMappingTable   OptionSettingTable
CursorTable                     UIButtonAudioTable             UIContainerAudioTable
UIDragAndDropAudioTable         UIAnimatorAudioTable           PlaySoundNodeAudioTable
UIPrefabTable                   MenuUIStateTable               IngameMusicTrackTable
```

**Complètes — 37** (`LoadAll`, ordre IL) :

```text
UnitTable              ModifierTable           EntityLabelTable        EntitySpriteTable
MaterialPropertyTweenTable  AnimatorParameterTable  AttackModifierTable  MaterialPropertyNameTable
ButtonTable            ColorTable              StatusEffectTable       ActiveAbilityGroupTable
EventRequirementTable  AbilityTable            AbilityPresentationTable UnitPreviewTable
EventRequirementDataTable  UnitDetailsFieldConfigTable  TargetPriorityFilterTable
PresentationLabelTable EventCollectionTable    CosmeticItemTable       CosmeticSlotLabelTable
CosmeticSlotTable      TransformLabelTable     AlertEventTable         AlertEventRequirementTable
PingTable              SeasonTable             QuestTable              KeyboardTranslationTable
AbilityRepeatTimeTable DirectionalSectorPriorityFilterTable
AIProfileTable         EntityConfigPredicateTable  SoundEventLimiterTable  SurveyTable
```

> Les noms de champs et les types de tables ne coïncident pas toujours (`EntityTable` porte `EntityLabelTable`, `UnitDetailsTable` porte `UnitDetailsFieldConfigTable`, `RepeatableAbilityTimeTable` porte `AbilityRepeatTimeTable`). Utiliser le **champ**, pas le type, pour retrouver une référence.

**Arrière-plan — 1** (`LoadInBackground`) :

```text
LargeGroupAudioTable  →  AsyncAssetTables.LoadTableInBackground<LargeGroupAudioTable>(ref)
```

`LoadInBackground` ne charge **que** cette table ; ne pas y chercher les 37 autres.

### 2.4 `RGameMainMenuState.TransitionIn`

```text
RGameMainMenuState.TransitionIn
  ├─ UIMenuController.Initialize()                       // 0x183D502F0
  └─ SignalRouter.AddSignalReceiver<UIObjectRequestSignal<object>> × 3
```

`UIMenuController.Initialize` :

```text
1. UIMenuTutorialController.Init(gameDeps, menuDeps, gameObject)   // 0x183B86760
2. UpdateVisibility(true)                                          // 0x183D50455
3. abonnements :
     OnCockpitLoaded
     On3dUIEnabledChanged
     UIFlowGraphNavigationCompleteSignal → HandleNavigationCompleteSignal
     MatchmakingStatusSignal → OnMatchmakingStatusChanged
4. _tutorialController.CheckTutorialTrigger(true)
```

`UpdateVisibility(true)` finit par `_showMainMenu.Show(_pool)` : c'est **le** point d'apparition de `MainMenu`. Le flow graph n'a pas encore navigué.

---

## 3. Valeurs observées

| Mesure | Valeur | Source |
|---|---|---|
| fin de `RGameInit.Start` | **13,119 s** après le démarrage moteur | chronologie `demarrage/02_chronologie_FR.md` |
| menu visible | ~19:46:31–19:46:39 | idem |
| `RGameManagers` | scène additive, GUID `660134981613e254783513c3e46025bc` | `catalog.json` |
| `PersistentManagersSO` | GUID `137e33a20c86ed44cb80a33848184075` | `catalog.json` |
| prefabs UI préchargés | 131 | `UIPrefabTable` |
| canvas de menu | 10, tous avec `m_AdditionalShaderChannelsFlag: 25` | `RGameManagers.unity` |

Détail des canvas : [12_canvas_et_rendu.md](12_canvas_et_rendu.md).

---

## 4. Recette de reconstruction

### 4.1 Principe

Un `BootstrapService` unique, avec des **étapes nommées**, des `Task` attendues explicitement et une barrière `Ready`. Ne pas enchaîner les `await` dans un `Start` sans journal : on ne sait plus quelle étape bloque.

```csharp
public enum BootStage
{
    None, PreMenuTables, Localization, UIPrefabs,
    ManagersScene, FullTables, Units, Ready
}

public sealed class BootstrapService
{
    public BootStage Stage { get; private set; }
    public float Progress { get; private set; }
    public event Action<BootStage> StageChanged;

    public async Task RunAsync(CancellationToken ct = default)
    {
        await Run( BootStage.PreMenuTables, LoadPreMenuTablesAsync, ct);
        var localization = LoadLocalizationAsync(ct);      // parallèle
        var uiPrefabs     = PreloadUiPrefabsAsync(ct);     // parallèle
        await Run( BootStage.Localization, () => localization, ct);
        await Run( BootStage.UIPrefabs,    () => uiPrefabs,    ct);

        var scene = await Run( BootStage.ManagersScene, LoadManagersSceneAsync, ct);

        _ = LoadFullTablesAsync(ct);                       // non bloquant
        _ = PreloadUnitsAsync(ct);                         // non bloquant

        Stage = BootStage.Ready;
        SceneReady?.Invoke(scene);
    }

    async Task Run(BootStage stage, Func<Task> step, CancellationToken ct)
    {
        Stage = stage; StageChanged?.Invoke(stage);
        await step();
        Progress = (int)stage / (float)BootStage.Ready;
    }
}
```

### 4.2 Ordre à ne pas changer

| Contrainte | Pourquoi |
|---|---|
| `UIPrefabTable` avant tout `ShowUIObject` | `TakeByKey` a besoin de la table pour résoudre l'`AssetReferenceGameObject` |
| `LocalizationSettings` avant le premier écran | sinon les `LocalizeStringBindTMP` affichent la clé ou du vide |
| scène managers avant `UIMenuController.Initialize` | les canvas n'existent pas avant |
| `MenuUIStateTable` dans le pré-menu | le service audio du menu s'initialise avec le menu |
| `LoadAll` **après** l'affichage | sinon le splash dure inutilement |

### 4.3 Barrière `Ready`

`RGameInit` utilise `_loadingFinish` et `TriggerUIFinish`. Dans une reconstruction, exposer un `Task Completion` plutôt qu'un booléen : un booléen ne dit pas si l'échec est survenu.

```csharp
public Task Ready => _ready.Task;
readonly TaskCompletionSource<bool> _ready = new();
```

---

## 5. Points de panne

| Symptôme | Cause probable | Correctif |
|---|---|---|
| `MainMenu` vide, `TakeByKey` renvoie `null` | `UIPrefabTable` pas encore chargée | attendre `LoadAllPreMenuTable` avant `Initialize` |
| textes = clés brutes (`MainMenu/Play`) | localisation non initialisée | attendre `GetInitializationOperation` |
| `NullReferenceException` dans `UIMenuController.Initialize` | scène `RGameManagers` non chargée ou non activée | charger en additif **et** activer |
| menu affiché mais cockpit absent | `World*` sans `MenuSceneManager` | prévoir le repli `UIMenuCanvas` (voir 12) |
| splash très long | `LoadAll` attendu avant l'affichage | déplacer `LoadAll` après `Ready` |
| audio de groupe manquant | `LoadInBackground` non appelé | charger `LargeGroupAudioTable` séparément |
| deuxième lancement cassé | `Timing.Instance` non réinitialisé | reproduire l'étape 4 |

---

## 6. Vérification

1. Journaliser chaque `BootStage` avec un timestamp ; l'ordre doit être `PreMenuTables → Localization → UIPrefabs → ManagersScene → Ready`.
2. Vérifier que `MainMenu` apparaît **avant** la fin de `LoadAll` (sinon l'ordre est trop conservateur).
3. Compter les tables chargées : **12** avant la scène, **37** après, **1** en fond.
4. Vérifier que `LocalizeStringBindTMP` du menu affiche une valeur non vide dans les 16 locales (au moins `en-US`, `fr-FR`).
5. Vérifier que `Canvas` du menu a `additionalShaderChannels = TexCoord1 | Normal | Tangent` (25).

---

## Liens

- Démarrage détaillé et chronologie : [`../02_boot.md`](../02_boot.md)
- Tables : [02_tables_de_donnees.md](02_tables_de_donnees.md)
- Mémoire Addressables : [03_addressables_et_memoire.md](03_addressables_et_memoire.md)
- Localisation : [04_localisation_service.md](04_localisation_service.md)
- Catalogue : [05_uiprefabtable_et_catalogue.md](05_uiprefabtable_et_catalogue.md)
- Menu racine : [08_uimenucontroller_et_navigation.md](08_uimenucontroller_et_navigation.md)
