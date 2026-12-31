# fonctions/01 — Cœur du routeur (`SignalRouter`)

**Rôle** : preuve et réimplémentation des méthodes du bus, instruction par
instruction utile.

**État** : **complet**.

---

## 1. `SignalRouter()` — `0x183E57DA0`

```text
_typeLookup         = new Dictionary<Type,int>()     // stocké à this+0x10
_handlerCollections = new List<IHandlerCollection>() // stocké à this+0x18
```

Extrait désassemblé commenté :

```asm
lea  rcx,[rip+…]          ; TypeInfo:Dictionary<Type,int>
call 0x180601AA0          ; Activator / newobj
mov  rdx,[rip+…]
call 0x182D4E4E0          ; Dictionary<Type,int>..ctor
lea  r8,[rdi+0x10]
mov  [r8],rbx             ; this._typeLookup = dict
…
lea  rcx,[rip+…]          ; TypeInfo:List<IHandlerCollection>
call 0x1819A2160          ; List<IHandlerCollection>..ctor
lea  r8,[rdi+0x18]
mov  [r8],rbx             ; this._handlerCollections = list
```

---

## 2. `AddSignalReceiver<TSignal>(Action<TSignal>)` — `0x1811F2090`

```csharp
if (!_typeLookup.TryGetValue(typeof(TSignal), out int index))
{
    index = _handlerCollections.Count;
    _typeLookup[typeof(TSignal)] = index;
    _handlerCollections.Add(new HandlerCollection<TSignal>());
}
((HandlerCollection<TSignal>)_handlerCollections[index]).Add(action);
```

Instructions clés :

| Adresse | Sens |
|---|---|
| `0x1811F2107` | chargement `TypeInfo:Type` (`0x186B163F0`) |
| `0x1811F2210` | `Type.GetTypeFromHandle` (`0x1835B3200`) |
| `0x1811F2248` | `Dictionary.FindValue` (`0x182D83450` — surcharge) |
| `js 0x1811F2333` | type absent → création |
| `0x1811F2311`/`0x1811F231D` | récupération de la collection |
| `0x1811F2320` | `HandlerCollection<T>.Add` (`0x1817E63F0`) |

**Partage** : une seule adresse pour **tous** les `TSignal` (120 instantiations
dans `il2cpp.json`) → la réimplémentation générique est fidèle.

---

## 3. `RemoveSignalReceiver<TSignal>(Action<TSignal>)` — `0x1811F4D00`

```csharp
if (_typeLookup.TryGetValue(typeof(TSignal), out int index))
    ((HandlerCollection<TSignal>)_handlerCollections[index]).Remove(action);
```

- `js` (`0x1811F4E0D`) → retour immédiat si le type n'est pas enregistré.
- 75 instantiations, **une** adresse → partage.

---

## 4. `PostSignal<TSignal>(TSignal)` — ex. `0x1811F3260`

```csharp
if (_typeLookup.TryGetValue(typeof(TSignal), out int index))
    ((HandlerCollection<TSignal>)_handlerCollections[index]).Handle(signal);
```

Extrait (MapLoadedSignal) :

```asm
mov  rdi,rdx                 ; rdi = signal
mov  rbp,[r14+0x10]          ; _typeLookup
call 0x182D548F0             ; FindValue
js   0x1811F3412             ; non trouvé -> return
mov  rbx,[r14+0x18]          ; _handlerCollections
mov  rax,[rbx+0x10]          ; List._items
mov  rbx,[rbx+rdx*8+0x20]    ; collection[index]
call 0x1817E67A0             ; HandlerCollection<MapLoadedSignal>.Handle
```

**11 variantes** de `PostSignal<T>` dans `il2cpp.json` (117 instantiations) :
la différence est l'**ABI** du paramètre (taille du struct), pas l'algorithme.

---

## 5. `PostSignal(object)` — `0x183E57C80`

```csharp
if (signal == null) return;
Type t = signal.GetType();
if (_typeLookup.TryGetValue(t, out int index))
    _handlerCollections[index].Handle(signal);   // IHandlerCollection
```

- `test rbx,rbx ; je return` : `null` ignoré.
- `mov rcx,[rbx] ; add rcx,0x20 ; call 0x180603300` : obtient le `Type` réel.
- `call 0x180013E00` : dispatch d'interface `IHandlerCollection.Handle(object)`.
- Unbox vérifié dans l'implémentation (`0x1817E6980`) : `InvalidCastException`
  (`0x1805E4D90`) si le type boxé diffère de `TSignal`.

---

## 6. Réimplémentation complète du cœur

Voir [`../services/01_signalrouter.md`](../services/01_signalrouter.md) §8
(code C# complet, y compris `HandlerCollection<T>`).

Points à respecter impérativement :

1. `_typeLookup` : `Dictionary<Type,int>` (pas `Dictionary<Type,object>`).
2. `_handlerCollections` : `List<IHandlerCollection>` indexée par l'entier.
3. `AddSignalReceiver` crée la collection **au premier abonné**.
4. `PostSignal` ne lève jamais si le type est absent.
5. `PostSignal(object)` ignore `null` et vérifie le type au déballage.

---

## 7. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs `+0x10`/`+0x18` | prouvé | `0x183E57DA0` |
| `AddSignalReceiver` unique | prouvé | `0x1811F2090` (1 VA / 120 inst.) |
| `RemoveSignalReceiver` unique | prouvé | `0x1811F4D00` (1 VA / 75 inst.) |
| `PostSignal<T>` 11 variantes | prouvé | `il2cpp.json` |
| no-op si type absent | prouvé | `js` dans les deux `PostSignal` |

État : **complet**.

---

## 8. Voir aussi

- [`02_handler_collection_et_ordre.md`](02_handler_collection_et_ordre.md)
- [`../services/01_signalrouter.md`](../services/01_signalrouter.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)