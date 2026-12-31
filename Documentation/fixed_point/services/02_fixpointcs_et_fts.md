# services/02 — FixPointCS + FTS (8)

**Namespaces** : `FixPointCS` (3) + `FTS` (5). **État** : **complet**.
**Types** : 8.

## FixPointCS (3)

| Type | Genre | Rôle |
|---|---|---|
| `Fixed32` | static class | constantes Q16.16 + fonctions (`Abs`, `Sin`, `Atan2`, `Div`, `Sqrt`, ...) |
| `Fixed64` | static class | constantes Q32.32 + fonctions |
| `FixedUtil` | static class | approximations polynomiales/LUT (`*Poly*Lut*`, `Qmul29/30`) |

Constantes clés : `Fixed32.Shift=16`, `One=65536`, `Pi=205887`,
`E=178145` ; `Fixed64.Shift=32`, `One=4294967296`, `Pi=13493037705`,
`E=11674931555`.

## FTS (5)

| Type | Genre | Champs (offset) | Rôle |
|---|---|---|---|
| `NativePluginLoader` | `MonoBehaviour` | `_singleton`@static, `_loadedPlugins`@`0x20`, `_loadedFields`@`0x28` | charge les DLL |
| `PluginAttr` | `Attribute` | `PluginName`@`0x10` | nom de la DLL |
| `PluginFunctionAttr` | `Attribute` | `FunctionName`@`0x10` | nom du symbole |
| `SystemLibrary` | static class | — | `LoadLibrary`/`GetProcAddress`/`FreeLibrary`/`GetLastError` |
| `NativePluginLoadException` | `Exception` | — | erreur de chargement |

## Comportement prouvé

- `NativePluginLoader.LoadByPluginClassType` (`0x3B79CA70`), `LoadAll`, `UnloadAll`.
- `SystemLibrary` : P/Invoke `[DefaultDllImportSearchPaths(SafeDirectories)]`.
- `NativePluginLoadException` : 3 constructeurs.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| constantes | prouvé | `Fixed32.cs` / `Fixed64.cs` |
| `SystemLibrary` | prouvé | `SystemLibrary.cs` |
| `LoadByPluginClassType` | prouvé | `0x3B79CA70` |

**État** : complet.

---

## Voir aussi

- [`../03_fonctions_math.md`](../03_fonctions_math.md)
- [`../06_ftes_native_plugins.md`](../06_ftes_native_plugins.md)