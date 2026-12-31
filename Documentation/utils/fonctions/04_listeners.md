# Pile de listeners

## 1. `AbstractListenerStack<T>.Push(T set)` — 0x182C0CBC0

```csharp
if (_listenerStack.Count == 0) {
    _listenerStack.Push(set);
    RegisterListeners();
} else if (!CheckEqual(_listenerStack.Peek(), set)) {
    UnregisterListeners();
    _listenerStack.Push(set);
    RegisterListeners();
}
// set identique au sommet : no-op
```

- **Preuve** : `[rcx+0x10]` = `_listenerStack` ; `[rax+0x18]` = `Count` ; appel
  virtuel `[vtable+0x1c8]` = `UnregisterListeners` ; `CheckEqual` ; push.

## 2. `Pop()` — 0x182C0CA70

```csharp
if (_listenerStack != null && _listenerStack.Count > 0) {
    UnregisterListeners();
    _listenerStack.Pop();
}
```

## 3. `Clear()` — 0x182C0CD30

```csharp
if (_listenerStack != null && _listenerStack.Count > 0) {
    UnregisterListeners();
    _listenerStack.Clear();
}
```

## 4. `RGameMainListenerStack.RegisterListeners()` — 0x183C11790

```csharp
var set = Peek();
_simulation.GamePresentationStartedEvent += set.GamePresentationStartedEvent;
_simulation.SimulationShutdownEvent      += set.SimulationShutdownEvent;
_signalRouter.UIPostGameFlowEnd          += set.UIPostGameFlowEnd;
_signalRouter.DisconnectQuitGame         += set.DisconnectQuitGame;
```

- **Preuve** : 2 `add_` sur `_simulation`, 2 sur `_signalRouter`.

## 5. `UnregisterListeners()` — 0x183C118F0

Symétrique : `Delegate.Remove(<handler>, set.<champ>)` pour les 4 délégués.

## 6. `CheckEqual(RGameListenerSet top, RGameListenerSet other)` — 0x183C11640

```csharp
return top.GamePresentationStartedEvent == other.GamePresentationStartedEvent
    && top.SimulationShutdownEvent      == other.SimulationShutdownEvent
    && top.UIPostGameFlowEnd            == other.UIPostGameFlowEnd
    && top.DisconnectQuitGame           == other.DisconnectQuitGame;
```

- **Contrat** : identité **par délégués**, pas par référence de struct.