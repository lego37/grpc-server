# 07 — Couleurs d'armée

**Rôle** : documenter la chaîne des couleurs d'armée : données (`AllArmyColors`,
`CosmeticArmyColors`), résolution (`ArmyColorsManager`), application aux
renderers/lumières/VFX de la carte (`MapArmyColors`), et usage dans l'UI.

Preuves : `0x183E57F70`, `0x183E582E0`, `0x183E58390`, `0x183E58490`,
`0x183E58580`, `0x183E585B0`, `0x183E58820`, `0x183E588A0`, `0x183E59160`,
`0x183E592E0`, `0x183E59320`.

---

## 1. Données

### 1.1 `AllArmyColors` (`UIPerspectiveArmyColors.asset`)

```csharp
[CreateAssetMenu(fileName = "AllArmyColors", menuName = "Scriptable Objects/All Army Colors")]
public class AllArmyColors : ScriptableObject
{
    public PerspectiveArmyColors SelfPerspectiveColors;                 // +0x18
    public PerspectiveArmyColors[] AllyPerspectiveColors;               // +0x20
    public EnemyAlliancePerspectiveColors[] EnemyPerspectiveColors;     // +0x28
    public Color TechProgressColorAllPerspective;                       // +0x30
    public PerspectiveArmyColors GetPerspectiveArmyColors(
        uint armyId, uint allianceId, uint localArmyId, uint localAllianceId,
        IReadOnlyList<List<uint>> allianceArmys);
}
```

Asset réel : `UIPerspectiveArmyColors.asset` (GUID `a5a6a27c…`), référencé par
`ClientGlobalConfigDefinition.AllArmyColors`.

### 1.2 `PerspectiveArmyColors`

```csharp
public class PerspectiveArmyColors : ScriptableObject
{
    public ArmyMinimapColors MinimapColors;   // +0x18
    public Color HealthbarColor;              // +0x20
    public Color PlayerNameColor;             // +0x30
}
```

### 1.3 `CosmeticArmyColors`

```csharp
[CreateAssetMenu(fileName = "CosmeticArmyColors", menuName = "Scriptable Objects/CosmeticArmyColors")]
public class CosmeticArmyColors : ScriptableObject
{
    public Color UIColor;                  // +0x18
    public ShaderParam[] ShaderParams;     // +0x28
}
```

`ShaderParam` porte un nom de propriété et une valeur (couleur/flottant) appliquée
aux matériaux d'unité (couleur d'armée, émissif, etc.).

> Le cosmétique `ArmyColor` (slot 5) porte un `CosmeticItemArmyColorsReference`
> qui pointe un `CosmeticArmyColors`. Voir
> `Cosmetic_Army_001_Default.asset` (GUID `2df00d44…`).

---

## 2. `ArmyColorsManager`

```csharp
public class ArmyColorsManager
{
    private SignalRouter _signalRouter;                     // +0x10
    private Simulation _simulation;                         // +0x18
    private ClientGlobalConfigDefinition _clientConfig;     // +0x20
    private StaticGameData _staticData;                     // +0x28
    private UnitManager _unitManager;                       // +0x30
    private SparseDataSet<PerspectiveArmyColors> _perspectiveArmyColors; // +0x38
    private IntKey<CosmeticItem>[] _cosmeticArmyColorsKeys; // +0x40
    private bool[] _cosmeticArmyColorsOverrideFlags;        // +0x48
}
```

### 2.1 `Init(IGameDependenciesProvider)` — VA `0x183E57F70`

**Algorithme prouvé** :

```text
récupérer SignalRouter, Simulation, StaticGameData, UnitManager, ClientGlobalConfig
_signalRouter.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged)
_simulation.GameCreatedEvent += Simulation_GameCreated
allouer _cosmeticArmyColorsKeys / _cosmeticArmyColorsOverrideFlags
```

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

### 2.2 `Simulation_GameCreated` — VA `0x183E588A0`

Au démarrage de partie, initialise `_cosmeticArmyColorsKeys` pour chaque armée
(valeur par défaut = couleur de faction) et applique.

### 2.3 `SetArmyColorCosmetic(uint armyId, IntKey<CosmeticItem>)` — VA `0x183E59320`

**Algorithme prouvé** :

```text
item = StaticTables.GetElement<CosmeticItem>(key)
colors = item.Definition.ArmyColors
_cosmeticArmyColorsKeys[armyId] = key
pour chaque IArmyColorsHandler de l'unité / de la carte :
    handler.SetCosmeticArmyColors(key)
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

### 2.4 `UpdatePlayerArmyColorCosmetic(SimPlayer player)` — VA `0x183E59160`

```text
si player n'a pas de cosmétiques : default
key = FindCosmeticItems(armyColorLabelFilter, player.CosmeticItems).FirstOrDefault()
SetArmyColorCosmetic(player.ArmyId, key)
```

### 2.5 Accesseurs

| Méthode | VA | Retour |
|---|---:|---|
| `GetCosmeticArmyColorsKey(armyId)` | `0x183E582E0` | `IntKey<CosmeticItem>` |
| `GetHealthbarColor(armyId)` | `0x183E58390` | `Color` |
| `GetArmyMinimapColors(armyId)` | `0x183E58490` | `ArmyMinimapColors` |
| `GetTechProgressColor()` | `0x183E58580` | `Color` |
| `GetPerspectiveArmyColors(armyId)` | `0x183E585B0` | `PerspectiveArmyColors` |
| `OverrideArmyColorCosmetic(armyId, key)` | `0x183E592E0` | force une couleur (debug) |

---

## 3. Application dans le monde

### 3.1 `IArmyColorsHandler`

```csharp
public interface IArmyColorsHandler
{
    void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColors);
}
```

### 3.2 `MapArmyColors`

```csharp
public class MapArmyColors : MonoBehaviour, IMapLocalArmyPerspective
{
    [SerializeField] private ArmySetupId _armyPosition;        // +0x20
    [SerializeField] private Renderer[] _renderers;            // +0x28
    [SerializeField] private LightCollection[] _lightCollections; // +0x30
    [SerializeField] private VisualEffect[] _visualEffects;    // +0x38
    public string ShaderColorPropertyName;

    public void UpdateArmyColors(CosmeticArmyColors armyColors);
}
```

`UpdateArmyColors` écrit `ShaderColorPropertyName` sur les `Renderer`, les
lumières (`LightCollection`) et les `VisualEffect`.

### 3.3 `LightArmyColorComponent`

```csharp
[RequireComponent(typeof(Light))]
public class LightArmyColorComponent : MonoBehaviour, IArmyColorsHandler
{
    private Light _light;            // +0x20
    private Color _prefabColor;      // +0x28
    public string ShaderColorPropertyName;
}
```

Applique la couleur d'armée à une `Light` (couleur du projecteur / halo).

### 3.4 `Unit.SetCosmeticArmyColors`

Voir [`../deck_unite/fonctions/06_pools_et_unite.md`](../deck_unite/fonctions/06_pools_et_unite.md) §10 :
applique aux `MaterialPropertyEffectComponent` et déclenche les événements de
couleur.

---

## 4. Flux en partie

```text
Simulation.GameCreated
  -> ArmyColorsManager.Simulation_GameCreated
       -> pour chaque armée : SetArmyColorCosmetic(armyId, couleur équipée)

LocalArmyChangedSignal
  -> ArmyColorsManager.OnLocalArmyChanged
       -> GetPerspectiveArmyColors(armyId) pour l'UI

Changement de cosmétique ArmyColor
  -> Cosmetics.Changed
  -> (menu) EditDeckVM.Render3DUnits / SelectArmyColorPreviewUnitVM
  -> (partie) si le joueur change en jeu : UpdatePlayerArmyColorCosmetic
```

---

## 5. Recette : appliquer une couleur d'armée

```csharp
public void ApplyArmyColor(uint armyId, IntKey<CosmeticItem> color)
{
    var def = StaticTables.GetElement<CosmeticItem>(color).Definition;
    var colors = def.ArmyColors;
    if (colors == null) return;

    foreach (var handler in GetComponentsInChildren<IArmyColorsHandler>(true))
        handler.SetCosmeticArmyColors(color);

    foreach (var map in GetComponentsInChildren<MapArmyColors>(true))
        map.UpdateArmyColors(colors);
}
```

### 5.1 Pour l'UI uniquement

Utiliser `CosmeticArmyColors.UIColor` pour teinter les éléments d'interface liés
à la couleur d'armée ; ne pas toucher aux matériaux 3D.

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| `CosmeticArmyColors` = un `Color` | c'est un `ScriptableObject` avec `ShaderParams` |
| appliquer `UIColor` aux matériaux 3D | `UIColor` est pour l'UI |
| oublier `MapArmyColors` | la carte garde les couleurs de faction |
| oublier `LightArmyColorComponent` | les lumières ne suivent pas |
| confondre couleur de faction et couleur cosmétique | `AllArmyColors` (perspective) vs `CosmeticArmyColors` |
| appliquer avant `GameCreated` | pas d'armée connue |
| partager `CosmeticArmyColors` et le modifier | mutant global |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E57F70 0x183E59320 0x183E59160
python -u il2cpp_disasm.py 0x183E582E0 0x183E58390 0x183E585B0
```

Voir aussi : [03](03_modele_de_donnees.md), [06](06_apercu_et_rendu.md),
`fonctions/05_couleurs_d_armee.md`.