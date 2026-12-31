# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **20 types** du lot LOT-14.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_quetes.md](01_quetes.md) | quêtes | 3 | **complet** |
| [02_alertes_et_pings.md](02_alertes_et_pings.md) | alertes et pings | 10 | **complet** |
| [03_social_et_joueur.md](03_social_et_joueur.md) | données joueur et social | 7 | **complet** |

Total : **20 types**.

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _quest_types.txt
```

→ **20 types, 0 absent**.