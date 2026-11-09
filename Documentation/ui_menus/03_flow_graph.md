# 03 — Le flow graph des menus

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour les nœuds, les arêtes et les `ButtonId` du menu
principal. Le détail de l'exécution interne de Doozy n'est pas nécessaire pour
reconstruire les écrans.

## 1. Ce que fait le flow graph — et ce qu'il ne fait pas

Le flow graph est un `FlowGraph` **Doozy Nody** nommé `GlobalMenuFlowGraph`.
Il décrit la **navigation entre écrans** à partir du menu principal :

- quel bouton (`ButtonId`) mène à quel nœud ;
- quel prefab (`ShowUIObject`) le nœud affiche ;
- quel son est joué avant l'affichage ;
- quel signal « monde » est émis (`UI:WorldMoveMain`, `UI:WorldMoveLeft`,
  `UI:WorldMoveRight`, `UI:LoadoutScreen`, `UI:MainScreen`).

Il **ne crée pas** `MainMenu`. Le nœud `MainMenu` a `ShowUIObject: []` : il ne
contient aucune instruction d'affichage. Le menu principal est instancié par
`UIMenuController.UpdateVisibility(true)` avant que la navigation ne commence.
Voir [02_boot.md](02_boot.md).

## 2. Identité de l'asset

| Propriété | Valeur |
|---|---|
| nom | `GlobalMenuFlowGraph` |
| chemin export | `Assets/RGame/Content/UI/FlowGraph/GlobalMenuFlowGraph.asset` |
| `Id` | `9e9b7c9e-cd5b-4ddb-87a1-6ef62a39a570` |
| `GraphName` | `Flow Graph` |
| `Nodes` | 31 entrées |
| nœud racine | `Start` (`NodeId` `217a983a-ed49-42f0-9554-05b4de4c1bbf`, GUID `42c8949708df0644ab88e2d708414968`) |
| `ActiveNode` | `0` |
| `IsSubGraph` | `0` |

Le graphe est référencé par un `FlowController` Doozy. Dans `RGameManagers`,
le contrôleur de flux est injecté via `FlowControllerDependencyInjector`
(`[RequireComponent(typeof(FlowController))]`), qui expose
`IInjectMenuDependencies`.

## 3. Les 31 nœuds

### 3.1 Nœud de départ

| Nœud | Type | Rôle |
|---|---|---|
| `Start` | `Start` | point d'entrée ; `Passthrough: 1`, `ClearGraphHistory: 1` |

### 3.2 Nœuds `Show UI Object` (21)

