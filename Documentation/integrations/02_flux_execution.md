# 02 — Flux d'exécution

## 1. Cycle de vie d'un tween UI (DOTween)

```
[Autorité : UITweenComponent (MonoBehaviour) + UITweenRunner]
RequestTween(tween, provider)                    0x183B8BDE0
  index = tween.InterruptPriority                 (IUITween.InterruptPriority @0x10)
  runner = Runner(index)                          (alloue _runners si besoin)
  return runner.RequestTween(tween, provider, ref _internalHandle)

UITweenRunner.RequestTween(tween, provider, ref handle)   0x183B898B0
  if (IsHandleActive(handle)) {
      if (tween.InterruptPriority <= _activeTween.InterruptPriority) return false;  // pas de préemption
      _tweenHandle.Kill(false);                   // TweenExtensions.Kill
  }
  CleanActiveEventProvider()
  _activeTween = tween
  _activeEventProvider = provider
  _tweenHandle = tween.DoTween()                  // DOTween.To(...).SetTarget(...)
  _tweenHandleGen++ ; handle = _tweenHandleGen
  _tweenHandle.OnComplete(EnsureCachedCleanAction());  // TweenCallback
  return true

UITweenRunner.Clean()                            0x183B89770
  if (_tweenHandle != null) _tweenHandle.Kill(false)
  CleanActiveEventProvider()

UITweenRunner.RequestStop(ref handle)            0x183B8A000
  if (IsHandleOwner(handle) && _tweenHandle != null) { Kill ; CleanActiveEventProvider() }

UITweenRunner.RequestBackward(ref handle)        0x183B8A190
  if (IsHandleActive(handle)) _tweenHandle.PlayBackwards()
  _tweenHandle.OnComplete(...)

UITweenRunner.TweenComplete()                    0x183B8A310 → CleanActiveEventProvider()

UITweenComponent.OnDisable()                     0x183B8BB40 → Clean()
UITweenComponent.Clean()                         0x183B8BB50 → foreach runner.Clean()

IUITween.CanInterrupt  = !HoldAtEnd              0x183B87B00
IUITween.InterruptPriority = _interruptPriority  0x1806D38E0 (shared)
IUITween.ActivePriority    = _activePriority     0x180856A20 (shared)
```

### 1.1 Construction du `Tween` (contrat `DoTween`)

Prouvé sur `TweenTransformScale.DoTween` (0x183B877A0) :

```csharp
DOGetter<Vector3> _getter = GetLocalScale;         // _getter @0x40
DOSetter<Vector3> _setter = SetLocalScale;         // _setter @0x48
return DOTween.To(_getter, _setter, _tweenData.To, _tweenData.Time)
              .SetTarget(this)                     // TweenSettingsExtensions.SetTarget @0x181243A70
              .SetEase(_tweenData.Ease)            // écrit tween+0xC0 (inline)
              .SetLoops(_tweenData.Loop, _tweenData.LoopType); // écrit tween+0x108 (inline)
```

`UITweenImageColor`, `UITweenTMPColor`, `UITweenRectTransform*` suivent le même
gabarit (`DOTween.To(getter, setter, value, time).SetTarget(this)` + `SetEase` +
`SetLoops`) ; seules changent la propriété lue/écrite et la source de données.

### 1.2 `UITweenSequence`

```
DoTween()  0x183B8A450
  if (TweenManager.Restart(_handle)) …            // relance si existante
  _handle = DOTween.Sequence()
  foreach (SequenceList group in _sequenceConfig) group.Merge(_handle)  // 0x183B8AFD0
  _handle.SetLoops(_loops)
  return _handle

SequenceList.Init()    0x183B8B0D0  → foreach t in ConcurrentTweens: ((IAwakeMonoEventProvider)t).InitEvent()
SequenceList.Merge(s)  0x183B8AFD0  → foreach t in ConcurrentTweens: s.DoInsert(t.DoTween(), 0)
SequenceList.Restore() 0x183B8B1E0  → foreach t in ConcurrentTweens: t.Restore()

UITweenSequence.InitEvent() 0x183B8AA80 → Init() de chaque groupe
UITweenSequence.Restore()   0x183B8ACD0 → Restore() de chaque groupe
```

Sémantique : un `SequenceList` = un **groupe de tweens concurrents** (démarrés
au même instant) ; les groupes sont joués **séquentiellement** (`DoInsert(…, 0)`
sur la séquence en cours). `_loops` est le nombre de boucles de la séquence.

### 1.3 Restauration

Chaque cible mémorise sa valeur d'origine (`_originalColor`,
`_orignalPosition`, `_originalScale`, `_orignalSize`, `_from`) et `Restore()`
la réapplique — utilisé quand un tween est interrompu ou que l'écran se ferme.

## 2. Cycle de vie d'un binding Bindy

```
[ViewModel.Set(ref champ, valeur, "Nom")]        (LOT-12)
  champ = valeur ; UpdateBindings("Nom")

UpdateBindings(name) → BindingCollection.Update(context, name)  0x183AF89E0
  if (_initialized) Update_Impl(name)           // 0x183AF8E80
      foreach (Binding b in _bindings)
          if (b.Targets.Any(t => t.variableName == name)) b.Create()/Initialize()

UpdateAll(context)   0x183AF8940 → UpdateAll_Impl() 0x183AF8EC0
Create()             0x183AF81F0 → foreach b in _bindings: b.Create()
Initialize()         0x183AF8340 → foreach b in _bindings: b.Initialize()
InjectContext(go)    0x183AF8AC0 → foreach b in _bindings: b.InjectContext(go)
Release()            0x183AF8C20 → foreach b in _bindings: b.Release()

Binding.Create()         0x183AF6780
  _bind = Bind.GetBind(BindId)                  // Doozy
  if (!_bind.Initialize()) Debug.LogError("Binding error: " + … )  // messages exacts
Binding.Initialize()     0x183AF6BD0 → foreach b in SourceAndTargetBindables: _bind.AddBindable(b)
Binding.InjectContext()  0x183AF6DC0 → foreach b in SourceAndTargetBindables: b.SetTarget(context)
Binding.Release()        0x183AF6FE0 → foreach b in SourceAndTargetBindables: _bind.RemoveBindable(b)
Binding.IsValid(ref msg) 0x183AF71D0 → construit un rapport multi-lignes (voir §2.1)
```

### 2.1 Messages d'erreur (prouvés)

`Binding.IsValid` (`0x183AF71D0`) concatène, en plus du `GetBindingError` de
chaque `BindyValue` :

- `"[<nom>] is expected to be a Sender but is incorrectly configured as <type>"`
- `"[<nom>] is expected to be a Receiver but is incorrectly configured as '<type>'"`
- `"Source is missing "` / `"Target is missing "`
- `"[<nom>] has missing <champ>!"`
- `"BindyValue"`, `"Source Binding "`, `"Target Binding ["`, `"Target ["`

`BindyValueExtensions.GetBindingError` (`0x183AF94D0`) :

- `"{0} is unset but should be set to '{1}'"`
- `"Variable is set to '{0}' but \"{1}\" is actually a '{2}'"`
- `"Could not find a property or field named \"{0}\" on '{1}' - was it deleted?!"`
- `"No target variable specified for <nom>"` + `" should be marked with a [BindableAttribute]"`

`BindableExtensions.CanSendTo` (`0x183AF54C0`) renvoie un couple
`(compatibilityError, fixHint)` contenant notamment :

- `"You need to select which object is going to receive the data. Use the standard Unity picker/drag-drop…"`
- `"{0} must be configured as a receiver"`
- `"You may have picked an incompatible transformer. Try changing your transformer to something that can…"`
- `"No implicit converter exists that can convert from '<type>' to '<type>'"`
- `"Set source bindable's {0} from '{1}' to '{2}'"`
- `"You need to select which object is going to send the data"`
- `"{0} must be configured as a sender"`
- `"Source is not set"` / `"Target is not set"`

## 3. Cycle de vie du WebView (conformité coréenne)

```
Initialize()                 0x183D057D0
  InitializeBindings(updateAll: true)            (ViewModel)
  _frontServer.ConnectionStatusChanged += OnConnectionStatusChanged
  CanvasWebViewPrefab.Initialized       += OnCanvasInitialized

OnCanvasInitialized(s,e)     0x183D05CF0
  _webView = CanvasWebViewPrefab.WebView
  _webView.MessageEmitted          += OnMessageEmitted
  _webView.CloseRequested          += OnCloseRequested
  _webView.FocusedInputFieldChanged += OnFocusedInputFieldChanged
  ProcessAISInstructions()      0x183D062D0      // injection JS via IWebView

OnMessageEmitted(s,e)        0x183D06080
  Debug.Log("Message received from JavaScript: " + e.Value)
  msg = JsonUtility.FromJson<KRComplianceInjectedMessage>(e.Value)
  if (msg.Type == "closeWebView") … fermeture / validation

OnCloseRequested(s,e)        0x183D05FE0
  Debug.Log("Destroying the WebViewPrefab because window.close() was called.")
  → release + retour au pool

OnFocusedInputFieldChanged   0x183D06200
  e.HasFocus ? _webView.EnableKeyboardHotkeys() : _webView.DisableKeyboardHotkeys()

OnConfirm() / CloseWebView() → ValidateJudgeLogin() (FrontServerIntegration)
Release()                    0x183D05900 → désabonnements + _webView.Release()
```

## 4. Cycle de vie du texte animé (emotes)

```
EmoteDisplayVM.RefreshViewModel()        0x183CA2B00
  lit _textAnimator (@0x68) ; appelle ses méthodes virtuelles
  (SetText / StartTypewriter selon IsTypeWriter)
  met à jour Material / AnimationClip / VisualEffectAsset via Addressables
EmoteDisplayVM.set_Dialog(v)             0x183CA1AA0 → Set(ref _dialog, v, "Dialog")
EmoteDisplayVM.set_IsTypeWriter(v)       0x183CA1B20 → Set(ref _isTypeWriter, v, "IsTypeWriter")
EmoteDisplayVM.PlayAnimation()           0x183CA22A0
  _soloAnimation.Time = 0 ; _soloAnimation.Play(_animation)   // Animancer.SoloAnimation
EmoteDisplayVM.Show()/Hide(instant)      0x183CA1C60 / 0x183CA1D90
```

## 5. Enregistrement au démarrage

- **Bindy** : aucun enregistrement global ; chaque `ViewModel` crée son
  `BindingCollection` (`_bindings`) à la construction et l'initialise dans
  `Create()`/`Initialize()` (LOT-12).
- **Convertisseurs** : `IValueConverter.registerToConverterRegistry => true`
  ⇒ enregistrés dans le `ConverterRegistry` de Doozy (résolution implicite lors
  de `CanSendTo`).
- **Transformeurs** : `ScriptableObject` avec `[CreateAssetMenu(menuName =
  "Doozy/Bindy/Transformer/Uncapped/…")]` ⇒ **pas d'enregistrement** : ils sont
  référencés par asset dans les bindings.
- **DOTween** : initialisation paresseuse par `DOTween.To` (le
  `DOTweenComponent` de la lib crée son instance au premier tween).
- **Odin** : attributs d'éditeur uniquement ; aucun runtime.