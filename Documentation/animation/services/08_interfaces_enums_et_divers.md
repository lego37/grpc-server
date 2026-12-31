# services/08 — Interfaces, enums et divers

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Nature | Détail |
|---|---|---|
| `AnimatorParameter` | class (`IntegerElement`) | `_animatorParameter`@0x18 (`string`), `GetName()` |
| `AnimatorParameterTable` | class (`IntegerTable`) | catalogue `IntKey<AnimatorParameter>` |
| `AnimationSimSyncMode` | enum | `None=0`, `SetupTime=1`, `Activation=2`, `TechTimer=3` |

> Les autres interfaces du lot (`IClipConfig`, `IAnimationProperty`,
> `IAnimationSyncControl`, `IEventOwnerAnimationComponent`,
> `ITimelineContextProvider`) sont documentées dans leurs fiches respectives.

---

## Comportement

- `AnimatorParameter` : nom de paramètre d'Animator (chaîne) indexé par clé
  entière (`IntegerElement<AnimatorParameter, AnimatorParameterTable>`) ;
- `AnimatorParameterTable` : catalogue (recherche par `IntKey`) ;
- `AnimationSimSyncMode` : pilote la synchronisation de l'animation sur la
  simulation dans `CommonAnimationComponent.Play`.

## Réimplémentation

```csharp
public class AnimatorParameter : IntegerElement<AnimatorParameter, AnimatorParameterTable>
{
    [SerializeField] private string _animatorParameter;   // +0x18
    public string AnimatorParameterName => _animatorParameter;
    public override string GetName() => _animatorParameter;
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| valeurs de `AnimationSimSyncMode` | prouvé | `AnimationSimSyncMode.cs` |
| modes utilisés | prouvé | `0x183B9C0F0` |

**État** : complet.

---

## Voir aussi

- [`../01_cartographie_stack.md`](../01_cartographie_stack.md)
- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)