| Nœud | Fichier | id | canvas | `ButtonId` de sortie | Payloads |
|---|---|---:|---:|---|---|
| `MainMenu` | `Show UI Object_0.asset` | — | — | 12 sorties (voir §4) | `UI:WorldMoveMain`, `UI:MainScreen` |
| `OptionsMenu` | `Show UI Object_9.asset` | `4` | `2` (Dialog) | `MainMenu/Back` | aucun |
| `ProfileScreen` | `Show UI Object_7.asset` | `13` | `1` (Menu) | `MainMenu/Back` | aucun |
| `LoadoutScreen` | `Show UI Object_3.asset` | `3` | `5` (WorldLeft) | `EditDeckScreen/ImportDeck`, `SaveDeck`, `LoadDeck`, `DeckRecommendation` + `None` | `UI:WorldMoveLeft`, `UI:LoadoutScreen` |
| `SelectUnit` | `Show UI Object_17.asset` | `7` | `5` (WorldLeft) | deux `None` | `UI:LoadoutScreen`, `UI:WorldMoveLeft` |
| `ImportDeck` | `Show UI Object_6.asset` | `9` | `0` (Popup) | `None` | `UI:LoadoutScreen` |
| `SaveDeck` | `Show UI Object_13.asset` | `6` | `0` (Popup) | `None` | `UI:LoadoutScreen` |
| `LoadDeck` | `Show UI Object_19.asset` | `6` | `0` (Popup) | `None` | `UI:LoadoutScreen` |
| `DeckRecommendation` | `Show UI Object.asset` | `154` | `0` (Popup) | `None` | `UI:LoadoutScreen` |
| `FriendsListScreen` | `Show UI Object_15.asset` | `16` | `5` (WorldLeft) | `MainMenu/Back` | `UI:WorldMoveLeft` |
| `CosmeticMainScreen` | `Show UI Object_2.asset` | `12` | `5` (WorldLeft) | `None` | `UI:WorldMoveLeft` |
| `ShopScreen` | `Show UI Object_14.asset` | `19` | `6` (WorldRight) | `ShopScreen/ShopDeal`, `Battlepass`, `FeatureBundle`, `SeasonItemPreviewScreen` | `UI:WorldMoveRight` |
| `ShopItemPreview` | `Show UI Object_10.asset` | `34` | `4` (WorldCenter) | `None` | `UI:WorldMoveMain` |
| `FeatureBundle` | `Show UI Object_5.asset` | `34` | `4` (WorldCenter) | `ShopScreen/None` | `UI:WorldMoveMain` |
| `BattlePassScreen` | `Show UI Object_18.asset` | `40` | `4` (WorldCenter) | `BattlePassScreen/ShopSubscription` | `UI:WorldMoveMain` |
| `UncappedTVScreen` | `Show UI Object_4.asset` | `48` | `6` (WorldRight) | `MainMenu/Back` | `UI:WorldMoveRight` |
| `FTUEScreen` | `Show UI Object_16.asset` | `50` | `4` (WorldCenter) | `MainMenu/Back` | `UI:WorldMoveMain` |
| `LeaderboardScreen` | `Show UI Object_1.asset` | `51` | `6` (WorldRight) | `MainMenu/Back` | `UI:WorldMoveRight` |
| `CollectionUnitInfoScreen` | `Show UI Object_12.asset` | `53` | `6` (WorldRight) | `MainMenu/Back` | `UI:WorldMoveRight` |
| `CollectionScreen` | `Show UI Object_8.asset` | `54` | `6` (WorldRight) | `CollectionScreen/None` | `UI:WorldMoveRight` |
| `CustomGameScreen` | `Show UI Object_11.asset` | `97` | `4` (WorldCenter) | `MainMenu/Back` | `UI:WorldMoveMain` |

Le nom du nœud n'est pas toujours celui du prefab. Les trois écrans
principaux de la fiche 14 ont un prefab dont le nom diffère :
`LoadoutScreen` → `EditDeckScreen.prefab`, `ShopScreen` →
`ShopMainScreen.prefab`, `BattlePassScreen` → `BattlepassMainScreen.prefab`.
Toujours résoudre `_prefabKey._id` dans `UIPrefabTable` avant de conclure.

### 3.3 Nœuds `Play Sound` (9)

| Nœud | Fichier | `_audioKey._id` | `_channelType` | `_eventType` |
|---|---|---:|---:|---:|
| `LoadoutSound` | `Play Sound_4.asset` | `1` | `11` | `0` |
| `CosmeticSound` | `Play Sound.asset` | `2` | `11` | `0` |
| `CustomGameSound` | `Play Sound_7.asset` | `3` | `11` | `0` |
| `ProfileSound` | `Play Sound_2.asset` | `4` | `11` | `0` |
| `BattlepassSound` | `Play Sound_1.asset` | `5` | `11` | `19` |
| `FTUESound` | `Play Sound_5.asset` | `6` | `11` | `0` |
| `ShopSound` | `Play Sound_3.asset` | `7` | `11` | `0` |
| `CollectionSound` | `Play Sound_6.asset` | `8` | `11` | `0` |
| `FriendsSound` | `Play Sound_0.asset` | `9` | `11` | `0` |

