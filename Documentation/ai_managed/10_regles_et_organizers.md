# 10 — Règles, collections et organisers (`Uncapped.AI`)

**Rôle** : décrire le modèle de règles floues managées et leur parcours.

---

## 1. Interfaces

```csharp
public interface IRuleId
{
    uint Id { get; }                       // get_Id
}

public interface IRuleOrganizer
{
    IEnumerable<IRuleId> GetRules();       // 0x183DA65E0 (AIProfileOrganizer)
}

public interface IRuleSet<TRuleInput, TCrispOutType> : IRuleId
{
    string DebugName { get; }
    string FileName { get; }
    bool Enabled { get; }
    RuleEntry<TRuleInput>[] Rules { get; }
    CrispOutput<TCrispOutType>[] CrispOutputs { get; }
}
```

---

## 2. Modèle de règle (namespace `Uncapped`)

### `RuleEntry<T>`

| Champ | Type |
|---|---|
| `Input` | `T` |
| `SetId` | `FuzzySetId` |
| `A`, `B`, `C`, `D` | float |
| `Operator` | `OperatorMode` |

Propriété `InputAsIndex` (uint) ; `ShowCustomField()` (éditeur).

### `RulesList<T>` (`ScriptableObject`)

`RuleEntry<T>[] RuleInputs` : liste réutilisable de règles partagées.

### `TacticalGroupCrispOutput : CrispOutput<TacticalGroupOutput>`

`ApplyToAsIndex` (uint).

---

## 3. Jeux de règles

| Type | Base | `Input` → `Output` | Champs (offset) |
|---|---|---|---|
| `HQRule` | `ScriptableObject, IRuleSet<HQFuzzyInput, HQDecisionOutputs>, IRuleId` | HQ | `Comment`@`0x18`, `RuleInputs`@`0x20`, `SharedRuleInputs`@`0x28`, `Enable`@`0x30`, `CrispOutputs`@`0x38` |
| `UnitRule` | `ScriptableObject, IRuleSet<UnitGroupInput, UnitMutuallyExclusiveOutput>, IRuleId` | unités | `Comment`@`0x18`, `RuleInputs`@`0x20`, `Enable`@`0x28`, `CrispOutputs`@`0x30` |
| `UnitAbilityRule` | `ScriptableObject, IRuleSet<UnitGroupInput, UnitGroupAbilityOutput>, IRuleId` | unités | idem `UnitRule` |
| `TacticalGroupRule` | `ScriptableObject, IRuleSet<TacticalGroupInput, TacticalGroupOutput>, IRuleId` | tactique | `Comment`@`0x18`, `RuleInputs`@`0x20`, `SharedRuleInputs`@`0x28`, `Enable`@`0x30`, `CrispOutputs`@`0x38` |

### `get_Rules` — `0x183DA6D00`

`HQRule.get_Rules()` construit une `List<RuleEntry<HQFuzzyInput>>` :

```text
list = new List<RuleEntry<HQFuzzyInput>>()
list.AddRange(RuleInputs)                 // +0x20
pour chaque shared de SharedRuleInputs:   // +0x28
    list.AddRange(shared.RuleInputs)
return list.ToArray()
```

