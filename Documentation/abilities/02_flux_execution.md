# 02 — Flux d'exécution

**Rôle** : chaîne complète **asset → config → entrée → caster → commande →
simulation**, avec les VA qui la prouvent.

---

## 1. Vue d'ensemble

```text
[Build time / authoring]
  AbilityDefinition (ScriptableObject, + AbilityGroup)
      │  AbilityTable / AbilityPresentationTable / AbilityRepeatTimeTable
      │  StatusEffectTable / TargetPriorityFilterTable
      ▼
[Chargement]
  StaticGameData (tables indexées par IntKey)
      │  AbilityDefinition.ToProto() -> GamePb.AbilityConfig (oneof)
      ▼
[Runtime]
  AbilityConfig.FromProto(proto, staticGameData)   // coûts, ciblage, charges
      │
[Entrée]
  AbilityButtonAction (UI)  ── OnActivateAbilityInputAction ──►  UnitSelector
      │  UnitSelector.ActivateAbility(AbilityButton, ButtonActivationInfo)  0x183BF6960
      │      IAbilityGrid.GetAbilityGroup(button)                           0x183B41510
      ▼
  AbilityCasterFactory.GetAbilityCaster(AbilityGroup)                      0x18379DE40
      │  cache Dictionary<AbilityGroup, IAbilityCaster> (+0x80)
      │  InstantiateCasterForAbility(group)                                0x18379DF10
      │      switch (group.CastType) -> caster concret
      ▼
  IAbilityCaster.Activate(...) / ProcessMapInput(...) / ProcessPointerInput(...)
      │  -> CasterInputResult { ICommand, ContinueCasting, AbilityGroup, IsHoveringOverUnit }
      ▼
[Commande]
  ExecuteTargetUnitCommand.ToProto() / ExecuteTargetGroundCommand.ToProto() -> InputAction
      ▼
[Simulation]
  Simulation envoie l'InputAction au natif ; les buffers de frame reviennent
  (charges : EntityAbilityChargesBuffer ; statuts : EntityStatusEffectsBuffer)
```

---

## 2. Conversion définition → proto → config

1. `AbilityDefinition.ToProto()` (`0x1837AF4D0`) produit un
   `GamePb.AbilityConfig`. Les sous-classes spécialisent (`ToProto` de
   `ApplyStatusEffectAbilityDefinition` `0x1837AF680`, `AttackAbilityDefinition`
   `0x1837AFA20`, ...). Le message `AbilityConfig` est un **oneof** : le champ
   choisi (`AbilityOneofCase`) désigne le type d'aptitude
   ([`annexes/protos.md`](annexes/protos.md) §`AbilityConfig`).
2. `AbilityConfig.CreateAbilityByType(AbilityOneofCase, Simulation)`
   (`0x183E6B150`) instancie l'`AbilityConfig` runtime correspondant.
3. `AbilityConfig.FromProto(proto, staticGameData)` (`0x183E6B810`) remplit
   les champs runtime (coûts, prérequis, charges, contrainte de ciblage).

Les champs **communs** à toutes les aptitudes sont dans `AbilityDefinition`
(`_resourceCost` `+0x20`, `_prerequisite` `+0x28`, `_charges` `+0x30`,
`_group` `+0x38`, `_secondaryGroup` `+0x40`, `_delayable` `+0x1D`).

---

## 3. Entrée joueur → choix du groupe

`UnitSelector.ActivateAbility(AbilityButton, ButtonActivationInfo)` —
`0x183BF6960` :

1. Récupère le `CommandPanel` (`+0xC8`) et vérifie `IAbilityGrid`.
2. `IAbilityGrid.GetAbilityGroup(button)` (`0x183B41510`) → `AbilityGroup`.
3. Contrôle `group._uiVisibilityState` (`+0x58`) :
   - `0 EmptyIfUnassigned`, `1 EmptyWhileInactive`, `2 Hidden`, `3 Visible` ;
   - combine avec `ButtonActivationInfo` (`[r14+0x10]`).
