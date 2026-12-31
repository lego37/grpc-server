# fonctions/06 — Conversion proto ↔ runtime (ciblage, statuts, priorités)

**Rôle** : prouver les conversions entre les messages `GamePb` et les configs
runtime.

**État** : **complet**.

---

## 1. `TargetAbilityConstraintConfig.FromProto` — `0x1837B5C70`

```asm
mov  rdx,[rbx+0x18]        ; proto.requiredFilter
call 0x1817D11F0           ; LabelFilter.LoadFrom
mov  rdx,[rbx+0x20]        ; proto.targetFilter
call 0x1817D11F0
cvtsi2ss xmm0,qword [rbx+0x28]   ; proto.range (long)
mulss xmm0,[0x1864E3F74]         ; * 2^-32
movss [rdi+0x20],xmm0            ; config.Range
mov  eax,[rbx+0x30]
mov  [rdi+0x24],eax              ; config.ActivatedArmyFilterType
```

## 2. `TargetPriorityFilterConfig.FromProto` — `0x183E72B10`

- alloue `TargetPriorityFilter[]` (`TypeInfo 0x186AE41F8`) ;
- pour chaque entrée : `TargetPriorityFilter.FromProto` (`0x183E72A00`) ;
- lève `ArgumentOutOfRangeException` en cas d'incohérence.

`TargetPriorityFilter.FromProto` remplit `Filter` (1) et `LowThreat` (2).

## 3. `StatusEffect.ToProto` — `0x183DC18D0`

Construit `GamePb.StatusEffectConfig` :

| # | Champ | Source |
|---:|---|---|
| 1 | `Key` | clé `IntKey<StatusEffect>` |
| 2 | `Lifetime` | `StatusEffectDefinition._lifetime` (`+0x18`) |
| 3 | `InterruptOnAttack` | `_interruptOnAttack` (`+0x1C`) |
| 4 | `ModifierKeys` | `_modifiers` (`+0x20`) |

## 4. `ApplyStatusEffectAbilityDefinition.ToProto` — `0x1837AF680`

Construit `GamePb.ApplyStatusEffectsAbility` (`statusEffectKeys` 1) à partir de
`_statusEffects` (`+0x48`) ; côté runtime,
`ApplyStatusEffectsAbilityConfig.FromProto` (`0x1837AF880`) remplit
`StatusEffects` (`+0x40`).

## 5. Réimplémentation

```csharp
public void FromProto(GamePb.TargetAbilityConstraint proto)
{
    RequiredFilter = LabelFilter.FromProto(proto.RequiredFilter);
    TargetFilter   = LabelFilter.FromProto(proto.TargetFilter);
    Range          = proto.Range * (float)Math.Pow(2, -32);
    ActivatedArmyFilterType = (ArmyFilterType)proto.ActivatedArmyFilter;
}

public GamePb.StatusEffectConfig ToProto()
{
    var p = new GamePb.StatusEffectConfig
    {
        Key = Key,
        Lifetime = (long)(Definition.Lifetime * 1000f),
        InterruptOnAttack = Definition.InterruptOnAttack,
    };
    p.ModifierKeys.AddRange(Definition.Modifiers.Select(m => (uint)m.Key));
    return p;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Range × 2^-32` | prouvé | `0x1837B5C70` + constante `0x1864E3F74` |
| priorité | prouvé | `0x183E72B10` |
| statut → proto | prouvé | `0x183DC18D0` |
| statuts → proto | prouvé | `0x1837AF680` |

**État** : complet.

---

## 7. Voir aussi

- [`../annexes/protos.md`](../annexes/protos.md)
- [`../11_ciblage_et_filtres.md`](../11_ciblage_et_filtres.md)
- [`../13_statuts_et_modifiers.md`](../13_statuts_et_modifiers.md)