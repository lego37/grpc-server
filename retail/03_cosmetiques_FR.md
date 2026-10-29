# 03 — Cosmétiques

Dernière mise à jour : 28/10/2026.

Statut : **validé** — 9 onglets parcourus, filtres `All` et `Unowned` testés.

Captures : [`preuves/2026-10-28/cosmetics_20261028.png`](preuves/2026-10-28/cosmetics_20261028.png)
et les neuf fichiers `cosmetics_onglet_*_20261028.png`.

## Accès et structure

Menu principal → `COSMETICS` `(0.086, 0.487)`.

| Zone | Contenu |
| --- | --- |
| Titre | `COSMETICS` |
| Colonne gauche | 9 onglets : `CORE SKIN`, `RESOURCE BASE SKIN`, `WORKER SKIN`, `FATALITY`, `ARMY PAINT`, `AVATAR`, `BANNER`, `EMOTES`, `SPRAY` |
| Filtre | `All` / `Owned` / `Unowned` en haut au centre |
| Liste | une ou plusieurs lignes, avec coche verte sur l'article équipé |
| Aperçu | modèle 3D ou vignette, nom, description, type et rareté |
| Bas | `EQUIP` (grisé pour l'article déjà équipé), `BACK` |

À l'ouverture, l'onglet **SPRAY** est sélectionné et `Bomber Run` est coché.
Le premier écran paraît aussi mettre `BANNER` en évidence : c'est un état de
**survol**, car le curseur est resté à la position du bouton `COSMETICS` du menu,
qui tombe sur la ligne `BANNER`. Le contenu affiché (sprays) confirme que
l'onglet réellement actif est `SPRAY`.

## Contenu observé par onglet

| Onglet | Articles visibles | Détail |
| --- | ---: | --- |
| Core Skin | 1 | `Corona Cruiser Mk2`, `Common`, coché ; description « Corona's standard pattern core… » |
| Resource Base Skin | 1 | `Budget Base`, `Common`, coché |
| Worker Skin | 1 | `Mosquito`, `Common`, coché ; description de drone d'extraction autonome |
| Fatality | 1 | `Nuclear Overload`, `Common`, coché ; description « Going nuclear! » |
| Army Paint | 6 | `Tan`, `Bare Metal` (coché), `Arctic Blue`, `Teal`, `Rust`, `Hunter` |
| Avatar | 6 | six portraits ; le portrait par défaut (pilote masqué) est coché ; type `Avatar`, `Common` |
| Banner | 4 visibles | quatre bannières (orange, verte, dorée, bleue) ; la bleue est cochée ; liste défilante |
| Emotes | 8 | liste de phrases ; 4 emplacements de barre rapide en haut |
| Spray | 3 | `Wasp Rush!`, `Mark of Legacy`, `Bomber Run` (coché) |

### Emotes

Les quatre emplacements visibles en haut sont :

1. `Victory is mine!`
2. `Better luck next time!`
3. `That really hurt.`
4. `Aces never fold!`

La liste complète visible contient : `More lessons learned...`,
`Here comes the pain!`, `Let's start the hunt...`, `We crushed it!`,
`Aces never fold!`, `That really hurt.`, `Better luck next time!`,
`Victory is mine!` (équipé).

### Army Paint

Les six couleurs sont listées avec un aperçu de couleur à gauche du nom.
`Bare Metal` est l'équipé par défaut. La description affichée est :
« It's a blank slate on which to build your legacy. And far cheaper than
actually painting your units. »

## Filtres

| Filtre | Résultat |
| --- | --- |
| `All` | affiche les articles par défaut de l'onglet courant |
| `Owned` | visible ; **non sélectionné** pendant les tests |
| `Unowned` | **vide la liste** mais laisse l'aperçu précédent affiché ; `EQUIP` reste grisé |

Le filtre `Unowned` ne montre aucun article : dans cet état, tous les
cosmétiques listés sont donc considérés comme possédés (ou au moins comme des
défauts équipables). Il n'y a **ni prix, ni monnaie, ni bouton d'achat** dans
cet écran.

## Interprétation

Le README FrontEmu décrit, pour un état antérieur (20/10), un écran vide qui
laissait les textes de maquette du prefab. Le build retail du 28/10 n'est pas
dans cet état : il affiche une **liste courte d'articles par défaut**, cochés
et marqués `Common`. Les cosmétiques payants restent absents, faute
d'inventaire Steam et d'itemdefs ; il n'y a donc rien à débloquer ni à acheter
ici.

Cette fiche ne prouve pas que les articles listés proviennent d'un inventaire
Steam : elle constate seulement ce que l'UI affiche avec le profil servi par
FrontEmu.

## Coordonnées utiles

| Élément | Fraction |
| --- | ---: |
| `COSMETICS` (menu) | `(0.086, 0.487)` |
| Core Skin | `(0.094, 0.209)` |
| Resource Base Skin | `(0.094, 0.257)` |
| Worker Skin | `(0.094, 0.300)` |
| Fatality | `(0.094, 0.344)` |
| Army Paint | `(0.094, 0.390)` |
| Avatar | `(0.094, 0.438)` |
| Banner | `(0.094, 0.483)` |
| Emotes | `(0.094, 0.530)` |
| Spray | `(0.094, 0.574)` |
| Filtre All | `(0.491, 0.209)` |
| Filtre Unowned | `(0.4675, 0.319)` |
| BACK | `(0.9375, 0.9367)` |

## Limites

- `EQUIP` n'a pas été cliqué : on ne sait pas si l'équipement d'un autre
  article est persisté par le serveur.
- `Owned` n'a pas été sélectionné ; seul `All` puis `Unowned` l'ont été.
- Les bannières et les portraits n'ont pas de nom affiché dans l'aperçu.
- La liste des bannières est défilante : le nombre exact total n'est pas connu.

## Preuves

- `cosmetics_20261028.png` — écran d'entrée (Spray sélectionné, Banner survolé).
- `cosmetics_onglet_core_skin_20261028.png` … `cosmetics_onglet_spray_20261028.png`
  — neuf onglets.
- `cosmetics_filtre_all_20261028.png` — menu du filtre.
- `cosmetics_filtre_unowned_20261028.png` — liste vide, aperçu conservé.