4. Si le groupe est actif, construit le contexte de sélection
   (`SelectedUnitTypeAndAbilities`) et poursuit vers le caster.

`AbilityButtonAction` (UI) est le déclencheur :
`PerformButtonDown`/`PerformButtonUp` → `IAbilityInputHandler`
(`OnActivateAbilityInputAction` `0x183BF7100`, `OnAbilityRepeatCastChange`
`0x183BF7110`).

**Index de bouton** : `UnitAbilityPanel` mappe 6 slots
(`NumSlots = 6`) + `attack`/`holdPosition` sur `AbilityButton`
(`_triggerAbility1Button`...`_triggerAbility4Button`, `0x1834`).

---

## 4. Choix du caster (point unique)

`AbilityCasterFactory.GetAbilityCaster(group)` — `0x18379DE40` :

```text
if _instantiatedCasters.TryGetValue(group, out caster): return caster
caster = InstantiateCasterForAbility(group)
_instantiatedCasters[group] = caster
return caster
```

`InstantiateCasterForAbility(group)` — `0x18379DF10` :

```text
switch ((int)group.CastType - 2)         // 2..10
  case 0 (Instant):          new InstantAbilityCaster(group, cursor, unitManager)                          // 0x1837A1CC0
  case 1 (TargetUnit):       new TargetUnitAbilityCaster(group, cursor, sim, unitManager, signalRouter)    // 0x1837AB570
  case 2 (TargetGround):     new TargetGroundAbilityCaster(group, confirmationPool, cursor, sim, um, sr)   // 0x1837AA430
  case 3 (TargetUnitOrGround): CompositeAbilityCaster(2) + AddToStack(TargetGround...) + AddToStack(TargetUnit...)
  case 4 (PlaceUnit):        new PlaceUnitAbilityCaster(...)                                                // 0x1837A2F00
  case 5 (PingGround):       new PingGroundCaster(...)                                                      // 0x1837A2470
  case 6 (SprayGround):      new SprayGroundCaster(...)                                                     // 0x1837A8B00
  case 7 (Passive):          return null
  case 8 (PingInstant):      new PingInstantCaster(...)                                                     // 0x1837A2980
  default: throw new NotImplementedException("No Implementation for '{0}' Ability Caster")
```

Preuve : désassemblage `0x18379DF10` + table de saut `0x18379E538` (9 entrées,
CastType 2..10). Le message d'exception est présent tel quel dans le binaire.

**Conséquence** : ajouter un `AbilityCastType` sans câbler la factory produit
une `NotImplementedException` explicite — pas un cast silencieux.

---

## 5. Exécution du caster

`AbilityCaster` (base, `0x18379ED70` `Activate`, `0x18379EE70` `Deactivate`) :

- `AbilityGroup` (`+0x10`), `IsRepeatCast` (`+0x18`), `QueueCast` (`+0x19`),
  `MapPerspective` (`+0x1C`), `ContextualCasting` (`+0x20`),
  `_cursorProvider` (`+0x28`), `ForcePreviewTargetGround` (`+0x30`).
- `Activate(queueCast, selection, contextual, perspective)` stocke l'état ;
  `Deactivate()` le libère.
- `ProcessMapInput` / `ProcessPointerInput` sont **abstraits** : chaque caster
  concret les implémente et retourne un `CasterInputResult`.

`CasterInputResult` (struct) : `ICommand Command` (`+0x0`),
`bool ContinueCasting` (`+0x8`), `AbilityGroup AbilityGroup` (`+0x10`),
`bool IsHoveringOverUnit` (`+0x18`).

### 5.1 Casters concrets

