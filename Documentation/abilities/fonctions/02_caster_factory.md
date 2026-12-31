# fonctions/02 — `AbilityCasterFactory` (mapping `CastType` → caster)

**Rôle** : prouver le point unique qui choisit le caster.

**État** : **complet**.

---

## 1. `GetAbilityCaster(group)` — `0x18379DE40`

```text
if _instantiatedCasters.TryGetValue(group, out caster): return caster
caster = InstantiateCasterForAbility(group)
_instantiatedCasters[group] = caster
return caster
```

Preuve : `mov rcx,[rbx+0x80]` (dictionnaire), `call 0x182D73750`
(`Dictionary.TryGetValue`), puis `call 0x18379DF10`, puis
`Dictionary.set_Item` (`0x182D8FC20`).

## 2. `InstantiateCasterForAbility(group)` — `0x18379DF10`

```asm
mov  rdx,[r12]            ; group
mov  rax,[rdx+0x1C8]      ; vtable get_CastType
mov  rdx,[rdx+0x1D0]
call rax                  ; CastType
add  eax,-2
cmp  eax,8
ja   throw                ; hors 2..10
lea  rdx,[rip-0x379E018]  ; base d'image
cdqe
mov  ecx,[rdx+rax*4+0x379E538]   ; table de saut (9 entrées)
add  rcx,rdx
jmp  rcx
```

Table (`0x18379E538`) :

| CastType | Bloc | Construction |
|---:|---|---|
| 2 (`Instant`) | `0x18379E026` | `InstantAbilityCaster` (`0x1837A1CC0`) |
| 3 (`TargetUnit`) | `0x18379E089` | `TargetUnitAbilityCaster` (`0x1837AB570`) |
| 4 (`TargetGround`) | `0x18379E0D1` | `TargetGroundAbilityCaster` (`0x1837AA430`) |
| 5 (`TargetUnitOrGround`) | `0x18379E125` | `CompositeAbilityCaster(2)` (`0x18379EEE0`) + `AddToStack(TargetGround)` (`0x1837AA430`) + `AddToStack(TargetUnit)` (`0x1837AB570`) |
| 6 (`PlaceUnit`) | `0x18379E2DA` | `PlaceUnitAbilityCaster` (`0x1837A2F00`) |
| 7 (`PingGround`) | `0x18379E35B` | `PingGroundCaster` (`0x1837A2470`) |
| 8 (`SprayGround`) | `0x18379E3AF` | `SprayGroundCaster` (`0x1837A8B00`) |
| 9 (`Passive`) | `0x18379E442` | `xor eax,eax` → **`null`** |
| 10 (`PingInstant`) | `0x18379E449` | `PingInstantCaster` (`0x1837A2980`) |

Hors plage : `NotImplementedException` avec la chaîne
`"No Implementation for '{0}' Ability Caster"` (`Format` `0x1833889F0`,
`NotImplementedException(String)` `0x1835964B0`).

## 3. Réimplémentation

```csharp
public IAbilityCaster InstantiateCasterForAbility(AbilityGroup group)
    => group.CastType switch
    {
        AbilityCastType.Instant          => new InstantAbilityCaster(group, _cursorProvider, _unitManager),
        AbilityCastType.TargetUnit       => new TargetUnitAbilityCaster(group, _cursorProvider, _simulation, _unitManager, _signalRouter),
        AbilityCastType.TargetGround     => new TargetGroundAbilityCaster(group, _confirmationWidgetPool, _cursorProvider, _simulation, _unitManager, _signalRouter),
        AbilityCastType.TargetUnitOrGround => BuildComposite(group),
        AbilityCastType.PlaceUnit        => new PlaceUnitAbilityCaster(group, _confirmationWidgetPool, _cursorProvider, _signalRouter, _simulation, _unitManager, _unitSelector, _gameObjectPool, _materialInstancePool),
        AbilityCastType.PingGround       => new PingGroundCaster(group, _cursorProvider, _simulation, _unitManager, _signalRouter, _mapSystem),
        AbilityCastType.SprayGround      => new SprayGroundCaster(group, _cursorProvider, _simulation, _unitManager, _signalRouter, _spraySystem, settings, _gameObjectPool),
        AbilityCastType.Passive          => null,
        AbilityCastType.PingInstant      => new PingInstantCaster(group, _cursorProvider, _unitManager, _simulation, _signalRouter, _mapSystem),
        _ => throw new NotImplementedException($"No Implementation for '{group.CastType}' Ability Caster"),
    };

private IAbilityCaster BuildComposite(AbilityGroup group)
{
    var composite = new CompositeAbilityCaster(2);
    composite.AddToStack(new TargetGroundAbilityCaster(group, _confirmationWidgetPool, _cursorProvider, _simulation, _unitManager, _signalRouter));
    composite.AddToStack(new TargetUnitAbilityCaster(group, _cursorProvider, _simulation, _unitManager, _signalRouter));
    return composite;
}
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| cache par groupe | prouvé | `0x18379DE40` |
| table de saut | prouvé | `0x18379E538` |
| `Passive` → `null` | prouvé | `0x18379E442` |
| message d'exception | prouvé | `0x18379E4DB` |

**État** : complet.

---

## 5. Voir aussi

- [`../services/04_ability_casters.md`](../services/04_ability_casters.md)
- [`03_composite_caster.md`](03_composite_caster.md)