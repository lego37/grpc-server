# services/10 — Listener, localisation et UI

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 10.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AudioListenerController` | `MonoBehaviour` | `ListenerControlPrioirty`@0x20, `_listener`@0x28, `_listenerContext`@0x30 | prend le contrôle du listener |
| `AudioListenerControllable` | class | — | cible controllable |
| `AudioListenerControlContext` | class | `Parent`@0x10, `LocalPosition`@0x18, `LocalRotation`@0x24 | contexte du listener |
| `AudioLocTable` | enum | `Unset=0`, `BotVO=1`, `FTUEVO=2`, `AdminVO=3` | tables de localisation |
| `AudioLocalizationHelpers` | static | `UnsetTableName="<unset>"`, `SoundCollectionTablePrefix="LSC_"`, `ScriptTextTablePrefix="Script_"` | noms de table |
| `AudioMenuOptions` | `ScriptableObject` | `_masterVolumeDecibelMinValue`@0x18 … `_transferFunctionCurvature`@0x38 | bornes des menus de volume |
| `LocalizedSoundCollection` | `LocalizedAsset<SoundCollection>` | — | collection localisée |
| `LocalizedSoundCollectionAccess` | class | `_soundCollectionCache`@0x10, `_localizedSoundCollection`@0x18, `Table`@0x30, `RowKey`@0x38 | accès sérialisé |
| `LocalizedAudioStorage` | class | `_audioClip`@0x10 (`LocalizedAudioClip`), `_internalAudioClip`@0x18 | stockage d'un clip |
| `MenuUIAudioManager` | `BaseListener, IReleaseHandler, IInjectGameDependencies` | `_announcerManager`@0x38, `_uiScreenSignalStream`@0x40, `<MenuUIStates>`@0x48 | sons de menu |

---

## Listener

```csharp
public class AudioListenerController : MonoBehaviour
{
    public int ListenerControlPrioirty;                  // 0x20
    private AudioListenerControllable _listener;         // 0x28
    private AudioListenerControlContext _listenerContext; // 0x30

    public void RequestControl(AudioListenerControllable listener) { /* compare priorité */ }
    public void ReleaseControl() { /* rend le contrôle */ }
}

public class AudioListenerControllable
{
    protected virtual void RefreshContext(AudioListenerControlContext context) { }
}
```

`AudioListenerControlContext` (`Parent`, `LocalPosition`, `LocalRotation`)
décrit la position/rotation demandée du listener. `AudioManager._mainListener`
(`+0xD0`) est le `AudioListenerControllable` principal.

## Localisation

| Membre | Détail |
|---|---|
| `AudioLocalizationHelpers.GenerateLocTableName(AudioLocTable)` | nom de table des collections (`LSC_`) |
| `AudioLocalizationHelpers.GenerateLocTableNameForScriptTextTable(AudioLocTable)` | nom de table des scripts (`Script_`) |
| `LocalizedSoundCollection(table, entry)` | résolution `LocalizedAsset<SoundCollection>` |
| `LocalizedSoundCollectionAccess.Preload(cb)` | charge via Addressables |
| `LocalizedAudioStorage.TryGetAudioClipOrLoadSync()` | résout/charge un clip |

## `AudioMenuOptions`

Bornes (dB) pour les sliders : `_masterVolumeDecibelMin/Max`@`0x18`/`0x1C`,
`_dialogueVolumeDecibelMin/Max`@`0x20`/`0x24`, `_sfxVolumeDecibelMin/Max`@`0x28`/`0x2C`,
`_musicVolumeDecibelMin/Max`@`0x30`/`0x34`, `_transferFunctionCurvature`@`0x38`.
Exposées par `get_*DecibelMinValue`/`get_*DecibelMaxValue`.

## `MenuUIAudioManager`

| Méthode | VA | Rôle |
|---|---|---|
| `Init()` | `0x183CB70D0` | prépare les états |
| `Inject(deps)` / `Release()` | `0x183CB7030` / `0x183CB72D0` | cycle de vie |
| `ResetUIState()` | `0x183CB7550` | réinitialise |
| `ProcessSignal(signal)` | `0x183CB7850` | sons de menu |
| `ConnectReceiver` / `DisconnectReceiver` | `0x183CB7600` / `0x183CB76B0` | signaux |
| `get_MenuUIStates` / `get_MenuUISavedStates` | `0x180704930` / `0x183CB7010` | états |

## Réimplémentation (accès localisé)

```csharp
var access = new LocalizedSoundCollectionAccess
{
    Table = AudioLocTable.BotVO,     // 0x30
    RowKey = "unit_bot_ack",         // 0x38
};
access.Preload((success, collection) =>
{
    if (!success) return;
    var state = audioManager.RegisterSoundCollectionState(collection);
});
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `LocalizedSoundCollection : LocalizedAsset<SoundCollection>` | prouvé | `DiffableCs` |
| constantes de préfixe | prouvé | `AudioLocalizationHelpers.cs` |
| `MenuUIAudioManager.Init` | prouvé | `0x183CB70D0` |

**État** : complet.

---

## Voir aussi

- [`../10_chargement_et_assets.md`](../10_chargement_et_assets.md)
- [`../12_announcer_et_musique.md`](../12_announcer_et_musique.md) §4