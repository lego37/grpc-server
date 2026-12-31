# 12 — Glossaire

Dernière mise à jour : 30/10/2026.

Les termes sont classés par domaine. Les définitions sont celles du build
retail ; entre parenthèses, l'équivalent ou le nom exact quand il diffère.

## 1. Unity et assets

| Terme | Définition |
|---|---|
| **prefab** | modèle d'objet Unity réutilisable, stocké en YAML dans l'export. Les écrans de menu sont des prefabs. |
| **scène** (`.unity`) | niveau Unity. `RGameInit` démarre, `RGameManagers` porte les canvas, `RGameMenuScene` porte le hangar 3D. |
| **GameObject** | nœud de la hiérarchie Unity. Il porte des composants. |
| **composant** | objet attaché à un `GameObject` (`Transform`, `Canvas`, `Image`, `MonoBehaviour`…). |
| **MonoBehaviour** | composant scripté. Dans l'export, il est identifié par `m_Script: {fileID, guid}`. |
| **ScriptableObject** | asset de données (`UIPrefabTable`, `UIPoolManager`, `PersistentManagersSO`…). |
| **RectTransform** | `Transform` d'un élément UI : ancres, position ancrée, `sizeDelta`, pivot. |
| **ancre** (`anchorMin`/`anchorMax`) | point de référence d'un `RectTransform` dans son parent, exprimé en fractions `0..1`. |
| **position ancrée** (`anchoredPosition`) | position par rapport aux ancres, en unités locales. |
| **pivot** | point de rotation et de mise à l'échelle d'un `RectTransform`, en fractions de sa taille. |
| **Canvas** | racine de rendu UI. Trois modes : `ScreenSpaceOverlay`, `ScreenSpaceCamera`, `WorldSpace`. |
| **CanvasScaler** | composant qui adapte la taille de l'UI à la résolution. Réglage retail : 1920×1080, match `0,5`. |
| **GraphicRaycaster** | composant qui transforme les clics en événements UI. |
| **world-space** | canvas rendu dans la scène 3D, avec une caméra et un plan. `UIMenuCanvas` est world-space. |
| **screen-space** | canvas rendu collé à l'écran. La plupart des autres canvas de `RGameManagers` le sont. |
| **TMP** (TextMeshPro) | système de texte Unity. Les textes des menus sont des `TMP_Text`. |
| **SDF** | Signed Distance Field : format d'atlas de police TMP. Les polices sont `Tomorrow-* SDF`. |
| **HDRP** | High Definition Render Pipeline. Le build retail est en HDRP Medium. |
| **material** | matériau Unity. Les variantes TMP `Glow`, `Glow Dark`, `Ability` sont propres au jeu. |
| **sprite** | image 2D référencée par un composant `Image`. |
| **atlas** | texture qui regroupe plusieurs sprites ou glyphes. |
| **page d'atlas** (`sactx-*`) | texture de 2048² (ou 2048×1024) qui contient une partie des sprites d'un `SpriteAtlas`. |
| **`textureRect`** | rectangle tight d'un sprite dans la page, en pixels, origine bas-gauche. |
| **`atlasRectOffset`** | repère entier du packer ; ne pas l'utiliser comme rectangle de crop. |
| **`settingsRaw`** | entier qui encode `packed`, le mode de packing, la rotation et le type de maillage. |
| **tight** | maillage qui suit la silhouette du sprite ; le crop rectangulaire contient des marges transparentes. |
| **`uvTransform`** | `(pixelsToUnits, centre X atlas, pixelsToUnits, centre Y atlas)` ; sert au calcul des UV des vertices. |
| **`m_PackedSprites`** | liste des `Sprite` d'un `SpriteAtlas`. |
| **`m_RenderDataMap`** | table `m_RenderDataKey → SpriteAtlasData` (page, `textureRect`, `settingsRaw`). |

## 2. Export et identification

