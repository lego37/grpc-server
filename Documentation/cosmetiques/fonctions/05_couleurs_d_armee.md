# 05 — Couleurs d'armée

**Rôle** : comportement d'`ArmyColorsManager` et de l'application aux objets de
la carte.

Vue d'ensemble : [`../07_couleurs_d_armee.md`](../07_couleurs_d_armee.md).

---

## 1. `ArmyColorsManager.Init` — VA `0x183E57F70`

```csharp
public void Init(IGameDependenciesProvider deps)
{
    _signalRouter = deps.SignalRouter;
    _simulation = deps.Simulation;
    _staticData = deps.StaticGameData;
    _unitManager = deps.UnitManager;
    _clientConfig = deps.ClientGlobalConfig;

    _signalRouter.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged);
    _simulation.GameCreatedEvent += Simulation_GameCreated;
}
```

---

## 2. `SetArmyColorCosmetic` — VA `0x183E59320`

```text
item = StaticTables.GetElement<CosmeticItem>(key)
colors = item.Definition.ArmyColors
_cosmeticArmyColorsKeys[armyId] = key
pour chaque IArmyColorsHandler : handler.SetCosmeticArmyColors(key)
```

```csharp
private void SetArmyColorCosmetic(uint armyId, IntKey<CosmeticItem> key)
{
    _cosmeticArmyColorsKeys[armyId] = key;
    var colors = StaticTables.GetElement<CosmeticItem>(key).Definition.ArmyColors;

    foreach (var handler in _unitManager.GetArmyColorsHandlers(armyId))
        handler.SetCosmeticArmyColors(key);
}
```

**Piège** : `key` peut être `default` (0) ; dans ce cas `Definition` est null et
il faut retomber sur la couleur de faction.

---

## 3. `UpdatePlayerArmyColorCosmetic` — VA `0x183E59160`

```csharp
public void UpdatePlayerArmyColorCosmetic(SimPlayer player)
{
    var key = CosmeticAssetExtensions
        .FindCosmeticItems(armyColorLabelFilter, player.CosmeticItems)
        .FirstOrDefault()?.Key ?? default;

    SetArmyColorCosmetic(player.ArmyId, key);
}
```

---

## 4. Accesseurs

| Méthode | VA | Comportement |
|---|---:|---|
| `GetCosmeticArmyColorsKey(armyId)` | `0x183E582E0` | lit `_cosmeticArmyColorsKeys` |
| `GetHealthbarColor(armyId)` | `0x183E58390` | `GetPerspectiveArmyColors(armyId).HealthbarColor` |
| `GetArmyMinimapColors(armyId)` | `0x183E58490` | `.MinimapColors` |
| `GetTechProgressColor()` | `0x183E58580` | `AllArmyColors.TechProgressColorAllPerspective` |
| `GetPerspectiveArmyColors(armyId)` | `0x183E585B0` | `AllArmyColors.GetPerspectiveArmyColors(...)` |
| `OverrideArmyColorCosmetic(armyId, key)` | `0x183E592E0` | force une couleur (debug) |

```csharp
public PerspectiveArmyColors GetPerspectiveArmyColors(uint armyId)
    => _perspectiveArmyColors[armyId];
```

---

## 5. `MapArmyColors.UpdateArmyColors` — VA `0x183E59320` (appelant)

```csharp
public void UpdateArmyColors(CosmeticArmyColors armyColors)
{
    if (armyColors == null) return;
    UpdateRenderers(armyColors);
    UpdateLights(armyColors);
    UpdateVisualEffects(armyColors);
}
```

| Méthode | Rôle |
|---|---|
| `UpdateRenderers` | écrit `ShaderColorPropertyName` sur chaque `Renderer` |
| `UpdateLights` | applique aux `LightCollection` |
| `UpdateVisualEffects` | envoie la couleur aux `VisualEffect` |

```csharp
private void UpdateRenderers(CosmeticArmyColors colors)
{
    var c = colors.UIColor;
    foreach (var r in _renderers)
    foreach (var p in colors.ShaderParams)
        if (r.sharedMaterial.HasProperty(p.Name))
            r.sharedMaterial.SetColor(p.Name, p.Color);
}
```

---

## 6. `LightArmyColorComponent`

```csharp
[RequireComponent(typeof(Light))]
public class LightArmyColorComponent : MonoBehaviour, IArmyColorsHandler
{
    private Light _light;
    private Color _prefabColor;

    public void SetCosmeticArmyColors(IntKey<CosmeticItem> key)
    {
        var colors = StaticTables.GetElement<CosmeticItem>(key).Definition.ArmyColors;
        _light.color = colors != null ? colors.UIColor : _prefabColor;
    }
}
```

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| `key = 0` | couleur de faction |
| `ArmyColors = null` | garder `_prefabColor` |
| matériau partagé | utiliser une instance |
| appliquer avant `GameCreated` | pas d'armée |
| `UIColor` pour le 3D | `ShaderParams` |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E57F70 0x183E59320 0x183E59160 0x183E585B0
```

Voir aussi : `../07_couleurs_d_armee.md`.