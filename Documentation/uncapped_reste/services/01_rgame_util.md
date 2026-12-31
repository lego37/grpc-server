# RGame.Util — types `Uncapped` restants

**Identité** : 25 type(s) — **observé** (stubs `DiffableCs`, `il2cpp.json`).
**Sources** : `DiffableCs/<assembly>/Uncapped/*.cs` ; `serveur/analysis/_lot23_inventory.json`.

Chaque entrée donne la **déclaration exacte**, les champs (offset) et les membres : c'est le contrat pour écrire du code. La « nature » est *observée* (nom + membres) ; aucun comportement n'est affirmé sans désassemblage.

| Type | Nature | Usage |
|---|---|---|
| `AudioUtil` | classe statique d'utilitaires (10 membre(s)) | compilé (`RGame.Util.dll/Uncapped/AudioUtil`) |
| `BitOperations` | classe statique d'utilitaires (3 membre(s)) | compilé (`RGame.Util.dll/Uncapped/BitOperations`) |
| `ClassInterfaceConstraintAttribute` | attribut (`Attribute`) | compilé (`RGame.Util.dll/Uncapped/ClassInterfaceConstraintAttribute`) |
| `DisableRichTextAttribute` | attribut (`Attribute`) | compilé (`RGame.Util.dll/Uncapped/DisableRichTextAttribute`) |
| `EaseInQuartProcessor` | classe dérivant de `InputProcessor<Vector2>` | compilé (`RGame.Util.dll/Uncapped/EaseInQuartProcessor`) |
| `EditorLookAtDebug` | composant `MonoBehaviour` (8 champ(s) sérialisé(s)) | compilé (`RGame.Util.dll/Uncapped/EditorLookAtDebug`) |
| `EnumeratorExtensions` | classe statique d'utilitaires (1 membre(s)) | compilé (`RGame.Util.dll/Uncapped/EnumeratorExtensions`) |
| `FilterByLocalPrefabAttribute` | attribut (`Attribute`) | compilé (`RGame.Util.dll/Uncapped/FilterByLocalPrefabAttribute`) |
| `HideInScriptableObjectAttribute` | attribut (`Attribute`) | compilé (`RGame.Util.dll/Uncapped/HideInScriptableObjectAttribute`) |
| `IndentableStringBuilder` | classe (3 champ(s), 72 membre(s)) | cité par 1 fichier(s) de jeu ; compilé (`RGame.Util.dll/Uncapped/IndentableStringBuilder`) |
| `LayerAttribute` | attribut (`PropertyAttribute`) | compilé (`RGame.Util.dll/Uncapped/LayerAttribute`) |
| `LayerMaskAttribute` | attribut (`PropertyAttribute`) | compilé (`RGame.Util.dll/Uncapped/LayerMaskAttribute`) |
| `LayerMaskType` | énumération (2 valeur(s)) | cité par 2 fichier(s) de jeu |
| `MovingAverageFloat` | classe (4 champ(s), 6 membre(s)) | cité par 2 fichier(s) de jeu ; compilé (`RGame.Util.dll/Uncapped/MovingAverageFloat`) |
| `OnlyShowInSceneEditAttribute` | attribut (`Attribute`) | compilé (`RGame.Util.dll/Uncapped/OnlyShowInSceneEditAttribute`) |
| `ParentEventDropdownSourceAttribute` | attribut (`Attribute`) | compilé (`RGame.Util.dll/Uncapped/ParentEventDropdownSourceAttribute`) |
| `PropertyExtensions` | classe statique d'utilitaires (2 membre(s)) | compilé (`RGame.Util.dll/Uncapped/PropertyExtensions`) |
| `QuaternionExtensions` | classe statique d'utilitaires (1 membre(s)) | compilé (`RGame.Util.dll/Uncapped/QuaternionExtensions`) |
| `RendererExtensions` | classe statique d'utilitaires (1 membre(s)) | compilé (`RGame.Util.dll/Uncapped/RendererExtensions`) |
| `SelectRandomFloatParameter` | classe dérivant de `StateMachineBehaviour` | compilé (`RGame.Util.dll/Uncapped/SelectRandomFloatParameter`) |
| `SelectRandomIntParameter` | classe dérivant de `StateMachineBehaviour` | compilé (`RGame.Util.dll/Uncapped/SelectRandomIntParameter`) |
| `SharedValue` | classe statique d'utilitaires (1 membre(s)) | compilé (`RGame.Util.dll/Uncapped/SharedValue`) |
| `SuspendedEventHelper` | classe dérivant de `IDisposable` | cité par 2 fichier(s) de jeu ; compilé (`RGame.Util.dll/Uncapped/SuspendedEventHelper`) |
| `ValidateInputExtensions` | classe statique d'utilitaires (1 membre(s)) | compilé (`RGame.Util.dll/Uncapped/ValidateInputExtensions`) |
| `ValidationTracker` | classe (4 champ(s), 10 membre(s)) | compilé (`RGame.Util.dll/Uncapped/ValidationTracker`) |

