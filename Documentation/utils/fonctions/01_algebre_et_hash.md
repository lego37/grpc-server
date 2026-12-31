# Algèbre, hachage et collections

## 1. `MathfExtensions.HashCombine(ref uint seed, uint v)` — 0x183B08170

```csharp
seed = (v + (seed >> 2) + (seed << 6) + 0x9E3779B9u) ^ seed;
```

- **Preuve** : `shr seed,2` ; `shl seed,6` ; `+ v` ; `+ 0x9E3779B9` ; `xor seed`.
- **Propriétés** : non commutatif ; avalanche faible (un seul tour). Utilisé
  pour dériver des clés (`PerformanceDataKey`, `FilterId`).
- **Cas** : arithmétique `uint` modulo 2³², aucune exception.

## 2. `MathfExtensions.Normalize(value, oldmin, oldmax, newmin=0, newmax=1)` — 0x183B08150

```csharp
return newmin + (value - oldmin) / (oldmax - oldmin) * (newmax - newmin);
```

- **Preuve** : une soustraction, une division, une multiplication, une addition.
- **Alias** : `Remap` dans `il2cpp.json` (même VA).
- **Cas limites** : `oldmax == oldmin` → ±∞/NaN ; pas de `Clamp`.

## 3. `MathfExtensions.CRC32.Crc32(uint crc, byte[] buf)` — 0x183B081A0

```csharp
uint c = ~crc;
for (int i = 0; i < buf.Length; i++)
    c = (c >> 8) ^ Crc32Table[(c ^ buf[i]) & 0xFF];
return ~c;
```

- **Table** : `static readonly uint[256]`, construite par le cctor (0x183B08270),
  polynôme réfléchi `0xEDB88320`.
- **Preuve** : `not ebx` en entrée et en sortie ; index `movzx ... xor` ;
  `shr ebx,8 ; xor ebx,[table+idx*4]`.

## 4. `ArrayExtensions.ArrayEquals<T>(T[] a1, T[] a2)` — 0x18136CFE0/0x18136D0A0/0x18136D160

```csharp
if (ReferenceEquals(a1, a2)) return true;
if (a1 == null || a2 == null) return false;
if (a1.Length != a2.Length) return false;
for (int i = 0; i < a1.Length; i++)
    if (!EqualityComparer<T>.Default.Equals(a1[i], a2[i])) return false;
return true;
```

- **Preuve** : comparaison de pointeurs (`cmp rsi,rdi`), `cmp dword [rsi+0x18]`
  (longueur), appels `EqualityComparer<T>.Default` (`0x1811F2A30`/`0x1812B1EB0`).
- **Complexité** : O(n).

## 5. `ArrayExtensions.RemoveFromDuplicate<T>(T[] array, T element, out bool wasFound)` — 0x18136D2F0

```csharp
int idx = -1;
for (int i = 0; i < array.Length; i++)
    if (EqualityComparer<T>.Default.Equals(array[i], element)) { idx = i; break; }
if (idx < 0) { wasFound = false; return array; }
wasFound = true;
var result = new T[array.Length - 1];
Array.Copy(array, 0, result, 0, idx);
Array.Copy(array, idx + 1, result, idx, array.Length - idx - 1);
return result;
```

- **Preuve** : boucle de recherche + `MemCpy` x2 après branche.
- Ne retire **qu'une** occurrence (la première).

## 6. `ListExtensions.SwapAndRemoveBack<T>(IList<T> list, int index)` — 0x1815017D0

```csharp
int last = list.Count - 1;
if (index != last) list[index] = list[last];
list.RemoveAt(last);
```

- **Preuve** : `get_Item`/`set_Item`/`RemoveAt` ; branche `index == last`.
- **Désordonné** ; O(1).

## 7. `Folder.ArrayExtensions.GetRandomElement/GetRandomIndex<T>(T[])` — 0x18136CEA0/0x18136CF70

```csharp
int i = Random.Range(0, array.Length);
return array[i];            // GetRandomElement
                            // GetRandomIndex retourne i
```

- **Preuve** : `TypeInfo:Random` + appels `0x1801C00C0`/`0x1801C03C0`
  (sûreté des bornes `[0,Length)`).