# Texte animé (Febucci TextAnimator)

**Identité** : `Uncapped.UI.EmoteDisplayVM` (point d'intégration
`Febucci.UI.Core.TAnimCore`) — `RGame.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/UI/EmoteDisplayVM.cs` ;
`_integ_dis_misc.u8.txt` ; annexe [`../09_animancer_et_soloanimation.md`](../09_animancer_et_soloanimation.md).

## 1. Rôle et frontière

Afficher un **emote** (dialogue localisé + portrait + animation + VFX) en
utilisant le **typewriter** de Febucci. **Ne possède pas** l'implémentation de
`TAnimCore` (bibliothèque `Febucci.TextAnimator.Runtime`) ni de
`SoloAnimation` (Animancer).

## 2. Cartographie

| Champ | Offset | Type |
|---|---|---|
| `_pendingShowRequested` | 0x58 | `bool` |
| `_uiContainer` | 0x60 | `UIContainer` |
| `_textAnimator` | 0x68 | **`TAnimCore`** (Febucci) |
| `_soloAnimation` | 0x70 | `Animancer.SoloAnimation` |
| `_defaultAnimation` | 0x78 | `AnimationClip` |
| `_vfxPlayer` | 0x80 | `VisualEffect` |
| `_materialOverride` | 0x88 | `GraphicMaterialOverride` |
| `_material` | 0x90 | `Material` |
| `_animation` | 0x98 | `AnimationClip` |
| `_vfx` | 0xA0 | `VisualEffectAsset` |
| `_dialog` | 0xA8 | `LocalizedString` |
| `_isTypeWriter` | 0xB0 | `bool` |

## 3. Flux d'exécution

```
Create()                     0x183CA1BC0 → base.Create() (ViewModel)
RefreshViewModel()           0x183CA2B00
  lit _textAnimator (@0x68) et appelle ses méthodes virtuelles
  (SetText / StartTypewriter selon IsTypeWriter)
  résout via StaticTables : EmoteCosmeticAssetReference,
  PortraitEmotionMaterialAssetReference
  met à jour Material / AnimationClip / VisualEffectAsset (Addressables)
  avertit si "Empty portraitEmotionMaterialReference"
set_Dialog(v)                0x183CA1AA0 → Set(ref _dialog, v, "Dialog")
set_IsTypeWriter(v)          0x183CA1B20 → Set(ref _isTypeWriter, v, "IsTypeWriter")
Show()                       0x183CA1C60
Hide(instant)                0x183CA1D90
PlayAnimation()              0x183CA22A0 → _soloAnimation.Time = 0 ; Play(_animation)
UpdateMaterial(ref)          0x183CA1E00 (Addressables)
UpdateAnimation(ref)         0x183CA2050 (Addressables)
UpdateVfx(ref)               0x183CA2470 (Addressables)
ResetMaterialOverrides()     0x183CA2780
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `RefreshViewModel` | `Febucci.UI.Core.TAnimCore` | dialogue | texte animé |
| `RefreshViewModel` | `StaticTables` (`CosmeticEmoteAssetReference`, `Emotion`) | clés | assets |
| `UpdateMaterial/Animation/Vfx` | `Unity.Addressables` | `AssetReferenceT<…>` | ressource chargée |
| `PlayAnimation` | `Animancer.SoloAnimation` | `AnimationClip` | clip |
| `set_Dialog`/`set_IsTypeWriter` | `ViewModel.Set` (Bindy) | valeur | binding `"Dialog"`/`"IsTypeWriter"` |

## 5. Points d'entrée

- `Dialog` (setter, 0x183CA1AA0) : point d'entrée du texte.
- `IsTypeWriter` (setter, 0x183CA1B20) : active/désactive l'effet.
- `RefreshViewModel` (0x183CA2B00) : **point de couture** pour brancher un
  nouveau composant Febucci.

## 6. Contraintes

- `TAnimCore` doit être sur le **même** `TMP_Text` que le rendu.
- `_textAnimator` peut être `null` avant `Create()` : `RefreshViewModel` garde
  un test.
- Les assets viennent d'Addressables : `Update*` est asynchrone.
- `IsTypeWriter` passe par un binding (`"IsTypeWriter"`) : modifier le champ
  directement ne notifie pas.
- L'écran dépend de `StaticTables` (métadonnées cosmétiques) : une clé absente
  provoque une `Exception` (`"EmoteDisplayVM assigned model with EmoteCosmetic
  <…> that has no CosmeticEmoteAssetReference metadata"`).

## 7. Exemples techniques

```csharp
public class EmoteDisplayVM : ViewModel<EmoteDisplayModel>
{
    [SerializeField] private TAnimCore _textAnimator;    // 0x68 (Febucci)
    [SerializeField] private SoloAnimation _soloAnimation; // 0x70 (Animancer)

    public LocalizedString Dialog { get => _dialog; set => Set(ref _dialog, value, "Dialog"); }
    public bool IsTypeWriter { get => _isTypeWriter; set => Set(ref _isTypeWriter, value, "IsTypeWriter"); }

    private void PlayAnimation()
    {
        if (_animation == null) return;
        _soloAnimation.Time = 0f;
        _soloAnimation.Play(_animation);
    }
}
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_misc.u8.txt 0x183CA2B00 0x183CA1AA0 0x183CA1B20 0x183CA22A0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `_textAnimator` = `TAnimCore` @0x68 | prouvé | stub `EmoteDisplayVM.cs` + `[rdi+0x68]` dans 0x183CA2B00 |
| `Dialog`/`IsTypeWriter` passent par `Set(...)` | prouvé | 0x183CA1AA0 / 0x183CA1B20 (`Set(...,"Dialog"/"IsTypeWriter",…)`) |
| `PlayAnimation` = `Time=0` + `Play` | prouvé | 0x183CA22A0 (0x180717610 + 0x180717800) |
| messages d'erreur cosmétiques | prouvé | 0x183CA2B00 (`"Empty portraitEmotionMaterialReference"`, `"…no CosmeticEmoteAssetReference metadata"`) |

**État** : complet.