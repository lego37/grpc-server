# 08 — État courant et limites

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../Documentation/LEDGER/04_points_ouverts.md).

Dernière mise à jour : 28/10/2026, 20:15.

## 1. État des processus

| Élément | PID | État | Remarque |
| --- | ---: | --- | --- |
| Steam réel | `24676` | en cours | compte `ilego37` |
| FrontEmu original | `51028` | en écoute sur `10148` | non modifié |
| Client retail | — | fermé | fermeture propre à `19:51:32` |
| Copie FrontEmu | `55656` | arrêtée | ports `10151`/`10152` libres |
| Ancien mock relay | `30056` | en écoute sur `10149` | ne pas tuer sans vérifier |
| Ancien mock keep | `39104` | en cours | `run_mock_keep.py 47625` |
| Client Unity 6 | `51360` | en cours | autre build, ne pas confondre |

L'original et la copie n'ont jamais écouté sur le même port en même temps :
original `10148`, copie `10151`.

## 2. État du dépôt

- Branche : `dev`.
- Dernier commit : `1a55c58 unity: documente clics replay, surlignage cosmetiques et limites de la sonde`.
- **Aucun commit effectué** pendant cette campagne.
- Modifications préexistantes non commitées :
  - `prompt_en_cours.txt` ;
  - `serveur/analysis/loc_ui_map.py` ;
  - `unity/MIGRATION_FR.md` ;
  - `unity/README_FR.md` ;
  - `unity/UI_REELLE_FR.md`.
- Nouveaux dossiers non suivis :
  - `demarrage/` (ce dossier) ;
  - `serveur/frontemu_correction_test/` (copie améliorée).

Le serveur original `serveur/frontemu/front_emu.py` n'apparaît pas dans
`git status` : il n'a pas été modifié.

## 3. Ce qui fonctionne

| Fonction | Preuve |
| --- | --- |
| Lancement retail direct avec le vrai Steam | `ba_retail_20261028.log`, relais `SteamAPI_Init -> true` |
| Identité réelle `ilego37` | `Player.log` L12–14, capture du menu |
| Login front et versions | session 270, `login_response`, `get_game_versions_response` |
| Menu `AtMainMenu` | relais `19:46:41.559` |
| Capture d'écran de preuve | `accueil_retail_20261028_1947.png` |
| Copie FrontEmu sur un autre port | `10151`, capture + statut JSON |
| Rotation et statut HTTP de la copie | `test_ameliorations.py` 5/5 |
| Tests protocole de la copie | `selftest.py` 31 branches, `test_patches.py` OK |
| Test LAN externe de la copie | `smoke_lan.py --externe --port 10151` OK |
| Watcher horodaté | timeout, suppression, accents et chemins avec espaces testés le 28/10 |

## 4. Améliorations de la copie

La copie `serveur/frontemu_correction_test/` est une **copie isolée**, pas le serveur de
travail. Elle contient :

| Amélioration | Option | État |
| --- | --- | --- |
| rotation du journal | `--log-max-mb`, `--log-keep` | testée |
| détail des messages | `--log-messages full/summary/none` | testée |
| statut HTTP | `--status-port`, `--status-bind` | testée |
| préflight | `--check` | testée |
| port de partie par défaut | `--game-port` = `--port` | testée |
| arrêt par signal | `SIGINT`/`SIGTERM` → `server.stop(5)` | code en place, non exercé en live |
| correctif test LAN externe | `smoke_lan.py --externe` | testé |

Détail complet :
[`serveur/frontemu_correction_test/README_AMELIORATIONS_FR.md`](../serveur/frontemu_correction_test/README_AMELIORATIONS_FR.md).

## 5. Décisions et points ouverts

### 5.1 Porter les améliorations dans l'original ?

**Non — décision prise.** L'original fonctionne et la consigne est de ne pas
modifier le serveur de travail. Les options restent dans
`serveur/frontemu_correction_test/`. Un portage éventuel serait un chantier séparé :

