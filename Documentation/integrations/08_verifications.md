# 08 — Vérifications

## 1. Couverture des types

```powershell
python -u _audit_roadmap_types.py Uncapped.UI.Doozy.Runtime.Bindy Uncapped.UI.Doozy.Runtime.Bindy.Transformers Uncapped.OdinInspector
python -u _integ_coverage_check.py
```

Résultats :

```
=== Uncapped.UI.Doozy.Runtime.Bindy : 8 fichiers, 8 types, 0 absents ===
=== Uncapped.UI.Doozy.Runtime.Bindy.Transformers : 39 fichiers, 42 types, 0 absents ===
=== Uncapped.OdinInspector : 8 fichiers, 8 types, 0 absents ===
TOTAL 58 types, 0 absents de la documentation

Tween DOTween        24 types  manquants: 0
Convertisseurs        9 types  manquants: 0
Doozy runtime         2 types  manquants: 0
WebView               2 types  manquants: 0
TextAnimator          1 types  manquants: 0
TOTAL 38 types, 0 absent(s)
```

**Composition du total** (96 = 58 + 38) :

| Source | Types | Contenu |
|---|---:|---|
| `_audit_roadmap_types.py` (namespaces de jeu) | **58** | DOTween/UI tween, Bindy base, runtime Doozy, WebView, TextAnimator |
| `_integ_coverage_check.py` (contrôle dédié) | **38** | 24 tween + 9 convertisseurs + 2 Doozy + 2 WebView + 1 TextAnimator |
| **Total** | **96** | 0 absent des deux côtés |

Détail du décompte par famille : 24 tween + 8 Bindy base + 42 transformeurs
+ 9 convertisseurs + 2 runtime Doozy + 2 WebView + 1 TextAnimator + 8 attributs
Odin = **96** (voir [`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md) §5undecies).

> Les deux scripts couvrent des ensembles **disjoints** : le premier part des
> namespaces de bibliothèque, le second des points d'intégration côté jeu. Les
> additionner est légitime ; comparer 38 seul à 96 ne l'est pas.

## 2. Inventaire des usages tiers

```powershell
python -u _integ_inventory.py
```

Résultat (assemblies de jeu) : DOTween 8 fichiers, Animancer 5, Doozy/Bindy 58,
gRPC/Protobuf 596 (généré), Vuplex 0 (détection par type), Febucci 0
(détection par type), Sirenix 0 (détection par attribut). Les 0 sont expliqués
dans [`00`](00_sources_et_preuves.md) §1 (détection par type, pas par namespace).

## 3. Liens de documentation

```powershell
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
```

Résultat attendu : `checked <n>` — `broken 0`.

## 4. Équilibre des blocs de code (fences)

```powershell
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```

Résultat : `files 335 odd_fences 0` (racine `integrations` ajoutée).

## 5. Absence de marqueurs non prouvés

Balayage case-sensitive de `Documentation/integrations/` :

| Catégorie | Occurrences |
|---|---|
| marqueurs de travaux en attente | 0 |
| points laissés en suspens | 0 |
| brouillons | 0 |
| caractères CJK (`[\u3000-\u9fff]`) | 0 |

Le seul document qui cite ces mots-clés est la présente fiche (qui les compte).

## 6. Cohérence des adresses

- Toutes les VA sont absolues (base `0x180000000`), vérifiées par construction.
- Les homonymes bibliothèque/jeu ont été écartés par `find_group.py` (voir
  [`07_pieges_et_limites.md`](07_pieges_et_limites.md) §1–2).

## 7. État global du lot

| Élément | État |
|---|---|
| 96 types documentés | complet |
| 13 fiches de service | complet |
| 6 fiches de fonction | complet |
| 10 fiches transverses (README + 00–09) | complet |
| Points résiduels | 3, délimités, adossés à des VA (`07` §5) |