# services/06 — Récapitulatif de couverture

**Rôle** : vérifier que les fiches de service couvrent les **135 types**.

| Famille | Types | Fiche |
|---|---:|---|
| Contrat (interfaces + `Condition` + `LogicOperator` + `LogicOperatorUtil`) | 19 | [`01_contrat.md`](01_contrat.md) |
| Conditions (économie 7, temps/tech 6, combat/unités 16, état/label 7, UI/tutoriel 19) | 55 | [`02_conditions.md`](02_conditions.md) |
| Exigences | 25 | [`03_exigences.md`](03_exigences.md) |
| Labels, filtres et caches | 27 | [`04_labels_et_caches.md`](04_labels_et_caches.md) |
| Filtres de quête | 6 | [`05_filtres_quete.md`](05_filtres_quete.md) |
| Filtres de secteur (labels) | 3 | [`04_labels_et_caches.md`](04_labels_et_caches.md) |
| **Total** | **135** | |

---

## Décompte des conditions

| Domaine | Nombre |
|---|---:|
| Économie | 7 |
| Temps/tech | 6 |
| Combat/unités | 16 |
| État/label | 7 |
| UI/tutoriel | 19 |
| **Total** | **55** |

---

## Vérification automatique

```powershell
python -u _audit_roadmap_types.py --types-file _cond_types.txt
```

Attendu : `TOTAL 135 types, 0 absents de la documentation`.

Un contrôle complémentaire vérifie que chaque type de `_cond_types.txt`
apparaît dans au moins une fiche de `services/` :

```powershell
python -u _cond_services_check.py
```

Attendu : `manquants: []`.

---

## Types hors `Condition`

Trois types liés aux menus implémentent `IMenuUIStateCondition` sans dériver de
`Condition` : `TriggerAfterTimeCondition`, `TriggerOnceCondition`,
`RepeatTriggerCondition`. Ils sont documentés dans
[`02_conditions.md`](02_conditions.md) et
[`../10_conditions_par_domaine.md`](../10_conditions_par_domaine.md).

---

## Voir aussi

- [`README.md`](README.md)
- [`../README.md`](../README.md)
