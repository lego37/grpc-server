# 02 — Tables de données

**Rôle** : comprendre comment le retail stocke ses données statiques (unités, couleurs, boutons, saisons, quêtes, prefabs UI…) et comment on retrouve un élément par son `id`. C'est le socle de tous les ViewModels : un écran ne lit pas un asset directement, il passe par une table.

**Ce que cette fiche n'est pas** : l'inventaire des collections de localisation (voir [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md)) ni le catalogue des prefabs (voir [05](05_uiprefabtable_et_catalogue.md)).

---

## 1. Les trois étages

```text
RGameRequiredTables          (ScriptableObject, 50 AssetReferenceT)
        │  LoadAllPreMenuTable / LoadAll / LoadInBackground
        ▼
StaticTables                 (registre statique Dictionary<Type, IIntTable>)
AsyncAssetTables             (chargement de fond, compteur, quit)
        │  GetTable<T>() / GetElement<T>(IntKey<T>)
        ▼
IntTable<TElement, TTable>   (table d'éléments)
        │  GetElementByID(uint)
        ▼
IntegerElement<TElement, TTable>   (_id, Key)
```

---

## 2. `RGameRequiredTables`

`ScriptableObject` avec 50 `AssetReferenceT<>`. Les offsets sont ceux du dump IL : ils permettent de retrouver un champ dans un asset sérialisé même si le nom affiché change.

### 2.1 Tables pré-menu (12)

| Offset | Champ | Type de table |
|---:|---|---|
| `0x158` | `PlayerInputActionTable` | `PlayerInputActionTable` |
| `0x160` | `InputActionPanelMappingTable` | `InputActionPanelMappingTable` |
| `0x168` | `OptionSettingTable` | `OptionSettingTable` |
| `0x58` | `CursorTable` | `CursorTable` |
| `0xF0` | `UIButtonAudioTable` | `UIButtonAudioTable` |
| `0xF8` | `UIContainerAudioTable` | `UIContainerAudioTable` |
| `0x100` | `UIDragAndDropAudioTable` | `UIDragAndDropAudioTable` |
| `0x108` | `UIAnimatorAudioTable` | `UIAnimatorAudioTable` |
| `0x110` | `PlaySoundNodeAudioTable` | `PlaySoundNodeAudioTable` |
| `0xE8` | `UIPrefabTable` | `UIPrefabTable` |
| `0x170` | `MenuUIStateTable` | `MenuUIStateTable` |
| `0x188` | `IngameMusicTrackTable` | `IngameMusicTrackTable` |

### 2.2 Tables complètes (37)

