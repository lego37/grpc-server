# 07 — Dépendances et flux

**Rôle** : dépendances des types fixed-point/maths et du chargeur FTS.

---

## 1. Dépendances

```text
System (int, long, IComparable, IEquatable, Exception, IntPtr)
      ▲
UnityEngine (MonoBehaviour, Attribute, FieldInfo, DllImport)
      ▲
RGame.FMath (FixMath + FixPointCS) : 12 types
RGame.FTS (5 types)
      ▲
GameTimeConversion (RGame.Util, Uncapped) — temps fixed64
Simulation / AI (plugins natifs chargés par FTS)
```

| Type | Dépend de | Utilisé par |
|---|---|---|
| `F32`/`F64` | `Raw` int/long | `F32Vec*`, `F64Vec*`, `F64Quat` |
| `F32Vec*`/`F64Vec*` | `F32`/`F64` | maths déterministes |
| `F64Quat` | `F64`, `F64Vec3` | rotations |
| `Fixed32`/`Fixed64` | — (statique) | API bas niveau |
| `FixedUtil` | tables LUT statiques | `Fixed32`/`Fixed64` |
| `NativePluginLoader` | `SystemLibrary`, `PluginAttr`, `PluginFunctionAttr` | boot (Simulation/aiprogram) |
| `GameTimeConversion` | fixed64 | `Simulation`, `GamePb` |

## 2. Flux mathématique

```text
float/double (rendu)
   -> F32.FromFloat / F64.FromDouble      (entrée)
   -> opérations fixes (+, *, /, Sqrt, Atan2, ...)
   -> F32.Float / F64.Double              (sortie rendu)
```

## 3. Flux plugins natifs

```text
Boot (RGameInit)
  -> NativePluginLoader.LoadByPluginClassType(Type)   0x3B79CA70
     -> LoadAll()
        -> SystemLibrary.LoadLibrary(name + ".dll")
        -> SystemLibrary.GetProcAddress(handle, fn)
        -> champ rempli (delegate)
```

## 4. Voir aussi

- [`01_representation.md`](01_representation.md)
- [`06_ftes_native_plugins.md`](06_ftes_native_plugins.md)