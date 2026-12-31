# 03 — Dépendances

## 1. Matrice `fonction → module → attend → produit`

### 1.1 DOTween

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `UITweenRunner.RequestTween` | `DG.Tweening` | `IUITween`, `IMonoEventProvider` | `Tween` actif + handle `int` |
| `UITweenRunner.Clean/RequestStop` | `DG.Tweening.TweenExtensions.Kill` (`0x1809A9A10`) | handle | tween tué |
| `UITweenRunner.RequestBackward` | `TweenExtensions.PlayBackwards` (`0x1809A9DA0`) | handle | lecture inversée |
| `SequenceList.Merge` | `DG.Tweening.Sequence.DoInsert` (`0x1809AC750`) + `ValidateAddToSequence` (`0x1809C1070`) | `Sequence` | groupe inséré |
| `UITweenSequence.DoTween` | `TweenManager.Restart` (`0x1809EB1F0`) | `Sequence` | séquence (re)démarrée |
| `UITween*.DoTween` | `DOTween.To` + `TweenSettingsExtensions.SetTarget` (`0x181243A70`) | getter/setter/valeur/durée | `Tween` configuré |
| `UITweenComponent` | Unity `MonoBehaviour` (`OnDisable`) | — | `Clean()` |

### 1.2 Bindy

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Binding.Create` | `Doozy.Runtime.Bindy.Bind.GetBind(BindId)` | `BindId` | `Bind` initialisé |
| `Binding.Initialize` | `Bind.AddBindable` | `Bindable` | bind actif |
| `Binding.Release` | `Bind.RemoveBindable` | `Bindable` | bind relâché |
| `BindingCollection.Update` | `Binding.Create/Initialize` (via `_bindings`) | contexte, nom | valeurs propagées |
| `BindableExtensions.CanSendTo` | `ConverterRegistry.GetConverter(Type,Type)` | source/target `Bindable` | `(bool, error, hint)` |
| `BindyValueExtensions.IsVariableBindable` | `CustomAttributeExtensions.GetCustomAttribute<T>(MemberInfo)` (`0x1813CCA80`) | `BindyValue` | `[Bindable]` présent ? |
| `ConnectionTypeExtensions.IsCompatibleWith` | `PropertyInfo`/`FieldInfo` + `[Bindable]` | `ConnectionType`, membre | booléen |

### 1.3 Transformeurs (sources de dépendance)

| Famille | Dépend de |
|---|---|
| `BooleanToValueTransformer<T>` | `bool` source, `_trueValue`/`_falseValue` |
| `EnumToValueTransformer<T>` | `SerializableType EnumType`, `EnumValues[]` (`EnumKeyValuePair`) |
| `EnumFlagsToValueArrayTransformer<T>` | `EnumToValueTransformer<T>` |
| `IntKeyToValueTransformer<T>` | `SerializableType IntKeyType`, `IntKeyValues[]` (`IdValuePair`), `StaticTables`, `IIntKey` |
| `IntToValueTransformer<T>` | `Values[]` (`IntConditionValuePair` → `ComparisonNodeInt[]`) |
| `IsEmptyLocalizedString` | `LocalizedReference.get_IsEmpty` (`0x18479FB20`), `LocalizationSettings.Instance` (`0x1847E3BD0`) |
| `LocalizedStringFormatter` | `LocalizedString.GetLocalizedString(object[])` (`0x1847A0FE0`) |
| `EnumFlagsToConcatenatedString` | `LocalizedString.GetLocalizedString()` (`0x1847A0F40`), `string.Join` |
| `DoubleToPercentageString` | `Convert.ToDouble`, `Number.FormatDouble` |
| `ExtractNumericalDigitsTransform` | `Convert.ToUInt64` (`0x1834EA0C0`), `Convert.ChangeType` (`0x1834E60E0`) |
| `IntKeyToEntityConfigPredicate` | `StaticTables.GetElement<T>(IntKey)` (`0x18121CCB0`), `IEntityConfigPredicate`, `IStaticGameDataProvider` |
| `TimeSpanToDayCount` | `TimeSpan.TotalDays.ToString("F0")` |
| `TimeSpanToDurationDHMS` | `TimeSpan.ToString("d' 'hh':'mm':'ss")` |
| `Substring` | `string.Substring`, `Math.*` |

### 1.4 Convertisseurs

| Convertisseur | Dépend de |
|---|---|
| `DoubleToStringConverter` | `Convert.ToDouble`, `ToString("F0")` |
| `EnumArrayToAbstractEnumArrayConverter` | `Enum[]`, `Array` |
| `EnumValueToAbstractEnumConverter` | `Enum` |
| `LocalizedStringArrayToStringArrayConverter` | `LocalizedString.GetLocalizedString()` |
| `LocalizedStringToSingleElementStringArrayConverter` | idem |
| `LocalizedStringToStringConverter` | idem + fallback `"<color=#ff00ffff>[LOC]</color>Empty"` |
| `StringToSingleElementStringArrayConverter` | `string` |
| `UintToStringConverter` / `UlongToStringConverter` | `SafeToString(object)` (`0x183746460`) |

### 1.5 WebView / TextAnimator / Odin

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `KoreanComplianceDialogVM` | `Vuplex.WebView.CanvasWebViewPrefab` / `IWebView` | URL / JS | navigation, messages |
| `KRComplianceInjectedMessage` | `JsonUtility` | JSON | DTO |
| `EmoteDisplayVM` | `Febucci.UI.Core.TAnimCore` | texte + `IsTypeWriter` | dialogue animé |
| `EmoteDisplayVM.PlayAnimation` | `Animancer.SoloAnimation` | `AnimationClip` | clip joué |
| `ToggleButtonsAttribute` | `Sirenix.OdinInspector` (drawer) | 11 paramètres | boutons True/False |
| autres attributs Odin | drawers Odin | — | présentation d'inspecteur |

## 2. Dépendances aval (qui utilise ces intégrations)

- **DOTween / `UITween`** : UI (`ui_menus`, `ui_vm`), HUD, transitions
  d'écran. `UITweenComponent` est posé sur les prefabs d'écran.
- **Bindy** : tous les `ViewModel` (LOT-12) ; les 42 transformeurs sont
  référencés par les bindings d'assets (prefabs + `ScriptableObject` d'UI).
- **Convertisseurs** : `ConverterRegistry` de Doozy (résolution implicite).
- **WebView** : écran de conformité (connexion) et `JudgeLoginData`.
- **TextAnimator** : écran emotes (cosmétiques) et `EmoteDisplayModel`.
- **Odin** : inspecteurs d'assets (couleurs, traductions, cosmétiques).

## 3. Contrats implicites

1. **Priorité d'interruption** : un tween de priorité `<=` au tween actif
   **n'interrompt pas** ; `CanInterrupt` vaut `!HoldAtEnd`.
2. **Un `UITweenRunner` = un tween actif** : le handle est un `int`
   générationnel (`_tweenHandleGen`), comparé par `IsHandleOwner`.
3. **`ViewModel.Set` est le seul chemin de propagation** : modifier le champ
   directement ne met pas à jour les bindings.
4. **Les transformeurs sont sans état** hormis leur configuration
   (`_trueValue`, `_enumValues`, …) : `Transform` est pure.
5. **Les convertisseurs sont globaux** : `registerToConverterRegistry => true`
   ⇒ visibles par tous les bindings.
6. **WebView** : tous les échanges passent par des messages JSON ; le DTO est
   minimal (`Type`, `Code`).