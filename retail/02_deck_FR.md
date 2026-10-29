# 02 — Unit Deck

Dernière mise à jour : 28/10/2026.

Statut : **validé** — grille, détail d'unité, onglets et compteurs testés.

Captures :

- [`deck_20261028.png`](preuves/2026-10-28/deck_20261028.png) — grille ;
- [`deck_crab_20261028.png`](preuves/2026-10-28/deck_crab_20261028.png) — détail CRAB ;
- [`deck_crab_counters_20261028.png`](preuves/2026-10-28/deck_crab_counters_20261028.png) — compteurs ;
- [`deck_counters_core_20261028.png`](preuves/2026-10-28/deck_counters_core_20261028.png) — filtre Core.

## Accès

Menu principal → `UNIT DECK` `(0.086, 0.444)`.

Le bouton `BACK` en bas à droite ramène au menu. Dans le détail d'une unité, le
même bouton affiche `[Esc]` et ramène d'abord à la grille.

## Grille du deck

| Élément | Observation |
| --- | --- |
| Titre | `UNIT DECK` |
| Cartes | 8 unités : `CRAB`, `BALLISTA`, `HEAVY BALLISTA`, `KING CRAB`, `HUNTER`, `BUTTERFLY`, `SHADE`, `DRAGONFLY` |
| Étiquette | `NEW UNITS AVAILABLE` sur les 8 cartes |
| Emplacements | quatre cercles à droite, lettres `Q`, `Z`, `E`, `R` |
| Icônes de carte | flèches de remplacement et flèches circulaires sur certaines cartes (Hunter, Butterfly, Shade, Dragonfly) |
| Haut gauche | trois icônes : disquette, flèche vers le haut, copie — **non testées** |
| Bas | `TRY DECK V AI` au centre, `BACK` à droite, code `// 24186350` à gauche |

Les quatre cercles `Q/Z/E/R` sont visibles mais aucun libellé d'unité n'y est
attaché dans cet état. Le deck affiché est celui du profil servi par FrontEmu ;
il n'a pas été modifié pendant les tests.

## Détail d'une unité

Clic sur la carte `CRAB` : `(0.3025, 0.400)`.

| Zone | Contenu |
| --- | --- |
| Titre | `CORE UNIT SLOT` |
| Grille de gauche | 17 icônes d'unités, dont `CRAB` marquée `Equipped` ; certaines marquées `New` ou verrouillées |
| En-tête | `CRAB` |
| Onglets | `OVERVIEW` / `COUNTERS` |
| Statut | `Equipped to Core` sous les onglets, en vue OVERVIEW |
| Panneau droit | `Detailed Stats (F1)` ; `FUNDS 100` + `2` ; `UNIT INFO` |
| Stats | `Unit Type: GROUND`, `Trait: SMALL`, `Attacks: GROUND` |
| Actions | `EQUIP` (orange) et `REMOVE` (gris) |

`EQUIP` et `REMOVE` n'ont **pas** été cliqués : le but était d'observer l'UI,
pas de modifier le deck. Le libellé `Detailed Stats (F1)` est un en-tête, pas
un bouton : le clic à cet endroit, en vue COUNTERS, ouvre le filtre de la liste
(voir ci-dessous). La touche F1 réelle est ignorée par le clavier synthétique.

## Compteurs (COUNTERS)

Clic sur l'onglet `COUNTERS` : `(0.664, 0.138)`.

- Filtre `All Units` en haut à droite.
- `Strong Against (3)` en vert, avec 3 icônes.
- `Weak Against (23)` en rouge, avec 23 icônes.
- Les deux sections ont une flèche de repli à droite.

Le filtre `All Units` propose :

`Core`, `Foundry`, `Advanced Foundry`, `Starforge`, `Advanced Starforge`.

Après sélection de `Core` :

- `Strong Against (0)` — `None` ;
- `Weak Against (1)`.

Cela montre que le filtre agit bien sur les listes, et que le CRAB n'a aucun
contre direct dans la catégorie Core dans cet état.

## Navigation et pièges

- `BACK` depuis le détail revient à la grille ; le bouton affiche alors
  `[Esc]`. Un second `BACK` revient au menu.
- Le clic sur `Detailed Stats (F1)` ne ouvre **pas** les stats détaillées : il
  tombe sur le filtre en vue COUNTERS. Ne pas conclure à un bouton cassé ; c'est
  un en-tête non cliquable.
- Les petites icônes de swap/reset n'ont pas été utilisées : elles peuvent
  modifier le deck, ce qui n'était pas demandé.
- `TRY DECK V AI` n'a pas été testé ; le 1v1 a été lancé depuis le menu.

## Coordonnées utiles

| Élément | Fraction |
| --- | ---: |
| Carte CRAB | `(0.3025, 0.400)` |
| Onglet COUNTERS | `(0.664, 0.138)` |
| Filtre All Units | `(0.889, 0.181)` |
| Option Core | `(0.850, 0.258)` |
| BACK | `(0.9375, 0.9367)` |

## Preuves complémentaires

- `apres_back_deck_detail_20261028.png` — retour du détail à la grille ;
- `deck_retry_20261028.png` — grille après reprise du client.
