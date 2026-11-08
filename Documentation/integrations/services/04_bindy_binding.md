# Binding Bindy (base)

**Identité** : `Uncapped.UI.Doozy.Runtime.Bindy.{BindableAttribute,
BindSourceAttribute, BindableExtensions, Binding, BindingCollection,
BindyValueExtensions, ConnectionTypeExtensions, IBindingCollectionSource}` —
`RGame.UI.DoozyRuntime.Bindy.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame.UI.DoozyRuntime.Bindy/Uncapped/UI/Doozy/Runtime/Bindy/*.cs` ;
désassemblage `_integ_dis_bindy.u8.txt`.

## 1. Rôle et frontière

Adapter **Doozy Bindy** au jeu : marquer les propriétés bindables
(`[Bindable]`), porter une collection de `Binding` par `ViewModel`, valider les
connexions et produire des erreurs lisibles. **Ne possède pas** le moteur de
bind (`Doozy.Runtime.Bindy.Bind`, `Bindable`, `BindyValue`) qui vient de la
bibliothèque.

## 2. Cartographie

| Type | Nature | Champs |
|---|---|---|
| `BindableAttribute` | `Attribute`, `[AttributeUsage(Property)]`, `[Conditional("UNITY_EDITOR")]`, `[IncludeMyAttributes]` | — |
| `BindSourceAttribute` | `Attribute`, `[AttributeUsage(12)]`, `[Conditional]` | — |
| `BindableExtensions` | static `[Extension]` | — |
| `Binding` | classe | `_source` 0x10, `_targets` (`List<Bindable>`) 0x18, `_bind` (`Bind`) 0x20 |
| `BindingCollection` | `IEnumerable<Binding>` | `_initialized` 0x10, `_bindings` (`List<Binding>`) 0x18 |
| `BindyValueExtensions` | static `[Extension]` | — |
| `ConnectionTypeExtensions` | static `[Extension]` | — |
| `IBindingCollectionSource` | interface | `BindingCollection Bindings { get; }` |

## 3. Flux d'exécution

Voir [`../02_flux_execution.md`](../02_flux_execution.md) §2 :

```
ViewModel.Set(ref champ, valeur, "Nom")  → UpdateBindings("Nom")
  → BindingCollection.Update(context, "Nom")
      → Update_Impl("Nom") → pour chaque Binding dont une cible porte ce nom : Create/Initialize
Binding.Create()  → _bind = Bind.GetBind(BindId) ; _bind.Initialize() ; sinon Debug.LogError("Binding error: …")
Binding.Initialize() → _bind.AddBindable(b) pour chaque source/target
Binding.InjectContext(go) → b.SetTarget(go)
Binding.Release() → _bind.RemoveBindable(b)
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Binding.Create` | `Doozy.Runtime.Bindy.Bind` | `BindId` | `Bind` |
| `BindableExtensions.CanSendTo` | `ConverterRegistry` | source/target | `(bool, error, hint)` |
| `BindableExtensions.SetTargetFromMemberInfo` | réflexion | `MemberInfo` (`PropertyInfo`/`FieldInfo`) | cible liée |
| `BindyValueExtensions.IsVariableBindable` | `GetCustomAttribute<BindableAttribute>` | membre | booléen |
| `ConnectionTypeExtensions.IsCompatibleWith` | `PropertyInfo`/`FieldInfo` | `ConnectionType` | booléen |

## 5. Points d'entrée

- `[Bindable]` sur une propriété de `ViewModel` ⇒ exposée au binding.
- `BindingCollection.Update/UpdateAll` : propagation.
- `BindableExtensions.CanSendTo` : diagnostic éditeur.

## 6. Contraintes

- `BindingCollection` non initialisée : `Update` est un no-op.
- `SetTargetFromMemberInfo` n'accepte que `PropertyInfo` et `FieldInfo`, sinon :
  `"{0} is not a valid variable type to set on {1}. Only {2} and {3} are supported"`.
- `[Bindable]` est `[Conditional("UNITY_EDITOR")]` : l'attribut **disparaît**
  du build ; `IsVariableBindable` (éditeur) teste l'attribut, le runtime ne
  l'utilise pas.
- Les messages de `GetBindingError`/`CanSendTo` sont **destinés à l'éditeur**.

## 7. Exemples techniques

```csharp
public abstract class ViewModel : UIObject, IBindingCollectionSource, ICreateHandler
{
    protected BindingCollection _bindings;      // 0x40
    public virtual BindingCollection Bindings => _bindings;

    protected bool Set<T>(ref T backing, T value, string name = null, string[] alsoUpdate = null)
    {
        if (EqualityComparer<T>.Default.Equals(backing, value)) return false;
        backing = value;
        if (name != null) UpdateBindings(name, alsoUpdate);
        return true;
    }
}
```

Messages exacts utiles :

```
"{0} is unset but should be set to '{1}'"
"Variable is set to '{0}' but \"{1}\" is actually a '{2}'"
"Could not find a property or field named \"{0}\" on '{1}' - was it deleted?!"
"No target variable specified for <nom> should be marked with a [BindableAttribute]"
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_bindy.u8.txt 0x183AF6780 0x183AF6BD0 0x183AF71D0 0x183AF94D0 0x183AF54C0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Binding.Create` = `Bind.GetBind(BindId)` + `Initialize` | prouvé | 0x183AF6780 |
| `Binding.Initialize` = `AddBindable` par bindable | prouvé | 0x183AF6BD0 |
| `Binding.Release` = `RemoveBindable` | prouvé | 0x183AF6FE0 |
| `IsValid` produit un rapport multi-lignes | prouvé | 0x183AF71D0 (chaînes exactes) |
| `CanSendTo` renvoie `(bool, error, hint)` | prouvé | 0x183AF54C0 |
| `IsVariableBindable` teste `[Bindable]` | prouvé | 0x183AF98B0 (`GetCustomAttribute`) |

**État** : complet.