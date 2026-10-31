# 03 — Transport gRPC

**Rôle** : décrire le transport réel entre le client retail et le serveur :
canal, HTTP/2, framing, métadonnées, cycle de vie et erreurs. C'est la couche
qu'il faut reproduire avant même de parler protocole applicatif.

**Preuves** : `disasm_connect_service.txt`, `disasm_insecure.txt`,
`disasm_newgrpc.txt`, `disasm_rgameconsts_server.txt`,
`h2_dumps/message_stream1_1762139430672.bin`, chaîne de version
`grpc_csharp_ext.dll`.

**Renvois** : [`04_contrats_front.md`](04_contrats_front.md),
[`05_contrats_game_et_discovery.md`](05_contrats_game_et_discovery.md),
[`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Pile utilisée

| Élément | Valeur | Preuve |
|---|---|---|
| Bibliothèque managée | `Grpc.Core` (API `Channel`, `AsyncDuplexStreamingCall`) | types dans `GameAssembly.dll` |
| Pont natif | `grpc_csharp_ext.dll` | plugin x86_64 |
| Version gRPC core | `17.0.0` | chaîne `17.0.0` dans la DLL |
| HTTP/2 | oui, géré par gRPC core | protocole gRPC |
| TLS | **non** | `ChannelCredentials.Insecure` |
| Compression de message | non configurée | pas de `ChannelOption`, trame observée non compressée |

Le client n'utilise pas `HttpClient`, `SocketsHttpHandler` ni `Grpc.Net.Client`.
C'est l'ancien `Grpc.Core` avec son extension native. Un serveur qui veut être
compatible doit parler HTTP/2 gRPCstandard, pas gRPC-Web.

---

## 2. Création du canal

### 2.1 Code reconstitué

```csharp
string target = address + ":" + port;
Channel channel = new Channel(
    target,
    ChannelCredentials.Insecure,
    null);                       // aucune ChannelOption
FrontService.FrontServiceClient client =
    new FrontService.FrontServiceClient(channel);
AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer> call =
    client.FrontConnection(metadata);
```

### 2.2 Preuves

`ServiceIntegration<T>.ConnectToService` (`0x18256DA30` front,
`0x1825706D0` jeu) :

```text
0x18256DBEC: call 0x1831CBD30   Channel(String, ChannelCredentials,
                                        IEnumerable<ChannelOption>)
```

Avant l'appel :

- `0x18256DBC4: call 0x182583780` — même corps que
  `ChannelCredentials.get_Insecure` (`0x1831C6630`) ;
- `xor r9d, r9d` puis `mov qword ptr [rsp+0x20], r12` (zéro) : le troisième
  argument `options` est `null` ;
- la cible vient de `String.Concat(address, ":", port)`.

Il n'y a **aucun** `ChannelOption` : pas de `grpc.keepalive_time_ms`, pas de
`grpc.max_receive_message_length`, pas de `grpc.ssl_target_name_override`, pas
de `grpc.default_authority`.

### 2.3 Conséquences

- Le schéma `http://` ou `https://` ne doit **pas** être inclus dans la cible.
  Le client passe `host:port` brut.
- Une adresse IPv6 littérale doit être brackettée (`[::1]:10148`) ; sinon la
  concaténation produit une cible invalide. Ce cas n'a pas été testé.
- Le `:authority` HTTP/2 envoyé par gRPC core est dérivé de la cible. Un
  serveur derrière un proxy doit accepter l'autorité `host:port`.
- Le client ne vérifie aucun certificat : il n'y a pas de TLS.

---

## 3. HTTP/2 et h2c

### 3.1 Mode de connexion

Avec `ChannelCredentials.Insecure`, gRPC core ouvre une connexion TCP et parle
HTTP/2 **directement**, sans `Upgrade: h2c` ni préambule HTTP/1.1. C'est le
mode « prior knowledge » de HTTP/2. Un serveur qui n'accepte que HTTP/1.1 ou
gRPC-Web ne fonctionnera pas.

Cette affirmation est une propriété standard de gRPC core ; elle n'a pas été
vérifiée par une capture d'en-têtes retail. Les captures disponibles
(`h2_dumps`) ne contiennent que le payload applicatif, pas les trames HTTP/2.

### 3.2 Requête attendue

Pour le front :

```http
:method: POST
:scheme: http
:path: /front_pb.FrontService/FrontConnection
:authority: <address>:<port>
content-type: application/grpc
te: trailers
grpc-accept-encoding: identity, deflate, gzip
user-agent: grpc-csharp/...
unified-build-version: 1.0.0
```

Pour le jeu :

```http
:path: /game_pb.GameService/GameConnection
```

Les en-têtes `content-type`, `te`, `grpc-accept-encoding` et `user-agent` sont
produits par gRPC core. Seul `unified-build-version` est ajouté par le code du
jeu. Les valeurs exactes de `user-agent` et l'ordre des en-têtes n'ont pas été
capturés.

### 3.3 Métadonnée `unified-build-version`

`FrontServerIntegration.NewGrpcConnection` (`0x183E34550`) et
`GameServerIntegration.NewGrpcConnection` (`0x183E4CC90`) :

```text
metadata = new Metadata()
key      = RGameConsts.Server.UnifiedBuildVersionHeader
value    = CommonPbExtensions.ToSemVerString(clientConfig.UnifiedBuildVersion)
metadata.Add(key, value)
call     = client.FrontConnection(metadata)   // ou GameConnection
```

`RGameConsts+Server..cctor` (`0x18379B440`) contient la chaîne
`unified-build-version`. `ToSemVerString` (`0x183DA6410`) produit
`major.minor.patch` ; pour `{ major: 1 }`, la valeur est `1.0.0`.

Un serveur peut :

- ignorer l'en-tête (FrontEmu le fait) ;
- le journaliser ;
- le rejeter si la version ne correspond pas à celle attendue.

Il ne doit pas supposer qu'il est toujours présent : un client patché ou un
outil de test peut l'omettre.

---

## 4. Framing des messages

### 4.1 Format

Chaque message d'un flux gRPC est précédé de 5 octets :

```text
+--------+---------------------------+
| flag   | longueur big-endian (u32) |
| 1 octet| 4 octets                  |
+--------+---------------------------+
| payload protobuf de N octets      |
+-----------------------------------+
```

- `flag = 0` : message non compressé ;
- `flag = 1` : message compressé avec l'algorithme annoncé dans
  `grpc-encoding` ;
- la longueur ne comprend que le payload, pas les 5 octets.

### 4.2 Exemple réel

Première trame de `h2_dumps` :

```text
00 00 00 00 E3 ...
│  └──────┬──┘
│         └─ 0x000000E3 = 227 octets
└─ non compressé
```

Payload de 227 octets :

```text
62 E0 01                  FrontServerConsumer.steam_login_request (champ 12)
0A DB 01                  SteamLoginRequest.steam_login_request_data (champ 1)
0A 0A 08 80 98 F9 92 ...  player_handle.steam_id
...
12 00                     dev_login_data vide
```

La trame complète fait 232 octets (5 + 227). Le décodage complet est dans
[`preuves/2026-10-31/frame_login_debug.txt`](preuves/2026-10-31/frame_login_debug.txt).

### 4.3 Taille maximale

Sans `ChannelOption`, gRPC core applique ses valeurs par défaut, dont une
limite de réception de **4 Mio** par message. C'est une valeur par défaut de
gRPC core, pas une valeur observée dans ce build. Le `GameData` compressé de
FrontEmu fait quelques centaines de Kio, donc la limite n'est pas atteinte en
pratique. Un serveur qui enverrait un `GameData` plus gros devrait soit
configurer la limite côté client (impossible sans patch), soit compresser
davantage, soit découper.

### 4.4 Compression applicative

Ne pas confondre :

- la compression **de transport** gRPC (`grpc-encoding`, flag de trame) : non
  utilisée ici ;
- la compression **applicative** dans un champ `bytes` : `JoinedGame.game_data_encoded`
  est un `GameData` protobuf compressé en **gzip** ;
- le champ `InputActionsEncoded.input_actions` : dans le flux de frames, il
  contient un `InputActions` protobuf **brut**, pas du gzip. Voir
  [`05_contrats_game_et_discovery.md`](05_contrats_game_et_discovery.md).

---

## 5. Cycle de vie d'un flux

### 5.1 Ouverture

```text
Channel (état IDLE)
  └─ premier appel → CONNECTING → READY
       └─ FrontConnection(metadata) → flux ouvert
```

Le flux reste ouvert tant que le client ou le serveur ne le ferme pas. Il n'y a
pas de deadline : `NewGrpcConnection` ne construit qu'un `Metadata`, pas un
`CallOptions` avec `deadline`. Le client ne coupe pas le flux après un temps
donné.

### 5.2 Envoi

Les messages applicatifs sont mis dans des files :

- `_queuedOutgoingLoginMessages` pour le login ;
- `_queuedOutgoingPriorityMessages` pour les messages prioritaires ;
- `_queuedOutgoingMessages` pour le reste.

Un task de dispatch les écrit dans `call.RequestStream`. L'ordre relatif de
chaque file est conservé ; l'ordre entre files dépend de la priorité.

### 5.3 Réception

`ProcessResponseStreamAsync` lit `call.ResponseStream` et pousse dans :

- `_queuedIncomingLoginMessages` pendant le login ;
- `_queuedIncomingMessages` ensuite ;
- `_delayedProcessingIncomingMessages` pour les messages qui doivent attendre
  une condition.

Un serveur peut envoyer plusieurs messages à la suite sans attendre de
réponse. Le client les traite dans l'ordre de réception.

### 5.4 Fermeture

Une fermeture peut venir :

- du serveur (fin de flux, `grpc-status` non OK) ;
- du client (`CompleteAsync`, arrêt du jeu) ;
- du réseau (timeout TCP, erreur HTTP/2).

Le client expose `OnConnectionLost` et `ConnectionStatus`. Il ne reconnecte pas
forcément automatiquement au niveau applicatif : `ConnectToService` peut être
rappelé, mais la politique exacte de retry/backoff n'est pas prouvée.

---

## 6. Erreurs

### 6.1 Deux niveaux

| Niveau | Mécanisme | Exemple |
|---|---|---|
| transport | `grpc-status` / `grpc-message` | `UNAVAILABLE`, `DEADLINE_EXCEEDED` |
| applicatif | `common_pb.Error` dans l'enveloppe | `ERROR_TIMEOUT`, `ERROR_DUPLICATE_LOGIN` |

`FrontClientConsumer.error` (champ 2) et `GameClientConsumer.error` (champ 2)
permettent au serveur de signaler une erreur sans fermer le flux.

### 6.2 Codes applicatifs

`common_errors_pb.proto` :

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `ERROR_OK` | succès |
| 1 | `ERROR_TIMEOUT` | délai dépassé |
| 2 | `ERROR_GENERAL_FAILURE` | échec générique |
| 3 | `ERROR_BACKOFF` | demander un backoff |
| 4 | `ERROR_UNDER_MAINTENANCE` | maintenance |
| 5 | `ERROR_SERVICE_DRAINING` | service en drainage |
| 6 | `ERROR_DATA_LOCKED` | données verrouillées |
| 7 | `ERROR_CONNECTION_IDLE` | connexion inactive |
| 8 | `ERROR_DUPLICATE_LOGIN` | login en double |

### 6.3 Bonnes pratiques serveur

- Toujours envoyer `message_context` avec l'`id` du message client quand il
  existe ; le client s'en sert pour corréler.
- Répondre `ERROR_*` dans l'enveloppe plutôt que fermer le flux pour une erreur
  métier.
- Fermer le flux avec un `grpc-status` propre pour une erreur de transport.
- Ne pas envoyer de message avant que le client ait ouvert le flux ; le premier
  message attendu est `steam_login_request`.
- Journaliser `unified-build-version`, le build client et l'API jeu pour
  diagnostiquer les incompatibilités.

---

## 7. TLS : pourquoi le retail ne peut pas l'utiliser directement

Le client appelle `ChannelCredentials.Insecure`. Il n'y a :

- aucun `SslCredentials` ;
- aucun certificat ;
- aucune vérification de nom ;
- aucun `ChannelOption` pour forcer TLS.

Un serveur TLS seul ne peut donc pas remplacer le front retail : le client
ouvrirait une connexion TCP en clair vers un port TLS et échouerait pendant le
handshake HTTP/2.

Trois options :

1. **Terminaison locale** : un proxy sur la machine du client accepte le h2c
   sur `127.0.0.1:10148` et relaie en TLS vers le serveur. Le client reste en
   clair localement ; un attaquant local peut toujours lire le trafic.
2. **Patch client** : remplacer `ChannelCredentials.Insecure` par
   `SslCredentials` et ajouter la validation du certificat. Cela modifie le
   binaire et casse la compatibilité avec le build non patché.
3. **Réseau de confiance** : garder le clair sur un LAN isolé ou un VPN, et
   ajouter l'authentification au niveau applicatif (ticket Steam, jetons).

Voir [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md)
et [`08_recettes_implementation.md`](08_recettes_implementation.md).

---

## 8. Tester le transport sans le jeu

### 8.1 `grpcurl`

`grpcurl` peut appeler des RPC unaires et certains flux, mais :

- le serveur FrontEmu n'active pas la réflexion de serveur ;
- les méthodes sont des flux bidi, ce que `grpcurl` ne pilote pas facilement ;
- il faut fournir les `.proto` et les imports.

Exemple de vérification de disponibilité :

```powershell
grpcurl -plaintext -import-path "E:\Battle Aces (Beta)\work\serveur\frontemu\proto" `
  -proto front_pb.proto 127.0.0.1:10148 list
```

Sans réflexion, `list` peut échouer ; ce n'est pas une preuve que le serveur est
mort.

### 8.2 Client Python généré

Le dépôt fournit déjà un test de flux bidi :

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 livetest.py
```

### 8.3 `openssl s_client`

Inutile : le transport est en clair. Utiliser plutôt `openssl s_client` pour
vérifier un futur serveur TLS, pas le retail.

---

## 9. Limites

- Les en-têtes HTTP/2 exacts du retail n'ont pas été capturés ; les valeurs
  `user-agent`, `grpc-accept-encoding` et l'ordre des pseudo-en-têtes sont
  standard mais non observés.
- La valeur `1.0.0` de `unified-build-version` est prouvée par le code, pas par
  une capture.
- Les valeurs par défaut de keepalive et de taille maximale sont celles de gRPC
  core `17.0.0` ; elles n'ont pas été mesurées sur ce build.
- La politique de reconnexion applicative n'est pas prouvée.
- Le comportement d'un proxy HTTP/2 intermédiaire (autorité, upgrade) n'a pas
  été testé.
