# 10 — `UIPopupController` et dialogues

**Rôle** : décrire le service des dialogues simples et du spinner. C'est le chemin court pour afficher un message modal sans construire un écran complet : un signal suffit.

**Ce que cette fiche n'est pas** : l'inventaire des 22 dialogues secondaires (voir [`../15_dialogues_secondaires.md`](../15_dialogues_secondaires.md)). Ici, on documente le **service** et son contrat.

---

## 1. Identité

| Élément | Valeur |
|---|---|
| Composant | `UIPopupController : MonoBehaviour, IUIRoot` |
| GameObject | `UIPopupCanvas` |
| `CanvasType` | `Popup = 0` |
| `m_Script.fileID` | `-249147439` |
| Canvas | screen-space camera, `sortingOrder 100`, plane distance 50 |

---

## 2. Contrat

### 2.1 Champs

| Offset | Champ | Type |
|---:|---|---|
| `0x20` | `_simpleDialog` | `ShowUIObject` |
| `0x28` | `_spinnerDialog` | `ShowUIObject` |
| `0x30` | `_popupTypeToTilteTable` | `PopupTitleTable` |
| `0x38` | `_purchaseErrorStringTable` | `PurchaseErrorStringTable` |
| `0x40` | `_serverErrorStringTable` | `ServerErrorStringTable` |
| `0x48` | `_signalRouter` | `SignalRouter` |
| `0x50` | `_uiPool` | `IUIObjectPool` |
| `0x58` | `_simpleDialogObject` | `UIObject` |
| `0x60` | `_spinnerDialogObject` | `SpinnerDialogVM` |

### 2.2 Méthodes et signaux

| Méthode | Signal | Effet |
|---|---|---|
| `Init(IMenuDependenciesProvider)` | — | récupère le pool, s'abonne |
| `HandleShowSimpleDialog` | `UIShowSimpleDialogSignal` | prend `_simpleDialog`, injecte titre/description |
| `HandleShowSpinnerDialog` | `UIShowSpinnerDialogSignal` | prend `_spinnerDialog`, garde `SpinnerDialogVM` |
| `HandleDismissSpinnerDialog` | `UIHideSpinnerDialogSignal` | libère le spinner |
| `HandleShowPurchaseErrorDialog` | `UIShowPurchaseErrorDialogSignal` | dialogue d'erreur d'achat |
| `HandleShowServerErrorDialog` | `UIShowServerErrorDialogSignal` | dialogue d'erreur serveur |
| `OnSimpleDialogRelease` | — | remet `_simpleDialogObject` à `null` |
| `GetTitle(PopupType)` | — | lit `_popupTypeToTilteTable` |
| `ShowSimpleDialog(LocalizedString, LocalizedString)` | — | bas niveau |

`Root` (`IUIRoot`) retourne le `Transform` du `UIPopupCanvas`.

### 2.3 `UIDialogController`

```csharp
public class UIDialogController : MonoBehaviour, IUIRoot
{
    private Transform IUIRoot.Root => GetComponent<Transform>();   // longueur IL 78
}
```

C'est la **couche** des dialogues (`UIDialogCanvasLayer`, `CanvasType.Dialog = 2`), pas un contrôleur de contenu. Il fournit seulement le `Transform` racine pour le pool. Le contenu vient des prefabs pris par le contrôleur demandeur.

---

## 3. Les deux modales du contrôleur

### 3.1 Dialogue simple — id `89`

`SimpleDialogVM : ViewModel<SimpleDialogModel>, IInjectMenuDependencies`.

| Offset | Champ |
|---:|---|
| `0x58` | `_title` : `LocalizeStringEvent` |
| `0x60` | `_body` : `LocalizeStringEvent` |
| `0x68`–`0x78` | `_button1`, `_button2`, `_button3` : `LocalizeStringEvent` |
| `0x80`–`0x82` | `_button1Enabled`, `_button2Enabled`, `_button3Enabled` |
| `0x88` | `_uiPool` : `IUIObjectPool` |

Méthodes : `Inject`, `OnButton1Click`, `OnButton2Click`, `OnButton3Click`.

`SimpleDialogModel` :

```csharp
public class SimpleDialogModel
{
    public LocalizedString Title;                  // +0x10
    public LocalizedString BodyText;               // +0x18
    public SimpleDialogButtonFlags ButtonFlags;    // +0x20
    public LocalizedString Button1Text;            // +0x28
    public LocalizedString Button2Text;            // +0x30
    public LocalizedString Button3Text;            // +0x38
    public Action OnButton1Click;                  // +0x40
    public Action OnButton2Click;                  // +0x48
    public Action OnButton3Click;                  // +0x50
}
```

