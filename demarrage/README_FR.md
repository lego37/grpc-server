# Démarrage du build retail — dossier de référence

Dernière mise à jour : 28/10/2026.

Statut : **validé** sur le build retail `Battle Aces (Beta) - free`, lancé
directement avec le vrai Steam, jusqu'à l'écran d'accueil.

Ce dossier décrit une chose précise : **comment le client retail démarre et
comment prouver qu'il est bien arrivé au menu**. Il ne remplace pas la
documentation du serveur (`serveur/frontemu/README_FR.md`) ni celle du client
Unity (`unity/README_FR.md`).

## En bref

| Élément | Valeur constatée le 28/10/2026 |
| --- | --- |
| Client | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe` |
| Moteur | Unity `2022.3.40f1` (`cbdda657d2f0`), IL2CPP |
| Build | `37822` |
| Front | FrontEmu `127.0.0.1:10148` |
| Steam | vrai client, compte `ilego37` / `76561198090297144` |
| Lancement | `-frontoverride 127.0.0.1:10148 -logFile %TEMP%\ba_retail.log` |
| Menu atteint | `19:46:41.559` (`game_status=AtMainMenu`) |
| Durée | environ 23,5 s entre le lancement du processus et le menu |
| Preuve visuelle | `preuves/2026-10-28/accueil_retail_20261028_1947.png` |

Le lancement ne passe **pas** par SmartSteamLoader / SmartSteamEmu. Le vrai
Steam tourne, le proxy relais force l'App ID `480`, et le client reçoit
l'identité Steam réelle.

## Index

| Fichier | Rôle | État |
| --- | --- | --- |
| [`01_pile_et_versions_FR.md`](01_pile_et_versions_FR.md) | binaires, modules, Steam, ports, fichiers de configuration | validé |
| [`02_chronologie_FR.md`](02_chronologie_FR.md) | chronologie seconde par seconde, du processus au menu | validé |
| [`03_contrats_front_FR.md`](03_contrats_front_FR.md) | échanges gRPC minimalistes pour atteindre le menu | validé |
| [`04_pannes_et_pieges_FR.md`](04_pannes_et_pieges_FR.md) | approches abandonnées, faux diagnostics, pièges de port et de journal | validé |
| [`05_lancement_et_diagnostic_FR.md`](05_lancement_et_diagnostic_FR.md) | commandes de lancement, contrôles et dépannage | validé |
| [`06_journaux_et_preuves_FR.md`](06_journaux_et_preuves_FR.md) | où sont les journaux, ce qu'ils prouvent, comment les lire | validé |
| [`07_outils_FR.md`](07_outils_FR.md) | `capture_ecran.ps1`, `watch_log.ps1`, outils de chronologie | validé |
| [`08_etat_et_reste_a_faire_FR.md`](08_etat_et_reste_a_faire_FR.md) | état courant, copie FrontEmu, décisions en attente | à jour |

La copie améliorée de FrontEmu a sa propre fiche :
[`serveur/frontemu_correction_test/README_AMELIORATIONS_FR.md`](../serveur/frontemu_correction_test/README_AMELIORATIONS_FR.md).
Elle n'est **pas** le serveur de travail : l'original sur `10148` reste intact.

## Séquence résumée

1. Le lanceur vérifie le registre Steam et le relais, puis démarre
   `Battle Aces.exe` en direct.
2. Unity et IL2CPP initialisent le moteur ; le relais charge la DLL Valve
   d'origine et force l'App ID `480`.
3. Le client lit la locale Steam (`english` → `en-US`), charge les tables
   d'assets et l'UI (environ 13 s).
4. Il charge `simulation.dll` et `aiprogram.dll`, puis se connecte à
   `127.0.0.1:10148`.
5. Il envoie `steam_login_request` (identité + ticket de 234 octets) ; FrontEmu
   répond avec le profil, les decks, la progression et les versions.
6. Le client valide l'API front (`1`), le build (`37822`) et l'API de jeu
   (`32`), puis publie `game_status=AtMainMenu`.

## Preuves

Toutes les preuves datées sont dans
[`preuves/2026-10-28/`](preuves/2026-10-28/). Les principales :

- `accueil_retail_20261028_1947.png` — écran d'accueil avec l'identité réelle ;
- `accueil_retail_copie_10151_20261028.png` — même écran via la copie FrontEmu ;
- `ba_retail_20261028.log` — journal client du lancement retail ;
- `ba_retail_copie_10151_20261028.log` — journal client via la copie ;
- `front_session_270_20261028.log` — extrait de la session front, ticket masqué ;
- `relais_steam_extrait_20261028.log` — extrait du relais Steam ;
- `statut_frontemu_correction_test_10151.json` — état HTTP de la copie.

Les tailles et empreintes SHA-256 sont dans
[`06_journaux_et_preuves_FR.md`](06_journaux_et_preuves_FR.md).

La validation du pool gRPC du 29/10 (client retail + 8 flux simultanés) est
dans [`preuves/2026-10-29/`](preuves/2026-10-29/README_FR.md) : journaux
serveur et client, sortie du probe et manifeste.

## Règles

- **Ne pas utiliser SmartSteamLoader / SmartSteamEmu** pour ce build : il
  détourne le registre Steam et fait perdre l'identité réelle.
- **Ne pas modifier le FrontEmu original** (`serveur/frontemu/`) pendant les
  tests : les améliorations vont dans `serveur/frontemu_correction_test/`.
- **Un test = un journal nommé** : passer `-logFile` pour ne pas écraser
  `Player.log`, et copier les preuves dans `preuves/AAAA-MM-JJ/`.
- **Ne pas tuer un processus sans avoir lu sa ligne de commande** : un ancien
  mock peut écouter sur `10149`.
- **Ne pas recopier le ticket Steam** dans la documentation. Les extraits
  publiés le remplacent par `<masqué>`.

## Ce que ce dossier ne couvre pas

- le détail du protocole complet (matchmaking, salons, GameData) : voir
  `serveur/frontemu/README_FR.md` ;
- le client Unity 6 (`E:\BattleAcesPlayer\BattleAces.exe`), qui est un autre
  build et ne sert pas de preuve pour le retail ;
- les secrets Steam (ticket, jetons) : ils ne sont ni nécessaires ni recopiés.
