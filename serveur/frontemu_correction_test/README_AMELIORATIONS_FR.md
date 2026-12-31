# FrontEmu — copie de correction/test

Dernière mise à jour : 29/10/2026.

Cette copie de correction/test est une **version de travail isolée** de
FrontEmu. Elle ne remplace pas le serveur original :

- original : `serveur/frontemu/`, port `10148`, PID `51028` au 29/10, non
  modifié ;
- copie : `serveur/frontemu_correction_test/`, testée sur `10151` (front) et `10152`
  (statut HTTP).

Le protocole et le comportement de jeu sont ceux de l'original. Les
améliorations portent sur l'exploitation : journal, statut, préflight, arrêt
propre et test LAN externe. Une correction de dimensionnement s'y ajoute :
le pool gRPC passe de 8 à 32 threads par défaut (`--workers`), car un flux
bidi occupe un thread pendant toute sa durée et un 2v2 à quatre clients en
ouvre douze.

Le correctif didacticiels de l'original (profil IA natif `1` en FTUE,
`--ai-profile` prioritaire) est repris tel quel : la copie ne le modifie pas.

## 1. Démarrage rapide

```powershell
$py = 'C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe'
$dir = 'E:\Battle Aces (Beta)\work\serveur\frontemu_correction_test'

& $py "$dir\front_emu.py" --port 10151 --check

$emuArgs = @(
    'front_emu.py',
    '--port', '10151',
    '--bind', '127.0.0.1',
    '--game-address', '127.0.0.1',
    '--game-port', '10151',
    '--feature-flags', '15',
    '--status-port', '10152',
    '--log-messages', 'summary',
    '--log-max-mb', '5',
    '--workers', '32'
)

Start-Process -FilePath $py -ArgumentList $emuArgs `
    -WorkingDirectory $dir -WindowStyle Hidden `
    -RedirectStandardOutput "$dir\stdout_copie.log" `
    -RedirectStandardError "$dir\stderr_copie.log"