---

### `AudioUtil`

**Déclaration** : `public static class AudioUtil`
**Source** : `DiffableCs/RGame.Util/Uncapped/AudioUtil.cs`
**Nature** : classe statique d'utilitaires (10 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/AudioUtil`)

```csharp
public static float ConvertDecibelToGainMultiplier(float decibel)
public static float ConvertPlayspeedMultipliterToSemitone(float playbackSpeedMultiplier)
public static float ConvertSemitoneToPlayspeedMultiplier(float semitones)
public static float DecibelToSliderRange(float decibelMinValue, float decibelMaxValue, float decibelDefaultValue, float decibelCurrentValue, float sliderMinValue = -1, float sliderMaxValue = 1, float transferCurve = 0,75)
public static float DecibelToSliderTransferFunctionCurvature(float realValue, float curveFactor, float minValue = -96)
public static float FloatToMilliseconds(float input)
public static AnimationCurve Logarithmic(float timeStart, float timeEnd, float logBase)
public static float LogarithmicValue(float distance, float minDistance, float rolloffScale)
public static float SliderRangeToDecible(float sliderValue, float decibelMinValue, float decibelMaxValue, float decibelDefaultValue, float sliderMinValue = -1, float sliderMaxValue = 1, float transferCurve = 0,75)
public static float SliderToDecibelTransferFunctionCurvature(float sliderValue, float curveFactor, float minValue = -96)
```

---

### `BitOperations`

**Déclaration** : `public static class BitOperations`
**Source** : `DiffableCs/RGame.Util/Uncapped/BitOperations.cs`
**Nature** : classe statique d'utilitaires (3 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/BitOperations`)

| Champ | Type | Offset |
|---|---|---|
| `TrailingZeroCountDeBruijn` | `Byte[]` | `0x0` |

```csharp
private static BitOperations()
public static int TrailingZeroCount(uint value)
public static int TrailingZeroCount(int value)
```

---

### `ClassInterfaceConstraintAttribute`

**Déclaration** : `public class ClassInterfaceConstraintAttribute : Attribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/ClassInterfaceConstraintAttribute.cs`
**Nature** : attribut (`Attribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/ClassInterfaceConstraintAttribute`)

```csharp
public ClassInterfaceConstraintAttribute()
```

---

### `DisableRichTextAttribute`

**Déclaration** : `public class DisableRichTextAttribute : Attribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/DisableRichTextAttribute.cs`
**Nature** : attribut (`Attribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/DisableRichTextAttribute`)

```csharp
public DisableRichTextAttribute()
```

---

### `EaseInQuartProcessor`

**Déclaration** : `public class EaseInQuartProcessor : InputProcessor<Vector2>`
**Source** : `DiffableCs/RGame.Util/Uncapped/EaseInQuartProcessor.cs`
**Nature** : classe dérivant de `InputProcessor<Vector2>` — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/EaseInQuartProcessor`)

| Champ | Type | Offset |
|---|---|---|
| `Pow` | `int` | `0x10` |
| `Speed` | `float` | `0x14` |

```csharp
public EaseInQuartProcessor()
private static void Initialize()
public virtual Vector2 Process(Vector2 value, InputControl control)
```

---

### `EditorLookAtDebug`

**Déclaration** : `public class EditorLookAtDebug : MonoBehaviour`
**Source** : `DiffableCs/RGame.Util/Uncapped/EditorLookAtDebug.cs`
**Nature** : composant `MonoBehaviour` (8 champ(s) sérialisé(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/EditorLookAtDebug`)

| Champ | Type | Offset |
|---|---|---|
| `Target` | `Transform` | `0x20` |
| `RotateX` | `Transform` | `0x28` |
| `RotateY` | `Transform` | `0x30` |
| `RotateZ` | `Transform` | `0x38` |
| `RefreshTime` | `float` | `0x40` |
| `FireAtTarget` | `bool` | `0x44` |
| `FireCycleTime` | `float` | `0x48` |
| `Muzzleflash` | `VisualEffect` | `0x50` |

```csharp
public EditorLookAtDebug()
```

---

### `EnumeratorExtensions`

