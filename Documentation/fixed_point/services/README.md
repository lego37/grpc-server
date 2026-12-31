# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **17 types** du lot LOT-19.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_fixmath.md](01_fixmath.md) | FixMath (scalaires + vecteurs + quaternion) | 9 | **complet** |
| [02_fixpointcs_et_fts.md](02_fixpointcs_et_fts.md) | FixPointCS + FTS | 8 | **complet** |

Total : **17 types**.

---

## Couverture

```powershell
python -u _audit_roadmap_types.py FixMath FixPointCS FTS
```

→ **17 types, 0 absent**.