Le modèle porte donc **à la fois** les textes et les callbacks. `ButtonFlags` active/désactive chaque bouton ; le VM expose `Button1Enabled`…`Button3Enabled` par binding.

### 3.2 Spinner — id `107`

`SpinnerDialogVM : ViewModel<SpinnerDialogModel>` avec une propriété `Text` (`WaitType`, `+0x58`). Le contrôleur garde l'instance (`_spinnerDialogObject`), et la libère seulement sur `UIHideSpinnerDialogSignal`. Un second `Show` ne doit pas créer un second spinner.

### 3.3 Modèle d'ouverture

```text
signal UIShowSimpleDialogSignal
  → HandleShowSimpleDialog(signal)
      ├─ si _simpleDialogObject existe déjà : le réutiliser
      ├─ obj = _simpleDialog.Show(_uiPool)        // id 89, canvas Popup
      ├─ construire SimpleDialogModel (titre, texte, boutons, callbacks)
      ├─ obj.Owner.UpdateSerializableModel(model)
      └─ _simpleDialogObject = obj
```

`OnSimpleDialogRelease` remet `_simpleDialogObject` à `null` quand l'écran se libère.

---

## 4. Tables de titres et d'erreurs

Trois assets `LocalizedStringTable` référencés par le contrôleur :

| Champ | Asset | GUID d'asset |
|---|---|---|
| `_popupTypeToTilteTable` | `PopUpTitleTable.asset` | `22c2367473bfa8f4d9cfeacc02d2740d` |
| `_purchaseErrorStringTable` | `PurchaseErrorStringTable.asset` | `88440368dd87c284f914fe6b20237367` |
| `_serverErrorStringTable` | `ServerErrorStringTable.asset` | `aea32c21a87e7394eba5e443537e0f72` |

Contenu résolu en `en-US` :

| Table | Clé d'enum | Table/clé | Valeur |
|---|---|---|---|
| `PopUpTitleTable` | `PopUpType 0` | `Shop/PurchaseErrorTitle` | Purchase Error |
| `PopUpTitleTable` | `PopUpType 1` | `GlobalUI/ServerErrorTitle` | Server Error |
| `PurchaseErrorStringTable` | `ErrorType 1` | `Shop/PurchaseErrorTooMany` | Cannot purchase this many items at once. |
| `PurchaseErrorStringTable` | `ErrorType 2` | `Shop/PurchaseErrorMissingDefinition` | The Item is missing a proper Steam Definition. |
| `PurchaseErrorStringTable` | `ErrorType 3` | `Shop/PurchaseErrorRecipeNotFound` | This item is not properly set up for purchase. |
| `PurchaseErrorStringTable` | `ErrorType 4` | `Shop/PurchaseErrorRequiredItems` | Do not own enough currency to purchase this item. |
| `PurchaseErrorStringTable` | `ErrorType 5`–`7` | `Shop/PurchaseErrorFailed` | The purchase of this item has failed. Please try again later. |
| `PurchaseErrorStringTable` | `ErrorType 8` | `Shop/PurchaseErrorUnknown` | An unknown purchasing issue has occured. |
| `ServerErrorStringTable` | `ErrorType 1` | `GlobalUI/ServerErrorTimeOut` | Server Timed Out |
| `ServerErrorStringTable` | `ErrorType 2` | `GlobalUI/ServerErrorGeneralFailure` | General Failure |
| `ServerErrorStringTable` | `ErrorType 3` | `GlobalUI/ServerErrorBackOff` | Too many server requests at this time |

Il n'y a **aucune entrée sérialisée** pour `PopUpType > 1`, `ErrorType > 8` (achat) ni `ErrorType > 3` (serveur). Le repli pour une valeur inconnue n'est pas prouvé.

> Ces trois GUID sont des assets `LocalizedStringTable`, pas des GUID de collection. Ne pas les chercher dans les 29 collections.

**Prouvé par désassemblage** : `HandleShowPurchaseErrorDialog` appelle
`GetTitle(PopupType.PurchaseError = 0)` puis lit `_purchaseErrorStringTable` ;
`HandleShowServerErrorDialog` appelle `GetTitle(PopupType.ServerError = 1)`
puis lit `_serverErrorStringTable`. Les deux finissent dans `ShowSimpleDialog`,
qui prend `_simpleDialog` (id `89`) via `ShowUIObject.Show(pool)` puis
`GetComponent<SimpleDialogVM>()`. Les deux dialogues simples d'erreur
partagent donc l'unique prefab `89`.

