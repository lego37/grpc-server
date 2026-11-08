# 06 — Chargeur de plugins natifs (`FTS`)

**Rôle** : décrire `FTS` (Fast Native Plugin System) — chargement de DLL natives.

---

## 1. `NativePluginLoader`

`MonoBehaviour, ISerializationCallbackReceiver`.

| Offset | Champ |
|---:|---|
| `0x0` (static) | `_singleton` (`NativePluginLoader`) |
| `0x0` (const) | `EXT = ".dll"` |
| `0x20` | `_loadedPlugins` (`Dictionary<string, IntPtr>`) |
| `0x28` | `_loadedFields` (`List<FieldInfo>`) |

Méthodes : `LoadAll()`, `UnloadAll()`, `ApplicationQuit()`,
`OnAfterDeserialize()`, `OnBeforeSerialize()`.

```text
LoadAll :
  1. parcourt les champs marqués [Plugin] / [PluginFunction]
  2. LoadLibrary(pluginName + ".dll")   (via SystemLibrary)
  3. GetProcAddress(handle, functionName)
  4. stocke le pointeur dans le champ (delegate / IntPtr)
UnloadAll : FreeLibrary sur chaque handle
```

## 2. `PluginAttr`

```csharp
[AttributeUsage(...)]
public class PluginAttr : Attribute
{
    public string PluginName { get; }   // 0x10
}
```

Marque un champ comme **handle de plugin** (nom de la DLL sans `.dll`).

## 3. `PluginFunctionAttr`

```csharp
public class PluginFunctionAttr : Attribute
{
    public string FunctionName { get; }  // 0x10
}
```

Marque un champ comme **pointeur de fonction** exportée par la DLL.

## 4. `SystemLibrary`

`internal static class SystemLibrary` — appels P/Invoke vers l'OS :

| Méthode | Rôle |
|---|---|
| `LoadLibrary(string)` | charge une DLL, renvoie `IntPtr` |
| `GetProcAddress(IntPtr, string)` | résout un symbole exporté |
| `FreeLibrary(IntPtr)` | décharge |
| `GetLastError()` | code d'erreur OS |

Toutes marquées
`[DefaultDllImportSearchPaths(DllImportSearchPath.SafeDirectories)]` : la
recherche est restreinte aux répertoires sûrs.

## 5. `NativePluginLoadException`

`Exception` avec trois constructeurs (`()`, `(string)`, `(string, Exception)`).
Levée quand un plugin ou un symbole est introuvable.

## 6. Où c'est utilisé

`NativePluginLoader.LoadByPluginClassType(Type)` (`0x3B79CA70`) charge les
plugins `Simulation` / `aiprogram` au boot (voir
[`../RGame/fonctions/01_boot_et_init.md`](../RGame/fonctions/01_boot_et_init.md)).

## 7. Réimplémentation

```csharp
public class PluginAttr : Attribute
{
    public string PluginName { get; }
    public PluginAttr(string name) => PluginName = name;
}

public class PluginFunctionAttr : Attribute
{
    public string FunctionName { get; }
    public PluginFunctionAttr(string name) => FunctionName = name;
}

public void LoadAll()
{
    foreach (var field in GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
    {
        var plug = field.GetCustomAttribute<PluginAttr>();
        if (plug != null)
        {
            var h = SystemLibrary.LoadLibrary(plug.PluginName + ".dll");
            if (h == IntPtr.Zero) throw new NativePluginLoadException(plug.PluginName);
            field.SetValue(this, h);
        }
    }
}
```

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fixed_api.u8.txt` |
| `SystemLibrary` P/Invoke | prouvé | `SystemLibrary.cs` |
| `NativePluginLoader.LoadByPluginClassType` | prouvé | `0x3B79CA70` |

**État** : complet.

---

## 9. Voir aussi

- [`services/02_fixpointcs_et_fts.md`](services/02_fixpointcs_et_fts.md)
- [`../RGame/fonctions/01_boot_et_init.md`](../RGame/fonctions/01_boot_et_init.md)