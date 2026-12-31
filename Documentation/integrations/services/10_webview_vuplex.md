# WebView (Vuplex) — conformité coréenne

**Identité** : `Uncapped.UI.KoreanComplianceDialogVM`,
`Uncapped.UI.KRComplianceInjectedMessage` — `RGame.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/UI/{KoreanComplianceDialogVM,
KRComplianceInjectedMessage}.cs` ; `_integ_dis_misc.u8.txt`.

## 1. Rôle et frontière

Afficher la **page de conformité coréenne** (loi KR) dans un `WebView` et
traiter la réponse JavaScript (confirmation / fermeture). **Ne possède pas**
l'implémentation du WebView (`Vuplex.WebView`) ni la validation métier
(`FrontServerIntegration.ValidateJudgeLogin`).

## 2. Cartographie

`KoreanComplianceDialogVM : ViewModel<JudgeLoginData>, IInjectMenuDependencies`

| Champ | Offset |
|---|---|
| `_frontServer` (`FrontServerIntegration`) | 0x58 |
| `_uiPool` (`IUIObjectPool`) | 0x60 |
| `_signalRouter` (`SignalRouter`) | 0x68 |
| `_inputHandler` (`PlayerInputHandler`) | 0x70 |
| `_hasTextFieldFocus` | 0x78 |
| `CanvasWebViewPrefab` (`Vuplex.WebView.CanvasWebViewPrefab`) | 0x80 |

`KRComplianceInjectedMessage` : `const string CloseWebView = "closeWebView"` ;
`string Type` @0x10 ; `int Code` @0x18.

## 3. Flux d'exécution

```
Initialize()                    0x183D057D0
  InitializeBindings(true)
  _frontServer.ConnectionStatusChanged += OnConnectionStatusChanged
  CanvasWebViewPrefab.Initialized       += OnCanvasInitialized

OnCanvasInitialized(s,e)        0x183D05CF0
  _webView = CanvasWebViewPrefab.WebView
  _webView.MessageEmitted           += OnMessageEmitted
  _webView.CloseRequested           += OnCloseRequested
  _webView.FocusedInputFieldChanged += OnFocusedInputFieldChanged
  ProcessAISInstructions()        0x183D062D0

OnMessageEmitted(s, EventArgs<string>)  0x183D06080
  Debug.Log("Message received from JavaScript: " + e.Value)
  var msg = JsonUtility.FromJson<KRComplianceInjectedMessage>(e.Value)
  if (msg.Type == "closeWebView") { … OnConfirm / fermeture … }

OnCloseRequested(s,e)           0x183D05FE0
  Debug.Log("Destroying the WebViewPrefab because window.close() was called.")
  → Release/retour au pool

OnFocusedInputFieldChanged      0x183D06200
  focus ? _webView.EnableKeyboardHotkeys() : _webView.DisableKeyboardHotkeys()

OnConfirm()                     0x183D05C80  → _frontServer.ValidateJudgeLogin()
CloseWebView(int _)             0x183D06250  → _frontServer.ValidateJudgeLogin()
OnConnectionStatusChanged(sig)  0x183D06500  → fermeture/retour
Release()                       0x183D05900  → désabonnements + _webView.Release()
Inject(IMenuDependenciesProvider) 0x183D055B0
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `CanvasWebViewPrefab` | `Vuplex.WebView` | `Canvas` + URL | `IWebView` |
| `OnMessageEmitted` | `JsonUtility` (`UnityEngine.JSONSerializeModule`) | JSON | `KRComplianceInjectedMessage` |
| `OnConfirm` | `FrontServerIntegration.ValidateJudgeLogin` | — | validation serveur |
| `OnFocusedInputFieldChanged` | `IWebView.Enable…/DisableKeyboardHotkeys` | focus | hotkeys |
| `InitializeBindings` | `ViewModel` (LOT-12) | — | bindings |

## 5. Points d'entrée

- `Initialize()` (0x183D057D0) : entrée de l'écran.
- `OnMessageEmitted` (0x183D06080) : **point d'extension** pour de nouveaux
  messages JS (voir [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md) §5).
- `CanvasWebViewPrefab` (champ public) : remplaçable dans le prefab.

## 6. Contraintes

- `IWebView` n'existe qu'après `Initialized` : ne pas l'utiliser dans
  `Initialize()`.
- `JsonUtility` ne désérialise que des champs (`Type`, `Code`), pas de
  propriétés.
- `OnCloseRequested` **détruit** le prefab : ne pas réutiliser l'instance.
- `OnFocusedInputFieldChanged` doit toujours rétablir/retirer les hotkeys.
- L'écran dépend de `FrontServerIntegration` (connexion) : un échec réseau
  ferme le dialogue (`OnConnectionStatusChanged`).

## 7. Exemples techniques

```csharp
private void OnMessageEmitted(object sender, EventArgs<string> e)
{
    Debug.Log("Message received from JavaScript: " + e.Value);
    var msg = JsonUtility.FromJson<KRComplianceInjectedMessage>(e.Value);
    if (msg.Type == KRComplianceInjectedMessage.CloseWebView)
        OnConfirm();
}

private void OnCloseRequested(object sender, EventArgs e)
{
    Debug.Log("Destroying the WebViewPrefab because window.close() was called.");
    _uiPool.Release(this);
}
```

JavaScript côté page :

```js
window.vuplex.postMessage(JSON.stringify({ Type: "closeWebView", Code: 0 }));
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_misc.u8.txt 0x183D057D0 0x183D05CF0 0x183D06080 0x183D05FE0 0x183D06250
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Initialize` abonne `Initialized` + `ConnectionStatusChanged` | prouvé | 0x183D057D0 (`EventHandler`, `Action<ConnectionStatusSignal>`) |
| `OnCanvasInitialized` abonne `MessageEmitted`/`CloseRequested`/`FocusedInputFieldChanged` | prouvé | 0x183D05CF0 (`IWebView get_WebView`) |
| message logué + `JsonUtility.FromJson` | prouvé | 0x183D06080 (`"Message received from JavaScript: "`, `0x1814C41F0`) |
| `OnCloseRequested` logue et détruit | prouvé | 0x183D05FE0 (chaîne exacte) |
| focus ⇒ hotkeys | prouvé | 0x183D06200 (`Enable/DisableKeyboardHotkeys`) |

**État** : complet.