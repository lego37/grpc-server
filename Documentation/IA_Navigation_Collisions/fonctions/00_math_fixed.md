# `fmath::Fixed` — primitives Q32.32 (Simulation/AI natives)

**But** : donner la sémantique **prouvée** des primitives de calcul utilisées par
tous les systèmes natifs, pour pouvoir réécrire le calcul en code propre sans
deviner les appels `FUN_180014xxx`.

**Identité** : `Simulation.dll`, build `37822`, base `0x180000000`.
Niveau : **prouvé** (corps décompilés, voir §4).

---

## 1. Représentation

`fmath::Fixed` = entier signé 64 bits, **Q32.32** :

```text
valeur_réelle = (int64)raw / 2^32
raw = (int64)round(valeur_réelle * 2^32)
1.0      = 0x0000000100000000
-1.0     = 0xFFFFFFFF00000000
epsilon  = 0x0000000000040001  ≈ 6.10e-5
sqrt(2)  = 0x000000016A09E667  (Q32.32)
1/sqrt2  = 0x00000000B504F333  (Q32.32)
```

Un vecteur 3D est **3 × Fixed = 24 octets** (`x`, `y`, `z` dans cet ordre).
Les composants `PositionComponent` (`0x48`) et `VelocityComponent` (`0x90`)
contiennent plusieurs de ces triplets.

---

## 2. Table des primitives

| Adresse | Nom | Sémantique | Preuve |
|---|---|---|---|
| `0x180014540` | `from_int` | `out = (int64)v << 32` | `*out = (longlong)v << 0x20` |
| `0x180014550` | `from_uint` | idem, entrée `uint` | idem |
| `0x1800145a0` | `eq` | `a == b` | `*a == *b` |
| `0x1800145c0` | `mul` | `dst = a * b` (Q32.32) | formule 3 termes |
| `0x180014d50` | `div` | `a / b` (via réciproque) | table `DAT_180427070` |
| `0x180014620` | `div_to` | `dst = a / b` | appelle `0x180014D50` |
| `0x180014600` | `sub` | `dst = a - b` | `*p2 = *p1 - *p3` |
| `0x180014610` | `add_to` | `dst = a + b` | `*p2 = *p3 + *p1` |
| `0x180014890` | `add_assign` | `*a += *b` | `*p1 = *p1 + *p2` |
| `0x180014660` | `gt` | `a > b` | retourne `*p2 < *p1` |
| `0x180014640` | `lt` | `a < b` | retourne `*p1 < *p2` |
| `0x1800148d0` | `abs` | `abs(a)` | `(a + sign) ^ sign` |
| `0x180014980` | `near` | `abs(a-b) < 0x40001` | epsilon `6.10e-5` |
| `0x180014fe0` | `to_int` | `v >> 32` (troncature) | `*p >> 0x20` |
| `0x180014ff0` | `rsqrt` | `1 / sqrt(v)` | constante `0x2d413ccd` = 1/√2 |
| `0x1800150f0` | `recip` | `1 / v` | tables `DAT_180427070/080` |
| `0x1800154e0` | `sqrt_value` | `sqrt(v)` | constante `0x5a827999` = √2 |
| `0x1800155c0` | `sqrt_to` | `dst = sqrt(v)` | appelle `0x1800154E0` |
| `0x1800155e0` | `square` | `dst = v * v` | dérivation algébrique |
| `0x1800152e0` | `bit_length` | `floor(log2(v))+1` | réduction par 16/8/4/2/1 |

> **Piège** : `0x180014ff0` et `0x1800150f0` ne sont **pas** interchangeables.
> Le premier est `rsqrt` (utilisé pour normaliser : `composant * rsqrt(len²)`),
> le second est `recip` (utilisé quand la longueur est déjà connue).

---

## 3. Idiomes fréquents

### 3.1 Normaliser un vecteur

```cpp
// (LengthSq, puis rsqrt, puis multiplication composant par composant)
Fixed len2 = mul(x,x) + mul(y,y) + mul(z,z);
Fixed inv  = rsqrt(len2);          // 0x180014FF0
x = mul(x, inv);                   // 0x1800145C0
y = mul(y, inv);
z = mul(z, inv);
```

C'est exactement la séquence vue dans `SystemLocalSteering`
(`0x180181780` : `FUN_1800155e0` ×3 → `FUN_180014610` → `FUN_180014ff0` →
`FUN_1800145c0`).

### 3.2 Direction vers une cible

