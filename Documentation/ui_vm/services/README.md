# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **192 types** du lot LOT-12.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_viewmodels.md](01_viewmodels.md) | ViewModels | 20 | **complet** |
| [02_models.md](02_models.md) | Models et mocks | 41 | **complet** |
| [03_reglages.md](03_reglages.md) | Models de réglages | 26 | **complet** |
| [04_binding_et_convertisseurs.md](04_binding_et_convertisseurs.md) | binding et convertisseurs | 10 | **complet** |
| [05_composants_et_accessors.md](05_composants_et_accessors.md) | composants, accessors, utilitaires | 64 | **complet** |
| [06_enums_interfaces_signaux.md](06_enums_interfaces_signaux.md) | enums, interfaces, signaux | 31 | **complet** |

Total : **192 types**.

Conventions : offsets issus de `_uivm_api.txt` ; VA du désassemblage
(`VA = 0x180000000 + RVA`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _uivm_types.txt
```

→ **192 types, 0 absent**.
