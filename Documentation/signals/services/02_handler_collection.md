# services/02 — `HandlerCollection<T>` et `CollectionChange<T>`

**Namespace** : `Uncapped` (types imbriqués de `SignalRouter`).
**Fichier** : `DiffableCs/RGame/Uncapped/SignalRouter.cs`.
**Instanciation de référence** : `HandlerCollection<MapLoadedSignal>`
(groupe `RGame.dll/Uncapped/SignalRouter+HandlerCollection\`1[Uncapped/Signals/MapLoadedSignal]`).
**Adresses** : ctor `0x1817E71F0`, `Add` `0x1817E63F0`, `Remove` `0x1817E65F0`,
`Handle` `0x1817E67A0`, `HandlePendingCollectionChanges` `0x1817E6BC0`,
`IHandlerCollection.Handle(object)` `0x1817E6980`, `ToString` `0x1817F7470`.
**État** : **complet**.

---

## 1. Rôle

Détenir les handlers d'**un** type de signal et les invoquer dans l'ordre
d'abonnement, en tolérant les abonnements/désabonnements survenant **pendant**
la distribution.

---

## 2. Champs (prouvés)

| Offset | Champ | Type | Preuve |
|---:|---|---|---|
| `+0x10` | `_handlers` | `List<Action<TSignal>>` | `Handle` `mov r9,[rax+0x10]` |
| `+0x18` | `_pendingCollectionChanges` | `List<CollectionChange<TSignal>>` (créée à la demande) | `Add`/`Remove` `lea rdi,[rcx+0x18]` |
| `+0x20` | `_handlingCount` | `int` | `Handle` `inc/dec [rcx+0x20]` |

---

## 3. Méthodes et algorithmes

### 3.1 `Add(Action<TSignal>)` — `0x1817E63F0`

```text
if _handlingCount == 0:
    _handlers.Add(handler)                      // direct
else:
    if _pendingCollectionChanges == null:
        _pendingCollectionChanges = new List<CollectionChange<TSignal>>()
    _pendingCollectionChanges.Add(new CollectionChange(Add, handler))
```

Preuve : `cmp dword [rcx+0x20],0` ; branche directe `0x1817E6569`
(`_handlers` `[rcx+0x10]`, `List.Add` via `stelem` `0x180010110`) ; branche
différée `0x1817E6414` (création `List` à `+0x18`, `List.Add` `0x1800F8800`).

### 3.2 `Remove(Action<TSignal>)` — `0x1817E65F0`

Symétrique : `List.Remove` direct si `_handlingCount == 0`, sinon
`CollectionChange(Remove, handler)` mis en file.

### 3.3 `Handle(TSignal)` — `0x1817E67A0`

```text
_handlingCount++                        // inc dword [rcx+0x20]
try:
    foreach handler in _handlers:       // List<T>.Enumerator (version [r9+0x1c])
        handler(signal)                 // call [delegate+0x18]
finally:
    _handlingCount--                    // dec dword [rcx+0x20]
    HandlePendingCollectionChanges()    // 0x1817E6BC0
```

Preuve : `inc`, création de l'énumérateur `List<T>` (`mov eax,[r9+0x1c]` =
version), boucle `call 0x182E77FC0` (`MoveNext`) puis `call rax` (délégué),
`dec`, `call 0x1817E6BC0`.

**Ordre** : index 0 → `Count-1` de `_handlers` = **ordre d'abonnement**.

### 3.4 `HandlePendingCollectionChanges()` — `0x1817E6BC0`

```text
if _handlingCount != 0: return
if _pendingCollectionChanges == null: return
foreach change in _pendingCollectionChanges:
    if change.Type == Add: Add(change.Handler)        // 0x1817E63F0
    else:                  Remove(change.Handler)      // 0x1817E65F0
_pendingCollectionChanges.Clear()
```

### 3.5 `IHandlerCollection.Handle(object)` — `0x1817E6980`

Utilisé par `PostSignal(object)`. Itère `_handlers` et, pour chaque délégué,
**déballe** le signal boxé avec vérification :

```text
if signal == null: throw NullReferenceException
if signal.GetType() != typeof(TSignal):
    throw new InvalidCastException()        // 0x1805E4D90
handler((TSignal)signal)
```

Preuve : comparaison `[box+0x40]` (méthode table) vs `[TSignal+0x40]`.

### 3.6 `CollectionChange<TSignal>` (struct `[IsReadOnly]`)

| Champ | Type | Valeur |
|---|---|---|
| `Type` | `ChangeType` | `Add = 0`, `Remove = 1` |
| `Handler` | `Action<TSignal>` | handler concerné |

> Les deux champs sont génériques : le dump affiche `//Field offset: 0x0` pour
> les deux (artefact de générique construit, **pas** un vrai offset). Le ctor
> de référence (`CollectionChange<MapLoadedSignal>`) est `0x1818AD150`.

---

## 4. Comportement observable

