# services/03 — Interfaces et modèle de règle

**Namespace** : `Uncapped.AI` / `Uncapped`. **État** : **complet**. **Types** : 6.

| Type | Namespace | Nature | Membres |
|---|---|---|---|
| `IRuleId` | `Uncapped.AI` | interface | `uint Id { get; }` |
| `IRuleOrganizer` | `Uncapped.AI` | interface | `IEnumerable<IRuleId> GetRules()` |
| `IRuleSet<TRuleInput,TCrispOutType>` | `Uncapped.AI` | interface | `DebugName`, `FileName`, `Enabled`, `Rules`, `CrispOutputs` |
| `RuleEntry<T>` | `Uncapped` | class | `Input`, `SetId`, `A`, `B`, `C`, `D`, `Operator`, `InputAsIndex` |
| `RulesList<T>` | `Uncapped` | `ScriptableObject` | `RuleEntry<T>[] RuleInputs` |
| `TacticalGroupCrispOutput` | `Uncapped` | class | `CrispOutput<TacticalGroupOutput>`, `ApplyToAsIndex` |

---

## Comportement

- `IRuleId.Id` : identifiant (uint) d'une règle ; utilisé par
  `AIFuzzyTuning.LookUpRuleById` (`0x1837B7050`).
- `IRuleOrganizer.GetRules()` : énumère les règles ; implémenté par les 9
  organisers et `AIProfileOrganizer` (`0x183DA65E0`).
- `IRuleSet<,>` : contrat d'un asset de règle ; `Enabled` est filtré par
  `BuildFuzzyRules`.
- `RuleEntry<T>` : une clause (input, fuzzy set, paramètres A–D, opérateur).
- `RulesList<T>` : liste réutilisable (partage de règles).
- `TacticalGroupCrispOutput` : sortie crisp spécifique au tactique.

## Réimplémentation

```csharp
public interface IRuleId { uint Id { get; } }

public interface IRuleOrganizer { IEnumerable<IRuleId> GetRules(); }

public interface IRuleSet<TRuleInput, TCrispOutType> : IRuleId
{
    string DebugName { get; }
    string FileName { get; }
    bool Enabled { get; }
    RuleEntry<TRuleInput>[] Rules { get; }
    CrispOutput<TCrispOutType>[] CrispOutputs { get; }
}

[Serializable]
public class RuleEntry<T>
{
    public T Input;
    public FuzzySetId SetId;
    public float A, B, C, D;
    public OperatorMode Operator;
    public uint InputAsIndex => Convert.ToUInt32(Input);
}

public abstract class RulesList<T> : ScriptableObject
{
    public RuleEntry<T>[] RuleInputs;
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| signatures | prouvé | `_ai_api.txt` |
| `IRuleSet<,>` (2 paramètres) | prouvé | `IRuleSet`2.cs` |
| `LookUpRuleById` | prouvé | `0x1837B7050` |
| `OperatorMode` | prouvé | `Flatbuffers/OperatorMode.cs` |

**État** : complet.

---

## Voir aussi

- [`../10_regles_et_organizers.md`](../10_regles_et_organizers.md)
- [`01_regles_et_rule_sets.md`](01_regles_et_rule_sets.md)