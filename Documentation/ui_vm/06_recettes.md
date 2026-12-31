# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _uivm_types.py                # 192 types -> _uivm_types.txt
python -u _uivm_extract.py > _uivm_api.txt
python -u _uivm_table.py                # -> _uivm_table.md
python -u _uivm_u8.py                   # conversions UTF-8
```

---

## 2. Prouver les opérateurs de binding

```powershell
python -u il2cpp_disasm.py 0x183C7AAA0 0x183C7AA50 0x183C7A9B0 0x183C7AAF0 > _dis_uivm_core.txt
```

Attendu : `BindableIntSumOperator.PerformOperation` = `lea eax,[rdx+r8]` ;
`BindableIntDifferenceOperator` = `sub edx,r8d` ;
`TagTextWithColorOperator` construit `"<color=#" + ToHexString + ">" + text +
"</color>"`.

---

## 3. Prouver les conversions de réglages

```powershell
python -u il2cpp_disasm.py 0x183D0F570 0x183D0F560
```

Attendu : `FullScreenModeSettingModel.UncappedToUnityScreenMode`
(`0x183D0F570`) et `UnityToUncappedScreenMode` (`0x183D0F560`).

---

## 4. Prouver l'interpolation

```powershell
python -u il2cpp_disasm.py 0x183D17830 0x183D177A0 0x183D177F0
```

Attendu : `LogInterpolationUtil.ConvertToLogScale`, `LinearInterpolationUtil.
NormalizeValue`/`DenormalizeValue`.

---

## 5. Reproduire un ViewModel minimal

```csharp
public sealed class MyScreenVM : ViewModel
{
    private SignalRouter _signalRouter;                  // 0x58
    private List<IDisposable> _subs = new();

    public void Initialize() { }

    public void Inject(IMenuDependenciesProvider deps)
    {
        _signalRouter = deps.SignalRouter;
        _subs.Add(_signalRouter.Subscribe<MySignal>(OnMySignal));
    }

    private void OnMySignal(MySignal s) => RefreshViewModel();

    protected override void RefreshViewModel() { /* pousser vers les vues */ }

    public void Release()
    {
        foreach (var s in _subs) s.Dispose();
        _subs.Clear();
    }
}
```

## 6. Reproduire un model observé

```csharp
public sealed class MyModel
{
    private readonly List<IModelObserver> _observers = new();
    public void Observe(IModelObserver o) => _observers.Add(o);
    public void Unobserve(IModelObserver o) => _observers.Remove(o);
    private void Notify() { foreach (var o in _observers) o.OnModelChanged(); }
}
```

## 7. Reproduire un réglage

```csharp
public sealed class MySettingModel : OptionSettingModel, IResetOptionItem
{
    private float _min;      // 0x30
    private float _max;      // 0x34

    public override void CreateModel() { /* lister les valeurs + défaut */ }
    public override void LoadSetting() { /* lire la valeur */ }
    public override void ApplyChange(object parameter)
    {
        float v = (float)parameter;
        /* écrire */
        OptionSettingChanged?.Invoke();
    }
    public override void ResetSetting() => ApplyChange(/* défaut */);
    public bool RequiresClientRestart() => false;
}
```

## 8. Reproduire un binding de couleur

```csharp
// équivaut à TagTextWithColorOperator.PerformOperation 0x183C7AAF0
string Colorize(string text, Color color)
    => $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";
```

## 9. Reproduire un convertisseur Bindy

```csharp
public sealed class DoubleToStringConverter : BaseConverter
{
    public override Type sourceType => typeof(double);
    public override Type targetType => typeof(string);
    public override bool CanConvert(Type s, Type t) => s == sourceType && t == targetType;
    public override object Convert(object value, Type target)
        => ((double)value).ToString(CultureInfo.InvariantCulture);
    public override bool registerToConverterRegistry => true;
}
```

## 10. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _uivm_types.txt   # 192, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py                                       # odd_fences 0
```

---

## 11. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)
- [`11_binding_et_convertisseurs.md`](11_binding_et_convertisseurs.md)
