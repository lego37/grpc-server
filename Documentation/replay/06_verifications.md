# 06 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types

```powershell
python -u _replay_types.py     # 3 types
```

Attendu : `SpectatorPlaybackScalar`, `UIObserverContent`,
`UIInGameReplayController+SpectatedPlayerOption` (imbriqué).

---

## 3. Scaling

```powershell
python -u il2cpp_disasm.py 0x183DE1290
```

Attendu : lecture `[rcx+0x14]`, test `speed < 1`, log (`0x183DF4290`),
`divss`/`mulss`.

---

## 4. Compteur

```powershell
python -u il2cpp_disasm.py 0x183B76E60
```

Attendu : `"{0}"` (`0x186B51450`), `TMP_Text.SetText` (`0x184D95270`).

---

## 5. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _replay_types.txt
```

Attendu : `TOTAL 3 types, 0 absents de la documentation`.

---

## 6. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 7. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 3, 0 absent |
| scaling | `GetScaledValue` `0x183DE1290` |
| compteur | `UpdateSpectatorCount` `0x183B76E60` |

---

## 8. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`04_recettes.md`](04_recettes.md)