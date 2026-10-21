# Battle Aces (Beta) — QA et feuille de route

> Notes de travail autonome, branche `dev`. Les détails techniques du serveur
> restent dans [`serveur/frontemu/README_FR.md`](serveur/frontemu/README_FR.md) ;
> ce document suit l'avancement de la passe QA (démarrage, menus, parties
> personnalisées, App ID, Unity 6).

Date de la passe : **21/10/2026**. Environnement : client build **37822**
(Unity 2022.3.40f1), FrontEmu sur `127.0.0.1:10148`, SmartSteamEmu App ID
**480**.

---

## 0. Méthode

1. Lire le journal du serveur (`serveur/frontemu/front_emu.log`) avec
   `serveur/analysis/front_timeline.py` : sessions, types, séquence de
   démarrage, requêtes sans réponse.
2. Croiser avec le journal du client
   (`%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\Player.log`) :
   c'est lui qui dit si le client a *accepté* la réponse (login, versions,
   connexion de partie).
3. Pour chaque écart : vérifier le contrat dans les `.proto` récupérés
   (`serveur/analysis/proto/`) et, si nécessaire, le code client décompilé
   (`DiffableCs/`) ou le désassemblage annoté (`serveur/analysis/d_*.txt`).
4. Ne jamais conclure « c'est le client » sans preuve : le bug de la première
   partie (`debug_game_speed`) était bien côté serveur.

---

## 1. Audit de la stack de démarrage

### 1.1 Séquence observée (canal `front`)

Session 102 (démarrage typique, matchmaking 1v1) :

| t | sens | message | effet côté client |
|---|------|---------|------------------|
| +5,000 s | client → serveur | `steam_login_request` | envoie identité, deck, `client_config` |
| +5,000 s | serveur → client | `login_response` | profil, deck, progression, saison, droits |
| +5,000 s | serveur → client | `version_response` | `api_version_ok` + `build_version_ok` → `IsVersionAcceptable` |
| +5,000 s | serveur → client | `debug_info_update` | état des instances de debug |
| +5,000 s | client → serveur | `get_game_versions` | demande les versions d'API de partie |
| +5,000 s | serveur → client | `get_game_versions_response` | `major = 32` (game API du build) |
| +8,000 s | client → serveur | `join_matchmaking_queue` | clic « 1v1 » |
| +8,000 s | serveur → client | `matchmaking_queue_update` (`game_mode`) | mémorise le mode |
| +8,000 s | serveur → client | `matchmaking_game_found_notification` | lance `JoinGame` |
| +13,000 s | client → serveur | `update_in_game_status_notification` | entrée en partie |

Le client envoie aussi, dans la même seconde que le login :

- `save_selected_deck_request` **9 fois** (un par deck local) → 9
  `save_deck_response` (acquittement) ;
