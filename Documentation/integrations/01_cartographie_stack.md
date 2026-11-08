# 01 — Cartographie de la stack

## 1. Vue d'ensemble

```
Assembly-CSharp (Doozy examples)          ← hors jeu (samples)
RGame.dll
  Uncapped/IUITween                         interface de tween
  Uncapped/IUITweenRunnerProvider           fournisseur de runners
  Uncapped/UITween                          base (ScriptableObject)
  Uncapped/UITweenComponent                 MonoBehaviour hôte
  Uncapped/UITweenRunner                    handle DOTween
  Uncapped/UITweenSequence (+SequenceList)  séquence de tweens
  Uncapped/UITweenDataGeneric<T>            données d'animation (asset)
  Uncapped/UITweenData{Color,Float,Vector2,Vector3}
  Uncapped/UITweenDataColorUsingTable
  Uncapped/TweenTransformScale
  Uncapped/UITweenImageColor(+UsingTable)
  Uncapped/UITweenRectTransform{Offset,Scale,Size}
  Uncapped/UITweenTMPColor(+UsingTable)
  Uncapped/MaterialPropertyTween(+Definition,+Table)
  Uncapped/UI/ViewModel                     ← LOT-12, implémente IBindingCollectionSource
  Uncapped/UI/KoreanComplianceDialogVM      écran WebView
  Uncapped/UI/KRComplianceInjectedMessage   message JS
  Uncapped/UI/EmoteDisplayVM                écran TextAnimator
  Uncapped/UI/Doozy/Runtime/UncappedDoozyExtensions
  Uncapped/UI/Doozy/Runtime/UISelectableColorAnimatorBindReceiver
RGame.UI.DoozyRuntime.Bindy.dll
  Uncapped/UI/Doozy/Runtime/Bindy/{BindableAttribute,BindSourceAttribute,
      BindableExtensions,Binding,BindingCollection,BindyValueExtensions,
      ConnectionTypeExtensions,IBindingCollectionSource}
  Uncapped/UI/Doozy/Runtime/Bindy/Transformers/*   (42 types)
  Uncapped/UI/*Converter                           (9 types)
RGame.OdinInspector.Attributes.dll
  Uncapped/OdinInspector/{CaptureParentValues,DisableCustomValueDrawer,HexNumeric,
      HideColorEyeDropper,ShowTranslation,ToggleButtons,TypeFilterAttributeExtensions}
```

## 2. Tweening DOTween (`Uncapped`)

### 2.1 Interfaces

| Type | Membre | Rôle |
|---|---|---|
| `IUITween` | `Tween DoTween()` | construit le `Tween` DOTween |
| | `void Restore()` | remet l'état d'origine |
| | `int ActivePriority` / `InterruptPriority` | priorités (lecture seule) |
| | `bool CanInterrupt` / `bool HoldAtEnd { get; set; }` | politique d'interruption |
| `IUITweenRunnerProvider` | `UITweenRunner Runner(int)` ; `void Clean()` | accès aux runners |

### 2.2 `UITween` (base, ScriptableObject)

| Champ | Offset |
|---|---|
| `_interruptPriority` | 0x10 |
| `_activePriority` | 0x14 |
| `_holdAtEnd` | 0x18 |

### 2.3 `UITweenComponent : MonoBehaviour, IUITweenRunnerProvider`

| Champ | Offset |
|---|---|
| `_runners` (`List<UITweenRunner>`) | 0x20 |
| `_internalHandle` | 0x28 |

### 2.4 `UITweenRunner`

| Champ | Offset |
|---|---|
| `_tweenHandle` (`Tween`) | 0x10 |
| `_activeTween` (`IUITween`) | 0x18 |
| `_tweenHandleGen` | 0x20 |
| `_cleanAction` (`Action`) | 0x28 |
| `_activeEventProvider` (`IMonoEventProvider`) | 0x30 |

### 2.5 `UITweenSequence : UITween` (+ `SequenceList`)

| Champ | Offset |
|---|---|
| `UITweenSequence._loops` | 0x20 |
| `UITweenSequence._sequenceConfig` (`List<SequenceList>`) | 0x28 |
| `UITweenSequence._handle` (`Sequence`) | 0x30 |
| `SequenceList.ConcurrentTweens` (`[SerializeReference] UITween[]`) | 0x10 |

