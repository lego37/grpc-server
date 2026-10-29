# 01 — Menu principal

Dernière mise à jour : 28/10/2026.

Statut : **validé** — menu atteint avec le vrai Steam et FrontEmu, navigation
testée à la souris.

Capture de référence :
[`preuves/2026-10-28/menu_principal_client_20261028.png`](preuves/2026-10-28/menu_principal_client_20261028.png)
(client `1600×900`, origine écran `(1, 34)`).

## Anatomie de l'écran

| Zone | Contenu observé | Rôle |
| --- | --- | --- |
| Bandeau haut | `// ACE ID: // 76561198090297144` à gauche, `// 76561198090297144 //` au centre, compteurs `>> 102274600 >> 000` à droite | identité Steam et compteurs internes |
| Colonne gauche | avatar, pseudo `ilego37`, `SEASON 0`, `UNIT DECK`, `COSMETICS`, `FRIENDS` avec badge orange `0` | navigation principale |
| Centre | trois cartes de mode : `2 v AI`, `2 v 2`, `1 v 1` | lancement d'une partie |
| Droite | panneau `ACENET` : `RANK INFO`, `CONTRACTS`, `Top Daily`, `Top Seasonal`, `CUSTOM GAME` | classement, contrats, jeu personnalisé |
| Bas | `OPTIONS` à gauche, `QUIT` à droite, `BATTLE ACES - CLOSED BETA` au centre | options et sortie |
| Rail gauche | cinq petits points verticaux vers `y≈660–720` | élément décoratif ou conteneur replié ; aucun clic testé |

Les cartes `2 v 2` et `1 v 1` portent un badge de rang `1500`. La carte
`2 v AI` n'en porte pas.

## Coordonnées testées

Coordonnées **client** (fenêtre `1600×900`), et fractions utilisables avec
`wclick` :

| Élément | Pixels client | Fraction | Résultat |
| --- | ---: | ---: | --- |
| `SEASON 0` | `(137, 347)` | `(0.086, 0.386)` | ouvre le Warpath — voir [`04_warpath_FR.md`](04_warpath_FR.md) |
| `UNIT DECK` | `(137, 400)` | `(0.086, 0.444)` | ouvre le deck — voir [`02_deck_FR.md`](02_deck_FR.md) |
| `COSMETICS` | `(137, 438)` | `(0.086, 0.487)` | ouvre les cosmétiques — voir [`03_cosmetiques_FR.md`](03_cosmetiques_FR.md) |
| `1 v 1` | `(1065, 450)` | `(0.666, 0.500)` | lance la file, puis la partie — voir [`06_1v1_et_abandon_FR.md`](06_1v1_et_abandon_FR.md) |
| `OPTIONS` | `(85, 844)` | `(0.053, 0.938)` | visible, **non testé** |
| `QUIT` | `(1500, 844)` | `(0.938, 0.938)` | visible, **non testé** |
| `FRIENDS` | `(137, 476)` | `(0.086, 0.529)` | visible, **non testé** |
| `2 v AI` | `(530, 450)` | `(0.331, 0.500)` | visible, **non testé** |
| `2 v 2` | `(795, 450)` | `(0.497, 0.500)` | visible, **non testé** |
| `CUSTOM GAME` | `(1444, 544)` | `(0.903, 0.604)` | visible, **non testé** |

Toujours vérifier la capture courante avant de cliquer : la fenêtre peut être
déplacée ou un autre client peut prendre le premier plan.

## Données affichées

- **Identité** : `ilego37`, ACE ID `76561198090297144`, avatar de pilote masqué.
- **Saison** : `SEASON 0`, barre de progression vide.
- **Amis** : badge `0`, aucun ami connecté.
- **Rang** : `1500` sur `2 v 2` et `1 v 1` (valeur par défaut du profil servi).
- **ACENET** : `Top Daily` et `Top Seasonal` sont **vides** ; `RANK INFO` et
  `CONTRACTS` sont visibles mais n'ont pas été ouverts.
- **Boutique** : aucun bouton `SHOP` visible. Le conteneur existe dans le
  prefab mais est inactif — voir [`05_boutique_FR.md`](05_boutique_FR.md).

## Comportement à la souris

- Les boutons réagissent au **clic gauche** simple.
- Les infobulles et les états survolés changent l'aspect du bouton (fond clair
  ou orange), sans changer l'écran.
- Après un retour depuis un sous-écran, le menu est réaffiché dans le même état ;
  aucun rechargement visible du profil.

## Limites observées

- **Clavier synthétique inopérant** : les touches F1/F2/F3/Échap envoyées par
  `autotest.py` ne sont pas lues par le nouvel Input System. Le menu se pilote
  uniquement à la souris. Détail : [`08_echecs_et_pieges_FR.md`](08_echecs_et_pieges_FR.md).
- **Pas de boutique** : voir la fiche dédiée ; ne pas tenter de l'activer par
  Frida sur ce build.
- **Classements et amis vides** : conséquence de l'absence de données serveur,
  pas une preuve que les écrans sont cassés.

## Preuves

- `menu_principal_20261028.png` — capture plein écran (3072×1728).
- `menu_principal_client_20261028.png` — recadrage client (1600×900).
- `menu_relance_20261028.png` — menu après relance du client.
- `menu_apres_warpath_20261028.png`, `menu_apres_deuxieme_match_20261028.png` —
  retours au menu après les parcours.
