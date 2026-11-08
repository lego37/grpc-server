# Maths, hachage et CRC

**Identité** : `Uncapped.Extensions.MathfExtensions` (+ classe imbriquée
`CRC32`) — `RGame.Util.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/MathfExtensions.cs` ;
désassemblage `_utils_dis1.u8.txt` (0x183B08150, 0x183B08170) et
`_utils_dis12.u8.txt` (0x183B081A0, 0x183B08270).

## 1. Rôle et frontière

Combinaison de hachages, remise à l'échelle linéaire, CRC-32. **Ne possède
pas** : le fixed-point (voir [`../../fixed_point/`](../../fixed_point/README.md)) ;
ces fonctions opèrent sur `float`/`uint` natifs.

## 2. Cartographie

| Membre | Signature | Offset / note |
|---|---|---|
| `HashCombine` | `static void HashCombine(ref uint seed, uint v)` | — |
| `Normalize` | `static float Normalize(float value, float oldmin, float oldmax, float newmin = 0, float newmax = 1)` | nom `il2cpp` : `Remap` |
| `CRC32.Crc32Table` | `static readonly uint[]` | 256 entrées |
| `CRC32.Crc32` | `static uint Crc32(uint crc, byte[] buf)` | — |

## 3. Flux d'exécution

`MathfExtensions.HashCombine` (0x183B08170) :

```
seed = (v + (seed >> 2) + (seed << 6) + 0x9E3779B9) ^ seed
```

(preuve : `shr` de 2, `shl` de 6, ajout de la constante `0x9E3779B9`, `xor` —
séquence exacte à 0x183B08170).

`MathfExtensions.Normalize` (0x183B08150, alias `Remap`) :

```
return newmin + (value - oldmin) / (oldmax - oldmin) * (newmax - newmin);
```

(une seule soustraction/division/multiplication/add — pas de `Clamp`).

`MathfExtensions.CRC32.Crc32` (0x183B081A0) :

```
uint c = ~crc;
for (int i = 0; i < buf.Length; ++i)
    c = (c >> 8) ^ Crc32Table[(c ^ buf[i]) & 0xFF];
return ~c;
```

Preuve : `not ebx` (entrée et sortie), index `(crc ^ byte) & 0xFF`
(`movzx ecx, byte ptr [rax+rsi+0x20]` puis `xor rcx, rax`),
`shr ebx, 8` puis `xor ebx, [table + idx*4]`. La table `Crc32Table` est
construite par le *static constructor* `CRC32()` (0x183B08270) — polynôme
réfléchi standard `0xEDB88320`.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `HashCombine` | mscorlib | `uint` | `uint` (par référence) |
| `Normalize` | mscorlib | 5 `float` | `float` |
| `Crc32` | table privée | `uint` + `byte[]` | `uint` |

## 5. Points d'entrée

`HashCombine` est la brique de hachage utilisée par les générateurs de clés
(`PerformanceDataKey.GetHashCodeImpl`, `RuleSetDebug.FilterId`, etc.).

## 6. Contraintes

- `Normalize` : `oldmax == oldmin` → division par zéro (`float` ⇒ ±∞/NaN) ;
  `value` hors `[oldmin,oldmax]` n'est **pas** borné (extrapolation).
- `Crc32` : `buf == null` → exception ; ordre des octets little-endian.
- `HashCombine` n'est **pas commutatif** (l'ordre des combinaisons compte).

## 7. Exemples techniques

```csharp
uint h = 0;
h.HashCombine(typeId); h.HashCombine(entityId);
m01 = MathfExtensions.Normalize(0.25f, 0f, 1f);          // 0.25
crc = CRC32.Crc32(0u, System.Text.Encoding.UTF8.GetBytes(name));
```

## 8. Recettes

```powershell
python -u il2cpp_disasm.py 0x183B08150 0x183B08170 0x183B081A0 0x183B08270 > _math.txt 2>&1
# ou
python -u find_group.py "Extensions/MathfExtensions"
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| Formule `HashCombine` | prouvé | 0x183B08170 |
| Formule `Normalize` = remise à l'échelle linéaire | prouvé | 0x183B08150 |
| CRC-32 réfléchi, `~` en entrée/sortie, table 256 | prouvé | 0x183B081A0 + cctor 0x183B08270 |
| `Normalize` ≡ `Remap` (même VA) | observé | `il2cpp.json` (`Remap` = 0x183B08150) |

**État** : complet.
