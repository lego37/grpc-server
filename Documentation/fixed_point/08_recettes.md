# 08 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _fixed_types.py                        # 17 types -> _fixed_types.txt
python -u _fixed_extract.py > _fixed_api.txt
```

## 2. Reproduire un nombre Q16.16

```csharp
int one  = 1 << 16;             // 65536
int pi   = 205887;              // Fixed32.Pi
int half = 32768;               // Fixed32.Half

static float ToFloat(int raw) => raw / 65536f;
static int   FromFloat(float v) => (int)(v * 65536f + (v >= 0 ? 0.5f : -0.5f));
```

## 3. Reproduire un nombre Q32.32

```csharp
long one = 1L << 32;            // 4294967296
long pi  = 13493037705L;        // Fixed64.Pi

static double ToDouble(long raw) => raw / 4294967296.0;
static long   FromDouble(double v) => (long)(v * 4294967296.0);
```

## 4. Multiplication fixe (sans overflow)

```csharp
// Q16.16 : produit 64 bits puis décalage
static int Mul(int a, int b) => (int)(((long)a * b) >> 16);
// Q32.32 : utiliser MulHigh / 128 bits côté Fixed64
static long Mul64(long a, long b) => (long)(((Int128)a * b) >> 32);
```

## 5. Conversion de temps de simulation

```csharp
long fixedTime = GameTimeConversion.FloatTimeToFixed64Time(seconds);  // 0x183AFE3F0
float seconds  = GameTimeConversion.ToFloat(fixedTime);              // inverse
```

## 6. Charger un plugin natif

```csharp
// champ marqué :
[Plugin("Simulation")] public IntPtr simHandle;
[PluginFunction("SimulationCreate")] public IntPtr simCreate;

// au boot :
nativePluginLoader.LoadAll();
```

## 7. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _fixed_types.txt   # 17, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py
```

---

## 8. Voir aussi

- [`10_verifications.md`](10_verifications.md)
- [`04_conversions.md`](04_conversions.md)