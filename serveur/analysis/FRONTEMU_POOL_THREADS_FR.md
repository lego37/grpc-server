# Saturation du pool gRPC de FrontEmu — défaut et correctif

Dernière mise à jour : 29/10/2026.

> **Défaut** : le serveur gRPC synchrone de FrontEmu utilisait
> `ThreadPoolExecutor(max_workers=8)`. Chaque flux bidi
> (`FrontConnection`, `DiscoveryConnection`, `GameConnection`) occupe **un
> thread pendant toute sa durée de vie**. Un client retail en ouvre trois
> (un front, deux parties avec l'IA hôte) ; un 2v2 à quatre clients en ouvre
> douze. Au-delà de huit flux, les nouvelles connexions sont acceptées par
> TCP mais ne sont jamais servies : le client voit un `DEADLINE_EXCEEDED`.
>
> **Correctif** : option `--workers` (défaut `32`), compteurs de flux,
> avertissement de saturation et exposition dans `/status`. Uniquement dans
> `serveur/frontemu_correction_test/` ; l'original reste à `8`.

## 1. Symptôme

Sur un serveur saturé :

- le client se connecte (la poignée de main TCP aboutit) ;
- aucune réponse métier n'arrive ;
- la requête expire, souvent avec `DEADLINE_EXCEEDED` après le délai du
  client ;
- le journal du serveur ne montre **aucune erreur** : le handler n'a jamais
  été exécuté, donc rien n'a été écrit.

C'est ce qui rend le diagnostic difficile : le symptôme ressemble à un problème
de protocole ou de version, alors que le serveur n'a simplement plus de thread
pour lire le flux.

## 2. Cause

Le serveur utilisé est le serveur **synchrone** de `grpcio` :

```python
server = grpc.server(ThreadPoolExecutor(max_workers=workers), ...)
```

Or chaque méthode de service est un générateur bidi. Le handler reste actif
tant que le flux est ouvert :

- `FrontConnection` : un thread lecteur consomme `request_iterator`, un
  générateur attend les messages de la file `out` ;
- `GameConnection` : même structure, avec la boucle de partie ;
- `DiscoveryConnection` : même structure, plus courte.

Un flux = un thread mobilisé, même quand il ne se passe rien. Le pool de huit
threads était donc plein dès huit flux ouverts, indépendamment du nombre de
requêtes par seconde.

### Combien de flux par client ?

| Flux | Quand | Durée |
| --- | --- | --- |
| `FrontConnection` | dès le menu | toute la session |
| `GameConnection` (joueur) | entrée en partie | toute la partie |
| `GameConnection` (IA hôte) | si l'IA est hébergée par le client | toute la partie |
| `DiscoveryConnection` | découverte d'environnement | courte, mais consomme un thread pendant l'appel |

Un client retail seul = **3 flux** une fois en partie. Quatre clients 2v2 =
**12 flux**, sans compter les spectateurs, les reconnexions et les appels de
découverte. Le calcul dépasse déjà la limite historique de 8.

## 3. Reproduction synthétique

L'outil [`grpc_pool_probe.py`](grpc_pool_probe.py) lance une instance isolée de
FrontEmu (jamais celle de `10148`), ouvre N `FrontConnection` maintenues
ouvertes, puis tente une requête `Discovery` :

```powershell
$py = 'C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe'

& $py 'E:\Battle Aces (Beta)\work\serveur\analysis\grpc_pool_probe.py' `
    --workers 8 --expect blocked
```

Résultat mesuré le 29/10 :

```text
flux 1/8 ouvert (sessions=1)
...
flux 8/8 ouvert (sessions=8)
temoin avec 8 flux de test (8 au total) : DEADLINE_EXCEEDED en 3.01 s
un flux libere (sessions=7)
temoin apres liberation : ok en 0.00 s (1 environnement(s))

VERDICT : pool sature=True, requete liberee=True (attendu=blocked)
  -> defaut reproduit : 8 flux bloquent le pool.
```

La requête témoin avait pourtant **abouti côté serveur** : elle était bloquée
en attente d'un thread, pas rejetée. La libération d'un seul flux la fait
répondre immédiatement.

Avec le dimensionnement corrigé :

```powershell
& $py '...\grpc_pool_probe.py' --workers 32 --expect free
```

```text
temoin avec 8 flux de test (8 au total) : ok en 0.00 s
un flux libere (sessions=7)
temoin apres liberation : ok en 0.00 s (1 environnement(s))

VERDICT : pool sature=False, requete liberee=True (attendu=free)
```

## 4. Pourquoi le run mono-client ne voyait rien

Analyse du journal du 28/10 à partir de la ligne `262447` :

```text
$py '...\log_streams.py' '...\frontemu\front_emu.log' --start-line 262447 --limit 8

evenements : {'front': 20, 'game': 32}
flux maximum simultane : 3
evenements >= 8 flux : 0
solde ouvert - ferme : {'front': 0, 'game': 0}
```

Un seul client, trois flux au maximum : le pool de 8 n'était jamais saturé.
Le défaut est **latent** en mono-client et devient bloquant en LAN. C'est
pourquoi les tests mono-client ne l'avaient pas révélé.

## 5. Correctif dans la copie

Fichier : `serveur/frontemu_correction_test/front_emu.py`.

1. **Option `--workers`**, défaut `32` :

   ```python
   ap.add_argument("--workers", type=int, default=32, metavar="N", ...)
   ...
   server, bound = build_server(a.bind, a.port, workers=a.workers, ...)
   ```

2. **`build_server(..., workers=32)`** transmet la valeur au
   `ThreadPoolExecutor` et la mémorise dans `STREAM_WORKERS`.

3. **Compteurs** `stream_open()` / `stream_close()` autour de chaque handler
   bidi. Ils exposent :

   ```json
   "streams": {"active": 3, "peak": 9, "workers": 32}
   ```

4. **Avertissement** quand le pool est plein :

   ```text
   !! pool gRPC plein : 32/32 flux actifs ; les nouvelles connexions
      attendront la liberation d'un flux
   ```

5. **Journal de démarrage** :

   ```text
   pool gRPC : 32 threads (un flux bidi = un thread pendant sa duree)
   ```

6. **Préflight** : `--check` affiche `"workers": 32` et refuse `--workers 0`.

## 6. Validation

### 6.1 Tests locaux

| Test | Résultat |
| --- | --- |
| `test_ameliorations.py` | `6/6 tests OK`, dont l'assertion `workers == 32` et les compteurs de flux |
| `selftest.py` | 31 branches OK, 0 erreur |
| `smoke_lan.py --port 10197` | OK |
| `grpc_pool_probe.py --workers 8 --expect blocked` | défaut reproduit |
| `grpc_pool_probe.py --workers 32 --expect free` | pool dimensionné |

### 6.2 Client retail réel sur la copie (29/10/2026)

Copie lancée sur `10151` (statut `10152`), PID `58308`, avec `--workers 32`.
Client retail `- free` lancé avec `-frontoverride 127.0.0.1:10151`.

| Heure | Événement |
| --- | --- |
| `00:35:44` | client connecté, login réussi |
| `00:36:00` | `create_game_request` FTUE, partie créée |
| `00:36:01` | `GameConnection` du joueur |
| `00:36:10` | `GameConnection` de l'IA hôte |
| `00:36:41` | test `--attach --hold 5` : 8 flux au total, témoin `ok` en `0.00 s` |
| `00:37:10` | fermeture propre du client, `streams.active = 0` |

État `/status` avant le test :

```json
"streams": {"active": 3, "peak": 3, "workers": 32},
"front": {"sessions": 1, "peers": ["ipv4:127.0.0.1:38595#1"]},
"game": {"active": true, "started": true, "sessions": 2}
```

Test `--attach` (le probe compte les flux déjà présents) :

```powershell
& $py '...\grpc_pool_probe.py' --attach --port 10151 `
    --status-port 10152 --hold 5 --expect free
```

```text
avant test : 1 session(s) front, 3 flux actif(s), pool=32
flux 1/5 ouvert (sessions=2)
...
flux 5/5 ouvert (sessions=6)
temoin avec 5 flux de test (8 au total) : ok en 0.00 s
un flux libere (sessions=5)
temoin apres liberation : ok en 0.00 s (1 environnement(s))

VERDICT : pool sature=False, requete liberee=True (attendu=free)
```

Après le test, `/status` indique `"peak": 9` : les 8 flux maintenus plus la
requête témoin elle-même. Le client a continué à jouer (frame `835`) et s'est
fermé normalement ; le journal client montre :

```text
Closed front Client Connection to Server: 127.0.0.1:10151
New front connection status: Disconnected
[front] ProcessResponseStreamAsync: Caught RpcException - Cancelled. Probably client initiated.
Closed game Client Connection to Server: 127.0.0.1:10151
[game] ProcessResponseStreamAsync: Caught RpcException - Cancelled. Probably client initiated.
```

Aucune erreur gRPC réelle, aucun `GOAWAY`, aucun `too_many_pings`.

Preuves conservées : `work/demarrage/preuves/2026-10-29/` (journaux serveur et
client, sortie du probe, manifeste).

## 7. Dimensionnement

| Scénario | Flux | 8 threads | 32 threads |
| --- | ---: | --- | --- |
| 1 client au menu | 1 | OK | OK |
| 1 client en partie avec IA | 3 | OK | OK |
| 2 clients 1v1 | 6 | OK (limite proche) | OK |
| 4 clients 2v2 | 12 | **bloqué** | OK |
| 4 clients + spectateurs/reconnexions | 14–20 | **bloqué** | OK |
| marge de sécurité | — | aucune | ~2× |

`32` couvre un 2v2 à quatre clients avec deux fois plus de flux que nécessaire,
tout en gardant une valeur bornée. Chaque thread supplémentaire est un thread
OS qui attend le plus souvent sur une file ; le coût mémoire reste modeste.
Pour un usage plus large, `--workers 64` est possible, mais il faut mesurer
avant d'augmenter encore.

## 8. Limites

- La saturation à quatre clients réels n'a pas été exécutée : une seule machine
  ne permet pas de lancer quatre clients retail. La preuve est synthétique
  (huit flux maintenus) **et** réelle avec un client plus cinq flux de test.
- Le test `--attach` ajoute des `FrontConnection` au serveur : il ne faut pas
  le lancer sur un serveur de production ou pendant une partie qu'on ne veut
  pas perturber.
- L'arrêt par `Ctrl+C` n'a toujours pas été exercé en conditions réelles : la
  copie était lancée en fenêtre cachée et a été arrêtée par `Stop-Process`.
  Le code des handlers `SIGINT`/`SIGTERM` est en place ; c'est une limite du
  test, pas un défaut identifié.
- L'original `serveur/frontemu/front_emu.py` reste à `workers=8` : le correctif
  n'est pas reporté, conformément à la consigne de ne pas modifier le serveur
  de travail.

## 9. Commandes utiles

```powershell
$py = 'C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe'
$dir = 'E:\Battle Aces (Beta)\work\serveur\frontemu_correction_test'

# Vérifier la configuration
& $py "$dir\front_emu.py" --port 10151 --status-port 10152 --check

# Lancer la copie
& $py "$dir\front_emu.py" --port 10151 --bind 127.0.0.1 `
    --game-address 127.0.0.1 --game-port 10151 `
    --status-port 10152 --status-bind 127.0.0.1 `
    --log-file "$env:TEMP\frontemu_pool.log" --log-messages summary `
    --workers 32

# Suivre les flux
Invoke-RestMethod 'http://127.0.0.1:10152/status' |
    ConvertTo-Json -Depth 6

# Reproduire la saturation (serveur isolé)
& $py 'E:\Battle Aces (Beta)\work\serveur\analysis\grpc_pool_probe.py' `
    --workers 8 --expect blocked

# Vérifier le dimensionnement sur un serveur déjà lancé
& $py 'E:\Battle Aces (Beta)\work\serveur\analysis\grpc_pool_probe.py' `
    --attach --port 10151 --status-port 10152 --hold 5 --expect free
```
