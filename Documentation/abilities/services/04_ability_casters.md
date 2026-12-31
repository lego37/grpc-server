# services/04 — Casters (`IAbilityCaster`)

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `IAbilityCaster` | interface | contrat de cast |
| `AbilityCaster` | `<AbilityGroup>`@0x10, `IsRepeatCast`@0x18, `QueueCast`@0x19, `MapPerspective`@0x1C, `ContextualCasting`@0x20, `_cursorProvider`@0x28, `ForcePreviewTargetGround`@0x30 | base abstraite |
| `CompositeAbilityCaster` | `_abilityCasterStack`@0x10, `_cachedCasterInputResults`@0x18, `_queueCast`@0x20, `_isRepeatCast`@0x21, `_mapPerspective`@0x24 | délègue à une pile |
| `ContextualAbilityCaster` | `_unitManager`@0x30 | cast contextuel (clic droit) |
| `InstantAbilityCaster` | `_unitManager`@0x38 | cast immédiat |
| `PingGroundCaster` | `_signalRouter`@0x58, `_mapSystem`@0x60, `_pingType`@0x68 | ping sol |
| `PingInstantCaster` | `_simulation`@0x40, `_signalRouter`@0x48, `_mapSystem`@0x50, `_pingType`@0x58 | ping instantané |
| `PlaceUnitAbilityCaster` | (voir `../11` §8) | placement |
| `PlayerGroundCaster` | `_simulation`@0x50 | cast sol joueur |
| `SprayGroundCaster` | `_signalRouter`@0x58, `_spraySystem`@0x60, `_settings`@0x68, preview@0x70.. | spray |
| `TargetAbilityCaster` | `<Camera>`@0x38, `_unitManager`@0x40, `_rayHitCache`@0x48 | base ciblage |
| `TargetGroundAbilityCaster` | `<ConfirmationWidgetPool>`@0x50, `_simulation`@0x58, `_signalRouter`@0x60 | cible sol |
| `TargetGroundOrUnitAbilityCaster` | — | **vide**, instancié mais logique déléguée au composite |
| `TargetUnitAbilityCaster` | `_targetEntity`@0x50, `_simulation`@0x58, `_signalRouter`@0x60 | cible unité |
| `Ability` | `_definition`@0x18 | enveloppe d'une définition (`GetName`) |
| `AbilityCasterFactory` | `_confirmationWidgetPool`@0x10, `_unitSelector`@0x18, `_simulation`@0x20, `_unitManager`@0x28, `_announcerManager`@0x30, `_audioManager`@0x38, `_cadenceManager`@0x40, `_signalRouter`@0x48, `_gameObjectPool`@0x50, `_clientGlobalConfig`@0x58, `_cursorProvider`@0x60, `_spraySystem`@0x68, `_materialInstancePool`@0x70, `_mapSystem`@0x78, `_instantiatedCasters`@0x80 | fabrique + cache |

---

## Comportement

### `AbilityCaster` (base)

- `Activate(bool queueCast, UnitSelectionSet, bool contextual, Perspective)` `0x18379ED70` ;
- `Deactivate()` `0x18379EE70` ;
- `ProcessMapInput`/`ProcessPointerInput` : **abstraits** ;
- `Update()` : no-op par défaut.

### `AbilityCasterFactory`

```text
GetAbilityCaster(group):                          // 0x18379DE40
    if _instantiatedCasters.TryGetValue(group, out c) : return c
    c = InstantiateCasterForAbility(group)         // 0x18379DF10
    _instantiatedCasters[group] = c
    return c
```

Mapping `CastType` → caster : [`../fonctions/02_caster_factory.md`](../fonctions/02_caster_factory.md).

### `CompositeAbilityCaster`

```text
AddToStack(c): _abilityCasterStack.Push(c)        // 0x18379FB10
ProcessPointerInput/ProcessMapInput:              // 0x18379F050 / 0x18379F7A0
    _cachedCasterInputResults.Clear()
    foreach c in _abilityCasterStack:             // LIFO
        r = c.ProcessPointerInput(...)
        if r.Command != null: return r            // premier qui produit une commande
        if r.IsHoveringOverUnit: ...
```

**Ordre** : LIFO (dernier empilé essayé d'abord). Pour `TargetUnitOrGround`,
l'unité est empilée après le sol → testée d'abord.

### `TargetUnitAbilityCaster`

- `ProcessPointerInput` `0x1837AB660` : hit-test unité puis
  `TargetPassesRuntimeConstraint` (`0x1837ACFC0`) ;
- `GetCasters(units, abilityId, excludeSelf)` `0x1837ACDE0` ;
- `TargetPassesRuntimeConstraint` : `constraint.TargetFilter.Passes(labels)`.

---

## Réimplémentation (contrat)

```csharp
public interface IAbilityCaster
{
    AbilityGroup AbilityGroup { get; }
    bool QueueCast { get; set; }
    bool IsRepeatCast { get; set; }
    Perspective MapPerspective { get; set; }
    bool ForcePreviewTargetGround { get; set; }
    bool CanTargetUnits { get; }
    AlertType MinimapAlertType { get; }
    void Activate(bool queueCast, UnitSelectionSet selection, bool contextual, Perspective perspective);
    void Deactivate();
    void Update();
    CasterInputResult ProcessMapInput(UnitSelectionSet selection, Vector3 mapPosition, bool previewOnly);
    CasterInputResult ProcessPointerInput(UnitSelectionSet selection, Vector2 position, bool previewOnly);
}
```

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| mapping CastType | prouvé | `0x18379DF10`, table `0x18379E538` |
| cache par groupe | prouvé | `0x18379DE40` |
| composite LIFO | prouvé | `0x18379FB10`, `0x18379F050` |
| contrainte runtime | prouvé | `0x1837ACFC0` |

**État** : complet.

---

## Voir aussi

- [`../fonctions/02_caster_factory.md`](../fonctions/02_caster_factory.md)
- [`../fonctions/03_composite_caster.md`](../fonctions/03_composite_caster.md)
- [`05_ciblage_et_contraintes.md`](05_ciblage_et_contraintes.md)