1. arrêter l'original `51028` ;
2. sauvegarder `front_emu.py` et `front_emu.log` ;
3. comparer les deux fichiers ;
4. appliquer les options une par une ;
5. relancer les tests ;
6. refaire un lancement retail de contrôle.

### 5.2 Appliquer le correctif `smoke_lan.py --externe` à l'original ?

**Non — décision prise.** Le correctif reste dans la copie. Il ne touche pas
`serveur/frontemu/smoke_lan.py`, conformément à la règle « ne pas modifier le
serveur de travail ».

### 5.3 Archiver les outils obsolètes ?

`launch_test.ps1`, `config.xml`, `SmartSteamEmu.ini`, `cream_api.ini` et
`cream_api.log` ne servent plus au lancement retail. Ils sont conservés. Le
manifeste est écrit :
[`serveur/analysis/_archive/2026-10-28/README_FR.md`](../serveur/analysis/_archive/2026-10-28/README_FR.md).
Il ne déplace volontairement aucun fichier, car `launch_test.ps1` est encore
cité dans des preuves du 24/10 et les fichiers SSE sont hors du dépôt. Un
archivage physique reste une décision séparée, à faire avec mise à jour des
liens et de `OUTILS_FR.md`.

### 5.4 Tester l'arrêt propre de la copie en conditions réelles

Le 28/10, la copie a été arrêtée avec `Stop-Process` après le test. Le handler
`SIGINT`/`SIGTERM` est en place, mais il n'a pas été exercé par un vrai
`Ctrl+C`. À faire lors du prochain test pour valider la sortie propre.

### 5.5 Rotation du journal de l'original

`front_emu.log` faisait environ 49 Mo. L'original n'a pas de rotation. Ne pas
le tronquer pendant qu'il tourne. Si le volume devient gênant : arrêter,
archiver, redémarrer. La copie montre le comportement attendu avec
`--log-max-mb`.

## 6. Risques et points de vigilance

| Risque | Impact | Parade |
| --- | --- | --- |
| SmartSteamEmu réactivé | identité factice, pas de ticket réel | vérifier le registre avant lancement |
| Port `10149` occupé | copie impossible à démarrer | utiliser `10151`/`10152` |
| `Player.log` écrasé | perte de la preuve | `-logFile` + copie dans `preuves/` |
| Journal front sans date | mauvaise corrélation | relais + numéro de session |
| Client Unity 6 ouvert | confusion de build | vérifier le chemin et la version Unity |
| Ancien mock tué par erreur | perte d'un test en cours | lire la ligne de commande avant `Stop-Process` |
| Ticket Steam copié | fuite de secret | masquer dans les extraits |
| Original modifié par erreur | régression du serveur de travail | tests dans la copie uniquement |

## 7. Limites et vérifications

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../Documentation/LEDGER/04_points_ouverts.md).



1. **Fait** : `work/README.md` et `serveur/analysis/OUTILS_FR.md` pointent vers
   ce dossier et marquent `launch_test.ps1` comme déprécié.
2. **Fait** : `frontemu_correction_test/README_AMELIORATIONS_FR.md` relu et corrigé
   (variable `$args`, note `expected_humans`, décision de non-portage).
3. **Décidé** : pas de portage dans l'original ; les options restent dans la
   copie.
4. **Fait** : manifeste d'archive créé pour `launch_test.ps1` et les restes
   SSE/CreamAPI, sans déplacer aucun fichier.
5. `watch_log.ps1` est corrigé et testé (timeout seul, suppression seule,
   accents, chemins avec espaces). La relance retail avec le watcher en veille
   reste à faire quand la session sera inactive : le run du 28/10 n'a pas eu de
   watcher fonctionnel.
6. Vérifier une dernière fois : original sur `10148`, copie arrêtée, aucun
   commit.

## 8. Ce qui n'est pas bloqué

- Le lancement retail fonctionne.
- Le menu est atteint et prouvé.
- La copie est testée et arrêtée.
- Les journaux et captures sont conservés.
- Aucun secret n'est nécessaire pour rejouer la procédure.
