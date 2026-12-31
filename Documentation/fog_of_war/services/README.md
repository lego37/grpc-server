# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **33 types** du lot LOT-09.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_fogofwar_manager.md](01_fogofwar_manager.md) | Fog of War (cœur) | 5 | **complet** |
| [02_visibility_compute.md](02_visibility_compute.md) | visibilité et blur | 3 | **complet** |
| [03_overlay_pass.md](03_overlay_pass.md) | overlay HDRP | 2 | **complet** |
| [04_volumetrique.md](04_volumetrique.md) | volumétrique (LQT) | 11 | **complet** |
| [05_minimap.md](05_minimap.md) | minimap | 10 | **complet** |
| [06_debug.md](06_debug.md) | debug | 2 | **complet** |

Total : **33 types**.

Conventions : offsets issus de `_fog_api.txt` ; VA du désassemblage
(`VA = 0x180000000 + RVA`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _fog_types.txt
```

→ **33 types, 0 absent**.