| Terme | Définition |
|---|---|
| **AssetRipper** | outil qui reconstruit un projet Unity à partir d'un build. Les exports sont `ripped_2022_3_40f1` et `ripped_2026_2_0_0`. |
| **export 2022** | export de référence pour les prefabs, scènes et `fileID` de scripts. Certains assets de configuration y sont des stubs. |
| **export 2026** | export qui contient les champs complets des nœuds Doozy, des contrôleurs et des pools. |
| **stub** | fichier exporté mais vide de contenu utile (souvent 404 octets). Exemple : `Show UI Object*.asset` en 2022. |
| **GUID** | identifiant 32 caractères hexadécimaux d'un asset ou d'un script. |
| **GUID racine** | GUID du fichier dans l'export AssetRipper (`.meta`). Valide à l'intérieur de l'export. |
| **GUID catalogue** | GUID de l'asset dans les bundles retail (`catalog.json`). Il diffère souvent du GUID racine. |
| **fileID** | identifiant local d'un objet dans un fichier Unity. Pour un script, il sert de clé de classe. |
| **`m_Script.fileID`** | identifiant stable d'une classe MonoBehaviour entre exports. Exemple : `UIMenuController=1068371913`. |
| **YAML** | format texte des assets Unity exportés. Un fichier contient plusieurs documents `--- !u!<classe> &<fileID>`. |
| **`PathID`** | identifiant d'un objet dans un bundle Unity. Sert à charger un asset précis sans lire tout le bundle. |
| **`container`** | table d'un bundle qui associe un chemin d'asset à un `PathID`. |
| **VA / RVA** | adresse virtuelle / adresse relative à l'image dans le binaire. Les dumps IL2CPP utilisent des VA. |
| **IL2CPP** | compilation du C# vers C++ puis natif. Le code retail n'est pas du bytecode managé. |
| **`GameAssembly.dll`** | bibliothèque native qui contient le code IL2CPP du jeu. |
| **`globalgamemanagers`** | fichier Unity qui contient les tables de scripts et les scènes de build. |
| **`level0`** | nom interne du premier niveau de build, pas un chemin de fichier. La scène réelle est `RGameInit.unity`. |
| **dump IL2CPP** | extraction des types, méthodes et adresses (`il2cpp.json`, `names_index.tsv`). |
| **`names_index.tsv`** | index RVA → nom de méthode, construit par `build_names_index.py`. |

## 3. Addressables et données

| Terme | Définition |
|---|---|
| **Addressables** | système de chargement d'assets par adresse ou GUID. Version retail : `1.21.21`. |
| **catalogue** (`catalog.json`) | index des assets et de leurs bundles. Fichier de 5 458 266 octets. |
| **bundle** | archive d'assets. 133 fichiers, 6 411,4 Mo au total. |
| **adresse** | clé lisible d'un asset Addressables (`Assets/RGame/...`). |
| **`internalId`** | identifiant interne d'un asset dans le catalogue (souvent le bundle + le `PathID`). |
| **`AssetReference`** | référence sérialisée vers un asset Addressables, stockée sous forme de GUID. |
| **`AssetReferenceGameObject`** | `AssetReference` typée vers un prefab. Utilisée par `UIPrefabTable`. |
| **`AssetLabelReference`** | référence vers un label Addressables. |
| **localisation** | système Unity Localization : collections de clés et tables par locale. |
| **collection** | ensemble de clés partagées (`Menu`, `OptionsMenu`, `GlobalUI`…). 29 collections. |
| **`Shared Data`** | asset qui contient les clés d'une collection (`m_Entries`). |
| **`m_TableCollectionName`** | nom logique de la collection, source de vérité (`EditDeck`, `Units`…). Peut différer du nom du dossier. |
| **`m_TableCollectionNameGuidString`** | GUID logique de la collection, distinct du GUID du fichier `Shared Data`. |
| **`StringTable`** | asset qui contient les traductions d'une collection pour une locale (`m_TableData`). |
| **`LocalizedStringTable`** | asset qui mappe un enum (`PopUpType`, `ErrorType`) vers une `LocalizedString`. Exemples : `PopUpTitleTable`, `PurchaseErrorStringTable`, `ServerErrorStringTable`. |
| **entrée orpheline** | `m_Id` présent dans une table de locale mais absent du `Shared Data` (83 entrées, en-US seulement). |
| **clé dupliquée** | `m_Key` identique pour deux `m_Id` (`ExpansionBuilt` dans `Units`). |
| **locale** | langue (`fr-FR`, `en-US`…). 16 locales, dont 7 partielles ou vides. |
| **`StringReference`** | couple table + clé utilisé par les composants de localisation. |
| **`LocalizeStringBindTMP`** | composant TMP qui résout une `StringReference` et accepte des arguments `Arg0`…`Arg3`. |
| **`LocalizeStringArgumentBindReceiver`** | composant qui reçoit `Arg1`…`Arg4` depuis Bindy. |
| **`[PH] ...`** | libellé placeholder d'un prefab exporté, remplacé au runtime par la localisation. |
| **repli anglais** | comportement quand une locale n'a pas de traduction : le jeu affiche l'anglais. |

