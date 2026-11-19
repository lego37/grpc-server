# 07 — Données, Addressables et localisation

Dernière mise à jour : 30/10/2026.

Statut : **complet pour la structure et l'audit** des 29 collections de
localisation ; **partiel pour le contenu textuel**, limité pour l'instant aux
collections `Menu` (échantillon), `OptionsMenu`, `PlayMain`, `EditDeck`, `Shop`
et `Battlepass`. Les 83 entrées orphelines et les 343 traductions vides sont
documentées mais pas réconciliées avec le jeu. Les sprites hors atlas et les
matériaux non addressables ne sont pas tous résolus ; les atlas de sprites
sont documentés dans [13_atlas_et_sprites.md](13_atlas_et_sprites.md).

## 1. Où vivent les données

Le build retail n'a pas de dossier `Assets/` lisible : tout le contenu est
dans les bundles Addressables. Les chemins `Assets/RGame/...` sont des
**adresses internes** rétablies par AssetRipper, pas des fichiers du build.

| Élément | Emplacement retail | Preuve |
|---|---|---|
| catalogue Addressables | `Battle Aces_Data/StreamingAssets/aa/catalog.json` | 5 458 266 octets |
| réglages Addressables | `.../aa/settings.json` | version `1.21.21` |
| bundles | `.../aa/StandaloneWindows64/*.bundle` | 133 fichiers, 6 411,4 Mo |
| scènes | bundles + `EditorBuildSettings` de l'export | `RGameInit.unity` index 0 |
| prefabs UI | bundles, référencés par `UIPrefabTable` | 131 entrées |
| localisation | bundles + assets `Localization/` de l'export | 29 collections |
| polices | bundles + assets `Font/`, `MonoBehaviour/`, `Texture2D/` | famille Tomorrow |
| sprites UI | bundles + assets `Sprite/`, `Texture2D/` | 5 atlas, 813 sprites |

Les captures et journaux de test sont dans `retail/preuves/` ; les outils
d'extraction sont dans `serveur/analysis/` (voir
[10_outils.md](10_outils.md)).

## 2. Addressables

### 2.1 Réglages

`settings.json` (extrait) :

| Champ | Valeur | Conséquence |
|---|---|---|
| `m_buildTarget` | `StandaloneWindows64` | plateforme PC |
| `m_AddressablesVersion` | `1.21.21` | API Addressables 1.21 |
| `m_DisableCatalogUpdateOnStart` | `true` | pas de mise à jour du catalogue au lancement |
| `m_IsLocalCatalogInBundle` | `true` | catalogue local, pas de téléchargement |
| `m_LogResourceManagerExceptions` | `true` | les erreurs de chargement sont journalisées |
| `m_maxConcurrentWebRequests` | `500` | sans objet en local |

Le catalogue est un JSON sérialisé par Unity ResourceManager : les clés sont
des blobs encodés, pas des adresses lisibles directement. L'extraction
`_catalog_guid_addr.tsv` donne la correspondance exploitable.

### 2.2 Chiffres du catalogue

| Mesure | Valeur |
|---|---:|
| paires GUID → adresse | 18 295 |
| adresses uniques | 18 295 |
| prefabs `.prefab` | 860 |
| assets `.asset` | 8 809 |
| scènes `.unity` visibles comme adresse | 1 (`RGameTemplate.unity`) |

La quasi-totalité des scènes ne sont **pas** adressées par un nom `.unity` :
elles sont chargées par GUID via `AssetReferenceT<GameSceneSO>` ou par
`AssetMemoryManager`. C'est le cas de `RGameManagers` et de `RGameInit`.

### 2.3 Les bundles

| Bundle | Taille | Contenu vérifié |
|---|---:|---|
| `22afcd27e427dc74c718d35a50f695e4.bundle` | 1 524 Mo | `UIPrefabTable`, `UIPoolManager`, `CockpitScene`, contenu de menu |
| `2fa2b6e70fed51f3d26c422052c7443a.bundle` | 1 052,6 Mo | prefabs UI, `GlobalMenuFlowGraph`, 95 555 `MonoBehaviour` |
| `c9b0e638d0cd7f073d0487447ee7cf0f.bundle` | 770,2 Mo | gros lot de contenu |
| `8f42d35b97f8abf5d5e9097c082c5950.bundle` | 355,6 Mo | contenu |
| `b25a03af61a4a29d552befa92eab5d3c.bundle` | 333,8 Mo | contenu |
| `2d34450d92b74b16c4045837c2039a3c.bundle` | 303,3 Mo | contenu |
| `b4db037eef029a3807aada7f12f1ecdc.bundle` | — | scène `RGameMenuScene` (hangar 3D) |