- `save_cosmetic_loadout_request` **1 fois** → **aucune réponse** (voulu : le
  case 36 de `ProcessMessage` côté client n'existe pas) ;
- `bi_client_telemetry_notification` (ignorée).

`version_response` est poussé **spontanément** après le login : dans ce build
`CheckClientVersion()` est du code mort, et le tutoriel attend
`IsVersionAcceptable`, alimenté uniquement par ce message (voir
`serveur/frontemu/README_FR.md`). C'est le bon moment : le client a déjà créé
son `FrontServerIntegration` et `FinalizeLoginResponse` attend justement les
critères de version.

`debug_info_update` part dans le même lot. Aucun message n'est envoyé avant
que le client n'ait ouvert le flux : pas de course observée.

### 1.2 Ce que le client confirme dans `Player.log`

Extraits d'un démarrage réussi :

```
[front] 127.0.0.1:10148 loaded from frontconfig-client.toml
Connecting to: 127.0.0.1:10148 Service: front
SteamLoginAsync: Failed to Get Authentication ticket from Steam!
[Front] FinalizeLoginResponse delayed due to not meeting criteria
[Front] FinalizeLoginResponse Login successful!
[Front] requesting game versions from front.
Front API Version match successful. Server API = { "major": 1 } | Client API = 40
Build Version match successful. Server Build Allow List = [ ] | Client Build = 37822
[Front] Game server of major API 32 matched with client.
JoinGame Attempt: ... "gameName": "lan-match" ...
```

Conclusions :

- le login est **accepté** et `FinalizeLoginResponse` se débloque ;
- la version d'API *front* et la version de build sont acceptées ;
- la version d'API *jeu* (32) est trouvée : une partie peut démarrer.

### 1.3 Pourquoi 5 secondes avant le login ?

Le délai est **côté client** : `SteamLoginAsync` demande un ticket
d'authentification à Steam et échoue après ~5 s (`Failed to Get Authentication
ticket from Steam!`), puis continue grâce à `bypass_steam_auth = true` dans
`frontconfig-client.toml`. Ce n'est pas un délai du serveur (le serveur lit le
flux dès l'ouverture). Avec un vrai ticket Steam, le login serait immédiat.

### 1.4 Couverture du protocole `front`

Tous les messages **reçus** dans les journaux ont une réponse attendue, sauf
les notifications pures. Le seul type non traité par `process_front` est
`force_matchmaking_batch` (commande de debug, jamais envoyé par le client en
usage normal ; le serveur répondrait `error = OK`).

Types client implémentés mais **jamais exercés** dans les journaux actuels
(à couvrir en QA) :

| type | quand le client l'envoie | handler |
|------|--------------------------|---------|
| `check_client_version` | si `skip_version_check = false` | oui |
| `get_filtered_environments` | sans `frontconfig-client.toml` / sans `-frontoverride` | oui |
| `force_matchmaking_batch` | commande de debug | **non** |
| `update_deck` | édition de deck (notification) | ignoré volontairement |
| `save_decks_request` | « sauvegarder tous les decks » | oui |
| `invite_player_to_party_request` | invitation d'un ami | oui |
| `cancel_invite_to_party_request` | annulation d'invitation | oui |
| `party_invite_reply_request` | acceptation/refus | oui |
| `disband_party_notification` | dissolution du groupe | journalisé, **pas de notification en retour** |
| `tutorial_part_complete_notification` | FTUE (contournée ici) | journalisé |
| `reconcile_progression_request` | commande de debug | oui |
| `validate_judge_login_request` / `judge_pay_request` | mode juge | oui (réponses vides) |
| `report_pay_notification` | paiement | journalisé |
| `survey_1_criteria_met_notification` | sondage | journalisé |

Messages serveur définis dans `FrontClientConsumer` mais **jamais envoyés** :

| message | impact potentiel |
|---------|------------------|
| `save_profile_notification` | aucun flux ne l'attend ; on renvoie `profile_response` |
| `custom_game_created_notification` | à vérifier pour le flux « partie créée » |
| `party_disbanded_notification` | le 2e membre peut rester affiché dans le groupe |
| `free_unit_rotation_changed_notification` | inutile (rotation complète servie) |
| `service_event_notification` | quêtes quotidiennes : écran vide |
| `judge_timing_notification` / `disconnect_notification` | mode juge / déconnexion forcée |
| `save_cosmetic_loadout_request` (réponse) | **volontairement omis** (case 36 absent) |

### 1.5 Audit des champs du `login_response`

Le message fait ~9 Ko binaires (≈ 88 Ko en texte). Champs présents :

- `profile_data` : id, nom, `steam_id`, deck(s), `selected_deck`,
  `profile_locks`, `is_developer`, `progression`, `account_data` (feature flags,
  ratings 1v1/2v2/2vAI), `migration_version` ;
- `progression_proving_grounds` : config + état (100 paliers) ;
- `current_season` : battle pass gratuit/payant, saison 1 ;
- `free_unit_rotation` : 72 unités (toutes) ;
- `server_flags` : 2v2, custom, spectating, EU ;
- `player_handle`, `front_session_handle`, `judge_login_data` ;
- `unix_server_time_milliseconds` (renseigné).

Points à traiter / à tester :

1. **`daily_login_rewards_track` quasi vide** : `config.id = 1` mais
   `items = []`, `state.key = {}`, pas de `unix_time_seconds`. C'est la piste
   la plus sérieuse pour le **menu flou** persistant (un panneau de récompense
   quotidienne ouvert sans contenu). À tester en remplissant la piste.
2. **`cosmetic_loadout` vide** (0 octet) dans `login_response` **et**
   `profile_data`. Les skins par défaut s'affichent, mais l'écran cosmétique
   peut ne pas refléter le loadout sauvegardé. La réponse à
   `save_cosmetic_loadout_request` est volontairement absente : la persistance
   n'est que côté serveur (mémoire).
3. **Quêtes vides** : `current_season.weekly_quests = []`,
   `daily_quests = []` (idem dans `profile_data.progression`). Les écrans
   « Contrats » / « Top quotidien » risquent d'être vides. QA menu.
4. **`account_created = false`** : peut influencer les flux « nouveau compte »
   / FTUE. Non bloquant (FTUE contournée).
5. **`server_api_version.major = 1`** alors que le client annonce 40 :
   accepté par `ProcessClientCheckVersion` (le champ n'est comparé que si
   `api_version_ok` est faux). Cosmétique, mais à aligner sur 40 pour être
   fidèle au vrai serveur.
6. **`server_config.build_allow_list` vide** : accepté grâce à
   `build_version_ok = true` (raccourci). À garder tel quel.
7. **`progressions` / récompenses** : les paliers sont remplis avec des
   `FEATURE_UNLOCK` pour éviter les `NullReferenceException` de
   `Reward.FromProto` / `EntitlementModel`. C'est déjà documenté et couvert par
   `test_patches.py`.

### 1.6 Ce qui est validé

- ordre login → version → debug → deck → game versions → menu ;
- réponses à toutes les requêtes de démarrage ;
- acceptation côté client (Player.log) ;
- aucune exception serveur au démarrage ;
- le délai de 5 s est le timeout du ticket Steam, pas le serveur.

---

## 2. QA des menus (matrice)

À remplir au fil des campagnes de clics (`serveur/analysis/autotest.py`).
Colonnes : menu, action, attendu, observé, anomalie.

| # | menu / écran | action | attendu | état |
|---|--------------|--------|---------|------|
| 1 | Menu principal | clic 1V1 | file puis partie | OK (sessions 100/102) |
| 2 | Menu principal | clic 2V2 | file 4 armées | OK |
| 3 | Menu principal | clic 2VIA | partie vs IA | OK |
| 4 | Menu principal | clic Partie personnalisée | salon | OK |
| 5 | Menu principal | OPTIONS | panneau, retour | à tester |
| 6 | Menu principal | ACENET / INFOS RANGS / CONTRATS | panneaux | à tester |
| 7 | Menu principal | SAISON 0 / DECK / COSMÉTIQUES / AMIS | panneaux | à tester |
| 8 | Menu principal | double-clic rapide sur un mode | pas de double file | à tester |
| 9 | File d'attente | annuler | retour menu, file vidée | OK (leave_matchmaking) |
| 10 | Salon perso | prêt / départ | partie commune | OK (gRPC) ; à refaire en UI |
| 11 | Salon perso | quitter | `lobby_closed_notification` | OK |
| 12 | Salon perso | changer de mode | état salon | à tester |
| 13 | Salon perso | exclure un joueur | `KICKED` + sortie | **implémenté, à tester** |
| 14 | Salon perso | transférer l'hôte | `is_host` recalculé | **implémenté, à tester** |
| 15 | Salon perso | changer de slot / équipe | `update_member` | **implémenté, à tester** |
| 16 | Après partie | retour menu | pas de flou | **anomalie connue** |
| 17 | Après partie | enchaîner une 2e partie | départ normal | OK depuis le correctif |

L'anomalie « menu flou » est décrite dans le README technique (section
« Symptôme annexe observé »). Piste : panneau de récompense quotidienne /
progression dont le contenu n'est pas rendu. À reproduire avec la piste
`daily_login_rewards_track` remplie.

---

## 3. Parties personnalisées

Le flux LAN (deux clients, même mode, sans invitation Steam) est documenté et
validé en gRPC. Cette passe ajoute les **actions de salon manquantes** dans
`serveur/frontemu/front_emu.py` :

- `update_member` : change `lobby_role` / `role_slot`, gère
  `swap_with_player` (échange de slots/équipes) ;
- `promote_host` : met à jour `host_handle` et recalcule `is_host` pour tous
  les membres (sinon deux hôtes ou aucun) ;
- `kick_member` : réservé à l'hôte, retire le joueur, envoie
  `lobby_closed_notification { closure_type: KICKED (2) }` au client exclu,
  puis diffuse le nouvel état aux autres.

Défaut corrigé au passage : en LAN, les deux clients partagent le même
`steam_id`. Le serveur décale l'un des deux au login (`identity_for`), mais le
client annonce toujours son `steam_id` d'origine dans `host_player`. Si
l'invité a été décalé et que l'hôte crée le salon avec l'ID d'origine, les
deux membres peuvent porter le même id : les trois actions ci-dessus ciblent
alors le premier membre. `landing_claim` aligne désormais le handle du salon
sur l'identité de **login** (unique) et `new_lobby_state` l'utilise aussi pour
l'hôte. `smoke_lobby_actions.py` couvre les deux ordres d'identité.

Reste à faire :

1. test unitaire / gRPC des trois actions (deux clients simulés) ;
2. test en UI avec deux vrais clients (bloqué par le mutex mono-instance
   Unity sur un seul PC ; à faire sur deux machines) ;
3. vérifier le changement de mode avec un salon déjà à 3-4 joueurs (le mode
   1v1 ne doit pas accepter 3 joueurs) ;
4. vérifier que `party_disbanded_notification` est nécessaire quand le groupe
   est dissous (le client a un handler dédié).

---

## 4. App ID Steam

État actuel :

- `SmartSteamEmu/SmartSteamEmu.ini` : `AppId = 480`,
  `SteamIdGeneration = GenerateRandom`, `Personality = AccountName`,
  `Language = French` ;
- `steam_appid.txt` à la racine du jeu : `480` ;
- `SmartSteamEmu/launcher.ini` (écrit par `SSELauncher.exe`) : `AppId = 480`,
  `SteamIdGeneration = Manual`, `ManualSteamId = 76561198000000000`,
  `CommandLine` **vide** → il n'ajoute pas `-frontoverride` ; c'est
  `SmartSteamEmu.ini` (utilisé par `SmartSteamLoader_x64.exe`) qui porte
  `CommandLine = -frontoverride 127.0.0.1:10148`. Les deux fichiers peuvent
  diverger.

Procédure pour le nouvel App ID (à appliquer quand Steam l'aura attribué) :

1. fermer le jeu et le loader ;
2. remplacer `AppId = 480` par le nouvel ID dans `SmartSteamEmu.ini` **et**
   `steam_appid.txt` (et `launcher.ini` si on passe par `SSELauncher.exe`) ;
3. garder `bypass_steam_auth = true` tant que le serveur ne valide pas les
   tickets ; pour un vrai login Steam, passer à `false` et implémenter la
   vérification côté serveur (aujourd'hui le login ne fait que journaliser la
   taille du ticket) ;
4. lancer `SmartSteamLoader_x64.exe` et vérifier dans `Player.log` :
   `Steam Initialized!`, l'ID client, puis `FinalizeLoginResponse Login
   successful!` ;
5. le serveur front n'utilise pas l'App ID : rien à changer côté FrontEmu,
   seulement l'identité Steam du client (déjà gérée par `identity_for`).

Le passage à 480 est donc déjà effectif ; le reste est de la configuration.

---

## 5. Unity 6 — préparation de la migration

Éditeurs installés :

| version | chemin |
|---------|--------|
| 2022.3.40f1 | `C:\Program Files\Unity\Hub\Editor\2022.3.40f1` |
| 2022.3.76f1 | `D:\Program Files\Unity\Hub\Editor\2022.3.76f1` |
| 6000.6.7f1 (Unity 6.6) | `D:\Program Files\Unity\Hub\Editor\6000.6.7f1` |

Plan (à exécuter dans cet ordre, tout sur **E:** pour ne pas remplir C:) :

1. projet neuf **2022.3.40f1** (version exacte du build 37822) ;
2. ouverture/migration en **2022.3.76f1** (dernière 2022.3, moins d'erreurs
   pour la suite) ;
3. **copie** du projet migrée en **6000.6.7f1** : c'est la copie de travail
   Unity 6, l'originale 2022.3.76f1 reste intacte ;
4. ne pas convertir les prefabs s'ils s'importent tels quels : vérifier
   d'abord l'import, ne lancer la conversion que si Unity l'exige ;
5. consigner les erreurs de compilation / shaders / packages dans ce document.

État : versions installées vérifiées, projet de test à créer.

---

## 6. Journal daté

### 21/10/2026 — audit de démarrage

- ajout de `serveur/analysis/front_timeline.py` (`--sessions`, `--types`,
  `--startup`, `--unanswered`) ;
- séquence de démarrage reconstituée et croisée avec `Player.log` ;
- audit des 33 types client / 41 types serveur : un seul type client non
  traité (`force_matchmaking_batch`) ;
- champs du `login_response` audités : piste « daily login rewards » pour le
  menu flou, quêtes vides, `cosmetic_loadout` vide ;
- actions de salon `update_member`, `promote_host`, `kick_member` ajoutées ;
- correctif LAN : handle de salon aligné sur l'identité de login
  (`landing_claim` + `new_lobby_state`), sinon deux membres peuvent porter le
  même `steam_id` quand l'un a été décalé au login ;
- `smoke_lobby_actions.py` : 6/6 exécutions OK dans les deux ordres
  d'identité (hôte décalé ou invité décalé) ;
- `smoke_lan.py`, `smoke_lobby.py`, `test_patches.py` : OK (non-régression) ;
- `test_patches.py` : tous les tests passent.

---

## 7. Outils

`serveur/analysis/front_timeline.py` :

```bat
python serveur\analysis\front_timeline.py --sessions
python serveur\analysis\front_timeline.py --types
python serveur\analysis\front_timeline.py --startup --session 102
python serveur\analysis\front_timeline.py --unanswered
```

`--startup` résume le démarrage (login → menu) en masquant le bruit de
sauvegarde de decks ; `--unanswered` vérifie le contrat requête → réponse
attendue (table `REPONSES`).
