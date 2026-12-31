# Fiches de fonction — `integrations`

Chaque fiche décrit un **algorithme** isolé : signature, pseudo-code prouvé,
adresses, complexité, cas limites, exemple réutilisable.

| # | Fiche | Algorithmes |
|---|---|---|
| 01 | [Cycle de vie d'un tween](01_uitween_lifecycle.md) | `RequestTween`, `Clean`, `RequestStop`, `RequestBackward`, `IsHandleActive`, `Sequence.Merge` |
| 02 | [Cycle de vie d'un binding](02_bindy_bind_lifecycle.md) | `Create`, `Initialize`, `InjectContext`, `Release`, `IsValid`, `Update` |
| 03 | [Transformation de valeur](03_bindy_transform.md) | bases `Boolean/Enum/IntKey/Int`, dérivés, `CanFormat` |
| 04 | [Conversion implicite](04_bindy_convert.md) | `CanConvert`, `Convert`, `SafeToString` |
| 05 | [Messages WebView](05_webview_messages.md) | `OnMessageEmitted`, `OnCanvasInitialized`, `OnCloseRequested` |
| 06 | [Typewriter d'emote](06_textanimator_typewriter.md) | `RefreshViewModel`, `set_Dialog`, `set_IsTypeWriter`, `PlayAnimation` |