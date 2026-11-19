# 14 — Assets et chargement

**Rôle** : décrire les assets de données, leur emplacement et leur résolution.

---

## 1. Assets

| Asset | Type | Fichier / rôle |
|---|---|---|
| `GlobalConfigDefinition` | `ScriptableObject` | config de partie (une par build) |
| `ClientGlobalConfigDefinition` | `ScriptableObject` | config client (slots, decks, transformers) |
| `EntityConfigPredicateTable` | `IntTable` | catalogue de prédicats (`[CreateAssetMenu]`) |
| `*ManagementConfigDefinition` | `ScriptableObject` | racines de service |
| `*Definition` | `ScriptableObject` / class | données de progression/quêtes/etc. |
| `GlobalConfigToProto` / `Dev*` / `FTUE*` | `ScriptableObject` (converters) | conversion |
| `GameDataConverter` | `ScriptableObject` | point d'entrée de conversion |
| `Ability/Attack/UnitDefinition` | LOT-04 | capacités et unités |

Localisation : `unity/ripped_2026_2_0_0/ExportedProject/Assets` (export) ;
les GUID/fileID sont résolus par Unity Addressables (hors périmètre ici).

---

## 2. Résolution des `IntKey`

```text
IntKey<T> (uint)
    │ get_Name / TableType
    ▼
StaticTables.GetTable(Type)              0x183E93A90
    │ renvoie IIntTable
    ▼
IntTable<TElement,TTable>.GetElementByID(uint)   0x1818FE120
    │ _fastLookUp (construit par RebuildFastLookup)
    ▼
TElement.GetName()
```

Sans table chargée : `IntKey.Name` renvoie `[Invalid Key {0}]` (voir
[`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)).

---

## 3. Types sérialisés fréquents

| Type | Source | Usage |
|---|---|---|
| `IntKey<T>` | ``IntKey`1.cs`` | clé sérialisée (`uint`) |
| `LocalizedString` | Unity Localization | noms/descriptions |
| `UncappedDateTime` | `UncappedDateTime` | dates de démarrage (rotation, quêtes) |
| `Reward` | `Reward` | récompense (entitlement/devise) |
| `Deck` / `Cosmetics` | `Deck`, `Cosmetics` | decks et cosmétiques |
| `SteamPrice` | `SteamPrice` | prix Steam |
| `AnimationCurve` | Unity | courbes (LOT-07) |
| `AssetReference` / `AssetReferenceT<>` | Addressables | assets externes |

---

## 4. `ScriptableObject` et `[SerializeReference]`

- `EntityConfigPredicateElement.Predicate` (`+0x20`) est
  `[SerializeReference] IEntityConfigPredicate` : le polymorphisme est sérialisé
  par référence managée (pas par nom de type).
- `OverrideToProto._baseConverter` (`+0x0`) est `[SerializeReference]
  IToProtoConverter` : chaînage des convertisseurs.
- `IntTable` est un `ScriptableObject` unique par table ; `_elements` est
  sérialisé en tableau.

---

## 5. Chargement (ordre)

```text
1. Assets de config chargés par le bootstrap client
2. GameDataConverter construit les GamePb.* (avec les *ToProto)
3. StaticTables / StaticGameData : tables d'abilities, labels, unités
4. réception serveur -> EntityConfig.FromProto / GlobalConfig.FromProto
5. lecture runtime
```

`EntityConfig.FromProto` requiert `StaticGameData` (résolution abilities +
labels) ; `GlobalConfig.FromProto` requiert les tables de labels.

---

## 6. Recette : créer une table de prédicats

```csharp
#if UNITY_EDITOR
var table = ScriptableObject.CreateInstance<EntityConfigPredicateTable>();
// `_elements` est sérialisé ; les `_id` sont assignés par l'éditeur
AssetDatabase.CreateAsset(table, "Assets/Data/EntityConfigPredicateTable.asset");
#endif
```

Puis dans un asset, référencer `IntKey<EntityConfigPredicateElement>` et résoudre
via `table.GetElementByID(key.ID)`.

---

## 7. Recette : charger une config globale et l'appliquer

```csharp
GamePb.GlobalConfig proto = globalConfigToProto.ToProto(globalConfigDefinition);
// ... envoi/persistance ...
var runtime = new GlobalConfig();
runtime.FromProto(proto);                 // 0x183E6F820
float vision = runtime.VisionLingerTime;  // temps en secondes (float)
```

---

## 8. Limites explicites

- L'inventaire des assets (GUID/fileID) n'est pas couvert ici : voir les lots
  d'assets (`../objectives/10_assets_et_graphes.md`, `../vfx/10_assets_*`).
- Les `GamePb.*` sont **générés** : ne pas les modifier à la main.
- `AbilityDefinition`/`UnitDefinition` appartiennent à LOT-04.

---

## 9. Voir aussi

- [`11_tables_et_integer_element.md`](11_tables_et_integer_element.md)
- [`12_conversion_config.md`](12_conversion_config.md)
- [`13_definitions_transverses.md`](13_definitions_transverses.md)