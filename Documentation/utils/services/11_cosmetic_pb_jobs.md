# Cosmétiques, données joueur et jobs

**Identité** : `Uncapped.Extensions.CommonPbExtensions`,
`Uncapped.Extensions.CosmeticAssetExtensions`, `Uncapped.Extensions.JobExtension`
— `RGame.dll` — **prouvé** (CommonPb, Job) / **prouvé au niveau du graphe**
(Cosmetic).
**Sources** : `DiffableCs/RGame/Uncapped/Extensions/{CommonPbExtensions.cs,
CosmeticAssetExtensions.cs,JobExtension.cs}` ; désassemblage `_utils_dis2.u8.txt`
(0x183DA6360/0x183DA6410), `_utils_dis11.u8.txt` (0x183DA41D0…0x183DA4C80),
`_utils_dis16.u8.txt` (lambdas 0x183DA5CB0…0x183DA5FE0), 0x1814BB1D0.

## 1. Rôle et frontière

- `CommonPbExtensions` : mise en forme de données joueur/version (protobuf
  `Uncapped.CommonPb`).
- `CosmeticAssetExtensions` : résolution d'**assets cosmétiques** (items, skins,
  fatalités) depuis l'état joueur.
- `JobExtension` : remplissage d'un index natif pour les *jobs* Unity.

