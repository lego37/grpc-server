# services/04 — Unités économie, spawn, déplacement et caméra

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.
Toutes héritent de `Unit` sauf mention `WaitUnit`.

| Unité | Base | Ports principaux | Effet |
|---|---|---|---|
| `ArmyBuildExpansion` | `Unit` | `ArmyId`@0x90, `Enter`@0x98, `Exit`@0xA0 | construit une expansion |
| `ArmyTechUp` | `Unit` | `ArmyId`@0x90, `TechUpAbility`@0x98, `Enter`@0xA0, `Exit`@0xA8 | tech up |
| `SetArmyResources` | `Unit` | `Primary`, `Secondary`, `ArmyId` | `ObjectiveOwner.SetResources` |
| `SetRallyPoint` | `Unit` | `ArmyId`, `MapMarker` | `ObjectiveOwner.SetRallyPoint` |
| `SpawnUnitTypeOnMarker` | `Unit` | `MapMarker`, `UnitDefinition`, `Count`, `SpawnAsArmyId` | spawn d'unités |
| `ExtractProductionUnit` | `WaitUnit` | `UnitToProduce` ; `UnitDefinition`, `UnitCount` | extrait une unité produite |
| `SpawnUIGameObject` | `Unit` | `ShowUIObject`, `Parent` | instancie un objet UI |
| `AttackMoveArmyToMarker` | `Unit` | `MapMarker`, `ArmyId`, `PerspectiveArmyId`, `Enter`, `Exit` | attaque-déplacement |
| `AttackMoveLastProducedUnitsToMarker` | `Unit` | `TargetMapMarker`, `ArmyId`, `PerspectiveArmyId` | idem sur les dernières unités |
| `CameraToMapMarker` | `Unit` | `MapMarker` | `ObjectiveOwner.PanCamera` |
| `FocusLastUnit` | `Unit` | `UnitType`, `SmoothPan` | focus caméra |
| `FocusOnLocation` | `Unit` | `MapMarker`, `SmoothPan` | focus caméra |
| `DestroyGameObject` | `Unit` | `Instance` | détruit un objet |
| `UnloadUIObject` | `Unit` | `UIObject` | décharge un objet UI |

---

## Comportement

- **Économie** : `SetArmyResources` écrit les ressources via
  `ObjectiveOwner.SetResources` ; `ArmyBuildExpansion` / `ArmyTechUp` appellent
  les méthodes correspondantes de l'owner (qui délèguent à la simulation).
- **Spawn** : `SpawnUnitTypeOnMarker` appelle `ObjectiveOwner.SpawnUnit`
  (`0x183D78E90`) ; `ExtractProductionUnit` attend la production et expose
  `UnitDefinition`/`UnitCount`.
- **Déplacement** : `AttackMoveArmyToMarker` /
  `AttackMoveLastProducedUnitsToMarker` appellent `ObjectiveOwner.AttackMove`
  (`0x183D79200`) / `AttackMoveUnitsToTarget` (`0x183D797F0`).
- **Caméra** : `CameraToMapMarker` → `PanCamera` ; `FocusLastUnit` /
  `FocusOnLocation` implémentent `IExectuableMeta.Execute`.
- **Nettoyage** : `DestroyGameObject` / `UnloadUIObject` libèrent les objets
  instanciés par les unités (sinon fuite).

## Réimplémentation

```csharp
[UnitCategory("RGame")]
public class SetArmyResources : Unit
{
    public ValueInput Primary, Secondary, ArmyId;
    public ControlInput Enter;
    public ControlOutput Exit;
    protected override void Definition()
    {
        Primary   = ValueInput<int>("Primary", 0);
        Secondary = ValueInput<int>("Secondary", 0);
        ArmyId    = ValueInput<uint>("ArmyId", 0);
        Enter = ControlInput("Enter", flow =>
        {
            Owner(flow).SetResources(flow.GetValue<uint>(ArmyId),
                                     flow.GetValue<int>(Primary),
                                     flow.GetValue<int>(Secondary));
            return Exit;
        });
        Exit = ControlOutput("Exit");
        Succession(Enter, Exit);
    }
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| ports/offsets | prouvé | `_objectives_api.txt` |
| `ObjectiveOwner.SpawnUnit` `0x183D78E90` | prouvé | `names_index.tsv` |
| `AttackMove` `0x183D79200` | prouvé | `names_index.tsv` |

**État** : complet.

---

## Voir aussi

- [`../12_unites_visual_scripting.md`](../12_unites_visual_scripting.md)
- [`../10_assets_et_graphes.md`](../10_assets_et_graphes.md)