## 4. Doozy et navigation

| Terme | Définition |
|---|---|
| **Doozy** | framework de graphes utilisé par le jeu (`DoTween`/`DoozyUI`). |
| **`FlowGraph`** | graphe de navigation. Le graphe global est `GlobalMenuFlowGraph.asset`. |
| **`FlowNode`** | nœud du graphe. Types observés : `Start`, `Play Sound`, `Show UI Object`. |
| **nœud `Start`** | point d'entrée du graphe. Pointe vers `MainMenu`. |
| **nœud `Show UI Object`** | nœud qui demande l'affichage d'un prefab via `ShowUIObject`. |
| **nœud `Play Sound`** | nœud qui joue un son (`_audioKey`). |
| **port** | entrée ou sortie d'un nœud. Les sorties sont souvent conditionnées par un `ButtonId`. |
| **`ButtonId`** | signal de navigation, au format `Écran/Bouton` (`MainMenu/OptionMenu`). |
| **payload** | donnée portée par un nœud (`UI:WorldMoveMain`, `UI:MainScreen`, `UI:LoadoutScreen`…). |
| **`CanGoBack`** | port d'entrée qui autorise le retour. |
| **`MainMenu/Back`** | `ButtonId` de retour vers le menu principal. |
| **`UIMenuController`** | contrôleur qui affiche et masque le menu principal. |
| **`MenuFlowController`** | contrôleur qui pilote le `FlowGraph`. |
| **`UIMenuTutorialController`** | contrôleur des tutoriels de menu (`CheckTutorialTrigger`). |
| **`UIPopupController`** | contrôleur des popups simples, spinners et dialogues. Porte les trois `LocalizedStringTable` de titres et d'erreurs. |
| **`UIDialogController`** | contrôleur des dialogues. |
| **`UILoginFlowController`** | contrôleur des modales de connexion (connexion, reconnexion, maintenance…). |
| **`MenuSceneManager`** | gestionnaire de la scène de menu et des racines UI 3D. |
| **cockpit** | scène 3D censée porter les écrans `World*`. Absente de ce build. |

## 5. Pool, cycle de vie et écrans

| Terme | Définition |
|---|---|
| **`UIPrefabTable`** | table `id → prefab + type + pool`. 131 entrées. |
| **`id`** | clé entière d'un écran dans `UIPrefabTable` (`MainMenu=1`, `OptionsMenu=4`, `EditDeckScreen=3`, `ShopMainScreen=19`, `BattlepassMainScreen=40`). |
| **`UIObjectType`** | type attendu du composant racine d'un prefab. |
| **`TakeByType`** | autorise la prise d'un écran par son type plutôt que par son `id`. |
| **`PoolInfo`** | politique de pool : `IsModal`, `DefaultCapacity`, `MaxSize`, `PrewarmAmount`. |
| **`IsModal`** | `1` : le pool modal ne garde qu'une instance ; `0` : l'écran peut coexister avec les autres (`109`). |
| **`ManageLifecycleInEditor`** | force la gestion du cycle de vie aussi dans l'éditeur ; `1` pour `88` (`PurchaseUnitVM`). |
| **`UIPoolManager`** | gestionnaire global des pools. |
| **`UIObjectPool`** | pool d'objets UI non modaux. |
| **`UIObjectModalPool`** | pool modal : un seul objet actif à la fois. |
| **`UIObjectCollectionPool`** | pool de collections d'objets. |
| **`ShowUIObject`** | structure sérialisée qui décrit un affichage : `_prefabKey`, `_model`, `_canvasLayer`, `_parent`. |
| **`ShowUIObject.Show`** | méthode qui prend l'écran dans le pool, l'instancie et injecte le modèle. |
| **`UILifecycleOwner`** | composant racine qui reçoit le modèle (`_serializableModelReceivers`) et gère le cycle de vie. |
| **`UIRoot`** | racine d'un canvas, exposée par `IUIRoot.Root`. |
| **`IMenuDependenciesProvider`** | fournit les canvas et services au pool. |
| **`CanvasType`** | enum de destination : `Popup=0`, `Menu=1`, `Dialog=2`, `Notification=3`, `WorldCenter=4`, `WorldLeft=5`, `WorldRight=6`. |
| **`Show` / `Hide`** | entrée et sortie d'un écran. |
| **`Release`** | rend un écran au pool. |
| **`OnModalReleased`** | callback qui libère la référence modale. |
| **`ClearBehaviour`** | politique de nettoyage à la fermeture d'un écran. |