### 2.6 Données de tween (`UITweenDataGeneric<T> : ScriptableObject`)

| Champ | Offset | Note |
|---|---|---|
| `To` | 0x18 | valeur cible (`T`) |
| `Time` | 0x24 (si `T`=Vector3) | dépend de la taille de `T` |
| `Ease` (`DG.Tweening.Ease`) | après `Time` | |
| `LoopType` (`DG.Tweening.LoopType`) | après `Ease` | |
| `Loop` (`int`) | après `LoopType` | |

`UITweenDataColor` ajoute `[SerializeReference] OptionalValueColor From` @0x38.
`UITweenDataColorUsingTable : UITweenDataGeneric<IntKey<ColorType>>`.

### 2.7 Cibles concrètes

| Classe | Champs sérialisés | Cible |
|---|---|---|
| `TweenTransformScale` | `_transform`@0x20, `_from`@0x28, `_tweenData`@0x38, `_getter`@0x40, `_setter`@0x48 | `Transform.localScale` |
| `UITweenImageColor` | `_image`@0x20, `_tweenData`@0x28, `_originalColor`@0x30, `DOGetter/DOSetter<Color>`@0x40/0x48 | `Image.color` |
| `UITweenImageColorUsingTable` | idem + `UITweenDataColorUsingTable` | `Image.color` (via `StaticTables`) |
| `UITweenTMPColor` / `UITweenTMPColorUsingTable` | `_tmp`@0x20 | `TMP_Text.color` |
| `UITweenRectTransformOffset` | `_rect`@0x20, `_tweenData`@0x28, `_orignalPosition`@0x30 | `RectTransform.localPosition` |
| `UITweenRectTransformScale` | `_rect`@0x20, `_tweenData`@0x28, `_originalScale`@0x30, `_scaleTarget`@0x3C | `RectTransform.localScale` (facteur) |
| `UITweenRectTransformSize` | `_rect`@0x20, `_tweenData`@0x28, `_orignalSize`@0x30 | `RectTransform.sizeDelta` |

### 2.8 `MaterialPropertyTween*` (tweening par courbe, **pas** DOTween)

| Type | Membre |
|---|---|
| `MaterialPropertyTween : IntegerElement<…>` | `_definition`@0x18 |
| `MaterialPropertyTweenDefinition : ScriptableObject` | `_name` (`IntKey<MaterialPropertyName>`)@0x18, `_curve`@0x20, `Value` (`IMaterialMetaValue`)@0x28 |
| `MaterialPropertyTweenTable : IntTable<…>` | `FirstElementName` |

## 3. Binding Doozy / Bindy

### 3.1 Types de base (`RGame.UI.DoozyRuntime.Bindy.dll`)

| Type | Nature | Points clés |
|---|---|---|
| `BindableAttribute` | attribut `[AttributeUsage(Property)]` `[Conditional("UNITY_EDITOR")]` | marque une propriété bindable |
| `BindSourceAttribute` | attribut `[AttributeUsage(12)]` (Field=256\|Property=128 ?) | marque une source |
| `BindableExtensions` | static `[Extension]` | `CanSendTo`, `Clone`, `SetTargetFromMemberInfo` |
| `Binding` | classe | `_source`@0x10, `_targets`@0x18, `_bind`@0x20 |
| `BindingCollection` | `IEnumerable<Binding>` | `_initialized`@0x10, `_bindings`@0x18 |
| `BindyValueExtensions` | static `[Extension]` | `Clone`, `AreEquivalent`, `DetermineVariableType`, `GetBindingError`, `IsValidEx`, `IsVariableBindable` |
| `ConnectionTypeExtensions` | static `[Extension]` | `CanSend`, `CanReceive`, `IsCompatibleWith` |
| `IBindingCollectionSource` | interface | `BindingCollection Bindings { get; }` |

`ViewModel` (LOT-12) : `_bindings`@0x40 ; `protected bool Set<T>(ref T, T,
string bindablePropertyName = null, string[] alsoUpdate = null)` ;
`protected void UpdateBindings(string)`, `UpdateAllBindings()`.

### 3.2 Transformeurs (`Uncapped.UI.Doozy.Runtime.Bindy.Transformers`)

