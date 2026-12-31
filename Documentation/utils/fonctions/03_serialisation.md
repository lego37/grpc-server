# Sérialisation et séquences

## 1. `JsonArrayHelper.ToJson<T>(T[] array[, bool prettyPrint])` — 0x1814BB6B0 / 0x1814BB780

```csharp
return JsonUtility.ToJson(new Wrapper<T> { Items = array }, prettyPrint);
```

- **Preuve** : allocation d'un `Wrapper<T>` (`0x180601AA0`), puis
  `jmp 0x185119630` = `UnityEngine.JsonUtility.ToJson(Object, Boolean)`.
- Sortie : `{"Items":[…]}`.

## 2. `JsonArrayHelper.FromJson<T>(string json)` — 0x1814BB640

```csharp
return JsonUtility.FromJson<Wrapper<T>>(json).Items;
```

- **Preuve** : appel générique partagé `JsonUtility.FromJson<T>`
  (`0x1814C4310`/`0x1814C41F0`), puis retour du champ `Items` (`[rax+0x10]`).

## 3. `DeepCloneHelper.DeepClone<T>(T obj)` — 0x1813D3460

```csharp
var fmt = new BinaryFormatter();
using var ms = new MemoryStream();
fmt.Serialize(ms, obj);
ms.Position = 0;
return (T)fmt.Deserialize(ms);
```

- **Preuve** : `TypeInfo:BinaryFormatter`, `TypeInfo:MemoryStream`,
  `IDisposable` ; `Serialize` puis `Deserialize`.

## 4. `EnumerableExtensions.ExactlyOne<T>(IEnumerable<T>)` — 0x1814234C0 etc.

```csharp
using var e = items.GetEnumerator();
if (!e.MoveNext()) throw new Exception("Sequence doesn't contain exactly one element");
T value = e.Current;
if (e.MoveNext())  throw new Exception("Sequence doesn't contain exactly one element");
return value;
```

`ExactlyOneOrDefault` : idem mais `return default;` si la séquence est vide.
`HasExactlyOne` : `e.MoveNext() && !e.MoveNext()`.

- **Preuve** : `TypeInfo:IEnumerator`, message indexé exact.

## 5. `EnumerableExtensions.AllOrNothing / AnyOrNothing<T>(IEnumerable<T>, Func<T,bool>)` — 0x181423380 / 0x1814233F0

```csharp
// AllOrNothing : renvoie items si TOUS satisfont, sinon vide
// AnyOrNothing : renvoie items si AU MOINS UN satisfait, sinon vide
```

- **Preuve** : prédicat + séquence retournée (paresseux).
- Instanciation concrète : `AnyOrNothing<ValueTuple<IntKey<object>,uint>>`
  (0x1814233F0).