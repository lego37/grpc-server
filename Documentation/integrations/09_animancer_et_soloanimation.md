# 09 — Animancer et `SoloAnimation`

**Identité** : intégration **Animancer** (`Animancer.dll`,
`Animancer.SoloAnimation`) côté jeu — **prouvé** par désassemblage.
**Sources** : `DiffableCs/Animancer/Animancer/SoloAnimation.cs` ;
`DiffableCs/RGame/Uncapped/UI/EmoteDisplayVM.cs` ;
[`../animation/annexes/animancer.md`](../animation/annexes/animancer.md) (LOT-06).

## 1. Rôle et frontière

L'intégration Animancer du jeu est **déjà documentée par LOT-06** (voir
[`../animation/annexes/animancer.md`](../animation/annexes/animancer.md) et
[`../animation/10_animancer_et_bridge.md`](../animation/10_animancer_et_bridge.md)).
LOT-21 ne duplique pas ce travail ; elle ajoute le seul **point d'intégration
qui n'était pas couvert** : `Animancer.SoloAnimation` utilisé par
`EmoteDisplayVM`.

## 2. `Animancer.SoloAnimation` (bibliothèque)

| Membre | VA |
|---|---|
| `Animator Animator` | 0x1806EA1F0 / 0x180717030 |
| `AnimationClip Clip` | 0x1806F9FE0 / 0x1807170F0 |
| `bool StopOnDisable` | 0x1807171C0 / 0x180717220 |
| `bool IsPlaying` | 0x180717290 / 0x1807172A0 |
| `float Speed` | 0x180717400 / 0x180717410 |
| `bool FootIK` | 0x18070D000 / 0x180717490 |
| `float Time` | 0x180717500 / **0x180717610** |
| `float NormalizedTime` | 0x180717690 |
| `void Play(AnimationClip)` | **0x180717800** |

`SoloAnimation` joue **un seul clip** à la fois, sans graphe partagé : c'est
adapté aux objets isolés (emote, preview) qui ne doivent pas perturber
l'`AnimancerComponent` global.

## 3. Intégration dans `EmoteDisplayVM`

| Champ / appel | Offset / VA |
|---|---|
| `_soloAnimation` | 0x70 |
| `_animation` (`AnimationClip`) | 0x98 |
| `_defaultAnimation` | 0x78 |
| `PlayAnimation()` | 0x183CA22A0 |
| `set_Time(0)` | 0x180717610 |
| `Play(_animation)` | 0x180717800 |
| `set_Animation(clip)` | 0x183CA1960 |

```csharp
private void PlayAnimation()
{
    if (_animation == null) return;      // garde
    _soloAnimation.Time = 0f;            // 0x180717610
    _soloAnimation.Play(_animation);     // 0x180717800
}
```

`set_Animation` (0x183CA1960) déclenche `UpdateAnimation(AssetReferenceT<AnimationClip>)`
(0x183CA2050) qui charge le clip via **Addressables** puis pousse la valeur.

## 4. Flux

```
EmoteDisplayVM.Create()
  → base.Create() (ViewModel)
  → (plus tard) RefreshViewModel / set_Animation
       → UpdateAnimation(AssetReference) → Addressables → set_Animation(clip)
  → Show() → PlayAnimation() → SoloAnimation.Time = 0 ; Play(clip)
  → Hide(instant) → stop/pause
```

## 5. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `EmoteDisplayVM.PlayAnimation` | `Animancer.SoloAnimation` | `AnimationClip` | clip joué |
| `EmoteDisplayVM.set_Animation` | `Unity.Addressables` | `AssetReferenceT<AnimationClip>` | clip chargé |
| `EmoteDisplayVM.UpdateVfx` | `Unity.Addressables` + `VisualEffect` | `AssetReferenceT<VisualEffectAsset>` | VFX |
| `EmoteDisplayVM.UpdateMaterial` | `Unity.Addressables` | `AssetReferenceT<Material>` | matériau |

## 6. Points d'entrée / extensions

- Remplacer le clip par défaut : `_defaultAnimation` (0x78).
- Découpler l'animation du dialogue : `PlayAnimation()` est privé ; passer par
  `Animation` (setter) qui déclenche le chargement Addressables.
- Pour un objet non-VM : utiliser directement `SoloAnimation` + `Play`.

## 7. Contraintes

- `SoloAnimation` anime l'`Animator` du même GameObject : ne pas le combiner
  avec un `AnimancerComponent` qui pilote le même `Animator`.
- `Time = 0` avant `Play` : `Play` ne réinitialise pas le temps.
- Le clip vient d'Addressables : il peut être `null` tant que le chargement
  asynchrone n'est pas terminé (`PlayAnimation` doit garder un test null).

## 8. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `PlayAnimation` = `Time = 0` puis `Play(clip)` | prouvé | 0x183CA22A0 → 0x180717610 + 0x180717800 |
| `SoloAnimation` est bien la classe Animancer | observé | `find_group.py "Animancer/SoloAnimation"` |
| Animancer global déjà documenté | — | [`../animation/annexes/animancer.md`](../animation/annexes/animancer.md) |

**État** : complet.