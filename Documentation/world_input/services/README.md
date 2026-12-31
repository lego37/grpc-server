# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **13 types** du lot LOT-13.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_carte.md](01_carte.md) | carte et marqueurs | 5 | **complet** |
| [02_camera.md](02_camera.md) | caméra | 1 | **complet** |
| [03_entrees.md](03_entrees.md) | entrées, bindings, colliders | 7 | **complet** |

Total : **13 types**.

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _world_types.txt
```

→ **13 types, 0 absent**.