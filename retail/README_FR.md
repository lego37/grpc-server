# Parcours retail — build `free` (28/10/2026)

Dernière mise à jour : 28/10/2026.

Statut : **validé** pour les parcours décrits ci-dessous ; la boutique reste
**inaccessible** dans cet état, et le clavier synthétique est inopérant.

Ce dossier documente ce que l'on peut voir et faire dans le client retail
`Battle Aces (Beta) - free`, lancé directement avec le vrai Steam et FrontEmu.
Il complète :

- [`../demarrage/README_FR.md`](../demarrage/README_FR.md) — comment le client
  démarre et comment prouver qu'il atteint le menu ;
- [`../serveur/frontemu/README_FR.md`](../serveur/frontemu/README_FR.md) — le
  serveur, le protocole et les mécaniques de déblocage ;
- [`../unity/UI_REELLE_FR.md`](../unity/UI_REELLE_FR.md) — l'UI du client Unity 6
  reconstruit, qui n'est **pas** une preuve retail.

## Contexte mesuré

| Élément | Valeur constatée le 28/10/2026 |
| --- | --- |
| Client | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe` |
| Moteur | Unity `2022.3.40f1` (`cbdda657d2f0`), IL2CPP |
| Build | `37822` |
| Front | FrontEmu `127.0.0.1:10148` |
| Steam | vrai client, compte `ilego37` / `76561198090297144` |
| Lancement | `-frontoverride 127.0.0.1:10148 -logFile %TEMP%\ba_retail.log` |
| Fenêtre | client `1600×900`, origine écran `(1, 34)` |
| Capture de référence | `preuves/2026-10-28/menu_principal_client_20261028.png` |

Le client Unity 6 (`E:\BattleAcesPlayer\BattleAces.exe`, PID séparé, titre
« Battle Aces ») peut tourner en même temps. Toujours cibler le bon processus
avec `AUTOTEST_PID` avant de cliquer ou de capturer.

## Index

| Fichier | Rôle | État |
| --- | --- | --- |
| [`01_menu_principal_FR.md`](01_menu_principal_FR.md) | menu, colonnes, modes, données ACENET | validé |
| [`02_deck_FR.md`](02_deck_FR.md) | grille du deck, détail d'unité, compteurs, navigation | validé |
| [`03_cosmetiques_FR.md`](03_cosmetiques_FR.md) | 9 onglets, filtres, articles par défaut | validé |
| [`04_warpath_FR.md`](04_warpath_FR.md) | Season 0, deux pages, XP et récompenses | validé |
| [`05_boutique_FR.md`](05_boutique_FR.md) | absence du bouton, prefab, cause Steam/serveur | constat |
| [`06_1v1_et_abandon_FR.md`](06_1v1_et_abandon_FR.md) | 1v1, menu en jeu, concession, débrief | validé |
| [`07_replay_FR.md`](07_replay_FR.md) | replay local, patch 1×, panneau de lecture | validé |
| [`08_echecs_et_pieges_FR.md`](08_echecs_et_pieges_FR.md) | clavier, Frida, boutique, fausses pistes | à jour |

## Parcours couverts

1. **Menu → Unit Deck → détail CRAB → OVERVIEW/COUNTERS → BACK → menu.**
2. **Menu → Cosmetics → 9 onglets → filtres `All` puis `Unowned` (`Owned`
   visible mais non sélectionné) → BACK.**
3. **Menu → Season 0 (Warpath) → page 1 (niveaux 1–9) → page 2 (10–18) →
   infobulle d'une récompense → CONTINUE.**
4. **Menu → 1v1 → chargement → VERSUS → partie → icône F1 → CONCEDE →
   MATCH RESULT → CONTRACTS → WARPATH → menu.**
5. **Replay local** : dernier `.rep` de `AutoSaveReplays`, copié dans
   `StreamingAssets\SmokeTestReplay`, patché à 1×, lecture puis fermeture
   automatique du client.

## Ce qui marche

- Toute la navigation au **clic souris** dans les menus décrits.
- Le deck, le détail des unités et les compteurs.
- Les cosmétiques par défaut et leurs filtres.
- Le Warpath et ses deux pages.
- Le 1v1 contre le robot d'entraînement, y compris la concession.
- Le replay local et son panneau de lecture (pause, avance, vitesse).

## Ce qui bloque

| Sujet | Constat | Détail |
| --- | --- | --- |
| Boutique | `ShopButtonContainer` est livré **inactif** (`m_IsActive: 0`) ; aucun bouton SHOP visible | [`05_boutique_FR.md`](05_boutique_FR.md) |
| Inventaire / prix | la monnaie et les prix viennent d'itemdefs Steam, absents ici | [`05_boutique_FR.md`](05_boutique_FR.md) |
| Clavier synthétique | `SendInput`, scan codes et `WM_KEYDOWN` sont ignorés par le nouvel Input System | [`08_echecs_et_pieges_FR.md`](08_echecs_et_pieges_FR.md) |
| Sondes Frida d'UI | échecs IL2CPP puis crash de `frida-agent.dll` au détachement | [`08_echecs_et_pieges_FR.md`](08_echecs_et_pieges_FR.md) |
| ACENET / amis | classements et liste d'amis vides (pas de données serveur) | [`01_menu_principal_FR.md`](01_menu_principal_FR.md) |
| Cosmétiques payants | seuls les articles par défaut sont listés ; rien à acheter | [`03_cosmetiques_FR.md`](03_cosmetiques_FR.md) |

## Preuves

Toutes les preuves datées sont dans
[`preuves/2026-10-28/`](preuves/2026-10-28/) :

- **70 fichiers** : 63 captures PNG et 7 journaux, environ 52,7 Mo
  (50,2 Mio) ;
- captures nommées par écran et par étape (`menu_*`, `deck_*`, `cosmetics_*`,
  `warpath_*`, `1v1_*`, `concede_*`, `replay_*`) ;
- journaux Frida : `frida_shop_activate.log`, `frida_shop_hook*.log`,
  `frida_ui_find_test.log`, `frida_ui_find_names.log`, `frida_ui_methods.log` ;
- le journal client retail reste dans `%TEMP%\ba_retail.log` ; le journal du
  replay dans `%TEMP%\ba_retail_replay.log`.

Les captures sont des preuves **visuelles** : elles montrent l'état de l'UI,
pas la validité d'une règle serveur. Les journaux FrontEmu et les logs Frida
sont les preuves techniques correspondantes.

## Conventions de mesure

- `autotest.py` travaille sur la fenêtre du jeu : `click` prend des
  **coordonnées écran**, `wclick`/`wcrop` des **fractions 0..1** du client.
- `shot` réduit la capture de moitié par défaut ; pour mesurer, utiliser
  `wcrop` et lire la capture courante, jamais une position mémorisée.
- Toujours appeler `focus` puis vérifier `info` avant une séquence : une
  fenêtre Bloc-notes ou un autre client peut prendre le premier plan.
- Définir `AUTOTEST_PID` sur le PID retail (par ex. `4052`, `32508`) pour ne
  pas cliquer dans le client Unity 6.

## Règles

- **Souris uniquement** pour les parcours retail : le clavier synthétique ne
  produit aucun événement utile dans le nouvel Input System.
- **Ne pas modifier le FrontEmu original** (`serveur/frontemu/`) : les
  améliorations vont dans `serveur/frontemu_correction_test/`.
- Le replay **ferme le client à la fin** : ne pas le lancer pendant qu'une
  session retail doit rester ouverte.

## Ce que ce dossier ne couvre pas

- une partie complète jouée sérieusement (builds, combat, économie) : seuls le
  début de partie, l'inactivité et la concession ont été observés ;
- le classement, les amis, les contrats détaillés et le jeu personnalisé ;
- le client Unity 6 reconstruit : voir [`../unity/`](../unity/README_FR.md).
