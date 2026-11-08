# Tableaux et listes

**Identité** : `Uncapped.Extensions.ArrayExtensions` + `Uncapped.Extensions.ListExtensions` —
`RGame.Util.dll` — statiques `[Extension]` — **prouvé**.
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/ArrayExtensions.cs`,
`…/ListExtensions.cs` ; désassemblage `_utils_dis2.u8.txt` (0x18136CFE0,
0x18136D2F0, 0x1815017D0).

## 1. Rôle et frontière

Fournit l'égalité de tableaux, le retrait par valeur (compactage) et le retrait
O(1) désordonné de liste. **Ne possède pas** : tri, recherche binaire,
allocation de `List<T>` (ça, c'est `System.Collections.Generic`).

## 2. Cartographie

| Type | Champ | Offset |
|---|---|---|
| `ArrayExtensions` | — (statique) | — |
| `ListExtensions` | — (statique) | — |
| `T[]` | `Length` | +0x18 |

`ArrayExtensions` :
- `static bool ArrayEquals<T>(T[] a1, T[] a2)`
- `static T[] RemoveFromDuplicate<T>(T[] array, T element, out bool wasFound)`

`ListExtensions` :
- `static void SwapAndRemoveBack<T>(IList<T> list, int index)`

## 3. Flux d'exécution

- `ArrayEquals<T>` : si `a1 == a2` (même référence) → `true` ; si l'un est nul ou
  longueurs différentes → `false` ; sinon boucle `i` de 0 à `Length`,
  `EqualityComparer<T>.Default.Equals(a1[i], a2[i])`. Preuve : `get_Default`
  appelé sur `0x1811F2A30` (`Int32Enum`) et `0x1812B1EB0` (`Object`).
- `RemoveFromDuplicate<T>` : boucle de recherche du **premier** index où
  `Equals(array[i], element)`. Si absent → `wasFound = false`, renvoie `array`.
  Si présent → `wasFound = true`, alloue un tableau `n-1` et copie tout sauf
  l'index (`MemCpy`).
- `SwapAndRemoveBack<T>` : si `index == n-1` → `RemoveAt(index)` ; sinon
  `list[index] = list[n-1]` puis `RemoveAt(n-1)`.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `ArrayEquals` | `EqualityComparer<T>.Default` | 2 tableaux | booléen |
| `RemoveFromDuplicate` | `EqualityComparer<T>.Default`, `Array.Copy` | tableau + valeur | tableau compacté + `wasFound` |
| `SwapAndRemoveBack` | `IList<T>` | liste + index | liste mutée |

## 5. Points d'entrée

Aucun : ce sont des extensions publiques appelées par le code du jeu
(sites d'appel visibles via `_utils_callers.py`).

## 6. Contraintes

- `RemoveFromDuplicate` n'enlève **qu'une** occurrence (la première) ; il ne
  déduplique pas.
- `SwapAndRemoveBack` est **désordonné** et n'accepte pas d'index invalide
  (`ArgumentOutOfRangeException` via `IList`).

## 7. Exemples techniques

```csharp
if (a.ArrayEquals(b)) { /* mêmes éléments, même ordre */ }
int[] c = src.RemoveFromDuplicate(42, out bool found);
someList.SwapAndRemoveBack(i); // retrait O(1), ordre non préservé
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _utils_dis2.u8.txt 0x18136CFE0 0x18136D2F0 0x1815017D0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `ArrayEquals` compare longueurs puis `EqualityComparer<T>.Default` | prouvé | `0x18136CFE0` + `cmp dword ptr [rsi+0x18], eax` + calls `0x1811F2A30`/`0x1812B1EB0` |
| `RemoveFromDuplicate` renvoie `array` si absent (`wasFound=false`) | prouvé | `0x18136D2F0` (branche `0x18136D5F6`→retour sans copie) |
| `SwapAndRemoveBack` = swap puis `RemoveAt(n-1)` | prouvé | `0x1815017D0` |

**État** : complet.
