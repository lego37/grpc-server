# 05 — Contraintes

## 1. Unity / IL2CPP

| Contrainte | Impact |
|---|---|
| **IL2CPP AOT** | Les génériques (`UITweenDataGeneric<T>`, `BooleanToValueTransformer<T>`, `EnumToValueTransformer<T>`, `IntKeyToValueTransformer<T>`, `IntToValueTransformer<T>`, `EnumFlagsToValueArrayTransformer<T>`) ne sont compilés que pour les instanciations utilisées. Créer un `T` inédit exige un nouveau build. |
| Instanciations partagées | `BooleanToValueTransformer<T>` pour `LocalizedString`/`Material`/`Sprite` passe par la version partagée (`__Il2CppFullySharedGenericType`) : le corps est commun. |
| `ScriptableObject` | Les données de tween et les transformeurs sont des assets : `[SerializeField]` uniquement, pas de constructeur. |
| `[SerializeReference]` | `UITweenSequence.SequenceList.ConcurrentTweens`, `UITweenDataColor.From`, `MaterialPropertyTweenDefinition.Value` exigent un **type concret sérialisable**. |
| `[Conditional("UNITY_EDITOR")]` | Les 8 attributs Odin **disparaissent** du build joueur : aucun effet runtime. |
| `DontDestroyOnLoad` | `UITweenComponent` vit avec l'écran ; `OnDisable` tue les tweens. |

## 2. DOTween

| Contrainte | Détail |
|---|---|
| Un tween = un handle | `UITweenRunner` ne gère **qu'un** tween actif à la fois ; un `RequestTween` concurrent est refusé si priorité `<=` |
| `Kill(false)` | `Clean`/`RequestStop` utilisent `Kill(false)` (pas de `complete`) : les callbacks `OnComplete` ne sont pas invoqués |
| `SetTarget(this)` | Nécessaire pour que `DOTween.Kill(target)` nettoie le tween (bonne pratique du framework) |
| `OnComplete` | `EnsureCachedCleanAction()` crée une `Action` mémorisée pour éviter les allocations |
| `Sequence` | Un `Sequence` n'accepte que des tweens **non imbriqués** ; `ValidateAddToSequence` renvoie `false` sinon |
| `TweenManager.Restart` | Rejoue la séquence existante plutôt que d'en recréer une |

## 3. Bindy

| Contrainte | Détail |
|---|---|
| `BindingCollection` non initialisée | `Update`/`UpdateAll` sont des no-op tant que `_initialized` est faux |
| `UpdateBindings(name)` | Le nom doit correspondre à un `Bindable` cible, sinon aucun binding n'est mis à jour |
| `[Bindable]` | Une propriété sans `[Bindable]` échoue (`IsVariableBindable` → `GetCustomAttribute<BindableAttribute>()` nul) |
| `Bind` de Doozy | `Binding.Create` dépend de `Bind.GetBind(BindId)` (registre Doozy) |
| `CanSendTo` | Exige un convertisseur implicite **ou** un transformeur compatible |
| `GetBindingError` | Les messages sont destinés à l'éditeur (souvent longs) : ne pas les parser |

## 4. Converters / Transformers

| Contrainte | Détail |
|---|---|
| `CanConvert` | Égalité stricte des types (`source == sourceType && target == targetType`), pas d'héritage |
| `registerToConverterRegistry` | Toujours `true` pour les 9 convertisseurs du jeu → visibles globalement |
| Ordre de résolution | Le `ConverterRegistry` choisit le premier convertisseur compatible ; un convertisseur trop général masquerait les autres |
| Transformeurs | `Transform(source, target)` est **pure** ; `target` sert au typage/à la conversion, pas d'état partagé |
| `fromTypes`/`toTypes` | Définissent `CanFormat` ; un type manquant rend le transformeur inutilisable |

## 5. WebView (Vuplex)

| Contrainte | Détail |
|---|---|
| `CanvasWebViewPrefab` | Nécessite un `Canvas` + un render mode compatible ; l'initialisation est asynchrone (`Initialized`) |
| `IWebView` | Le `WebView` n'existe **qu'après** `OnCanvasInitialized` — ne pas l'utiliser avant |
| Hotkeys | Doivent être désactivées quand l'input field n'a pas le focus (`DisableKeyboardHotkeys`) |
| Messages | Chaînes JSON uniquement ; `JsonUtility` ne gère pas les propriétés |
| `window.close()` | Déclenche `CloseRequested` : le prefab est détruit et rendu au pool |

## 6. TextAnimator / Animancer / Odin

| Contrainte | Détail |
|---|---|
| `TAnimCore` | Doit être présent sur le `TMP_Text` ; `SetText`/typewriter sont pilotés par le VM |
| `SoloAnimation` | Animancer : un seul clip à la fois ; `Play(clip)` après `Time = 0` |
| `LocalizedString` | `GetLocalizedString()` dépend de `LocalizationSettings.Instance` (table chargée) |
| Odin | Attributs d'éditeur ; un `PropertyDrawer` manquant = attribut ignoré |
| `ToggleButtons` | 11 paramètres nommés ; `singleButton` change le rendu |

## 7. Ce qui est impossible avec les artefacts

- **Corps HLSL** des shaders tiers (RichFX, VolumetricWarFog) : bytecode DXBC,
  hors LOT-21.
- **Drawers Odin** : `Sirenix.OdinInspector.Attributes` ne contient que les
  attributs ; les *processors* sont dans une DLL éditeur non exportée.
- **`DoozyRuntime`** : cœur de la bibliothèque non documenté ici (hors
  périmètre), seuls les points d'extension du jeu le sont.