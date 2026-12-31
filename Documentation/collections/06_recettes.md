# 06 — Recettes

**Rôle** : procédures reproductibles pas à pas pour observer, lire, créer ou
patcher les collections et buffers.

**Niveau** : commandes **prouvées** (elles s'exécutent sur le build `37822`) ;
les extraits C# sont des **reconstructions** conformes aux signatures prouvées.

---

## 1. Reproduire les preuves statiques

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# sparse set managé : Lookup + Add + GetIndex
python -u il2cpp_disasm.py 0x1837884C0 0x183781CE0 0x183782430 > _dis_coll_core.txt

# sparse set natif : Lookup + AddUnchecked
python -u il2cpp_disasm.py 0x183787770 0x183787710 0x183787740 > _native.txt

# entité versionnée
python -u il2cpp_disasm.py 0x1837863E0 0x1832B8EF0 0x1832B8EE0

# buffers de composants
python -u il2cpp_disasm.py 0x183788600 0x183788CD0 0x182C1CA00 0x182C1C3B0
```

Convertir en UTF-8 si besoin (`encoding='utf-16'` à la lecture).

---

## 2. Lire un composant par entité (C# — reconstruction)

```csharp
// entityId provient de Unity/Unit/SimCommand
IReadOnlyComponentBuffer<EntityState> states = frame.StateBuffer;
if (states.TryGetValue(entityId, out EntityState state))
{
    // présent
}
else
{
    // absent : NE PAS appeler states[entityId] (lève KeyNotFoundException)
}

// variante indexée qui lève si absent
EntityState s = frame.HealthBuffer.Contains(entityId)
    ? frame.StateBuffer[entityId] : default;
```

Signatures prouvées : `Span<T>.get_Item` (via `SparseDataSet<T>`),
`TryGetValue(uint, out T)`.

---

## 3. Lire une position et une vélocité

```csharp
var positions = frame.PositionBuffer;   // IReadOnlyNativeSparseDataSet<Vector3>
var velocities = frame.VelocityBuffer;

Nullable<Vector3> p = positions.TryGet(entityId);
if (p.HasValue)
{
    Vector3 pos = p.Value;
}
```

**Preuve** : `get_PositionBuffer` / `get_VelocityBuffer`
(`SimFrameComponentBuffers`), `IReadOnlyNativeSparseDataSet<T>.TryGet`.

---

## 4. Ajouter un composant lu par entité (reconstruction)

```csharp
// Buffer managé, capacité fixe
var buffer = new ComponentBuffer<MyComponent>(capacity: 2048, maxEntityId: 2560);
buffer.Add(entityId, value);           // Add(id, T)
// ou remplacer :
buffer[entityId] = value;              // set_Item

// Sparse set pur
var set = new SparseSet(maxValue: 2560, capacity: 2048);
int index;
if (set.Add(entityId, out index)) { /* nouveau */ }

// EntityIdSet
var ids = new EntityIdSet(2048, 2560);
uint versioned = EntityIdSet.CreateVersionedId(version: 3, localId: 1000); // (3<<20)|1000
```

**Preuves** : ctors `SparseSet` `0x183787BB0`, `EntityIdSet` `0x1837863F0..420`,
`CreateVersionedId` `0x1837863E0`.

---

## 5. Ajouter une vue de sélection (reconstruction)

```csharp
var selection = new UnitSelectionSet(staticGameData, simFrames);
selection.Add(entityId);

uint leader = selection.GetSelectionLeader();      // 0xFFFFFFFF si aucun
SelectedEntitiesOfType hqs = selection.GetUnitsOfType(hqUnitType);

foreach (uint id in selection.GetUnitsWithAbility(abilityGroup)) { ... }

var subset = new UnitSelectionSet(staticGameData, simFrames);
selection.StreamSubsetByAbilityGroup(abilityGroup, subset);
```

**Preuves** : ctor `0x183C63A70`, `Add` `0x183C661B0`, `GetSelectionLeader`
`0x183C63DF0`, `GetUnitsOfType` `0x183C65810`, `StreamSubsetByAbilityGroup`
`0x183C658A0`.

---

## 6. Tracer une mutation au runtime (Frida)

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
# jeu lancé (GameAssembly.dll chargé)
$env:BA_RUN_MS='40000'
node frida_run.mjs ba_vtable.js ..\frontemu\frida_vtable3.log
```

Pour un point d'entrée spécifique, réutiliser le squelette de `ba_vtable.js` :
résoudre le module `GameAssembly.dll`, calculer
`base + (VA - 0x180000000)`, poser `Interceptor.attach`, journaliser les
arguments (`rcx` = `this`, `edx` = id).

Cibles utiles : `0x183781CE0` (Add), `0x1837884C0` (Lookup),
`0x18378B170` (Update frame), `0x183C661B0` (sélection).

---

## 7. Lire une frame complète (boucle système)

```csharp
IReadOnlySimFrameCollection frames = simulation.SimFrames;
IReadOnlySimFrameComponentBuffers cur  = frames.Current;
IReadOnlySimFrameComponentBuffers prev = frames.Previous;

foreach (var (id, value) in cur.VelocityBuffer)   // FastParallelArrayEnumerator
{ /* ... */ }
```

**Preuves** : `get_Current` `0x183789110`, `get_Previous` `0x183789090`,
`GetEnumerator` (`SparseDataSet<T>` / `NativeSparseDataSet<T>`).

---

## 8. Remplir un `ComponentArrayBuffer` depuis un flatbuffer (reconstruction)

```csharp
// depuis UpdateCommandsBuffer
var commands = frame.CommandsBuffer;             // ComponentArrayBuffer<SimCommand>
commands.AddValuesAndMapRange(entityId, values); // 0x182C1C3B0

// ou remplissage groupé depuis un ArrayRange + lookup (via l'extension interne)
ComponentBufferExtensions.Fill_Unchecked(rangeBuffer, arrayRange, "CommandsBuffer");
```

**Preuves** : `AddValuesAndMapRange` `0x182C1C3B0`, `MapRange` `0x182C1C300`,
`Fill_Unchecked` `0x183788600`.

---

## 9. Vérifier les offsets après une mise à jour du build

1. Relever le hash de `GameAssembly.dll` (retail `37822`).
2. `python -u _method_index.py --rva 0x183781CE0` → doit toujours afficher
   `AbstractSparseSet.Add`.
3. Rejouer la section 1 ; si un `###` affiche un autre nom, l'alias a changé :
   recouper avec `--rva`.
4. Vérifier `EntityIdSet.DefaultCapacity/DefaultMaxEntityId` via
   `_audit_roadmap_types.py`/dump.

---

## 10. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`08_verifications.md`](08_verifications.md)
- [`../systems/06_recettes.md`](../systems/06_recettes.md)