Le nom d'un bundle est un hash : il ne dit rien du contenu. Pour retrouver un
asset, il faut passer par le catalogue, puis par les entrées `container` du
bundle.

`_bundle_containers_scenes_prefabs.json` recense 933 entrées
`bundle → chemin d'asset` pour les scènes et prefabs. C'est la table de
correspondance à utiliser pour cibler un bundle sans le lire en entier.

### 2.4 Ne pas lire tout un bundle

`2fa2…` contient 265 728 objets et 95 555 `MonoBehaviour`. Une lecture
UnityPy de l'ensemble provoque un `access violation` (`exit=-1073741819`).
Il faut :

1. lire le catalogue ou les `container` du bundle ;
2. cibler le `PathID` de l'asset voulu ;
3. charger seulement cet objet et ses dépendances.

Cette règle vaut pour tous les gros bundles.

## 3. Les deux niveaux de GUID

C'est le piège le plus coûteux de l'analyse.

| Niveau | Ce qu'il identifie | Où il est valide |
|---|---|---|
| GUID du fichier exporté (`.meta`) | l'asset dans l'export AssetRipper | références YAML internes à l'export |
| GUID du catalogue | l'asset dans les bundles retail | `catalog.json`, `AssetReference`, Addressables |

Les deux **ne coïncident pas toujours**. Exemples vérifiés :

| Asset | GUID racine export | GUID catalogue |
|---|---|---|
| `UIPrefabTable.asset` | `3d2fc585f86294246b7b08b05e6db874` | `bbb729b9f4910b742ab671d698519b3b` |
| `UIPoolManager.asset` | `c620570585460cd4e876db83892902f1` | `54ae42b25ca697f48a81481a95e8b71a` |
| `GlobalMenuFlowGraph.asset` | `fedc2d8a9fd94324682f43793d298ff9` | `0bdf363e7cbf7a64f88c683bfec0b7d2` |
| `CockpitScene.asset` | `12630cdcb4d0ab74288cf06f7e862d7f` | `6ff72a8ce59a5fb4a8da0518fe2b8e64` |
| scène `RGameManagers` | `8f6f49d972d7a03489ffb29c4e048ebc` | `660134981613e254783513c3e46025bc` |

Conséquences :

- Ne **jamais** utiliser un GUID racine pour chercher dans `catalog.json`.
- Pour retrouver un asset retail, utiliser son **adresse** ou son entrée
  `UIPrefabTable`.
- Les références YAML d'un prefab exporté vers un autre asset exporté
  utilisent les GUID racine : c'est cohérent **à l'intérieur de l'export**.
- Un GUID qui « ne se résout pas » dans le catalogue n'est pas forcément une
  erreur : c'est peut-être un GUID racine.

### 3.1 Cas de `CockpitScene`

`CockpitScene.asset` existe à la racine de l'export 2026
(`Assets/CockpitScene.asset`, 762 octets). Le catalogue référence l'adresse
`Assets/RGame/ScriptableObject/Scene/Configs/CockpitScene.asset`, chemin qui
n'existe pas dans l'export. Le fichier contient :

```yaml
DisplayName: Cockpit
Description: Scene to display 3d content for out of game UI
_sceneType: 1
SceneAddress:
  m_AssetGUID: b0e7222a4cba37e4db5597f48c5ec133
```

Ce GUID de scène n'est **ni dans le catalogue Addressables, ni dans l'export** :
aucune adresse ne permet de le charger. Le cockpit est donc absent du build. Ce n'est pas
bloquant : `MenuSceneManager.GetWorldUIRoot` retombe sur `UIMenuCanvas`
(voir [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md)).

### 3.2 Les 3 GUID de textures non résolus

`_ui_visual_inventory.json` signale 3 textures UI sans `path` / `catalog_address` :

