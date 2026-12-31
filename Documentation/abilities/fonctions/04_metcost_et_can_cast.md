# fonctions/04 — `MetCost` et `CanCast`

**Rôle** : prouver la validation des ressources, charges et technos.

**État** : **complet**.

---

## 1. `AbilityConfig.MetCost(resources, armyId, out result)` — `0x183E6BB90`

```asm
call [r8+0x188]/[r8+0x190]     ; GetResourceCost(armyId)  -> rdi
mov  esi,1
cmp  dword [rdi+0x14],0        ; cost.PrimaryResource
jg   compare_primary
mov  ecx,esi ; ...             ; (0 => true)
compare_primary:
call 0x180AF5C60               ; resources.GetUint(0)
cmp  eax,[rdi+0x14]
setge cl
mov  [r14],cl                  ; result.HasEnoughPrimaryResource
...
call 0x180AF5C60               ; resources.GetUint(4)
cmp  eax,[rdi+0x18]
setge sil
mov  [r14+1],sil               ; result.HasEnoughSecondaryResource
...
call 0x180AF5C60               ; resources.GetUint(0xC)
... call 0x180AF5C60           ; resources.GetUint(8)
sub  edi,eax                   ; available supply
call [r8+0x1B8]/[r8+0x1C0]     ; GetSupplyCost(armyId)
comiss xmm6,xmm0
setae al
mov  [r14+2],al                ; result.HasEnoughSupply
cmp  byte [r14],0 ; je false
cmp  byte [r14+1],0 ; jne keep
false: xor al,al
```

**Retour** = `HasEnoughPrimaryResource && HasEnoughSecondaryResource` ; la
supply est **calculée mais exclue** du booléen.

## 2. `AbilityConfig.CanCast(buffers, entityId, armyId)` — `0x183E6BEE0`

1. `GetCharges(armyId)` (`[r8+0x198]/[r8+0x1A0]`) ;
2. si charges (`+0x1C != 0`) et états vides → renvoie `true` ;
3. sinon, résout les labels de l'entité (`IReadOnlyNativeSparseDataSet<CachedLabelSet<UnitLabelType>>`,
   `0x1804CD9F0`) ;
4. `TryGetArmyTechInfo(buffers, armyId, out TechInfo)` (`0x183C6F480`) ;
5. compare le tier de tech (`[rbx+0x1C]`) selon la présence (`+0x18` == 1 ou 2).

## 3. `SimAbilityChargeExtensions.CanCast` — `0x183E5AE80`

```asm
cmp  qword [rdi+8],0 ; je NRE      ; buffer non nul
call 0x180AF5EB0    ; GetFloat(+4) = CurrentCharges
comiss xmm0,[0x1864E44C8]          ; >= 1.0f ?
jae  return_true
call 0x180AF5C60    ; GetUint(+8) = MaxCharges
test eax,eax ; jg return_false
... call 0x183E5ADB0               ; GetCooldownRemainingPercentage
... movss xmm1,[Mathf+0xb8]        ; Mathf.Epsilon
comiss xmm1,xmm0 ; seta al         ; epsilon > pct
```

## 4. `GetCooldownRemainingPercentage` — `0x183E5ADB0`

```asm
call GetUint(+8)   ; MaxCharges
test eax,eax ; jle return_0
call GetFloat(+0x10) ; Cooldown
comiss xmm0,xmm7   ; <= 0 ?
jbe return_0
call GetFloat(+4)  ; CurrentCharges -> xmm6
call GetUint(+8)   ; MaxCharges
comiss (float)max, xmm6 ; max <= current ?
jbe return_0
call GetFloat(+4)  ; CurrentCharges
call 0x1806A4E14   ; Mathf.Repeat(current, 1.0f)
movss xmm6,[0x1864E44C8] ; 1.0f
subss xmm6,xmm0    ; 1 - repeat
```

## 5. Réimplémentation

```csharp
public bool MetCost(ArmyResources resources, uint armyId, out AbilityCostResult r)
{
    ResourceCost c = GetResourceCost(armyId);
    bool primary = resources.GetUint(0) >= c.PrimaryResource;
    bool secondary = resources.GetUint(4) >= c.SecondaryResource;
    bool supply = (resources.GetUint(0xC) - resources.GetUint(8)) >= GetSupplyCost(armyId);
    r = new AbilityCostResult(primary, secondary, supply);
    return primary && secondary;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| retour `primary && secondary` | prouvé | `0x183E6BB90` |
| seuil `CurrentCharges >= 1.0f` | prouvé | `0x183E5AE80` (`0x1864E44C8`) |
| tech via `TryGetArmyTechInfo` | prouvé | `0x183C6F480` |

**État** : complet.

---

## 7. Voir aussi

- [`../12_couts_charges_et_cooldowns.md`](../12_couts_charges_et_cooldowns.md)
- [`../annexes/flatbuffers.md`](../annexes/flatbuffers.md)