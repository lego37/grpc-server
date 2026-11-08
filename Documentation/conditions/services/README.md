# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **132 types** du lot LOT-11.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_contrat.md](01_contrat.md) | contrat et combineur | 19 | **complet** |
| [02_conditions.md](02_conditions.md) | conditions (par domaine) | 55 | **complet** |
| [03_exigences.md](03_exigences.md) | exigences d'événement | 25 | **complet** |
| [04_labels_et_caches.md](04_labels_et_caches.md) | labels, filtres, caches | 27 | **complet** |
| [05_filtres_quete.md](05_filtres_quete.md) | filtres de quête | 6 | **complet** |
| [06_recapitulatif.md](06_recapitulatif.md) | vérification de couverture | 132 | **complet** |

Total : **132 types**.

Conventions : offsets issus de `_cond_api.txt` ; VA du désassemblage
(`VA = 0x180000000 + RVA`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _cond_types.txt
```

→ **132 types, 0 absent**.
