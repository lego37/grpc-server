# Messages WebView

## 1. `KoreanComplianceDialogVM.OnCanvasInitialized(object, EventArgs)` — 0x183D05CF0

```csharp
_webView = CanvasWebViewPrefab.WebView;                 // IWebView get_WebView 0x1854A60B0
_webView.MessageEmitted          += OnMessageEmitted;
_webView.CloseRequested          += OnCloseRequested;
_webView.FocusedInputFieldChanged += OnFocusedInputFieldChanged;
ProcessAISInstructions();                               // 0x183D062D0
```

## 2. `OnMessageEmitted(object, EventArgs<string>)` — 0x183D06080

```csharp
Debug.Log("Message received from JavaScript: " + eventArgs.Value);
KRComplianceInjectedMessage msg =
    JsonUtility.FromJson<KRComplianceInjectedMessage>(eventArgs.Value);
if (msg.Type == KRComplianceInjectedMessage.CloseWebView)   // "closeWebView"
{
    OnConfirm();          // 0x183D05C80 → ValidateJudgeLogin()
}
```

Chaînes exactes : `"Message received from JavaScript: "`, `"closeWebView"`.

## 3. `ProcessAISInstructions()` — 0x183D062D0

```csharp
IWebView wv = CanvasWebViewPrefab.WebView;   // get_WebView
// injecte des instructions JS (PostMessage / ExecuteJavaScript)
// garde : index valide sinon ArgumentOutOfRangeException("index")
```

Preuve : `TypeInfo:IWebView`, `get_WebView`, `ArgumentOutOfRangeException("index")`.

## 4. `OnCloseRequested(object, EventArgs)` — 0x183D05FE0

```csharp
Debug.Log("Destroying the WebViewPrefab because window.close() was called.");
// détruit / rend au pool
```

## 5. `OnFocusedInputFieldChanged(object, FocusedInputFieldChangedEventArgs)` — 0x183D06200

```csharp
if (e.HasFocus) _webView.EnableKeyboardHotkeys();
else            _webView.DisableKeyboardHotkeys();
```

## 6. `OnConfirm()` — 0x183D05C80 et `CloseWebView(int)` — 0x183D06250

```csharp
_frontServer.ValidateJudgeLogin();
```

## 7. `Release()` — 0x183D05900

```csharp
_frontServer.ConnectionStatusChanged -= OnConnectionStatusChanged;
_webView.MessageEmitted          -= OnMessageEmitted;
_webView.CloseRequested          -= OnCloseRequested;
_webView.FocusedInputFieldChanged -= OnFocusedInputFieldChanged;
_webView.Release();
```

## 8. Côté JavaScript

```js
window.vuplex.postMessage(JSON.stringify({ Type: "closeWebView", Code: 0 }));
```

`KRComplianceInjectedMessage` : `Type` (string) @0x10, `Code` (int) @0x18.

## 9. Cas limites

- Un message JSON invalide ⇒ `JsonUtility.FromJson` retourne un objet par
  défaut (`Type == null`) : aucun crash, mais aucun effet.
- `Type` inconnu ⇒ ignoré.
- `OnCloseRequested` **détruit** le prefab : `Release()` doit être idempotent.
- `EnableKeyboardHotkeys` doit être équilibré par `DisableKeyboardHotkeys`.