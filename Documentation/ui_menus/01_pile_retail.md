# 01 — La pile retail des menus

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour la structure. **Aucun point n'est marqué « inféré »** :
chaque enchaînement est prouvé par désassemblage ou observé en exécution, sinon
classé en limite externe.

## 1. Vue en couches

Le build retail est un jeu Unity `2022.3.40f1` compilé en IL2CPP, rendu HDRP
Medium, Direct3D 11. Les menus ne sont pas une scène unique : ils sont répartis
entre une scène de démarrage, une scène de managers, des canvas, des prefabs
Addressables et des ScriptableObjects de configuration.

| Couche | Rôle | Preuve |
|---|---|---|
| `RGameInit` (fichier `level0`) | scène de splash et d'intro ; porte `RGameInit`, `FlowController`, `IntroCinematicContainer` | `level0` contient 42 `GameObject`, 6 `Canvas`, 91 `MonoBehaviour` |
| `RGameManagers` | scène additive chargée par `RGameInit` ; porte `MainCanvas`, les canvas UI, `RGame`, `UIMenuController`, `UIPopupController`, `UILoginFlowController` | champs sérialisés lus dans `RGameManagers.unity` (export 2026) |
| Addressables | charge les prefabs, scènes et tables à la demande | `catalog.json` 5 458 266 octets, 133 `.bundle`, 6 411,4 Mo |
| ScriptableObjects | `UIPrefabTable` (catalogue id → prefab), `UIPoolManager` (pools), `GlobalMenuFlowGraph` (navigation) | assets 2026 décodés |
| Prefabs UI | écrans, popups, dialogues ; racine `UIObject` + ViewModels + liaisons Bindy | `MainMenu.prefab`, `OptionsMenu.prefab`, `PlayMainScreen.prefab`, etc. |
| Localisation | tables Unity Localization + `LocalizeStringBindTMP` | `Menu Shared Data.asset`, `Main Shared Data.asset` |
| Police | TMP `Tomorrow` (Bold, Medium, italiques) | assets `Tomorrow-*.asset` |

### 1.1 Ce qui est chargé au démarrage

1. `RGameInit` (fichier `level0`) est la première scène. `RGameInit.Start` y
   démarre la séquence d'initialisation (voir [02_boot.md](02_boot.md)).
2. `RGameInit` charge `PersistentManagersSO`, qui référence la scène
   `RGameManagers`.
3. `RGameManagers` contient le `MainCanvas` et tous les canvas d'UI.
4. L'état `RGameMainMenuState` appelle `UIMenuController.Initialize()`.
5. `UIMenuController` affiche `MainMenu` (id `1`) dans `UIMenuCanvas`.

### 1.2 Ce qui est chargé à la demande

- Les écrans du flow graph (`OptionsMenu`, `LoadoutScreen`, `ShopScreen`, etc.)
  sont pris dans `UIPoolManager` via `ShowUIObject.Show`.
- Les modales de connexion (`ModalConfirmVM`, id `67`) sont prises par
  `UILoginFlowController`.
- Les dialogues simples et le spinner sont pris par `UIPopupController`
  (ids `89` et `107`).
- Les notifications, dialogues et écrans de post-game ont leurs propres
  contrôleurs et canvas.

## 2. Types clés

| Type | Rôle | Source | `m_Script.fileID` |
|---|---|---|---|
| `UIMenuController` | racine du menu ; affiche `MainMenu`, gère la navigation et les tutoriels | `RGame/Uncapped/UI/UIMenuController.cs` | `1068371913` |
| `MenuFlowController` | implémentation de `IMenuFlowController` ; parcourt le `FlowGraph` Doozy | `RGame/Uncapped/UI/MenuFlowController.cs` | non relevé |
| `UIPoolManager` | `ScriptableObject` qui possède les pools d'UI | `RGame/Uncapped/UI/UIPoolManager.cs` | asset, pas un composant |
| `UIPrefabTable` | table `IntegerElement` : `id` → `UIPrefabType` | `RGame/ScriptableObject/Tables/UIPrefabTable.asset` | asset |
| `ShowUIObject` | structure sérialisée : clé de prefab, modèle, canvas, parent | `RGame/Uncapped/UI/ShowUIObject.cs` | intégré aux assets |
| `UIObject` | `MonoBehaviour` racine d'un prefab UI ; porte le `UILifecycleOwner` | `RGame/Uncapped/UI/UIObject.cs` | selon prefab |
| `UILifecycleOwner` | orchestre `Create`, `Initialize`, `Release`, `Destroy` et l'injection des modèles | `RGame/Uncapped/UI/UILifecycleOwner.cs` | non composant |
| `UIPopupController` | dialogues simples et spinner | `RGame/Uncapped/UI/UIPopupController.cs` | `-249147439` |
| `UIDialogController` | couche des dialogues | `RGame/Uncapped/UI/UIDialogController.cs` | `1670307997` |
| `UILoginFlowController` | modales de connexion, reconnexion, maintenance | `RGame/Uncapped/UI/UILoginFlowController.cs` | `-1820458009` |
| `PlayScreenVM` | ViewModel de l'écran `MainMenu` | `RGame/Uncapped/UI/PlayScreenVM.cs` | `-1445952170` |
| `UIMainMenuEntryPopupFlow` | flux des popups d'entrée du menu | `RGame/Uncapped/UI/UIMainMenuEntryPopupFlow.cs` | `1011773157` |
| `UIPlayMainScreen` | contrôleur de l'écran `PlayMainScreen` | `RGame/Uncapped/UI/UIPlayMainScreen.cs` | `619787533` |
| `ViewModel<T>` | base des ViewModels Bindy | `RGame/Uncapped/UI/ViewModel.cs` | générique |
| `ModalConfirmVM` | ViewModel des modales de confirmation | `RGame/Uncapped/UI/ModalConfirmVM.cs` | via prefab |

