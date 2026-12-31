# 00 — Chargement (Unity, Addressables, tables)

## Rôle

Charger la scène de menu, le singleton de jeu, les tables de données
(`StaticTables`) et les assets Addressables.

## Cartographie

| Élément | VA / chemin |
|---|---|
| `RGameSingleton..ctor` | `0x183DEA900` / `0x183DEC0B0` |
| `RGameSingleton.Awake` | `0x183DE5DC0` |
| `RGameSingleton.Init` | `0x183DE6B00` |
| `StaticTables.GetTable(Type)` | `0x183E93A90` |
| `StaticTables.GetTable<T>()` | `0x18121CF60` |
| `StaticTables.LoadTableAsync` | `0x18121D0D0` |
| `Tables` (dictionnaire statique) | `[StaticTables + 0xb8] + 0x00` |

Scènes/Addressables : `RGameMenuScene.unity` (bundle
`b4db037eef029a3807aada7f12f1ecdc`), `ClientGlobalConfigDefinition.asset`
(bundle `22afcd27e427dc74c718d35a50f695e4`).

## Flux

```text
Unity -> scène menu
  -> RGameSingleton.Awake (0x183DE5DC0)          // warmup TypeInfo
  -> RGameSingleton.Init  (0x183DE6B00)          // managers
  -> StaticTables.LoadTableAsync(assetRef)        // 49 tables
  -> UIPoolManager.Init                           // cache type -> prefab
```

Chargement des tables : **49** tables observées à l'exécution
(`ba_enttable.js`), dont `UnitTable`, `AbilityTable`, `CosmeticItemTable`,
`QuestTable`, `SeasonTable`, `StatusEffectTable`, … **aucune
`EntitlementTable`** (cf. [`../../steam_stack/services/11_rarete.md`](../../steam_stack/services/11_rarete.md)).

## Dépendances

- Addressables (`AssetReference`, `AsyncOperationHandle<T>`).
- `ClientGlobalConfigDefinition` (références de tables et de assets).
- `UIPoolManager` pour les prefabs d'UI.

## Points d'entrée

| Objectif | Où |
|---|---|
| Charger une table | `StaticTables.GetTable<T>()` |
| Lire un élément | `StaticTables.GetElementByID(id, typeof(T))` |
| Ajouter une table | `LoadTableAsync(assetRef)` |
| Remplacer un asset | bundle Addressables (catalogue) |

## Contraintes

- Les tables sont des `ScriptableObject` **static** : le dictionnaire
  `Tables` est rempli une fois ; lire avant le cctor donne `null`.
- Un asset absent de S2 peut être dans un bundle S3 (vérifier le catalogue).
- `StaticTables` est un **type statique** : `static_fields` à `[klass+0xb8]`.

## Exemples techniques

```csharp
// lecture d'un élément de table
var unit = StaticTables.GetElementByID(unitTypeId, typeof(UnitTable));

// accès par clé typée
UnitType u = StaticTables.GetElement(new IntKey<UnitType>(52));
```

## Recette

```powershell
python -u serveur\analysis\il2cpp_disasm.py 0x183E93A90
node serveur\analysis\frida_run.mjs serveur\analysis\ba_enttable.js frontemu\frida_tables.log
```

## Limites

Les valeurs runtime (contenu réel des tables) dépendent des assets ; les
tables ne sont pas toutes sérialisées dans l'export.