**Ne possède pas** : les données cosmétiques elles-mêmes (`CosmeticItem`),
ni la simulation (`ISimulation` fourni par l'appelant).

## 2. Cartographie

| Membre | Signature | VA |
|---|---|---|
| `GetDisplayName` | `string GetDisplayName(PlayerHandleWithName, bool)` | 0x183DA6360 |
| `ToSemVerString` | `string ToSemVerString(VersionConfig)` | 0x183DA6410 |
| `FindAssets<T>` | `IEnumerable<T> FindAssets(CosmeticSlotLabelFilter, SimPlayer)` | 0x1813C8780 / 0x1813C88B0 / 0x1813C89E0 |
| `FindAssets<T>` | `IEnumerable<T> FindAssets(IEnumerable<CosmeticItem>)` | 0x1813C8210 / 0x1813C8380 / 0x1813C85E0 |
| `FindAssets<T>` | `IEnumerable<T> FindAssets(CosmeticItem)` | 0x1813C82C0 / 0x1813C8430 / 0x1813C86D0 |
| `FindAssets<T>` | `IEnumerable<T> FindAssets(SimPlayer)` | 0x1813C84A0 / 0x1813C8740 |
| `FindCosmeticItems` | `IEnumerable<CosmeticItem> FindCosmeticItems(CosmeticSlotLabelFilter, SimPlayer)` | 0x183DA41D0 |
| `FindCosmeticItems` | `IEnumerable<CosmeticItem> FindCosmeticItems(CosmeticSlotLabelFilter, IntKey<CosmeticItem>[])` | 0x183DA4250 (MoveNext 0x183DA5FE0) |
| `FindSkinCosmeticEvents` | `IntKey<EventCollection>[] FindSkinCosmeticEvents(IntKey<UnitType>, IntKey<CosmeticItem>[])` | 0x183DA4360 |
| `FindDefaultFatalityAsset` | `CosmeticItemEventCollectionKey FindDefaultFatalityAsset(ClientGlobalConfigDefinition)` | 0x183DA47E0 |
| `FindFatalityAssets` | `CosmeticItemEventCollectionKey FindFatalityAssets(CosmeticSlotLabelFilter, SimPlayer, SimPlayer, ISimulation)` | 0x183DA4C80 |
| `PopulateIndexLookup<T>` | `void PopulateIndexLookup<T>(NativeHashMap<int,int>, ReadOnlySpan<uint>, IReadOnlyNativeSparseDataSet<T>)` | 0x1814BB1D0 |

`PlayerHandleWithName` : le nom est à `+0x20` (et `+0x30` pour la variante
alias) ; l'objet à `+0x18` porte un booléen à `+0x20` (« restreint/aliasé »).
`VersionConfig` : `Major` `+0x18`, `Minor` `+0x1C`, `Patch` `+0x20`.

## 3. Flux d'exécution

`CommonPbExtensions.GetDisplayName(handle, useAlias)` (0x183DA6360) :
```
if (handle == null || handle.<obj@0x18> == null) throw;
if (handle.<@0x18>.flag@0x20 == false)
    return useAlias ? handle.AliasName(@0x30) : handle.Name(@0x20);
// sinon : suffixe "-Aliased"
return string.Concat(useAlias ? handle.AliasName : handle.Name, "-Aliased");
```

`CommonPbExtensions.ToSemVerString(v)` (0x183DA6410) :
`string.Format("{0}.{1}.{2}", v.Major, v.Minor, v.Patch)` (constante `"{0}.{1}.{2}"`).

`JobExtension.PopulateIndexLookup<T>` (0x1814BB1D0) :
pour chaque `id` de `ids`, `index = readOnlyBuffer.TryFindIndex(id)` et
`indexToIndex[index] = i` (remplit un `NativeHashMap<int,int>`) — voir
`../../collections/` pour `IReadOnlyNativeSparseDataSet`.

`CosmeticAssetExtensions` :
- `FindCosmeticItems(labelFilter, SimPlayer)` (0x183DA41D0) → délègue à la
  surcharge tableau ;
- `FindCosmeticItems(labelFilter, IntKey<CosmeticItem>[])` (0x183DA4250) →
  itérateur (`<FindCosmeticItems>d__4.MoveNext` 0x183DA5FE0) qui filtre les
  items par `labelFilter` ;
- `FindSkinCosmeticEvents(unitType, cosmetics)` (0x183DA4360) → construit un
  `IntKey<EventCollection>[]` ;
- `FindDefaultFatalityAsset(config)` (0x183DA47E0) → `RefLinqEnumerable` sur
  `Cosmetics` filtré par `b__0`/`b__1` (0x183DA5D70/0x183DA5EF0) ;
- `FindFatalityAssets(label, local, owner, sim)` (0x183DA4C80) → sélection par
  label + joueurs ; lambdas `b__0` (0x183DA5F80, compare `x.Item1` à un champ
  `+0x38` d'un joueur), `b__1` (0x183DA5FA0, `x == cap@+0x38`), `b__3`
  (0x183DA5FC0, `x == cap@+0x3c`), `b__8_2` (0x183DA5CB0, marqueur de char :
  `current + string.Format(" {0}", next)`).

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `GetDisplayName` | `string.Concat` | handle + flag | nom lisible |
| `ToSemVerString` | `string.Format` | `VersionConfig` | `M.m.p` |
| `PopulateIndexLookup` | `NativeHashMap<int,int>`, `IReadOnlyNativeSparseDataSet<T>` | ids | index |
| `FindAssets`/`FindCosmeticItems` | `CosmeticItem`, `EventCollection` | filtres/joueurs | séquences |

## 5. Points d'entrée

`FindAssets<T>` / `FindFatalityAssets` sont les points d'entrée pour obtenir un
asset cosmétique à afficher ; `PopulateIndexLookup` est le point d'entrée pour
préparer un *job*.

## 6. Contraintes

- `GetDisplayName` **lève** si `handle` ou `handle.<@0x18>` est nul.
- `PopulateIndexLookup` écrit dans un `NativeHashMap` : la durée de vie du
  conteneur natif est à la charge de l'appelant (pas d'allocation ici).
- `FindFatalityAssets` exige `ISimulation` (accès à l'état des joueurs).

## 7. Exemples techniques

```csharp
string name = handle.GetDisplayName(useAlias: false);
string ver  = config.ToSemVerString();          // "1.2.3"
JobExtension.PopulateIndexLookup(map, ids.Span, buffer);
foreach (var it in CosmeticAssetExtensions.FindCosmeticItems(filter, player)) { … }
```

## 8. Recettes

```powershell
python -u il2cpp_disasm.py 0x183DA6360 0x183DA6410 0x183DA4C80 0x1814BB1D0 > _cosm.txt 2>&1
python -u find_group.py "Extensions/CosmeticAssetExtensions"
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `GetDisplayName` : suffixe `"-Aliased"` + `string.Concat` | prouvé | 0x183DA6360 (chaîne `"-Aliased"`, `Concat`) |
| `ToSemVerString` = `"{0}.{1}.{2}"` sur `+0x18/+0x1C/+0x20` | prouvé | 0x183DA6410 |
| `PopulateIndexLookup` → `NativeHashMap` depuis `TryFindIndex` | prouvé | 0x1814BB1D0 (cf. LOT-02 `TryFindIndex`) |
| `FindCosmeticItems` filtre par `labelFilter` | prouvé | 0x183DA4250 (MoveNext 0x183DA5FE0) |
| `b__8_2` = `current + " {n}"` | prouvé | 0x183DA5CB0 (`Format(" {0}")` + `Concat`) |
| enchaînement exact de `FindFatalityAssets` | prouvé (graphe) | 0x183DA4C80 + lambdas |

**État** : complet pour `CommonPbExtensions` et `JobExtension` ; complet au
niveau du graphe pour `CosmeticAssetExtensions` (détail métier résiduel
consigné dans [`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md)).
