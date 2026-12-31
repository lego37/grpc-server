# 04 — Packages utilisés (détail et emplacements)

Chaque entrée donne : classes posées, nombre d'instances, **où** (bundle
Addressables = GUID + `AssetBundle.name` interne + assets du `m_Container`),
et quelques noms de `GameObject`.

Les bundles sont désignés par leur nom de fichier (`<guid>.bundle`) ; le
`m_Container` donne les chemins d'assets réels.

---

## 1. `MagicaClothV2` — vêtement (simulation de tissu) des unités

**5 classes, 21 instances.** Aucune référence C# : tout est porté par les
prefabs d'unités.

| Classe | Instances | `GameObject` (exemples) |
|---|---:|---|
| `MagicaCloth` | 5 | `Magica Cloth` |
| `MagicaCapsuleCollider` | 5 | `Magica Capsule Collider (crystal_R)`, `(mCrystal_M)`, `(crystal_L)` |
| `MagicaSettings` | 5 | `Magica Settings` |
| `MagicaSphereCollider` | 3 | `Magica Sphere Collider (Root_M)` |
| `MagicaWindZone` | 3 | `Magica Wind Zone` |

**Emplacements** :

| Bundle | `AssetBundle.name` | Prefab d'unité |
|---|---|---|
| `7109ff765ba1e87e7028140b1bca99c6.bundle` | `d3048c00c54852b168f9d5b9aec6e08e.bundle` | `Assets/RGame/Content/Units/Combat Units/Kraken/Kraken_Prefab.prefab` (+ `Kraken_Model.prefab`) |
| `778345ca1f1c553d31efe497853950ef.bundle` | `bdd045e80f25807cb9c7fc67a63c79c2.bundle` | `Assets/RGame/Content/Units/Combat Units/RecallShocker/RecallShocker_Prefab.prefab` (+ `_Model`, `_Ragdoll`, `_Cracks`) |

⇒ **Kraken** et **RecallShocker** sont les deux unités habillées de tissu
simulé. Le reste des 21 instances appartient à ces deux bundles (les deux
bundles contiennent l'ensemble des assets Kraken / RecallShocker).

## 2. `Flexalon` — mise en page UI par contraintes

**3 classes, 1 253 instances**, aucune référence C#.

| Classe | Instances | `GameObject` (exemples) |
|---|---:|---|
| `FlexalonResult` | 638 | `UnitAttacksText` |
| `FlexalonObject` | 614 | `UnitAttacksText`, `UnitTraitText` |
| `Flexalon` (nœud racine) | 1 | `Flexalon` |

**Emplacement** : `2fa2b6e70fed51f3d26c422052c7443a.bundle`
(`AssetBundle.name = 5b77b42499bc91a20f14036ad5eee12a.bundle`, **1 720
assets**) — c'est le bundle d'UI qui contient aussi `Vuplex.WebViewDemos`,
`UI.Compass` et `UnityUIExtensions` (voir ci-dessous). Le nœud racine
`Flexalon` est dans `8e675ab2882c5c16dacec2b050003038.bundle`
(`cdc943fcab2a5cc156afa2faed61ff6a.bundle`, 1 asset).

⇒ Flexalon pilote l'alignement des libellés (`UnitAttacksText`,
`UnitTraitText`, …) via `FlexalonObject` (paramètres) + `FlexalonResult`
(résultat calculé, écrit par le moteur Flexalon).

## 3. `VolumetricWarFogRuntime` — brouillard de guerre volumétrique

**2 classes, 12 instances** + références C# (`Map.cs`, `FogOfWarManager.cs`).

| Classe | Instances | `GameObject` |
|---|---:|---|
| `VolumetricFogOfWarParameters` | 7 | — |
| `VolumetricFogOfWar` | 5 | `Volumetric Fog of War`, `FogOfWar_1v1`, `FogOfWar_2v2` |

**Emplacements** (scènes de carte) :

| Bundle | `m_Container` |
|---|---|
| `02a7d92d9ef21491e144008933963c5c.bundle` | `RGame1v1` |
| `2d34450d92b74b16c4045837c2039a3c.bundle` | `RGamePlane`, `RGamePlaneLarge`, `RGameTemplate` |
| `b25a03af61a4a29d552befa92eab5d3c.bundle` | (scène de carte, 1 asset) |

⇒ Déjà documenté par LOT-09 (`fog_of_war/`) ; ici seule la **preuve d'usage**
est ajoutée.

## 4. `Tayx.Graphy` — HUD de performance (développement)

**16 classes, 16 instances** (une par module), assemblé par le prefab
`Graphy.prefab`.

**Emplacement** : `03ea80691548bd9ae4025f0c566acb1b.bundle`
(`AssetBundle.name = 0c3a645839ac49a998ef5097f0e6f3df.bundle`, 118 assets,
contient `Graphy.prefab`). Modules : `G_FpsManager`, `G_RamManager`,
`G_AudioManager`, `G_AdvancedData`, `G_MarkerManager`, `GraphyManager`,
`GraphyDebugger`…

⇒ Outil de **développement** livré et instanciable ; `GraphyManager` bascule
les modules à chaud (touche de debug).

## 5. `SimpleFileBrowser.Runtime` — sélecteur de fichiers

**10 classes, 10 instances** (`FileBrowser`, `FileBrowserItem`, …) **+ 2
`NonDrawingGraphic`** du package, dans la **data principale**
(`resources.assets`), donc dans le dossier `Assets/Resources`.