Les nœuds de son n'ont qu'une sortie, sans `ButtonId`, et mènent directement à
l'écran correspondant. `BattlepassSound` a `_eventType=19` ; les autres `0`.
`19` = `SoundEventType.MenuTransition` (énumération `Uncapped.SoundEventType`,
`0` = `None`).

## 4. Les 12 sorties du nœud `MainMenu`

Ordre des ports et `ButtonId` exacts :

| # | `ButtonId` | Nœud suivant | Écran affiché |
|---:|---|---|---|
| 1 | `MainMenu/LoadoutScreen` | `LoadoutSound` | `LoadoutScreen` (id `3`) |
| 2 | `MainMenu/OptionMenu` | `OptionsMenu` | `OptionsMenu` (id `4`) |
| 3 | `MainMenu/BattlePassScreen` | `BattlepassSound` | `BattlePassScreen` (id `40`) |
| 4 | `MainMenu/ProfileScreen` | `ProfileSound` | `ProfileScreen` (id `13`) |
| 5 | `MainMenu/FriendsListScreen` | `FriendsSound` | `FriendsListScreen` (id `16`) |
| 6 | `MainMenu/ShopScreen` | `ShopSound` | `ShopScreen` (id `19`) |
| 7 | `MainMenu/CustomGameScreen` | `CustomGameSound` | `CustomGameScreen` (id `97`) |
| 8 | `MainMenu/CosmeticScreen` | `CosmeticSound` | `CosmeticMainScreen` (id `12`) |
| 9 | `MainMenu/UncappedTVScreen` | `UncappedTVScreen` | `UncappedTVScreen` (id `48`) |
| 10 | `MainMenu/FTUEScreen` | `FTUESound` | `FTUEScreen` (id `50`) |
| 11 | `MainMenu/LeaderboardScreen` | `LeaderboardScreen` | `LeaderboardScreen` (id `51`) |
| 12 | `MainMenu/CollectionScreen` | `CollectionSound` | `CollectionScreen` (id `54`) |

`MainMenu` a un port d'entrée `CanGoBack: false`. Les écrans de navigation ont
presque tous `CanGoBack: true`, sauf `DeckRecommendation`, `SaveDeck`,
`LoadDeck`, `ImportDeck`, `ShopItemPreview`, `FeatureBundle`,
`CollectionUnitInfoScreen` et `SelectUnit` selon les cas — le champ est lu
dans l'asset du nœud, pas dans le prefab.

## 5. Les 35 arêtes

```text
Start --[None]--> MainMenu

MainMenu --[MainMenu/LoadoutScreen]--> LoadoutSound
MainMenu --[MainMenu/OptionMenu]--> OptionsMenu
MainMenu --[MainMenu/BattlePassScreen]--> BattlepassSound
MainMenu --[MainMenu/ProfileScreen]--> ProfileSound
MainMenu --[MainMenu/FriendsListScreen]--> FriendsSound
MainMenu --[MainMenu/ShopScreen]--> ShopSound
MainMenu --[MainMenu/CustomGameScreen]--> CustomGameSound
MainMenu --[MainMenu/CosmeticScreen]--> CosmeticSound
MainMenu --[MainMenu/UncappedTVScreen]--> UncappedTVScreen
MainMenu --[MainMenu/FTUEScreen]--> FTUESound
MainMenu --[MainMenu/LeaderboardScreen]--> LeaderboardScreen
MainMenu --[MainMenu/CollectionScreen]--> CollectionSound

LoadoutSound --[None]--> LoadoutScreen
LoadoutScreen --[None]--> SelectUnit
LoadoutScreen --[EditDeckScreen/ImportDeck]--> ImportDeck
LoadoutScreen --[EditDeckScreen/SaveDeck]--> SaveDeck
LoadoutScreen --[EditDeckScreen/LoadDeck]--> LoadDeck
LoadoutScreen --[EditDeckScreen/DeckRecommendation]--> DeckRecommendation
SelectUnit --[None]--> BattlepassSound
SelectUnit --[None]--> FTUESound

CosmeticSound --[None]--> CosmeticMainScreen
CosmeticMainScreen --[None]--> BattlepassSound

FriendsSound --[None]--> FriendsListScreen
BattlepassSound --[None]--> BattlePassScreen
ProfileSound --[None]--> ProfileScreen
ShopSound --[None]--> ShopScreen
FTUESound --[None]--> FTUEScreen
CollectionSound --[None]--> CollectionScreen
CustomGameSound --[None]--> CustomGameScreen

ShopScreen --[ShopScreen/ShopDeal]--> ShopItemPreview
ShopScreen --[ShopScreen/Battlepass]--> BattlepassSound
ShopScreen --[ShopScreen/FeatureBundle]--> FeatureBundle
ShopScreen --[ShopScreen/SeasonItemPreviewScreen]--> ShopItemPreview

FeatureBundle --[ShopScreen/None]--> ShopItemPreview
CollectionScreen --[CollectionScreen/None]--> CollectionUnitInfoScreen
```

