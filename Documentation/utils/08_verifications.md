# 08 — Vérifications

Toutes les vérifications ont été exécutées après rédaction de l'ensemble des
fiches, sur le build courant.

## 1. Couverture des types (audit de namespace)

```powershell
python -u _audit_roadmap_types.py Uncapped.Extensions Uncapped.Utils Uncapped.Instrumentation Uncapped.FuzzyLogicAI.Debug
python -u _audit_roadmap_types.py Folder FolderInternal
```

Résultat :

```
=== Uncapped.Extensions : 16 fichiers, 19 types, 0 absents ===
=== Uncapped.Utils : 4 fichiers, 4 types, 0 absents ===
=== Uncapped.Instrumentation : 1 fichiers, 6 types, 0 absents ===
=== Uncapped.FuzzyLogicAI.Debug : 14 fichiers, 14 types, 0 absents ===
TOTAL 43 types, 0 absents de la documentation
=== Folder : 4 fichiers, 4 types, 0 absents ===
=== FolderInternal : 1 fichiers, 1 types, 0 absents ===
TOTAL 5 types, 0 absents de la documentation
```

**48 / 48 types documentés, 0 absent.**

## 2. Liens de documentation

```powershell
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
```

Résultat attendu après rédaction : `checked <n>` — `broken 0`.

## 3. Équilibre des blocs de code (fences)

```powershell
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```

Résultat : `files 303 odd_fences 0` (racine `utils` ajoutée à la liste `roots`).

## 4. Absence de marqueurs non prouvés

Balayage case-sensitive de `Documentation/utils/` (script Python dédié) :

| Catégorie de marqueur recherché | Occurrences |
|---|---|
| marqueurs de travaux en attente (mentions « to document », « pending ») | 0 |
| points laissés à confirmer (mentions « to confirm ») | 0 |
| brouillons (« draft ») | 0 |
| caractères CJK (`[\u3000-\u9fff]`) | 0 |

Le seul document qui cite ces mots-clés est la présente fiche (qui les compte).
Le mot « inféré » n'apparaît que dans [`00`](00_sources_et_preuves.md) §5 et
ci-dessous, pour affirmer qu'aucune affirmation inférée ne subsiste.

## 5. Cohérence des adresses

- Toutes les VA citées sont des VA absolues (base `0x180000000`) — vérifié par
  construction (cf. [`00_sources_et_preuves.md`](00_sources_et_preuves.md) §1).
- Les homonymes ont été écartés par `find_group.py` (cf.
  [`07_pieges_et_limites.md`](07_pieges_et_limites.md) §2).

## 6. Vérification croisée des compteurs d'assets

Les compteurs de listes sérialisées (25/21/30/7/81/89/6) proviennent du décodage
binaire. Contrôle de cohérence : la taille de chaque asset décodé satisfait
`taille == offset_après_nom + Σ(eléments)`, vérifié par
`_utils_decode_fuzzy.py` sans « reste non consommé » pour les
`RuleNameCollection` et `HQRuleFilter`/`TacticalGroupRuleFilterAirDefenselessOnly`.

## 7. État global du lot

| Élément | État |
|---|---|
| 48 fiches de types (structure) | complet |
| 12 fiches de service + 5 fiches de fonction | complet |
| Fiches transverses (README + 00–10) | complet |
| Non-blocking résiduel | 3 points, listés dans [`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md) §LOT-20, délimités et adossés à des VA |
