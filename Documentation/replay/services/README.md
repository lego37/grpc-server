# services/ — fiches par service

**Rôle** : une fiche par famille, couvrant les **3 types** du lot LOT-16.

| Fiche | Famille | Types | État |
|---|---|---|---|
| [01_spectateur.md](01_spectateur.md) | scalar de lecture, sélection, caméra | 2 | **complet** |
| [02_replay_ui.md](02_replay_ui.md) | overlay replay + compteur de spectateurs | 1 | **complet** |

Total : **3 types** (`SpectatorPlaybackScalar`, `SpectatedPlayerOption`,
`UIObserverContent`).

---

## Couverture

```powershell
python -u _audit_roadmap_types.py --types-file _replay_types.txt
```

→ **3 types, 0 absent**.