# Preuves du 29/10/2026 — validation du pool gRPC

Test réalisé avec le client retail `- free` sur la copie FrontEmu
(`serveur/frontemu_correction_test/`), port `10151`, statut `10152`, `--workers 32`.

| Fichier | Contenu | Ce qu'il prouve |
| --- | --- | --- |
| `frontemu_correction_test_10151_20261029.log` | journal serveur (messages `summary`) | login, 1 `FrontConnection` retail + 5 flux de test, 2 `GameConnection`, fermetures propres |
| `ba_retail_10151_20261029.log` | journal client Unity | connexion au front `10151`, partie FTUE, fermeture normale |
| `stdout_copie_10151_20261029.log` | sortie console du serveur | même contenu que le journal, côté processus |
| `stderr_copie_10151_20261029.log` | erreurs du serveur | vide |
| `grpc_pool_probe_attach_20261029.txt` | sortie du probe `--attach` | 8 flux au total, requête témoin `ok` en `0.00 s` avec 32 threads |
| `statut_console_20261029.txt` | relevés `/status` avant, pendant et après | `streams.active` 2 → 3 → 0, `peak` 9 |

Chronologie :

| Heure | Événement |
| --- | --- |
| `00:35:44` | login réussi |
| `00:36:01` | `GameConnection` du joueur |
| `00:36:10` | `GameConnection` de l'IA hôte |
| `00:36:41` | probe `--attach --hold 5` : 8 flux, témoin `ok` |
| `00:37:10` | fermeture du client, `streams.active = 0` |

Le pic `streams.peak = 9` vient des 8 flux maintenus plus la requête témoin
elle-même. Aucun `GOAWAY`, aucun `too_many_pings`, aucune erreur gRPC réelle.
Le client s'est fermé par `CloseMainWindow` ; le serveur a été arrêté ensuite
par `Stop-Process` (pas de console interactive pour `Ctrl+C`).

Analyse : [`serveur/analysis/FRONTEMU_POOL_THREADS_FR.md`](../../../serveur/analysis/FRONTEMU_POOL_THREADS_FR.md).
