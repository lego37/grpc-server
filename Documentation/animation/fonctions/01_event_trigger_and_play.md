# fonctions/01 — `Trigger`, `Play` et `CreateEventHandle`

**Rôle** : prouver le déclenchement et la lecture d'un événement d'animation.

**État** : **complet**.

---

## 1. `AnimationEventConfig.Trigger(EventContext)` — `0x183BA20A0`

```asm
test rbx,rbx ; je NRE                 ; context non nul
mov  r8,[rbx+0x20] ; test r8,r8 ; je  ; context.EventOwner non nul
call 0x180172F10                       ; resolution de l'owner
jmp  0x183BB8410                       ; TriggerUpdatableAndMonitorRequirement(event, context)
```

`Trigger` **ne joue pas** : il soumet l'animation au pipeline d'événements, qui
monitore les requirements (`IEventRequirementMonitor`) avant de lancer `Play`.

## 2. `AnimationEventConfig.Play(EventContext)` — `0x183BA2110`

```text
owner = context.EventOwner
foreach component in owner.GetComponents<IEventOwnerAnimationComponent>():
    if component.BelongsTo(config):        // vérification
        component.Play(requirement, config, context)
```

Preuve : itération sur la liste de composants (`[rbp+0x18]` = count,
`[rbp+rax*8+0x20]` = éléments), résolution par `TypeInfo:IEventOwnerAnimationComponent`
(`0x186AFAFB0`), appel virtuel `call r8`.

## 3. `CreateEventHandle(EventContext)` — `0x183BA22C0`

```text
handle = UnsafeGenericPool<AnimationEventHandle>.Get()
handle.Config = this
return handle
```

Preuve : `TypeInfo:UnsafeGenericPool<AnimationEventHandle>` (`0x186B02770`),
`UnsafeGenericPool.Get` (`0x1817D2F30`), écriture de `Config` (`+0x10`).

## 4. Réimplémentation

```csharp
public void Trigger(EventContext context)
    => TriggerUpdatableAndMonitorRequirement(this, context);

public void Play(EventContext context)
{
    foreach (var comp in context.EventOwner.GetComponents<IEventOwnerAnimationComponent>())
        comp.Play(context.Requirement, this, context);
}

public IEventHandle CreateEventHandle(EventContext context)
{
    var handle = UnsafeGenericPool<AnimationEventHandle>.Get();
    handle.Config = this;
    return handle;
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Trigger` → pipeline | prouvé | `0x183BA20A0` (`jmp 0x183BB8410`) |
| `Play` itère les composants | prouvé | `0x183BA2110` |
| handle poolé | prouvé | `0x183BA22C0` |

**État** : complet.

---

## 6. Voir aussi

- [`../11_evenements_et_timeline.md`](../11_evenements_et_timeline.md)
- [`../services/01_configs_et_evenements.md`](../services/01_configs_et_evenements.md)