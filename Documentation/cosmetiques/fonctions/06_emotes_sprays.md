# 06 — Emotes et sprays

**Rôle** : comportement des systèmes in-game et de leur UI.

Vue d'ensemble : [`../08_emotes_et_sprays.md`](../08_emotes_et_sprays.md).

---

## 1. `EmoteSystem.TriggerEmote` — VA `0x183C22D20`

```text
state = _armyEmoteStates[signal.ArmyId]
emote = state.TryGetEmote(signal.Index, out e) ? e : null
si emote == null : return
asset = emote.Definition.TryGetEmoteAssetReference()
_emoteDisplay.Show(player, emote)
state.UpdateLastEmotePerformed(asset, frame, fps)
_gameServer.Send(new EmoteCommand(signal.Index))
```

```csharp
private void TriggerEmote(EmoteSignal s)
{
    var state = _armyEmoteStates[s.ArmyId];
    if (!state.TryGetEmote(s.Index, out var emote)) return;

    emote.Definition.TryGetEmoteAssetReference(out var asset);
    _emoteDisplay.Show(_simulation.GetPlayer(s.ArmyId), emote);

    state.UpdateLastEmotePerformed(asset, _simulation.CurrentFrame, _simulation.Fps);
    _gameServer.Send(new EmoteCommand(s.Index));
}
```

### 1.1 `TryGetEmote`

```csharp
public bool TryGetEmote(uint index, out CosmeticItem emote)
{
    if (index < Emotes.Count) { emote = Emotes[(int)index]; return true; }
    emote = null; return false;
}
```

`index` est l'index du bouton (0..3) ; il n'est pas un `CosmeticItem` id.

---

## 2. `EmoteSystem` autres méthodes

| Méthode | VA | Rôle |
|---|---:|---|
| `GetArmyEmote(armyId, index)` | `0x183C227B0` | item d'emote |
| `RegisterEmote(signal)` | contrat | ajoute une emote à l'état d'armée |
| `UnregisterEmote(signal)` | contrat | retire une emote |
| `OnGameCreated` | `0x183C22820` | initialise les 4 slots par armée |
| `OnPlayerJoined` | `0x183C228B0` | enregistre les emotes du joueur |
| `OnFrameUpdated` | `0x183C22AB0` | masque à `LastEmoteEndFrame` |
| `Reset` | `0x183C22FD0` | remet à zéro |

> Les symboles `RegisterEmote`/`UnregisterEmote` de `names_index.tsv` pointent
> des adresses incohérentes (aliasing) ; leur contrat est déduit des appelants
> (`UICosmeticAbilities`, `OnPlayerJoined`).

---

## 3. `SpraySystem.OnSpray` — VA `0x183C4DDC0`

```text
si IsOverlappingExistingSpray(position) : return
template = GetSprayTemplate(player)
instance = _gameObjectPool.Take(template)
instance.transform.position = position
fade = instance.GetComponent<SprayFadeController>()
fade.ScheduleFadeAndRelease(poolObject, release)
_gameServer.Send(new SprayMapCommand(position, perspective))
```

```csharp
private void OnSpray(SpraySignal signal)
{
    if (IsOverlappingExistingSpray(signal.Position)) return;

    var template = GetSprayTemplate(signal.Player);
    var instance = _gameObjectPool.Take(template);
    instance.transform.position = signal.Position;

    instance.GetComponent<SprayFadeController>()
        .ScheduleFadeAndRelease(instance, () => _gameObjectPool.Release(instance));

    _gameServer.Send(new SprayMapCommand(signal.Position, signal.Perspective));
}
```

### 3.1 `IsOverlappingExistingSpray` — VA `0x183C4E780`

```csharp
public bool IsOverlappingExistingSpray(Vector3 position)
{
    foreach (var q in _existingSprays)
        foreach (var s in q)
            if (Vector3.Distance(s.transform.position, position) < _settings.SprayRadius)
                return true;
    return false;
}
```

`SpraySystemSettings` : `MaxConcurrentSprayPerPlayer = 3`, `SprayRadius = 3`.

---

## 4. `SprayGroundCaster`

```csharp
public class SprayGroundCaster : PlayerGroundCaster
{
    public override void Activate(bool queueCast, UnitSelectionSet selection,
                                 bool contextual, Perspective mapPerspective);
    public override void Deactivate();
    public override CasterInputResult ProcessMapInput(
        UnitSelectionSet selectionSet, Vector3 position, bool previewOnly);
}
```

`ProcessMapInput` (`0x1837A8CE0`) projette le sol, met à jour
`_sprayPreviewDecal` (un `DecalProjector`) et retourne l'état du caster.

---

## 5. `SprayFadeController`

```csharp
public void ScheduleFadeAndRelease(PoolObject<GameObject> poolObj, Action releaseAction)
{
    _poolObject = poolObj;
    _releaseAction = releaseAction;
    TriggerSpawnInVisual();
    StartFade();
}

public void StartFade()
{
    _fadeStartTime = Time.time;
    _fadeEndTime = _fadeStartTime + _fadeDuration;
    _fadeCoroutine = Timing.RunCoroutine(FadeCoroutine());
}
```

`CalculateNormalizedLifetime` (`0x183CCC230`) écrit la propriété de shader
`NormalizedLifetime` pour le fondu.

---

## 6. `UICosmeticAbilities`

| Méthode | Rôle |
|---|---|
| `TryToggleEmoteSpraySelector()` | ouvre/ferme le sélecteur |
| `StartPerformSpray()` | arme `SprayGroundCaster` |
| `UpdateEmoteCosmetics()` | remplit les 4 boutons |
| `UpdateEmoteButtonInteractability()` | cooldown / partie terminée |

```csharp
private void UpdateEmoteCosmetics()
{
    var local = _simulation.LocalPlayer;
    for (uint i = 0; i < _performEmoteButtons.Length; i++)
    {
        var emote = _emoteSystem.GetArmyEmote(local.ArmyId, i);
        _performEmoteButtons[i].UpdateCosmetic(emote);
        _performEmoteButtons[i].UpdateInteractability(emote != null);
    }
}
```

### 6.1 `UIPerformEmoteButton.PerformEmote`

```csharp
public void PerformEmote()
    => _signalRouter.Publish(new EmoteSignal(localArmyId, EmoteIndex));
```

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| `index` = item id | index de bouton 0..3 |
| emote absente | `TryGetEmote` false |
| spray sans fade | reste |
| > 3 sprays | `IsOverlappingExistingSpray` |
| `EmoteCommand` oublié | autres joueurs ne voient pas |
| `SprayMapCommand` oublié | spray local seulement |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C22D20 0x183C4DDC0 0x183C4E780 0x1837A8CE0
python -u il2cpp_disasm.py 0x183CCC230 0x183CCC330
```

Voir aussi : `../08_emotes_et_sprays.md`.