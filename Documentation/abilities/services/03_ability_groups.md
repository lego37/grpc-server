# services/03 — Groupes (`AbilityGroup`)

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `AbilityGroup` | `Name`@0x18, `_localizedName`@0x20, `_localizedDesc`@0x28, `_abilityVisualAsset`@0x30, `ButtonVisual`@0x34, `AbilityGroupType`@0x38, `IsRepeatable`@0x3C, `SmartCasting`@0x3D, `CursorOverride`@0x40, `ContextHoverCursor`@0x44, `ContextHoverInvalidTargetCursor`@0x48, `MinimapAlertType`@0x4C, `ConfirmationColor`@0x50, `_castType`@0x54, `_uiVisibilityState`@0x58, `NotEnoughResourcePing`@0x5C, `ShowTooltipDetails`@0x60, `InGameTooltipTag`@0x68 | groupe de base |
| `ActiveAbilityGroup` | `_abilityGroup`@0x18 | référence de deck |
| `BuildUnitFromDeckAbilityGroup` | `_entityConfig`@0x70, `_buildUnitFromDeckAbilityDefinition`@0x78 | groupe d'unité de deck |
| `SetupAbilityGroup` | `UnsetupAbilityGroup`@0x70 | groupe de setup |
| `UpgradeTechAbilityGroup` | `TechTiers` (`AbilityGroup[]`)@0x70 | paliers de tech |

---

## `AbilityGroup` — propriétés et méthodes

| Membre | VA |
|---|---|
| ctor | `0x1837B4F60` |
| `get_CastType` / `set_CastType` | `0x18086F7D0` / `0x18086F7E0` |
| `get_UIVisibilityState` | `0x1806FE810` |
| `IsActiveAbilityGroup()` | `0x1837B4D80` |
| `OnlyActivateByHotKey()` | `0x1837B4C00` |
| `ShouldDrawUI(bool)` | `0x1837B4C20` |
| `ResolveButtonStyleOverride()` | `0x1837B4C40` |
| `GetAbilityVisual()` | `0x180701E20` |
| `GetAllAbilityGroups()` | `0x1837B4EB0` |
| `GetActiveAbilityGroup(TEnumerable, Simulation)` | virtuel |

**Comportement** :

- `CastType` (`+0x54`) est le **seul** déterminant du caster employé
  ([`04_ability_casters.md`](04_ability_casters.md)) ;
- `IsRepeatable` (`+0x3C`) autorise le maintien ; la cadence vient de
  `AbilityRepeatTimeElement` ;
- `UIVisibilityState` (`+0x58`) contrôle l'affichage (`OnlyActivateByHotKey`,
  `ShouldDrawUI`) ;
- `SmartCasting` (`+0x3D`) : un seul caster, le plus proche de la cible,
  disposant des ressources ;
- curseurs contextuels (`CursorOverride`, `ContextHoverCursor`,
  `ContextHoverInvalidTargetCursor`) ;
- `GetAllAbilityGroups()` : énumère le groupe (et les sous-groupes pour
  `SetupAbilityGroup`, `UpgradeTechAbilityGroup`).

---

## Réimplémentation

```csharp
public class AbilityGroup : ScriptableObject
{
    public string Name;
    public IntKey<ButtonElement> ButtonVisual;
    public AbilityGroupType AbilityGroupType;
    public bool IsRepeatable;
    public bool SmartCasting;
    public AbilityCastType CastType { get; set; }   // +0x54
    public AbilityGroupUIVisibilityState UIVisibilityState { get; }
    public bool OnlyActivateByHotKey();
    public bool ShouldDrawUI(bool interactable);
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_abilities_api.txt` |
| `CastType` détermine le caster | prouvé | `0x18379DF10` |

**État** : complet.

---

## Voir aussi

- [`04_ability_casters.md`](04_ability_casters.md)
- [`../fonctions/02_caster_factory.md`](../fonctions/02_caster_factory.md)
- [`../11_ciblage_et_filtres.md`](../11_ciblage_et_filtres.md)