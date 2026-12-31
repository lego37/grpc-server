# fonctions/03 — Réglages et convertisseurs

**Rôle** : prouver le cycle des réglages et les conversions.
**État** : **complet**.

---

## 1. Cycle des réglages

```text
OptionSettingModel (base)
  OptionSettingChanged          +0x10
  LoadSetting()                 0x1806AF170
  RevertSetting()               0x183D19B10
```

Chaque `*SettingModel` :

| Méthode | Rôle |
|---|---|
| `CreateModel()` | valeurs disponibles + défaut |
| `LoadSetting()` | valeur courante |
| `ApplyChange(v)` | écrire + `OptionSettingChanged` |
| `ResetSetting()` | défaut (`IResetOptionItem`) |
| `RevertSetting()` | valeur précédente (`IRevertOptionItem`) |
| `RequiresClientRestart()` | redémarrage requis ? |

## 2. `FullScreenModeSettingModel` — `UncappedScreenMode` ↔ `FullScreenMode`

```text
UncappedToUnityScreenMode(UncappedScreenMode) -> FullScreenMode   0x183D0F570
UnityToUncappedScreenMode(FullScreenMode)     -> UncappedScreenMode 0x183D0F560
```

## 3. Interpolation

```text
LinearInterpolationUtil.NormalizeValue(v,min,max,def)    0x183D177A0
LinearInterpolationUtil.DenormalizeValue(v,min,max,def)  0x183D177F0
LinearInterpolationUtil.Remap(v,oMin,oMax,tMin,tMax)     0x183B08150
LogInterpolationUtil.ConvertToLogScale(v,min,max)        0x183D17830
LogInterpolationUtil.ConvertFromLogScale(v,min,max)      0x183D178E0
```

Utilisées par les sliders audio/qualité.

## 4. Convertisseurs

```text
DoubleToStringConverter.Convert          0x183AF2D30
ColorKeyToColorConverter.Convert         0x183C76F60
```

Contrat : `CanConvert(source,target)` puis `Convert(value,target)` ;
enregistrement par `UncappedConverterRegistry`.

## 5. Réimplémentation

```csharp
public override void ApplyChange(object parameter)
{
    float v = (float)parameter;
    _audioManager.SetParameter(_exposedParameter, DecibelToNormalized(v));
    OptionSettingChanged?.Invoke();
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| cycle | prouvé | `0x1806AF170` / `0x183D19B10` |
| conversion écran | prouvé | `0x183D0F570` / `0x183D0F560` |
| interpolation | prouvé | `0x183D17830` / `0x183D177A0` |
| convertisseurs | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## 7. Voir aussi

- [`../10_models_et_reglages.md`](../10_models_et_reglages.md)
- [`../services/03_reglages.md`](../services/03_reglages.md)