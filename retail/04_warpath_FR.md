# 04 — Warpath (Season 0)

Dernière mise à jour : 28/10/2026.

Statut : **validé** — deux pages parcourues, infobulle d'une récompense
observée.

Captures :

- [`season0_ou_warpath_20261028.png`](preuves/2026-10-28/season0_ou_warpath_20261028.png) — page 1 ;
- [`warpath_page2_20261028.png`](preuves/2026-10-28/warpath_page2_20261028.png) — page 2 ;
- [`warpath_reward_2_20261028.png`](preuves/2026-10-28/warpath_reward_2_20261028.png) — infobulle du niveau 14.

## Accès

Menu principal → `SEASON 0` `(0.086, 0.386)`.

L'écran s'appelle **WARPATH**, sous-titré `Season 0 - The North Star (Closed
Beta)`. Un encadré en haut à gauche précise :

> **CLOSED BETA** — All premium Warpath rewards are free to claim during
> Closed Beta only.

La page 2 ajoute la phrase d'ambiance : « The first Aces salvaged blueprints,
stole tech, and risked it all in the name of victory. Will you? »

## Page 1 — niveaux 1 à 9

| Élément | Observation |
| --- | --- |
| Piste | 9 cartes numérotées `1` à `9` |
| Niveau courant | `1`, encadré blanc |
| Niveaux suivants | `2` à `9`, verrouillés (cadenas) |
| Récompenses premium | étiquette `Premium` au-dessus des niveaux `2`, `4`, `6`, `8` |
| Progression | `0/1000 XP` sous la piste |
| Navigation | flèche gauche grisée, flèche droite active |
| Bas | `CONTINUE` au centre |

Chaque carte affiche des pictogrammes de récompense (unités, pièces, XP) et un
cadenas. Aucune récompense n'est réclamable : le niveau 1 est le seul encadré,
et il n'y a pas de bouton de réclamation visible.

## Page 2 — niveaux 10 à 18

Clic sur la flèche droite : `(0.903, 0.778)`.

| Élément | Observation |
| --- | --- |
| Piste | 9 cartes numérotées `10` à `18` |
| Récompenses premium | étiquette `Premium` au-dessus des niveaux `10`, `12`, `14`, `16`, `18` |
| Niveaux | tous verrouillés (cadenas) |
| Progression | `0/1000 XP` |
| Bas | `NEXT REWARD` à gauche, `BACK` à droite |

La flèche gauche `(0.09, 0.778)` revient à la page 1.

### Infobulle du niveau 14

En survolant le niveau `14` `(0.469, 0.786)`, une infobulle affiche :

> **Unlocks all game features.**

C'est la récompense de déblocage de fonctionnalités à ce palier. Elle reste
verrouillée ici, puisque la progression est à `0/1000 XP`.

## Progression et récompenses

- `0/1000 XP` sur les deux pages.
- Aucune XP gagnée pendant les parties observées : le débrief affiche
  `Match XP: 0` et `Total XP: 0` (voir [`06_1v1_et_abandon_FR.md`](06_1v1_et_abandon_FR.md)).
- Les récompenses premium sont annoncées comme gratuites pendant la Closed
  Beta, mais elles restent verrouillées faute de progression.
- Le Warpath réapparaît dans le débrief post-partie, avec le même `0/1000 XP`
  et un bouton `CONTINUE`.

## Navigation

| Élément | Fraction |
| --- | ---: |
| `SEASON 0` (menu) | `(0.086, 0.386)` |
| Flèche page suivante | `(0.903, 0.778)` |
| Flèche page précédente | `(0.09, 0.778)` |
| Niveau 14 (infobulle) | `(0.469, 0.786)` |
| `CONTINUE` (page 1) | `(0.5, 0.887)` |
| `BACK` (page 2) | `(0.9375, 0.9367)` |

## Limites

- Aucune récompense n'a été réclamée : le bouton n'existe pas dans cet état, ou
  reste hors d'atteinte avec 0 XP.
- Le défilement de la piste au-delà de 18 n'a pas été testé.
- La signification exacte de chaque pictogramme de récompense n'est pas
  documentée ici ; seule l'infobulle du niveau 14 a été lue.

## Preuves

- `season0_ou_warpath_20261028.png` — page 1, niveau 1 encadré.
- `warpath_page2_20261028.png` — page 2, niveaux 10–18.
- `warpath_reward_2_20261028.png` — infobulle « Unlocks all game features. ».
- `warpath_onglets_droite_20261028.png` — détail du rail droit.