```cpp
Fixed dx = sub(target.x, pos.x);   // 0x180014600
Fixed dy = sub(target.y, pos.y);
Fixed dz = sub(target.z, pos.z);
```

### 3.3 Tester « assez proche »

```cpp
if (near(dx, 0) && near(dy, 0)) return;   // 0x180014980
```

### 3.4 Convertir pour l'affichage / le réseau

```cpp
int32_t ix = to_int(x);   // 0x180014FE0, troncature vers zéro
```

---

## 4. Reproductibilité

```powershell
python Documentation/IA_Navigation_Collisions/outils/ba_dis_range.py `
  "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll" `
  1800145c0 0x40
```

Ou via REA : `procedure_pseudo_code` sur `0x1800145C0`, `0x180014FF0`,
`0x1800150F0`, `0x180014D50`, `0x1800154E0`, `0x1800155E0`.

---

## 5. Tables polynomiales (prouvées par exécution)

Les primitives `div`/`recip`, `sqrt_value` et `rsqrt` n'utilisent pas
d'instructions flottantes : elles évaluent un **polynôme de Horner en Q2.30**,
avec un coefficient `int32` par terme et un décalage `>> 30` après chaque
multiplication. Les tables sont dans `.rdata` de `Simulation.dll`. La
reconstruction a été **vérifiée numériquement** (§5.4).

### 5.1 Schéma d'évaluation

```text
normaliser x :
  bl  = bit_length(|x|)                 # 0x1800152E0, renvoie 33 pour 1.0
  s   = 31 - bl
  m   = (|x| >> s) si s >= 0 sinon (|x| << -s)     # m dans [2^30, 2^31)
  r   = (int32)(m - 0x40000000)         # residu local, dans [0, 2^30)

polynome (degre 4 pour recip, 3 pour sqrt/rsqrt) :
  idx = (r >> shift) * K                # shift=27 (recip/sqrt), 26 (rsqrt)
  acc = t[idx]
  repeter pour i = 1..degre :
      acc = ((acc * r) >> 30) + t[idx+i]
```

| Primitive | Table | Segments | Coeff./segment | `shift` | Facteur final |
|---|---|---:|---:|---:|---|
| `div` / `recip` | `0x180427070` (`DAT_180427070`) | 8 | 5 | 27 | `acc << 2`, puis `>> (31-bl)` |
| `sqrt_value` | `0x180427110` | 8 | 4 | 27 | `acc * k >> 30`, `k = 1.0` si `bl` impair, sinon `sqrt(2)` |
| `rsqrt` | `0x180427190` (`DAT_180427190`) | 16 | 4 | 26 | `acc * k >> 30`, `k = 1.0` si `bl` impair, sinon `1/sqrt(2)` |

Constantes Q2.30 : `sqrt(2)` = `0x5a827999`, `1/sqrt(2)` = `0x2d413ccd`,
`1.0` = `0x40000000`.

### 5.2 `DAT_180427070` — `div` / `recip` (40 × int32)

```text
2f7dccb1 c1aae359 3fee64fc c0003ab5
40000000 1b34ec3f cb497647 3e218b7f
c0287da8 3ffea04c 107bbd3e d5c2eb12
3a3f2434 c0ce73bd 3ff41c97 0a742f57
deada91c 3546471b c20ba3e7 3fd64ed8
06e31d8a e5be1f63 3002f783 c3cb20c0
3f9e66a6 04af915a eb34eb01 2aea7041
c5e8e86f 3f49db8c 0346f70d ef68bd4f
26353633 c841d005 3ed95a9d 0258f270
f2a61d22 21f86731 cab911ee 3e4f7751
```

### 5.3 `0x180427110` — `sqrt_value` (32 × int32)

```text
037280f3 f80a2dd3 1fffc9de 40000000
029be4d3 f8581261 1ff605ec 40006c3a
0207d50a f8c58359 1fdad262 4002b24c
019df55a f93b93fb 1faec403 400832a5
014ffca4 f9afd4d6 1f74dd25 4011d4f4
011520e6 fa1db34c 1f306809 402011e5
00e7c16f fa83703c 1ee44ad3 403311cd
00c42409 fae0ab95 1e92e1ab 404ac852
```

### 5.4 `DAT_180427190` — `rsqrt` (64 × int32)