Les `fileID` ci-dessus sont **stables entre les exports 2022 et 2026**. Ils
servent de clé de correspondance quand les noms de classes ou les GUID
d'assets changent. Ils ne doivent pas être confondus avec les `fileID`
d'instances de `GameObject` ou de composants, qui varient d'un prefab à
l'autre.

## 3. Retail et reconstruction : ne pas mélanger

Le dépôt contient deux choses différentes :

| Élément | Nature | Usage autorisé |
|---|---|---|
| `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\` | build retail réel | preuve de référence |
| `unity/ripped_2022_3_40f1/` | export AssetRipper du build retail | lecture des prefabs et scènes |
| `unity/ripped_2026_2_0_0/` | second export, plus complet sur les champs sérialisés | lecture des `Show UI Object`, des champs de contrôleurs |
| `unity/MainProjectBuild2/` et projet Unity 6 | reconstruction / tests | prototypage seulement |
| `E:\BattleAcesPlayer\BattleAces.exe` | autre client Unity 6 | hors périmètre |

La reconstruction Unity 6 (`MenuController`, `ScreenCatalog`, prefabs
instanciés à la main) **n'est pas** une preuve de l'architecture retail. Elle
sert à tester des idées. Toute affirmation sur le retail doit venir d'un asset
2022/2026, d'un dump ou d'un désassemblage.

## 4. Ce que recouvre le mot « menu »

Dans ce build, « menu » regroupe plusieurs familles qui n'ont pas le même
cycle de vie :

| Famille | Exemple | Affichage | Pool |
|---|---|---|---|
| Écran racine | `MainMenu` (id `1`) | `UIMenuController.UpdateVisibility(true)` | pool de `MainMenu` |
| Écran de navigation | `OptionsMenu` (id `4`), `EditDeckScreen` (nœud `LoadoutScreen`, id `3`) | nœud `Show UI Object` du flow graph | pool du prefab |
| Modale | `ModalConfirmVM` (id `67`, `121`), `KoreanComplianceDialogVM` (id `129`) | `ShowUIObject.Show` depuis un contrôleur ou un signal | pool modal |
| Dialogue simple | `SimpleDialogVM` (id `89`) | `UIPopupController` | pool modal |
| Spinner | `SpinnerDialogVM` (id `107`) | `UIPopupController` | pool modal |
| Notification | prefabs de notification | `UINotificationCanvas` | pool dédié |
| HUD / in-game | `UIInGameContent` (id `2`), `ReplayUI` (id `151`) | `UIGameCanvas` | pool dédié |

Un même prefab peut être utilisé par plusieurs entrées de la table : par
exemple l'id `34` (`ShopItemPreviewScreen`) est utilisé par `ShopItemPreview`
et `FeatureBundle`, et l'id `6` (`LoadSaveDeckPopup`) par `SaveDeck` et
`LoadDeck`.

## 5. Flux de haut niveau

```text
level0
  └─ RGameInit.Start
       ├─ Tables.LoadAllPreMenuTable / LoadAll
       ├─ LocalizationSettings.GetInitializationOperation
       ├─ UIPrefabTable.DebugLoadAllUI
       ├─ PersistentManagersSO.LoadAssetAsync
       └─ AssetMemoryManager.LoadSceneAsset(RGameManagers)
            └─ RGameMainMenuState.TransitionIn
                 └─ UIMenuController.Initialize
                      ├─ UIMenuTutorialController.Init
                      ├─ UpdateVisibility(true)
                      │    └─ ShowUIObject.Show(pool)
                      │         └─ MainMenu (id 1, canvas 4 → UIMenuCanvas)
                      └─ CheckTutorialTrigger(true)

Navigation :
  bouton → signal ButtonId (ex. MainMenu/OptionMenu)
        → FlowController / MenuFlowController
        → nœud Show UI Object
        → ShowUIObject.Show(pool)
        → prefab dans le canvas demandé
```

Le flow graph ne crée **pas** `MainMenu` : le nœud `MainMenu` ne contient
aucun `ShowUIObject`. Le graphe ne fait que la navigation à partir du moment
où le menu est déjà affiché. Voir [03_flow_graph.md](03_flow_graph.md).

## 6. Identifiants et conventions

- `id` : entier de `UIPrefabTable._id`.
- `canvas` : `CanvasType` (`Popup=0`, `Menu=1`, `Dialog=2`, `Notification=3`,
  `WorldCenter=4`, `WorldLeft=5`, `WorldRight=6`).
- `ButtonId` : couple `Category/Name` d'un signal Doozy.
- `guid` : identifiant d'asset Addressables ou de dépendance.
- `fileID` : identifiant local dans un fichier YAML Unity ; pour un
  `MonoBehaviour`, le `m_Script.fileID` identifie la classe.
- Les tailles de `RectTransform` sont en unités locales du prefab, pas en
  pixels écran.

## 7. Limites

- Le contenu textuel des tables de localisation n'est pas extrait.
- Les sprites et matériaux non addressables ne sont pas tous résolus.
- La scène cockpit `b0e7222a4cba37e4db5597f48c5ec133` est absente ; le cockpit
  n'est pas chargé dans ce build, donc le repli `World* → UIMenuCanvas`
  s'applique.
- Le statut réel de `PlayMainScreen` reste incertain : il n'est référencé que
  par `UIPrefabTable` et par lui-même.

Voir [11_etat_et_verifications.md](11_etat_et_verifications.md) pour la liste
des preuves et des questions ouvertes.
