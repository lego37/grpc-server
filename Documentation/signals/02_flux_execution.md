# 02 — Flux d'exécution

**Rôle** : décrire l'ordre réel — création du routeur, enregistrement des
handlers, publication, distribution, désabonnement — et ce que fait chaque
étape. Chaque étape renvoie à une VA.

---

## 1. Création du routeur (boot)

1. `RGameSingleton()` (`0x183DEA900`) construit un `SignalRouter`
   (`call 0x183E57DA0` à `0x183DEB53F`) et le stocke à **`+0x238`**
   (`lea r8,[rdi+0x238]`) ; il l'expose via `get_SignalRouter`
   (VA `0x183B10A10`).
2. `RGameSingleton.Init()` (`0x183DE6B00`) s'abonne lui-même à
   `GameSpeedChangedSignal` (`AddSignalReceiver<GameSpeedChangedSignal>`).
3. `SteamInventory()` (`0x183E7E0B0`) construit **son propre** `SignalRouter`
   (les événements Steam ne passent pas par celui du jeu) ;
   `SteamInventory.Reset()` (`0x183E7F470`) le réinitialise.
4. Les services/systèmes reçoivent le routeur par leurs dépendances
   (`IGameDependenciesProvider.SignalRouter`, `IMenuDependenciesProvider.SignalRouter`)
   et s'abonnent dans leur hook de cycle de vie (`Initialize`/`Create`).

**Conséquence** : un signal publié **avant** qu'un abonné ait appelé
`AddSignalReceiver<T>` est **perdu** (pas de file d'attente, pas de rejeu).

---

## 2. Enregistrement d'un handler — `AddSignalReceiver<TSignal>`

Adresse unique (générique partagé) : `0x1811F2090`.
Algorithme prouvé :

```csharp
public void AddSignalReceiver<TSignal>(Action<TSignal> handler)
{
    // 1) _typeLookup.TryGetValue(typeof(TSignal), out index)
    //    Dictionary.FindValue 0x182D548F0 ; retour < 0 => absent
    // 2) si absent :
    //    index = _handlerCollections.Count
    //    _typeLookup[typeof(TSignal)] = index
    //    var col = new HandlerCollection<TSignal>();
    //    _handlerCollections.Add(col)      // List<IHandlerCollection>
    // 3) ((HandlerCollection<TSignal>)_handlerCollections[index]).Add(handler)
    //    -> 0x1817E63F0
}
```

Preuves : `0x1811F2090` charge `TypeInfo:Type` (`0x186B163F0`), lit
`_typeLookup` à `+0x10`, `_handlerCollections` à `+0x18`, appelle
`GetTypeFromHandle` (`0x1835B3200`) puis `Dictionary.FindValue`
(`0x182D548F0`) ; en cas d'absence (`js`), alloue `HandlerCollection<T>`
puis `List.Add` (`0x1819A2160`).

**Un seul `HandlerCollection<T>` par type** : les abonnés d'un même signal
partagent la même collection, donc le même ordre.

---

## 3. Publication typée — `PostSignal<TSignal>(TSignal)`

Exemple désassemblé : `MapLoadedSignal` (`0x1811F3260`).
Algorithme prouvé :

```csharp
public void PostSignal<TSignal>(TSignal signal)
{
    int index;
    if (_typeLookup.TryGetValue(typeof(TSignal), out index))   // 0x182D548F0
    {
        var col = (HandlerCollection<TSignal>)_handlerCollections[index];
        col.Handle(signal);                                    // Handle typé
    }
}
```

Détail du corps :

| Instruction | Sens |
|---|---|
| `mov rdi,rdx` | `signal` conservé (registre/stack selon ABI) |
| `mov rbx,[rsi+0x38]` … | contexte générique (type `TSignal`) |
| `mov rbp,[r14+0x10]` | `_typeLookup` |
| `call 0x182D548F0` | `Dictionary.FindValue` → index ou `< 0` |
| `js 0x…3412` | type non enregistré → **retour silencieux** |
| `mov rbx,[r14+0x18]` | `_handlerCollections` |
| `[rcx+rdx*8+0x20]` | élément `List<IHandlerCollection>` |
| `call 0x1817E67A0` | `HandlerCollection<MapLoadedSignal>.Handle` |

**Pas de copie** : le `struct` est passé par valeur (ABI) ; un `class`
(`CinematicFinishedSignal`) est passé par référence.

**Conséquence** : `PostSignal<T>` ne lève pas si personne n'écoute ; il ne lève
pas non plus si `T` n'a jamais été enregistré (le `Dictionary` ne le connaît
pas). C'est un **no-op silencieux**.

