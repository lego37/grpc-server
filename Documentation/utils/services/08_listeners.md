# Listeners (`Uncapped.Utils`)

**Identité** : `Uncapped.Utils.IListenerStack<T>`,
`AbstractListenerStack<T>`, `RGameListenerSet`, `RGameMainListenerStack` —
`RGame.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/Utils/{IListenerStack`1.cs,
AbstractListenerStack`1.cs,RGameListenerSet.cs,RGameMainListenerStack.cs}` ;
désassemblage `_utils_dis4.u8.txt` (0x183C113E0, 0x183C11640, 0x183C11790,
0x183C118F0) et `_utils_dis6.u8.txt` (0x182C0C900, 0x182C0CA70, 0x182C0CBC0,
0x182C0CD30).

## 1. Rôle et frontière

Empilement de **jeux d'écouteurs** (`RGameListenerSet`) : un seul jeu est
abonné à la fois (celui du sommet de pile). **Ne possède pas** la distribution
d'événements (`Simulation`/`SignalRouter`) : il **abonne/désabonne** des
délégués sur ces objets.

## 2. Cartographie

`RGameListenerSet` (struct, 4 délégués) :

| Champ | Offset |
|---|---|
| `GamePresentationStartedEvent` (`Action`) | 0x0 |
| `SimulationShutdownEvent` (`EventHandler<SimulationShutdownEventArgs>`) | 0x8 |
| `UIPostGameFlowEnd` (`Action<UIPostGameFlowEndSignal>`) | 0x10 |
| `DisconnectQuitGame` (`Action<DisconnectQuitGameSignal>`) | 0x18 |

`AbstractListenerStack<T>` : `protected Stack<T> _listenerStack` @0x10 ;
`Push/Pop/Clear` publics ; `CheckEqual/RegisterListeners/UnregisterListeners`
abstraits.
`RGameMainListenerStack` : `_simulation` @0x18, `_signalRouter` @0x20.
Seule instanciation compilée : `AbstractListenerStack<RGameListenerSet>`.

## 3. Flux d'exécution

```
ctor(sim, router)                    0x183C113E0
    _listenerStack = new Stack<RGameListenerSet>()
    _simulation = sim ; _signalRouter = router

Push(set)                            0x182C0CBC0
    if (_listenerStack.Count == 0) { Push(set) ; RegisterListeners() }
    else if (!CheckEqual(Peek(), set)) {
        UnregisterListeners() ; Push(set) ; RegisterListeners() }
    // sinon : no-op

Pop()                                0x182C0CA70
    if (_listenerStack.Count > 0) { UnregisterListeners() ; Pop() }

Clear()                              0x182C0CD30
    if (_listenerStack.Count > 0) { UnregisterListeners() ; Clear() }

RegisterListeners()                  0x183C11790
    set = Peek()
    _simulation.GamePresentationStartedEvent += set.GamePresentationStartedEvent
    _simulation.SimulationShutdownEvent     += set.SimulationShutdownEvent
    _signalRouter.UIPostGameFlowEnd         += set.UIPostGameFlowEnd
    _signalRouter.DisconnectQuitGame        += set.DisconnectQuitGame

UnregisterListeners()                0x183C118F0
    Delegate.Remove pour les 4 délégués (symétrique)

CheckEqual(top, other)               0x183C11640
    compare les 4 délégués (top.X == other.X)
```

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `RegisterListeners` | `Simulation` | `RGameListenerSet` | 4 abonnements |
| `RegisterListeners` | `SignalRouter` | `RGameListenerSet` | 2 abonnements |
| `Push/Pop/Clear` | `Stack<T>` | set | mutation + (dés)abonnements |

## 5. Points d'entrée

Le ctor `RGameMainListenerStack(Simulation, SignalRouter)` (0x183C113E0) est
créé par `RGameMain`. Pour étendre : hériter d'`AbstractListenerStack<T>` et
fournir `CheckEqual/Register/Unregister`.

## 6. Contraintes

- **Un seul set actif** : `Push` d'un set identique au sommet est un no-op
  (idempotent) ; `Push` d'un set différent désabonne l'ancien **avant**
  d'abonner le nouveau (fenêtre transitoire sans écouteur).
- `CheckEqual` compare **les 4 délégués**, pas la référence du set.
- Aucune synchronisation : à utiliser sur le thread principal uniquement.
- Générique AOT : la seule instanciation compilée est `<RGameListenerSet>`.

## 7. Exemples techniques

```csharp
var stack = new RGameMainListenerStack(simulation, signalRouter);
stack.Push(new RGameListenerSet {
    GamePresentationStartedEvent = OnPresentation,
    SimulationShutdownEvent      = OnShutdown,
});
// … plus tard :
stack.Pop();
```

## 8. Recettes

```powershell
python -u find_group.py "RGameMainListenerStack"
python -u find_group.py "AbstractListenerStack"
python -u _utils_summarize.py _utils_dis6.u8.txt 0x182C0CBC0 0x182C0CA70 0x182C0CD30
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Push` idempotent si `CheckEqual` | prouvé | 0x182C0CBC0 (`List`/`Stack` + `CheckEqual` + branche retour) |
| `Pop`/`Clear` désabonnent avant de muter | prouvé | 0x182C0CA70 / 0x182C0CD30 (appel `UnregisterListeners`, vtable `+0x1c8`) |
| 4 abonnements (2 Simulation, 2 SignalRouter) | prouvé | 0x183C11790 (2 `add_` sur `_simulation`, 2 sur `_signalRouter`) |
| `CheckEqual` compare 4 délégués | prouvé | 0x183C11640 |
| unique instanciation `<RGameListenerSet>` | observé | `find_group.py "AbstractListenerStack"` |

**État** : complet.
