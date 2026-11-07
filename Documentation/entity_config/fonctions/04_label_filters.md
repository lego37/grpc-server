# fonctions/04 — Filtres de labels

**Rôle** : prouver la logique `GenericLabelFilter`.
**État** : **complet**.

---

## 1. `Passes(IntKey<TElement>)` — `0x1817D18A0`

```text
if RequiredLabels est non vide:
    required = get_RequiredLabelSet()     // 0x1817D0A20
    if required != null && !required.Contains(label.ID): return false   // 0x180015E70
excluded = get_ExcludedLabelSet()          // 0x1817D0D90
if excluded != null && excluded.Contains(label.ID): return false
return true
```

Preuve : `TypeInfo:IReadOnlySet<uint>` (`0x186AB36C0`), appels
`get_RequiredLabelSet` (`0x1817D0A20`) et `get_ExcludedLabelSet`
(`0x1817D0D90`), `call 0x180015E70` (Contains).

## 2. `PassesFilter(IntKey<TElement>[])` — `0x1817D15E0`

```text
pour chaque r dans RequiredLabels:
    trouvé = false
    pour chaque l dans labels:
        if IntKey.op_Equality(r, l) { trouvé = true; break }   // 0x1818FCC60
    if !trouvé return false
pour chaque x dans ExcludedLabels:
    pour chaque l dans labels:
        if IntKey.op_Equality(x, l) return false
return true
```

Preuve : boucles `[r12+0x18]`/`[rbp+0x18]` + `call 0x1818FCC60`.

## 3. `PassesFilter(IReadOnlySparseSet)` — `0x1817D17C0`

```text
required = get_RequiredLabelSet()          // 0x1817D0A20
if required != null:
    if !set.Op(required, content, /*slot*/3) return false    // 0x1800175A0
excluded = get_ExcludedLabelSet()          // 0x1817D0D90
if excluded != null:
    return !set.Op(excluded, content, /*slot*/5)             // sete al
return true
```

Le `ecx` (`3` puis `5`) désigne le slot de méthode de `IReadOnlySet<uint>`
(appel d'interface partagé).

## 4. `FromProto` — `0x1817D11F0` / `ToProto` — `0x1817D10A0`

- `FromProto` lit `GamePb.LabelFilter` et remplit `RequiredLabels` /
  `ExcludedLabels` ; invalide les caches.
- `ToProto` crée `new GamePb.LabelFilter()` (`0x183A5FE80`) et remplit
  `RequiredLabels` / `UndesirableLabels` via `ProtocolUtil`
  (`TypeInfo:ProtocolUtil` `0x186AF7928`).

## 5. `LabelFilterPrereq.Evaluate` — `0x183BDB120`

Combine `LabelFilter` (`+0x10`) et `PresentationLabelFilter` (`+0x18`) pour
évaluer un `EventContext` ; `EvaluatePureLabelTrigger` (`0x183BDB350`).

## 6. Réimplémentation

Voir [`../services/05_label_filters.md`](../services/05_label_filters.md).

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Passes` requis + exclus | prouvé | `0x1817D18A0` |
| `PassesFilter(array)` boucles | prouvé | `0x1817D15E0` |
| `PassesFilter(set)` ensembliste | prouvé | `0x1817D17C0` |
| proto `UndesirableLabels` | prouvé | `GamePb/LabelFilter.cs` |

**État** : complet.

---

## 8. Voir aussi

- [`../services/05_label_filters.md`](../services/05_label_filters.md)
- [`../11_tables_et_integer_element.md`](../11_tables_et_integer_element.md)