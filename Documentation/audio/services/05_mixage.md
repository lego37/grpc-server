# services/05 — Mixage

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 6.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `MixerBehavior` | enum | `TTLOnly=0`, `AddTTLToPlaybackLength=1`, `PlaybackLengthOnly=2` | durée d'un mixage |
| `MixerContainer` | `AudioContainer` | `AudioMixer`@0x50, `MixerSettings`@0x58 (`MixerSetting[]`), `MixerBehavior`@0x60, `MixerChangeTTL`@0x64, `IsTTLReschedulable`@0x68 | définition de mixage |
| `MixerContainerState` | `AudioContainerState` | `_timeForReset`@0x38 | état runtime |
| `MixerManager` | `MonoBehaviour` | — | hôte (composant) |
| `MixerSetting` | class | `MixerNameSetting`@0x10 (string), `Value`@0x18 (float) | un paramètre |
| `QueuedMixerEvent` | class | `MixerSettings`@0x10 (`MixerSetting[]`), `AudioMixer`@0x18 | événement différé |

---

## `MixerContainerState.Play` — `0x183B2EEF0`

```text
1. construit List<MixerSetting> depuis MixerContainer.MixerSettings
2. RandomUtil.Range(...) pour la durée effective
3. new QueuedMixerEvent(MixerSetting[], AudioMixer)      // +0x10 / +0x18
4. selon MixerBehavior :
     TTLOnly                -> AudioManager.PlayMixerEvent(evt)   0x183B38E60
     AddTTLToPlaybackLength  -> AudioManager.ScheduleMixerEvent(evt, end + TTL)
     PlaybackLengthOnly      -> AudioManager.ScheduleMixerEvent(evt, end)
5. renvoie la durée (float -> double)
```

`_timeForReset` (`+0x38`) borne la durée pendant laquelle le mixer reste modifié.

## `AudioManager.PlayMixerEvent` — `0x183B38E60`

```text
foreach (MixerSetting s in evt.MixerSettings)          // evt+0x10
    mixer.SetFloat(s.MixerNameSetting, s.Value);        // s+0x10, s+0x18
// mixer = evt.AudioMixer (evt+0x18)
```

Preuve : boucle sur le tableau `[rbp+0x10]`, lecture `[rcx+0x10]` (nom) et
`[rcx+0x18]` (valeur `xmm6`), puis appel du pointeur `0x186E61B30` avec
`rcx = [rbp+0x18]` (AudioMixer) → `AudioMixer.SetFloat(string, float)`.

## `AudioManager` — file de mixage

| Méthode | VA | Rôle |
|---|---|---|
| `PlayMixerEvent(evt)` | `0x183B38E60` | applique immédiatement |
| `ScheduleMixerEvent(evt, time)` | `0x183B38F50` | ajoute à `_futureMixerEventList` |
| `RescheduleMixerEvent(old, new)` | `0x183B390C0` | déplace (si `IsTTLReschedulable`) |
| `InternalUpdate()` | `0x183B39350` | traite les événements dus (`0x183B39DAC`) |

File : `_futureMixerEventList` (`SortedList<double, List<QueuedMixerEvent>>`,
`+0x70`) + `_mixerEventQueue` (`Queue<QueuedMixerEvent>`, `+0x68`).

## Réimplémentation

```csharp
public sealed class MixerContainerState : AudioContainerState
{
    private double _timeForReset;                       // 0x38

    public override double Play(PlaybackContext ctx, bool isScheduledLoop)
    {
        var def = (MixerContainer)Definition;
        var evt = new QueuedMixerEvent(def.MixerSettings, def.AudioMixer);
        double end = ctx.StartTime + def.MixerChangeTTL;
        switch (def.MixerBehavior)
        {
            case MixerBehavior.TTLOnly:
                AudioManager.PlayMixerEvent(evt);                       // 0x183B38E60
                break;
            case MixerBehavior.AddTTLToPlaybackLength:
                AudioManager.ScheduleMixerEvent(evt, ctx.EndTime + def.MixerChangeTTL);
                break;
            case MixerBehavior.PlaybackLengthOnly:
                AudioManager.ScheduleMixerEvent(evt, ctx.EndTime);
                break;
        }
        _timeForReset = end;
        return def.MixerChangeTTL;
    }
}

public static void PlayMixerEvent(QueuedMixerEvent evt)
{
    foreach (var s in evt.MixerSettings)
        evt.AudioMixer.SetFloat(s.MixerNameSetting, s.Value);
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `PlayMixerEvent` applique `SetFloat` | prouvé | `0x183B38E60` (boucle + pointeur `0x186E61B30`) |
| événement différé | prouvé | `0x183B38F50` (`List<QueuedMixerEvent>`) |
| `MixerBehavior` gouverne la durée | prouvé | `MixerBehavior.cs` + `MixerContainerState.Play` |

**État** : complet.

---

## Voir aussi

- [`../11_mixage_et_canaux.md`](../11_mixage_et_canaux.md)
- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §1