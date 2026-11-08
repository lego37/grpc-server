# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre l'UI.

---

## 1. Ajouter un ViewModel

```csharp
public sealed class MyScreenVM : ViewModelBase          // base d'UI (ui_menus/)
{
    private SignalRouter _signalRouter;                  // 0x58

    public void Initialize() { /* abonner signaux/models */ }
    public void Inject(IMenuDependenciesProvider deps) { _signalRouter = deps.SignalRouter; }
    protected override void RefreshViewModel() { /* pousser vers les vues */ }
    public void Release() { /* désabonner */ }
}
```

Puis référencer le VM depuis le prefab/écran (`UILifecycleOwner`).

## 2. Ajouter un model observable

```csharp
public sealed class MyModel
{
    public void Observe(IModelObserver observer) => _observers.Add(observer);
    public void Unobserve(IModelObserver observer) => _observers.Remove(observer);
    private void Notify() { foreach (var o in _observers) o.OnModelChanged(); }
}
```

`IModelObserver` expose `OnModelChanged()` et les surcharges 1–3 arguments.

## 3. Ajouter un réglage

```csharp
public sealed class MySettingModel : OptionSettingModel, IResetOptionItem
{
    private float _min, _max;                            // 0x30/0x34
    private IAudioManager _audioManager;                 // 0x48

    public void CreateModel() { /* valeurs disponibles + défaut */ }
    public void LoadSetting() { /* valeur courante */ }
    public void ApplyChange(float value) { /* écrire + OptionSettingChanged */ }
    public void ResetSetting() => ApplyChange(/* défaut */);
    public bool RequiresClientRestart() => false;
}
```

Enregistrer l'option (table des options, `ui_menus/services/02`).

## 4. Ajouter un opérateur de binding

```csharp
public sealed class MyIntOperator : BindableIntOperator   // Doozy
{
    protected override int PerformOperation(int a, int b) => a * b;
}
```

Exemples réels : `BindableIntSumOperator` (`a+b`, `0x183C7AAA0`),
`BindableIntDifferenceOperator` (`a-b`, `0x183C7AA50`).

## 5. Ajouter un convertisseur Bindy

```csharp
public sealed class MyConverter : BaseConverter
{
    public override Type sourceType => typeof(MySource);
    public override Type targetType => typeof(MyTarget);
    public override bool CanConvert(Type s, Type t) => s == sourceType && t == targetType;
    public override object Convert(object value, Type target) => /* ... */;
    public override bool registerToConverterRegistry => true;
}
```

Enregistré par `UncappedConverterRegistry`.

## 6. Ajouter un composant UI audio

```csharp
public sealed class MyAudioComponent : MonoBehaviour
{
    private IAudioManager _audioManager;                  // 0x20
    private UIAudioEventConfig _audio;                    // 0x28
    public void Play() => _audioManager.Play(_audio);
}
```

## 7. Ajouter un Accessor d'écran

```csharp
public sealed class MyScreenAccessor : MonoBehaviour
{
    private SignalRouter _signalRouter;
    public void OpenMyScreen() => _signalRouter.Emit(new MyScreenSignal());
}
```

## 8. Ajouter une récompense d'UI

Les runtimes de récompense (`DailyLoginRewardItemRuntime`,
`EndOfGameGamePlayedRewardRuntime`, `EndOfGameProgressionRewardRuntime`,
`SocialLinkRewardItemRuntime`) suivent `FromProto(...)` + `Observe/Unobserve` +
`RuntimeUpdated`. Les models/VMs (`PostGameRewardItemModel/VM`,
`ShopRewardEntitlementModel`) portent l'état d'affichage.

## 9. Ne pas faire

- modifier un VM sans appeler `RefreshViewModel()` après un changement de model ;
- oublier `Release()` (fuite d'abonnements) ;
- écrire un `*SettingModel` sans `OptionSettingChanged` (l'UI ne se met pas à jour) ;
- supposer qu'un convertisseur est appelé s'il n'est pas `registerToConverterRegistry` ;
- confondre `UncappedScreenMode` (maison) et `UnityEngine.FullScreenMode` :
  `FullScreenModeSettingModel.UncappedToUnityScreenMode` (`0x183D0F570`) convertit ;
- éditer `Uncapped.UI.DragAndDrop` sans consulter `ui_menus/`.

---

## 10. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`09_viewmodels.md`](09_viewmodels.md)
- [`11_binding_et_convertisseurs.md`](11_binding_et_convertisseurs.md)
