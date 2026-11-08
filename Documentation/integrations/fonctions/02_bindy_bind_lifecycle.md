# Cycle de vie d'un binding

## 1. `Binding.Create()` — 0x183AF6780

```csharp
if (_bind != null && _bind.IsValid) return;          // déjà créé
_bind = Bind.GetBind(BindId);                        // Doozy
if (_bind == null) { /* erreur */ return; }
if (!_bind.Initialize()) {
    Debug.LogError("Binding error: " + source.name + " on " + target.name
                   + " (" + GetBindingError(...) + ")");
}
```

Messages exacts (chaînes indexées) : `" on "`, `"<unassigned source>"`,
`"Binding error: "`.

## 2. `Binding.Initialize()` — 0x183AF6BD0

```csharp
foreach (Bindable b in SourceAndTargetBindables)     // propriété itérateur 0x183AF66D0
    _bind.AddBindable(b);
```

## 3. `Binding.InjectContext(GameObject go)` — 0x183AF6DC0

```csharp
foreach (Bindable b in SourceAndTargetBindables)
    b.SetTarget(go);                                 // Doozy
```

## 4. `Binding.Release()` — 0x183AF6FE0

```csharp
foreach (Bindable b in SourceAndTargetBindables)
    _bind.RemoveBindable(b);
```

## 5. `Binding.IsValid(ref string errorMsg)` — 0x183AF71D0

Construit un `StringBuilder` multi-lignes :

```text
Source Binding <nom> is missing <champ>!
[<cible>] (<type>) is expected to be a Receiver but is incorrectly configured as '<type>'
Target Binding [<nom>] has missing <champ>!
…
```

Chaînes exactes (prouvées) : `"] ("`, `""] is expected to be a Sender but is
incorrectly configured as "`, `"] "`, `"] has missing "`, `"!"`,
`""] is expected to be a Receiver but is incorrectly configured as '"`,
`"Source is missing "`, `"Target ["`, `"BindyValue"`, `"Target Binding ["`,
`"Source Binding "` + `Environment.NewLine`.

## 6. `BindingCollection.Update(GameObject, string)` — 0x183AF89E0

```csharp
if (!_initialized) return;
Update_Impl(variableName);                            // 0x183AF8E80
```

`Update_Impl(name)` : pour chaque `Binding`, si une cible porte ce nom,
`Create()` puis `Initialize()`.

`UpdateAll(context)` — 0x183AF8940 → `UpdateAll_Impl()` (0x183AF8EC0) :
`foreach b: b.Create(); b.Initialize();`

`Create()` (0x183AF81F0) : `foreach b: b.Create()`.
`Initialize()` (0x183AF8340) : `foreach b: b.Initialize()`.
`InjectContext(go)` (0x183AF8AC0) : `foreach b: b.InjectContext(go)`.
`Release()` (0x183AF8C20) : `foreach b: b.Release()`.

## 7. `BindingCollection.FindSourceBinding(string, object, VariableType)` — 0x183AF8680

```csharp
foreach (Binding b in _bindings)
    if (b.Source != null && b.Source.variableName == name &&
        (variableType == default || b.Source.variableType == variableType))
        return b;
return null;
```

`FindSourceBindable` (0x183AF84A0) : même recherche mais retourne le
`Bindable` source.

## 8. `BindyValueExtensions.GetBindingError(BindyValue)` — 0x183AF94D0

```csharp
if (IsNullOrWhiteSpace(v.variableName))
    return "No target variable specified for " + owner + " should be marked with a [BindableAttribute]";
if (v.type == null)   return $"{owner} is unset but should be set to '{expected}'";
if (v.type != expected) return $"Variable is set to '{v.type}' but \"{name}\" is actually a '{expected}'";
if (!IsVariableBindable(v)) return $"Could not find a property or field named \"{name}\" on '{owner}' - was it deleted?!";
return null;
```

## 9. `BindableExtensions.CanSendTo(source, target, out error, out hint)` — 0x183AF54C0

```csharp
if (source.connectionType != ConnectionType.Sender)   { error = "Source … must be configured as a sender" ; … }
if (target.connectionType != ConnectionType.Receiver) { error = "… must be configured as a receiver" ; … }
if (!source.hasValue)  { error = "Source is not set" ; … }
if (!target.hasValue)  { error = "Target is not set" ; … }
if (source.valueType == target.valueType) return true;
if (target.hasTransformer) {
    if (target.transformer.CanFormat(source.valueType, target.valueType)) return true;
    error = "You have picked an incompatible transformer. …";
}
if (ConverterRegistry.GetConverter(source.valueType, target.valueType) != null) return true;
error = "No implicit converter exists that can convert from '<source>' to '<target>'";
```

## 10. Cas limites

- `_initialized == false` : `Update`/`UpdateAll` silencieusement ignorés.
- `Binding.Create` appelé deux fois : le second appel est idempotent si
  `_bind` existe.
- `CanSendTo` exige **sender → receiver** : un binding inversé échoue.
- Les messages contiennent des `\n` : ne pas les afficher tels quels dans un
  `Debug.Log` (utiliser `LogWarning`).