---

## 4. Publication non typée — `PostSignal(object)`

Adresse : `0x183E57C80`. Chemin utilisé quand le type n'est pas connu
statiquement (ou pour les signaux génériques, ex. `UIObjectRequestSignal<T>`).

```csharp
public void PostSignal(object signal)
{
    if (signal == null) return;                    // test rbx,rbx ; je return
    Type t = signal.GetType();                     // [rbx] -> RuntimeType
    int index;
    if (_typeLookup.TryGetValue(t, out index))     // 0x182D548F0
    {
        _handlerCollections[index].Handle(signal); // interface IHandlerCollection
    }
}
```

- `IHandlerCollection.Handle(object)` d'une collection de **struct** déballe
  (`unbox`) avec **vérification de type** : si la méthode table du box ne
  correspond pas à `TSignal`, lève `InvalidCastException`
  (`0x1805E4D90`). Preuve : `0x1817E6980` compare `[box+0x40]` à `[TSignal+0x40]`.
- Un `null` est ignoré silencieusement (pas de `NullReferenceException`).

---

## 5. Distribution — `HandlerCollection<TSignal>.Handle`

Adresse de référence : `0x1817E67A0` (`MapLoadedSignal`).
Algorithme prouvé :

```csharp
public void Handle(TSignal signal)
{
    _handlingCount++;                     // inc dword [this+0x20]
    try
    {
        foreach (var handler in _handlers) // List<Action<TSignal>>, ordre d'ajout
            handler(signal);               // call [delegate+0x18]
    }
    finally
    {
        _handlingCount--;                  // dec dword [this+0x20]
        HandlePendingCollectionChanges();  // 0x1817E6BC0
    }
}
```

**Ordre** : `_handlers` est une `List<Action<TSignal>>` ; `Handle` en crée un
`List<T>.Enumerator` (version `[r9+0x1c]`) et itère de l'indice 0 à `Count-1`.
C'est donc l'**ordre d'abonnement**, et rien d'autre (pas de tri, pas de
priorité, pas de dictionnaire). **Preuve** : `0x1817E67A0` (`call 0x182E77FC0`
= `List<T>.Enumerator.MoveNext`, puis `call rax` = délégué courant).

**Un handler qui lève** interrompt la distribution des suivants ; le `finally`
(bloc de décompilation IL2CPP) décrémente `_handlingCount` et applique les
changements en attente (voir §7).

**Un handler qui publie le même signal** réentre : `_handlingCount` passe à 2,
la même liste est parcourue depuis le début. Pas de détection de récursion.

---

## 6. Enregistrement/désabonnement pendant la distribution

`Add` (`0x1817E63F0`) et `Remove` (`0x1817E65F0`) commencent par
`cmp dword [this+0x20], 0` :

| `_handlingCount` | Comportement |
|---:|---|
| `0` | ajout/retrait **immédiat** dans `_handlers` |
| `> 0` | ajout/retrait **différé** : `CollectionChange{Type=Add|Remove, Handler}` ajouté à `_pendingCollectionChanges` (créée à la demande à `+0x18`) |

`CollectionChange` : `Type` à `+0x0` (`Add = 0`, `Remove = 1`), `Handler` à
`+0x0` (struct `[IsReadOnly]` générique).

**Conséquence** : un abonné ajouté pendant `Handle` **ne reçoit pas** le signal
en cours (il sera présent au suivant) ; un abonné retiré pendant `Handle`
**reçoit quand même** le signal en cours (il est encore dans la liste itérée),
puis disparaît.

---

## 7. Application des changements en attente — `HandlePendingCollectionChanges`