`TacticalGroupRule.get_Rules()` fait de même (`0x183DA78A0`).
`UnitRule`/`UnitAbilityRule` n'ont **pas** de `SharedRuleInputs` : `Rules =
RuleInputs`.

Autres getters : `get_Id` (`0x183DA6EA0`), `get_FileName` (`0x183DA6EB0`),
`get_DebugName` (`0x183DA6E50`), `get_Enabled` (`0x18084BFB0`),
`get_CrispOutputs` (`0x1807295D0`).

---

## 4. Listes partagées

| Type | Base | Contenu |
|---|---|---|
| `HQRuleEntries` | `RulesList<HQFuzzyInput>` | `RuleEntry<HQFuzzyInput>[] RuleInputs` |
| `TacticalGroupRuleEntries` | `RulesList<TacticalGroupInput>` | `RuleEntry<TacticalGroupInput>[] RuleInputs` |

`[CreateAssetMenu(fileName = "HQRuleEntries", menuName =
"Scriptable Objects/AIFuzzyTuning/ShareRules/HQRuleEntries")]`.

---

## 5. Collections

| Type | Champ | Contenu |
|---|---|---|
| `HQRules` | `Rules`@`0x18` | `HQRule[]` |
| `UnitRules` | `Rules`@`0x18` | `UnitRule[]` |
| `UnitAbilityRules` | `Rules`@`0x18` | `UnitAbilityRule[]` |
| `TacticalGroupRules` | `Rules`@`0x18` | `TacticalGroupRule[]` |

Toutes sont des `ScriptableObject` `[CreateAssetMenu]`.

---

## 6. Organisers

| Type | Champ (offset) | `GetRules` retourne |
|---|---|---|
| `AIProfileObject` | `Rules`@`0x18` (`IRuleOrganizer[]`) | — (conteneur) |
| `AIProfileOrganizer` | `Profile`@`0x10` (`AIProfileObject`) | `Profile.Rules` (récursif) |
| `HQRuleSingle` | `Rule`@`0x10` (`HQRule`) | ce `HQRule` |
| `HQRuleGroup` | `Rules`@`0x10` (`HQRules`) | `Rules.Rules[]` |
| `HQRuleInlineGroup` | `Rules`@`0x10` (`HQRule[]`) | ces `HQRule[]` |
| `UnitRuleSingle` | `Rule`@`0x10` (`UnitRule`) | ce `UnitRule` |
| `UnitRuleGroup` | `Rules`@`0x10` (`UnitRules`) | `Rules.Rules[]` |
| `UnitAbilityRuleGroup` | `Rules`@`0x10` (`UnitAbilityRules`) | `Rules.Rules[]` |
| `TacticalRuleGroup` | `Rules`@`0x10` (`TacticalGroupRules`) | `Rules.Rules[]` |

`AIProfileOrganizer.GetRules` (`0x183DA65E0`) est un itérateur qui parcourt
`Profile.Rules` et agrège les `GetRules()` de chaque organiser.
`HQRuleGroup.GetRules` (`d__1`) parcourt `Rules.Rules[]`.

`AIProfileObject` est le **point d'assemblage** : `[CreateAssetMenu(fileName =
"AIProfileObject", menuName = "Scriptable Objects/AIFuzzyTuning/AIProfileObject")]`.

---

## 7. Parcours

```text
AIFuzzyTuning.Rules : IRuleOrganizer[]
   ├─ AIProfileOrganizer -> AIProfileObject.Rules -> ... (récursif)
   ├─ HQRuleSingle      -> HQRule
   ├─ HQRuleGroup       -> HQRules.Rules[]
   ├─ HQRuleInlineGroup -> HQRule[]
   ├─ UnitRuleSingle    -> UnitRule
   ├─ UnitRuleGroup     -> UnitRules.Rules[]
   ├─ UnitAbilityRuleGroup -> UnitAbilityRules.Rules[]
   └─ TacticalRuleGroup -> TacticalGroupRules.Rules[]
```

`AIFuzzyTuning.GetUnitRules/GetHQRules/GetUnitGroupAbilityRules/
GetTacticalGroupRules` parcourent `Rules`, appellent `GetRules()` et filtrent
par type via `OfType<IRuleSet<...>>()`.

---

## 8. Réimplémentation

```csharp
public sealed class HQRule : ScriptableObject,
    IRuleSet<HQFuzzyInput, HQDecisionOutputs>, IRuleId
{
    public string Comment;                                // 0x18
    public RuleEntry<HQFuzzyInput>[] RuleInputs;          // 0x20
    public HQRuleEntries[] SharedRuleInputs;              // 0x28
    public bool Enable;                                   // 0x30
    public HQCrispOutput[] CrispOutputs;                  // 0x38

    public uint Id => (uint)GetInstanceID();
    public bool Enabled => Enable;
    public string FileName => name;
    public string DebugName => name;

    public RuleEntry<HQFuzzyInput>[] Rules                 // 0x183DA6D00
    {
        get
        {
            var list = new List<RuleEntry<HQFuzzyInput>>();
            if (RuleInputs != null) list.AddRange(RuleInputs);
            if (SharedRuleInputs != null)
                foreach (var s in SharedRuleInputs)
                    if (s?.RuleInputs != null) list.AddRange(s.RuleInputs);
            return list.ToArray();
        }
    }
    public CrispOutput<HQDecisionOutputs>[] CrispOutputs => ...;
}
```

## 9. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `IRuleOrganizer.GetRules` | prouvé | `0x183DA65E0` |
| `HQRule.get_Rules` concatène | prouvé | `0x183DA6D00` |
| champs/offsets | prouvé | `_ai_api.txt` |
| `HQRuleEntries`/`TacticalGroupRuleEntries` | prouvé | `RulesList<T>` |
| `Enable` filtré | prouvé | `BuildFuzzyRules` (`GetFilteredRules`) |

**État** : complet.

---

## 10. Voir aussi

- [`11_lien_natif.md`](11_lien_natif.md)
- [`services/01_regles_et_rule_sets.md`](services/01_regles_et_rule_sets.md)
- [`services/02_collections_et_organizers.md`](services/02_collections_et_organizers.md)