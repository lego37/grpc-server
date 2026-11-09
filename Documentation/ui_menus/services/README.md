# Services UI — documentation opérationnelle

**But** : décrire les services qui **chargent**, **instancient**, **animent** et **libèrent** les menus retail, sous forme de fiches réutilisables pour écrire du code. Chaque fiche donne le contrat réel (champs, méthodes, signaux), la séquence d'appels, les valeurs observées et une recette de réimplémentation.

**Périmètre** : build retail `37822`, Unity `2022.3.40f1`, IL2CPP, `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe`. Les types viennent de `work\DiffableCs\` (dump `cpp2il`) et des scènes/prefabs de `unity\ripped_2026_2_0_0\ExportedProject\Assets`.

**Ce que cette documentation n'est pas** : une deuxième copie des fiches `01`–`15` de `Documentation/ui_menus/`. Les fiches générales racontent *ce qui existe* ; les fiches `services/` expliquent *comment le refaire* et *où ça casse*. Les renvois sont explicites.

---

## 1. Comment lire une fiche

Chaque fiche suit le même plan :

1. **Rôle** — à quoi sert le service, ce qu'il ne fait pas.
2. **Contrat** — champs sérialisés, offsets, méthodes, interfaces.
3. **Séquence** — ordre exact des appels, avec les preuves.
4. **Valeurs observées** — ids, canvas, GUID, constantes.
5. **Recette** — code C# ou pseudo-code pour le reconstruire.
6. **Points de panne** — symptôme → cause → correctif.
7. **Vérification** — comment contrôler que la réimplémentation est fidèle.

Niveaux de preuve utilisés partout :

| Niveau | Signification |
|---|---|
| **Prouvé** | lu dans un asset, un dump IL, un prefab ou une scène |
| **Inféré** | déduit d'un ensemble cohérent, sans symbole direct |
| **Reconstruction** | proposition pour le projet Unity 6, non retail |

---

## 2. Les fiches

| Fiche | Rôle | Question à laquelle elle répond | État |
|---|---|---|---|
| [01_bootstrap_et_ordre_de_chargement.md](01_bootstrap_et_ordre_de_chargement.md) | Séquence de démarrage `RGameInit` → `RGameManagers` → `MainMenu` | dans quel ordre charger tables, localisation, prefabs, scène ? | Complet |
| [02_tables_de_donnees.md](02_tables_de_donnees.md) | `RGameRequiredTables`, `StaticTables`, `AsyncAssetTables`, `IntTable` | comment stocker et retrouver un élément par `id` ? | Complet |
| [03_addressables_et_memoire.md](03_addressables_et_memoire.md) | `AssetMemoryManager`, buckets, `GameSceneSO` | qui possède un asset chargé et quand le libérer ? | Complet |
| [04_localisation_service.md](04_localisation_service.md) | `LocalizeStringBindTMP`, `LocalizeStringArgumentBindReceiver`, `LocalizationUtilities` | comment un texte localisé arrive dans un TMP ? | Complet |
| [05_uiprefabtable_et_catalogue.md](05_uiprefabtable_et_catalogue.md) | `UIPrefabTable`, `UIPrefabType`, `IntegerElement` | comment un `id` devient un prefab ? | Complet |
| [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md) | `UIPoolManager`, `UIObjectPool`, pools modal/collection/locaux | comment réutiliser les instances sans fuite ? | Complet |
| [07_uilifecycleowner_et_viewmodels.md](07_uilifecycleowner_et_viewmodels.md) | `UIObject`, `UILifecycleOwner`, handlers, modèles | dans quel ordre créer, injecter, animer, libérer ? | Complet |
| [08_uimenucontroller_et_navigation.md](08_uimenucontroller_et_navigation.md) | `UIMenuController`, `NavigationStack`, `MenuUIState` | qui affiche `MainMenu` et qui gère le retour ? | Complet |
| [09_flow_graph_service.md](09_flow_graph_service.md) | `MenuFlowController`, `ShowUIObjectNode`, `UILink` | comment un bouton ouvre un écran ? | Complet |
| [10_uipopupcontroller_et_dialogues.md](10_uipopupcontroller_et_dialogues.md) | `UIPopupController`, `UIDialogController`, modales | comment demander un dialogue simple ou un spinner ? | Complet |
| [11_uiloginflowcontroller.md](11_uiloginflowcontroller.md) | `UILoginFlowController`, connexion, reconnexion | quel modal pour quel état de connexion ? | Complet |
| [12_canvas_et_rendu.md](12_canvas_et_rendu.md) | `CanvasType`, racines `IUIRoot`, canvas de `RGameManagers`, caméra UI | dans quel canvas et quel ordre de tri dessiner ? | Complet |
| [13_notifications_et_postgame.md](13_notifications_et_postgame.md) | `UINotificationController`, `UIPostGameController`, vidéo | comment afficher une notification ou un écran post-partie ? | Complet |

---

## 3. Index des séquences de chargement

C'est l'index à consulter en premier quand on cherche « à quel moment X est chargé ».

| # | Séquence | Déclencheur | Étapes | Fiche |
|---:|---|---|---|---|
| S0 | Démarrage moteur | `Battle Aces.exe` | `RuntimeInitializeOnLoadMethod(SubsystemRegistration)` → `Awake` → `Start` (`async void`) | 01 |
| S1 | Tables pré-menu | `RGameInit.Start` | `Tables.LoadAllPreMenuTable()` : 12 tables dont `UIPrefabTable`, `MenuUIStateTable`, `OptionSettingTable`, les 5 tables audio UI | 01, 02 |
| S2 | Localisation | `RGameInit.Start` | `LocalizationSettings.GetInitializationOperation()` → attente de l'opération | 01, 04 |
| S3 | Préchargement UI | `RGameInit.Start` | `UIPrefabTable.DebugLoadAllUI()` → 131 `LoadUIPrefabAssetAsync` | 01, 05 |
| S4 | Scène managers | `RGameInit.Start` | `_managersSceneSO.LoadAssetAsync<GameSceneSO>()` → `AssetMemoryManager.LoadSceneAsset(SceneAddress, bucket)` | 01, 03 |
| S5 | Tables complètes | `RGameInit.Start` | `Tables.LoadAll()` : 37 tables de gameplay/cosmétique/saison | 01, 02 |
| S6 | Audio de groupe | `RGameInit.Start` | `Tables.LoadInBackground()` → `AsyncAssetTables.LoadTableInBackground<LargeGroupAudioTable>` | 02 |
| S7 | Unités | `RGameInit.Start` | préchargement des `UnitDefinition.PrefabAsset` | 01 |
| S8 | Menu racine | `RGameMainMenuState.TransitionIn` | `UIMenuController.Initialize()` → `UpdateVisibility(true)` → `ShowUIObject.Show(pool)` → `MainMenu` id `1` | 01, 08 |
| S9 | Navigation | clic bouton | signal `ButtonId` → `MenuFlowController.TravelToScreen` → nœud `ShowUIObjectNode.OnEnter` → `ShowUIObject.Show` | 09 |
| S10 | Résolution canvas | `TakeByKey(key, CanvasType)` | `IMenuDependenciesProvider.GetCanvasRoot` → `IUIRoot.Root` → `TakeByKey(key, Transform)` | 06, 12 |
| S11 | Prise d'instance | `TakeByKey` | `GetPool(key)` → `CreatePooledItem` ou `Take` → parent → activation | 06 |
| S12 | Cycle de vie | `UIObject.Initialize` | `UILifecycleOwner.Create` → `ICreateHandler` → `IInitializeHandler` → `TransitionIn` | 07 |
| S13 | Injection de modèle | `ShowUIObject.Show` | `UILifecycleOwner.UpdateSerializableModel` → `ISerializableModelReceiver.UpdateModel` | 07 |
| S14 | Sortie | `GoBack` / `Release` | `TransitionOut(isInstant)` → `IReleaseHandler` → `Release(UIObject)` au pool | 07, 09 |
| S15 | Popup | `UIShowSimpleDialogSignal` / `UIShowSpinnerDialogSignal` | `UIPopupController` → `_simpleDialog` id `89` ou `_spinnerDialog` id `107` | 10 |
| S16 | Connexion | changement de `ConnectionStatus` | `UILoginFlowController.ShowModal` → prefab id `67` avec `ModalConfirmModel` | 11 |
| S17 | Notification | `UINotificationDataSignal` | `UINotificationController.OnNotificationSignal` → `_activeNotifications` | 13 |
| S18 | Post-partie | `UIPostGameFlowSignal` | `UIPostGameController` FSM : `MatchResult` → `RankPromotion` → `ProvingGrounds` → `QuestProgress` → `Battlepass` → `AdditionalRewards` | 13 |
| S19 | Vidéo | `PlayCinematicSignal` | `VideoPlayerCanvasController.PlayCinematic` → `_cinematicCanvasAsset` | 13 |

### 3.1 Vue en un coup d'œil

```text
S0  moteur
 └─ S1  tables pré-menu (12)
     ├─ S2  localisation
     ├─ S3  préchargement des 131 prefabs UI
     └─ S4  scène RGameManagers
          ├─ S5  tables complètes (37)
          ├─ S6  LargeGroupAudioTable (fond)
          └─ S7  prefabs d'unités
               └─ S8  MainMenu
                    ├─ S9  navigation flow graph
                    │    └─ S10 → S11 → S12 → S13 (affichage d'un écran)
                    ├─ S15 popup
                    ├─ S16 connexion
                    ├─ S17 notification
                    ├─ S18 post-partie
                    └─ S19 vidéo
```

---

## 4. Ce que les fiches prouvent (et ce qu'elles n'ont pas pu prouver)

**Prouvé par cette campagne** :

- la répartition exacte des 50 `AssetReferenceT` de `RGameRequiredTables` : **12 pré-menu**, **37 dans `LoadAll`**, **1 en arrière-plan** (`LargeGroupAudioTable`) ;
- les 8 buckets de `RGameConstants.AssetMemoryBucket` : `Global=0` … `FTUE=7` ;
- les 6 contrôleurs `IUIRoot` référencés par `RGameSingleton` et la résolution `CanvasType → Root` ;
- les 10 canvas de `RGameManagers` avec render mode, sorting layer, ordre, plane distance et `m_AdditionalShaderChannelsFlag: 25` ;
- `LocalizeStringBindTMP` : `RequireComponent(TextMeshProUGUI)`, `StringReference`, `Arg0`–`Arg3`, `BindArg`/`GetArg`/`UpdateTargetText` ;
- `LocalizeStringArgumentBindReceiver` : `RequireComponent(LocalizeStringEvent)`, `Arg1`–`Arg4` ;
- `LocalizationUtilities` : `EnglishLocale`, `ActiveLocales`, mapping Steam ↔ `LocaleIdentifier`, `TryGetLocalizedStringValue` ;
- `UIPoolManager` : deux seules implémentations concrètes (`UIObjectModalPool`, `UIObjectCollectionPool`) et le message d'erreur `UIPoolConfig does not exist for type {0}.` ;
- `ShowUIObjectNode` : `Payloads`, `ShowUIObject[]`, `ClearBehaviour`, `SelfClearOnExit`, `CanGoBack`, `SetModel(index, model)` ;
- `UIPostGameController` : 6 états FSM et 7 `ShowUIObject<T>` sérialisés ;
- `VideoPlayerCanvasController` : `_cinematicCanvasAsset`, `_uiCamera`, `PlayCinematic`, `ReleaseVideo`, callbacks ;
- `UIPopupController` : les deux dialogues d'erreur (`achat` et `serveur`) passent par `ShowSimpleDialog` → `_simpleDialog` id `89`, avec `PopupType.PurchaseError = 0` / `PopupType.ServerError = 1` ;
- le mapping `CanvasType → IUIRoot` : `switch` natif de `RGameSingleton.GetCanvasRoot` (`Popup=0xE8`, `Menu=0xC8`, `Dialog=0xD0`, `Notification=0xF0`, `World*=IMenuSceneManager`) ;
- les RenderTextures des bundles : `CosmeticPreviewRenderTexture` 1440², `UnitPreviewRT` 1024², `MinimapFogOfWar` 256² ×2 (UnityPy).

**Points précisés depuis** :

- le choix du type de pool est **prouvé** : `UIPrefabType.PoolInfo.IsModal` (offset `0x2C`) sélectionne `UIObjectModalPool`, sinon `UIObjectCollectionPool` (`UIPoolManager.Init`, `0x183D5C410`) ;
- l'affectation des buckets aux chargements concrets reste une **limite de méthode** : l'enum `RGameConsts.AssetMemoryBucket` est prouvé, mais chaque appel passe la constante inlinée (aucun symbole nominatif par appel).

---

## 5. Conventions

- `id` : `UIPrefabType._id`, clé de `UIPrefabTable`.
- `canvas` : `CanvasType` (`Popup=0`, `Menu=1`, `Dialog=2`, `Notification=3`, `WorldCenter=4`, `WorldLeft=5`, `WorldRight=6`).
- `bucket` : valeur de `AssetMemoryBucket`.
- `fileID` de script : identifiant stable d'une classe entre les exports 2022 et 2026.
- GUID : toujours préciser **export** (AssetRipper) ou **catalogue** (Addressables) ; ce ne sont pas les mêmes espaces.
- Les recettes C# sont des **reconstructions** : elles ne prétendent pas être le code retail.

---

## 6. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire le démarrage | 01 → 02 → 03 → 04 |
| Refaire le catalogue et le pooling | 05 → 06 → 07 → 12 |
| Refaire la navigation | 08 → 09 → 10 |
| Refaire les surcouches | 11 → 13 |
| Diagnostiquer un écran vide | 12 §5, puis 06 §7, puis 07 §7 |

---

## Liens

- Vue d'ensemble des menus : [`../README.md`](../README.md)
- Démarrage détaillé (preuves IL) : [`../02_boot.md`](../02_boot.md)
- Runtime et pooling (description) : [`../05_runtime.md`](../05_runtime.md)
- Flow graph (31 nœuds, 35 arêtes) : [`../03_flow_graph.md`](../03_flow_graph.md)
- Canvas et catalogue des 131 prefabs : [`../04_canvas_et_prefabs.md`](../04_canvas_et_prefabs.md)
- Pièges d'analyse : [`../09_echecs_et_pieges.md`](../09_echecs_et_pieges.md)
- Shaders et rendu : [`../shaders/README.md`](../shaders/README.md)

---

## Dépendances, points d'entrée et contraintes

### Dépendances entre services

```text
RGameInit
  └─ 01 bootstrap
       ├─ 02 tables ── 03 Addressables ── 05 UIPrefabTable
       ├─ 04 localisation
       └─ 06 UIPoolManager ── 07 UILifecycleOwner
                                  ├─ 08 UIMenuController ── 09 flow graph
                                  ├─ 10 popups ── 11 login
                                  ├─ 12 canvas / rendu
                                  └─ 13 notifications / postgame
```

### Points d'entrée

| Objectif | Point |
|---|---|
| Ajouter un écran | `UIPrefabTable` + `MenuUIState` + nœud de flow |
| Ajouter un service UI | `RGameInit` + ordre de chargement |
| Modifier le pooling | `UIPoolManager` / `UIObjectPool` |
| Modifier la navigation | `UIMenuController` / `MenuFlowController` |
| Ajouter une notification | `UINotificationController` |

### Contraintes

- L'ordre de boot est **séquentiel** (tables → localisation → préchargement →
  scène managers → tables complètes → menu).
- Les assets sont **addressables** et possédés par `AssetMemoryManager`.
- Les canvas dépendent du `CanvasType` et de l'ordre de tri.
- Les ViewModels sont injectés par `UILifecycleOwner` ; ne pas les instancier
  à la main.
- Le pool modal ne contient qu'un objet (piège connu, cf. `../09_echecs_et_pieges.md`).
