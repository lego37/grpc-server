# Cycle de vie d'un tween

## 1. `UITweenComponent.RequestTween(IUITween tween, IMonoEventProvider provider)` — 0x183B8BDE0

```csharp
int index = tween.InterruptPriority;          // IUITween.InterruptPriority (= _interruptPriority @0x10)
UITweenRunner runner = Runner(index);         // alloue _runners si index >= Count
return runner.RequestTween(tween, provider, ref _internalHandle);
```

- **Preuve** : `ThrowArgumentOutOfRange_IndexException` si `index` invalide,
  `UITweenRunner.RequestTween` appelé.
- `Runner(index)` (0x183B8C160) : `_runners ??= new List<UITweenRunner>()`, ajoute
  des runners jusqu'à `index`.

## 2. `UITweenRunner.RequestTween(IUITween, IMonoEventProvider, ref int)` — 0x183B898B0

```csharp
if (IsHandleActive(handle)) {
    if (tween.InterruptPriority <= _activeTween.InterruptPriority)
        return false;                          // pas de préemption
    _tweenHandle.Kill(false);                  // TweenExtensions.Kill
}
CleanActiveEventProvider();
_activeTween = tween;
_activeEventProvider = provider;
_tweenHandle = tween.DoTween();
_tweenHandleGen++;
handle = _tweenHandleGen;
_tweenHandle.OnComplete(EnsureCachedCleanAction());
return true;
```

- **Preuve** : `IsHandleActive` (`0x183B89F60`), `Kill` (`0x1809A9A10`),
  `Delegate.Combine` + `EnsureCachedCleanAction` (`0x183B896A0`).
- **Complexité** : O(1) + coût de `DoTween()` (allocation DOTween).

## 3. `UITweenRunner.IsHandleActive(int)` — 0x183B89F60

```csharp
return _tweenHandleGen == handle
    && _tweenHandle != null
    && _tweenHandle.IsActive();                // Tween.IsActive (inline)
```

`IsHandleOwner(int)` (0x183B89FF0) : `_tweenHandleGen == handle` uniquement.

## 4. `Clean` / `RequestStop` / `RequestBackward`

```csharp
void Clean() {                                  // 0x183B89770
    if (_tweenHandle != null) _tweenHandle.Kill(false);
    CleanActiveEventProvider();
}
void RequestStop(ref int handle) {              // 0x183B8A000
    if (IsHandleOwner(handle) && _tweenHandle != null) { Kill ; CleanActiveEventProvider(); }
}
void RequestBackward(ref int handle) {          // 0x183B8A190
    if (!IsHandleActive(handle)) return;
    _tweenHandle.PlayBackwards();               // TweenExtensions.PlayBackwards 0x1809A9DA0
}
```

## 5. `UITweenRunner.TweenComplete()` — 0x183B8A310

`CleanActiveEventProvider()` (retire le délégué de complétion).

## 6. `UITweenSequence.SequenceList.Merge(Sequence seq)` — 0x183B8AFD0

```csharp
foreach (UITween t in ConcurrentTweens) {
    Tween tw = t.DoTween();
    if (TweenSettingsExtensions.ValidateAddToSequence(seq, tw, false))
        seq.DoInsert(tw, 0f);                   // Sequence.DoInsert 0x1809AC750
}
```

`Init()` (0x183B8B0D0) : `foreach t: ((IAwakeMonoEventProvider)t).InitEvent()`.
`Restore()` (0x183B8B1E0) : `foreach t: t.Restore()`.

## 7. Cas limites

- `DoTween()` retourne `null` ⇒ `RequestTween` lève une NRE dans DOTween ; les
  cibles doivent toujours construire un tween valide.
- `Kill(false)` n'invoque **pas** `OnComplete` : ne pas compter sur le callback
  pour l'état applicatif.
- Un `Sequence` annulé (`Kill`) laisse ses enfants tués.
- `_tweenHandleGen` peut déborder après 2³¹ tweens (irréaliste).