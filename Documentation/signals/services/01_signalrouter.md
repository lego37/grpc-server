# services/01 — `SignalRouter` (le bus)

**Namespace** : `Uncapped` (pas `Uncapped.Signals`).
**Fichier** : `DiffableCs/RGame/Uncapped/SignalRouter.cs`.
**Adresses** : ctor `0x183E57DA0`, `PostSignal(Object)` `0x183E57C80`,
`AddSignalReceiver<T>` `0x1811F2090` (partagé), `RemoveSignalReceiver<T>`
`0x1811F4D00` (partagé), `PostSignal<T>` 11 variantes (ex. `MapLoadedSignal`
`0x1811F3260`).
**État** : **complet**.

---

## 1. Rôle

Bus d'événements **typé** : à chaque type de signal correspond **une**
collection de handlers. Publier = retrouver la collection par `Type` et
l'invoquer. Aucun catalogue, aucun ID, aucune chaîne.

---

## 2. Champs (prouvés)

| Offset | Champ | Type | Preuve |
|---:|---|---|---|
| `+0x10` | `_typeLookup` | `Dictionary<Type, int>` | ctor `0x183E57DA0` |
| `+0x18` | `_handlerCollections` | `List<IHandlerCollection>` | ctor `0x183E57DA0` |

Le ctor alloue `Dictionary<Type,int>` (`TypeInfo 0x186B400A0`) et le stocke à
`+0x10`, puis `List<IHandlerCollection>` (`TypeInfo 0x186ADD9E0`) à `+0x18`.

---

## 3. API et algorithmes

### 3.1 `AddSignalReceiver<TSignal>(Action<TSignal>)` — `0x1811F2090`

```text
index = FindValue(_typeLookup, typeof(TSignal))
if index < 0:
    index = _handlerCollections.Count
    _typeLookup[typeof(TSignal)] = index
    _handlerCollections.Add(new HandlerCollection<TSignal>())
((HandlerCollection<TSignal>)_handlerCollections[index]).Add(handler)
```

Preuve : `0x1811F2090` — `GetTypeFromHandle` `0x1835B3200`,
`Dictionary.FindValue` `0x182D548F0`, `js` vers la branche de création
(`0x1811F21D3`), `List.Add` `0x1819A2160`, puis `HandlerCollection<T>.Add`.

### 3.2 `RemoveSignalReceiver<TSignal>(Action<TSignal>)` — `0x1811F4D00`

```text
index = FindValue(_typeLookup, typeof(TSignal))
if index >= 0:
    ((HandlerCollection<TSignal>)_handlerCollections[index]).Remove(handler)
// sinon : no-op
```

### 3.3 `PostSignal<TSignal>(TSignal)` — ex. `0x1811F3260`

```text
index = FindValue(_typeLookup, typeof(TSignal))
if index >= 0:
    ((HandlerCollection<TSignal>)_handlerCollections[index]).Handle(signal)
// sinon : no-op silencieux
```

Preuve : `0x1811F3260` — `_typeLookup` `[r14+0x10]`, `_handlerCollections`
`[r14+0x18]`, `call 0x1817E67A0` (`Handle(MapLoadedSignal)`).

### 3.4 `PostSignal(object)` — `0x183E57C80`

```text
if signal == null: return
t = signal.GetType()
index = FindValue(_typeLookup, t)
if index >= 0:
    _handlerCollections[index].Handle(signal)   // IHandlerCollection, unbox vérifié
```

---

## 4. Comportement observable

