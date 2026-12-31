# services/05 — Économie, expansion et capacité (5 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

---

## 1. `CapacityInitializedSignal`

- **Champs** : `CapacityComponent CapacityComponent` @0x0.
- **Post** : `CapacityComponent.IInitializeHandler.Initialize()` (`0x183BACF70`).
- **Add** : `CapacitySystem.CapacitySystem(IGameDependenciesProvider)` (`0x183C13910`).
- **Note** : émis à l'initialisation d'un composant de capacité d'armée ;
  `CapacitySystem` construit l'état de capacité à partir de là.

## 2. `CapacityReleaseSignal`

- **Champs** : `CapacityComponent CapacityComponent` @0x0.
- **Post** : `CapacityComponent.IReleaseHandler.Release()` (`0x183BAD020`).
- **Add** : `CapacitySystem.CapacitySystem(IGameDependenciesProvider)` (`0x183C13910`).
- **Note** : symétrique du précédent ; permet de libérer l'entrée de capacité
  avant destruction.

## 3. `ExpansionBuiltSignal`

- **Champs** : `EntityId` uint @0x0.
- **Post** : `ExpansionCreatedSystem.OnUnitsInitialized(object, UnitEventArgs)` (`0x183C23A30`).
- **Add** : `AlertEventCreator.Simulation_GameCreated(object, GameCreatedEventArgs)` (`0x183B222F0`),
  `CommandPanel.ICreateHandler.Create()` (`0x183B3B930`),
  `MapSystem.MapSystem(IGameDependenciesProvider)` (`0x183C36540`).
- **Rmv** : `AlertEventCreator.Simulation_SimulationShutdown(object, SimulationShutdownEventArgs)` (`0x183B22840`).
- **Note** : publié avec l'`entityId` de l'expansion ; trois abonnés
  indépendants (alerte, HUD, carte).

## 4. `InsufficientResourcesSignal`

- **Champs** : `AbilityId` uint @0x0 ; `InsufficientHealth` bool @0x4 ;
  `InsufficientPrimaryResource` bool @0x5 ;
  `InsufficientSecondaryResource` bool @0x6 ; `InsufficientSupply` bool @0x7.
- **Post** :
  `PlaceUnitAbilityCaster.ProcessMapInput(UnitSelectionSet, Vector3, bool)` (`0x1837A6580`),
  `Simulation.CheckForInsufficiencies()` (`0x183E67190`),
  `AbilityButtonAction.PassesClientPredictedResourceCheck(AbilityConfig, bool)` (`0x183EB2C20`).
- **Add** :
  `AlertEventCreator.Simulation_GameCreated(...)` (`0x183B222F0`),
  `CommandPanel.ICreateHandler.Create()` (`0x183B3B930`),
  `UIPlayerFunds.IInitializeHandler.Initialize()` (`0x183EAE3B0`).
- **Rmv** : `AlertEventCreator.Simulation_SimulationShutdown(...)` (`0x183B22840`),
  `UIPlayerFunds.IReleaseHandler.Release()` (`0x183EAE460`).
- **Note** : les 4 booléens indiquent **pourquoi** l'action échoue ; `abilityId`
  permet au HUD de clignoter le bon bouton.

## 5. `InvalidUnitPlacementSignal`

- **Champs** : `AbilityId` uint @0x0 ; `Position` `Vector3` @0x4.
- **Post** : `PlaceUnitAbilityCaster.ProcessMapInput(UnitSelectionSet, Vector3, bool)` (`0x1837A6580`).
- **Add** : `AlertEventCreator.Simulation_GameCreated(...)` (`0x183B222F0`).
- **Rmv** : `AlertEventCreator.Simulation_SimulationShutdown(...)` (`0x183B22840`).
- **Note** : placement refusé à la position demandée ; sert au feedback d'alerte.

---

## Réimplémentation (code propre)

```csharp
public readonly struct CapacityInitializedSignal { public readonly CapacityComponent CapacityComponent; }
public readonly struct CapacityReleaseSignal     { public readonly CapacityComponent CapacityComponent; }
public readonly struct ExpansionBuiltSignal       { public readonly uint EntityId; }

[IsReadOnly]
public readonly struct InsufficientResourcesSignal
{
    public readonly uint AbilityId;
    public readonly bool InsufficientHealth;
    public readonly bool InsufficientPrimaryResource;
    public readonly bool InsufficientSecondaryResource;
    public readonly bool InsufficientSupply;
}

public readonly struct InvalidUnitPlacementSignal
{
    public readonly uint AbilityId;
    public readonly Vector3 Position;
}
```

Producteur typique (vérification de coût côté client) :

```csharp
if (!PassesClientPredictedResourceCheck(config, out var reason))
    _router.PostSignal(new InsufficientResourcesSignal(
        abilityId, reason.Health, reason.Primary, reason.Secondary, reason.Supply));
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `CapacityComponent` poste à `Initialize`/`Release` | prouvé | `0x183BACF70`, `0x183BAD020` |
| `InsufficientResources` a 3 producteurs | prouvé | `_signals_map.tsv` |
| champs et tailles | prouvé | `DiffableCs` |

État : **complet**.

---

## Voir aussi

- [`../systems/services/04_fundsystem.md`](../../systems/services/04_fundsystem.md)
- [`../systems/services/05_capacitysystem.md`](../../systems/services/19_capacitysystem.md)
  (si présent) / [`../systems/02_economie.md`](../../systems/03_dependances_et_services.md)
- [`03_dependances.md`](../03_dependances.md)