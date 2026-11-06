# 02 — `VisualEffectManager`

**Rôle** : comportement par méthode du manager de VFX (pool, lecture,
recyclage).

| Méthode | VA |
|---|---|
| `Init` | `0x183C0DCC0` |
| `PlayGlobalVisualEffect(vfx, owner, attach, onComplete)` | `0x183C0E280` |
| `PlayGlobalVisualEffect(vfx, pos, rot, colors, attach, stays, onComplete)` | `0x183C0E4B0` |
| `PlayVisualEffectInstance` | `0x183C0E800` |
| `PlayLocalVisualEffect` | `0x183C0FBA0` |
| `ReclaimVisualEffects` | `0x183C0E090` |
| `AssignArmyColors` | `0x183C0FC80` |
| `ActiveVisualEffect.IsFinished` | `0x183C0D740` |
| `ActiveVisualEffect.Release` | `0x183C0DB50` |

---

## 1. `Init` — `0x183C0DCC0`

```text
Init(deps):
    _visualEffectPool             = deps[...]
    _clientGlobalConfigDefinition = deps[...]
    _gameServerIntegration        = deps[...]
    _pendingReclaimList.Clear()
    _visualEffectHandle.Clear()
    KillCoroutine(_processUpdateHandle)
    _processUpdateHandle = Timing.RunCoroutine(ProcessUpdate())
```

## 2. `PlayGlobalVisualEffect` (monde) — `0x183C0E4B0`

```text
pooled = _visualEffectPool.Take(vfx)
active = UnsafeGenericPool<ActiveVisualEffect>.Get()
handleId = _handleIdGenerator++
active.Init(pooled, handleId, onComplete)
PlayVisualEffectInstance(active, position, rotation, colors, attachTo, stays)
_visualEffectHandle[handleId] = active
return handleId
```

## 3. `PlayVisualEffectInstance` — `0x183C0E800`

```text
AssignArmyColors(vfx, colors)
vfx.transform.SetParent(attachTo, worldPositionStays)
vfx.transform.SetPositionAndRotation(position, rotation)
vfx.Play()
```

## 4. `PlayLocalVisualEffect` — `0x183C0FBA0`

```text
AssignArmyColors(vfx, colors)
vfx.Play()
```

## 5. `ReclaimVisualEffects` — `0x183C0E090`

```text
pour i de _pendingReclaimList.Count-1 à 0:
    active = _pendingReclaimList[i]
    if active.IsFinished():
        _visualEffectHandle.Remove(active.HandleId)
        active.Release()
        _pendingReclaimList.RemoveAt(i)
```

## 6. `AssignArmyColors` — `0x183C0FC80`

Applique les couleurs d'armée (`CosmeticArmyColors`) au `VisualEffect` et à ses
`Renderer`.

## 7. `ActiveVisualEffect`

```text
IsFinished():  VisualEffect.aliveParticleCount == 0 && time écoulé
Release():     PoolObject rendu au pool ; ActiveVisualEffect à UnsafeGenericPool
Complete():    _onComplete?.Invoke()
```

## 8. Pièges

| Piège | Réalité |
|---|---|
| libérer sans `Release` | fuite |
| `IsFinished` = durée fixe | dépend de `aliveParticleCount` |
| `PlayLocalVisualEffect` crée un handle | non |
| `PlayGlobalVisualEffect` = blocking | non, renvoie un handle |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C0DCC0 0x183C0E4B0 0x183C0E800 0x183C0FBA0
python -u il2cpp_disasm.py 0x183C0E090 0x183C0FC80 0x183C0D740 0x183C0DB50
```

Voir aussi : [../04_visual_effect_manager_et_pool.md](../04_visual_effect_manager_et_pool.md).