Tous dérivent de la **bibliothèque** `Doozy.Runtime.Bindy.ValueTransformer`
(`description`, `fromTypes`, `toTypes`, `Transform(source, target)`,
`CanFormat(from, to)`, `CanFormatFrom(type)`).

| Famille | Types |
|---|---|
| Booléen → valeur | `BooleanToValueTransformer<T>` (abstrait), `BooleanToFloat`, `BooleanToLocalizedString`, `BooleanToMaterial`, `BooleanToSprite`, `BooleanToColorKey`, `BooleanToVector2`, `BooleanToVector3`, `BooleanInverter` |
| Enum → valeur | `EnumToValueTransformer<T>` (abstrait) + `EnumKeyValuePair` (nested), `EnumToBool`, `EnumToLocalizedString`, `EnumToSprite`, `EnumToColorKey`, `EnumHasFlag` |
| Enum flags → tableau | `EnumFlagsToValueArrayTransformer<T>` (abstrait), `EnumFlagsToLocalizedStrings`, `EnumFlagsToConcatenatedString` |
| IntKey → valeur | `IntKeyToValueTransformer<T>` (abstrait) + `IdValuePair` (nested), `IntKeyToBool`, `IntKeyToInt`, `IntKeyToLocalizedString`, `IntKeyToSprite`, `IntKeyToVector2`, `IntKeyToVector3`, `IntKeyToEntityConfigPredicate` |
| Int → valeur | `IntToValueTransformer<T>` (abstrait) + `IntConditionValuePair` (nested), `IntToBool` |
| Booléen (prédicats) | `IsEmptyLocalizedString`, `IsNotNull`, `IsNotNullOrEmpty` |
| Chaîne / temps | `Substring`, `ExtractNumericalDigits`, `DoubleToPercentageString`, `TimeSpanToDayCount`, `TimeSpanToDurationDHMS`, `LocalizedStringFormatter` |
| Sérialisation de type | `ISerializeTypeTransformer` (interface) |

### 3.3 Convertisseurs implicites (`Uncapped.UI`)

`DoubleToString`, `EnumArrayToAbstractEnumArray`, `EnumValueToAbstractEnum`,
`LocalizedStringArrayToStringArray`, `LocalizedStringToSingleElementStringArray`,
`LocalizedStringToString`, `StringToSingleElementStringArray`,
`UintToString`, `UlongToString` — tous `IValueConverter` avec
`registerToConverterRegistry => true`.

## 4. Runtime Doozy (`Uncapped.UI.Doozy.Runtime`)

| Type | Rôle |
|---|---|
| `UncappedDoozyExtensions` | `InitsortingLayerUIGame(GameObject/UIContainer/ColorAnimator)` : applique la sorting layer `RGameConsts` |
| `UISelectableColorAnimatorBindReceiver` | reçoit les couleurs bindées et les applique à un `UISelectableColorAnimator` (Doozy) |

## 5. WebView Vuplex (`Uncapped.UI`)

| Type | Rôle |
|---|---|
| `KoreanComplianceDialogVM : ViewModel<JudgeLoginData>, IInjectMenuDependencies` | écran de conformité coréenne ; `CanvasWebViewPrefab`@0x80 |
| `KRComplianceInjectedMessage` | DTO du message JS : `Type`@0x10, `Code`@0x18 ; `const CloseWebView = "closeWebView"` |

## 6. TextAnimator Febucci (`Uncapped.UI`)

`EmoteDisplayVM : ViewModel<EmoteDisplayModel>` :
`_textAnimator` (`TAnimCore`)@0x68, `_soloAnimation` (`Animancer.SoloAnimation`)@0x70,
`_defaultAnimation`@0x78, `_vfxPlayer` (`VisualEffect`)@0x80,
`_materialOverride` (`GraphicMaterialOverride`)@0x88, `_material`@0x90,
`_animation`@0x98, `_vfx`@0xA0, `_dialog` (`LocalizedString`)@0xA8,
`_isTypeWriter`@0xB0.

## 7. Odin Sirenix (`Uncapped.OdinInspector`)

`CaptureParentValues`, `DisableCustomValueDrawer`, `HexNumeric`,
`HideColorEyeDropper`, `ShowTranslation`, `ToggleButtons` (12 méthodes, 11
paramètres), `TypeFilterAttributeExtensions`, et
`PreviewCosmeticEditorAssetReference` (`RGame.dll`).