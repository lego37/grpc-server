# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour lire, modifier ou étendre le fonctionnement des
collections et buffers, sans casser le reste.

**Niveau** : **prouvé** (VAs, signatures) sauf mention « reconstruction ».

---

## 1. Où lire l'état (sans modifier le binaire)

| Objectif | Point d'entrée | Signature |
|---|---|---|
| lire un composant par entité | `ComponentBuffer<T>.TryGetValue` | `bool TryGetValue(uint id, out T)` |
| lire via indexeur (lève si absent) | `SparseDataSet<T>.get_Item` | `T get_Item(uint id)` |
| tester la présence | `SparseSet.Contains` (`0x183782540`) | `bool Contains(uint item)` |
| obtenir l'index dense | `SparseSet.GetIndex` (`0x183782430`) | `int GetIndex(uint item)` |
| ne pas lever | `SparseSet.TryFindIndex` (`0x183782500`) | `bool TryFindIndex(uint item, out int index)` |
| lire une liste par entité | `ComponentArrayBuffer<T>.TryGetValue` (`0x182C1CA00`) | `bool TryGetValue(uint id, out ReadOnlySpan<T>)` |
| lire une position | `frame.PositionBuffer.TryGet(id)` | `Nullable<Vector3>` |
| lire les PV | `frame.HealthBuffer.TryGetValue(id, out var hp)` | `(int cur,int max)` |
| inverse valeur → entités | `ComponentLookup.GetEntitiesByValue` (`0x183788BB0`) | `ReadOnlySpan<uint>` |
| sélection / leader | `UnitSelectionSet.GetSelectionLeader` (`0x183C63DF0`) | `uint` |

---

## 2. Où écrire (état interne)

### 2.1 Ajouter une entrée

```csharp
// sparse set
int index;
if (set.Add(id, out index)) { /* nouvel index = index */ }

// sparse data set
dataSet.Add(id, value);              // lève si collision/capacité
dataSet[id] = value;                 // set_Item : Add ou remplace

// unit set
unitSet.Add(unit);                   // renvoie false si déjà présent
```

Points d'entrée : `AbstractSparseSet.Add(uint, out int)` (`0x183781CE0`),
`SparseDataSet<T>.Add`/`set_Item`, `UnitSet.Add(Unit)` (`0x183C6C280`).

### 2.2 Remplir depuis un flatbuffer

`ComponentBufferExtensions.Fill_Unchecked(ComponentBuffer<Range>, ArrayRange,
string bufferName)` (`0x183788600`) : c'est la couture utilisée par les
`Update*Buffer` de `SimFrameComponentBuffers` pour les buffers de type
`ComponentArrayBuffer<T>` (Commands, AbilityCharges, StatusEffects).
`AddValuesAndMapRange(uint id, IEnumerable<T>)` (`0x182C1C3B0`) est l'API
publique équivalente.

### 2.3 Réindexer

`ComponentLookup.Rebuild()` (`0x183788CD0`) reconstruit `_entitiesByValue`.
Appelé après un `Clear`/modification en masse du buffer source.

---

## 3. Étendre : ajouter une collection

1. Choisir la base :
   - pas de valeur associée → `SparseSet` / `NativeSparseSet` ;
   - valeur associée → `SparseDataSet<T>` / `NativeSparseDataSet<T>` ;
   - composant de simulation → `ComponentBuffer<T>` ;
   - liste par entité → `ComponentArrayBuffer<T>`.
2. Respecter la capacité : `capacity` (dense) et `maxValue` (`_sparse`) sont
   **fixes**. `Add` lève si `Count >= Capacity`.
3. Respecter `_version` : incrémenter à chaque mutation pour invalider les
   énumérateurs.
4. Pour une collection non managée, fournir `Dispose` et une vue `ReadOnly`
   pour les jobs (`MarshallForJob`).

---

## 4. Étendre : ajouter un buffer de frame

1. Déclarer le champ dans `SimFrameComponentBuffers` (offset = dernier libre
   `+0x148` et au-delà, aligné).