**Déclaration** : `public static class EnumeratorExtensions`
**Source** : `DiffableCs/RGame.Util/Uncapped/EnumeratorExtensions.cs`
**Nature** : classe statique d'utilitaires (1 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/EnumeratorExtensions`)

```csharp
public static IEnumerator<T> GetEnumerator(IEnumerator<T> enumerator)
```

---

### `FilterByLocalPrefabAttribute`

**Déclaration** : `public class FilterByLocalPrefabAttribute : Attribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/FilterByLocalPrefabAttribute.cs`
**Nature** : attribut (`Attribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/FilterByLocalPrefabAttribute`)

```csharp
public FilterByLocalPrefabAttribute()
```

---

### `HideInScriptableObjectAttribute`

**Déclaration** : `public class HideInScriptableObjectAttribute : Attribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/HideInScriptableObjectAttribute.cs`
**Nature** : attribut (`Attribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/HideInScriptableObjectAttribute`)

| Champ | Type | Offset |
|---|---|---|
| `ScriptableObjectClassType` | `Type` | `0x10` |

```csharp
public HideInScriptableObjectAttribute(Type scriptableObjectClassType)
public HideInScriptableObjectAttribute()
```

---

### `IndentableStringBuilder`

**Déclaration** : `public class IndentableStringBuilder`
**Source** : `DiffableCs/RGame.Util/Uncapped/IndentableStringBuilder.cs`
**Nature** : classe (3 champ(s), 72 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu ; compilé (`RGame.Util.dll/Uncapped/IndentableStringBuilder`)

| Champ | Type | Offset |
|---|---|---|
| `_stringBuilder` | `StringBuilder` | `0x10` |
| `_beginningNewLine` | `bool` | `0x18` |
| `_indentationLevel` | `int` | `0x20` |

```csharp
public IndentableStringBuilder()
public IndentableStringBuilder(int capacity)
public IndentableStringBuilder(string value)
public IndentableStringBuilder(int capacity, int maxCapacity)
public IndentableStringBuilder(string value, int capacity)
public IndentableStringBuilder(string value, int startIndex, int length, int capacity)
public IndentableStringBuilder Append(char value)
public IndentableStringBuilder Append(string value, int startIndex, int count)
public IndentableStringBuilder Append(string value)
public IndentableStringBuilder Append(sbyte value)
public IndentableStringBuilder Append(ReadOnlySpan<Char> value)
public IndentableStringBuilder Append(object value)
public IndentableStringBuilder Append(short value)
public IndentableStringBuilder Append(int value)
public IndentableStringBuilder Append(ushort value)
public IndentableStringBuilder Append(double value)
public IndentableStringBuilder Append(Char[] value)
public IndentableStringBuilder Append(float value)
public IndentableStringBuilder Append(decimal value)
public IndentableStringBuilder Append(long value)
public IndentableStringBuilder Append(uint value)
public IndentableStringBuilder Append(Char[] value, int startIndex, int charCount)
public IndentableStringBuilder Append(bool value)
public IndentableStringBuilder Append(byte value)
public IndentableStringBuilder Append(char value, int repeatCount)
public IndentableStringBuilder Append(ulong value)
public IndentableStringBuilder AppendLine(string value)
public IndentableStringBuilder AppendLine()
public IndentableStringBuilder Clear()
public void CopyTo(int sourceIndex, Span<Char> destination, int count)
public void CopyTo(int sourceIndex, Char[] destination, int destinationIndex, int count)
public int EnsureCapacity(int capacity)
public bool Equals(ReadOnlySpan<Char> span)
public bool Equals(StringBuilder sb)
public int get_Capacity()
public int get_IndentSize()
public char get_Item(int index)
public int get_Length()
public int get_MaxCapacity()
private void HandleIndentation()
public IndentableStringBuilder Indent()
public IndentableStringBuilder Insert(int index, int value)
public IndentableStringBuilder Insert(int index, Char[] value, int startIndex, int charCount)
public IndentableStringBuilder Insert(int index, decimal value)
public IndentableStringBuilder Insert(int index, double value)
public IndentableStringBuilder Insert(int index, short value)
public IndentableStringBuilder Insert(int index, Char[] value)
public IndentableStringBuilder Insert(int index, char value)
public IndentableStringBuilder Insert(int index, long value)
public IndentableStringBuilder Insert(int index, byte value)
public IndentableStringBuilder Insert(int index, bool value)
public IndentableStringBuilder Insert(int index, object value)
public IndentableStringBuilder Insert(int index, string value)
public IndentableStringBuilder Insert(int index, ulong value)
public IndentableStringBuilder Insert(int index, sbyte value)
public IndentableStringBuilder Insert(int index, float value)
public IndentableStringBuilder Insert(int index, string value, int count)
public IndentableStringBuilder Insert(int index, ushort value)
public IndentableStringBuilder Insert(int index, uint value)
public IndentableStringBuilder Insert(int index, ReadOnlySpan<Char> value)
public IndentableStringBuilder Remove(int startIndex, int length)
public IndentableStringBuilder Replace(char oldChar, char newChar)
public IndentableStringBuilder Replace(string oldValue, string newValue, int startIndex, int count)
public IndentableStringBuilder Replace(char oldChar, char newChar, int startIndex, int count)
public IndentableStringBuilder Replace(string oldValue, string newValue)
public void set_Capacity(int value)
public void set_IndentSize(int value)
public void set_Item(int index, char value)
public void set_Length(int value)
public virtual string ToString()
public string ToString(int startIndex, int length)
public IndentableStringBuilder Unindent()
```

Cité par : `RGame.VariableRegister/Uncapped/Variable.cs`

---

### `LayerAttribute`

**Déclaration** : `public class LayerAttribute : PropertyAttribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/LayerAttribute.cs`
**Nature** : attribut (`PropertyAttribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/LayerAttribute`)

```csharp
public LayerAttribute()
```

---

### `LayerMaskAttribute`

**Déclaration** : `public class LayerMaskAttribute : PropertyAttribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/LayerMaskAttribute.cs`
**Nature** : attribut (`PropertyAttribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/LayerMaskAttribute`)

| Champ | Type | Offset |
|---|---|---|
| `Type` | `LayerMaskType` | `0x10` |

```csharp
public LayerMaskAttribute()
```

---

### `LayerMaskType`

**Déclaration** : `public enum LayerMaskType`
**Source** : `DiffableCs/RGame.Util/Uncapped/LayerMaskType.cs`
**Nature** : énumération (2 valeur(s)) — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu

| Valeur | Int |
|---|---:|
| `Rendering` | 0 |
| `GameObject` | 1 |

Cité par : `RGame.Util/Uncapped/LayerMaskAttribute.cs`, `RGame/Uncapped/Render3DUnitConfig.cs`

---

### `MovingAverageFloat`

**Déclaration** : `public class MovingAverageFloat`
**Source** : `DiffableCs/RGame.Util/Uncapped/MovingAverageFloat.cs`
**Nature** : classe (4 champ(s), 6 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.Util.dll/Uncapped/MovingAverageFloat`)

| Champ | Type | Offset |
|---|---|---|
| `_total` | `float` | `0x10` |
| `_samples` | `Single[]` | `0x18` |
| `_nextIndex` | `int` | `0x20` |
| `_numSamples` | `int` | `0x24` |

```csharp
public MovingAverageFloat(int maxSamples)
public void AddSample(float value)
public bool get_FilledAllSamples()
public int get_MaxSampleCount()
public float GetMovingAverage()
public void Reset()
```

Cité par : `RGame/Uncapped/GameServerIntegration.cs`, `RGame/Uncapped/Simulation.cs`

---

### `OnlyShowInSceneEditAttribute`

**Déclaration** : `public class OnlyShowInSceneEditAttribute : Attribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/OnlyShowInSceneEditAttribute.cs`
**Nature** : attribut (`Attribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/OnlyShowInSceneEditAttribute`)

```csharp
public OnlyShowInSceneEditAttribute()
```

---

### `ParentEventDropdownSourceAttribute`

**Déclaration** : `public class ParentEventDropdownSourceAttribute : Attribute`
**Source** : `DiffableCs/RGame.Util/Uncapped/ParentEventDropdownSourceAttribute.cs`
**Nature** : attribut (`Attribute`) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/ParentEventDropdownSourceAttribute`)

```csharp
public ParentEventDropdownSourceAttribute(string dropdownValuesGetter)
public string get_DropdownValuesGetter()
```

---

### `PropertyExtensions`

**Déclaration** : `public static class PropertyExtensions`
**Source** : `DiffableCs/RGame.Util/Uncapped/PropertyExtensions.cs`
**Nature** : classe statique d'utilitaires (2 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/PropertyExtensions`)

```csharp
public static bool SetProperty(ref T backingValue, T newValue, Action onPropertyChanged = null)
public static bool SetReferenceProperty(ref T backingValue, T newValue, Action onValueChanged = null)
```

---

### `QuaternionExtensions`

**Déclaration** : `public static class QuaternionExtensions`
**Source** : `DiffableCs/RGame.Util/Uncapped/QuaternionExtensions.cs`
**Nature** : classe statique d'utilitaires (1 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/QuaternionExtensions`)

```csharp
public static bool ApproxEquals(Quaternion q0, Quaternion q1)
```

---

### `RendererExtensions`

**Déclaration** : `public static class RendererExtensions`
**Source** : `DiffableCs/RGame.Util/Uncapped/RendererExtensions.cs`
**Nature** : classe statique d'utilitaires (1 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/RendererExtensions`)

```csharp
public static bool IsViewableFrom(Renderer renderer, Camera camera)
```

---

### `SelectRandomFloatParameter`

**Déclaration** : `public class SelectRandomFloatParameter : StateMachineBehaviour`
**Source** : `DiffableCs/RGame.Util/Uncapped/SelectRandomFloatParameter.cs`
**Nature** : classe dérivant de `StateMachineBehaviour` — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/SelectRandomFloatParameter`)

| Champ | Type | Offset |
|---|---|---|
| `_minValue` | `float` | `0x18` |
| `_maxValue` | `float` | `0x1C` |
| `_parameterName` | `string` | `0x20` |

```csharp
public SelectRandomFloatParameter()
public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
```

---

### `SelectRandomIntParameter`

**Déclaration** : `public class SelectRandomIntParameter : StateMachineBehaviour`
**Source** : `DiffableCs/RGame.Util/Uncapped/SelectRandomIntParameter.cs`
**Nature** : classe dérivant de `StateMachineBehaviour` — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/SelectRandomIntParameter`)

