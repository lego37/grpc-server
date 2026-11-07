# services/07 — Musique

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 3.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `MusicManager` | `BaseListener` | `_playlists`@0x48, `_inGamePlaylist`@0x50, `_lobbyPlaylist`@0x58, `_playerSelectedInGamePlaylist`@0x60 (`LoopContainer`), `_suddenDeathPlaylist`@0x68, `_ftuePlaylist`@0x70, `_editDeckPlaylist`@0x78, `_balanceOfPowerFadeOut`@0x80, `_suddenDeathTriggered`@0x84, `_balanceOfPowerTriggered`@0x85, `_musicTrackTable`@0x88, `_audioManager`@0x90, `_audioSourceManager`@0x98, `_simulation`@0xA0, `_deckSelector`@0xA8, `_audioOwner`@0xB0, `_currentPlaylist`@0xB8 | orchestre la musique |
| `IngameMusicTrackElement` | class (`IComparable`) | `Name`@0x18, `MusicTrack`@0x20, `PreviewMusicTrack`@0x28, `MusicFaction`@0x30, `MusicName`@0x38 (`LocalizedString`), `IsMusicDefaultSelected`@0x40 | piste de musique |
| `IngameMusicTrackTable` | table | — | catalogue des pistes |

---

## `MusicManager`

| Méthode | VA | Rôle |
|---|---|---|
| `Init(audioManager, audioSourceManager, simulation, deckSelector)` | `0x183CB9A00` | `AudioOwner` + `FrameUpdatedEvent` + `SignalsService.GetStream` |
| `StartInGamePlaylist()` | `0x183CBA070` | `CleanUp` + `StartPlaylist(_inGamePlaylist, ...)` |
| `StartLobbylist()` | `0x183CBA0C0` | idem lobby |
| `StartFTUEPlaylist()` | `0x183CBA040` | idem FTUE |
| `LoadPlaylist(int)` | `0x183CBB4A0` | index → `StartPlaylist` |
| `UpdateMusicPlaylist()` | `0x183CBB080` | change selon la simulation |
| `PauseCurrentPlaylist()` | `0x183CBAF30` | pause |
| `FadeCurrentPlaylist(bool, float)` | `0x183CBB2B0` | `AudioOwner.Release` |
| `CleanUp()` | `0x183CB9FB0` | arrêt de la playlist |
| `Simulation_FrameUpdated(sender, args)` | `0x183CBB7B0` | réaction aux frames |
| `AddToPlayerSelectedInGamePlaylist` / `RemoveFrom...` | `0x183CBA4C0` / `0x183CBA520` | choix du joueur |
| `IsMusicTrackSelected(track)` | `0x183CBA830` | test |
| `HandleApplicationQuit()` | `0x183CBAA70` | arrêt propre |

`StartPlaylist(AudioContainer, bool)` (`0x183CBB330`) joue via `_audioOwner`.
`FadeCurrentPlaylist` (`0x183CBB2B0`) `jmp` vers `AudioOwner.Release(bool, float)`
(`0x183CB48E0`).

`LoadPlaylist` hors bornes : `Debug.LogWarning("Index " + i +
" is outside of range for playlist count = " + n + ". Defaulting to 0.")`.

Playlists spéciales :

| Champ | Usage |
|---|---|
| `_inGamePlaylist` | `StartInGamePlaylist` |
| `_lobbyPlaylist` | `StartLobbylist` |
| `_ftuePlaylist` | `StartFTUEPlaylist` |
| `_suddenDeathPlaylist` | `_suddenDeathTriggered` |
| `_editDeckPlaylist` | écran deck |
| `_playerSelectedInGamePlaylist` | choix du joueur (`LoopContainer`) |
| `get_BalanceOfPowerPlaylist` | bascule d'équilibre |

## `IngameMusicTrackElement`

`CompareTo(other)` trie les pistes ; `GetName()` fournit le libellé.
`MusicFaction` (`IntKey<FactionType>`) restreint la piste à une faction ;
`MusicName` est une `LocalizedString`.

## Réimplémentation

```csharp
public void StartInGamePlaylist()
{
    CleanUp();                                  // 0x183CB9FB0
    StartPlaylist(_inGamePlaylist, true);       // 0x183CBB330
}

public void LoadPlaylist(int index)
{
    if (index < 0 || index >= _playlists.Count)
    {
        Debug.LogWarning($"Index {index} is outside of range for playlist count = " +
                         $"{_playlists.Count}. Defaulting to 0.");
        index = 0;
    }
    CleanUp();
    StartPlaylist(_playlists[index], true);
}

public void FadeCurrentPlaylist(bool stopAbruptly, float fadeOut = 0.1f)
    => _audioOwner.Release(stopAbruptly, fadeOut);   // 0x183CB48E0
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `Init` abonne `FrameUpdatedEvent` | prouvé | `0x183CB9A00` (`0x183E5F7B0`) |
| `Start*` = `CleanUp` + `StartPlaylist` | prouvé | `0x183CBA070` / `0x183CBA0C0` / `0x183CBA040` |
| `FadeCurrentPlaylist` → `AudioOwner.Release` | prouvé | `0x183CBB2B0` (`0x183CB48E0`) |
| repli d'index | prouvé | `0x183CBB4A0` |

**État** : complet.

---

## Voir aussi

- [`../12_announcer_et_musique.md`](../12_announcer_et_musique.md)
- [`../fonctions/06_announcer_et_musique.md`](../fonctions/06_announcer_et_musique.md)