# fonctions/01 — `FogOfWarManager.Init`

**Rôle** : prouver l'initialisation du Fog of War.
**État** : **complet**.

---

## 1. Signature

`Init(Simulation simulation, UnitManager unitManager, MapManager mapManager,
SignalRouter signalRouter, PresentationComponentBuffers presentationComponentBuffers)`
— `0x183D9E680` (taille max 0x8A0).

## 2. Séquence prouvée

| Étape | Preuve |
|---|---|
| garde du compute shader | `0x186AB1AD0` : `"Visibility compute shader missing on FogOfWarManager"` + `Debug.LogError` (`0x18502F710`) |
| renderer | `TypeInfo:VisibilityRendererCompute` (`0x186AB1AB8`) |
| blur | `TypeInfo:Blur` (`0x186AB1F20`) |
| game events | `add_GameCreatedEvent` (`0x183E5FA90`), `add_GameCompletedEvent` (`0x183E5FF50`), `add_SimulationShutdownEvent` (`0x183E60230`) |
| unités | `add_UnitsInitialized` (`0x183C04930`), `add_UnitsReleased` (`0x183C04EF0`) |
| signaux | `Action<LocalArmyChangedSignal>` (`0x186AF3898`), `Action<MapLoadedSignal>` (`0x186AED620`), `Action<RefreshFogOfWarModeSignal>` (`0x186AB1F00`) |
| settings | `VariableRegister.get_Instance()` (`0x183B0A670`) puis `set_UseOverlayFog` (`0x183D9E440`) / `set_UseVolumetricFog` (`0x183D9E540`) |

## 3. Réimplémentation

```csharp
public void Init(Simulation sim, UnitManager um, MapManager mm,
                 SignalRouter router, PresentationComponentBuffers buffers)
{
    _simulation = sim; _unitManager = um; _mapManager = mm;
    _presentationComponentBuffers = buffers;

    if (_visibilityComputeShader == null)
    {
        Debug.LogError("Visibility compute shader missing on FogOfWarManager");
        return;
    }
    _renderer = new VisibilityRendererCompute(_visibilityComputeShader);
    _blur = new Blur(_blurMaterial);

    GameEvents.GameCreated += SimEvent_GameCreated;
    GameEvents.GameCompleted += SimEvent_GameCompleted;
    GameEvents.SimulationShutdown += SimEvent_SimulationShutdown;
    um.UnitsInitialized += UnitManager_UnitsInitialized;
    um.UnitsReleased += UnitManager_UnitsReleased;
    router.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged);
    router.Subscribe<MapLoadedSignal>(MapManager_OnLoadMap);
    router.Subscribe<RefreshFogOfWarModeSignal>(RefreshMode);

    UseOverlayFog = VariableRegister.Instance.OverlayFogEnabled;
    UseVolumetricFog = VariableRegister.Instance.VolumetricFogEnabled;
}
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| renderer + blur créés | prouvé | `0x183D9E680` |
| abonnements | prouvé | adresses ci-dessus |
| compute shader requis | prouvé | `0x186AB1AD0` |

**État** : complet.

---

## 5. Voir aussi

- [`../09_fogofwar_manager.md`](../09_fogofwar_manager.md)
- [`../services/01_fogofwar_manager.md`](../services/01_fogofwar_manager.md)