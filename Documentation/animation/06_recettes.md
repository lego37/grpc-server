# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes.

Toutes les commandes partent de `E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier les types

```powershell
python -u _anim_types.py                 # 51 types
python -u _anim_extract.py > _anim_api.txt
python -u _anim_table.py > _anim_table.md
```

---

## 2. Lire le pont Animancer

```powershell
python -u il2cpp_disasm.py 0x183BA2110 0x183BA22C0 0x183BA3B30 0x183BA48B0 > _dis_anim.txt
```

Attendu :

- `Play(EventContext)` : itère les `IEventOwnerAnimationComponent` de
  `context.EventOwner` ;
- `CreateEventHandle` : `UnsafeGenericPool<AnimationEventHandle>.Get` ;
- `Play` : `AnimancerPlayable.get_Playable`, `set_Weight` ;
- `PlayInternal` : `AnimancerState Play(ITransition)` `0x180700C80`,
  `set_NormalizedTime` `0x18070D750`, `CopyFrom(AnimancerEvent.Sequence)`
  `0x1806FDE30`.

---

## 3. Reproduire un événement d'animation

1. charger l'`EventConfigAsset` et son `AnimationEventConfig` ;
2. `Trigger(EventContext)` (`0x183BA20A0`) pour soumettre aux requirements ;
3. `Play(EventContext)` (`0x183BA2110`) pour jouer sur chaque
   `IEventOwnerAnimationComponent` ;
4. laisser `AnimationEventPostUpdater` déclencher les sous-événements.

```csharp
eventContext.GetEventOwner().GetComponents<IEventOwnerAnimationComponent>()
    .ForEach(comp => comp.Play(requirement, config, eventContext));
```

---

## 4. Écrire une propriété d'animation

```csharp
public sealed class MyAnimProperty : IAnimationProperty
{
    public float TargetValue;
    public void Apply(IEventOwner data, AnimationEventRunTime state)
        => state.AnimancerState.Weight = TargetValue;
}
```

---

## 5. Créer un binder VFX synchronisé

```csharp
[RequireComponent(typeof(VisualEffect))]
public sealed class MyVfxSync : VFXBinderBase, IAnimationSyncControl
{
    public void OnAnimationSyncStart() { }
    public void OnAnimationSyncUpdate(float animationValue)
        => GetComponent<VisualEffect>().SetFloat("Exposed", animationValue);
    public void OnAnimationSyncEnd() { }
}
```

Puis un `AnimationSyncTriggerEventConfig` (`AnimationSource` = clip + property).

---

## 6. Reproduire un one-off

```csharp
var oneOff = gameObject.AddComponent<OneOffAnimation>();
oneOff.Clip = clip;
oneOff.Play();
```

`Play()` (`0x183B1C450`) → `Play(AnimationClip)` (`0x183B1C460`) : construit un
`PlayableGraph` + `AnimationClipPlayable`.

---

## 7. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _anim_types.txt   # 51, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py --root animation
```

---

## 8. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)
- [`../vfx/13_recettes.md`](../vfx/13_recettes.md)