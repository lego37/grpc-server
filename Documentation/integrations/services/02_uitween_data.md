# Données de tween (`UITweenData*`, `MaterialPropertyTween*`)

**Identité** : `Uncapped.UITweenDataGeneric<T>`,
`UITweenDataColor(+UsingTable)`, `UITweenDataFloat`, `UITweenDataVector2`,
`UITweenDataVector3`, `MaterialPropertyTween`,
`MaterialPropertyTweenDefinition`, `MaterialPropertyTweenTable` — `RGame.dll` —
**prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/{UITweenData*,MaterialPropertyTween*}.cs` ;
désassemblage `_integ_dis_tween.u8.txt`.

## 1. Rôle et frontière

Portent les **paramètres d'animation** (valeur cible, durée, easing, boucles) et
la **courbe** des tweens de propriétés de matériau. **Ne possèdent pas** le
`Tween` (créé par les cibles) ni l'application à l'objet.

## 2. Cartographie

`UITweenDataGeneric<T> : ScriptableObject` — champs après l'en-tête 0x18 :

| Champ | Offset | Type |
|---|---|---|
| `To` | 0x18 | `T` |
| `Time` | 0x18 + sizeof(T) | `float` |
| `Ease` | +4 | `DG.Tweening.Ease` |
| `LoopType` | +4 | `DG.Tweening.LoopType` |
| `Loop` | +4 | `int` |

Exemple mesuré pour `T = Vector3` (12 o) : `To`@0x18, `Time`@0x24.

Sous-types :

| Type | `T` | Spécificité |
|---|---|---|
| `UITweenDataColor` | `Color` | + `[SerializeReference] OptionalValueColor From` @0x38 |
| `UITweenDataColorUsingTable` | `IntKey<ColorType>` | couleur résolue par `StaticTables` |
| `UITweenDataFloat` | `float` | — |
| `UITweenDataVector2` | `Vector2` | — |
| `UITweenDataVector3` | `Vector3` | — |

`MaterialPropertyTween*` (tweening **par courbe**, sans DOTween) :

| Type | Champs |
|---|---|
| `MaterialPropertyTween : IntegerElement<…>` | `_definition` @0x18 |
| `MaterialPropertyTweenDefinition : ScriptableObject` | `_name` (`IntKey<MaterialPropertyName>`)@0x18, `_curve` (`AnimationCurve`)@0x20, `Value` (`IMaterialMetaValue`)@0x28 |
| `MaterialPropertyTweenTable : IntTable<…>` | `FirstElementName` ; constante `"0 - UNDEFINED"` |

## 3. Flux d'exécution

- Les cibles lisent `_tweenData.To`, `.Time`, `.Ease`, `.Loop`, `.LoopType` et
  les passent à `DOTween.To(...)` (voir [`03`](03_uitween_targets.md)).
- `UITweenDataColorUsingTable` / `UITween{TMP,Image}ColorUsingTable` :
  `StaticTables.GetElement<object>(IntKey<ColorType>)` (`0x18121CCB0`) résout
  la couleur avant le tween.
- `MaterialPropertyTweenDefinition.FixedDuration` (0x183BB57F0) :
  `_curve.keys[last].time` (via `Keyframe get_Item`).
  `InterpolateValue(t)` (0x183BB58D0) : `_curve.Evaluate(t / FixedDuration)`.

## 4. Dépendances

| Membre | Module | Attend | Produit |
|---|---|---|---|
| `UITweenDataGeneric<T>` | `DG.Tweening` (Ease/LoopType) | — | paramètres |
| `UITweenDataColorUsingTable` | `StaticTables` / tables de couleurs | `IntKey<ColorType>` | `Color` |
| `MaterialPropertyTweenDefinition.FixedDuration` | `AnimationCurve` | — | `float` |
| `MaterialPropertyTweenDefinition.InterpolateValue` | `AnimationCurve.Evaluate` | progression `[0,1]` | valeur |

## 5. Points d'entrée

Créer un asset via `Assets/Create/Scriptable Objects/UI/UI Tween …`
(`[CreateAssetMenu]`). Les assets sont référencés par les `UITween*`.

## 6. Contraintes

- `UITweenDataGeneric<T>` est **générique AOT** : un nouveau `T` exige un
  build (voir [`../05_contraintes.md`](../05_contraintes.md) §1).
- `MaterialPropertyTween` n'utilise **pas** DOTween : c'est une interpolation
  `AnimationCurve` (ne pas chercher `Tween`).
- `From` (`OptionalValueColor`) n'existe que pour `UITweenDataColor`.

## 7. Exemples techniques

```csharp
// asset : UITweenDataVector3
//   To   = (1,1,1)
//   Time = 0.25
//   Ease = Ease.OutBack
//   Loop = 0, LoopType = LoopType.Restart

// asset : MaterialPropertyTweenDefinition
float d = definition.FixedDuration;          // dernière key de la courbe
float v = definition.InterpolateValue(t);    // t ∈ [0, d]
```

## 8. Recettes

```powershell
python -u _utils_summarize.py _integ_dis_tween.u8.txt 0x183BB57F0 0x183BB58D0 0x183B88150
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `To`@0x18, `Time`@0x24 pour `Vector3` | prouvé | 0x183B877A0 (`movss xmm7,[rax+0x24]`) |
| `UsingTable` résout via `StaticTables` | prouvé | 0x183B88150 (`StaticTables.GetElement`) |
| `FixedDuration` = dernière key | prouvé | 0x183BB57F0 (`Keyframe get_Item`) |
| `InterpolateValue` = `Evaluate(t/FixedDuration)` | prouvé | 0x183BB58D0 |

**État** : complet.