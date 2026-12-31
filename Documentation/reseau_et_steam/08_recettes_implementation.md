# 08 — Recettes d'implémentation

**Rôle** : fournir des recettes directement réutilisables pour parser les
trames, démarrer un front minimal, ouvrir une partie, tester avec `grpcurl`,
terminer TLS et valider un ticket Steam. Les extraits supposent les modules
générés de `serveur/frontemu/gen/`.

**Preuves** : `serveur/frontemu/livetest.py`, `serveur/frontemu/selftest.py`,
`serveur/frontemu/front_emu.py`, `h2_dumps`, tests du 26/10/2026.

**Renvois** : [`03_transport_grpc.md`](03_transport_grpc.md),
[`04_contrats_front.md`](04_contrats_front.md),
[`05_contrats_game_et_discovery.md`](05_contrats_game_et_discovery.md),
[`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Préparer l'environnement Python

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 -m pip install "grpcio>=1.84" "protobuf>=6" requests
```

Les modules générés sont dans `gen/`. Il faut l'ajouter au `sys.path` :

```python
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "gen"))

import grpc
import front_pb_pb2
import front_pb_pb2_grpc
import game_pb_pb2
import game_pb_pb2_grpc
import common_pb_pb2
import common_data_pb2
import common_game_pb2
```

Vérification :

```powershell
py -3.11 -c "import sys; sys.path.insert(0,'gen'); import front_pb_pb2, game_pb_pb2; print('ok')"
```

---

## 2. Parser et encoder une trame gRPC

### 2.1 Format

```text
+--------+---------------------------+
| flag   | longueur big-endian u32   |
| 1 octet| 4 octets                  |
+--------+---------------------------+
| payload protobuf de N octets      |
+-----------------------------------+
```

### 2.2 Parseur

```python
import struct

def iter_grpc_frames(stream):
    """Lit des trames length-prefixed depuis un flux binaire."""
    while True:
        header = stream.read(5)
        if not header:
            return
        if len(header) < 5:
            raise ValueError("en-tête de trame incomplet")
        flag = header[0]
        length = struct.unpack(">I", header[1:5])[0]
        payload = stream.read(length)
        if len(payload) != length:
            raise ValueError("payload incomplet")
        yield flag, payload


def encode_grpc_frame(payload: bytes, compressed: bool = False) -> bytes:
    return bytes([1 if compressed else 0]) + struct.pack(">I", len(payload)) + payload
```

### 2.3 Lire les captures `h2_dumps`

```python
import io, sys, os
sys.path.insert(0, os.path.join(os.getcwd(), "gen"))
import front_pb_pb2
from google.protobuf.json_format import MessageToJson

path = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\h2_dumps\message_stream1_1762139430672.bin"
with open(path, "rb") as f:
    for flag, payload in iter_grpc_frames(io.BytesIO(f.read())):
        msg = front_pb_pb2.FrontServerConsumer.FromString(payload)
        print("flag =", flag, "taille =", len(payload))
        print(MessageToJson(msg, indent=2, ensure_ascii=False))
```

Attendu : `flag = 0`, `taille = 227`, `steamLoginRequest` avec
`playerHandle.steamId = 76561198000000000` et **aucun** `steamAuthTicket`.

### 2.4 Piège

Ne pas confondre la longueur du payload (227) avec la taille du fichier (232).
Le préfixe de 5 octets n'est pas inclus.

---

## 3. Front minimal

### 3.1 Squelette

```python
import queue, threading
import grpc
import front_pb_pb2 as fpb
import front_pb_pb2_grpc as fgrpc
import common_pb_pb2 as cpb
import common_data_pb2 as cdpb

class FrontService(fgrpc.FrontServiceServicer):
    def FrontConnection(self, request_iterator, context):
        out = queue.Queue()

        def sender():
            while True:
                msg = out.get()
                if msg is None:
                    return
                yield msg

        # Le client attend un flux bidi : on renvoie un itérateur alimenté
        # par une file, pas une liste.
        threading.Thread(target=self._reader, args=(request_iterator, out), daemon=True).start()
        yield from sender()

    def _reader(self, requests, out):
        for req in requests:
            ctx = cpb.MessageContext()
            if req.HasField("message_context"):
                ctx.CopyFrom(req.message_context)

            if req.HasField("steam_login_request"):
                data = req.steam_login_request.steam_login_request_data
                out.put(fpb.FrontClientConsumer(
                    message_context=ctx,
                    login_response=self._login_response(data),
                ))
                out.put(fpb.FrontClientConsumer(
                    message_context=ctx,
                    version_response=fpb.ClientCheckVersionResponse(
                        front_version_response=cpb.VersionResponse(
                            api_version_ok=True,
                            build_version_ok=True,
                            server_api_version=cpb.VersionConfig(major=1),
                        )
                    ),
                ))
                out.put(fpb.FrontClientConsumer(
                    message_context=ctx,
                    debug_info_update=fpb.DebugInfoUpdateNotification(
                        connected_client_count=1,
                    ),
                ))

            elif req.HasField("get_game_versions"):
                out.put(fpb.FrontClientConsumer(
                    message_context=ctx,
                    get_game_versions_response=fpb.GetGameVersionsResponse(
                        game_versions=[cpb.VersionConfig(major=32)],
                    ),
                ))

    def _login_response(self, data):
        lr = fpb.LoginResponse()
        # Remplir profile_data, front_handle, front_session_handle…
        # Voir 04_contrats_front.md §5.
        return lr


def serve(port=10148):
    server = grpc.server(
        __import__("concurrent.futures").futures.ThreadPoolExecutor(max_workers=16),
        options=[
            ("grpc.max_receive_message_length", 8 * 1024 * 1024),
            ("grpc.max_send_message_length", 8 * 1024 * 1024),
        ],
    )
    fgrpc.add_FrontServiceServicer_to_server(FrontService(), server)
    server.add_insecure_port(f"0.0.0.0:{port}")
    server.start()
    print("front sur", port)
    server.wait_for_termination()
```

### 3.2 Points importants

- `FrontConnection` est un **stream-stream** : la fonction doit renvoyer un
  itérateur, pas un message unique.
- Le serveur peut envoyer plusieurs messages d'affilée sans attendre.
- Toujours recopier `message_context.id`.
- Ne pas fermer le flux après `login_response` : le client envoie ensuite
  `get_game_versions`, `profile_request`, etc.
- Le serveur Python doit écouter en h2c (pas de TLS) pour le client retail.

### 3.3 Test sans le jeu

```python
import grpc
channel = grpc.insecure_channel("127.0.0.1:10148")
stub = fgrpc.FrontServiceStub(channel)
req = fpb.FrontServerConsumer()
req.steam_login_request.steam_login_request_data.player_handle.steam_id = 76561198000000000
req.steam_login_request.steam_login_request_data.player_name = "test"
responses = stub.FrontConnection(iter([req]))
for r in responses:
    print(r)
    break
```

Ou utiliser le test existant :

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 livetest.py
```

---

## 4. Service de jeu minimal

### 4.1 Squelette

```python
import gzip, queue, threading, time
import grpc
import game_pb_pb2 as gpb
import game_pb_pb2_grpc as ggrpc
import common_game_pb2 as cgpb

class GameService(ggrpc.GameServiceServicer):
    def __init__(self):
        self.sessions = []

    def GameConnection(self, request_iterator, context):
        session = Session()
        self.sessions.append(session)

        def sender():
            while True:
                msg = session.out.get()
                if msg is None:
                    return
                yield msg

        threading.Thread(target=self._reader, args=(request_iterator, session), daemon=True).start()
        yield from sender()

    def _reader(self, requests, session):
        for req in requests:
            if req.HasField("connect_request"):
                session.player = req.connect_request.player_handle
                session.out.put(gpb.GameClientConsumer(
                    connect_response=gpb.ConnectResponse(),
                ))

            elif req.HasField("join_game"):
                jg = gpb.JoinedGame()
                jg.game_handle.CopyFrom(req.join_game.game_handle)
                jg.player_handle.CopyFrom(session.player)
                jg.server_state = 0
                jg.game_data_encoded = gzip.compress(build_game_data().SerializeToString())
                session.out.put(gpb.GameClientConsumer(joined_game=jg))

            elif req.HasField("ready_to_play"):
                session.ready = True
                if all(s.ready for s in self.sessions):
                    self._start()

            elif req.HasField("player_input"):
                session.pending.extend(req.player_input.actions)
```

### 4.2 Boucle lockstep

```python
def frame_loop(sessions):
    frame = 0
    while True:
        ia = gpb.InputActions(
            game_frame=frame,
            debug_frames_per_second=20,
            debug_game_time_step_ms=50,
            debug_game_speed=1.0,
        )
        for s in sessions:
            if s.pending:
                byp = ia.player_input_actions.add()
                byp.player_handle.CopyFrom(s.player)
                byp.actions.extend(s.pending)
                s.pending.clear()
        raw = ia.SerializeToString()
        for s in sessions:
            s.out.put(gpb.GameClientConsumer(
                input_actions_encoded=gpb.InputActionsEncoded(input_actions=raw),
            ))
        frame += 1
        time.sleep(0.05)
```

### 4.3 `GameData`

Un `GameData` minimal doit contenir au moins :

- `game_config.global` non nul ;
- `game_config.map` avec une carte valide ;
- `game_config.entities` avec les entités référencées ;
- `game_config.armies` avec un joueur par armée ;
- `game_config.game_mode` cohérent.

Le plus simple est de partir d'un replay `.rep` existant, comme FrontEmu. Un
`GameData` construit à la main demandera beaucoup plus de travail.

---

## 5. Tester avec `grpcurl`

### 5.1 Installation

```powershell
winget install fullstorydev.grpcurl
```

### 5.2 Limites

- le serveur FrontEmu n'active pas la réflexion ;
- les méthodes sont des flux bidi, que `grpcurl` ne pilote pas comme un
  client interactif ;
- `grpcurl` reste utile pour vérifier qu'un port parle HTTP/2 et gRPC.

### 5.3 Vérification de disponibilité

```powershell
grpcurl -plaintext `
  -import-path "E:\Battle Aces (Beta)\work\serveur\frontemu\proto" `
  -proto front_pb.proto `
  127.0.0.1:10148 list
```

Sans réflexion, `list` peut échouer alors que le serveur fonctionne. Un échec
n'est pas une preuve de panne.

### 5.4 Test d'un flux avec un fichier de messages

```powershell
grpcurl -plaintext `
  -import-path proto -proto front_pb.proto `
  -d @ 127.0.0.1:10148 front_pb.FrontService/FrontConnection
```

Le flux attend un objet JSON par ligne ; `grpcurl` ferme souvent le flux trop
tôt. Pour un test sérieux, utiliser le client Python.

---

## 6. TLS sans patcher le client

### 6.1 Architecture

```text
Battle Aces.exe
  └─ h2c 127.0.0.1:10148
       └─ proxy local
            └─ TLS 443 vers le serveur
```

### 6.2 `stunnel`

`stunnel.conf` :

```ini
[ba-front]
client = yes
accept = 127.0.0.1:10148
connect = ba.example.com:443
verifyChain = yes
CAfile = C:\ProgramData\stunnel\certs\ca.pem
checkHost = ba.example.com
```

Le client vise `-frontoverride 127.0.0.1:10148`. Le proxy termine le clair
local et ouvre TLS vers le serveur.

### 6.3 `nginx`

```nginx
stream {
    upstream ba_front {
        server ba.example.com:443;
    }
    server {
        listen 127.0.0.1:10148;
        proxy_pass ba_front;
        proxy_ssl on;
        proxy_ssl_verify on;
        proxy_ssl_trusted_certificate /etc/ssl/certs/ca.pem;
        proxy_ssl_name ba.example.com;
    }
}
```

Ici `stream` fait du TCP brut : le TLS est initié par nginx vers l'amont,
mais le client parle h2c à nginx. Il faut que l'amont termine TLS et parle
gRPC ; un simple `proxy_pass` TCP convient si le serveur écoute en TLS.

### 6.4 `Envoy`

Envoy est préférable si l'on veut :

- terminer h2c côté client et TLS côté amont ;
- propager les trailers gRPC ;
- appliquer des limites de taille et de débit.

Un proxy HTTP/1.1 ne fonctionne pas : gRPC exige HTTP/2 de bout en bout.

### 6.5 Vérification

```powershell
# Le client doit voir le front
& "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe" `
  -frontoverride 127.0.0.1:10148

# Le serveur distant doit voir une connexion TLS
openssl s_client -connect ba.example.com:443 -alpn h2
```

---

## 7. Valider un ticket Steam

### 7.1 Handler

```python
import requests

PUBLISHER_KEY = os.environ["STEAM_PUBLISHER_KEY"]
EXPECTED_APPID = 480          # ou 2820350 si vous avez la licence

def validate_ticket(ticket: bytes) -> dict:
    if not ticket:
        raise ValueError("ticket absent")
    r = requests.get(
        "https://api.steampowered.com/ISteamUserAuth/AuthenticateUserTicket/v1/",
        params={
            "key": PUBLISHER_KEY,
            "appid": EXPECTED_APPID,
            "ticket": ticket.hex(),
        },
        timeout=10,
    )
    r.raise_for_status()
    body = r.json()["response"]
    params = body.get("params", {})
    if body.get("error"):
        raise ValueError(body["error"].get("errordesc", "validation refusée"))
    if params.get("result") != "OK":
        raise ValueError("ticket invalide")
    return params
```

### 7.2 Utilisation au login

```python
if req.HasField("steam_login_request"):
    data = req.steam_login_request.steam_login_request_data
    try:
        info = validate_ticket(data.steam_auth_ticket)
    except Exception as e:
        out.put(fpb.FrontClientConsumer(
            message_context=ctx,
            error=cpb.Error(error=cpb.ERROR_GENERAL_FAILURE),
        ))
        return
    if int(info["steamid"]) != data.player_handle.steam_id:
        out.put(fpb.FrontClientConsumer(
            message_context=ctx,
            error=cpb.Error(error=cpb.ERROR_GENERAL_FAILURE),
        ))
        return
```

### 7.3 Ce qu'il faut vérifier

- `result == "OK"` ;
- `steamid` == identité déclarée ;
- `appid` == App ID attendu ;
- `ownersteamid` accepté ou refusé selon la politique ;
- `vacbanned` / `publisherbanned` selon la politique ;
- ticket non déjà utilisé par une session active.

### 7.4 Ne pas journaliser le ticket

```python
log.info("login steam_id=%s ticket=%d octets", data.player_handle.steam_id,
         len(data.steam_auth_ticket))
```

Pas de `data.steam_auth_ticket.hex()` dans les logs.

---

## 8. Client C# de test

Si l'on préfère `Grpc.Core` côté test :

```csharp
using Grpc.Core;
using FrontPb;

var channel = new Channel("127.0.0.1:10148", ChannelCredentials.Insecure);
var client = new FrontService.FrontServiceClient(channel);

var metadata = new Metadata
{
    { "unified-build-version", "1.0.0" },
};

using var call = client.FrontConnection(metadata);

await call.RequestStream.WriteAsync(new FrontServerConsumer
{
    SteamLoginRequest = new SteamLoginRequest
    {
        SteamLoginRequestData = new SteamLoginRequestData
        {
            PlayerHandle = new PlayerHandle { SteamId = 76561198000000000 },
            PlayerName = "test",
        },
    },
});

while (await call.ResponseStream.MoveNext())
{
    Console.WriteLine(call.ResponseStream.Current);
}
```

Le client retail utilise exactement ce chemin : `ChannelCredentials.Insecure`,
`Metadata` avec `unified-build-version`, puis `FrontConnection`.

---

## 9. Tests de non-régression

### 9.1 Front

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 selftest.py
py -3.11 livetest.py
```

### 9.2 Partie

```powershell
py -3.11 smoke_lan.py
py -3.11 smoke_lobby_actions.py
py -3.11 smoke_lobby_capacity.py
```

### 9.3 Client réel

```powershell
& "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe" `
  -frontoverride 127.0.0.1:10148
```

Critères :

| Étape | Journal |
|---|---|
| connexion front | `Connecting to: ... Service: front` |
| login | `[Front] FinalizeLoginResponse Login successful!` |
| version | `Front API Version match successful` |
| menu | pas d'erreur `CosmeticItemTable` |
| partie | `Connecting to: ... Service: game` |
| simulation | unités animées, `game_started` |

---

## 10. Pièges de mise en œuvre

| Piège | Symptôme | Correctif |
|---|---|---|
| `yield` unique au lieu d'un itérateur | `TypeError` côté serveur | rendre une fonction génératrice |
| fermer le flux après le login | menu bloqué | garder le flux ouvert |
| oublier `message_context` | corrélation perdue | recopier l'`id` |
| envoyer du TLS au client | handshake échoué | h2c côté client |
| proxy HTTP/1.1 | `UNAVAILABLE` | HTTP/2 de bout en bout |
| `GameData` non gzippé | parsing impossible | `gzip.compress` |
| frames gzippées | `invalid wire type` | protobuf brut |
| `debug_game_speed` absent | animations figées | `1.0` |
| ticket dans les logs | fuite | journaliser la taille seulement |
| `bypass_steam_auth` attendu côté serveur | aucune effet | valider le ticket soi-même |
| mauvaise App ID | validation refusée | utiliser l'App ID du ticket |

---

## 11. Limites

- Les squelettes ci-dessus ne remplissent pas un `LoginResponse` complet : voir
  [`04_contrats_front.md`](04_contrats_front.md) §5.
- Le `GameData` minimal n'est pas fourni : il dépend de la carte et des entités.
- `grpcurl` ne remplace pas un client bidi pour tester le protocole.
- La terminaison TLS locale ne protège pas le tronçon local.
- La validation du ticket dépend de la clé éditeur et de l'App ID ; sans
  licence Battle Aces, seul `480` est validable.
- Les tests multi-clients existants utilisent des identités imposées par le
  serveur, pas deux comptes Steam réels.
