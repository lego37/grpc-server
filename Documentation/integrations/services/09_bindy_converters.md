# Convertisseurs implicites Bindy (`Uncapped.UI`)

**Identité** : `DoubleToStringConverter`,
`EnumArrayToAbstractEnumArrayConverter`, `EnumValueToAbstractEnumConverter`,
`LocalizedStringArrayToStringArrayConverter`,
`LocalizedStringToSingleElementStringArrayConverter`,
`LocalizedStringToStringConverter`, `StringToSingleElementStringArrayConverter`,
`UintToStringConverter`, `UlongToStringConverter` — `RGame.UI.DoozyRuntime.Bindy.dll`
— **prouvé**.
**Sources** : `DiffableCs/RGame.UI.DoozyRuntime.Bindy/Uncapped/UI/*Converter.cs` ;
`_integ_dis_conv.u8.txt` + `_integ_conv_report.u8.txt`.

## 1. Rôle et frontière

Assurer les conversions **implicites** entre types de bindings (double→string,
enum→enum abstrait, `LocalizedString`→string, etc.) sans transformeur dédié.
**Ne possède pas** le registre (`Doozy.ConverterRegistry`).

## 2. Cartographie

Tous implémentent `IValueConverter` (`Doozy`) et :

| Membre | Valeur |
|---|---|
| `registerToConverterRegistry` | `true` (corps partagé `0x1806D5BA0`) |
| `sourceType` / `targetType` | `Type` retourné par le getter (voir tableau) |
| `CanConvert(Type s, Type t)` | `s == sourceType && t == targetType` |
| `Convert(object value, Type target)` | conversion |

| Convertisseur | `sourceType` | `targetType` | `Convert` |
|---|---|---|---|
| `DoubleToStringConverter` | `double` | `string` | `Convert.ToDouble(value).ToString("F0")` |
| `EnumArrayToAbstractEnumArrayConverter` | `Enum[]` | `Enum[]` | mappe chaque `Enum` vers son type abstrait |
| `EnumValueToAbstractEnumConverter` | `Enum` | `Enum` | `(Enum)value` |
| `LocalizedStringArrayToStringArrayConverter` | `LocalizedString[]` | `string[]` | `.Select(ls => ls.GetLocalizedString())` |
| `LocalizedStringToSingleElementStringArrayConverter` | `LocalizedString` | `string[]` | `new[]{ ls.GetLocalizedString() }` |
| `LocalizedStringToStringConverter` | `LocalizedString` | `string` | `ls.GetLocalizedString()` ; vide → `"<color=#ff00ffff>[LOC]</color>Empty"` |
| `StringToSingleElementStringArrayConverter` | `string` | `string[]` | `new[]{ str }` |
| `UintToStringConverter` | `uint` | `string` | `SafeToString(value)` |
| `UlongToStringConverter` | `ulong` | `string` | `SafeToString(value)` |

`SafeToString(object)` (`0x183746460`) : `value?.ToString() ?? string.Empty`.

## 3. Flux d'exécution

`Convert` est appelé par le `ConverterRegistry` de Doozy quand aucun
transformeur explicite ne couvre la paire `(source, target)` (voir
`BindableExtensions.CanSendTo`, `0x183AF54C0`).

Séquence typique :

```
CanSendTo(source, target)
  → si source.type == target.type : OK
  → sinon ConverterRegistry.GetConverter(source.type, target.type)
      → si un convertisseur existe : OK (conversion implicite)
      → sinon erreur "No implicit converter exists that can convert from … to …"
```

## 4. Dépendances

| Convertisseur | Dépend de |
|---|---|
| `DoubleToString` | `Convert.ToDouble`, `ToString("F0")` |
| `EnumArrayToAbstractEnumArray` | `System.Enum`, `System.Array` |
| `EnumValueToAbstractEnum` | `System.Enum` |
| `*LocalizedString*` | `LocalizedString.GetLocalizedString()` (0x1847A0F40) |
| `Uint/UlongToString` | `SafeToString` (0x183746460) |

## 5. Points d'entrée

Ajouter un `IValueConverter` avec `registerToConverterRegistry => true` le rend
**global** (voir [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md) §4).

## 6. Contraintes

- `CanConvert` est une **égalité stricte** de types (pas d'héritage).
- Ordre de résolution : le premier convertisseur compatible gagne ; un
  convertisseur trop général masque les autres.
- `LocalizedStringToString` a un **fallback visible** en cas de chaîne vide
  (`"<color=#ff00ffff>[LOC]</color>Empty"`).
- Ces convertisseurs sont **stateless**.

## 7. Exemples techniques

```csharp
public class UintToStringConverter : IValueConverter
{
    public override bool registerToConverterRegistry => true;
    public override Type sourceType => typeof(uint);
    public override Type targetType   => typeof(string);
    public override bool CanConvert(Type s, Type t) => s == sourceType && t == targetType;
    public override object Convert(object value, Type target) => SafeToString(value);
}
```

## 8. Recettes

```powershell
python -u _integ_vadump.py
$v = Get-Content _integ_va_conv.txt
python -u il2cpp_disasm.py @v > _integ_dis_conv.txt 2>&1
python -u _integ_conv_report.py
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `CanConvert` = égalité stricte | prouvé | 0x183AF2B60 (`cmp` source/target) |
| `registerToConverterRegistry` = `true` | prouvé | corps partagé 0x1806D5BA0 |
| `DoubleToString` = `"F0"` | prouvé | 0x183AF2D30 (`"F0"`, `Number`) |
| `LocalizedString*` = `GetLocalizedString` | prouvé | 0x183AF39F0 (`Func<LocalizedString,string>`) |
| fallback `[LOC]Empty` | prouvé | 0x183AF4420 (`"<color=#ff00ffff>[LOC]</color>Empty"`) |
| `Uint/UlongToString` = `SafeToString` | prouvé | 0x183746460 |

**État** : complet.