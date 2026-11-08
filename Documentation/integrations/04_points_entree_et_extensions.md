# 04 — Points d'entrée et extensions

## 1. Ajouter un nouveau type de tween UI (DOTween)

Trois étapes, prouvées par le patron des 8 cibles existantes :

1. Créer un `ScriptableObject` de données si la cible n'est pas couverte :
   `class UITweenDataX : UITweenDataGeneric<X>` + `[CreateAssetMenu(fileName =
   "UITweenDataX", menuName = "Scriptable Objects/UI/UI Tween X", order = 1)]`.
2. Créer la cible : `class UITweenX : UITween` avec
   `[SerializeField] private Target _target;` (offset 0x20),
   `[SerializeField] private UITweenDataX _tweenData;` (0x28),
   `private X _original;`, `private DOGetter<X> _getter;`,
   `private DOSetter<X> _setter;`.
3. Implémenter :
   ```csharp
   public override Tween DoTween() =>
       DOTween.To(_getter, _setter, _tweenData.To, _tweenData.Time)
              .SetTarget(this)
              .SetEase(_tweenData.Ease)
              .SetLoops(_tweenData.Loop, _tweenData.LoopType);
   public override void InitEvent() { _getter = Get; _setter = Set; _original = Get(); }
   public override void Restore() { Set(_original); }
   ```
4. Poser `UITweenComponent` sur le GameObject de l'écran et appeler
   `component.RequestTween(tween, provider)`.

**Contrat** : `InitEvent()` doit être appelé avant `DoTween()` ; `Restore()` doit
remettre l'état lu dans `InitEvent()`.

## 2. Ajouter un `UITweenRunner` supplémentaire

`UITweenComponent.Runner(index)` alloue paresseusement `_runners` et retourne
l'index demandé (0 = défaut). `RequestTween` choisit l'index par
`IUITween.InterruptPriority` : une priorité plus haute ⇒ runner distinct si
`Runner(index)` est utilisé dans un `IUITweenRunnerProvider` personnalisé.

## 3. Ajouter un transformeur Bindy

```csharp
[CreateAssetMenu(fileName = "MonTransformeur",
    menuName = "Doozy/Bindy/Transformer/Uncapped/MonTransformeur", order = -950)]
public class MonTransformeur : ValueTransformer
{
    [SerializeField] private MonType _config;
    public override string description => "…";
    protected override Type[] fromTypes => new[] { typeof(SourceType) };
    protected override Type[] toTypes   => new[] { typeof(TargetType) };
    public override object Transform(object source, object target)
        => /* fonction pure source → cible */;
}
```

Puis référencer l'asset sur le `Bindable` cible (champ `transformer`) dans le
prefab/écran. **Aucun enregistrement** n'est nécessaire.

## 4. Ajouter un convertisseur implicite Bindy

```csharp
public class MonConverter : IValueConverter
{
    public override bool registerToConverterRegistry => true;
    public override Type sourceType => typeof(SourceType);
    public override Type targetType   => typeof(TargetType);
    public override bool CanConvert(Type s, Type t) => s == sourceType && t == targetType;
    public override object Convert(object value, Type target) => /* … */;
}
```

Prouvé : `CanConvert` compare `source == sourceType && target == targetType`
(`0x183AF2B60` & co), `registerToConverterRegistry` renvoie `true` (corps
partagé `0x1806D5BA0`).

## 5. Ajouter un message WebView

1. Ajouter un champ au DTO `KRComplianceInjectedMessage` (ou créer un DTO
   similaire) — sérialisé par `JsonUtility`.
2. Dans `OnMessageEmitted`, `JsonUtility.FromJson<…>(e.Value)` puis brancher
   sur `Type`.
3. Côté JavaScript : `window.vuplex.postMessage(JSON.stringify({Type:"…", Code:…}))`.

Message existant : `KRComplianceInjectedMessage.CloseWebView = "closeWebView"`.

## 6. Ajouter un attribut Odin maison

```csharp
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
[Conditional("UNITY_EDITOR")]
[IncludeMyAttributes]                    // si l'attribut en regroupe d'autres
public sealed class MonAttributAttribute : Attribute { }
```

Puis fournir un `PropertyDrawer`/`AttributeProcessor` Odin côté éditeur.
Les 8 attributs existants suivent ce modèle (`CaptureParentValues`,
`DisableCustomValueDrawer`, `HexNumeric`, `HideColorEyeDropper`,
`ShowTranslation`, `ToggleButtons`, `PreviewCosmeticEditorAssetReference`,
`TypeFilterAttributeExtensions`).

## 7. Étendre `EmoteDisplayVM` (TextAnimator)

- Le dialogue est poussé par `Dialog` (setter `Set(ref _dialog, v, "Dialog")`).
- `IsTypeWriter` (setter `Set(ref _isTypeWriter, v, "IsTypeWriter")`) contrôle
  l'effet machine à écrire appliqué par `TAnimCore` dans `RefreshViewModel`.
- Pour un nouvel effet : ajouter un champ `[SerializeField] TAnimCore` (ou un
  autre composant Febucci) et le piloter depuis `RefreshViewModel`, sans
  toucher au binding.

## 8. Points de couture sûrs

| Point | Ce qu'on peut changer sans casser |
|---|---|
| `UITweenDataGeneric<T>` | ajouter un type `T` (asset dédié) |
| `UITween` | nouvelles cibles uniquement ; ne pas modifier `UITweenComponent` |
| `ValueTransformer` | ajouter un transformeur ; ne pas modifier les bases |
| `IValueConverter` | ajouter un convertisseur global (attention aux collisions) |
| `KRComplianceInjectedMessage` | ajouter un champ (`Type` reste la clé) |
| `UncappedDoozyExtensions` | ajouter une surcharge de `InitsortingLayerUIGame` |