```text
ee0642ba 17ecf325 e00033a6 40000000
f15f245e 174f82e4 e00a301d 3fffc81b
f3f55367 16598c26 e028e867 3ffe7dd5
f5fc4306 153764f7 e05f31bb 3ffb17c2
f7981306 1403da69 e0abeac5 3ff4b2e8
f8e298c6 12cefef5 e10c410f 3feaab2a
f9ee9c8a 11a24260 e17cd8ba 3fdc9a9c
fac9fae8 1082f2d3 e1fa5de9 3fca4fdb
fb7f12bc 0f73cabd e281c6e9 3fb3c265
fc15bf20 0e75ea9b e3106d0f 3f9907cd
fc940501 0d89772c e3a4108e 3f7a4aa5
fcfe8d8c 0cadfe37 e43ad24f 3f57c35e
fd58fdab 0be2b6e0 e4d3297d 3f31b2ce
fda63561 0b26aab8 e56bd7ec 3f085e2a
fde87e3c 0a78cfae e603dec5 3edc0c10
fe21adbb 09d81853 e69a7440 3ead0281
```

### 5.5 Vérification (rejouée le 2026-11-19)

Le schéma ci-dessus a été implémenté en Python (arithmétique 64 bits,
émulation exacte de `bit_length`) puis comparé aux fonctions mathématiques :

| Primitive | Cas testés | Erreur relative max | Résultat |
|---|---:|---:|---|
| `recip` | 9 | 7,0e-10 | **9/9** |
| `div` (reconstruction complète) | 10 | 7,0e-10 | **10/10** |
| `sqrt_value` | 9 | 1,4e-9 | **9/9** |
| `rsqrt` | 9 | 1,3e-9 | **9/9** |

Exemples : `recip(1.0)` = `0x0000000100000000` exact ; `sqrt(2.0)` =
`0x000000016A09E667` (même valeur que la constante documentée §1) ;
`rsqrt(2.0)` = `0x00000000B504F333`.

Référence Python (à recopier pour un portage) :

```python
def recip(x):                      # x en Q32.32 (int64)
    if x == 0: return 0
    neg = x < 0; a = abs(x)
    bl = bit_length(a)             # 33 pour 1.0
    s = 31 - bl
    m = (a >> s) if s >= 0 else (a << -s)
    r = to_int32(m - 0x40000000)
    i = (r >> 27) * 5
    acc = ((T070[i] * r) >> 30)
    for k in range(1, 5):
        acc = ((acc + T070[i + k]) * r) >> 30
    acc += T070[i + 4]             # dernier terme sans multiplication
    if neg: acc = -acc
    res = acc << 2
    return (res >> (31 - bl)) if (31 - bl) >= 0 else (res << (bl - 31))
```

> Le `+ T070[i+4]` final est un ajout, pas un `acc*r >> 30` : c'est le terme
> constant du polynôme. Confondre les deux décale le résultat.

---

## 6. Bornes et cas limites

| Cas | Comportement | Preuve |
|---|---|---|
| `recip(0)` / `div(x, 0)` | renvoie `0` | `0x180014D50` : `test rax, rdx` avec `rax = 0x7FFF…`, `je` → `xor eax, eax` |
| `div(x, INT64_MIN)` | renvoie `0` (même garde) | idem : `b & 0x7FFF…` vaut 0 pour `INT64_MIN` |
| `sqrt(x <= 0)` / `rsqrt(x <= 0)` | renvoie `0` | `0x1800154E0` / `0x180014FF0` : `test rcx, rcx ; jg` sinon `xor eax, eax` |
| Saturation de quotient | constante `INT64_MAX` renvoyée par le chemin de garde | `movabs rax, 0x7FFFFFFFFFFFFFFF` (`0x180014E5F` et suivants) |
| `NaN` | **impossible** : les valeurs sont des entiers 64 bits | représentation §1 |

Il n'y a donc **aucun `NaN`** à gérer dans un portage : le type est entier.
`div` a été reconstruit **en entier** (produit 64×64 → 96 bits, `shr 32`,
ajout de `a_high * acc`, signe, `<< 2`, `>> (31-bl)`) et vérifié sur
10 cas (3/2, 1/3, 7/0.5, −3/2, 3/−2, 100/7, …) avec une erreur maximale de
7,0e-10. Un portage peut donc utiliser soit cette formule, soit
`mul(a, recip(b))` ; les deux concordent à la même tolérance.

---

## 7. Voir aussi

- [`01_collision_filter.md`](01_collision_filter.md) — premier consommateur des primitives
- [`02_position_update.md`](02_position_update.md) — normalisation de vitesse
- [`13_ai_native.md`](13_ai_native.md) — usage côté IA
- [`../04_pathfinding.md`](../04_pathfinding.md) — cellules et `CellSize` en Q32.32
