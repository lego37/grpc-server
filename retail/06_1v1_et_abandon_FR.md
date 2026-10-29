# 06 — 1v1, menu en jeu et concession

Dernière mise à jour : 28/10/2026.

Statut : **validé** — partie lancée, QG posé, menu en jeu ouvert à la souris,
concession effectuée, débrief parcouru jusqu'au menu.

Captures principales :

- [`1v1_file_attente_20261028.png`](preuves/2026-10-28/1v1_file_attente_20261028.png) — chargement ;
- [`1v1_cinquieme_versus_20261028.png`](preuves/2026-10-28/1v1_cinquieme_versus_20261028.png) — écran VERSUS ;
- [`1v1_debut_partie_20261028.png`](preuves/2026-10-28/1v1_debut_partie_20261028.png) — début de partie ;
- [`1v1_menu_icon_f1_precis_20261028.png`](preuves/2026-10-28/1v1_menu_icon_f1_precis_20261028.png) — menu en jeu ;
- [`1v1_concede_confirmation_20261028.png`](preuves/2026-10-28/1v1_concede_confirmation_20261028.png) — MATCH RESULT après concession.

## Lancement

Menu principal → `1 v 1` `(0.666, 0.500)`.

Le matchmaking est immédiat : FrontEmu sert une partie contre le robot
d'entraînement. Écran de chargement :

- mode `1v1` ;
- carte `PLATFORM 17 : Earth` ;
- conseil de jeu en bas.

Puis écran **VERSUS** : `ilego37` contre `Robot d'entraînement`, avec un
compte à rebours `3`, `2`, `1`. Un clic sur l'écran peut faire avancer
l'introduction.

## Partie

| Élément | Observation |
| --- | --- |
| Chronomètre | `09:14` en début de partie (compte à rebours) |
| QG | posé au centre de la zone de départ ; animation de descente visible |
| Ouvriers | présents autour du QG |
| Ressources | trois compteurs en bas à gauche (rouge, bleu, jaune), par ex. `1641 / 896 / 0` |
| Barre d'unités | 8 cartes sur deux rangées, raccourcis `A/Z/E/R` et `Q/S/D/F` |
| Boutons | `CAPS` (plafond d'unités), boutons `W`, `C`, `V` |
| Panneaux joueurs | `ilego37` et `Robot d'entraînement`, chacun avec ses 8 unités |
| Minimap | en bas à droite |

Le QG s'est posé dans toutes les parties observées. Le bug « premier QG qui ne
se pose jamais » n'a **pas** été reproduit ; ne pas le documenter comme un fait.

## Menu en jeu

L'icône de menu est en haut à droite du HUD, à `(0.9594, 0.6767)` (pixels
client `(1535, 609)`). C'est un **bouton cliquable**, pas seulement un rappel
de la touche F1.

Un clic ouvre un panneau latéral droit avec :

- `OPTIONS (F2)` ;
- `CONCEDE (F3)`.

Le clic doit être précis : `(0.952, 0.679)` ou `(0.919, 0.677)` tombent dans le
monde ou sur le bord de l'écran et font défiler la caméra au lieu d'ouvrir le
menu.

## Concession

Clic sur `CONCEDE` : `(0.950, 0.628)` (pixels client `(1520, 565)`).

- **Aucune confirmation** n'est demandée.
- Le passage à `MATCH RESULT` est immédiat.
- L'écran de résultat affiche `1500` des deux côtés et le trophée du côté du
  `Robot d'entraînement` : la concession donne la victoire à l'IA.

### Preuve FrontEmu

Dans `serveur/frontemu/front_emu.log`, la concession du 28/10 produit :

```text
<<<GAME end_of_game_request {
  winning_alliance_id: 1
  final_checksum: 2206662853363697134
  frame_game_ended: 4012
  ...
}
end_of_game_request : gagnant=alliance 1, frame 4012
end_of_game_response -> progression + feature_flags=0xf, gagnant=alliance 1, mode=1
...
in_game=False
```

L'IA est l'armée `1` ; le client envoie donc bien une fin de partie avec l'IA
gagnante. La réponse contient la progression et les feature flags, mais le
débrief affiche `Match XP: 0` et `Total XP: 0`.

## Débrief

Chaîne observée après `MATCH RESULT` :

1. `CONTINUE` `(0.5, 0.887)` → **CONTRACTS** ;
2. `CONTRACTS` affiche `DAILY` et `SEASONAL`, tous deux
   `All Contracts completed.`, puis `Match XP: 0` et `Total XP: 0` ;
3. `CONTINUE` → **WARPATH** (`0/1000 XP`) ;
4. `CONTINUE` → menu principal.

Le bouton `CONTINUE` est au même endroit dans les trois écrans. Le raccourci
`[Spacebar]` est affiché, mais le clavier synthétique est ignoré : utiliser la
souris.

## Comportement en inactivité

Si le joueur ne fait rien, l'IA finit par détruire le QG et gagner. Les
journaux montrent plusieurs fins de partie de ce type, avec
`winning_alliance_id: 1` et des frames de fin différentes (`3942`, `4012`).
La durée varie ; ne pas en tirer une règle fixe.

## Clavier : ne pas insister

Les touches `F1` (`ShowOptions`), `F2` (`ShowOptionsMenu`), `F3` (`Concede`) et
`Échap` (`CancelButton`) sont bien déclarées dans `keybindings.txt`, mais
`autotest.py` ne les fait pas lire au jeu :

- `key F1`, `keys F1,F3`, `key F1 post`, scan codes et `WM_KEYDOWN` : aucun
  effet ;
- seul le **clic sur l'icône du HUD** ouvre le menu.

C'est une limite du nouvel Input System face aux événements synthétiques, pas
une preuve que les raccourcis sont absents du jeu. Détail :
[`08_echecs_et_pieges_FR.md`](08_echecs_et_pieges_FR.md).

## Coordonnées utiles

| Élément | Fraction |
| --- | ---: |
| `1 v 1` (menu) | `(0.666, 0.500)` |
| Icône menu en jeu | `(0.9594, 0.6767)` |
| `CONCEDE` | `(0.950, 0.628)` |
| `CONTINUE` (résultat/débrief) | `(0.5, 0.887)` |

## Preuves

- `1v1_file_attente_20261028.png` — chargement `PLATFORM 17 : Earth`.
- `1v1_cinquieme_versus_20261028.png` — VERSUS et compte à rebours.
- `1v1_debut_partie_20261028.png`, `1v1_deuxieme_partie_qg_pose_20261028.png` —
  QG posé, HUD, ressources.
- `1v1_menu_icon_f1_precis_20261028.png` — panneau `OPTIONS` / `CONCEDE`.
- `1v1_concede_confirmation_20261028.png` — résultat immédiat, sans dialogue.
- `postgame_apres_continue_20261028.png` — CONTRACTS.
- `postgame_apres_contracts_20261028.png` — WARPATH.
- `concede_contrats_20261028.png`, `concede_warpath_20261028.png`,
  `concede_retour_menu_20261028.png` — même chaîne après concession.
- `serveur/frontemu/front_emu.log` — `end_of_game_request` et
  `winning_alliance_id: 1`.
