# Conversion implicite (Bindy)

## 1. `IValueConverter.CanConvert(Type source, Type target)` — 0x183AF2B60 & co

```csharp
return source == sourceType && target == targetType;
```

Chaque convertisseur du jeu implémente exactement cette égalité.

## 2. `DoubleToStringConverter.Convert(object value, Type target)` — 0x183AF2D30

```csharp
return Convert.ToDouble(value).ToString("F0");
```

Dépendances : `TypeInfo:Convert`, `TypeInfo:Number`, `"F0"`.

## 3. `EnumArrayToAbstractEnumArrayConverter.Convert` — 0x183AF3100

```csharp
Enum[] src = (Enum[])value;
Enum[] dst = new Enum[src.Length];
for (int i = 0; i < src.Length; i++) dst[i] = (Enum)src[i];
return dst;
```

Dépendances : `TypeInfo:Enum[]`, `TypeInfo:Enum`, `TypeInfo:Array`.

## 4. `EnumValueToAbstractEnumConverter.Convert` — 0x183AF3640

```csharp
return (Enum)value;
```

## 5. `LocalizedStringArrayToStringArrayConverter.Convert` — 0x183AF39F0

```csharp
LocalizedString[] src = (LocalizedString[])value;
string[] dst = new string[src.Length];
for (int i = 0; i < src.Length; i++) dst[i] = src[i].GetLocalizedString();
return dst;
```

(`Func<LocalizedString,string>` prouvé.)

## 6. `LocalizedStringToSingleElementStringArrayConverter.Convert` — 0x183AF4020

```csharp
return new[] { ((LocalizedString)value).GetLocalizedString() };
```

## 7. `LocalizedStringToStringConverter.Convert` — 0x183AF4420

```csharp
string s = ((LocalizedString)value).GetLocalizedString();
return string.IsNullOrEmpty(s)
    ? "<color=#ff00ffff>[LOC]</color>Empty"
    : s;
```

## 8. `StringToSingleElementStringArrayConverter.Convert` — 0x183AF47F0

```csharp
return new[] { (string)value };
```

## 9. `UintToStringConverter` / `UlongToStringConverter.Convert` — 0x183746460

```csharp
return SafeToString(value);      // value?.ToString() ?? string.Empty
```

## 10. `SafeToString(object)` — 0x183746460

```csharp
return value == null ? string.Empty : value.ToString();
```

## 11. Ordre de résolution (rappel)

`BindableExtensions.CanSendTo` teste dans cet ordre : types égaux → transformeur
explicite (`CanFormat`) → convertisseur implicite (`ConverterRegistry`). Un
convertisseur trop général (ex. `object → string`) masquerait les suivants.

## 12. Cas limites

- `CanConvert` n'accepte **pas** l'héritage : `float` n'est pas `double`.
- `LocalizedStringToString` renvoie le fallback coloré si la chaîne est vide.
- `EnumArrayToAbstractEnumArray` et `EnumValueToAbstractEnum` conservent le type
  d'origine (cast `Enum`).
- `SafeToString` ne lève jamais.