# services/05 — Filtres de labels

**Namespace** : `Uncapped` (`GamePb` pour le proto). **État** : **complet**.
**Types** : 9.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| ``GenericLabelFilter`1`` | `IGenericLabelFilter` | `RequiredLabels`@`0x0`, `ExcludedLabels`@`0x0`, `_requiredLabelSet`@`0x0`, `_excludedLabelSet`@`0x0` | filtre générique |
| `IGenericLabelFilter` | interface | — | `PassesFilter(IReadOnlySparseSet)` |
| `LabelFilter` | `GenericLabelFilter<EntityLabel>` | — | labels d'entité |
| `PresentationLabelFilter` | `GenericLabelFilter<PresentationLabel>` | — | labels de présentation |
| `UnitTypeLabelFilter` | `GenericLabelFilter<UnitType>` | — | labels d'unité |
| `CosmeticSlotLabelFilter` | `GenericLabelFilter<CosmeticSlotLabel>` | — | labels de cosmétique |
| `EventCollectionLabelFilter` | `GenericLabelFilter<EventCollectionLabel>` | — | labels d'événement |
| `LabelFilterPrereq` | `IEventRequirement, IEvaluateContext, ILabelRequirement` | `LabelFilter`@`0x10`, `PresentationLabelFilter`@`0x18` | exigence d'événement |
| `LabelFilter` | `GamePb` (proto) | `requiredLabels_`@`0x18`, `undesirableLabels_`@`0x20` | DTO |

---

## `GenericLabelFilter<TElement>`

| Méthode | VA | Comportement |
|---|---|---|
| `Passes(IntKey<TElement>)` | `0x1817D18A0` | requis contient (si non vide) **et** exclu ne contient pas |
| `PassesFilter(IntKey<TElement>[])` | `0x1817D15E0` | boucle sur requis (tous présents) puis exclus (aucun présent) |
| `PassesFilter(IReadOnlySparseSet)` | `0x1817D17C0` | opération ensembliste requis ⊆ contenu, puis exclu ∩ contenu = ∅ |
| `FromProto(GamePb.LabelFilter)` | `0x1817D11F0` | proto → runtime |
| `ToProto()` | `0x1817D10A0` | runtime → proto |
| `get_RequiredLabelSet` / `get_ExcludedLabelSet` | `0x1817D0A20` / `0x1817D0D90` | caches `SparseSet` |

Preuves : `TypeInfo:IReadOnlySet<uint>` (`0x186AB36C0`) ; `call 0x180015E70`
(contains) ; `call 0x1800175A0` (opération ensembliste) ; `TypeInfo:LabelFilter`
(`0x186AB3770`) + `TypeInfo:ProtocolUtil` (`0x186AF7928`) dans `ToProto`.

## `LabelFilterPrereq`

`Evaluate(EventContext)` — `0x183BDB120` ; `EvaluatePureLabelTrigger(...)` —
`0x183BDB350`. Combine `LabelFilter` (`+0x10`) et `PresentationLabelFilter`
(`+0x18`).

## `GamePb.LabelFilter`

`RequiredLabels` (n° 1) et `UndesirableLabels` (n° 2) ; `RepeatedField<uint>`.

## Réimplémentation

```csharp
public class GenericLabelFilter<TElement> : IGenericLabelFilter
{
    public IntKey<TElement>[] RequiredLabels;   // 0x0
    public IntKey<TElement>[] ExcludedLabels;   // 0x0
    private IReadOnlySparseSet _requiredLabelSet;
    private IReadOnlySparseSet _excludedLabelSet;

    public bool Passes(IntKey<TElement> label)
    {
        if (_requiredLabelSet != null && _requiredLabelSet.Count > 0
            && !_requiredLabelSet.Contains(label.ID)) return false;
        if (_excludedLabelSet != null && _excludedLabelSet.Contains(label.ID)) return false;
        return true;
    }

    public bool PassesFilter(IntKey<TElement>[] labels)
    {
        foreach (var r in RequiredLabels)
            if (System.Array.IndexOf(labels, r) < 0) return false;
        foreach (var x in ExcludedLabels)
            if (System.Array.IndexOf(labels, x) >= 0) return false;
        return true;
    }

    public LabelFilter ToProto() => new LabelFilter
    {
        RequiredLabels = { /* ids */ },
        UndesirableLabels = { /* ids */ },
    };

    public void FromProto(LabelFilter proto)
    {
        RequiredLabels = /* proto.RequiredLabels -> IntKey[] */;
        ExcludedLabels = /* proto.UndesirableLabels -> IntKey[] */;
    }
}
```

> `GenericLabelFilter<TElement>` est un type **générique** : ses champs ont des
> offsets `0x0` (référence d'objet partagé). Les offsets `0x0` du tableau
> signifient « dépend de l'instanciation ».

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Passes` requis + exclus | prouvé | `0x1817D18A0` |
| `PassesFilter` boucles requis/exclus | prouvé | `0x1817D15E0` |
| `ToProto`/`FromProto` | prouvé | `0x1817D10A0` / `0x1817D11F0` |
| proto `UndesirableLabels` n° 2 | prouvé | `GamePb/LabelFilter.cs` |

**État** : complet.

---

## Voir aussi

- [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md)
- [`../fonctions/04_label_filters.md`](../fonctions/04_label_filters.md)