| Offset | Champ | Type de table |
|---:|---|---|
| `0x20` | `UnitTable` | `UnitTable` |
| `0x28` | `ModifierTable` | `ModifierTable` |
| `0x30` | `EntityTable` | `EntityLabelTable` |
| `0x38` | `EntitySpriteTable` | `EntitySpriteTable` |
| `0x40` | `MaterialPropertyTweenTable` | `MaterialPropertyTweenTable` |
| `0x48` | `AnimatorParameterTable` | `AnimatorParameterTable` |
| `0x50` | `AttackModifierTable` | `AttackModifierTable` |
| `0x60` | `MaterialPropertyNameTable` | `MaterialPropertyNameTable` |
| `0x68` | `ButtonTable` | `ButtonTable` |
| `0x118` | `ColorTable` | `ColorTable` |
| `0x70` | `StatusEffectTable` | `StatusEffectTable` |
| `0x80` | `ActiveAbilityGroupTable` | `ActiveAbilityGroupTable` |
| `0x88` | `EventRequirementTable` | `EventRequirementTable` |
| `0x90` | `AbilityTable` | `AbilityTable` |
| `0x78` | `AbilityPresentationTable` | `AbilityPresentationTable` |
| `0x98` | `UnitPreviewTable` | `UnitPreviewTable` |
| `0xA0` | `EventRequirementDataTable` | `EventRequirementDataTable` |
| `0xA8` | `UnitDetailsTable` | `UnitDetailsFieldConfigTable` |
| `0xB0` | `PriorityTargetTable` | `TargetPriorityFilterTable` |
| `0xB8` | `PresentationLabelTable` | `PresentationLabelTable` |
| `0xC0` | `EventCollectionTable` | `EventCollectionTable` |
| `0xC8` | `CosmeticItemTable` | `CosmeticItemTable` |
| `0xD0` | `CosmeticSlotLabelTable` | `CosmeticSlotLabelTable` |
| `0xD8` | `CosmeticSlotTable` | `CosmeticSlotTable` |
| `0xE0` | `TransformLabelTable` | `TransformLabelTable` |
| `0x120` | `AlertEventTable` | `AlertEventTable` |
| `0x128` | `AlertEventRequirementTable` | `AlertEventRequirementTable` |
| `0x130` | `PingTable` | `PingTable` |
| `0x138` | `SeasonTable` | `SeasonTable` |
| `0x140` | `QuestTable` | `QuestTable` |
| `0x148` | `KeyboardTranslationTable` | `KeyboardTranslationTable` |
| `0x150` | `RepeatableAbilityTimeTable` | `AbilityRepeatTimeTable` |
| `0x178` | `DirectionalSectorPriorityFilterTable` | `DirectionalSectorPriorityFilterTable` |
| `0x180` | `AIProfileTable` | `AIProfileTable` |
| `0x190` | `EntityConfigPredicateTable` | `EntityConfigPredicateTable` |
| `0x198` | `SoundEventLimiterTable` | `SoundEventLimiterTable` |
| `0x1A0` | `SurveyTable` | `SurveyTable` |

### 2.3 Table de fond (1)

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `LargeGroupAudioTable` | `LargeGroupAudioTable` |

### 2.4 Méthodes

```csharp
List<Task> LoadAll();               // 37 tables
List<Task> LoadAllPreMenuTable();   // 12 tables
void       LoadInBackground();      // LargeGroupAudioTable uniquement
```

Chaque `LoadAll*` retourne une **liste de `Task`** ; c'est l'appelant (`RGameInit.Start`) qui fait `Task.WhenAll`. Une reconstruction doit conserver ce contrat : le service ne bloque pas lui-même.

---

## 3. `StaticTables`

```csharp
public static class StaticTables
{
    private static Dictionary<Type, IIntTable> Tables;
    private static Dictionary<Type, Type> ElementTableRuntimeTypeCache;

    static bool Contains<TElement>(IntKey<TElement> key, Type tableType);
    static bool Exists<TElement>(this IntKey<TElement> key);
    static TElement GetElement<TElement>(this IntKey<TElement> key);
    static TElement GetElementByID<TElement>(uint id);
    static TElement GetElementByID<TElement>(uint id, Type tableType);
    static Type GetElementTableType(Type elementType);
    static TTable GetTable<TTable>() where TTable : IIntTable;
    static IIntTable GetTable(Type tableType);
    static Task LoadTableAsync<TTable>(AssetReference assetRef);
}
```

### 3.1 Sémantique

| Appel | Ce qu'il fait | Ce qu'il ne fait pas |
|---|---|---|
| `LoadTableAsync<TTable>(assetRef)` | charge l'asset, l'enregistre dans `Tables` sous `typeof(TTable)` | ne vérifie pas que le type de l'asset correspond |
| `GetTable<TTable>()` | retourne l'instance enregistrée | ne charge pas |
| `GetElement<TElement>(IntKey)` | résout la table via `GetElementTableType` puis `GetElementByID` | ne lève pas d'exception documentée si absente |
| `GetElementByID(uint, Type)` | cherche dans une table donnée | pas de repli |
| `Exists(IntKey)` | teste l'existence | pas de chargement |

`ElementTableRuntimeTypeCache` évite de réfléchir à chaque appel : le type d'élément (`Unit`, `Color`…) est mis en cache vers son type de table (`UnitTable`, `ColorTable`…). C'est ce cache qui rend `GetElement<T>(key)` O(1) après le premier appel.

