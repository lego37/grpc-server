# 05 — Sprays, emotes et décalques

**Rôle** : comportement par méthode des VFX persistants (sprays) et des emotes.

| Méthode | VA |
|---|---|
| `SpraySystem.OnSpray` | `0x183C4DDC0` |
| `SpraySystem.GetSprayTemplate` | `0x183C4D8F0` |
| `SprayFadeController.ScheduleFadeAndRelease` | `0x183CCC3A0` |
| `SprayFadeController.CompleteRelease` | `0x183CCC0E0` |
| `EmoteSystem.TriggerEmote` | `0x183C22D20` |
| `GroundDecalController.Awake` | `0x183B1BD70` |

---

## 1. `SpraySystem.OnSpray` — `0x183C4DDC0`

```text
OnSpray(signal):
    player = _simulation.GetPlayer(signal.armyId)
    if player invalide:
        Debug.LogWarning("Invalid army ID encountered in SpraySystem...")
    template = GetSprayTemplate(player)
    obj = _gameObjectPool.Take(template)
    obj.transform.SetPositionAndRotation(signal.position, signal.rotation)
    fade = obj.GetComponent<SprayFadeController>()
    if fade == null:
        Debug.LogWarning("Spray without fade controller detected...")
        return
    fade.ScheduleFadeAndRelease(obj, () => _gameObjectPool.Release(obj))
    _existingSprays[armyId].Enqueue(fade)
    while _existingSprays[armyId].Count > _settings.MaxConcurrentSprayPerPlayer:
        _existingSprays[armyId].Dequeue().RemoveImmediately()
```

## 2. `SprayFadeController`

```text
ScheduleFadeAndRelease(poolObj, releaseAction):
    _poolObject = poolObj
    _releaseAction = releaseAction
    StartFade()

StartFade():
    _fadeCoroutine = Timing.RunCoroutine(FadeCoroutine())

FadeCoroutine():
    pousse NormalizedLifetime (0 -> 1) sur le DecalProjector
    TriggerSpawnInVisual() joue _spawnVfx
    CompleteRelease() -> _releaseAction()

RemoveImmediately():
    KillCoroutine(_fadeCoroutine)
    CompleteRelease()
```

## 3. `GroundDecalController.Awake` — `0x183B1BD70`

```text
Awake():
    Animate(_decalProjector.fadeFactor: 1 -> 0 over _lifetime)
```

Version générique d'un décalque au sol, sans pool.

## 4. `EmoteSystem.TriggerEmote` — `0x183C22D20`

```text
TriggerEmote(signal):
    state = _armyEmoteStates[signal.armyId]
    if state.TryGetEmote(signal.index, out emote):
        if emote.TryGetEmoteAssetReference(out asset):
            _emoteDisplay.Show(simPlayer, emote)
            state.UpdateLastEmotePerformed(asset, frame, GetUnscaledSimTickRate())
```

`UIEmoteDisplay.Show` sélectionne le VM allié/ennemi et appelle
`EmoteDisplayVM.Show()` → `UpdateVfx(VisualEffectAsset)` → `_vfxPlayer.Play()`.

## 5. Pièges

| Piège | Réalité |
|---|---|
| spray permanent | fade + release automatiques |
| spray sans `SprayFadeController` | warning, pas de libération |
| dépasser `MaxConcurrentSprayPerPlayer` | le plus ancien est retiré |
| emote = animation seule | aussi un `VisualEffectAsset` |
| `GroundDecalController` et `SprayFadeController` interchangeables | non : pool/VFX vs fondu simple |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C4DDC0 0x183C4D8F0 0x183CCC3A0 0x183C22D20
python -u il2cpp_disasm.py 0x183B1BD70
```

Voir aussi : [../07_decals_sprays_et_emotes.md](../07_decals_sprays_et_emotes.md),
[`../../cosmetiques/08_emotes_et_sprays.md`](../../cosmetiques/08_emotes_et_sprays.md).