| GUID | Usage observé | Référencé par |
|---|---|---|
| `86f2a700d9e401f4eb97e43f5e04deb8` | `m_TargetTexture` d'une `Camera` (RenderTexture) | `RGameMenuScene.unity`, `BattlepassMainScreen.prefab` |
| `176aff3f8aa67e64ebfb2dcbb9209e11` | `m_TargetTexture` d'un `PlayableDirector`/Cinemachine | `BattlepassMainScreen.prefab`, `CosmeticItemPreview.prefab` |
| `2402c73be7ff26842a7a207e919cc2a4` | `m_Value` d'une expression (`Confetti_VFG`) / minimap | `Confetti_VFG.asset`, `Minimap.prefab` |

**Preuve d'usage** : ces trois identifiants ne sont **pas** des textures
d'asset mais des **cibles de rendu runtime**. `86f2a700…` et `176aff3f…` sont
assignés à `m_TargetTexture` d'une `Camera` / d'un `PlayableDirector` : une
`RenderTexture` est créée à l'exécution puis affectée, elle n'a donc pas de
fichier dans l'export. `2402c73b…` est une valeur d'expression
(`Confetti_VFG`) / minimap, résolue au runtime.

En reconstruction : créer les `RenderTexture` et les assigner par code
([`fonctions/03`](fonctions/03_popups_et_login.md) pour l'ordre d'init).
Le 4e identifiant nul (`0000000000000000f000000000000000`) est une
**référence built-in** (251 références de sprites), pas un asset.

> **Ne pas** chercher ces GUID dans les bundles : ils n'y sont pas stockés
> (seulement des `path_id`), et un scan négatif ne prouverait rien. La
> preuve est ici l'**usage** (`m_TargetTexture`) et l'absence de fichier
> correspondant dans l'export. Voir `LEDGER/02` §K.

## 4. Du `UIPrefabTable` au prefab

```text
UIPrefabTable._elements[i]
  _id            → clé entière utilisée par ShowUIObject._prefabKey._id
  UIPrefabAsset  → AssetReferenceGameObject { m_AssetGUID }
  UIObjectType   → type attendu du UIObject racine
  TakeByType     → autorise Take<T>()
  PoolInfo       → IsModal, DefaultCapacity, MaxSize, PrewarmAmount
        │
        ▼
catalog.json : GUID → internalId (bundle) + adresse
        │
        ▼
bundle : chargement de l'objet par PathID
        │
        ▼
prefab instancié sous le canvas résolu
```

`UIPrefabAsset` stocke un **GUID**, pas une adresse. C'est pour cela que la
table fonctionne même quand le chemin d'export et le chemin catalogue
diffèrent : Addressables résout le GUID dans son catalogue.

