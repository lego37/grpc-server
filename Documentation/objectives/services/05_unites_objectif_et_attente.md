# services/05 — Unités objectif, conditions et attente

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Unité | Base | Ports principaux | Effet |
|---|---|---|---|
| `EnterObjective` | `WaitUnit` | `ObjectiveDefinition`, `Status`, `ShouldShowPointer` | `ObjectiveOwner.EnterObjective` |
| `EnterOpponentObjective` | `WaitUnit` | `OpponentObjectiveDef`, `Status`, `ShouldShowPointer`, `SpawnLocation`, `UnitsToProduce`, `ShouldAttackLocation`, `AttackLocation` | objectif adverse |
| `ObjectiveUpdateNode` | `WaitUnit` | `Status` | attend `GetObjectiveStatus()` |
| `ExitObjective` | `WaitUnit` | `Status` | `ObjectiveOwner.ExitObjective(status, skip)` |
| `ConditionCheck` | `Unit` | `ObjectiveDefinition`, `DefaultBehavior`, `Result`, `Enter`, `Exit` | évalue les conditions |
| `ConditionPrewarm` | `Unit` | `ObjectiveDefinition`, `Enter`, `Exit` | préchauffe |
| `CleanUpHistory` | `WaitUnit` | `CleanUpTask`, `CleanUpStats`, `Seconds` | nettoie l'historique |
| `CleanUpStats` | `Unit` | `StatsType`, `Enter`, `Exit` | nettoie les stats |
| `WaitForArmyWin` | `Unit` | (résultat) | attend la victoire d'armée |
| `WaitForUnitSpawn` | `WaitUnit` | (unité) | attend un spawn |
| `WaitForScreenTransition` | `WaitUnit` | `Screen` | attend un écran |
| `WaitForAnyScreenTransition` | `WaitUnit` | — | attend n'importe quel écran |
| `WaitForInputState` | `WaitUnit` | (entrée) | attend une entrée |
| `WaitForAnyRecommendedDeckSelected` | `WaitUnit` | — | attend `AnyRecommendedDeckSelectedSignal` |

---

## Comportement

- `EnterObjective.Await` : appelle `ObjectiveOwner.EnterObjective()` puis
  attend la fin ; expose `Status` et `ShouldShowPointer`.
- `ObjectiveUpdateNode.Await` : boucle jusqu'à `GetObjectiveStatus() != Pending`,
  puis expose `Status`.
- `ExitObjective.Await` : `ObjectiveOwner.ExitObjective(status, skip)`.
- `ConditionCheck` : évalue `ObjectiveDefinition.Conditions` ; `Result` est un
  `ValueOutput<bool>` ; `_checkResult` mémorise.
- `ConditionPrewarm` : `ObjectiveOwner.PrewarmConditions`.
- `CleanUpHistory` : `ObjectiveOwner.CleanUpTaskHistory(instant)`.
- `WaitFor*` : attendent un événement (signaux/simulation) ; le graphe est
  **suspendu** jusque-là.

## Réimplémentation

```csharp
[UnitCategory("RGame")]
public class ObjectiveUpdateNode : WaitUnit
{
    public ValueOutput Status;
    protected override void Definition()
    {
        Status = ValueOutput<ObjectiveStatus>("Status", f => _result);
        base.Definition();
    }
    protected override IEnumerator Await(Flow flow)
    {
        var owner = Owner(flow);
        while (owner.GetObjectiveStatus() == ObjectiveStatus.Pending)
            yield return null;
        _result = owner.GetObjectiveStatus();
        yield return null;
    }
    private ObjectiveStatus _result;
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `EnterObjective.Await` `0x183D8A2E0` / `MoveNext` `0x183D8A670` | prouvé | désassemblage |
| `ObjectiveUpdateNode.Await` `0x183D95D40` / `0x183D95E40` | prouvé | désassemblage |
| `GetStatus` `0x180929E70` | prouvé | `names_index.tsv` |
| boucle `Pending` | prouvé | `MoveNext` compare `ObjectiveStatus` |

**État** : complet.

---

## Voir aussi

- [`../11_cycle_de_vie_objectif.md`](../11_cycle_de_vie_objectif.md)
- [`../12_unites_visual_scripting.md`](../12_unites_visual_scripting.md)
- [`../annexes/graphes.md`](../annexes/graphes.md)