# Partie Steam reelle : faisabilite (26/10/2026)

## Conclusion

**Non, pas en l'etat.** Le client peut demarrer sous Steam/SmartSteamEmu et le
mode LAN est valide, mais une vraie partie appariee par les services Steam
officiels demande trois choses qui manquent aujourd'hui :

1. un **App ID officiel** pour Battle Aces (le 480 est l'App ID de Spacewar,
   utilise ici seulement pour l'emulateur) ;
2. le **backend front officiel** (login, salon, matchmaking, allocation de
   serveur de partie), ou un remplacant qui implemente ces contrats ;
3. la **validation serveur du ticket d'authentification Steam**.

FrontEmu couvre le point 2 uniquement en local et ignore volontairement le
point 3. Le point 1 est en attente de Steam (licence beta en pause).

## Ce qui fonctionne aujourd'hui

- Client Unity autonome : connexion au front, login, creation/rejoint de
  salon 1v1 et 2v2, ready, start, leave, deconnexion.
- FrontEmu : appariement de deux (ou quatre) clients, identites distinctes,
  etats de salon, `create_game_response`, GameData, profil et endpoints de
  test. Les suites `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py` et `smoke_lobby_capacity.py` passent.
- Verification du 26/10 : deux clients autonomes `QA_Host/3111` et
  `QA_Guest/3112` terminent la sequence et recoivent tous les deux
  `GAME CREATED lan-game-1 127.0.0.1:10148 mode=Mode1V1`.
- Le client sait demander un ticket Steam ; sous SmartSteamEmu / App ID 480
  la demande echoue (`SteamLoginAsync: Failed to Get Authentication ticket
  from Steam!`) et le login continue avec un ticket vide.
- **Depuis le 26/10, hors SmartSteamEmu**, le client lance directement avec le
  proxy relais (`steam_api64.dll`) obtient une identite et un **ticket Steam
  reels** (234 octets pour `ilego37`, App ID 480 force uniquement a
  `SteamAPI_Init`) et affiche la liste d'amis native fusionnee Steam + relais
  (`2 in game / 4 online`). Voir
  [`STEAM_TEST_REEL_20261026_FR.md`](STEAM_TEST_REEL_20261026_FR.md).

## Pourquoi l'App ID 480 ne suffit pas

- 480 identifie **Spacewar**, pas Battle Aces. Un ticket emis pour 480 ne
  prouve pas la possession du jeu et ne sera pas accepte comme ticket Battle
  Aces par un backend officiel.
- Le ticket 480 est neanmoins un **vrai ticket Valve** (signe, 234 octets) :
  il suffit pour un serveur prive qui accepte ce jeu de test, et il permet de
  valider toute la chaine login/profil/amis. Il ne suffit pas pour une partie
  officielle Battle Aces.
- SmartSteamEmu simule l'API Steam : il ne contacte pas les serveurs Steam et
  ne delivre pas de vrai ticket. Il permet de tester l'integration, pas une
  authentification reelle.
- Meme avec un ticket valide, le client doit encore trouver un salon et un
  serveur de partie. Ces decisions sont prises par le backend, pas par le
  client.

## Ce qu'il faudrait pour une vraie partie Steam

### 1. App ID et licence

- Obtenir l'App ID aupres de Steam et reactiver la licence beta.
- Remplacer 480 dans `steam_appid.txt`, `SmartSteamEmu/config.xml`,
  `SmartSteamEmu/SmartSteamEmu.ini` et `launcher.ini`.
- Verifier dans `Player.log` : `Steam Initialized!`, l'App ID, puis un ticket
  non vide.

### 2. Backend front

Le client appelle un service front gRPC (`FrontService/FrontConnection`) pour
le login, les salons, le matchmaking et la creation de partie. Deux options :

- **backend officiel** : necessite l'acces aux services d'Uncapped et a leurs
  credentials ; non recuperable depuis le client ;
- **backend auto-heberge** : FrontEmu devrait implementer le matchmaking, les
  files, les groups/parties, les entitlements, l'allocation d'un vrai serveur
  de jeu et la persistance des profils. Aujourd'hui il ne fait qu'apparier des
  clients locaux en memoire.

### 3. Validation du ticket

- Passer `bypass_steam_auth = false` cote client.
- Implementer cote serveur l'appel Steam Web API
  (`ISteamUserAuth/AuthenticateUserTicket`) avec la cle editeur, puis
  verifier que l'App ID et le SteamID du ticket correspondent au compte.
- Refuser un ticket vide, expire ou emis pour un autre App ID.

### 4. Matchmaking, party et amis

- Le mode LAN actuel contourne le matchmaking : le premier client cree un
  salon, le second le rejoint directement.
- Une partie publique Steam suppose des files 1v1/2v2, des groups, des
  invitations et une gestion de region. Ces flux ne sont pas implementes dans
  FrontEmu.

### 5. Serveur de partie

- `create_game_response` renvoie aujourd'hui `127.0.0.1:10148` ; il n'y a pas
  de serveur de simulation dedie.
- Une vraie partie demande une allocation de serveur (ou un mode listen
  accepte par le client), son demarrage, sa duree de vie et la remontee du
  resultat.

## Verdict operationnel

| Scenario | Etat |
|----------|------|
| LAN 1v1 / 2v2 via FrontEmu | **valide**, voie supportee |
| Client Steam + ticket reel | possible apres nouvel App ID, a tester |
| Partie publique appariee par Steam | **non** : backend, matchmaking et serveur de partie manquent |
| Partie officielle contre les services Uncapped | **non** : acces backend/credentials indisponibles |

Une partie Steam « reelle » au sens strict n'est donc pas atteignable par le
seul patch du client. Le maximum realisable sans cooperation du detenteur des
droits est un serveur prive (FrontEmu) avec de vrais comptes Steam, valide
pour le login et le ticket, mais avec un matchmaking et un serveur de jeu
emules.

## Plan de test des reception de l'App ID

1. Configurer le nouvel App ID partout et relancer le loader.
2. Verifier `Steam Initialized!` et un ticket non vide dans
   `front_emu.log` (`login STEAM ... ticket=N`).
3. Garder `bypass_steam_auth = true` pour une premiere passe sans validation.
4. Implementer la validation `AuthenticateUserTicket`, puis passer a `false`.
5. Tester deux comptes Steam reels sur deux PC avec `-frontoverride` vers un
   FrontEmu accessible sur le reseau.
6. Documenter separement ce qui reste emule (matchmaking, serveur de partie,
   inventaire) et ne pas presenter le resultat comme un matchmaking officiel.
