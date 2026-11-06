# 03 — `InstancedVFXSystem`

**Rôle** : comportement par méthode du système de VFX instanciés GPU.

| Méthode | VA |
|---|---|
| `InstancedVFXSystem..ctor` | `0x183C28130` |
| `LateUpdate` | `0x183C2AA70` |
| `ExecuteRootedVFXSignal` | `0x183C29BF0` |
| `OnRootedVFXEvent` | `0x183C2CD70` |
| `OnLooseVFXEvent` | `0x183C2CED0` |
| `OnPrewarmVFXEvent` | `0x183C2CFB0` |
| `GetEffectInstance` | `0x183C2CFD0` |
| `UpdateVFXPlayRate` | `0x183C2D590` |

---

## 1. `InstancedVFXSystem..ctor` — `0x183C28130`

```text
ctor(deps):
    _presentationTime     = deps.PresentationTime
    _simulation           = deps.Simulation
    _visualEffectPool     = deps.VisualEffectPool
    _eventHandlerManager  = deps.EventHandleManager
    _presentationBuffers  = deps.PresentationComponentBuffers
    initialiser listes/maps
    subscribe RootedVFXSignal        -> OnRootedVFXEvent
    subscribe LooseVFXSignal         -> OnLooseVFXEvent
    subscribe PrewarmVFXSignal       -> OnPrewarmVFXEvent
    subscribe ClearRootedVFXSignal   -> OnClearVFXEvent
    subscribe GameSpeedChangedSignal -> OnGameSpeedChanged
```

## 2. `OnRootedVFXEvent` / `OnLooseVFXEvent` / `OnPrewarmVFXEvent`

```text
OnRootedVFXEvent(signal):  _rootedSignals.Add(signal) (ou _delayedRootSignals si Delay > 0)
OnLooseVFXEvent(signal):   _looseSignals.Add(signal)
OnPrewarmVFXEvent(signal): GetEffectInstance(signal.VFX)
OnClearVFXEvent(signal):   _activeClearSignals.Add(signal)
```

## 3. `LateUpdate` — `0x183C2AA70`

```text
LateUpdate():
    UpdateVFXPlayRate()
    pour chaque (signal, delay) de _delayedRootSignals: ExecuteRootedVFXSignal(signal, delay)
    pour chaque RootedVFXSignal:   ExecuteRootedVFXSignal(signal, null)
    pour chaque LooseVFXSignal:    SetFloat/SetInt/Play(VFXEventAttribute)
    update binders:
        VFXAttachBinder.SetPositionDirectionFade(i, pos, fwd, moving, fade)
        VFXEndpointAttachBinder.SetEndpoint(i, endpoint)
        SetInvalid(i) pour slots libres
```

## 4. `ExecuteRootedVFXSignal` — `0x183C29BF0`

```text
effect = GetEffectInstance(signal.VFX)
if signal.Direction.HasValue: effect.Event.SetVector3(DirectionID, direction)
if signal.Speed.HasValue:     effect.Event.SetFloat(VelocityID, speed)
if signal.Lifetime.HasValue:  effect.Event.SetFloat(LifetimeID, lifetime)
effect.Event.SetVector3(PositionID, signal.Root.position)
effect.Instance.Value.Play(effect.Event)
```

## 5. `GetEffectInstance` — `0x183C2CFD0`

Retourne (ou crée) l'`EffectInstance` d'un `VisualEffect` :
`{ PoolObject<VisualEffect> Instance, VFXEventAttribute Event, AttachID, EndpointAttachID }`.

## 6. `VFXAttachBinder`

```text
SetPositionDirectionFade(i, position, forward, moving, fade):
    _data[i] = { Position, Forward, Moving = moving?1:0, Valid = 1, FadeFactor = fade }
    _dirty = true

SetInvalid(i): _data[i].Valid = 0
UpdateBinding(vfx):
    _buffer.SetData(_data)
    vfx.SetGraphicsBuffer(BufferProperty, _buffer)
```

## 7. Pièges

| Piège | Réalité |
|---|---|
| `_bufferSize` < instances | index hors borne |
| `SetInvalid` oublié | slots fantômes |
| `Play` appelé deux fois | double émission |
| > 2048 signaux | buffers sous-dimensionnés |
| ignorer `GameSpeedChangedSignal` | timings faux |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C28130 0x183C2AA70 0x183C29BF0 0x183C2CFD0
```

Voir aussi : [../05_instanced_vfx_et_binders.md](../05_instanced_vfx_et_binders.md).