```

Puis lancer le client avec :

```text
-frontoverride 127.0.0.1:10151
```

## 2. Nouvelles options

| Option | Défaut | Effet |
| --- | --- | --- |
| `--log-file` | `front_emu.log` à côté du script | chemin du journal |
| `--log-max-mb` | `50` | taille avant rotation ; `0` = pas de rotation |
| `--log-keep` | `3` | nombre d'anciens journaux conservés |
| `--log-messages` | `full` | `full`, `summary` (800 caractères) ou `none` (type seul) |
| `--status-port` | `0` | port HTTP de statut ; `0` = désactivé |
| `--status-bind` | `127.0.0.1` | adresse d'écoute du statut |
| `--workers` | `32` | threads du pool gRPC ; un flux bidi occupe un thread pendant toute sa durée |
| `--check` | — | vérifie la configuration et quitte |
| `--game-port` | `--port` | port de partie annoncé aux clients |

Les autres options sont celles de l'original (`--replay`, `--ai-profile`,
`--ftue`, `--feature-flags`, `--rating`, etc.).

## 3. Rotation du journal

Le journal courant reste `front_emu.log`. Quand il dépasse `--log-max-mb` :

```text
front_emu.log      journal courant
front_emu.log.1    ancien
front_emu.log.2    encore plus ancien
...
```

La rotation se fait dans le même verrou que l'écriture. Le fichier est ouvert
et fermé à chaque ligne, donc un renommage sous Windows ne rencontre pas de
handle ouvert. Une erreur de rotation est ignorée : elle ne doit pas empêcher
le serveur de répondre.

Exemple :

```powershell
python front_emu.py --port 10151 --log-max-mb 5 --log-keep 3
```

## 4. Niveau de détail des messages

| Valeur | Contenu |
| --- | --- |
| `full` | texte protobuf complet (comportement historique) |
| `summary` | une ligne tronquée à 800 caractères |
| `none` | seulement le nom du type de message |

`summary` est recommandé pour un test live : le journal reste lisible et
contient les informations utiles (login, versions, salons).

## 5. Statut HTTP

Avec `--status-port 10152` :

```powershell
Invoke-RestMethod 'http://127.0.0.1:10152/healthz'
Invoke-RestMethod 'http://127.0.0.1:10152/status' | ConvertTo-Json -Depth 6
```

### `/healthz`

```json
{"status":"ok","uptime_s":3.35}
```

### `/status`

Exemple du 29/10, client retail en partie (tutoriel FTUE) sur la copie :

```json
{
  "status": "ok",
  "uptime_s": 91.479,
  "streams": {"active": 3, "peak": 9, "workers": 32},
  "front": {"sessions": 1, "peers": ["ipv4:127.0.0.1:38595#1"]},
  "lobbies": [],
  "game": {
    "active": true,
    "started": true,
    "frame": 749,
    "sessions": 2,
    "expected_humans": 0
  },
  "config": {
    "env_name": "local-namespace-none",
    "port": 10151,
    "game_address": "127.0.0.1",
    "game_port": 10151,
    "client_build": "37822",
    "feature_flags": 0,
    "ai_profile_force": null,
    "ai_difficulty": "normal"
  }
}
```

`streams` compte les flux bidi **réellement ouverts**, pas les requêtes :

- `active` : flux en cours (front + découverte + parties) ;
- `peak` : maximum depuis le démarrage ;
- `workers` : taille du pool gRPC.

Un client retail en partie avec l'IA hôte occupe 3 flux (un front, deux
parties). Un 2v2 à quatre clients en occupe 12. C'est pour cela que le défaut
historique de 8 threads est documenté dans
[`analysis/FRONTEMU_POOL_THREADS_FR.md`](../analysis/FRONTEMU_POOL_THREADS_FR.md).

Le statut ne contient **ni ticket ni secret**. Il est prévu pour un usage
local ; ne pas l'exposer sur Internet.

## 6. Préflight `--check`

```powershell
python front_emu.py --port 10151 --status-port 10152 --check
```

Le rapport JSON contient :

- `ok` ;
- la configuration effective (port, jeu, journal, statut, `workers`) ;
- les erreurs (dossier `gen/` absent, replay introuvable, port occupé) ;
- les avertissements (aucun dossier de replays, aucun `.rep`).

Code de sortie : `0` si `ok`, `1` sinon. Le préflight teste les ports en
ouvrant puis fermant un socket ; il peut échouer si un autre processus les
utilise, ce qui est précisément le but.

## 7. Arrêt propre

Le serveur installe des handlers `SIGINT` et `SIGTERM` :

```python
stop = threading.Event()
...
while not stop.wait(0.5):
    pass
...
server.stop(5)
```

`Ctrl+C` dans la console déclenche l'arrêt : le serveur gRPC est arrêté, puis
le serveur HTTP de statut. Le journal indique :

```text
signal 2 recu : arret en cours...
arret du serveur...
serveur arrete
```

### Limite du test du 28/10

La copie a été lancée en fenêtre cachée avec `Start-Process`, puis arrêtée avec
`Stop-Process`. Le chemin `Ctrl+C` n'a donc pas été exercé en conditions
réelles. Le code est en place, mais un prochain test doit le valider.

## 8. Port de partie par défaut

Avant, `--game-port` valait `10148` en dur. Si le front écoutait sur `10151`,
la partie était annoncée sur `10148`, ce qui pouvait envoyer le client vers le
mauvais serveur.

Maintenant :

```text
--game-port absent  ->  game_port = --port
```

On peut toujours le surcharger explicitement :

```powershell
python front_emu.py --port 10151 --game-address 192.168.1.42 --game-port 10151
```

## 9. Tests

### 9.1 `test_ameliorations.py`

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu_correction_test'
python test_ameliorations.py
```

Résultat du 29/10 (assertion `workers == 32` au préflight et compteurs de flux
testés) :

```text
[OK ] test_log_rotation
[OK ] test_desc_modes
[OK ] test_preflight_port_busy
[OK ] test_status_snapshot
[OK ] test_compteurs_flux
[OK ] test_game_port_suit_le_port

6/6 tests OK
```

### 9.2 Tests existants

```powershell
python selftest.py
python test_patches.py
```

Résultats :

- `selftest.py` : 31 branches OK, 0 erreur ;
- `test_patches.py` : `TOUS LES TESTS PASSENT`.

### 9.3 Test live retail