2. Exposer la propriété sur `SimFrameComponentBuffers` **et** sur
   `IReadOnlySimFrameComponentBuffers` (couplage obligatoire : le dump montre
   les 26+ `get_*` explicites d'implémentation d'interface).
3. Ajouter une méthode `Update<Champ>Buffer()` qui lit la table flatbuffer
   correspondante.
4. Appeler cette méthode dans `Update(bool)`.
5. Ajouter le buffer à `GatherMetrics()` s'il doit être mesuré.

> **Attention** : `IReadOnlySimFrameComponentBuffers` est **explicite** dans
> l'implémentation ; oublier une propriété laisse la frame incomplète pour les
> consommateurs qui passent par l'interface (systèmes, VFX).

---

## 5. Étendre : ajouter une valeur indexée inversement

Utiliser `ComponentLookup` :

```csharp
var lookup = new ComponentLookup(typeBuffer, maxValue);
lookup.Rebuild();
foreach (uint e in lookup.GetEntitiesByValue(v)) { ... }
```

Le tableau `_entitiesByValue` fait `maxValue+1` entrées ; `GetOrCreateEntitySet`
crée un `EntityIdSet(2048, 2560, 0xFFFFF)` à la demande (`0x183788A80`).

---

## 6. Points de couture (hooks)

| Couture | Type | Comment |
|---|---|---|
| méthode virtuelle `AddUnchecked` | `AbstractSparseSet` (slot vtable `0x358`) | remplacer le stockage dense |
| `Lookup` | `SparseSet`/`NativeSparseSet` (slot `0x378`) | changer la stratégie de hachage |
| `CreatePooledItem`/`OnDestroyPoolObject`/`OnReleasedToPool`/`OnTakeFromPool` | `Pool<T>` | personnaliser le cycle de vie d'un pool |
| `CreateMutable`/`CreateReadOnly` | `NativeComponentBuffer<T>` | choisir l'accessibilité |
| `IReadOnlySimFrameComponentBuffers` | interface | fournir une frame de test/mock |

---

## 7. Points d'entrée côté Frida (runtime)

Pour observer une lecture réelle sans recompiler :

| Cible | VA | Usage |
|---|---|---|
| `AbstractSparseSet.Add` | `0x183781CE0` | journaliser les ajouts |
| `SparseSet.Lookup` | `0x1837884C0` | tracer les recherches |
| `SimFrameComponentBuffers.Update` | `0x18378B170` | compter les frames remplies |
| `SimFrameCollection.PushFrame` | `0x1837896B0` | suivre l'historique |
| `UnitSelectionSet.Add` | `0x183C661B0` | suivre la sélection |
| `ComponentLookup.Rebuild` | `0x183788CD0` | suivre les rebuilds |

Agent de référence : `serveur/analysis/ba_vtable.js` (résolution de slot
vtable) + `il2cpp_disasm.py` (lecture statique).

---

## 8. Ce qui est modifiable sans casser le reste

| Modifiable | Sûr | Raison |
|---|---|---|
| capacité des buffers de frame | oui (asset `CommandsFrameCapacity`, constantes) | dimensionne les `NativeArray` |
| contenu des buffers (valeurs) | oui | lecture seule côté interface |
| `valueMask` d'un sparse set | oui à la construction | n'affecte que le mapping |
| ordre des `Update*Buffer` | non | l'interface expose `Current`/`Previous` ; l'ordre est implicite |
| offset d'un champ de frame | non | les systèmes lisent par offset managé |
| `IReadOnlySimFrameComponentBuffers` | non (couplage) | implémentation explicite |

---

## 9. Recettes d'extension

- Ajouter un composant lu par entité → `06_recettes.md` §4.
- Exposer une nouvelle vue de sélection → `06_recettes.md` §5.
- Tracer une mutation au runtime → `06_recettes.md` §6.

---

## 10. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`03_dependances.md`](03_dependances.md)
- [`../systems/04_points_entree_et_extensions.md`](../systems/04_points_entree_et_extensions.md)
