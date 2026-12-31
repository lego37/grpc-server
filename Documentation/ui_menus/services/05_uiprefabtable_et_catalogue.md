# 05 — `UIPrefabTable` et catalogue

**Rôle** : le pont entre un identifiant logique (`IntKey<UIPrefabType>`) et un prefab Addressables. C'est la table qui rend les flow graphs, les `ShowUIObject` et les pools indépendants des chemins de fichiers.

**Ce que cette fiche n'est pas** : la liste commentée des 131 prefabs (voir [`../04_canvas_et_prefabs.md`](../04_canvas_et_prefabs.md#42-catalogue-complet-131-entrées)). Ici, on documente la **structure**, la **résolution** et la **validation** du catalogue.

---

## 1. Identité

| Élément | Valeur | Preuve |
|---|---|---|
| Classe | `Uncapped.UIPrefabTable : IntTable<UIPrefabType, UIPrefabTable>` | `RGame/Uncapped/UIPrefabTable.cs` |
| Élément | `Uncapped.UIPrefabType : IntegerElement<UIPrefabType, UIPrefabTable>` | `RGame/Uncapped/UIPrefabType.cs` |
| Menu de création | `Scriptable Objects/Tables/UIPrefabTable` | attribut `CreateAssetMenu` |
| Asset (export) | `Assets/UIPrefabTable.asset` | export 2026 |
| GUID d'export | `3d2fc585f86294246b7b08b05e6db874` | `.meta` |
| Entrées | 131 | `_uiprefab_table_retail_named.json` |
| Id max | 157 (ids creux, non contigus) | idem |

**Attention aux GUID** : `3d2fc585…` est le GUID du **fichier** dans l'export AssetRipper. Le catalogue Addressables utilise des GUID différents pour les prefabs (voir §3). Ne jamais comparer les deux.

---

## 2. `UIPrefabType`

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `0x18` | `UIPrefabAsset` | `AssetReferenceGameObject` | le prefab |
| `0x20` | `UIObjectType` | `SerializableType` | type racine (`UIObject`) attendu |
| `0x28` | `TakeByType` | `bool` | autorise `Take<T>()` par type |
| `0x29` | `ManageLifecycleInEditor` | `bool` | gère le cycle de vie dans l'éditeur |
| `0x2C` | `PoolInfo` | `PoolInformation` | réglage du pool |
| `0x3C` | `DebugOnly` | `bool` | réservé aux cheats `UC_CHEATS` |
| hérité | `_id` | `uint` | clé (`IntegerElement`) |

`PoolInformation` :

```csharp
internal struct PoolInformation
{
    public bool IsModal;        // +0x00
    public int  DefaultCapacity;// +0x04
    public int  MaxSize;        // +0x08
    public int  PrewarmAmount;  // +0x0C
}
```

Défauts : `IsModal = true`, `DefaultCapacity = 1`, `MaxSize = 1`, `PrewarmAmount = 0`.

### 2.1 Distribution observée (131 entrées)

| Champ | Répartition |
|---|---|
| `IsModal` | **82 modal**, **49 non modal** |
| `DebugOnly` | **1** (`id 69`, `UIDebugContent`) ; 130 non |
| `PrewarmAmount` | **0 partout** |
| `DefaultCapacity` | 104 à `1` ; puis `20` ×3, `6` ×3, `10` ×3, `36` ×3, `8` ×2, `12` ×2, `5` ×2, etc. |
| `MaxSize` | 102 à `1` ; `10` ×12, `6` ×3, `36` ×3, `50` ×2, `20` ×2, etc. |
| `TakeByType` | majoritairement `1` ; `ModalConfirmVM` (id `121`) à `0` |

Les 49 non-modaux sont des **items de liste** (unités, cosmétiques, quêtes, amis, lobby, récompenses) : ils sont pris et rendus plusieurs fois. Les 82 modaux sont des écrans, dialogues et panneaux uniques.