Le 28/10 :

| Heure | Événement |
| --- | --- |
| `19:52:48` | copie à l'écoute sur `10151`, statut `10152` |
| `19:53:03` | lancement du client retail |
| `19:53:21` | `FrontConnection` |
| `19:53:23` | login `ilego37` / `76561198090297144`, ticket 234 octets |
| `19:53:24.521` | `AtMainMenu` |
| `19:53:41` | capture `accueil_retail_copie_10151_20261028.png` |

Preuves dans
`work/demarrage/preuves/2026-10-28/`.

**Validation du correctif `--workers`, 29/10/2026.** Copie sur `10151`
(PID `58308`, `--workers 32`), client retail `- free` lancé avec
`-frontoverride 127.0.0.1:10151` :

| Heure | Événement |
| --- | --- |
| `00:35:44` | login réussi |
| `00:36:01` | `GameConnection` du joueur |
| `00:36:10` | `GameConnection` de l'IA hôte |
| `00:36:41` | 5 flux de test supplémentaires : 8 flux au total, requête témoin `ok` en `0.00 s` |
| `00:37:10` | fermeture propre du client, `streams.active = 0` |

`/status` a vu `peak: 9` (les 8 flux maintenus plus la requête témoin) et le
client a continué à jouer jusqu'à la frame `835`. Aucune erreur gRPC. Preuves :
`work/demarrage/preuves/2026-10-29/`. Détail et commandes :
[`analysis/FRONTEMU_POOL_THREADS_FR.md`](../analysis/FRONTEMU_POOL_THREADS_FR.md).

### 9.4 Test LAN externe

```powershell
python smoke_lan.py --externe --port 10151
```

Le test a passé : deux clients, salon, identités distinctes, partie annoncée.
En mode `--externe`, l'inspection locale du GameData est ignorée (le `CFG` du
serveur n'est pas dans le processus de test).

## 10. Différences avec l'original

| Domaine | Original | Copie |
| --- | --- | --- |
| Protocole | référence | identique |
| Rotation du journal | non | oui |
| Niveau de messages | complet | `full`/`summary`/`none` |
| Statut HTTP | non | `/healthz`, `/status` |
| Préflight | non | `--check` |
| `--game-port` | `10148` en dur | `--port` par défaut |
| Pool gRPC | `8` threads | `32` par défaut, `--workers` |
| Compteurs de flux | non | `streams.active` / `peak` dans `/status` |
| Arrêt | `wait_for_termination()` | event + `server.stop(5)` |
| `smoke_lan --externe` | échoue sur `fe.CFG` | corrigé |

L'original n'a pas été modifié. La copie est un laboratoire : aucune adoption
dans l'original n'est prévue dans cette campagne (voir
[`demarrage/08_etat_et_reste_a_faire_FR.md`](../../demarrage/08_etat_et_reste_a_faire_FR.md) §5).

## 11. Fichiers

| Fichier | Rôle |
| --- | --- |
| `front_emu.py` | serveur copié et amélioré |
| `gen/`, `proto/` | schémas et code généré, copiés |
| `replays/` | replays témoins, copiés |
| `replay_dec.py` | décodage des replays |
| `selftest.py`, `test_patches.py`, `test_gamedata.py` | tests existants |
| `test_ameliorations.py` | tests des améliorations |
| `smoke_lan.py` | test LAN, mode externe corrigé |
| `front_emu.log` | journal de la copie (tests + live) |
| `stdout_copie.log`, `stderr_copie.log` | sorties du lancement de test |

## 12. Précautions

- Ne pas lancer la copie sur `10148` pendant que l'original tourne.
- Ne pas exposer `--status-port` sur une interface publique.
- Ne pas descendre `--workers` sous le nombre de flux attendus : un flux bidi
  occupe un thread pendant toute sa durée. Pour quatre clients 2v2, il faut au
  moins 12 threads, et davantage avec spectateurs et reconnexions.
- Ne pas lancer le probe `--attach` sur un serveur de production : il ajoute
  des `FrontConnection` volontairement maintenues.
- Ne pas copier le journal complet dans un document : il contient le ticket
  Steam.
- Ne pas modifier l'original pour « synchroniser » la copie sans sauvegarde.
