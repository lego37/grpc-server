# 08 — Vérifications

**Rôle** : commandes reproductibles et résultats attendus pour chaque
affirmation structurante de ce dossier. Toutes partent de
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\default\Battle Aces_Data\GameAssembly.dll' -Algorithm SHA256
```

Attendu (retail `37822`) : hash consigné dans
[`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Structure des sparse sets

```powershell
python -u il2cpp_disasm.py 0x183781C30 0x183787BB0 0x183787550 0x183787710 0x183787740 > _verif_sparse.txt
```

Attendu :

- `AbstractSparseSet(Int32,Int32,UInt32)` : stores `[rcx+0x14]=capacity`,
  `[rcx+0x20]=0`, `[rcx+0x10]=0`, `[rcx+0x18]=maxValue`, `[rcx+0x1C]=valueMask` ;
- `SparseSet(Int32,Int32,UInt32)` : `uint[]` à `+0x28`, `int[]` à `+0x30` ;
- `NativeSparseSet(Int32,Int32,UInt32)` : `NativeArray` à `+0x28` et `+0x38` ;
- `AddUnchecked` : `_dense[Count]=item`, `_sparse[item&mask]=Count`,
  `Count++`, `_version++` ;
- `RemoveUnchecked` : swap-remove.

---

## 3. `Lookup` et codes

```powershell
python -u il2cpp_disasm.py 0x1837884C0 0x183787770 > _verif_lookup.txt
```

Attendu : deux corps ; dans les deux, `mov dword [r8], 0xffffffff` (index
initial), puis `cmp eax, 3` (Found), `cmp eax, 1` (OutOfRange) dans `Add`.

```powershell
python -u il2cpp_disasm.py 0x183781CE0 > _verif_add.txt
```

Attendu :

- `cmp eax,3` → `xor al,al` (retourne false) ;
- `cmp eax,1` → construit `ArgumentOutOfRangeException` avec la chaîne
  `"{0} exceeds the maximum allowable value '{1}'"` ;
- `cmp [rbx+0x10], [rbx+0x14]` / `jge` → `InvalidOperationException` avec
  `"Cannot add {0} to SparseSet as it has already reached its capacity ({1})"` ;
- `cmp eax,2` → (si masque ≠ -1 et valeurs masquées égales)
  `SparseSetCollisionException(UInt32,UInt32,Int32)`.

---

## 4. `GetIndex` / `TryFindIndex` / `Contains`

```powershell
python -u il2cpp_disasm.py 0x183782430 0x183782500 0x183782540 > _verif_index.txt
```

Attendu :

- `GetIndex` : si `Lookup != 3`, `KeyNotFoundException` avec la chaîne
  `"Item {0} does not existing in sparse set. Consider using TryFindIndex() or
  first check for set.Contains()"` (faute d'orthographe **présente** dans le
  binaire) ;
- `TryFindIndex` : `Lookup == 3` → `true`, sinon `*index = -1`, `false` ;
- `Contains` : `Lookup == 3`.

---

## 5. Identité versionnée

```powershell
python -u il2cpp_disasm.py 0x1837863E0 0x1832B8EF0 0x1832B8EE0 > _verif_entityid.txt
```

Attendu :

- `CreateVersionedId` : `shl ecx,0x14` puis `or ecx,edx` → `(version<<20)|localId` ;
- `GetMaskedId` : `and ecx, 0xfffff` ;
- `GetVersionNum` : `shr ecx, 0x14`.

---

## 6. `UnitSet`

```powershell
python -u il2cpp_disasm.py 0x183C6C280 0x183C6C550 > _verif_unitset.txt
```

Attendu :

- `Add(Unit)` : `_entityIds.Add(unit.EntityId(+0x14C), out index)`,
  `_units[index]=unit`, `_version++` si ajouté ;
- `Remove(UInt32)` : `Lookup`, `RemoveUnchecked`, décalage du dernier élément,
  `Array.Clear` du slot libéré, `_version++`.

---

## 7. Buffers de composants

```powershell
python -u il2cpp_disasm.py 0x183788600 0x182C1CA00 0x182C1CCD0 0x182C1C3B0 > _verif_cab.txt
```

Attendu :

- `Fill_Unchecked(ComponentBuffer<Range>, …)` : `_values` à `[rcx+0x10]`,
  `_ids` à `[rcx+0x18]`, écriture `[array + index*8 + 0x20]` ;