| Situation | Résultat |
|---|---|
| type jamais enregistré | `PostSignal` ne fait rien (pas d'exception, pas de log) |
| aucun abonné au moment du post | signal **perdu** (pas de rejeu) |
| `null` vers `PostSignal(object)` | ignoré |
| type boxé ≠ type attendu | `InvalidCastException` dans `IHandlerCollection.Handle(object)` |
| abonnement multiple | handler appelé une fois par abonnement |
| ordre | ordre d'abonnement (voir [`02_handler_collection.md`](02_handler_collection.md)) |

---

## 5. Points d'entrée

| Objectif | Appel |
|---|---|
| publier | `router.PostSignal(new S(...))` |
| écouter | `router.AddSignalReceiver<S>(OnS)` |
| arrêter | `router.RemoveSignalReceiver<S>(OnS)` |
| publier sans type statique | `router.PostSignal((object)s)` |

Obtenir le routeur : `RGameSingleton.get_SignalRouter` (VA `0x183B10A10`) ou
`deps.SignalRouter`. `SteamInventory` possède **son** routeur (séparé).

---

## 6. Contraintes

- non thread-safe ;
- delegates forts ;
- aucune priorité ;
- `PostSignal<T>` sans allocation (struct) ; `PostSignal(object)` boxe ;
- un `Type` = une collection (pas d'héritage).

---

## 7. Exemples techniques

```csharp
// publication typée (aucune allocation)
_signalRouter.PostSignal(new MapLoadedSignal(map));

// abonnement dans un hook de cycle de vie
public void Initialize() => _signalRouter.AddSignalReceiver<MapLoadedSignal>(OnMapLoaded);
public void Release()    => _signalRouter.RemoveSignalReceiver<MapLoadedSignal>(OnMapLoaded);
private void OnMapLoaded(MapLoadedSignal s) { /* ... */ }

// publication non typée (faible)
_signalRouter.PostSignal((object)new UIPostGameFlowSignal { Next = PostGameScreens.End });
```

---

## 8. Réimplémentation (code propre)

```csharp
using System;
using System.Collections.Generic;

namespace Uncapped
{
    /// <summary>Bus de signaux typé, réimplémentation exacte du retail 37822.</summary>
    public sealed class SignalRouter
    {
        private readonly Dictionary<Type, int> _typeLookup = new Dictionary<Type, int>();
        private readonly List<IHandlerCollection> _handlerCollections = new List<IHandlerCollection>();

        public void AddSignalReceiver<TSignal>(Action<TSignal> action)
        {
            if (!_typeLookup.TryGetValue(typeof(TSignal), out int index))
            {
                index = _handlerCollections.Count;
                _typeLookup[typeof(TSignal)] = index;
                _handlerCollections.Add(new HandlerCollection<TSignal>());
            }
            ((HandlerCollection<TSignal>)_handlerCollections[index]).Add(action);
        }

        public void RemoveSignalReceiver<TSignal>(Action<TSignal> action)
        {
            if (_typeLookup.TryGetValue(typeof(TSignal), out int index))
                ((HandlerCollection<TSignal>)_handlerCollections[index]).Remove(action);
        }

        public void PostSignal<TSignal>(TSignal signal)
        {
            if (_typeLookup.TryGetValue(typeof(TSignal), out int index))
                ((HandlerCollection<TSignal>)_handlerCollections[index]).Handle(signal);
        }

        public void PostSignal(object signal)
        {
            if (signal == null) return;
            if (_typeLookup.TryGetValue(signal.GetType(), out int index))
                _handlerCollections[index].Handle(signal);
        }

        private interface IHandlerCollection
        {
            void Handle(object signal);
        }

        // HandlerCollection<TSignal> : voir services/02_handler_collection.md
    }
}
```

Vérification : `Add`/`Remove`/`PostSignal` génériques partagent **une** adresse
chacun dans `il2cpp.json` — la réimplémentation générique reproduit cette
économie.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `_typeLookup` `Dictionary<Type,int>` `@0x10` | prouvé | ctor `0x183E57DA0` |
| `_handlerCollections` `List<IHandlerCollection>` `@0x18` | prouvé | ctor `0x183E57DA0` |
| `AddSignalReceiver<T>` VA unique | prouvé | `il2cpp.json` (1 VA, 120 instantiations) |
| `RemoveSignalReceiver<T>` VA unique | prouvé | `il2cpp.json` (1 VA, 75 instantiations) |
| `PostSignal<T>` 11 variantes ABI | prouvé | `il2cpp.json` (11 VA, 117 instantiations) |
| no-op si type inconnu | prouvé | `js` dans `0x1811F3260` / `0x183E57C80` |
| unbox vérifié (`PostSignal(object)`) | prouvé | `0x1817E6980` |

État : **complet**.

---

## 10. Voir aussi

- [`02_handler_collection.md`](02_handler_collection.md)
- [`../fonctions/01_signalrouter_core.md`](../fonctions/01_signalrouter_core.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)