| Champ | Type | Offset |
|---|---|---|
| `_maxValue` | `int` | `0x18` |
| `_parameterName` | `string` | `0x20` |

```csharp
public SelectRandomIntParameter()
public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
```

---

### `SharedValue`

**Déclaration** : `public static class SharedValue`
**Source** : `DiffableCs/RGame.Util/Uncapped/SharedValue.cs`
**Nature** : classe statique d'utilitaires (1 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/SharedValue`)

```csharp
public static Segment get_UpdateSegmentGameOrEditor()
```

---

### `SuspendedEventHelper`

**Déclaration** : `public abstract class SuspendedEventHelper : IDisposable`
**Source** : `DiffableCs/RGame.Util/Uncapped/SuspendedEventHelper.cs`
**Nature** : classe dérivant de `IDisposable` — *observé* (nom + membres)
**Usage** : cité par 2 fichier(s) de jeu ; compilé (`RGame.Util.dll/Uncapped/SuspendedEventHelper`)

| Champ | Type | Offset |
|---|---|---|
| `_fireEventOnEnd` | `bool` | `0x12` |
| `_playerInitiatedChange` | `bool` | `0x13` |

```csharp
protected SuspendedEventHelper(bool autoRaise)
public IDisposable BeginSuspend(bool playerInitiated)
public override void Dispose()
public void EndSuspend()
public bool get_AutoRaise()
public bool get_IsSuspended()
public void MarkForFire()
protected override void OnBeginSuspension()
protected override void OnEndSuspension()
protected abstract void OnRaiseEvent()
public void set_AutoRaise(bool value)
private void set_IsSuspended(bool value)
```

