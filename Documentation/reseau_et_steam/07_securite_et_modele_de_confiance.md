# 07 — Sécurité et modèle de confiance

**Rôle** : décrire le modèle de confiance réel du build retail, les menaces
qui en découlent et les exigences d'un serveur plus sécurisé. Cette fiche ne
promet pas une sécurité que le client ne peut pas fournir : elle distingue ce
qui se règle côté serveur, ce qui exige un proxy local et ce qui exige un patch
du client.

**Preuves** : `disasm_connect_service.txt`, `disasm_insecure.txt`,
`disasm_front_ctor_login.txt`, `frontconfig-client.toml`,
`serveur/analysis/STEAM_MATCHMAKING_FR.md`,
`relay/docs/SECURITE_FR.md`, tests réels du 26/10/2026.

**Renvois** : [`03_transport_grpc.md`](03_transport_grpc.md),
[`06_steam_et_relais.md`](06_steam_et_relais.md),
[`08_recettes_implementation.md`](08_recettes_implementation.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Propriétés prouvées du client retail

| Propriété | Preuve | Conséquence |
|---|---|---|
| transport en clair | `ChannelCredentials.Insecure` dans `ConnectToService` | tout le trafic est lisible et modifiable sur le chemin |
| aucune authentification du serveur | pas de `SslCredentials`, pas de certificat, pas de pin | le client ne peut pas distinguer un vrai front d'un imposteur |
| aucune `ChannelOption` | troisième argument `null` | pas de keepalive, limite ou autorité configurable côté client |
| identité déclarative | `SteamLoginRequestData.player_handle.steam_id` envoyé par le client | le serveur ne peut pas croire le `steam_id` sans ticket |
| ticket optionnel | `steam_auth_ticket` absent en debug | un client peut se présenter sans ticket |
| chemin debug automatique | `SteamClient.initialized == false` → `BuildDebugLogin` | couper Steam fait basculer le client en login sans preuve |
| clés TOML inertes | `bypass_steam_auth`, `skip_version_check`, `dev_mode` absentes du fichier livré et non référencées | elles ne durcissent ni ne désactivent rien |
| pas de TLS côté serveur | le client n'envoie pas de ClientHello | un serveur TLS seul est injoignable |
| un seul flux applicatif | `FrontConnection` / `GameConnection` | toute l'autorisation passe par l'état de session, pas par des routes |

---

## 2. Modèle de menace

### 2.1 Actifs

- identité Steam et session de jeu ;
- profil, progression, decks, cosmétiques ;
- intégrité de la partie (résultat, classement) ;
- disponibilité du front et du service de jeu ;
- données des autres joueurs (amis, présence, invitations).

### 2.2 Adversaires

| Adversaire | Capacité | Objectif |
|---|---|---|
| voisin de LAN | sniff, modifier, rejouer le trafic | usurper une identité, gagner une partie |
| serveur imposteur | répondre à `-frontoverride` | voler le ticket, servir un faux profil |
| client modifié | envoyer n'importe quel protobuf | tricher, dupliquer des ressources |
| client sans Steam | prendre le chemin debug | entrer sans ticket |
| attaquant réseau | couper, ralentir, flooder | déni de service |
| insider | accès au serveur | lire les tickets, modifier les résultats |

### 2.3 Ce que le client ne protège pas

Le client retail n'a **aucune** racine de confiance serveur. Il ne peut pas :

- vérifier qu'il parle au vrai front ;
- vérifier qu'un `GameData` vient du serveur légitime ;
- empêcher un opérateur local de lire le ticket ;
- empêcher un patch de `ChannelCredentials`.

Toute sécurité qui dépend de la bonne foi du client est contournable.

---

## 3. Scénarios d'attaque

### 3.1 Usurpation d'identité

```text
client → serveur : steam_login_request { player_handle.steam_id = <victime>, pas de ticket }
```

Sans validation, le serveur crée une session au nom de la victime. C'est
exactement ce que fait le chemin debug avec `76561198000000000`.

**Défense** : exiger un ticket non vide et le valider ; refuser le chemin
debug en production.

### 3.2 Rejeu de ticket

Un ticket observé sur le réseau peut être rejoué. La signature Valve reste
valide ; seule la liaison à la session et la durée de vie limitent l'abus.

**Défense** : valider une fois, lier le ticket à une session serveur, refuser
un second login avec le même ticket tant que la session est active, expirer
les sessions.

### 3.3 Serveur imposteur

Le client se connecte à l'adresse passée par `-frontoverride` sans vérifier
qui répond. Un attaquant qui contrôle cette adresse reçoit le ticket.

**Défense** : TLS terminé localement par un proxy de confiance, ou patch du
client ; ne jamais passer un ticket à un serveur non authentifié.

### 3.4 Downgrade vers le debug

Si Steam n'est pas initialisé, le client envoie un login sans ticket. Un
attaquant local peut provoquer ce chemin (Steam fermé, DLL remplacée).

**Défense** : le serveur doit refuser les logins sans ticket, quel que soit le
chemin emprunté par le client.

### 3.5 Triche en lockstep

La simulation tourne chez le client. Même avec des entrées validées, un client
modifié peut :

- lire des informations cachées (fog of war, positions) ;
- envoyer des actions impossibles ;
- modifier sa simulation locale et produire un résultat différent.

**Défense** : simulation autoritaire côté serveur, ou acceptation explicite que
le mode n'est pas compétitif. La validation des entrées ne suffit pas.

### 3.6 Déni de service

Le protocole n'a pas de limite de débit applicative. Un client peut envoyer
des messages volumineux ou de nombreuses trames.

**Défense** : limite de taille par message, quota par session, timeout
d'inactivité, limite de frames par seconde, fermeture propre.

### 3.7 Altération du `GameData`

Le client accepte le `GameData` du serveur. Un attaquant qui contrôle le
serveur peut modifier la carte, les unités ou les règles.

**Défense** : authentifier le serveur (TLS), signer le `GameData` si un canal
non sûr est utilisé, vérifier son hash côté client — impossible sans patch.

---

## 4. Ce que le serveur peut corriger seul

| Problème | Correction serveur | Limite |
|---|---|---|
| identité déclarative | valider le ticket Steam | dépend de l'App ID et de la clé éditeur |
| ticket absent | refuser le login | le chemin debug reste possible côté client |
| rejeu | session + expiration | pas de nonce signé côté client |
| autorisation | lier chaque message à la session | le client peut quand même mentir sur son identité |
| débit | quotas et timeouts | ne protège pas la bande passante réseau |
| intégrité de partie | checksums, journal | ne empêche pas la triche locale |
| fuite de ticket | ne pas journaliser le ticket | le client l'envoie en clair sur le réseau |

Le serveur **ne peut pas** :

- empêcher un client de parler à un autre serveur ;
- forcer le client à vérifier un certificat ;
- empêcher un patch local ;
- garantir la confidentialité du ticket sur le segment réseau.

---

## 5. Terminaison TLS et patch client

### 5.1 Option A — proxy local

```text
Battle Aces.exe
  └─ h2c 127.0.0.1:10148
       └─ proxy local (stunnel, nginx, Envoy, HAProxy)
            └─ TLS vers le serveur distant
```

Avantages :

- aucun patch du client ;
- le serveur distant n'expose que TLS ;
- certificat vérifié par le proxy.

Inconvénients :

- le tronçon local reste en clair : un malware local lit le ticket ;
- il faut distribuer et configurer le proxy ;
- l'adresse `-frontoverride` doit pointer vers le proxy.

Le proxy doit parler HTTP/2 de bout en bout (h2c entrant, h2 sortant) et
transmettre les trailers gRPC. Un proxy HTTP/1.1 ne suffit pas.

### 5.2 Option B — patch du client

Remplacer `ChannelCredentials.Insecure` par `SslCredentials` et ajouter une
validation de certificat. Cela suppose :

- localiser l'appel dans `GameAssembly.dll` ;
- patcher le binaire ou injecter une DLL ;
- maintenir le patch à chaque build ;
- accepter que les clients non patchés ne puissent plus se connecter.

C'est la seule option qui protège le ticket de bout en bout.

### 5.3 Option C — réseau de confiance

Garder le clair sur un LAN isolé ou un VPN (WireGuard, Tailscale) et ajouter
l'authentification applicative. C'est acceptable pour un serveur privé entre
amis, pas pour Internet.

### 5.4 Ce qu'il ne faut pas faire

- exposer un front en clair sur Internet ;
- accepter un ticket sans le valider ;
- journaliser le ticket en clair ;
- utiliser `bypass_steam_auth = true` comme s'il s'agissait d'une option
  serveur ;
- croire que le shim `steam_api64.dll` apporte une sécurité : il ne fait que
  forcer un App ID et fusionner des amis.

---

## 6. Validation du ticket : conception

### 6.1 Appel

```python
import requests

def validate_ticket(ticket: bytes, appid: int, publisher_key: str) -> dict:
    r = requests.get(
        "https://api.steampowered.com/ISteamUserAuth/AuthenticateUserTicket/v1/",
        params={
            "key": publisher_key,
            "appid": appid,
            "ticket": ticket.hex(),
        },
        timeout=10,
    )
    r.raise_for_status()
    return r.json()["response"]["params"]
```

### 6.2 Contrôles

| Contrôle | Règle |
|---|---|
| présence | ticket non vide |
| résultat | `result == "OK"` |
| App ID | identique à celui attendu par le serveur |
| identité | `steamid` == `player_handle.steam_id` |
| propriétaire | `ownersteamid` accepté selon la politique (partage familial) |
| bannissement | refuser `vacbanned` ou `publisherbanned` si requis |
| session | un ticket = une session active |
| expiration | purge après la durée de vie du ticket |

### 6.3 App ID

- ticket `480` → validation possible uniquement comme Spacewar ;
- ticket `2820350` → validation comme Battle Aces, si le compte possède le jeu
  et si le serveur a une clé éditeur pour cet App ID ;
- un serveur privé qui accepte `480` doit documenter qu'il ne prouve **pas**
  la possession de Battle Aces.

### 6.4 Ce qu'il faut stocker

- identité Steam validée ;
- date de validation ;
- identifiant de session ;
- résultat des drapeaux de bannissement ;
- **pas** le ticket brut dans les journaux.

### 6.5 Erreurs

| Situation | Réponse |
|---|---|
| ticket absent | `error` + `ERROR_GENERAL_FAILURE`, pas de session |
| ticket invalide | idem, journaliser l'identité déclarée |
| ticket déjà utilisé | `ERROR_DUPLICATE_LOGIN` |
| App ID incorrect | refus explicite |
| Steam indisponible | `ERROR_BACKOFF` ou `ERROR_TIMEOUT` |

---

## 7. Autorisation par session

### 7.1 Modèle

```text
session front
  ├─ steam_id validé
  ├─ front_session_handle.session_id
  ├─ front_handle.handle
  └─ état : login, menu, file, partie

session jeu
  ├─ front_session_handle (référence)
  ├─ player_handle (référence)
  ├─ game_handle
  └─ état : connecté, prêt, en simulation
```

Chaque message doit être vérifié contre la session :

- `connect_request` : la session front existe et n'est pas expirée ;
- `join_game` : le `game_handle` correspond à une partie allouée à ce joueur ;
- `player_input` : le joueur participe à cette partie et la frame est plausible ;
- `end_of_game_request` : le joueur est participant, le résultat n'est pas déjà
  enregistré.

### 7.2 Ce qu'il ne faut pas faire

- faire confiance à `player_handle` dans chaque message ;
- accepter un `front_handle` arbitraire ;
- autoriser un `game_handle` deviné ;
- accepter des messages après la fin de la partie ;
- réutiliser une session après déconnexion.

---

## 8. Validation des entrées de jeu

| Entrée | Risque | Contrôle |
|---|---|---|
| `PlayerInput.actions` | actions impossibles, flood | types autorisés, quota par frame, taille max |
| `game_frame` | saut, retour arrière | monotonie, fenêtre maximale |
| `debug_system_checksums` | faux checksums | comparer au checksum de référence |
| `ConnectRequest.ai_player_conn_info` | hôte IA non autorisé | vérifier le joueur hôte |
| `GameData` | triche si client le fournit | ne jamais accepter un `GameData` client |
| `create_game_request` | partie non autorisée | vérifier le mode, la région, le deck |
| `end_of_game_request` | résultat forgé | recouper avec l'état serveur |

Le serveur doit aussi limiter :

- la taille de chaque message gRPC ;
- le nombre de messages par seconde ;
- le nombre de parties simultanées par identité ;
- la durée d'une partie ;
- le nombre de reconnexions.

---

## 9. Journalisation et forensic

À journaliser :

- identité Steam validée (pas le ticket) ;
- résultat de la validation ;
- adresse et port de connexion ;
- `unified-build-version`, build client, API front/jeu ;
- `game_handle`, `player_handle` ;
- frames, checksums, mismatches ;
- erreurs applicatives et fermetures de flux.

À ne pas journaliser :

- ticket brut ;
- clé éditeur ;
- jetons de session complets ;
- données personnelles inutiles.

---

## 10. Exigences minimales d'un serveur sécurisé

### 10.1 Réseau

- [ ] TLS de bout en bout, ou proxy local + TLS vers le serveur ;
- [ ] certificat valide et vérifié ;
- [ ] ports non exposés inutilement ;
- [ ] pare-feu et limitation de débit.

### 10.2 Authentification

- [ ] ticket Steam obligatoire ;
- [ ] validation `AuthenticateUserTicket` ;
- [ ] identité liée à la session ;
- [ ] refus du chemin debug ;
- [ ] expiration et révocation des sessions.

### 10.3 Autorisation

- [ ] chaque message vérifié contre la session ;
- [ ] `game_handle` et `player_handle` non falsifiables ;
- [ ] quota par identité ;
- [ ] refus des messages hors séquence.

### 10.4 Intégrité

- [ ] `GameData` généré côté serveur ;
- [ ] checksums conservés ;
- [ ] résultats recoupés ;
- [ ] journal d'audit.

### 10.5 Exploitation

- [ ] secrets hors dépôt ;
- [ ] rotation de la clé éditeur ;
- [ ] supervision ;
- [ ] sauvegardes ;
- [ ] procédure d'incident.

---

## 11. Risques résiduels

| Risque | Statut |
|---|---|
| lecture du ticket sur le segment local | non éliminable sans patch client |
| client patché pour ignorer la validation | non détectable côté serveur |
| triche dans la simulation locale | non éliminable sans serveur autoritaire |
| App ID 480 non représentatif | accepté pour les tests uniquement |
| shim Steam non signé | dépend de la chaîne de distribution |
| proxy local compromis | hors périmètre du serveur |
| attaque par déni de service réseau | atténuée, pas éliminée |

---

## 12. Conclusion

Le build retail est conçu pour un réseau de confiance : transport en clair,
identité déclarative, aucune authentification serveur. Un serveur plus
sécurisé doit donc :

1. **valider le ticket Steam** et refuser le debug ;
2. **lier chaque message à une session** autorisée ;
3. **terminer TLS localement** ou patcher le client ;
4. **valider les entrées** et limiter le débit ;
5. **assumer la triche locale** tant que la simulation reste chez le client.

Ces mesures améliorent fortement la résistance aux usurpations et aux serveurs
imposteurs, mais ne transforment pas un client non authentifiant en client
sécurisé.