---

## 5. Recette de reconstruction

### 5.1 Service de popups

```csharp
public sealed class PopupService
{
    readonly UiPoolManager _pool;
    readonly SignalRouter _signals;

    UiView _simple;
    UiView _spinner;

    public PopupService(UiPoolManager pool, SignalRouter signals)
    {
        _pool = pool; _signals = signals;
        _signals.Subscribe<UIShowSimpleDialogSignal>(OnShowSimple);
        _signals.Subscribe<UIShowSpinnerDialogSignal>(OnShowSpinner);
        _signals.Subscribe<UIHideSpinnerDialogSignal>(_ => HideSpinner());
    }

    void OnShowSimple(UIShowSimpleDialogSignal s)
    {
        _simple ??= _pool.Take(UiId.SimpleDialog, CanvasType.Popup);
        _simple.UpdateModel(new SimpleDialogModel
        {
            Title = s.Title,
            BodyText = s.Description,
            ButtonFlags = SimpleDialogButtonFlags.Ok,
            Button1Text = s.Button1,
            OnButton1Click = s.OnConfirm,
        });
        _simple.Initialize();
    }

    void OnShowSpinner(UIShowSpinnerDialogSignal s)
    {
        if (_spinner != null) return;                    // un seul spinner
        _spinner = _pool.Take(UiId.SpinnerDialog, CanvasType.Popup);
        _spinner.UpdateModel(new SpinnerDialogModel { Text = s.WaitType });
        _spinner.Initialize();
    }

    void HideSpinner()
    {
        if (_spinner == null) return;
        _spinner.Release();
        _pool.Release(_spinner);
        _spinner = null;
    }

    public void ResetSimple() => _simple = null;         // sur OnRelease du dialogue
}
```

### 5.2 Erreur avec titre

```csharp
public void ShowError(ErrorDomain domain, ErrorType type)
{
    var title   = GetTitle(domain == ErrorDomain.Purchase ? PopupType.PurchaseError : PopupType.ServerError);
    var message = ResolveMessage(domain, type) ?? "ServerErrorGeneralFailure";
    ShowSimple(title, message);
}
```

### 5.3 Règles

| Règle | Raison |
|---|---|
| un seul `_simpleDialogObject` | le pool modal ne garde qu'un objet |
| un seul spinner | `UIHideSpinnerDialogSignal` libère l'unique instance |
| titres dans une `LocalizedStringTable` | pas de texte en dur |
| callbacks dans le **modèle**, pas dans le VM | le prefab est réutilisé |
| remettre la référence à `null` à la libération | évite un `MissingReferenceException` |

---

## 6. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| second dialogue qui remplace le premier | comportement normal du pool modal | libérer avant d'ouvrir |
| spinner impossible à fermer | `UIHideSpinnerDialogSignal` non posté | vérifier l'émetteur |
| titre vide | `PopupType` hors des 2 entrées | repli explicite |
| bouton absent | `ButtonFlags` ne l'active pas | vérifier le flag |
| callback jamais appelé | `Action` non sérialisé dans le modèle | passer le callback à la construction |
| deux spinners empilés | `_spinnerDialogObject` remis à `null` à tort | garder l'instance |
| texte = clé brute | table non chargée | charger `Shop` et `GlobalUI` |

---

## 7. Vérification

1. Deux `UIShowSimpleDialogSignal` successifs ne doivent pas produire deux objets actifs.
2. `UIHideSpinnerDialogSignal` libère le spinner et remet la référence à `null`.
3. `GetTitle(PopUpType 0)` = « Purchase Error », `PopUpType 1` = « Server Error ».
4. Le dialogue simple (`89`) et le spinner (`107`) sont bien pris sur `CanvasType.Popup` (`0`).
5. `UIDialogController.Root` renvoie le `Transform` du `UIDialogCanvasLayer`.

---

## Liens

- Dialogues secondaires (contenu) : [`../15_dialogues_secondaires.md`](../15_dialogues_secondaires.md)
- Connexion : [11_uiloginflowcontroller.md](11_uiloginflowcontroller.md)
- Pools : [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md)
- Canvas : [12_canvas_et_rendu.md](12_canvas_et_rendu.md)
- Localisation : [04_localisation_service.md](04_localisation_service.md)
