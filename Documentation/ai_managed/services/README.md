# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **57 types** du lot LOT-10.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_regles_et_rule_sets.md](01_regles_et_rule_sets.md) | jeux de règles et listes partagées | 6 | **complet** |
| [02_collections_et_organizers.md](02_collections_et_organizers.md) | collections et organisers | 13 | **complet** |
| [03_interfaces_et_modele.md](03_interfaces_et_modele.md) | interfaces et modèle de règle | 6 | **complet** |
| [04_profils_et_config.md](04_profils_et_config.md) | profils, configs, decks, personnages | 20 | **complet** |
| [05_enums_et_etats.md](05_enums_et_etats.md) | enums, états et données | 6 | **complet** |
| [06_runtime_et_lien_natif.md](06_runtime_et_lien_natif.md) | runtime et lien natif | 6 | **complet** |

Total : **57 types**.

Conventions : offsets issus de `_ai_api.txt` ; VA du désassemblage
(`VA = 0x180000000 + RVA`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _ai_types.txt
```

→ **57 types, 0 absent**.