`PrewarmAmount = 0` partout est cohérent avec `DebugLoadAllUI` : tous les prefabs sont chargés en **assets** au boot, mais aucune instance n'est pré-instanciée.

### 2.3 Types uniques et `Take<T>()`

Les 131 entrées portent **93 types uniques**. Les 13 types partagés sont
`UIMenuTutorialText` (×15), `QuestItemVM` (×6), `SelectCosmeticItemVM` (×5),
`ModalConfirmVM`, `CosmeticItemVM`, `UnitVM`, `CurrencyPreviewVM`,
`LobbyMemberVM` (×3), `SelectArmyColorPreviewUnitVM`, `RewardItemVM`,
`ProgressionRewardItemVM`, `UIIntelligenceBar`, `UnitAttackModifierVM` (×2).

Quand `TakeByType = 1`, `UIObjectType` sert de clé à `Take<T>()` : le pool
résout l'`id` par le type, sans `IntKey` sérialisé. Détail et conséquences :
[06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md) § 1.5.

### 2.2 Capacités des listes

Les plus grandes :

| id | Type | `DefaultCapacity` | `MaxSize` |
|---:|---|---:|---:|
| `11` | `UnitCounterItemVM` | 40 | 100 |
| `8` | `SelectDeckUnitItemVM` | 20 | 50 |
| `55` | `CollectionUnitItemVM` | 20 | 50 |
| `30`, `86` | `SelectCosmeticItemVM` | 36 | 36 |
| `18` | `FriendVM` | 8 | 32 |
| `17` | `MatchmakingStatusPanelVM` | 10 | 10 |

Ces valeurs sont des **capacités de pool**, pas des tailles de liste : `MaxSize` borne le nombre d'instances conservées, au-delà le pool refuse l'objet rendu.

---

## 3. Le champ `UIPrefabAsset` et la résolution

```text
UIPrefabType.UIPrefabAsset : AssetReferenceGameObject
   ├─ AssetGUID   : GUID **catalogue** (Addressables)
   └─ SubObjectName / address
```

Le catalogue `_uiprefab_table.json` donne, par id :

```json
{
  "1": {
    "guid": "134fd6c0ef2546649aab677c394d3c88",
    "type": "Uncapped.UI.PlayScreenVM",
    "addr": "Assets/RGame/Content/UI/Prefabs/Menu/MainMenu.prefab"
  }
}
```

- `guid` = GUID **catalogue** du prefab (résolu par Addressables) ;
- `addr` = **adresse interne** rétablie par AssetRipper, pas un chemin fichier du build ;
- `type` = classe racine (`PlayScreenVM` pour `MainMenu`), à ne pas confondre avec `UIObjectType` sérialisé.

Le pool conserve l'`AssetReferenceGameObject` chargé (`UIObjectPool._assetReference`) et instancie le prefab. Voir [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md).

### 3.1 Retrouver un prefab sur disque

Les prefabs de l'export 2026 sont **aplatis** à la racine de `ExportedProject\Assets`. La bonne méthode :

```python
from pathlib import Path
basename = Path(addr).name                          # MainMenu.prefab
matches = list(assets_root.rglob(basename))         # un seul résultat en général
```

Ne pas reconstruire `Assets/RGame/...` comme chemin : il n'existe pas.

---

## 4. `UIPrefabTable` — méthodes

```csharp
public class UIPrefabTable : IntTable<UIPrefabType, UIPrefabTable>
{
    public static List<Task> DebugLoadAllUI();                    // 131 chargements
    private static Task LoadUIPrefabAssetAsync(AssetReferenceGameObject prefabAsset);
}
```

- `DebugLoadAllUI` charge **tous** les prefabs en tant qu'assets (pas d'instance) et retourne la liste de `Task`. Appelé par `RGameInit.Start`.
- Le nom « Debug » vient du chemin de diagnostic d'origine, mais l'appel est bien présent dans le build retail : c'est un **préchauffage réel**.
- `LoadUIPrefabAssetAsync` est une `async` state machine (`<LoadUIPrefabAssetAsync>d__1`) : elle charge un prefab à la fois et ne l'instancie pas.