### 3.2 `IntTable<TElement, TTable>`

```csharp
public abstract class IntTable<TElement, TTable> : ScriptableObject, IIntTable
    where TElement : IntegerElement<TElement, TTable>
{
    public const string InvalidName = "INVALID_SELECTION";
    public const string InvalidNameID0 = "0 - INVALID_SELECTION";

    private Dictionary<uint, TElement> _fastLookUp;
    [SerializeField] protected TElement[] _elements;

    public TElement[] Elements { get; }
    public TElement GetElementByID(uint id);
    public uint GetMaxId(TElement excludeElement = null);
    public void RebuildFastLookup();
    public bool TryFindFirstIdMatching(Predicate<TElement> match, out uint foundId);
    public bool Contains(uint id);
}
```

Points importants :

- `_fastLookUp` est **paresseux** (`LazyEnsureFastLookup`) : après avoir modifié `_elements` à l'exécution, appeler `RebuildFastLookup()`.
- `GetElementByID(0)` retourne l'élément d'id `0` s'il existe (souvent `INVALID_SELECTION`).
- `HasCustomKey` vaut `false` : les clés sont des `uint`, pas des chaînes.
- `GetMaxId` parcourt les éléments ; ne pas l'appeler dans une boucle chaude.

### 3.3 `IntegerElement<TElement, TTable>`

```csharp
public abstract class IntegerElement<TElement, TTable> : IIntegerElement
{
    private bool _edit;
    [SerializeField] private uint _id;

    public uint ID { get; }
    public bool IsMarkedForEdit { get; }
    public IntKey<TElement> Key => new IntKey<TElement>(_id);
    public abstract string GetName();
    public void OnDuplicateKeyFound(uint newKey);
}
```

`_id` est la clé stable utilisée partout : `UIPrefabType._id`, `MenuUIStateLabel._id`, mais aussi les clés de `ButtonTable`, `ColorTable`, etc. **Ne jamais réattribuer un `_id`** : les prefabs, les flow graphs et les sauvegardes le référencent.

### 3.4 `IntKey<TElement>`

```csharp
public struct IntKey<TElement> : IIntKey, IEquatable<IntKey<TElement>>
{
    public static readonly IntKey<TElement> InvalidKey;
    public static readonly IntKey<TElement> CustomKey;

    [SerializeField] private uint _id;
    public uint ID { get; }
    public string Name { get; }        // résolution via la table
    public bool IsValid();
    public uint ToProto();
}
```

`InvalidKey` et `CustomKey` sont des sentinelles. Un `IntKey` sérialisé dans un prefab est un simple `uint` : `{fileID: 0}` n'est pas une clé valide.

---

## 4. `AsyncAssetTables`

```csharp
public static class AsyncAssetTables
{
    private static Dictionary<Type, object> LoadingHandle;
    private static int LoadingCount;
    private static bool WantsToQuit;

    static void LoadTableInBackground<TTable>(AssetReference assetRef);
    static void GetTable<TTable>(Action<AsyncOperationHandle<TTable>> onComplete);
    static float LoadProgress();
    static void Quit();
}
```

- `LoadTableInBackground` ne bloque pas et incrémente `LoadingCount`.
- `GetTable` attend la fin du handle déjà lancé, ou en lance un.
- `LoadProgress()` renvoie `LoadingCount` normalisé : utilisable pour une barre de chargement de fond.
- `Quit()` est branché sur `Application.wantsToQuit` : il empêche la sortie tant que des chargements sont en cours.

**Piège** : `AsyncAssetTables` ne remplace pas `StaticTables`. Un asset chargé en fond n'est pas forcément enregistré dans `Tables` ; vérifier le type de table avant de supposer `GetTable<T>()` non nul.

---

## 5. Recette de reconstruction

### 5.1 Registre générique

