# fonctions/03 — Conditions et méta

**Rôle** : prouver l'évaluation des conditions et l'application des méta.

**État** : **complet**.

---

## 1. `ObjectiveOwner.CheckConditions(Condition[])` — `0x183D7B8B0`

Évalue une liste de `Condition` (LOT-11) dans le `EventContext` courant.
Utilisée par :

- `ObjectiveDefinition.Conditions` ;
- `DynamicObjectiveDefinition.TriggerConditions` ;
- `ConditionCheck` (unité de graphe).

## 2. `ObjectiveOwner.PrewarmConditions(Condition[])` — `0x183D7BA70`

Préchauffe les conditions (chargement de données) avant l'évaluation. Utilisée
par `ConditionPrewarm` (unité).

## 3. `ObjectiveExtensions.RefreshIContextValue(IContextValue, Condition[], EventContext)`

Met à jour un contexte (`IContextValue`) à partir des conditions ; utilisé par
les unités UI pour remplir `LocStringArgsContextValue` / focus.

## 4. Méta d'objectif (`IObjectiveMeta`)

`UIElementFlag` (seule implémentation du lot) :

| Champ | Offset |
|---|---|
| `ShowObjective` | `+0x10` |
| `ShowHighlight` | `+0x11` |
| `ShowPointer` | `+0x12` |
| `ShowTutorialTip` | `+0x13` |
| `ShowPointerArrows` | `+0x14` |
| `ShowKeyboardHelper` | `+0x15` |

Appliquée dans `EnterObjective` (voir [`02`](02_objective_owner_enter_exit.md)).

## 5. Exécutables (`IExectuableMeta`)

`Objective*Event` (`Start`, `Complete`, `OnActivate`, `OnExit`, `Skipped`,
`CanSkip`) exécutent leur `ExecutableMetaList`. `ConditionalExectuable` ajoute
une garde `Conditions`.

## 6. Réimplémentation

```csharp
public bool CheckConditions(Condition[] conditions)
{
    if (conditions == null || conditions.Length == 0) return true;
    foreach (var c in conditions)
        if (!c.Evaluate(_eventContext)) return false;
    return true;
}
```

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `CheckConditions` / `PrewarmConditions` | prouvé | `0x183D7B8B0` / `0x183D7BA70` |
| `UIElementFlag` champs | prouvé | `_objectives_api.txt` |
| exécution en séquence | prouvé | `Objective*Event.ExecutableMetaList` |

**État** : complet.

---

## 8. Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md) §10
- [`../services/03_meta_et_evenements.md`](../services/03_meta_et_evenements.md)