---

## 5. Recette de reconstruction

### 5.1 Catalogue typé

```csharp
public enum UiId : uint
{
    Invalid          = 0,
    MainMenu         = 1,
    UiInGameContent  = 2,
    EditDeckScreen   = 3,
    OptionsMenu      = 4,
    // ... 131 entrées
    ModalConfirm     = 121,
    DebugContent     = 69,
}

[Serializable]
public sealed class UiCatalogEntry
{
    public UiId Id;
    public AssetReferenceGameObject Prefab;
    public bool IsModal = true;
    public int DefaultCapacity = 1;
    public int MaxSize = 1;
    public int Prewarm;
    public bool DebugOnly;
}

[CreateAssetMenu(menuName = "Tables/UiCatalog")]
public sealed class UiCatalog : ScriptableObject
{
    [SerializeField] private UiCatalogEntry[] elements;
    Dictionary<uint, UiCatalogEntry> _map;

    public bool TryGet(UiId id, out UiCatalogEntry entry)
    {
        _map ??= elements.ToDictionary(e => (uint)e.Id);
        return _map.TryGetValue((uint)id, out entry);
    }

    public IReadOnlyList<UiCatalogEntry> All => elements;
}
```

### 5.2 Validation

Un script de validation doit vérifier :

1. **unicité** des `Id` ;
2. `Id != 0` sauf `Invalid` ;
3. `Prefab` non nul et assigné ;
4. cohérence `IsModal` : un écran plein ne doit pas être modal, un item de liste ne doit jamais être modal ;
5. `DefaultCapacity <= MaxSize` ;
6. `DebugOnly` uniquement pour des prefabs de debug ;
7. **toutes** les clés référencées par les `ShowUIObject` des prefabs et par le flow graph existent dans le catalogue.

### 5.3 Import depuis l'export

Un convertisseur peut lire `_uiprefab_table_retail_named.json` et produire les 131 `UiCatalogEntry`, puis laisser Unity résoudre les `AssetReferenceGameObject` par GUID catalogue. Ne pas tenter d'écrire `addr` dans `AssetReference` : Addressables ne résout pas les chemins AssetRipper.

---

## 6. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| `TakeByKey` renvoie `null` | id absent du catalogue | valider les références |
| prefab chargé mais mauvais script | `UIObjectType` / `type` incohérent | corriger la classe racine |
| erreur « UIPoolConfig does not exist for type » | `Take<T>()` par type non configuré | remplir `_uiPrefabTypeCache` |
| pool qui grossit sans fin | `MaxSize` trop grand ou `Release` manquant | vérifier `PoolInfo` et le release |
| un item de liste est unique | `IsModal = true` par erreur | mettre `IsModal = false` |
| `DebugContent` visible en production | `DebugOnly` ignoré | filtrer sur `UC_CHEATS` |

---

## 7. Vérification

1. `UIPrefabTable.Elements.Length == 131`.
2. Les ids sont uniques et couvrent ceux utilisés par `GlobalMenuFlowGraph` et par les `ShowUIObject` des prefabs.
3. `DebugLoadAllUI()` retourne 131 `Task`.
4. Les 49 entrées non modales sont toutes des items de liste.
5. `PrewarmAmount == 0` pour les 131 (reproduit le comportement retail).

---

## Liens

- Canvas et catalogue commenté : [`../04_canvas_et_prefabs.md`](../04_canvas_et_prefabs.md)
- Bootstrap et préchargement : [01_bootstrap_et_ordre_de_chargement.md](01_bootstrap_et_ordre_de_chargement.md)
- Mémoire Addressables : [03_addressables_et_memoire.md](03_addressables_et_memoire.md)
- Pools : [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md)
- `ShowUIObject` : [07_uilifecycleowner_et_viewmodels.md](07_uilifecycleowner_et_viewmodels.md), [09_flow_graph_service.md](09_flow_graph_service.md)
