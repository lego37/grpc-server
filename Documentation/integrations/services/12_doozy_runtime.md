# Runtime Doozy (`Uncapped.UI.Doozy.Runtime`)

**Identité** : `Uncapped.UI.Doozy.Runtime.UncappedDoozyExtensions`,
`Uncapped.UI.Doozy.Runtime.UISelectableColorAnimatorBindReceiver` — `RGame.dll`
— **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/UI/Doozy/Runtime/*.cs` ;
`_integ_dis_misc.u8.txt`.

## 1. Rôle et frontière

Deux ponts entre le jeu et Doozy :

1. `UncappedDoozyExtensions` : applique la **sorting layer** UI standard
   (`RGameConsts`) aux objets/containers/animators Doozy.
2. `UISelectableColorAnimatorBindReceiver` : **reçoit** des couleurs bindées
   (`Bindy`) et les applique à un `UISelectableColorAnimator` (Doozy) par état
   de sélection.

**Ne possède pas** `UISelectableColorAnimator` / `ColorAnimator` (Doozy).

## 2. Cartographie

`UISelectableColorAnimatorBindReceiver : MonoBehaviour, IInitializeHandler` :

| Champ | Offset |
|---|---|
| `_animator` (`UISelectableColorAnimator`) | 0x20 |
| `_isInitializationFrame` | 0x28 |
| `_normalColor` (`IntKey<ColorType>`) | 0x2C |
| `_highlightedColor` | 0x30 |
| `_pressedColor` | 0x34 |
| `_disabledColor` | 0x38 |

Propriétés publiques (`NormalColor`, `HighlightedColor`, `PressedColor`,
`DisabledColor`) avec `[Tooltip("For editor preview debugging only…")]`.

## 3. Flux d'exécution

```
[IInitializeHandler.Initialize()]        0x183D6D1A0
  Timing.RunCoroutineLate(FinishInitializationFrame())
      → attend une frame (laisse Doozy s'initialiser)
      → GetComponent() (_animator)
      → applique les 4 couleurs (UpdateTargetColor pour chaque état)

set_NormalColor(key)      0x183D6D320 → UpdateTargetColor(Normal, key)
set_HighlightedColor(key) 0x183D6D3D0 → UpdateTargetColor(Highlighted, key)
set_PressedColor(key)     0x183D6D470 → UpdateTargetColor(Pressed, key)
set_DisabledColor(key)    0x183D6D510 → UpdateTargetColor(Disabled, key)

UpdateTargetColor(state, key)  0x183D6D700
  color = StaticTables.GetElement<object>(key)          // 0x18121CCB0
  reaction = _animator.GetAnimation(state)              // Doozy
  reaction.animation.targetColor = color                // ColorTargetReaction
```

`UncappedDoozyExtensions.InitsortingLayerUIGame` (3 surcharges) :

```
InitsortingLayerUIGame(GameObject)     0x183D6DA80
InitsortingLayerUIGame(UIContainer)    0x183D6DB60
InitsortingLayerUIGame(ColorAnimator)  0x183D6DCE0
  → applique RGameConsts.<sortingLayer> (via GameObject/Canvas/Animator)
```

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `InitsortingLayerUIGame` | `RGameConsts` + Unity `Renderer/Canvas` | objet UI | sorting layer |
| `UpdateTargetColor` | `StaticTables` (`GetElement`), `UISelectableColorAnimator` | `IntKey<ColorType>` | `ColorTargetReaction.targetColor` |
| `FinishInitializationFrame` | `MEC.Timing` (`RunCoroutineLate`) | — | frame différée |

## 5. Points d'entrée

- `IInitializeHandler.Initialize` : entrée d'initialisation (cycle de vie jeu).
- Les **setters** de couleur sont les points de binding (`bindable`).

## 6. Contraintes

- L'initialisation est **différée d'une frame** : les couleurs ne sont pas
  appliquées avant la fin de la frame d'initialisation
  (`_isInitializationFrame`).
- `UpdateTargetColor` dépend de `StaticTables` (tables de couleurs) : une clé
  `INVALID_SELECTION` ne modifie pas la couleur (tooltip).
- `UISelectableColorAnimator` est requis (`[RequireComponent]`).

## 7. Exemples techniques

```csharp
[RequireComponent(typeof(UISelectableColorAnimator))]
public class UISelectableColorAnimatorBindReceiver : MonoBehaviour, IInitializeHandler
{
    private UISelectableColorAnimator _animator;   // 0x20
    private IntKey<ColorType> _normalColor;        // 0x2C
    private bool _isInitializationFrame;           // 0x28

    private void UpdateTargetColor(UISelectionState state, IntKey<ColorType> color)
    {
        var c = StaticTables.GetElement<object>(color);
        _animator.GetAnimation(state).animation.targetColor = (Color)c;
    }
}
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_misc.u8.txt 0x183D6D1A0 0x183D6D700 0x183D6DA80
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Initialize` = `RunCoroutineLate(FinishInitializationFrame())` | prouvé | 0x183D6D1A0 (`TypeInfo:Timing`, `RunCoroutineLate`) |
| `UpdateTargetColor` = `StaticTables` + `GetAnimation(state)` | prouvé | 0x183D6D700 (`GetAnimation`, `ColorTargetReaction.get_animation`) |
| `InitsortingLayerUIGame` utilise `RGameConsts` | prouvé | 0x183D6DA80/0x183D6DB60/0x183D6DCE0 (`TypeInfo:RGameConsts`) |

**État** : complet.