# fonctions/01 — Cycle de vie d'une aptitude

**Rôle** : de l'asset `AbilityDefinition` à l'`AbilityConfig` runtime.

**État** : **complet**.

---

## 1. Chaîne

```text
AbilityDefinition (asset)
   ToProto()                         -> GamePb.AbilityConfig (oneof)
   AbilityConfig.CreateAbilityByType(oneofCase, simulation)   // 0x183E6B150
   abilityConfig.FromProto(proto, staticGameData)             // 0x183E6B810
   => AbilityConfig runtime (coûts, ciblage, charges)
```

## 2. `AbilityDefinition.ToProto` (base) — `0x1837AF4D0`

Remplit les champs **communs** : `resourceCost` (2), `prerequisite` (3),
`charges` (4), `delayable` (6), `key` (8), `optionalTargetAbilityConstraint` (5).

Surcharges (exemples) : `ApplyStatusEffectAbilityDefinition.ToProto`
`0x1837AF680`, `AttackAbilityDefinition.ToProto` `0x1837AFA20`,
`BuildUnitFromDeckAbilityDefinition.ToProto` `0x1837B2430`.

## 3. `AbilityConfig.CreateAbilityByType` — `0x183E6B150`

```text
switch (abilityCase)          // AbilityOneofCase
    MoveAbility               -> new MoveAbilityConfig(...)
    AttackAbility             -> new AttackAbilityConfig(...)
    ApplyStatusEffectsAbility -> new ApplyStatusEffectsAbilityConfig(...)
    BuildExpansionAbility     -> new BuildExpansionAbilityConfig(...)
    CreateUnitFromDeckAbility -> new CreateUnitFromDeckAbilityConfig(...)
    LoadtargetAbility         -> new LoadTargetAbilityConfig(...)
    EntertargetAbility        -> new EnterTargetAbilityConfig(...)
    PerformActionAbility      -> new PerformActionAbilityConfig(...)
    SelfDestructAbility       -> new SelfDestructAbilityConfig(...)
    SelfDestructDeniedAbility -> new SelfDestructDeniedAbilityConfig(...)
    UpgradeAbility            -> new UpgradeTechBuildingAbilityConfig(...)
    default                   -> new AbilityConfig(...)   // aptitudes sans config dédiée
```

## 4. `FromProto` — `0x183E6B810`

Remplit `_resourceCost`, `_prerequisite`, `_charges`,
`<TargetAbilityConstraint>` et les champs propres (statuts, EntityConfig,
TechBuilding...).

## 5. Réimplémentation

```csharp
public AbilityConfig BuildRuntime(AbilityDefinition def, Simulation sim,
                                  StaticGameData data)
{
    AbilityConfig proto = def.ToProto();
    AbilityConfig runtime = AbilityConfig.CreateAbilityByType(proto.AbilityCase, sim);
    runtime.FromProto(proto, data);
    return runtime;
}
```

## 6. Preuves

| Étape | VA |
|---|---|
| `ToProto` base | `0x1837AF4D0` |
| `CreateAbilityByType` | `0x183E6B150` |
| `FromProto` | `0x183E6B810` |

**État** : complet.

---

## 7. Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../10_assets_et_chargement.md`](../10_assets_et_chargement.md)