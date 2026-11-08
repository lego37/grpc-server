# Typewriter d'emote

## 1. `EmoteDisplayVM.RefreshViewModel()` — 0x183CA2B00

```csharp
// 1. résolution des assets cosmétiques
EntityConfig... via StaticTables
TryGetEmoteAssetReference(out CosmeticEmoteAssetReference emote);
if (!TryGetPortraitEmotionMaterialAssetReference(emotion, out var matRef))
    Debug.LogWarning("Empty portraitEmotionMaterialReference");

// 2. dialogue + typewriter (binding Bindy)
Set(ref _dialog,        model.Dialog,        "Dialog");
Set(ref _isTypeWriter,  model.IsTypeWriter,  "IsTypeWriter");

// 3. text animator (Febucci)
if (_textAnimator != null) {
    // methods virtuels lus à [rdi+0x68]
    _textAnimator.SetText(_dialog.GetLocalizedString());
    if (_isTypeWriter) _textAnimator.StartTypewriter(); // (équivalent prouvé par appels virtuels)
}

// 4. assets
UpdateMaterial(matRef);
set_Animation(UpdateAnimation(animRef));
set_Vfx(UpdateVfx(vfxRef));
```

Preuves : `[rdi+0x68]` + `call rax` (0x183CA2DCC/0x183CA2DF0),
`TryGetEmoteAssetReference` (0x183E10A30),
`TryGetPortraitEmotionMaterialAssetReference` (0x183E0FEC0),
chaîne `"Empty portraitEmotionMaterialReference"`.

## 2. `set_Dialog(LocalizedString)` — 0x183CA1AA0

```csharp
Set(ref _dialog, value, "Dialog");
```

## 3. `set_IsTypeWriter(bool)` — 0x183CA1B20

```csharp
Set(ref _isTypeWriter, value, "IsTypeWriter");
```

## 4. `PlayAnimation()` — 0x183CA22A0

```csharp
ResetMaterialOverrides();                 // 0x183CA2780
if (_animation == null) return;
_soloAnimation.Time = 0f;                 // 0x180717610
_soloAnimation.Play(_animation);          // 0x180717800
```

## 5. `Show()` — 0x183CA1C60 / `Hide(bool instant)` — 0x183CA1D90

`Show` active l'écran (appels virtuels UI) ; `Hide` joue la sortie (ou
instantanée). `_pendingShowRequested` gère une demande arrivée avant `Create()`.

## 6. `UpdateAnimation(AssetReferenceT<AnimationClip>)` — 0x183CA2050

```csharp
handle = animRef.LoadAssetAsync<AnimationClip>();
handle.Completed += h => set_Animation(h.Result);   // offset +0x10 du handle
```

(Idem `UpdateMaterial`/`UpdateVfx`.)

## 7. Cas limites

- `_textAnimator` peut être `null` avant `Create()` : `RefreshViewModel` le
  vérifie.
- `IsTypeWriter == false` ⇒ le texte est affiché d'un coup.
- Un asset Addressables non chargé laisse `_animation`/`_material` `null` :
  `PlayAnimation` doit tester `null`.
- Une clé de métadonnée manquante lève
  `"EmoteDisplayVM assigned model with EmoteCosmetic <…> that has no
  CosmeticEmoteAssetReference metadata"`.