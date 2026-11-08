# Fiches de service — `integrations`

Format : [contrat de documentation](../../LEDGER/00_contrat_de_documentation.md)
(identité, rôle et frontière, cartographie, flux, dépendances, points d'entrée,
contraintes, exemples, recettes, preuves et état).

| # | Fiche | Types couverts | État |
|---|---|---|---|
| 01 | [Cœur des tweens UI](01_uitween_core.md) | `IUITween`, `IUITweenRunnerProvider`, `UITween`, `UITweenComponent`, `UITweenRunner`, `UITweenSequence` (+`SequenceList`) | complet |
| 02 | [Données de tween](02_uitween_data.md) | `UITweenDataGeneric<T>`, `UITweenDataColor(+UsingTable)`, `UITweenDataFloat`, `UITweenDataVector2`, `UITweenDataVector3`, `MaterialPropertyTween`, `MaterialPropertyTweenDefinition`, `MaterialPropertyTweenTable` | complet |
| 03 | [Cibles de tween](03_uitween_targets.md) | `TweenTransformScale`, `UITweenImageColor(+UsingTable)`, `UITweenRectTransformOffset/Scale/Size`, `UITweenTMPColor(+UsingTable)` | complet |
| 04 | [Binding Bindy](04_bindy_binding.md) | `BindableAttribute`, `BindSourceAttribute`, `BindableExtensions`, `Binding`, `BindingCollection`, `BindyValueExtensions`, `ConnectionTypeExtensions`, `IBindingCollectionSource` | complet |
| 05 | [Transformeurs booléens](05_bindy_transformers_boolean.md) | `BooleanToValueTransformer<T>` + 7 dérivés, `BooleanInverter`, `IsNotNull`, `IsNotNullOrEmpty`, `IsEmptyLocalizedString` | complet |
| 06 | [Transformeurs enum](06_bindy_transformers_enum.md) | `EnumToValueTransformer<T>`, `EnumFlagsToValueArrayTransformer<T>`, `EnumHasFlag`, `EnumTo*`, `EnumFlagsTo*` | complet |
| 07 | [Transformeurs IntKey / Int](07_bindy_transformers_intkey_int.md) | `IntKeyToValueTransformer<T>` + dérivés, `IntToValueTransformer<T>`, `IntToBool` | complet |
| 08 | [Transformeurs chaîne / temps](08_bindy_transformers_string_time.md) | `Substring`, `ExtractNumericalDigits`, `DoubleToPercentageString`, `TimeSpanToDayCount`, `TimeSpanToDurationDHMS`, `LocalizedStringFormatter`, `ISerializeTypeTransformer` | complet |
| 09 | [Convertisseurs implicites](09_bindy_converters.md) | 9 `IValueConverter` | complet |
| 10 | [WebView (Vuplex)](10_webview_vuplex.md) | `KoreanComplianceDialogVM`, `KRComplianceInjectedMessage` | complet |
| 11 | [Texte animé (Febucci)](11_textanimator_febucci.md) | `EmoteDisplayVM` (intégration `TAnimCore`) | complet |
| 12 | [Runtime Doozy](12_doozy_runtime.md) | `UncappedDoozyExtensions`, `UISelectableColorAnimatorBindReceiver` | complet |
| 13 | [Attributs Odin](13_odin_sirenix.md) | 8 attributs `Uncapped.OdinInspector` | complet |

Les algorithmes sont détaillés dans [`../fonctions/`](../fonctions/README.md).