Cité par : `RGame/Uncapped/ControlGroup.cs`, `RGame/Uncapped/UnitSelector.cs`

---

### `ValidateInputExtensions`

**Déclaration** : `public static class ValidateInputExtensions`
**Source** : `DiffableCs/RGame.Util/Uncapped/ValidateInputExtensions.cs`
**Nature** : classe statique d'utilitaires (1 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/ValidateInputExtensions`)

```csharp
public static void AppendToErrorMessage(ref string errorMessage, string newError, string seperator = ", ")
```

---

### `ValidationTracker`

**Déclaration** : `public class ValidationTracker`
**Source** : `DiffableCs/RGame.Util/Uncapped/ValidationTracker.cs`
**Nature** : classe (4 champ(s), 10 membre(s)) — *observé* (nom + membres)
**Usage** : compilé (`RGame.Util.dll/Uncapped/ValidationTracker`)

| Champ | Type | Offset |
|---|---|---|
| `_errorText` | `Lazy<String>` | `0x10` |
| `_warningText` | `Lazy<String>` | `0x18` |
| `_errors` | `List<String>` | `0x20` |
| `_warnings` | `List<String>` | `0x28` |

```csharp
public ValidationTracker()
private string <Clear>b__9_0()
private string <Clear>b__9_1()
public void AddError(string error)
public void AddWarning(string warning)
public void Clear()
public string get_Errors()
public bool get_HasErrors()
public bool get_HasWarnings()
public string get_Warnings()
```

---