| Caster | Entrée | Comportement principal |
|---|---|---|
| `InstantAbilityCaster` | `ProcessMapInput`/`ProcessPointerInput` | cast immédiat, construit la commande |
| `TargetUnitAbilityCaster` | `ProcessPointerInput` (`0x1837AB660`) | hit-test unité, `TargetPassesRuntimeConstraint` (`0x1837ACFC0`), commande `ExecuteTargetUnitCommand` |
| `TargetGroundAbilityCaster` | `ProcessMapInput` (`0x1837AA690`) | hit-test sol, confirmation widget, `ExecuteTargetGroundCommand` |
| `TargetGroundOrUnitAbilityCaster` | via composite | délègue aux deux |
| `PlaceUnitAbilityCaster` | `ProcessMapInput` (`0x1837A6580`) | placement, `BestPositionResult`, couleurs de validité |
| `PingGroundCaster` / `PingInstantCaster` | `ProcessMapInput` | poste `PlayerPingSignal` |
| `SprayGroundCaster` | `ProcessMapInput` | preview décalque + `SpraySignal` |
| `CompositeAbilityCaster` | `ProcessPointerInput` (`0x18379F050`) | itère une `Stack<IAbilityCaster>` (LIFO) |

### 5.2 `CompositeAbilityCaster`

- champ `_abilityCasterStack` (`Stack<IAbilityCaster>`, `+0x10`),
  `_cachedCasterInputResults` (`List<CasterInputResult>`, `+0x18`).
- `AddToStack(caster)` (`0x18379FB10`) : `_abilityCasterStack.Push(caster)`.
- `ProcessPointerInput`/`ProcessMapInput` parcourent la pile : le **dernier
  empilé est essayé en premier** (LIFO).
- Pour `TargetUnitOrGround`, l'unité est empilée **après** le sol → l'unité est
  testée d'abord. Preuve : ordre des `AddToStack` dans
  `0x18379DF10` (ground `0x18379E1C7`, unit `0x18379E263`).

---

## 6. Commande → simulation

`ExecuteTargetUnitCommand` : `CastersByType` (`IEnumerable<ExecuteCommandEntityTypeData>`)
`+0x10`, `TargetId` `+0x18`, `Queued` `+0x1C`, `IsFocusFire` `+0x1D`,
`IsStickyPriorityTarget` `+0x1E`. `ToProto()` produit un `GamePb.InputAction`
(oneof `ExecuteCommand`, champ 1) avec `TargetUnitCommandData`
(`targetEntityId` 1, `isFocusFire` 2, `isStickyPriorityTarget` 3).

`ExecuteTargetGroundCommand` : `CastersByType` `+0x10`, `Position` `+0x18`,
`Queued` `+0x24`, `_mapPerspective` `+0x28`. `ToProto()` →
`TargetGroundCommandData` (`position` 1).

Le natif exécute la commande ; les résultats reviennent dans les buffers de
frame ([`annexes/flatbuffers.md`](annexes/flatbuffers.md)).

---

## 7. Coûts, charges et cooldowns (résumé)

- `AbilityConfig.MetCost(resources, armyId, out AbilityCostResult)` — `0x183E6BB90`.
- `AbilityConfig.CanCast(frameBuffers, entityId)` / `CanCast(..., armyId)` —
  `0x183E6BCC0` / `0x183E6BEE0`.
- `SimAbilityChargeExtensions.CanCast(charge)` — `0x183E5AE80`.
- Détails : [`12_couts_charges_et_cooldowns.md`](12_couts_charges_et_cooldowns.md).

---

## 8. Statuts

`ApplyStatusEffectAbilityDefinition` (`_statusEffects` `+0x48`,
`_eventData` `+0x50`) porte les `IntKey<StatusEffect>` appliqués ;
`StatusEffect.ToProto()` (`0x183DC18D0`) produit `GamePb.StatusEffectConfig`
(`key` 1, `lifetime` 2, `interruptOnAttack` 3, `modifierKeys` 4).
Détails : [`13_statuts_et_modifiers.md`](13_statuts_et_modifiers.md).

---

## 9. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`fonctions/02_caster_factory.md`](fonctions/02_caster_factory.md)
- [`services/04_ability_casters.md`](services/04_ability_casters.md)