- `TryGetValue` : `[this+0x10]` = `_rangeBuffer`, `[this+0x18]` =
  `_allComponentValues`, `[+0x10]` = `Count`, `[+0x18]` = `_data` ;
- `Remove` : `_version` à `[this+0x20]` incrémenté ;
- `AddValuesAndMapRange` : idem.

---

## 8. Frame de simulation

```powershell
python -u il2cpp_disasm.py 0x183789170 0x183789110 0x183789090 0x183789590 0x1837896B0 > _verif_frame.txt
```

Attendu :

- ctor : `new RingBuffer<SimFrameComponentBuffers>(frameCount, overwrite)`,
  `_frames @+0x10` ;
- `get_Current` : `_buffer[_mostRecent]` ;
- `get_Previous` : `_buffer[(_mostRecent-1) mod capacity]` ;
- `TryPopFrame` : `Count == 0` → `null`/`false`, sinon `Pop` ;
- `PushFrame` : dispatch virtuel vers `RingBuffer.Push`.

```powershell
python -u il2cpp_disasm.py 0x1804CB580 > _verif_ringbuffer.txt
```

Attendu : `RingBuffer<T>.Pop` — `Count==0` → `InvalidOperationException("Ring
buffer is empty!")`, sinon lecture `_buffer[_head]`, `_head = (_head+1) %
length`, `Count--`.

---

## 9. Ordre de remplissage des buffers

```powershell
python -u il2cpp_disasm.py 0x18378B170 > _verif_update.txt
python -u -c "import re;t=open('_verif_update.txt',encoding='utf-16',errors='replace').read();print('\n'.join(l for l in t.splitlines() if 'Update' in l and ';=' in l))"
```

Attendu : suite `Update*Buffer` documentée en
[`02_flux_execution.md`](02_flux_execution.md) §3.

---

## 10. Sélection

```powershell
python -u il2cpp_disasm.py 0x183C63DF0 0x183C65CD0 0x183C650E0 0x183C658A0 > _verif_selection.txt
```

Attendu :

- `GetSelectionLeader` : lit `_recomputeOverallLeader @0x10`, appelle
  `PickBestLeader`, écrit `_allUnits.Leader`, `_backupLeader`, teste
  `HasPosition` ;
- `PickBestLeader` : `mov r14d, 0x80000000` (score initial), boucle, garde le
  max, retourne `0xFFFFFFFF` si aucun ;
- `CalculateCentermostUnit` : `GetCenterPosition` puis min de distance ;
- `StreamSubsetByAbilityGroup` : `Clear()` destination,
  `SelectedUnitTypesAndAbilitiesEnumerator`, `LedUnitSet` par type,
  `UnionWith`.

---

## 11. Couverture du lot

```powershell
python -u _audit_roadmap_types.py Uncapped.Collections Uncapped.Collections.ComponentBuffers
```

Attendu : `TOTAL 77 types, 0 absents de la documentation`.

---

## 12. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
```

Attendu : `broken 0`.

Et pour les fences Markdown de tout `Documentation/` (script durable
[`serveur/analysis/_check_fences.py`](../../serveur/analysis/_check_fences.py)) :

```powershell
python -u _check_fences.py --root collections systems
```

Attendu : `files N odd_fences 0`.

> La version qui parcourt **tout** `Documentation/` (372 fichiers, dont ce
> dossier) donne aussi `odd_fences 0` : `python -u _check_fences.py`.

---

## 13. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| `Lookup` | 4 codes 0/1/2/3 |
| `AbstractSparseSet.Add` | 3 exceptions distinctes |
| `EntityIdSet` | 20 bits id / 12 bits version |
| `SparseSet` | `_dense@0x28`, `_sparse@0x30` |
| `NativeSparseSet` | `_dense@0x28`, `_sparse@0x38` |
| `ComponentArrayBuffer` | 3 champs `0x10/0x18/0x20` |
| `RingBuffer` | 5 champs `0x10..0x2C` |
| `Current`/`Previous` | `_mostRecent` / `_mostRecent-1` mod capacité |
| types du lot | 77, 0 absent |

---

## 14. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)
- [`../systems/08_verifications.md`](../systems/08_verifications.md)
