# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **13 types** du lot LOT-17.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_scripts_et_colorblind.md](01_scripts_et_colorblind.md) | scripts + colorblind | 7 | **complet** |
| [02_fullscreen_et_infra.md](02_fullscreen_et_infra.md) | plein écran + infrastructure générée | 6 | **complet** |

Total : **13 types uniques** (couvrant les 77 occurrences de l'audit).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py "(global)"
```

→ **92 types, 0 absent**.