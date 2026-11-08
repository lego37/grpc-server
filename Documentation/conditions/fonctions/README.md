# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes des conditions.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_combineur.md](01_combineur.md) | combinaison AND/OR | `EvaluateRequirement` `0x183BD1650` | **complet** |
| [02_conditions_label.md](02_conditions_label.md) | évaluation des labels | `CheckCurrentSimFrameLabelRequirement` `0x183BD0D30`, `PassesSimFrameLabels` `0x183BD12B0` | **complet** |
| [03_exigences_etat.md](03_exigences_etat.md) | exigences d'état | `FromToStateRequirement.Evaluate` `0x183BD9BA0`, `ToStateRequirement.Evaluate` `0x183BE4A60`, `StateLabelRequirement.Evaluate` `0x183BE3F20` | **complet** |
| [04_labels_cache.md](04_labels_cache.md) | cache de labels | `PresentationLabelCache.SyncSimFedLabels` `0x18377FCD0`, `MapToPresentation` `0x1837800D0` | **complet** |
| [05_lien_ia.md](05_lien_ia.md) | lien IA natif | `AIManager.UpdateLabelBufferFromSim` `0x183B972B0` | **complet** |

---

## Ordre de lecture

1. `01` (combineur) ; 2. `02` (labels) ; 3. `03` (exigences) ;
4. `04` (cache) ; 5. `05` (lien IA).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)