## 6. Bindy et ViewModels

| Terme | Définition |
|---|---|
| **Bindy** | système de liaison de données du jeu. |
| **ViewModel** | objet qui expose des propriétés observables à l'UI. |
| **modèle** | objet injecté dans un ViewModel (`ShowUIBlurModel`, `ModalConfirmModel`…). |
| **`_bindings`** | liste sérialisée des liaisons d'un composant. |
| **source** | composant et propriété qui produisent la valeur (`ConnectionType=Sender`). |
| **cible** | composant et propriété qui reçoivent la valeur (`ConnectionType=Receiver`). |
| **`Bidirectional`** | liaison dans les deux sens (`ConnectionType=1`). |
| **transformer** | objet optionnel qui convertit la valeur entre source et cible. |
| **`VariableName`** | nom de la propriété liée. |
| **`VariableType`** | type de la propriété liée. |
| **`active`** | propriété booléenne souvent liée à `GameObject.active`. |
| **`interactable`** | propriété d'un `Button`/`Selectable`. |
| **`UpdateModel`** | méthode appelée quand un modèle est injecté. |
| **`ModalConfirmVM`** | ViewModel des modales de confirmation (`Title`, `Body`, `ConfirmButtonText`…). |
| **`PlayScreenVM`** | ViewModel de l'écran de jeu / menu principal. |
| **`GameFeatureUnlockVM`** | ViewModel qui active les modes selon les fonctionnalités débloquées. |
| **`FeatureToggleVM`** | ViewModel des bascules de fonctionnalités (dont la UI 3D). |
| **`GameActivityVM`** | ViewModel de l'activité (matchmaking, partie en cours). |
| **`UnitDeckSlotVM`** | ViewModel d'un emplacement d'unité dans `EditDeckScreen` (`HasUnit`, `SlotSprite`, `SlotName`…). |
| **`EntitlementVM`** | ViewModel d'un objet ou d'une offre déblocable (`IntKey`, `HardCurrencyPrice`, `Price`). |
| **`ProgressionVM`** | base de `BattlepassMainScreenVM` : niveau, progression, aperçu de récompense. |
| **`PagerVM`** | ViewModel générique de pagination (`IsFirstPage`, `IsLastPage`, `HasPages`). |
| **`SeasonRuntime`** | modèle de saison partagé par `SeasonProgressVM`, `ShopLootBoxVM` et `LegendaryLootBoxProgressVM`. |
| **`UINavigationStackVM<T>`** | base des ViewModels de navigation empilée. |
| **`EditDeckScreen`** | écran de composition du deck (id `3`) ; c'est l'écran appelé « loadout » dans le flow. Aucun prefab `LoadoutScreen` n'existe. |
| **`ShopMainScreen`** | écran de boutique (id `19`) ; les offres sont des `EntitlementVM` enfants, pas des bindings de la racine. |
| **`BattlepassMainScreen`** | écran de battlepass (id `40`), racine `BattlepassMainScreenVM : ProgressionVM`. |
| **`BattlepassFinalRewardVM`** | tuile de récompense finale du battlepass (`IsSelected` → `SelectedBorder.active`). |

### 6.1 Dialogues secondaires