Le catalogue complet des 131 entrées est dans
[04_canvas_et_prefabs.md](04_canvas_et_prefabs.md#42-catalogue-complet-131-entrées).

## 5. Localisation

### 5.1 Paquet et structure

Le build utilise Unity Localization. Les assets sont des `MonoBehaviour` avec
deux scripts :

| Script | `m_Script.fileID` | Rôle |
|---|---:|---|
| `SharedTableData` | `-299433217` | clés partagées d'une collection |
| `StringTable` | `-622809992` | traductions d'une locale |

GUID du package : `76ad3cbe9d98d83f7de53e0a92768023`.

Chaque collection a :

- un fichier `X Shared Data.asset` : `m_TableCollectionName`, GUID de
  collection, liste `m_Entries` (`m_Id`, `m_Key`) ;
- un fichier `X_<locale>.asset` par locale : `m_LocaleId`, référence
  `m_SharedData`, liste `m_TableData` (`m_Id`, `m_Localized`).

Exemple réel (`Menu Shared Data.asset`) :

```yaml
m_TableCollectionName: Menu
m_TableCollectionNameGuidString: 2a079b5146be0484b86461d0e32359b2
m_Entries:
- m_Id: 9787334656
  m_Key: ConnectionIssue
- m_Id: 54070796288
  m_Key: ConnectionIssueDesc
- m_Id: 122232430592
  m_Key: Reconnect
```

`Menu_en-US.asset` :

```yaml
m_LocaleId:
  m_Code: en-US
m_SharedData: {fileID: 11400000, guid: 35e616df50d22c34dafa80ce199b3184, type: 2}
m_TableData:
- m_Id: 9787334656
  m_Localized: Connection Issue
- m_Id: 54070796288
  m_Localized: You have been disconnected.
- m_Id: 122232430592
  m_Localized: Reconnect
```

`Menu_fr-FR.asset` :

```yaml
- m_Id: 9787334656
  m_Localized: Problème de connexion
- m_Id: 54070796288
  m_Localized: Connexion au jeu perdue.
- m_Id: 122232430592
  m_Localized: Me reconnecter
```

Deux GUID différents à ne pas confondre :

| Identifiant | Valeur | Rôle |
|---|---|---|
| GUID de collection | `2a079b5146be0484b86461d0e32359b2` | clé logique de la table, référencée par `LocalizeString` |
| GUID du fichier `Shared Data` | `35e616df50d22c34dafa80ce199b3184` | référence Unity vers l'asset |

### 5.2 Les collections

29 collections. Le nom d'une collection est `m_TableCollectionName` dans son
`Shared Data`, pas le nom du dossier. Deux dossiers sont inversés :

| Dossier | Fichier `Shared Data` | Table | Clés |
|---|---|---|---:|
| `DeckSlotsLocalization` | `EditDeck Shared Data.asset` | `EditDeck` | 98 |
| `EditDeckLocalization` | `DeckSlots Shared Data.asset` | `DeckSlots` | 7 |

Noms réels des 29 tables :

```text
Abilities              Battlepass          CosmeticItems
Cosmetics              CustomGame          DeckSlots
EditDeck               FTUE                FriendsList
GameMode               GlobalUI            ImageLocalization
InGame                 League              LoadingHints
Menu                   MenuLaunch          OptionsMenu
PlayMain               PlayerProfile       Quests
RarityTable            Replays             Shop
SteamRichPresence      TraitsLocalization  UncappedTV
Units                  Watermark_DoNotLocalize
```

`ImageLocalization` est vide (0 clé). `RarityTable`, `SteamRichPresence`,
`TraitsLocalization`, `UncappedTV`, `Units` et `Watermark_DoNotLocalize` ne
portent pas le nom de leur dossier.

| Mesure | Valeur |
|---|---:|
| collections | 29 |
| lignes `m_Id` brutes | 1 506 |
| `m_Id` uniques | 1 504 |
| clés uniques (couple **collection + clé**) | 1 503 |
| entrées localisées | 13 973 |
| locales | 16, dont 9 complètes et 7 partielles |
| entrées orphelines | 83 (46 `CosmeticItems`, 37 `Units`, en-US seulement) |
| traductions vides | 343 |

Les écarts 1 506 → 1 504 → 1 503 viennent tous de `UnitLocalization` :
`ExpansionBuilt` y figure **4 fois**, avec seulement **2 `m_Id` distincts**
(chacun dupliqué). Définitions à utiliser telles quelles :

- **entrée** = une ligne `- m_Id:` (1 506) ;
- **ID** = `m_Id` distinct (1 504) ;
- **clé** = couple `(collection, m_Key)` (1 503). Une même chaîne (`Attack`) dans
  deux collections est **deux** clés Unity distinctes : la déduplication
  strictement globale donnerait 1 491, ce qui n'est pas la sémantique des
  tables de localisation.

Locales présentes : `de-DE`, `en-US`, `es-419`, `es-ES`, `fr-FR`, `it-IT`,
`ja-JP`, `ko-KR`, `nl-BE`, `pl-PL`, `pt-BR`, `pt-PT`, `ru-RU`, `sv-SE`,
`zh-CN`, `zh-HK`.

| Locales complètes | Locales partielles ou vides |
|---|---|
| `de`, `en`, `es-419`, `es-ES`, `fr`, `ja`, `ko`, `pt-BR`, `zh-CN` | `it`, `nl`, `pl`, `pt-PT`, `ru`, `sv`, `zh-HK` |

Les locales partielles ne sont pas une erreur d'export : la plupart ont
`m_TableData: []` (`Menu_it-IT.asset`, etc.). `OptionsMenu` n'a qu'une entrée
dans ces locales ; `PlayMain` a 100 entrées en `pl-PL`/`ru-RU` et 94 en
`pt-PT`, mais **toutes les valeurs sont vides** : le repli anglais s'applique
quand même. `CosmeticItems` et `Units` ont en plus des entrées en-US dont
l'`m_Id` n'existe pas dans le `Shared Data` (46 et 37).

### 5.3 Tables utilisées par les menus

| Usage | Table | GUID de collection |
|---|---|---|
| menu principal, connexion | `Menu` | `2a079b5146be0484b86461d0e32359b2` |
| interface globale | `GlobalUI` | `84a17138107aeb3438fad84d922c9c1c` |
| options | `OptionsMenu` | `8c0c36ab81765a74d95c4499a9e51893` |
| écran play | `PlayMain` | `89e2cfd06f0cde546a2f89f1d6805b9e` |
| deck | `EditDeck` | `5444a92bcd14be8449d73651b0d0c062` |
| boutique | `Shop` | `77a0ecebf57127a4397ccdae648ca44b` |
| battlepass | `Battlepass` | `99752922669771848b64bea452f3b88b` |

Trois autres références de `UIPopupController` ne sont **pas** des collections
mais des assets `LocalizedStringTable` : leurs entrées portent des
`LocalizedString` qui pointent vers les collections `Shop` ou `GlobalUI`.

| Asset | GUID d'asset | Champ de `UIPopupController` |
|---|---|---|
| `PopUpTitleTable.asset` | `22c2367473bfa8f4d9cfeacc02d2740d` | `_popupTypeToTilteTable` |
| `PurchaseErrorStringTable.asset` | `88440368dd87c284f914fe6b20237367` | `_purchaseErrorStringTable` |
| `ServerErrorStringTable.asset` | `aea32c21a87e7394eba5e443537e0f72` | `_serverErrorStringTable` |

Les GUID viennent des `.meta` des trois assets, exportés à la racine de
`ExportedProject\Assets` et présents dans `RGameManagers.unity`. Dans
`assets_map.json`, leurs basenames (`PopUpTitleTable.asset`, etc.) sont
rattachés au bundle `22afcd27e427dc74c718d35a50f695e4.bundle`.

Contenu résolu en `en-US` :

| Table | Enum | Table/clé | Valeur |
|---|---|---|---|
| `PopUpTitleTable` | `PopUpType 0` | `Shop/PurchaseErrorTitle` | Purchase Error |
| `PopUpTitleTable` | `PopUpType 1` | `GlobalUI/ServerErrorTitle` | Server Error |
| `PurchaseErrorStringTable` | `ErrorType 1` | `Shop/PurchaseErrorTooMany` | Cannot purchase this many items at once. |
| `PurchaseErrorStringTable` | `ErrorType 2` | `Shop/PurchaseErrorMissingDefinition` | The Item is missing a proper Steam Definition. |
| `PurchaseErrorStringTable` | `ErrorType 3` | `Shop/PurchaseErrorRecipeNotFound` | This item is not properly set up for purchase. |
| `PurchaseErrorStringTable` | `ErrorType 4` | `Shop/PurchaseErrorRequiredItems` | Do not own enough currency to purchase this item. |
| `PurchaseErrorStringTable` | `ErrorType 5` | `Shop/PurchaseErrorFailed` | The purchase of this item has failed. Please try again later. |
| `PurchaseErrorStringTable` | `ErrorType 6` | `Shop/PurchaseErrorFailed` | idem `ErrorType 5` |
| `PurchaseErrorStringTable` | `ErrorType 7` | `Shop/PurchaseErrorFailed` | idem `ErrorType 5` |
| `PurchaseErrorStringTable` | `ErrorType 8` | `Shop/PurchaseErrorUnknown` | An unknown purchasing issue has occured. |
| `ServerErrorStringTable` | `ErrorType 1` | `GlobalUI/ServerErrorTimeOut` | Server Timed Out |
| `ServerErrorStringTable` | `ErrorType 2` | `GlobalUI/ServerErrorGeneralFailure` | General Failure |
| `ServerErrorStringTable` | `ErrorType 3` | `GlobalUI/ServerErrorBackOff` | Too many server requests at this time |

Il n'y a **aucune entrée sérialisée** pour `PopUpType` au-delà de `1` ni pour
`ErrorType` au-delà de `8` (achat) et `3` (serveur). Le comportement de repli
pour une valeur inconnue n'est pas prouvé.

`PopUpTitleTable` ne contient que deux titres : `PopupType.PurchaseError` (`0`)
et `PopupType.ServerError` (`1`). Le contrôleur ne sérialise qu'un seul
dialogue simple (`_simpleDialog` → `89`) et les deux handlers y passent par
`ShowSimpleDialog` : l'usage de `89` par `HandleShowPurchaseErrorDialog` et
`HandleShowServerErrorDialog` est **prouvé** par désassemblage (voir
[services/10_uipopupcontroller_et_dialogues.md](services/10_uipopupcontroller_et_dialogues.md)).

### 5.4 Affichage dans les prefabs

Les textes ne sont pas des `string` en dur. Les prefabs utilisent :

- `LocalizeStringBindTMP` : composant TMP qui porte une `StringReference` et
  des arguments `Arg0`…`Arg3` ;
- `LocalizeStringArgumentBindReceiver` : reçoit `Arg1`…`Arg4` depuis Bindy ;
- `StringReference` : couple table + clé, résolu au runtime.

C'est pour cela qu'une liaison Bindy écrit dans `LocalizeStringBindTMP.Arg1`
et non dans `TMP_Text.text` : la chaîne localisée contient un placeholder, et
l'argument est injecté par le ViewModel.

Exemple : `PlayerProfileIdVM.ProfileID` → `AceID.Arg1`, où `AceID` est un
`LocalizeStringBindTMP`. La table `Menu` ou `PlayerProfile` fournit le format.

### 5.5 Export et audit

Deux outils se complètent :

| Outil | Rôle |
|---|---|
| `loc_export.py` | exporte les tables en JSON ; `--table` sélectionne une ou plusieurs collections |
| `_loc_audit.py` | vérifie les `m_Id`, les clés, les entrées orphelines et les valeurs vides sans exporter |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u loc_export.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --list-tables
python -u loc_export.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --table OptionsMenu --table PlayMain --table EditDeck --table Shop --table Battlepass --out _loc_ui_menus.json
python -u _loc_audit.py --assets 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets' --json _loc_audit.json
```

`_loc_ui_menus.json` fait 321 069 octets et contient 5 tables, 629 clés et les
16 locales présentes dans les fichiers. `loc_export.py` n'invente pas les
locales absentes : une clé n'a que les locales réellement renseignées.
`_loc_audit.json` fait 79 449 octets et donne le détail par table et par
locale (entrées, orphelines, manquantes, vides).

L'export complet, sans `--table`, produit `_loc_all.json` :

| Élément | Valeur |
|---|---|
| tables | 29 |
| clés | 1 503 |
| locales | 16 |
| taille | 1 384 173 octets |

`ImageLocalization` est la seule table sans clé. Les 28 autres totalisent les
1 503 clés ; `_loc_ui_menus.json` n'en couvre que 629 (les cinq tables UI).

Exemples de chaînes réellement extraites :

| Table / clé | `en-US` | `fr-FR` |
|---|---|---|
| `OptionsMenu/Options` | Options | Options |
| `OptionsMenu/General` | General | Général |
| `OptionsMenu/Graphics` | Graphics | Graphismes |
| `OptionsMenu/Sound` | Audio | Audio |
| `OptionsMenu/Hotkeys` | Hotkeys | Raccourcis |
| `PlayMain/Play` | Play | Jouer |
| `EditDeck/Loadout` | Unit Deck | Deck d'unités |
| `Shop/Purchase` | Purchase | Acheter |
| `Battlepass/Battlepass` | Warpath | Sentier de la guerre |

`EditDeck/Loadout` ne dit pas « Loadout » en anglais retail : la clé est un
nom interne, la valeur est « Unit Deck ». `Battlepass/Battlepass` vaut
« Warpath » en anglais et « Sentier de la guerre » en français.

### 5.6 Les 83 entrées orphelines

`_loc_audit.py` signale 83 `m_Id` présents dans la table `en-US` mais absents
du `Shared Data` : 46 dans `CosmeticItems`, 37 dans `Units`. Aucune autre
locale n'en contient. `_loc_orphans.py` produit `_loc_orphans.json`
(19 697 octets) et les classe :

| Table | Orphelines | Doublons d'une valeur courante | Obsolètes |
|---|---:|---:|---:|
| `CosmeticItems` | 46 | 2 (`Corona Elite` → `HQ_007`) | 44 |
| `Units` | 37 | 1 (`Guardian Shield`) | 36 |
| **total** | **83** | **3** | **80** |

Les IDs ne sont **pas des hachages de clé** : Unity Localization les génère
avec `DistributedUIDGenerator` (12 bits de séquence, 10 bits de machine). On
ne peut donc pas retrouver le nom d'origine à partir de l'ID. La seule prise
est la valeur localisée.

Les 80 obsolètes correspondent à du contenu retiré ou renommé :

- `CosmeticItems` : 27 valeurs distinctes, dont les placeholders `HQ_006`,
  `HQ_008`, `HQ_009`, `HQ_010`, `Worker_005/006`, `ResBase_005/006/007`,
  `ArmyColor_015`, les anciennes variantes `Twitch Purple`, `Twitch HQ`,
  `Twitch Reward`, `Corona Elite`, `Senkaishu Elite`, et les libellés
  `Green Hill Zone`, `Warzone`, `Cloudy with a chance of Kraken` ;
- `Units` : 28 valeurs distinctes pour 8 anciennes unités — `Flying
  Destroyer` (3 variantes de description), `Shadow` (5 entrées), `Active
  Shocker`, `Cyclone`, `Ravager`, `C-Burster`, `Guardian Shield` (description
  et lore seuls) et `Cannon`.

Ces lignes ne sont ni des traductions manquantes ni des clés à recréer : elles
n'existent qu'en `en-US`, sans aucune autre locale. Les compter comme des clés
donnerait 1 586 au lieu de 1 503. `loc_export.py` les ignore, ce qui est
correct pour la reconstruction ; pour récupérer un ancien libellé, il faut
partir de sa valeur, pas de son `m_Id`.

## 6. Polices

La famille est **Tomorrow**, en plusieurs graisses :

| Fichier | Graisse |
|---|---|
| `Tomorrow-Bold.ttf` | Bold |
| `Tomorrow-BoldItalic.ttf` | Bold italique |
| `Tomorrow-Medium.ttf` | Medium |
| `Tomorrow-MediumItalic.ttf` | Medium italique |
| `Tomorrow-ExtraLight.ttf` | ExtraLight (présent dans les matériaux) |

Assets TMP dérivés :

- `Assets/MonoBehaviour/Tomorrow-*.asset` (font asset SDF) ;
- `Assets/Texture2D/Tomorrow-* Atlas.png` (atlas) ;
- `Assets/Material/Tomorrow-* SDF Material*.mat` (matériaux, variantes
  `Glow`, `Glow Dark`, `Ability`) ;
- `Assets/Font/Tomorrow-*.ttf`.

GUID vus dans les prefabs / les références :

| Police | GUID |
|---|---|
| `Tomorrow-Bold SDF` | `4b6e9222c6b890347bdc21c7a7783bd4` |
| `Tomorrow-Medium SDF` | `b6ac5d5f333bb2e439b1ff42c9577438` |
| `Tomorrow-MediumItalic SDF` | `a73582bedf2cb4d4585cbdf8bc81b5f5` |
| `Tomorrow-BoldItalic SDF` | `af821d0fceca36b499d9251025f2305c` |

GUID des fichiers `.asset` exportés (à titre de comparaison) :

| Fichier | GUID `.meta` |
|---|---|
| `Tomorrow-Bold SDF.asset` | `33ecb57f84ce1b64a8edf9f1a573f0eb` |
| `Tomorrow-Medium SDF.asset` | `20a94260e435efc42b6c18ff27babf18` |
| `Tomorrow-MediumItalic SDF.asset` | `89b74e404d442f84da5db9242f885951` |
| `Tomorrow-BoldItalic SDF.asset` | `af821d0fceca36b499d9251025f2305c` |

Là encore, seul `BoldItalic` coïncide. Les autres divergent entre la
référence de prefab et le fichier exporté : appliquer la règle du §3.

Les polices ne sont **pas** addressables : elles sont exportées sous
`Assets/MonoBehaviour/`, `Assets/Texture2D/`, `Assets/Material/` et
`Assets/Font/`, pas listées dans `UIPrefabTable`.

## 7. FrontEmu et les données

FrontEmu est un **serveur** (auth, compte, matchmaking, front), pas une source
d'assets. Il permet d'atteindre le menu et de tester la navigation, mais il ne
fournit ni prefab, ni table de localisation, ni catalogue.

| Élément | Rôle | Où |
|---|---|---|
| FrontEmu | relais serveur, protocol gRPC/HTTP | `serveur/frontemu/` |
| `-frontoverride` | force l'adresse du front | ligne de commande du client |
| Steam réel + App ID `480` | authentification | `steam_api64.dll` relais |
| catalogue / bundles | assets | `StreamingAssets/aa` |

Le lancement validé utilise le vrai Steam, l'App ID `480` forcé, le relais
`steam_api64.dll` et `-frontoverride`. SmartSteamEmu n'est plus utilisé.
Voir `retail/README_FR.md` et `demarrage/`.

## 8. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| GUID racine vs GUID catalogue | asset « introuvable » alors qu'il existe | utiliser l'adresse ou la table, pas le GUID racine |
| `UIPoolManager.asset` 2022 | fichier de 404 octets, champs absents | lire l'export 2026 ou le bundle |
| `Show UI Object*.asset` 2022 | stubs de 404 octets | utiliser les assets 2026 |
| lire tout `2fa2…` | `access violation` | cibler par `container` / `PathID` |
| nom de bundle | hash sans signification | passer par le catalogue |
| scène cockpit | GUID absent partout | repli `World* → UIMenuCanvas` |
| locale vide | `m_TableData: []` | repli anglais, ce n'est pas un bug |
| dossier `EditDeckLocalization` | il contient `DeckSlots Shared Data.asset` | lire `m_TableCollectionName`, pas le dossier |
| compter les `m_Id` bruts | 1 506 au lieu de 1 504 | `Units` a deux IDs dupliqués |
| croire qu'une locale partielle est traduite | `PlayMain` `pl`/`ru`/`pt-PT` : entrées présentes mais vides | vérifier `m_Localized`, pas le nombre d'entrées |
| entrée orpheline | 83 IDs en-US absents du `Shared Data` | `loc_export.py` les ignore ; 80 obsolètes, 3 doublons ; ne pas les compter comme clés |
| `m_Id` orphelin | ID généré par `DistributedUIDGenerator`, pas un hash | ne pas tenter d'inverser l'ID ; partir de la valeur |
| adresse `.unity` | une seule scène adressée par nom | charger par GUID / `GameSceneSO` |
| `m_TableCollectionNameGuidString` vs `m_SharedData` | deux GUID pour la même table | le premier est la clé logique, le second la référence Unity |
| GUID de `UIPopupController` | ce ne sont pas des GUID de collection | assets `LocalizedStringTable` (`PopUpTitleTable`, etc.) à la racine de l'export |

## 9. Ce qu'il faut retenir pour reconstruire

- Le catalogue retail est la source de vérité des assets ; les GUID racine
  ne servent qu'à l'intérieur de l'export.
- Un écran = une entrée `UIPrefabTable` + un prefab Addressables + des
  composants Bindy.
- Les textes passent par Unity Localization (`StringReference`) et des
  arguments numérotés ; prévoir un repli anglais. Les 5 collections utiles aux
  menus sont déjà dans `_loc_ui_menus.json` (629 clés) ; les 24 autres sont
  auditées mais pas encore exportées en texte.
- Les polices sont la famille Tomorrow ; les matériaux TMP ont des variantes
  `Glow`.
- Les images UI viennent de 5 atlas (18 pages, 813 sprites) ; le découpage
  est porté par les objets `Sprite`, pas par le PNG de page.
- Pour tester un menu, FrontEmu suffit ; pour comprendre un asset, il faut
  le catalogue et les bundles.

Voir [08_recette_menu.md](08_recette_menu.md) pour la reconstruction pas à
pas, [09_echecs_et_pieges.md](09_echecs_et_pieges.md) pour les échecs
d'analyse et [13_atlas_et_sprites.md](13_atlas_et_sprites.md) pour les
atlas.