Adresse : `0x1817E6BC0`. Algorithme prouvé :

```csharp
private void HandlePendingCollectionChanges()
{
    if (_handlingCount != 0) return;                  // cmp [this+0x20],0 ; jne return
    if (_pendingCollectionChanges == null) return;    // test r9,r9 ; je return
    foreach (var change in _pendingCollectionChanges)
    {
        if (change.Type == CollectionChange.ChangeType.Add)
            Add(change.Handler);                      // 0x1817E63F0
        else
            Remove(change.Handler);                   // 0x1817E65F0 (copie repliée 0x180062AE0)
    }
    _pendingCollectionChanges.Clear();
}
```

Preuves : lecture de `[rsp+0x70]` (champ `Type`) et comparaison `0`/`1` ;
appels à `Add`/`Remove` ; `jmp` final vers `List<T>.Clear`.

---

## 8. Désabonnement — `RemoveSignalReceiver<TSignal>`

Adresse unique (générique partagé) : `0x1811F4D00`. Algorithme prouvé :

```csharp
public void RemoveSignalReceiver<TSignal>(Action<TSignal> handler)
{
    int index;
    if (_typeLookup.TryGetValue(typeof(TSignal), out index))
        ((HandlerCollection<TSignal>)_handlerCollections[index]).Remove(handler);
    // sinon : no-op silencieux
}
```

Même structure que `AddSignalReceiver` : lookup `Type` → index, puis
`HandlerCollection<T>.Remove` (`0x1817E65F0`). Aucune allocation si le type
n'existe pas.

---

## 9. Cycle d'abonnement typique (prouvé par les appelants)

Les abonnés suivent presque tous le même motif, visible dans `_signals_map.tsv` :

```text
IInitializeHandler.Initialize() / ICreateHandler.Create()
    -> AddSignalReceiver<X>(OnX)
IReleaseHandler.Release() / IDestroyHandler.Destroy()
    -> RemoveSignalReceiver<X>(OnX)
```

Exemples (VA de la méthode porteuse) :

| Classe | `Initialize/Create` | `Release/Destroy` | Signaux |
|---|---|---|---|
| `ConcedeFlowUIController` | `0x183B43590` | `0x183B43E40` | `GameConnectionLost`, `LocalArmyChanged`, `QuitFTUE`, `UIHideInGameSelector` |
| `UIPingController` | `0x183C86790` | `0x183C86B10` | `PingStartInput`, `UIHideInGameSelector`, `LocalArmyChanged` |
| `AlertEventCreator` | `0x183B222F0` | `0x183B22840` | `ExpansionBuilt`, `InsufficientResources`, `InvalidUnitPlacement`, `PlayerPing`, `SprayCooldown` |
| `AudioManager` | `0x183B343B0` | (pas de retrait observé) | `ControlGroupChanged`, `HideLoadingScreen`, `LooseAudio`, `ShowLoadingScreen` |
| `UIUnit3DRenderer` | `0x183D3BA30` | `0x183D3BB60` | `ResetSystemsAndManagers` |

**Règle** : un abonné qui ne se désabonne pas reste vivant tant que le routeur
l'est — le `SignalRouter` **n'est pas faible** (delegates forts). Voir
[`07_pieges_et_limites.md`](07_pieges_et_limites.md) §1.

---

## 10. Résumé du flux

```text
boot
  RGameSingleton() -> new SignalRouter
  services.Initialize() -> AddSignalReceiver<S>(handler)
  ...
frame / événement
  producer -> PostSignal<S>(new S(...))
      -> _typeLookup[typeof(S)] -> HandlerCollection<S>
      -> Handle(S)
          _handlingCount++
          foreach handler in _handlers (ordre d'abonnement) : handler(S)
          _handlingCount--
          appliquer Add/Remove différés
  ...
shutdown
  service.Release() -> RemoveSignalReceiver<S>(handler)
```

---

## 11. Voir aussi

- [`services/01_signalrouter.md`](services/01_signalrouter.md)
- [`services/02_handler_collection.md`](services/02_handler_collection.md)
- [`fonctions/02_handler_collection_et_ordre.md`](fonctions/02_handler_collection_et_ordre.md)