| Situation | Résultat |
|---|---|
| handler ajouté hors distribution | prend effet immédiatement, appelé au prochain post |
| handler ajouté **pendant** `Handle` | mis en file ; **pas** appelé pour le signal courant ; appliqué après |
| handler retiré **pendant** `Handle` | **appelé** quand même pour le signal courant (déjà dans la liste) ; retiré après |
| handler qui lève | distribution interrompue ; `_handlingCount` décrémenté ; changements en attente appliqués |
| réentrance (`PostSignal` dans un handler) | `_handlingCount` > 1 ; la même liste est re-parcourue depuis le début |
| itération | `List<T>.Enumerator` vérifie la version : mais aucune modification directe ne survient (Add/Remove différés), donc pas d'`InvalidOperationException` |

---

## 5. Points d'entrée

Aucun : `HandlerCollection<T>` est **privée** de `SignalRouter`. On n'y accède
que via `Add`/`Remove`/`PostSignal` du routeur. Pour l'étendre (priorité,
handlers faibles), il faut modifier cette classe.

---

## 6. Contraintes

- `_handlers` en ordre d'insertion (pas de tri) ;
- pas de déduplication ;
- `_pendingCollectionChanges` allouée seulement au premier ajout différé ;
- `_handlingCount` n'est pas un verrou (récursion autorisée) ;
- non thread-safe.

---

## 7. Exemples techniques

```csharp
var router = new SignalRouter();

router.AddSignalReceiver<MapLoadedSignal>(_ => Console.WriteLine("A"));
router.AddSignalReceiver<MapLoadedSignal>(_ => Console.WriteLine("B"));
router.PostSignal(default(MapLoadedSignal));         // A puis B
```

Réentrance/retrait (voir [`../06_recettes.md`](../06_recettes.md) §2 pour les
assertions attendues).

---

## 8. Réimplémentation (code propre)

```csharp
using System;
using System.Collections.Generic;

namespace Uncapped
{
    public sealed partial class SignalRouter
    {
        private sealed class HandlerCollection<TSignal> : IHandlerCollection
        {
            private readonly List<Action<TSignal>> _handlers = new List<Action<TSignal>>();
            private List<CollectionChange<TSignal>> _pendingCollectionChanges;
            private int _handlingCount;

            public void Add(Action<TSignal> handler)
            {
                if (_handlingCount == 0)
                {
                    _handlers.Add(handler);
                }
                else
                {
                    (_pendingCollectionChanges ??= new List<CollectionChange<TSignal>>())
                        .Add(new CollectionChange<TSignal>(CollectionChange<TSignal>.ChangeType.Add, handler));
                }
            }

            public void Remove(Action<TSignal> handler)
            {
                if (_handlingCount == 0)
                {
                    _handlers.Remove(handler);
                }
                else
                {
                    (_pendingCollectionChanges ??= new List<CollectionChange<TSignal>>())
                        .Add(new CollectionChange<TSignal>(CollectionChange<TSignal>.ChangeType.Remove, handler));
                }
            }

            public void Handle(TSignal signal)
            {
                _handlingCount++;
                try
                {
                    foreach (Action<TSignal> handler in _handlers)
                        handler(signal);
                }
                finally
                {
                    _handlingCount--;
                    HandlePendingCollectionChanges();
                }
            }

            private void HandlePendingCollectionChanges()
            {
                if (_handlingCount != 0) return;
                if (_pendingCollectionChanges == null) return;

                foreach (CollectionChange<TSignal> change in _pendingCollectionChanges)
                {
                    if (change.Type == CollectionChange<TSignal>.ChangeType.Add)
                        Add(change.Handler);
                    else
                        Remove(change.Handler);
                }
                _pendingCollectionChanges.Clear();
            }

            void IHandlerCollection.Handle(object signal)
            {
                if (signal == null) throw new NullReferenceException();
                if (signal.GetType() != typeof(TSignal))
                    throw new InvalidCastException();
                Handle((TSignal)signal);
            }

            public override string ToString() => $"HandlerCollection<{typeof(TSignal).Name}>[{_handlers.Count}]";
        }

        [IsReadOnly]
        private readonly struct CollectionChange<TSignal>
        {
            internal enum ChangeType { Add = 0, Remove = 1 }

            public ChangeType Type { get; }
            public Action<TSignal> Handler { get; }

            public CollectionChange(ChangeType type, Action<TSignal> handler)
            {
                Type = type;
                Handler = handler;
            }
        }
    }
}
```

> `[IsReadOnly]` est un attribut IL2CPP ; en C# « propre » un `readonly struct`
> suffit.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_handlers@0x10`, `_pendingCollectionChanges@0x18`, `_handlingCount@0x20` | prouvé | `0x1817E67A0`, `0x1817E63F0`, `0x1817E65F0` |
| ordre d'abonnement | prouvé | `Handle` itère `List<T>.Enumerator` |
| Add/Remove différés pendant `Handle` | prouvé | `cmp [rcx+0x20],0` + file `+0x18` |
| unbox vérifié | prouvé | `0x1817E6980` |
| `CollectionChange` `Add=0`/`Remove=1` | prouvé | `0x1817E6BC0` (`cmp eax,1`) |

État : **complet**.

---

## 10. Voir aussi

- [`01_signalrouter.md`](01_signalrouter.md)
- [`../fonctions/02_handler_collection_et_ordre.md`](../fonctions/02_handler_collection_et_ordre.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)