Remarques :

- `SelectUnit` a deux sorties `None` : l'une mène à `BattlepassSound`, l'autre
  à `FTUESound`. Le choix dépend du bouton cliqué dans l'écran, pas du
  `ButtonId` (les deux sont `None`).
- `LoadoutScreen` a une sortie `None` vers `SelectUnit` et quatre sorties
  nommées `EditDeckScreen/*` vers les popups de deck.
- `ShopScreen` a deux sorties vers le même nœud `ShopItemPreview` (`ShopDeal`
  et `SeasonItemPreviewScreen`). Le modèle ou l'état interne distingue les
  deux cas.
- `CollectionScreen` a une sortie `CollectionScreen/None` vers
  `CollectionUnitInfoScreen`.

## 6. `ShowUIObject` dans un nœud Doozy

Chaque nœud `Show UI Object` contient une liste `ShowUIObject` :

```yaml
ShowUIObject:
- _prefabKey:
    _id: 4
  _model:
    rid: 3535967329135886366
  _overrideCanvasLayer: 0
  _canvasLayer: 2
  _parent: {fileID: 0}
```

- `_prefabKey._id` : id dans `UIPrefabTable`.
- `_model.rid` : référence vers un objet sérialisé dans `references.RefIds`
  (par exemple `ShowUIBlurModel` pour `OptionsMenu`).
- `_overrideCanvasLayer` : `0` dans tous les nœuds du graphe global.
- `_canvasLayer` : `CanvasType` cible.
- `_parent` : `{fileID: 0}` dans tous les nœuds du graphe global.

Le nœud `OptionsMenu` porte un `ShowUIBlurModel` avec `ShowBlur: 0`. Le modèle
est injecté dans le ViewModel `ShowUIBlurVM` du prefab.

## 7. Exécution : `MenuFlowController`

`MenuFlowController` est l'adaptateur entre le `FlowGraph` Doozy et le code
métier. Il implémente `IMenuFlowController` et possède :

| Champ | Rôle |
|---|---|
| `_flowGraph` | graphe chargé |
| `_travelToNode` | nœud cible courant |
| `_signalRouter` | bus de signaux |

Méthodes publiques :

| Méthode | Rôle |
|---|---|
| `Init(SignalRouter, FlowGraph)` | branche le graphe et le routeur |
| `TravelToScreen()` | avance vers le nœud cible |
| `TravelToScreen(object model)` | avance avec un modèle |
| `TravelToScreen(UILink)` | avance vers le prefab d'un `UILink` |
| `TravelToScreen(UILinkWithModel)` | idem avec modèle |
| `GoBack()` | retour arrière |
| `ReturnToRootNode()` | retour au nœud racine |
| `CheckActiveTarget()` | renvoie la clé du prefab actif |
| `BackToRootNode()` | implémentation interne du retour racine |
| `BreadthFirstSearchNode(FlowNode goal)` | recherche du chemin |
| `TravelToNode(FlowNode goal)` | exécution du chemin |
| `OnActiveNodeChanged()` | réaction au changement de nœud actif |
| `HandleApplicationQuit()` | nettoyage à la fermeture |

