# 10 — Chargement et assets

**Rôle** : décrire les assets audio, leur chargement Addressables et la
localisation.

---

## 1. Assets (`ScriptableObject` / composants)

| Asset | Type | Rôle |
|---|---|---|
| `AudioContainer` (+ sous-classes) | `ScriptableObject` | définition de lecture |
| `SoundCollection` | `ScriptableObject` | banque de `SoundClip[]` + réglages 3D |
| `InGameAnnouncer` | `ScriptableObject` | paires alerte → audio |
| `FTUEAnnouncer` | `ScriptableObject` | paires événement FTUE → VO |
| `MenuUIAnnouncer` | `ScriptableObject` | paires état de menu → audio |
| `IngameMusicTrackTable` | table | pistes de musique |
| `LargeGroupAudioTable` | table | audio de groupe |
| `SoundEventLimiterTable` | table | limites d'événements |
| `AudioContainerSourceComponent` | `MonoBehaviour` | source d'un `AudioContainer` (Timeline) |
| `AudioContainerTrack` | `TrackAsset` | piste Timeline liant `AudioContainerSourceComponent` ↔ `AudioContainerPlayableAsset` |
| `CosmeticAnnouncerAssetReference` | class | `AssetReference` announcer (+ démo) |
| `AudioCollision` | `MonoBehaviour` | joue un son à la collision |
| `AudioOnSpawn` | `MonoBehaviour` | joue un son au spawn |

---

## 2. Localisation

### 2.1 Tables

`AudioLocTable` : `Unset=0`, `BotVO=1`, `FTUEVO=2`, `AdminVO=3`.

`AudioLocalizationHelpers` (statique) :

| Membre | Valeur |
|---|---|
| `UnsetTableName` | `"<unset>"` |
| `SoundCollectionTablePrefix` | `"LSC_"` |
| `ScriptTextTablePrefix` | `"Script_"` |
| `GenerateLocTableName(AudioLocTable)` | nom de table des collections |
| `GenerateLocTableNameForScriptTextTable(AudioLocTable)` | nom de table des scripts |

### 2.2 Résolution

```csharp
public class LocalizedSoundCollection : LocalizedAsset<SoundCollection>
{
    public LocalizedSoundCollection(AudioLocTable table, TableEntryReference entry);
    public LocalizedSoundCollection(TableReference table, TableEntryReference entry);
}
```

`LocalizedSoundCollectionAccess` : wrapper sérialisé d'un accès à une collection
localisée.

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_soundCollectionCache` | SoundCollection |
| `0x18` | `_localizedSoundCollection` | LocalizedSoundCollection |
| `0x30` | `Table` | AudioLocTable |
| `0x38` | `RowKey` | string |

Méthodes : `Preload(LoadCompleteHandler = null)`, `HasBeenPreloaded`,
`IsEmpty`, `SoundCollectionCache`, `LocalizedSoundCollection`,
`ClearCachedCollection`, `GetDebugName`.

`Preload` charge la collection via Addressables
(`AsyncOperationHandle<SoundCollection>` → `LoadCompleteHandler(bool, SoundCollection)`).
Le callback est un **delegate** ; la collection n'est pas disponible avant.

### 2.3 Stockage d'un clip

`LocalizedAudioStorage` (sérialisé) :

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_audioClip` | LocalizedAudioClip |
| `0x18` | `_internalAudioClip` | AudioClip |

Méthodes : `IsSetupValid()`, `LoadAudioClipToStorage(AudioClip)`,
`TryGetAudioClipOrLoadSync()`, `UnloadAudioClip()`.
`Unset = "<unset>"`.

---

## 3. Chargement Addressables

| Type | Référence | Chargement |
|---|---|---|
| `InGameAnnouncer` | `FTUEAnnouncer` (`AssetReference`) | `AnnouncerManager.LoadFTUEAnnoucer` |
| `CosmeticAnnouncerAssetReference` | `AnnouncerReference`, `AnnouncerDemoAudioReference` | cosmétiques |
| `LocalizedSoundCollectionAccess` | table + entrée | `Preload` |
| `LocalizedAudioStorage` | `LocalizedAudioClip` | synchrone via `TryGetAudioClipOrLoadSync` |

`AnnouncerManager` expose `onComplete: Action<Announcer>` et un callback
`<LoadAsset>b__0(AsyncOperationHandle<Announcer>)` : le chargement est
**asynchrone** puis déclenche `onComplete`.

---

## 4. Recette : charger une collection localisée

```csharp
var access = new LocalizedSoundCollectionAccess();
access.Table = AudioLocTable.BotVO;
access.RowKey = "unit_bot_ack";

access.Preload((success, collection) =>
{
    if (!success) return;
    SoundCollectionState state = audioManager.RegisterSoundCollectionState(collection);
    SoundClip clip = state.GetNextSoundClip();      // 0x183CBD0C0
    // ...
});
```

---

## 5. Recette : charger un clip localisé

```csharp
var storage = new LocalizedAudioStorage();
storage.LoadAudioClipToStorage(clip);
AudioClip resolved = storage.TryGetAudioClipOrLoadSync();
// ... storage.UnloadAudioClip();
```

---

## 6. Recette : brancher une piste Timeline

1. ajouter un `AudioContainerSourceComponent` (portant l'`AudioContainer`) ;
2. ajouter un `AudioContainerTrack` (`TrackBindingType =
   AudioContainerSourceComponent`, `TrackClipType = AudioContainerPlayableAsset`)
   à la `TimelineAsset` ;
3. le clip `AudioContainerPlayableAsset` crée le `AudioContainerPlayable`
   (voir [`../animation/12`](../animation/12_composants_et_audio.md)).

---

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md) §4
- [`12_announcer_et_musique.md`](12_announcer_et_musique.md)
- [`services/10_listener_localisation_ui.md`](services/10_listener_localisation_ui.md)