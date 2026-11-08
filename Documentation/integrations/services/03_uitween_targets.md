# Cibles de tween (`TweenTransformScale`, `UITween*Color`, `UITweenRectTransform*`)

**Identité** : `Uncapped.TweenTransformScale`, `UITweenImageColor`,
`UITweenImageColorUsingTable`, `UITweenRectTransformOffset`,
`UITweenRectTransformScale`, `UITweenRectTransformSize`, `UITweenTMPColor`,
`UITweenTMPColorUsingTable` — `RGame.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/…` ; désassemblage
`_integ_dis_tween.u8.txt`.

## 1. Rôle et frontière

Chaque classe **lit et écrit une propriété Unity** via un couple
`DOGetter`/`DOSetter` et mémorise la valeur d'origine pour `Restore()`.
**Ne possède pas** les paramètres (voir [`02`](02_uitween_data.md)).

## 2. Cartographie

| Classe | Cible | Getter / Setter | Données |
|---|---|---|---|
| `TweenTransformScale` | `Transform.localScale` (avec `_from`) | `GetLocalScale` / `SetLocalScale` | `UITweenDataVector3` |
| `UITweenImageColor` | `Image.color` | `GetImageColor` / `SetImageColor` | `UITweenDataColor` |
| `UITweenImageColorUsingTable` | `Image.color` | idem | `UITweenDataColorUsingTable` |
| `UITweenTMPColor` | `TMP_Text.color` | `GetTMPColor` / `SetTMPColor` | `UITweenDataColor` |
| `UITweenTMPColorUsingTable` | `TMP_Text.color` | idem | `UITweenDataColorUsingTable` |
| `UITweenRectTransformOffset` | `RectTransform.localPosition` | `GetLocalPosition` / `SetLocalPosition` | `UITweenDataVector3` |
| `UITweenRectTransformScale` | `RectTransform.localScale` (facteur) | `GetLocalScale` / `SetLocalScale` | `UITweenDataFloat` |
| `UITweenRectTransformSize` | `RectTransform.sizeDelta` | `GetSize` / `SetSize` | `UITweenDataVector2` |

Offsets : `_getter`/`_setter` à 0x40/0x48 (0x48/0x50 pour
`UITweenRectTransformScale`), `_original*` à 0x30.

## 3. Flux d'exécution

Chaque cible suit le même patron (prouvé sur `TweenTransformScale`,
0x183B877A0) :

```
InitEvent():  _getter = new DOGetter<X>(Get) ; _setter = new DOSetter<X>(Set) ; _original = Get()
DoTween():    DOTween.To(_getter, _setter, _tweenData.To, _tweenData.Time)
                      .SetTarget(this).SetEase(_tweenData.Ease)
                      .SetLoops(_tweenData.Loop, _tweenData.LoopType)
Restore():    Set(_original)
```

Variantes :

- `TweenTransformScale` : la valeur de départ est `_from` (sérialisé), pas la
  valeur courante ; `SetLocalScale` écrit `localScale`.
- `UITweenRectTransformScale` : `_scaleTarget = _originalScale * To` (facteur
  `UITweenDataFloat.To`) ; `Restore` réapplique `_originalScale`.
- `*UsingTable` : `DoTween` résout d'abord `StaticTables.GetElement<object>(
  _tweenData.To)` (0x18121CCB0) puis anime la couleur résolue.
- `UITweenRectTransformOffset` mémorise `_orignalPosition` (sic) @0x30.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `DoTween` | `DG.Tweening.DOTween.To` + `SetTarget/SetEase/SetLoops` | getter/setter/valeur | `Tween` |
| `Get*`/`Set*` | `UnityEngine.UI.Image`, `TMPro.TMP_Text`, `RectTransform`, `Transform` | — | lecture/écriture |
| `UsingTable` | `StaticTables` | `IntKey<ColorType>` | `Color` |

## 5. Points d'entrée

Ce sont les **points d'extension** pour ajouter une cible (voir
[`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md) §1).
Ne pas modifier `UITweenComponent`/`UITweenRunner`.

## 6. Contraintes

- `TweenTransformScale` utilise `_from` : si l'objet a bougé entre l'édition et
  l'exécution, le tween repart de `_from`, pas de la position courante.
- Les setters écrivent **directement** la propriété : pas de layout rebuild
  forcé ; `RectTransform.sizeDelta` peut déclencher un rebuild UI.
- `*UsingTable` dépend d'une table de couleurs chargée (`StaticTables`).

## 7. Exemples techniques

```csharp
// TweenTransformScale
private void SetLocalScale(Vector3 scale) => _transform.localScale = scale;
private Vector3 GetLocalScale() => _transform.localScale;

// UITweenRectTransformScale
protected override void InitEvent() {
    _originalScale = _rect.localScale;
    _scaleTarget = Vector3.Scale(_originalScale, Vector3.one * _tweenData.To);
}
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_tween.u8.txt 0x183B877A0 0x183B88150 0x183B88BE0 0x183B891D0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `TweenTransformScale.DoTween` = `DOTween.To(...).SetTarget(...)` | prouvé | 0x183B877A0 |
| `UsingTable` résout via `StaticTables` | prouvé | 0x183B88150 |
| `Restore` réapplique la valeur mémorisée | prouvé | `_original*` + `Restore` (0x183B87FA0, 0x183B889F0, 0x183B88F00, 0x183B89480) |

**État** : complet.