```csharp
public interface ITable { }
public interface ITable<TElement> : ITable where TElement : class { }

public sealed class TableRegistry
{
    readonly Dictionary<Type, ITable> _tables = new();
    readonly Dictionary<Type, Type> _elementToTable = new();

    public void Register<TTable>(TTable table) where TTable : class, ITable
    {
        _tables[typeof(TTable)] = table;
        var element = typeof(TTable).GetGenericArguments().FirstOrDefault();
        if (element != null) _elementToTable[element] = typeof(TTable);
    }

    public TTable Get<TTable>() where TTable : class, ITable
        => _tables.TryGetValue(typeof(TTable), out var t) ? (TTable)t : null;

    public TElement GetElement<TElement>(uint id)
    {
        if (!_elementToTable.TryGetValue(typeof(TElement), out var tableType)) return null;
        return ((ITable<TElement>)_tables[tableType]).Get(id);
    }
}
```

### 5.2 Chargement avec journal

```csharp
public async Task LoadPreMenuAsync(RGameRequiredTables refs)
{
    var tasks = new List<Task>
    {
        Load(refs.PlayerInputActionTable), Load(refs.InputActionPanelMappingTable),
        Load(refs.OptionSettingTable),     Load(refs.CursorTable),
        Load(refs.UIButtonAudioTable),     Load(refs.UIContainerAudioTable),
        Load(refs.UIDragAndDropAudioTable),Load(refs.UIAnimatorAudioTable),
        Load(refs.PlaySoundNodeAudioTable),Load(refs.UIPrefabTable),
        Load(refs.MenuUIStateTable),       Load(refs.IngameMusicTrackTable),
    };
    await Task.WhenAll(tasks);
}

async Task Load<T>(AssetReferenceT<T> reference) where T : ScriptableObject, ITable
{
    var handle = reference.LoadAssetAsync<T>();
    var table  = await handle.Task;
    _registry.Register(table);
}
```

### 5.3 Validation éditeur

Un script `OnValidate` ou un menu `Tools/Validate Tables` doit vérifier :

1. aucun `_id` dupliqué dans une table ;
2. aucun `_id == 0` sauf `INVALID_SELECTION` ;
3. toutes les `AssetReferenceT` non nulles ;
4. le type de l'asset correspond au type générique du champ ;
5. les `IntKey` des prefabs pointent vers un `_id` existant.

---

## 6. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| `GetElement` renvoie `null` | table non chargée, ou `_id` absent | vérifier `GetTable<T>()` puis `Contains(id)` |
| élément trouvé mais champs vides | asset chargé par un autre type de table | `LoadTableAsync` enregistre sous `TTable` ; ne pas mélanger |
| `Key.Name` affiche `INVALID_SELECTION` | `_id` à `0` | utiliser l'id réel |
| modification à chaud ignorée | `_fastLookUp` périmé | `RebuildFastLookup()` |
| `GetMaxId` lent | parcours complet | mettre en cache le max à l'import |
| `LoadProgress()` bloqué | `LoadingCount` jamais décrémenté (handle non complété) | vérifier les erreurs de chargement |

---

## 7. Vérification

- `RGameRequiredTables` doit exposer **50** références : 12 + 37 + 1.
- `LoadAllPreMenuTable()` doit retourner **12** `Task`.
- `LoadAll()` doit retourner **37** `Task`.
- `LoadInBackground()` doit toucher **uniquement** `LargeGroupAudioTable`.
- Un `GetElement<T>(key)` sur un `_id` valide doit être résolu sans allocation après le premier appel (cache de type).

---

## Liens

- Bootstrap : [01_bootstrap_et_ordre_de_chargement.md](01_bootstrap_et_ordre_de_chargement.md)
- Mémoire Addressables : [03_addressables_et_memoire.md](03_addressables_et_memoire.md)
- Catalogue UI : [05_uiprefabtable_et_catalogue.md](05_uiprefabtable_et_catalogue.md)
- Données et localisation (fiche générale) : [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md)