Le déplacement se fait par **recherche en largeur** (`BreadthFirstSearchNode`)
dans le graphe, puis exécution des nœuds du chemin. `TravelToScreen` avec un
`UILink` cherche le `ShowUIObject` correspondant dans le nœud cible (filtre
sur `PrefabKey`). C'est ce qui permet d'ouvrir un écran par prefab plutôt que
par `ButtonId`.

`UIMenuController.HandleNavigationCompleteSignal` compare la clé active
(`IntKey<UIPrefabType>`) et, si elle a changé, appelle
`_tutorialController.CheckTutorialTrigger(false)`. Il ne crée pas le menu.

## 8. `CanGoBack` et la navigation

Chaque nœud `Show UI Object` a un port d'entrée `GoBackInputPortData` avec
`CanGoBack` :

- `MainMenu`, `DeckRecommendation` : `false` ;
- la majorité des autres : `true`.

Le `NavigationStack` global garde les écrans empilés. La touche/action
« retour » (`Cancel`) dépile et appelle `GoBack()` sur
`IMenuFlowController`. `UIMenuController.UpdateVisibility(false)` vide la pile
et revient au nœud racine avant de libérer `MainMenu`.

## 9. Ce qui se passe hors du flow graph

Tous les écrans ne passent pas par un nœud Doozy :

| Élément | Déclencheur | Preuve |
|---|---|---|
| `MainMenu` | `UIMenuController.UpdateVisibility(true)` | `_showMainMenu.Show(_pool)` |
| Modales de connexion | `UILoginFlowController.ShowModal` | ids `67` |
| Dialogue simple | `UIPopupController` sur `UIShowSimpleDialogSignal` | id `89` |
| Spinner | `UIPopupController` sur `UIShowSpinnerDialogSignal` | id `107` |
| Dialogues de confirmation | `ModalConfirmVM` via `UINavigationStackVM` | ids `52`, `67`, `121` |
| Notifications | `UINotificationCanvas` | contrôleur dédié |
| Post-game | `UIPostGameCanvas` | `PostGameController` |
| Écran `PlayMainScreen` | aucun nœud du graphe | id `15` non référencé |

`PlayMainScreen` (id `15`) n'est référencé ni par un `ShowUIObject` du graphe,
ni par un autre prefab. C'est un écran hérité ou alternatif (**limite** :
aucun lien entrant). Il ne faut pas l'utiliser comme menu principal pour ce
build.

## 10. Conséquences pour une reconstruction

- Le menu principal doit être affiché **avant** de brancher la navigation.
- Les `ButtonId` sont la clé de routage : `MainMenu/OptionMenu`,
  `MainMenu/LoadoutScreen`, etc.
- Un écran de navigation est un prefab + une entrée `UIPrefabTable` + un nœud
  `Show UI Object`. Le canvas du nœud doit correspondre au canvas attendu par
  le prefab.
- Les nœuds de son sont de simples étapes ; ils peuvent être fusionnés avec le
  nœud d'écran dans une reconstruction, mais il faut conserver les `ButtonId`.
- Les sorties `None` dépendent du bouton interne de l'écran ; il faut les
  traiter comme des transitions explicites dans le code de l'écran.
- Les payloads `UI:WorldMove*` sont des signaux de caméra/cockpit ; dans ce
  build sans cockpit, ils n'ont pas d'effet visible mais doivent être émis
  pour rester fidèle.

Voir [05_runtime.md](05_runtime.md) pour le cycle de vie des prefabs et
[08_recette_menu.md](08_recette_menu.md) pour la recette.
