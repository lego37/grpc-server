# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre le système de capacités.

---

## 1. Ajouter une aptitude (asset existant)

1. Créer un `AbilityDefinition` (sous-classe) via
   `CreateAssetMenu` (`AbilityGroup` : `Scriptable Objects/Abilities/...`) ;
2. renseigner `_resourceCost`, `_prerequisite`, `_charges`, `_group` ;
3. ajouter l'asset à la table (`AbilityTable`) et à
   `AbilityPresentationTable` si visuel ;
4. côté code, si le type de cast est nouveau : ajouter une valeur à
   `AbilityCastType` **et** un `case` dans
   `AbilityCasterFactory.InstantiateCasterForAbility` (`0x18379DF10`) ;
5. vérifier avec [`08_verifications.md`](08_verifications.md).

## 2. Ajouter un **nouveau type de cast**

Le point unique est `AbilityCasterFactory.InstantiateCasterForAbility`
(`0x18379DF10`) : `switch ((int)CastType - 2)` sur 9 entrées. Sans nouveau
`case`, le binaire lève
`NotImplementedException("No Implementation for '{0}' Ability Caster")`.

Recette : [`06_recettes.md`](06_recettes.md) §2.

## 3. Ajouter un caster concret

Implémenter `IAbilityCaster` :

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

Hériter de `AbilityCaster` (base `0x18379ED70`) donne l'état commun et
`ContextualCasting`.

## 4. Modifier les coûts

| Objectif | Point |
|---|---|
| changer une valeur d'asset | `ResourceCost` (`_healthPercent` `+0x10`, `_primaryResource` `+0x14`, `_secondaryResource` `+0x18`) |
| changer la règle de validation | `AbilityConfig.MetCost` (`0x183E6BB90`) / `CanCast` (`0x183E6BEE0`) |
| changer l'affichage HUD | `AbilityButtonAction` + `UIPlayerFunds` |
| changer la conversion proto | `ResourceCost.ToProto` / `FromProto` |

## 5. Modifier le ciblage

| Objectif | Point |
|---|---|
| filtrer les cibles | `TargetAbilityConstraintConfig` (`RequiredFilter` `+0x10`, `TargetFilter` `+0x18`, `Range` `+0x20`, `ActivatedArmyFilterType` `+0x24`) |
| priorité de ciblage | `TargetPriorityFilterConfig` (`TargetFilters`) / `TargetPriorityFilterType` |
| validation runtime | `TargetUnitAbilityCaster.TargetPassesRuntimeConstraint` (`0x1837ACFC0`) |
| placement d'unité | `PlaceUnitAbilityCaster.ProcessMapInput` (`0x1837A6580`) + `UnitPlacementRules` |

## 6. Modifier les statuts

| Objectif | Point |
|---|---|
| créer un statut | `StatusEffectDefinition` (`_lifetime` `+0x18`, `_interruptOnAttack` `+0x1C`, `_modifiers` `+0x20`) |
| l'appliquer | `ApplyStatusEffectAbilityDefinition._statusEffects` (`+0x48`) |
| le sérialiser | `StatusEffect.ToProto` (`0x183DC18D0`) → `StatusEffectConfig` |
| le lire en jeu | `EntityStatusEffectsBuffer` (flatbuffer) |

## 7. Points d'entrée UI

| Élément | Classe | Rôle |
|---|---|---|
| bouton d'aptitude | `AbilityButtonAction` | press/repeat, cooldown, ressources, tooltip |
| panneau | `UnitAbilityPanel` (6 slots) | mapping `Slot` → `AbilityGroup` |
| infobulle | `AbilityTooltip` | `ShowAbilityTooltipSignal` / `-Simple` |
| couleurs d'état | `AbilityButtonStateOverrides`, `ConfirmationColor` | feedback |

## 8. Extension des données

| Objectif | Point |
|---|---|
| nouvelle aptitude spécialisée | nouvelle sous-classe de `AbilityDefinition` + `case` dans `AbilityConfig.CreateAbilityByType` (`0x183E6B150`) + champ oneof dans `GamePb.AbilityConfig` |
| nouvelle contrainte | `TargetAbilityConstraintDefinition` + `TargetAbilityConstraint` proto |
| nouveau filtre | `LabelFilter` / `GenericLabelFilter<EntityLabel>` |

## 9. Ne pas faire

- poster une commande sans passer par `ICommand.ToProto()` (le natif attend le
  format sérialisé) ;
- ajouter un `AbilityCastType` sans câbler la factory (exception) ;
- supposer que `MetCost` inclut la supply (voir `12` §2) ;
- modifier `AbilityGroup.CastType` à chaud : le caster est **mis en cache** par
  groupe (`_instantiatedCasters` `+0x80`) ;
- ignorer `AbilityGroup.IsRepeatable` / `AbilityRepeatTimeElement` pour le
  cast maintenu.

---

## 10. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`fonctions/02_caster_factory.md`](fonctions/02_caster_factory.md)
- [`../systems/04_points_entree_et_extensions.md`](../systems/04_points_entree_et_extensions.md)