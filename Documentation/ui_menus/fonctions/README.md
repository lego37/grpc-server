# Fonctions UI runtime — comportement et réimplémentation

**But** : documenter **ce que fait réellement chaque méthode** du runtime UI
retail (pools, cycle de vie, navigation, popups, login, prefabs), avec ses
entrées/sorties, son algorithme et sa réimplémentation.

**Source** : `GameAssembly.dll` build `37822`, désassemblé avec
`serveur/analysis/il2cpp_disasm.py` (annoté par `il2cpp.json`).
Les fiches `ui_menus/01..15` et `ui_menus/services/01..13` donnent le contexte ;
celles-ci descendent au **niveau méthode**.

**Conventions** : RVA (VA = `0x180000000 + RVA`) ; offsets `+0x...` de champ
managé (`DiffableCs`).

---

## Template d'une fiche

```markdown
# <Service> — <rôle en une phrase>

## 1. Rôle et frontière
## 2. Cartographie (types, champs, offsets)
## 3. Flux d'exécution
## 4. Comportement de chaque méthode (E/S, algorithme)
## 5. Dépendances
## 6. Points d'entrée
## 7. Contraintes
## 8. Exemples techniques / réimplémentation
## 9. Preuves
```

---

## Index

| # | Sous-système | Fiche | État |
|---:|---|---|---|
| 1 | Pools, `UIObjectPool`, `UIPrefabTable` | [`01_pools_et_prefabs.md`](01_pools_et_prefabs.md) | **complet** |
| 2 | `UILifecycleOwner`, `UIMenuController`, `NavigationStack`, `ShowUIObject` | [`02_lifecycle_et_navigation.md`](02_lifecycle_et_navigation.md) | **complet** |
| 3 | `UIPopupController`, `UILoginFlowController` | [`03_popups_et_login.md`](03_popups_et_login.md) | **complet** |

---

## Outils de reproduction

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path names_index.tsv -Pattern '^[0-9a-f]+\tUIPoolManager\.'
python il2cpp_disasm.py 0x3d5cf30 0x3d5d030 0x3c8ec70
```

---

## Anti-répétition

1. **`[]` vs `<>`** : les génériques sont notés `Take<T>` dans ce dossier, mais
   les symboles IL2CPP utilisent `` `1 `` (ex. `Take[Object]`).
2. **`ShowUIObject.Show` n'instancie pas** : il appelle `pool.Take<T>` puis
   applique le modèle ; l'instanciation réelle est dans `UIObjectPool`.
3. Voir [`../../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../../LEDGER/02_erreurs_a_ne_pas_repeter.md).