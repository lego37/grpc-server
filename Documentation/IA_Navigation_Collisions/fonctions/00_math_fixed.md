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

## 5. Ce qui n'est **pas** prouvé

| Point | Statut | Raison |
|---|---|---|
| Tables polynomiales exactes (`DAT_180427070`, `DAT_180427190`) | **lu** mais non recopié | 5 coefficients par segment ; les primitives ci-dessus suffisent pour réécrire |
| Comportement sur `NaN`/overflow | **non testé** | les valeurs de jeu restent dans la plage Q32.32 |
| Arrondi exact de `div` | **prouvé par formule**, pas testé au bit | utiliser `mul(a, recip(b))` pour un portage fidèle |

Ces points n'empêchent pas d'écrire du code : les primitives ont une sémantique
mathématique standard et les recettes ci-dessus reproduisent les séquences
observées.