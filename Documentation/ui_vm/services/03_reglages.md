# services/03 — Models de réglages (26)

**Namespace** : `Uncapped.UI`. **État** : **complet**. **Types** : 26.

Base commune : `OptionSettingModel` (`OptionSettingChanged`@`0x10`,
`LoadSetting` `0x1806AF170`, `RevertSetting` `0x183D19B10`). Cycle :
`CreateModel` → `LoadSetting` → `ApplyChange` → `ResetSetting` (± `RevertSetting`).

| Model | Valeur | Champs (offset) |
|---|---|---|
| `OptionSettingModel` | — (base) | `OptionSettingChanged`@`0x10` |
| `MasterVolumeSettingModel` | float | `_volumeDecibelMinValue`@`0x30`, `_volumeDecibelMaxValue`@`0x34`, `_transferFunctionCurvature`@`0x38`, `_exposedParameter`@`0x40`, `_audioManager`@`0x48` |
| `MusicVolumeSettingModel` | float | idem |
| `SFXVolumeSettingModel` | float | idem |
| `DialogueVolumeSettingModel` | float | idem |
| `EnvironmentVolumeSettingModel` | float | idem |
| `UnitVolumeSettingModel` | float | idem |
| `UnitMovementVolumeSettingModel` | float | idem |
| `MouseSensitivitySettingModel` | float | `_mouseSensitivityMinValue`@`0x30`, `_mouseSensitivityMaxValue`@`0x34` |
| `ScreenResolutionSettingModel` | int | `_aspectRatioSettings`@`0x30`, `_availableResolutions`@`0x38`, `_previousScreenResolution`@`0x40` |
| `ScreenPercentageSettingModel` | int | `AvailableScreenPercentages` (static) |
| `RefreshRateSettingModel` | int | `_availableRefreshRateStrings`@`0x30`, `_availableRefreshRates`@`0x38` |
| `GraphicsPresetSettingModel` | int | `_currentPreset`@`0x28` |
| `FullScreenModeSettingModel` | int | conversions `UncappedToUnityScreenMode`/`UnityToUncappedScreenMode` |
| `GraphicQualitySettingModel` | int | — |
| `MeshQualitySettingModel` | int | — |
| `ShaderQualitySettingModel` | int | — |
| `ShadowQualitySettingModel` | int | — |
| `TextureQualitySettingModel` | int | — |
| `VSyncSettingModel` | int | — |
| `UpscaleMethodSettingModel` | int | `NvidiaPlatformMethods`, `NonNvidiaPlatformMethods` |
| `SpeakerConfigurationSettingModel` | int | `_availableConfigSettings`@`0x28` |
| `RegionSettingModel` | int | `serverFlags`@`0x20`, `_accountService`@`0x28` |
| `MenuFrameCapSettingModel` | bool | — |
| `InvertMousePanSettingModel` | bool | — |
| `EnableFocusFireSettingModel` | bool | — |
| `EnableAudioInBackgroundModel` | bool | — |

## Interfaces d'option

| Interface | Membres |
|---|---|
| `IResetOptionItem` | `ResetSetting()`, `RequiresClientRestart()` |
| `IRevertOptionItem` | `RevertSetting()` |

## Comportement prouvé

- `FullScreenModeSettingModel.UncappedToUnityScreenMode` (`0x183D0F570`) et
  `UnityToUncappedScreenMode` (`0x183D0F560`) font le pont
  `UncappedScreenMode` ↔ `UnityEngine.FullScreenMode`.
- `GraphicsPresetSettingModel.RefreshPresetDisplayValue(RefreshPresetDisplaySignal)`
  réagit au signal `RefreshPresetDisplaySignal`.
- Les volumes audio utilisent `_transferFunctionCurvature` et
  `_exposedParameter` pour piloter `IAudioManager`.
- `ScreenResolutionSettingModel` mémorise `_previousScreenResolution` pour
  `RevertSetting`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_uivm_api.txt` |
| cycle | prouvé | `_uivm_api.txt` |
| conversion écran | prouvé | `0x183D0F570` / `0x183D0F560` |
| base `OptionSettingModel` | prouvé | `0x1806AF170` / `0x183D19B10` |

**État** : complet.

---

## Voir aussi

- [`../10_models_et_reglages.md`](../10_models_et_reglages.md)
- [`02_models.md`](02_models.md)
