# fonctions/04 — Canaux et limites

**Rôle** : prouver l'application des limites par canal.
**État** : **complet**.

---

## 1. `AudioChannelState.CanPlaySound(owner, state, evt)` — `0x183B29C10`

```text
return _audioConfiguration.CanPlaySound(owner, state, evt)
```

Preuve : `TypeInfo:IAudioConfigurationBase` (`0x186AED330`).

## 2. `AudioChannelState.LimitModeHandling()` — `0x183B29D00`

```text
_audioConfiguration.LimitModeHandling()
```

## 3. `AudioChannelState.ProcessUpdate()` — `0x183B29A20`

Parcourt `ActivePlayback` et purge les playbacks terminés. En cas d'accès hors
bornes : `ThrowArgumentOutOfRange_IndexException()` (`0x1835BAE20`) — d'où la
nécessité de garder `ActivePlayback` cohérent.

## 4. `AudioChannelHelpers.FindOldestByStartTimeIndex(am, acs)` — `0x183B29FF0`

Renvoie l'index de la voix active la plus ancienne (via
`PlaybackContext.StartTime`) ; utilisé pour `LimitMode.StompOldest`. En cas
d'incohérence : `ThrowArgumentOutOfRange_IndexException` (`0x1835BAE20`).

## 5. `AudioManager.ApplyLimitLoop(handle)` — `0x183B33290`

Coupe une voix existante :

```text
ActiveAudioSource.FadeOut(...)          // 0x183B9DDE0
```

## 6. Réimplémentation

```csharp
public class AudioChannelState
{
    public List<PlaybackContextHandle> ActivePlayback = new();

    public bool CanPlaySound(int? owner, AudioContainerState state, SoundEventType evt)
        => _audioConfiguration.CanPlaySound(owner, state, evt);   // 0x183B29C10

    public void ProcessUpdate()
    {
        for (int i = ActivePlayback.Count - 1; i >= 0; i--)
        {
            var ctx = _audioManager.Resolve(ActivePlayback[i]);   // 0x183B32E70
            if (ctx == null) ActivePlayback.RemoveAt(i);
        }
    }
}

public static int FindOldestByStartTimeIndex(AudioManager am, AudioChannelState acs)
{
    int best = -1; double oldest = double.MaxValue;
    for (int i = 0; i < acs.ActivePlayback.Count; i++)
    {
        var ctx = am.Resolve(acs.ActivePlayback[i]);
        if (ctx != null && ctx.StartTime < oldest) { oldest = ctx.StartTime; best = i; }
    }
    return best;
}
```

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `CanPlaySound` délègue | prouvé | `0x183B29C10` |
| `LimitModeHandling` délègue | prouvé | `0x183B29D00` |
| `ProcessUpdate` défensif | prouvé | `0x183B29A20` |
| `ApplyLimitLoop` fadde out | prouvé | `0x183B33290` (`0x183B9DDE0`) |
| `FindOldestByStartTimeIndex` | prouvé | `0x183B29FF0` |

**État** : complet.

---

## 8. Voir aussi

- [`../services/04_canaux_et_limites.md`](../services/04_canaux_et_limites.md)
- [`../11_mixage_et_canaux.md`](../11_mixage_et_canaux.md)