| Terme | Définition |
|---|---|
| **dialogue secondaire** | prefab modal ouvert par-dessus un écran : achat, loot box, saison, récompense post-partie. |
| **coquille** | prefab dont la classe racine est vide et dont les textes sont statiques (`43`, `44`, `45`, `145`) ou générés par code (`33`, `105`). |
| **auto-référence** | `ShowUIObjectComponent` d'un prefab qui cible son propre `id` (`71` sur `EquipCosmetic`). |
| **clé de suite** | `IntKey<UIPrefabType>` sérialisée qui désigne le prefab ouvert après une action (`PurchaseProcessingVM._rewardConfirmationKey: 36`). |
| **`HCPurchaseVM`** | ViewModel du sélecteur de packs de monnaie dure (`31`) ; porte `_purchaseVMs`. |
| **`HardCurrencyPurchaseVM`** | ViewModel d'une offre HC (`Price`, `PurchaseCount`, `Bonus`, `StartPurchase()`). |
| **`ShopPurchaseItemVM`** | ViewModel d'achat d'un objet ou d'un lot (`39`, `70`, `88`) : prix, devise, insuffisance, `FinalizePurchase()`. |
| **`UIShopBPPurchaseVM`** | ViewModel d'achat du battlepass complet (`70`) ; `[RequireComponent(typeof(ShopPurchaseItemVM))]`. |
| **`PurchaseProcessingVM`** | ViewModel de l'attente de traitement Steam (`109`) ; seul dialogue non modal. |
| **`PurchaseUnitVM`** | ViewModel d'achat d'une unité (`88`) ; `_unitPreviewVM`, `_scPurchaseVM`, `_hcPurchaseVM`. |
| **`UILootBoxInfoVM`** | ViewModel de la fiche d'information d'un coffre (`33`) ; grille générée par code. |
| **`UIShopOpenLootBoxVM`** | ViewModel d'ouverture de coffres (`35`) ; `SeasonLootBoxCount`, `LootBoxIntKey`. |
| **`UIShopRewardSummaryVM`** | ViewModel du récapitulatif d'ouverture (`37`) ; progression des objets de saison. |
| **`UIShopRewardUnlockVM`** | ViewModel du déblocage d'un cosmétique (`38`) ; boutons équiper/continuer/passer. |
| **`UIBattlepassPurchaseLevelsVM`** | ViewModel d'achat de niveaux de battlepass (`41`). |
| **`BattlePassItemConfirmationVM`** | ViewModel de confirmation des items de pass (`71`). |
| **`BattlepassPostGameVM`** | ViewModel des récompenses de battlepass en post-partie (`74`) ; hérite de `ProgressionVM`. |
| **`PostGameLevelUpNoticeVM`** | ViewModel de l'avis de niveau (`75`) ; le prefab s'appelle pourtant `PostGame_LootBoxEarnedDialog`. |
| **`SimpleDialogVM`** | ViewModel du dialogue simple (`89`) : trois boutons optionnels. |
| **`SpinnerDialogVM`** | ViewModel du spinner (`107`) ; `WaitType` → `LocalizeStringEvent`. |
| **`RewardGrantedDialogVM`** | ViewModel des récompenses accordées (`105`) ; liste `RewardDisplayListVM`. |
| **`DailyRewardDialogVM`** | ViewModel des récompenses quotidiennes (`143`) ; compte à rebours. |
| **`CBTReturningPlayerDialogVM`** | ViewModel du retour de joueur closed beta (`145`) ; classe vide. |
| **`ShopRewardConfirmationVM`** | ViewModel de confirmation de récompense (`36`), ouvert par `109`. |

## 7. Retail, lancement et test

| Terme | Définition |
|---|---|
| **retail** | le vrai build du jeu, par opposition à la reconstruction Unity 6. |
| **reconstruction** | projet Unity 6 du dépôt (`MenuController`, `ScreenCatalog`). Banc d'essai, pas preuve. |
| **FrontEmu** | serveur local qui relaie auth, compte, matchmaking et front. |
| **`-frontoverride`** | option de ligne de commande qui force l'adresse du front. |
| **relais Steam** | `steam_api64.dll` renommé/remplacé pour utiliser le vrai Steam avec l'App ID `480`. |
| **SmartSteamEmu** | ancien émulateur Steam, abandonné : il détournait le registre et l'identité. |
| **`feature-flags`** | flags qui activent des fonctionnalités côté serveur (`--feature-flags 15`). |
| **`Player.log`** | journal Unity côté client (`%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces`). |
| **`front_emu.log`** | journal complet du protocole côté serveur. |
| **preuve** | capture, journal ou dump daté, conservé dans `retail/preuves/` ou `demarrage/preuves/`. |
| **sonde** | script ponctuel qui répond à une question (`_peek_*`, `_find_*`). |
| **archive** | déplacement d'un outil obsolète dans `_archive/AAAA-MM-JJ/`, avec manifeste. |

## 8. Sigles

| Sigle | Signification |
|---|---|
| **UI** | interface utilisateur |
| **VM** | ViewModel |
| **TMP** | TextMeshPro |
| **SDF** | Signed Distance Field |
| **HDRP** | High Definition Render Pipeline |
| **IL2CPP** | Intermediate Language to C++ |
| **VA** | Virtual Address |
| **RVA** | Relative Virtual Address |
| **GUID** | Globally Unique Identifier |
| **SSE** | SmartSteamEmu |
| **FTUE** | First-Time User Experience (tutoriel) |
| **PH** | Placeholder |

Voir [01_pile_retail.md](01_pile_retail.md) pour l'architecture et
[11_etat_et_verifications.md](11_etat_et_verifications.md) pour l'état des
preuves.