`GameObject` : `SimpleFileBrowserCanvas`, `SimpleFileBrowserWindow`,
`SimpleFileBrowserItem`, `SimpleFileBrowserQuickLink`, `RenamedItem`,
`DeleteConfirmationPanel`, `ContextMenu`, `WindowDragGizmo`, `Files`.

⇒ Outil (export/import de fichier, ex. replays/config) chargé depuis
`Resources` ; **aucune** référence C# dans les assemblies de jeu (le canvas est
instancié par l'API `FileBrowser.ShowLoadDialog`, appelée depuis un contexte qui
n'apparaît pas dans les stubs — voir [`08`](08_pieges_et_limites.md) §4).

## 6. `CommandTerminal` — console de commandes

**1 classe posée** (`Terminal`, sur le `GameObject` **`RGame`**) + références
C# (`CommandArg` dans `BattlerCommand.cs`, `ClientDeckSelector.cs` ; `Terminal`
dans `RGameSingleton.cs`, `TerminalEventHandler.cs`).

**Emplacement** : `8e675ab2882c5c16dacec2b050003038.bundle`
(`cdc943fcab2a5cc156afa2faed61ff6a.bundle`, 1 asset) — c'est le bundle du
`GameObject` racine `RGame`, qui porte aussi `Flexalon` et `UnityUIExtensions`.

⇒ Les commandes du jeu (`BattlerCommand`, …) héritent de `CommandArg` ; la
console est sur l'objet racine.

## 7. `UI.Compass` — boussole et indicateurs directionnels

**4 classes, 14 instances** + références C# (`UICompass` dans
`UIInGameContent.cs`, `UIDirectionalIndicator` dans
`ObjectiveUIController.cs`).

| Classe | Instances | `GameObject` |
|---|---:|---|
| `UICompassScreenEdge` | 9 | `Bottom`, `Left`, `Top`, … |
| `UICompass` | 2 | `Compass` |
| `UIDirectionalIndicator` | 2 | `DirectionalIndicator` |
| `UICompassColorData` | 1 | (asset de données) |

**Emplacements** : `2fa2b6e7…` (UI), `dcdf94ddb3d497da5d019d2532d55e07.bundle`
(`3d97e66905a33667a2a217614d4a875b.bundle`, 16 assets),
`22afcd27e427dc74c718d35a50f695e4.bundle` (7 917 assets).

## 8. `UnityUIExtensions`

**2 classes, 125 instances**, aucun C#.

| Classe | Instances | `GameObject` |
|---|---:|---|
| `NonDrawingGraphic` | 123 | `RaycastBlocker`, `BannerButton`, … |
| `UILineRenderer` | 2 | `UI LineRenderer` |

Emplacements : `2fa2b6e7…` (121 `NonDrawingGraphic` + 2 `UILineRenderer`),
`8e675ab2…` (1), `DATA` (1).

> Les **2 autres** `NonDrawingGraphic` (soit 125 au total sur l'ensemble des
> `NonDrawingGraphic` posés) appartiennent à
> `SimpleFileBrowser.Runtime`, pas à `UnityUIExtensions` : la clé
> `assembly|classe` les distingue. Voir [`fonctions/02`](fonctions/02_attribution_assembly.md).

⇒ `NonDrawingGraphic` sert de **bloqueur de raycast** transparent (123 usages),
`UILineRenderer` trace des lignes (2 usages).

## 9. `ALINE` — tracé de lignes de debug (code)

**0 composant**, mais `Drawing.CommandBuilder` est un **champ** de
`Uncapped.AIManager.Builder` et `Uncapped.DebugDrawingJob.Builder`
(`RGame.dll`), et `DebugDrawingJob.Execute()` est un vrai `IJob` du build
(`IJobExtensions+JobStruct<DebugDrawingJob>.ExecuteJobFunction` compilé).

⇒ ALINE est utilisé pour le **tracé de debug** (AI, navigation) construit dans
un job ; les 715 méthodes d'`ALINE.dll` sont dans le build.

## 10. `MEC` (Movement Effect Corporation) — coroutines

**0 composant** ; `CoroutineHandle` (type `MEC`) est référencé dans **49
fichiers** de jeu (`RGameInit.cs`, `RGameSingleton.cs`, `AudioManager.cs`,
`MenuSceneManager.cs`, `MinimapManager.cs`, `ManagedLifecyclePoolManager`3.cs`,
…).

⇒ MEC fournit l'ordonnanceur de coroutines (`Timing.RunCoroutine*`) ; usage
**massif**. Déjà cité par LOT-21
(`integrations/services/12_doozy_runtime.md`, `Timing.RunCoroutineLate`).

## 11. `Tommy` — parseur TOML

**0 composant** ; `TomlTable`, `TomlNode`, `TomlArray`, `TomlString` sont
référencés dans `RGame.ConfigLoader` (`RGameConfigTomlLoaderBase.cs`) et
`RGame.VariableRegister` (`VarSerializationExtensions.cs`).

⇒ Tommy sérialise la **configuration TOML** et les **variables**
(`frontconfig-client.toml`, `gameconfig-client.toml`, …).

## 12. `Facepunch.Steamworks.Win64` — client Steam

**0 composant** ; `SteamId`, `InventoryDef`, `InventoryItem`,
`InventoryDefId`, `InventoryItemId`, `InventoryRecipe`, `AuthTicket`,
`AppId`, `Friend`/`SteamFriends`, `ConnectionStatus` sont référencés par
`RGame` (`SteamInventory.cs`, `FrontServerIntegration.cs`,
`GameServerIntegration.cs`, `SteamRichPresence.cs`, …).

⇒ Déjà documenté par LOT `steam/` et `reseau_et_steam/`.
