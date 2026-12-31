# Battle Aces (Beta) — QA et feuille de route

> Notes de travail autonome, branche `dev`. Les détails techniques du serveur
> restent dans [`serveur/frontemu/README_FR.md`](serveur/frontemu/README_FR.md) ;
> ce document suit l'avancement de la passe QA (démarrage, menus, parties
> personnalisées, App ID, Unity 6).

Date de la passe : **21/10/2026** (revalidation 26/10/2026). Environnement :
client build **37822** (Unity 2022.3.40f1), FrontEmu sur `127.0.0.1:10148`,
vrai Steam via proxy relais (App ID de test **480**).

> Documentation complémentaire : menus retail
> [`Documentation/ui_menus/`](Documentation/ui_menus/README.md) ; pile de
> partie, scènes, unités et HDRP
> [`Documentation/HDRP/`](Documentation/HDRP/README.md).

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
   (`DiffableCs/`) ou le désassemblage annoté (`serveur/analysis/d_*.txt`,
   les anciens dumps étant rangés dans `serveur/analysis/_archive/2026-10-24/`).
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
   `items = []`, `state.key = {}`, pas de `unix_time_seconds`. Piste testée
   pour le « menu flou » : le flou observé est en fait l'effet de focus des
   cartes (survolée nette, autres floues), pas un panneau de récompense
   bloqué. La piste reste à remplir pour tester l'écran de récompense
   quotidienne, mais n'est plus liée au flou.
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
| 1 | Menu principal | clic 1V1 | file puis partie | OK (sessions 100/102 + passe UI) |
| 2 | Menu principal | clic 2V2 | file 4 armées | OK |
| 3 | Menu principal | clic 2VIA | partie vs IA | OK |
| 4 | Menu principal | clic Partie personnalisée | salon | OK |
| 5 | Menu principal | OPTIONS | panneau, retour | OK : 4 onglets + FERMER |
| 6 | Menu principal | ACENET / INFOS RANGS / CONTRATS | panneaux | ACENET inerte ; INFOS OK ; CONTRATS vide |
| 7 | Menu principal | SAISON 0 / DECK / COSMÉTIQUES / AMIS | panneaux | SAISON 0 OK (0 XP, verrous) ; DECK OK ; COSM OK (filtre HS) ; AMIS vide |
| 8 | Menu principal | double-clic rapide sur un mode | pas de double file | OK : un seul `join_matchmaking_queue` |
| 9 | File d'attente | annuler | retour menu, file vidée | OK (leave_matchmaking) |
| 10 | Salon perso | prêt / départ | partie commune | OK hôte UI + invité gRPC (invité sans canal partie) |
| 11 | Salon perso | quitter | `lobby_closed_notification` | OK |
| 12 | Salon perso | changer de mode | état salon | OK UI 1v1 -> 2v2 |
| 13 | Salon perso | exclure un joueur | `KICKED` + sortie | OK gRPC ; UI 2 machines à faire |
| 14 | Salon perso | transférer l'hôte | `is_host` recalculé | OK gRPC ; UI 2 machines à faire |
| 15 | Salon perso | changer de slot / équipe | `update_member` | OK gRPC ; UI 2 machines à faire |
| 16 | Après partie | retour menu | pas de flou | OK : cartes floues hors survol = effet de focus, pas un bug |
| 17 | Après partie | enchaîner une 2e partie | départ normal | OK |
| 18 | Deck | sauvegarder | `save_deck_response save_ok` | OK |
| 19 | Deck | charger | deck local | OK (télémétrie LOAD_SAVED, pas de requête serveur) |
| 20 | Après partie | écrans de récompense | résultat -> Baptême -> Contrats -> Saison -> menu | OK, 4 CONTINUER ; pistes vides |

Le « flou » observé sur les cartes 2vIA/2v2/1v1 est l'effet de focus : la carte
survolée est nette, les autres floues ; les libellés restent nets. Aucun flou
persistant reproduit après OPTIONS, salon perso, partie ou redémarrage. La
piste `daily_login_rewards_track` n'est donc plus nécessaire pour ce symptôme.

### 2.1 Détail de la passe UI (21/10/2026)

- Menu principal net ; profil `lego37`, MMR 1500 ; cartes en focus au survol.
- OPTIONS : AUDIO, JOUABILITÉ, RACCOURCIS, GÉNÉRAL ; GRAPHISMES =
  Intermédiaire, 3840x2160, SMAA, scaling simple 100 %, VSync 100 %. Aucun
  réglage modifié.
- INFOS RANGS : panneau des seuils (FER -> ACE DES ACES), pas de surbrillance
  du rang courant (MMR 1500 = BRONZE) ; à améliorer.
- CONTRATS : « 0 actif(s) / 0 terminé(s) », « Aucun contrat à afficher. » ;
  quotidien et saisonnier vides (données serveur absentes).
- SAISON 0 : « SENTIER DE LA GUERRE », 0/1000 EXP, paliers verrouillés ; le
  serveur sert `bp_xp=0` par défaut (pas de désynchro : utiliser `--bp-xp`
  pour tester un autre niveau).
- DECK : 8 unités, Q/Z/E/R ; sauvegarde -> confirmation d'écrasement ->
  `save_deck_request` -> `save_deck_response { save_ok: true }` ; chargement
  local (télémétrie `LOAD_SAVED`), pas de requête serveur attendue.
- COSMÉTIQUES : 9 catégories OK (matrice, base, ouvrier, coup de grâce,
  camouflage, avatar, bannière, emotes, tag) ; liste et aperçu changent.
  **Anomalie filtre** : le menu « Tout / En votre possession / Pas en votre
  possession » s'ouvre mais le choix ne s'applique pas ; le clic ferme le menu
  et sélectionne l'item de liste situé dessous ; « Tout » reste coché.
  Les items autres que l'équipé par défaut ne sont pas possédés (pas
  d'entitlements) : ÉQUIPER ne fait rien et n'envoie pas
  `save_cosmetic_loadout_request`. Le panneau est navigable, l'équipement
  n'est pas testable sans entitlements.
- AMIS : « 0 en jeu / 0 en ligne », liste vide, modale INVITER -> « Aucun ami
  en jeu. » (émulateur Steam sans amis). Pas de crash.
- PARTIE PERSONNALISÉE : création 1v1 -> `create_lobby_request` ; mode 2v2 ->
  `change_mode`, 2 slots par équipe ; INVITER -> modale vide ; QUITTER ->
  `leave_lobby`, `lobby_closed_notification DISBANDED`, retour menu.
- Test hôte UI + invité gRPC (`smoke_custom_guest.py`) : l'invité rejoint le
  salon (2 membres), se déclare prêt ; l'UI affiche l'invité en Équipe 2 et
  active LANCER UNE PARTIE ; départ -> GameData 1v1 (2 armées), chargement,
  QG posé, timer et ressources qui avancent (correctif `debug_game_speed`
  valide aussi en partie personnalisée) ; ABANDON -> résultat -> CONTINUER.
  L'invité simulé n'a pas de canal partie : son armée reste inactive ; un
  vrai test à 2 clients reste à faire sur deux machines.
- Test hôte UI + **3 invités gRPC** (`smoke_custom_guest.py --count 3
  --mode 2`) : salon 2v2 4/4, Équipe 1 = lego37 + Invite2, Équipe 2 =
  Invite1 + Invite3 ; les trois invités sont prêts et LANCER UNE PARTIE est
  actif. Départ -> GameData `mode=2`, **4 armées**, 2 alliances
  (`alliance_id` 0 pour lego37/Invite2, 1 pour Invite1/Invite3), carte
  `RGame2v2.unity`, 64 entités, 34 capacités, build 37822 api 32. Le
  chargement passe, le QG de l'hôte est posé, le timer descend (09:56 ->
  08:41) et les ressources montent (486 -> 2303) : le correctif
  `debug_game_speed` tient aussi en 2v2. Les armées des invités restent
  inactives (pas de canal partie). Sortie par F1 -> QUITTER -> confirmation
  RETOUR AU MENU PRINCIPAL -> OUI -> menu, sans écran de résultat.
- Après partie : résultat (barres vert/rouge ; trophée décoratif) -> Baptême
  du feu (0/1 victoire, abandon non compté) -> Contrats (vides, EXP 0) ->
  Sentier de la guerre (paliers verrouillés) -> menu. Quatre CONTINUER.
- Clavier : F1 **clavier** ignoré (SendInput) ; le bouton F1 à l'écran ouvre
  le menu. En **1v1** : OPTIONS / ABANDON / QUITTER ; ABANDON termine la
  partie et affiche le résultat. En **2v2** : OPTIONS / REDÉMARRER / QUITTER ;
  QUITTER ramène au menu après confirmation, sans résultat. Le hint
  « Barre d'espace » n'est pas testé (même limitation clavier).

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

Garde `change_mode` : le serveur refuse un mode dont la capacité est inférieure
au nombre de joueurs déjà présents (un 2v2 à 3-4 joueurs ne peut pas passer en
1v1). Sans cette garde, le salon devenait un « 1v1 » à 3 joueurs avec un
GameData incohérent. Le changement reste autorisé à 2 joueurs (1v1 complet).
Ce garde n'est actif que dans un processus FrontEmu **relancé** après la
modification : un serveur démarré avant le correctif accepte le mode invalide
et le client plante (voir l'incident de la passe UI ci-dessous).

Groupe (`party`) : le serveur suit désormais les groupes formés par les
invitations acceptées (`PARTIES` / `PARTY_OF`). `disband_party_notification`
du chef est relayé aux autres membres par `party_disbanded_notification` ; la
déconnexion du chef dissout le groupe et notifie les autres ; l'exclusion d'un
membre le retire aussi du groupe. Côté client, le cas 26 de `ProcessMessage`
(`0x183E3A7B9`) vide `Party` (+0x178) et remet le statut de matchmaking à
zéro : sans cette notification, les autres membres gardaient un groupe
fantôme. Défaut latent corrigé au passage : le champ généré est `inParty`
(pas `in_party`) dans `PartyInviteReplyResponse` ; l'ancien code levait une
exception et aucune réponse d'acceptation n'était envoyée. `smoke_party.py`
couvre les deux cas.

Défaut corrigé au passage : en LAN, les deux clients partagent le même
`steam_id`. Le serveur décale l'un des deux au login (`identity_for`), mais le
client annonce toujours son `steam_id` d'origine dans `host_player`. Si
l'invité a été décalé et que l'hôte crée le salon avec l'ID d'origine, les
deux membres peuvent porter le même id : les trois actions ci-dessus ciblent
alors le premier membre. `landing_claim` aligne désormais le handle du salon
sur l'identité de **login** (unique) et `new_lobby_state` l'utilise aussi pour
l'hôte. `smoke_lobby_actions.py` couvre les deux ordres d'identité.

État des tests :

- **fait** : `smoke_lobby_actions.py` couvre `update_member`, `promote_host`,
  `kick_member` avec deux clients gRPC, dans les deux ordres d'identité
  (6/6 OK) ;
- **fait** : `smoke_custom_guest.py` connecte un invité gRPC au salon 1v1
  ouvert dans l'UI, le déclare prêt, et permet de vérifier l'affichage
  « Équipe 2 » + l'activation de LANCER UNE PARTIE ; la partie démarre et le
  correctif de vitesse est validé côté hôte UI ;
- **fait** : `smoke_custom_guest.py --count 3 --mode 2` : 2v2 à 4 joueurs
  (hôte UI + 3 invités gRPC), équipes 0/1 conformes au GameData, départ,
  chargement, QG/timer/ressources ; les armées des invités restent inactives
  (pas de canal partie) ; sortie F1 -> QUITTER -> OUI -> menu, sans écran de
  résultat (le chemin ABANDON de la partie 1v1 affichait un résultat) ;
- **fait (21/10, lancement frais)** : 1re partie 1v1 avec le serveur
  courant (PID 16284) : chargement, QG posé, timer 09:23 -> 09:00,
  ressources 1277/750 ; le correctif `debug_game_speed` tient sur la
  **première partie après un lancement frais** ; F1 1v1 = OPTIONS / ABANDON /
  QUITTER, ABANDON -> résultat (victoire de l'adversaire,
  `winning_alliance_id: 1`, frame 1688) -> CONTINUER -> menu ;
- **fait** : changement de mode 1v1 -> 2v2 dans l'UI (2 slots par équipe) ;
- **fait** : quitter le salon -> `leave_lobby` + `lobby_closed_notification
  DISBANDED` + retour menu ;
- **fait** : `smoke_lobby_capacity.py` (5 clients gRPC) : 1v1 plafonné à 2
  (le 3e crée son propre salon), 2v2 plafonné à 4 (le 5e crée son salon),
  départ de l'hôte -> promotion du joueur restant, dernier joueur ->
  dissolution + `DISBANDED`, et `change_mode` 1v1 refusé à 4 puis 3 joueurs,
  autorisé à 2 ;
- **fait** : garde `change_mode` **dans l'UI** : salon 2v2 4/4 (hôte UI +
  3 invités gRPC), clic sur 1v1 -> refus serveur (`change_mode refuse : 4
  joueur(s) pour un mode a 2 place(s)`), l'écran reste en 2v2 avec les 4
  membres, sans « ERREUR INATTENDUE » ; le passage 1v1 -> 2v2 à 1 joueur est
  accepté ;
- **incident corrigé par redémarrage** : le premier essai utilisait le
  serveur 10148 démarré avant l'ajout du garde ; il a accepté 1v1 avec 4
  membres, et le client a levé `ArgumentOutOfRangeException: Lobby player
  Invite2 has role slot 2 with only 2 available slots` -> « ERREUR
  INATTENDUE ». Toujours redémarrer FrontEmu après une modification de
  `front_emu.py` ;
- **fait** : `smoke_party.py` (3 clients gRPC) : groupe de 2 puis de 3
  (la réponse d'acceptation contient tous les membres), dissolution explicite
  par le chef -> `party_disbanded_notification` aux autres membres, et
  déconnexion du chef -> notification aux membres restants.

Reste à faire :

1. test en UI avec **deux vrais clients** (bloqué par le mutex mono-instance
   Unity sur un seul PC ; à faire sur deux machines) ;
2. **partiellement fait** : 2v2 à 4 joueurs avec 3 invités gRPC (armées
   inactives) ; reste à faire avec **4 vrais clients UI** sur deux machines
   pour valider les armées des quatre joueurs ;
3. tester **dans l'UI** (deux vrais clients) la dissolution d'un groupe et la
   déconnexion du chef : le serveur envoie désormais
   `party_disbanded_notification`, vérifier que l'écran de groupe se vide ;
4. si les entitlements deviennent testables, accorder des cosmétiques côté
   serveur et tester ÉQUIPER + `save_cosmetic_loadout_request` (aujourd'hui
   aucun item autre que l'équipé par défaut n'est possédé).

---

## 4. App ID Steam

### 4.0 Lanceur actuel et identite reelle (26/10/2026)

Le lancement de reference est `serveur/frontemu/lancer_battle_aces.bat` :

1. il verifie que Steam tourne et **repare**
   `HKCU\Software\Valve\Steam\ActiveProcess` si SmartSteamEmu y a laisse
   `SteamClientDll(64)` (sauvegarde dans
   `%TEMP%\steam_activeprocess_backup_*.txt`) ;
2. il verifie le proxy relais et la vraie `steam_api64_o.dll` signee Valve ;
3. il demarre FrontEmu sur `10148` si besoin ;
4. il lance `Battle Aces.exe` en direct avec `-frontoverride`
   (jamais SmartSteamLoader).

Identite obtenue : `ilego37` / `76561198090297144`, ticket Valve de
**234 octets**. Detail du piege et preuves :
[`serveur/analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md`](serveur/analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md).
`lancer_battle_aces.bat -Stop` ferme le client et le serveur s'il l'a demarre.

Le reste de cette section decrit l'ancien montage SmartSteamEmu : il est
conserve comme historique et ne doit plus servir au client retail.

État actuel (historique SmartSteamEmu) :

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
- vérifié au lancement du 21/10/2026 : `Player.log` contient
  `Steam Initialized!` et la ligne de commande
  `... -frontoverride 127.0.0.1:10148` ; le client atteint le menu avec
  l'App ID 480.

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

### 4.1 Partie Steam réelle : évaluation (26/10/2026)

Une vraie partie Steam ne dépend pas seulement de l'App ID : il faut aussi le
backend front officiel (matchmaking, salons, allocation d'un serveur de
partie) et la validation serveur du ticket `AuthenticateUserTicket`. FrontEmu
accepte aujourd'hui un ticket vide (`bypass_steam_auth = true`) et apparie les
clients localement ; l'App ID 480 est celui de Spacewar et ne peut pas servir
de preuve pour Battle Aces.

Conclusion détaillée, limites et plan de test après réception du nouvel App ID :
[`serveur/analysis/STEAM_MATCHMAKING_FR.md`](serveur/analysis/STEAM_MATCHMAKING_FR.md).

**Mise à jour du 26/10 : le login Steam réel fonctionne hors SmartSteamEmu.**
Avec le proxy relais installé et `Battle Aces.exe` lancé directement
(`-frontoverride 127.0.0.1:10148`), le proxy force `SteamAppId=480` uniquement
pendant `SteamAPI_Init` : le client obtient l'identité `ilego37`
(`76561198090297144`), un **ticket Valve réel de 234 octets**, et le panneau
AMIS affiche la liste native fusionnée Steam + relais (`2 in game / 4 online`).
Le lancement par `SmartSteamLoader_x64.exe` (chemin historique, à ne plus
utiliser) donne l'identité SSE `76561200028960933` et un ticket nul. Détail,
preuves et procédure :
[`serveur/analysis/STEAM_TEST_REEL_20261026_FR.md`](serveur/analysis/STEAM_TEST_REEL_20261026_FR.md).

Validation du 26/10 après-midi, avec le lanceur unifié :

- matchmaking **1v1 solo** : clic 1v1 → `matchmaking_game_found` →
  `join_game` → carte `RGame1v1` / Platform 17 contre un bot FrontEmu
  (`Robot d'entrainement`, profil 6) ; partie quittée proprement ;
- replay généré (`ilego37-vs-Robot...15.06.36.rep`) puis relu par
  `lancer_replay.bat` : `Starting replay smoke test`, `Load replay`,
  `Completed replay`, fermeture automatique. Le lecteur démarrait en ×16
  (choix interne du smoke test : `ProfilingOutput ? 1.0f : 16.0f`) ;
  `replay_patch.mjs` force maintenant le chemin `1.0f` (`0x183DF92A7`,
  `74 05` → `90 90`). Vérifié à l'écran : barre **1x**, horloge `09:56` →
  `08:16` en 100 s réelles, fin du replay après ~3 min 20. Détail :
  [`serveur/analysis/REPLAY_VITESSE_FR.md`](serveur/analysis/REPLAY_VITESSE_FR.md).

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
   Unity 6, l'originale 2022.3.40f1 reste intacte ;
4. ne pas convertir les prefabs s'ils s'importent tels quels : vérifier
   d'abord l'import, ne lancer la conversion que si Unity l'exige ;
5. consigner les erreurs de compilation / shaders / packages dans ce document.

État au 21/10/2026 :

- projet vide **2022.3.40f1** créé sur E: :
  `E:\Battle Aces (Beta)\unity\BattleAces_2022_3_40f1` (log
  `create_2022_3_40f1.log`, code 0) ;
- migration **2022.3.76f1 bloquée par la licence** : le log
  `migrate_2022_3_76f1.log` indique « This build of Unity 2022 is part of an
  Extended LTS release, which requires either a valid Unity Industry or Unity
  Enterprise license » ; code de retour 198, `ProjectVersion.txt` reste
  2022.3.40f1. Ne pas contourner la licence : il faut soit une licence
  Industry/Enterprise, soit rester sur 2022.3.40f1 / une 2022.3 LTS couverte
  par la licence ;
- copie Unity 6 : `E:\Battle Aces (Beta)\unity\BattleAces_6000_6_7f1`
  (Assets/Packages/ProjectSettings/UserSettings uniquement, 0,05 Mo ;
  `Library`/`Logs`/`Temp`/`obj` exclus). Ouverture avec 6000.6.7f1 **OK** :
  log `migrate_6000_6_7f1.log`, `ProjectVersion.txt` = `6000.6.7f1`,
  « Exiting batchmode successfully now! », code 0 ; `Library` régénéré
  (117 Mo). Aucune erreur `error CS`, shader ou prefab dans le log ; seuls
  les messages de licensing au démarrage (handshake) apparaissent ;
- comme la 2022.3.76f1 est bloquée, la copie 6000.6.7f1 a été faite
  **directement depuis 2022.3.40f1** (fallback documenté, pas le chemin
  76f1 prévu) ;
- aucun prefab dans le projet vide : la consigne « ne pas convertir les
  prefabs » n'a pas encore été exercée. Les assets/prefabs du jeu n'ont pas
  été trouvés (`D:\Users\lego37\My project` contient des bundles bruts, pas
  un projet de prefabs exploitable) ; la migration actuelle valide donc
  seulement la chaîne d'outils, pas les assets du jeu.

### 22/10/2026 — vraie source d'assets : export AssetRipper

AssetRipper 1.3.14 (GUI Web) est disponible à
`D:\Users\lego37\Desktop\battle aces\asset ripper`. Il avait déjà servi le
26/07/2026 : 27 536 assets exportés en **2022.3.40f1** (ScriptExportMode
`Hybrid`, shaders `Dummy`), mais l'export était sur `C:` et a été supprimé
depuis.

L'export est relancé en mode **headless** (serveur HTTP local, port 17345) :

- entrée : `E:\Battle Aces (Beta)\Battle Aces (Beta)` (installation propre,
  la même structure que celle utilisée en juillet) ;
- sortie : `E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1` — AssetRipper
  écrit le projet dans le sous-dossier `ExportedProject` ;
- client : `E:\Battle Aces (Beta)\unity\assetripper_client.py`
  (`POST /LoadFolder`, puis `POST /Export/UnityProject`) ;
- journal : `...\asset ripper\AssetRipper_20261022_220607.log` (progression
  `ExportProgress : (n/27536)`).

Cette source contient les prefabs, scènes, matériaux et scripts exportés par
AssetRipper : c'est elle qu'il faut ouvrir en 2022.3.40f1, puis migrer en
copie vers Unity 6. Ne pas convertir les prefabs à la main : vérifier d'abord
ce que Unity importe tel quel.

### 23/10/2026 — AssetRipper 2.0 Premium, Level2/Level3 et correctif des DLL

AssetRipper 1.3.14 ne suffit pas pour ce build : l'export précédent avait des
`MonoBehaviour` majoritairement vides et un crash à l'import. La nouvelle
version **2.0.0 Premium** (build 2026-08-24, commit
`962aef74f02f24eb17ffc2874155bded22bb8a63`) est installée dans
`E:\Battle Aces (Beta)\Other Tools\AssetRipper_win_x64`. Elle est pilotée en
headless par son API HTTP locale (port **10150**), avec
`AssetRipper.Settings.json` comme source de vérité :

- `ScriptContentLevel=Level2` ou `Level3` ;
- `ScriptExportMode=Hybrid` ;
- export des assets illisibles, textures d'origine et séparation des meshes
  statiques activés.

Deux exports ont été produits depuis l'installation propre
`E:\Battle Aces (Beta)\default` :

| export | racine | contenu | DLL | usage |
|--------|--------|---------|-----|-------|
| Level3 | `unity\ripped_2026_2_0_0` | 55 678 fichiers, 20,82 Go, 14 080 `.asset`, 1 635 `.prefab`, 8 `.unity`, 11 424 YAML avec `MonoBehaviour` | 224 DLL, `RGame.dll` 3,77 Mo | assets, prefabs, scènes et étude du code |
| Level2 | `unity\ripped_2026_2_0_0_level2` | 55 537 fichiers, 20,78 Go, mêmes assets/prefabs/scènes, 11 424 MonoBehaviours | 86 DLL, `RGame.dll` 1,44 Mo (stubs) | **import Unity** |

Le Level3 est le plus fidèle pour les assets, mais ses DLL ne sont **pas**
importables telles quelles : Cecil échoue à réécrire certaines signatures de
tableaux locaux (`ArrayType.get_IsVector`, index hors bornes), et les
constructeurs reconstruits par Cpp2IL lèvent
`Cpp2IlInjected.AnalysisFailedException`. Le Level2 conserve les champs et les
constructeurs de base mais vide les corps de méthode ; c'est acceptable pour
ouvrir le projet, inspecter les scènes/prefabs et préparer la migration Unity 6.

#### Cause racine du crash Unity

Le crash ne venait pas d'une limite générale de la sérialisation Unity : des
tests dans `unity\test_generic_2022` (base générique, tableau générique,
base générique auto-référente à deux paramètres) sérialisent et rechargent
correctement en 2022.3.40f1. Il est spécifique aux types récupérés de `RGame.dll` :

- `Uncapped.AlertEventRequirementElement` dérive de
  `Uncapped.IntegerElement<AlertEventRequirementElement, AlertEventRequirementTable>` ;
- Unity/Mono ne peut pas construire sa vtable :
  `TypeLoadException: VTable setup of type Uncapped.AlertEventRequirementElement failed` ;
- l'import de l'asset `AlertEventRequirementTable.asset` affichait
  `The class 'Uncapped.AlertEventRequirementElement' could not be instantiated!`,
  puis un `SIGSEGV` en désérialisant `_elements`.

Le même crash a été reproduit de façon minimale dans
`unity\test_rgame_2022` en chargeant `RGame.dll` comme plugin et en appelant
`Activator.CreateInstance` sur le type, sans passer par l'import complet.

#### Correctif Cecil (`unity\ctor_patch`)

Le patcher `unity\ctor_patch\Program.cs` a été réécrit pour :

1. rattacher les classes concrètes « plain » (non `UnityEngine.Object`) dont
   la base immédiate est générique directement à `System.Object` ;
2. copier dans la classe les champs sérialisés de la base générique, avec
   substitution des paramètres génériques (`_id`, `_edit`, etc.) ;
3. supprimer les contraintes génériques devenues invalides : sans cela,
   `IntTable<AlertEventRequirementElement, AlertEventRequirementTable>` lève
   `TypeLoadException: Invalid generic instantiation ... IntTable`2` après le
   reparentage de l'élément ;
4. reconstruire les `.ctor()` manquants, vides, en simple `ret`, ou qui lèvent
   `AnalysisFailedException`, en appelant le constructeur de base ; les
   `.cctor` vides sont également réparés ;
5. conserver les tables `IntTable<,>` génériques (elles se chargent
   correctement une fois les contraintes retirées).

Commande type (les DLL d'origine sont sauvegardées hors du dossier importé) :

```
dotnet unity\ctor_patch\bin\Release\net10.0\ctor_patch.dll `
  <entree.dll> <sortie.dll> `
  "...\ExportedProject\Assets\Plugins" `
  "C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\Managed" `
  "C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\Managed\UnityEngine"
```

Résultats Level2 :

- `RGame.dll` : 144 types reparentés, 337 champs copiés, 150 constructeurs
  remplacés, 429 ajoutés, 144 `.cctor` réparés ;
- `RGame.Generated.dll` : 11 types reparentés, 22 champs, 44 constructeurs
  remplacés, 1 ajouté, 1 265 `.cctor` ;
- `RGame.Collections.dll` : 4 types reparentés, 8 champs, 7 constructeurs
  remplacés, 17 ajoutés, 7 `.cctor` ;
- les références finales pointent vers `mscorlib` ; aucun
  `System.Private.CoreLib` (une première version du patcher l'avait introduit
  via le résolveur .NET 10 et Unity refusait alors de charger l'assembly) ;
- les DLL patchées remplacent `RGame.dll`, `RGame.Generated.dll` et
  `RGame.Collections.dll` dans `ExportedProject\Assets\Plugins` ; les
  originales sont dans `AuxiliaryFiles\original_plugins_level2`. Ne jamais
  laisser un `*.patched.dll` à côté de l'originale : Unity verrait deux
  assemblys de même nom.

Validation dans Unity 2022.3.40f1 (`unity\test_rgame_2022`) :

- `ScriptableObject.CreateInstance<AlertEventRequirementTable>()` et
  `Activator.CreateInstance<AlertEventRequirementElement>()` réussissent ;
- l'asset créé contient `_elements`, `_id` et `EventName` ;
- après rechargement du projet, aucun `TypeLoadException`, `VTable` ou
  `SIGSEGV` ; les champs sont relus.

Limites à documenter :

- le Level2 est un **stub** : les méthodes du jeu sont vides ; le projet sert
  à l'inspection et à la migration, pas à exécuter le jeu ;
- le reparentage supprime les interfaces/méthodes héritées de la base
  générique pour les classes sérialisées ; c'est un compromis de
  sérialisation, pas une reconstruction fidèle du code ;
- le Level3 reste la référence pour l'étude du code et des assets ; ne pas
  copier ses DLL patchées dans le projet Level2 ;
- l'import Level2 en 2022.3.40f1 est terminé (log
  `unity\import_level2_2022.log`, `-disable-assembly-updater`, code 0).

#### Import 2022.3.40f1 et validation des scènes/tables

L'import du projet Level2 avec l'éditeur exact `2022.3.40f1` s'est terminé
avec succès : le log contient « Exiting batchmode successfully now! » et le
code de retour est 0. Aucune des erreurs qui bloquaient l'ancien export
(`could not be instantiated`, `TypeLoadException`, `VTable setup`, SIGSEGV)
n'apparaît. Les seuls messages non bloquants sont des avertissements
AssetRipper « Main Object Name ... does not match filename » et l'effet natif
d'AudioMixer « Effect Demo Equalizer » introuvable.

Le script `Assets/Editor/QAValidate.cs` (résultat
`unity\qa_validate_level2.txt`) a ouvert les 8 scènes et compté les composants
par réflexion, puis rechargé les tables et les prefabs :

| scène | racines | objets | MonoBehaviours | scripts manquants | renderers |
|-------|---------|--------|----------------|-------------------|-----------|
| `RGameMenuScene.unity` | 1 | 82 | 11 | 0 | 65 |
| `RGameInit.unity` | 8 | 42 | 91 | 0 | 0 |
| `RGame1v1.unity` | 21 | 1 825 | 836 | 0 | 455 |
| `RGame2v2.unity` | 15 | 2 243 | 1 184 | 0 | 997 |
| `RGameManagers.unity` | 3 | 30 | 88 | 0 | 0 |
| `RGamePlane.unity` | 10 | 254 | 165 | 0 | 74 |
| `RGamePlaneLarge.unity` | 12 | 1 178 | 877 | 0 | 272 |
| `RGameTemplate.unity` | 17 | 1 674 | 1 184 | 0 | 393 |

Les tables les plus sensibles se désérialisent correctement, avec leurs
éléments et leurs champs de base copiés :

- `AlertEventRequirementTable` : 68 éléments, premier `_id=1`,
  `EventName=TechFoundryStarted` ;
- `AIProfileTable` : 63 éléments, premier `_id=1`, nom
  « Reserved ID for other native non data driven AI » ;
- `AlertEventTable` : 52 éléments ; `AbilityTable` : 34 éléments.

Le projet contient 1 635 prefabs ; trois prefabs représentatifs
(`AlertAdvancedFoundryStarted`, `AbilityButton`, `AdvancedMortar_Idle`) se
chargent avec 0 script manquant. Comptages AssetDatabase : 1 259 matériaux,
2 570 textures, 740 meshes, 467 animations.

L'avertissement AudioMixer vient d'un effet natif « Effect Demo Equalizer »
présent dans le mixer et non exporté par AssetRipper ; il est sans effet sur
les scènes. Si le bruit dans la console gêne, retirer cet effet du mixer dans
l'éditeur, sans toucher aux assets du jeu.

---

## 5bis. Client LAN graphique (éditeur et standalone)

### Objectif

Le démarrage complet du jeu reste bloqué par l'IL invalide de
`RGameInit`/`RGameSingleton` : le menu de secours s'affiche, mais il n'est pas
utilisable comme client réseau fiable. Un client IMGUI dédié a donc été ajouté
pour tester FrontEmu en **1v1 et 2v2**, avec un vrai rendu graphique, sans
dépendre du chemin de démarrage du jeu.

Le client permet de :

- se connecter au flux duplex `/front_pb.FrontService/FrontConnection` ;
- se connecter avec une identité Steam/SmartSteamEmu et un deck ;
- créer ou rejoindre un salon 1v1/2v2 ;
- se déclarer prêt, lancer la partie, quitter le salon ou se déconnecter ;
- suivre le profil, les membres, l'endpoint de partie et le journal ;
- masquer/afficher le panneau avec **F2**.

Le code de référence est versionné dans
[`serveur/lantest_unity/`](serveur/lantest_unity/) ; les projets Unity
eux-mêmes restent hors du dépôt `work`.

### gRPC et messages protobuf

La pile gRPC récupérée par AssetRipper ne fonctionne pas correctement. Elle a
été remplacée par les assemblies officielles suivantes :

| assembly | version | taille |
|----------|---------|--------|
| `Grpc.Core.dll` | 2.46.6 | 484 632 octets |
| `Grpc.Core.Api.dll` | 2.46.6 | 59 672 octets |
| `Google.Protobuf.dll` | 3.15.8 | 390 248 octets |
| `grpc_csharp_ext.dll` | plugin natif officiel | 12 684 056 octets |
| `grpc_csharp_ext.x64.dll` | plugin natif officiel | 12 684 056 octets |

Les deux plugins natifs sont dans `Assets/Plugins/x86_64/` et ont **Editor**
et **Standalone Win64** activés. Leur `.meta` est indispensable : sans
l'activation Win64, le player échoue avec `DllNotFoundException`. Le plugin
retail d'origine est archivé dans
`unity\ripped_2026_2_0_0\_archive\grpc_csharp_ext.retail.dll`.

Les accesseurs de `RGame.Generated` lèvent `InvalidProgramException`
(confirmé sur `CommonPb.SteamLoginRequestData:set_PlayerName`). Le client
utilise donc `LanTestMessages.dll`, généré depuis les copies de schémas
`serveur/lantest_proto` avec les namespaces `LanTest.*`. Les sources et la
procédure de génération sont dans
[`serveur/lantest_cs/README_FR.md`](serveur/lantest_cs/README_FR.md). La DLL
n'est pas versionnée (`.gitignore` exclut les `*.dll`).

Le client n'utilise pas le `FrontServiceClient` généré : il construit
manuellement la méthode duplex
`Method<FrontServerConsumer, FrontClientConsumer>` et appelle
`Channel.CreateCallInvoker().AsyncDuplexStreamingCall`. Cela évite les
problèmes de marshalling de la pile récupérée.

### Test dans l'éditeur

La sonde `Assets/Editor/PlayProbe.cs` charge `RGameInit` et le préfab
`MainMenu.prefab`, puis ajoute un ou deux composants `LanTestClient`. Le
client dessine son propre fond sombre et masque le menu de secours ; celui-ci
reste chargé pour vérifier l'import. Les variables d'environnement principales
sont :

| variable | rôle |
|----------|------|
| `PLAYPROBE_SCENE` | scène à ouvrir, en général `Assets/RGame/Scenes/System/RGameInit.unity` |
| `PLAYPROBE_UI` | préfab de fond, en général `Assets/MainMenu.prefab` |
| `PLAYPROBE_LAN=1` | active le client LAN |
| `PLAYPROBE_LAN_AUTOCONNECT=1` | connexion automatique après 1 s |
| `PLAYPROBE_LAN_SEQUENCE=1` | enchaîne login -> salon -> prêt |
| `PLAYPROBE_LAN_START=1` | lance la partie côté hôte |
| `PLAYPROBE_LAN_SECOND=1` | crée un second client avec 2 s de délai |
| `PLAYPROBE_NAME` / `PLAYPROBE_STEAM` | identité du premier client |
| `PLAYPROBE_NAME2` / `PLAYPROBE_STEAM2` | identité du second client |
| `PLAYPROBE_MODE` | `1v1` ou `2v2` |
| `PLAYPROBE_DECK` / `PLAYPROBE_DECK2` | identifiants d'unités du deck |
| `PLAYPROBE_SHOT_AT` / `PLAYPROBE_DURATION` | instant de capture et durée |

Exemple complet (deux clients 1v1) :

```powershell
$p = 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject'
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Unity.exe'
$env:PLAYPROBE_SCENE = 'Assets/RGame/Scenes/System/RGameInit.unity'
$env:PLAYPROBE_UI = 'Assets/MainMenu.prefab'
$env:PLAYPROBE_SCREENSHOT = 'E:\BattleAces_lan_editor.png'
$env:PLAYPROBE_DURATION = '40'
$env:PLAYPROBE_SHOT_AT = '22'
$env:PLAYPROBE_BUILTIN = '1'
$env:PLAYPROBE_LAN = '1'
$env:PLAYPROBE_LAN_AUTOCONNECT = '1'
$env:PLAYPROBE_LAN_SEQUENCE = '1'
$env:PLAYPROBE_LAN_START = '1'
$env:PLAYPROBE_LAN_SECOND = '1'
$env:PLAYPROBE_NAME = 'EditorOne'
$env:PLAYPROBE_STEAM = '1111'
$env:PLAYPROBE_NAME2 = 'EditorTwo'
$env:PLAYPROBE_STEAM2 = '2222'
$env:PLAYPROBE_MODE = '1v1'
$env:PLAYPROBE_DECK = '74,75'
$env:PLAYPROBE_DECK2 = '76,77'
& $unity -disable-assembly-updater -projectPath $p `
  -executeMethod PlayProbe.Run -logFile 'E:\BattleAces_lan_editor.log'
```

Le journal du client est écrit dans `E:\BattleAces_lan_client.log` (ou le
chemin passé avec `-lanLog` dans le build autonome).

### Build autonome

Le build du projet principal échoue car `UnityEngine.UI.dll` et
`Unity.TextMeshPro.dll` sont des assemblies éditeur qui référencent
`UnityEditor.CoreModule` :

```
ArgumentException: The Assembly UnityEditor.CoreModule is referenced by
UnityEngine.UI ('Assets/Plugins/UnityEngine.UI.dll'). But the dll is not
allowed to be included or could not be found.
```

Un projet propre a donc été créé :
`E:\Battle Aces (Beta)\unity\LanTestClient_2022`. Il contient uniquement
`LanTestClient`, `LanTestMessages`, les DLL gRPC officielles, les plugins
natifs et la scène `LanTest`. Le build utilise **Mono**, pas IL2CPP :

```powershell
$p = 'E:\Battle Aces (Beta)\unity\LanTestClient_2022'
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -disable-assembly-updater `
  -projectPath $p -executeMethod LanTestBuild.Build `
  -logFile 'E:\BattleAces_lantest_clean_build.log'
```

Sortie validée :
`E:\Battle Aces (Beta)\unity\LanTestBuild\BattleAcesLanTest.exe`
(build Windows x64, environ 94 Mo). Deux instances se lancent avec des logs
séparés :

```powershell
$exe = 'E:\Battle Aces (Beta)\unity\LanTestBuild\BattleAcesLanTest.exe'
& $exe -lanName BuildOne -lanSteam 3333 -lanAuto -lanSequence -lanStart `
  -lanPort 10148 -lanLog 'E:\BattleAces_lan_build1.log'
& $exe -lanName BuildTwo -lanSteam 4444 -lanAuto -lanSequence `
  -lanDelay 2 -lanPort 10148 -lanLog 'E:\BattleAces_lan_build2.log'
```

Options : `-lanHost`, `-lanPort`, `-lanName`, `-lanSteam`, `-lanDeck`,
`-lanLog`, `-lanDelay`, `-lanAuto`, `-lanSequence`, `-lanStart`, `-lan2v2`,
`-lanNoPanel`, `-lanBackground`.

Le client active `Application.runInBackground` : plusieurs instances peuvent
tourner sur la même machine sans que la fenêtre active soit seule à avancer.
Avec `-lanSequence -lanStart`, l'hôte attend que le salon soit complet et que
le serveur passe en `GameReadyToStart` (2 joueurs en 1v1, 4 en 2v2) avant
d'envoyer `start_game`.

### Validation du 23/10/2026

- **Éditeur** : `EditorOne/1111` + `EditorTwo/2222` -> salon 1v1 à 2 membres
  -> `GameReadyToStart` -> `GameStarting` ->
  `GAME CREATED lan-game-1 127.0.0.1:10148 mode=Mode1V1` ;
- **Build autonome 1v1** : `BuildOne/3333` + `BuildTwo/4444` -> même
  séquence ; login, création/jointure, prêt et départ OK ; le plugin natif
  gRPC se charge dans le player, aucune `DllNotFoundException` ;
- **Build autonome 2v2 à 4 clients** : `ArenaOne/6001` à `ArenaFour/6004`
  rejoignent le même salon `Mode2V2` (slots 0 à 3), passent
  `GameReadyToStart`, puis `GameStarting` et
  `GAME CREATED lan-game-1 127.0.0.1:10148 mode=Mode2V2` ; les quatre
  fenêtres restent actives malgré une seule au premier plan ;
- les notifications de salon tardives après `GameStart` sont ignorées pour
  éviter de réafficher un lobby déjà fermé ;
- `LobbyClosedNotification` est traité pour `GameStart`, `Disbanded` et
  `Kicked` ; le bouton **Leave lobby** envoie `leave_lobby` (chemin serveur
  déjà validé par `smoke_lobby_capacity.py` et `test_patches.py`) ;
- **QA Unity après les changements** : 8 scènes, **0 script manquant**,
  1 635 prefabs, tables **68 / 63 / 52 / 34** ;
- captures locales (non versionnées) :
  `E:\BattleAces_lan_editor_final3.png` (éditeur),
  `E:\BattleAces_lan_build_final_pair2.png` (1v1),
  `E:\BattleAces_lan_2v2_four_grid_final.png` (2v2, 4 clients).

### Limites

- Le vrai démarrage du jeu (`RGameInit`/`RGameSingleton`) reste non résolu ;
  le client LAN ne remplace pas le jeu complet.
- Le menu de secours importé tel quel contient des éléments superposés, des
  blocs TMP noirs et des sous-menus parasites ; il n'est pas utilisé dans le
  build autonome.
- Le projet principal ne peut pas produire de player tant que les assemblies
  UGUI/TMP éditeur sont présentes ; utiliser le projet propre pour le build.
- Aucun PNG n'est suivi par git.

---

## 6. Journal daté

### 21/10/2026 — audit de démarrage

- ajout de `serveur/analysis/front_timeline.py` (`--sessions`, `--types`,
  `--startup`, `--unanswered`) ;
- séquence de démarrage reconstituée et croisée avec `Player.log` ;
- audit des 33 types client / 41 types serveur : un seul type client non
  traité (`force_matchmaking_batch`) ;
- champs du `login_response` audités : piste « daily login rewards » étudiée
  puis écartée pour le menu flou (effet de focus des cartes), quêtes vides,
  `cosmetic_loadout` vide ;
- actions de salon `update_member`, `promote_host`, `kick_member` ajoutées ;
- correctif LAN : handle de salon aligné sur l'identité de login
  (`landing_claim` + `new_lobby_state`), sinon deux membres peuvent porter le
  même `steam_id` quand l'un a été décalé au login ;
- `smoke_lobby_actions.py` : 6/6 exécutions OK dans les deux ordres
  d'identité (hôte décalé ou invité décalé) ;
- `smoke_lan.py`, `smoke_lobby.py`, `test_patches.py` : OK (non-régression) ;
- `test_patches.py` : tous les tests passent.

### 21/10/2026 — passe UI menus et partie personnalisée

- OPTIONS (4 onglets + FERMER), INFOS RANGS, CONTRATS, SAISON 0, DECK,
  COSMÉTIQUES (9 catégories), AMIS : tous ouverts/fermés sans crash ;
- deck : sauvegarde réelle (`save_deck_request` -> `save_deck_response
  save_ok:true`, avec confirmation d'écrasement) ; chargement local
  (télémétrie `LOAD_SAVED`, pas de requête serveur) ;
- cosmétiques : liste/aperçu OK par catégorie ; **filtre HS** (le choix ferme
  le menu et clique l'item dessous, « Tout » reste coché) ; items non
  possédés -> ÉQUIPER sans effet, pas de `save_cosmetic_loadout_request` ;
- amis : liste vide, INVITER -> « Aucun ami en jeu. » (émulateur Steam) ;
- partie perso : création 1v1, changement 2v2, invité gRPC, prêt, départ,
  match (QG posé, simulation qui avance), abandon, résultat ;
- double-clic 1v1 : un seul `join_matchmaking_queue` (pas de double file) ;
- post-partie : résultat -> Baptême du feu (0/1, abandons non comptés) ->
  Contrats (vides) -> Sentier de la guerre (verrouillé) -> menu ;
- F1 clavier ignoré ; bouton F1 à l'écran + ABANDON à la souris OK ;
- « flou » du menu = effet de focus des cartes (survolée nette, autres
  floues), pas un bug persistant ;
- ajout de `smoke_custom_guest.py` (invité gRPC pour la partie perso UI).

### 21/10/2026 — capacités de salon et garde `change_mode`

- `smoke_lobby_capacity.py` (5 clients gRPC, journal dédié
  `smoke_lobby_capacity.log`) : 1v1 plafonné à 2, 2v2 plafonné à 4 ; le
  joueur en trop crée son propre salon (aucun salon à 3 joueurs en 1v1) ;
- départ de l'hôte d'un salon à 2 : le joueur restant est promu hôte
  (`host_handle` + `is_host` recalculés) ;
- dernier joueur : dissolution + `lobby_closed_notification DISBANDED` ;
- `change_mode` 1v1 refusé à 4 puis 3 joueurs (le mode 2v2 est conservé),
  autorisé à 2 joueurs (statut FULL) ;
- `smoke_lan.py` écrit maintenant dans `smoke_lan.log` (comme les autres
  tests) pour ne plus polluer `front_emu.log` ;
- non-régression : `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py`, `smoke_lobby_capacity.py` OK.

### 21/10/2026 — groupes (`party`) et `PartyDisbandedNotification`

- suivi des groupes formés par les invitations acceptées
  (`PARTIES` / `PARTY_OF`) ; la réponse d'acceptation liste désormais tous
  les membres, pas seulement l'hôte et l'invité ;
- `disband_party_notification` du chef -> `party_disbanded_notification` aux
  autres membres ; le client vide `Party` (+0x178) et remet le statut de
  matchmaking à zéro (cas 26 de `ProcessMessage`, `0x183E3A7B9`) ;
- déconnexion du chef -> dissolution du groupe + notification aux membres
  restants ; déconnexion d'un membre simple -> retrait silencieux ;
- exclusion d'un membre -> retrait du groupe (+ notification au membre exclu) ;
- défaut latent corrigé : `PartyInviteReplyResponse` utilise le champ
  `inParty`, pas `in_party` ; l'ancien code levait une exception et aucune
  réponse d'acceptation n'était envoyée ;
- `smoke_party.py` (3 clients gRPC, journal dédié `smoke_party.log`) : groupe
  de 2 puis de 3, dissolution explicite, déconnexion du chef : OK ;
- non-régression : `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py`, `smoke_lobby_capacity.py` OK.

### 21/10/2026 — 2v2 personnalisé à 4 joueurs (hôte UI + 3 invités gRPC)

- `smoke_custom_guest.py --count 3 --mode 2 --hold 120` : trois invités
  gRPC avec le même `steam_id` (décalés par `identity_for`) rejoignent le
  salon 2v2 ouvert dans l'UI ; le dernier `create_lobby_request` indique
  « REJOINT le salon de 'lego37' (4/4 joueurs) » ;
- UI : Équipe 1 = lego37 + Invite2, Équipe 2 = Invite1 + Invite3 ; les trois
  invités prêts, LANCER UNE PARTIE actif ;
- GameData : `mode=2`, 4 armées, 2 alliances (0 = lego37/Invite2, 1 =
  Invite1/Invite3), carte `RGame2v2.unity`, 64 entités, 34 capacités,
  build 37822 api 32, `initial_actions=30`, 3588 frames ;
- chargement OK, QG de l'hôte posé, timer 09:56 -> 08:41 et ressources
  486 -> 2303 ; les armées des invités restent inactives (pas de canal
  partie) ;
- sortie F1 -> QUITTER -> confirmation RETOUR AU MENU PRINCIPAL -> OUI ->
  menu, sans écran de résultat (chemin différent de l'ABANDON 1v1) ;
- non-régression : `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py`, `smoke_lobby_capacity.py`, `smoke_party.py` OK.

### 21/10/2026 — Unity : projet 2022.3.40f1, licence 2022.3.76f1, copie Unity 6

- projet vide 2022.3.40f1 créé sur E: (code 0, log
  `create_2022_3_40f1.log`) ;
- migration 2022.3.76f1 **refusée par la licence** : build Extended LTS
  nécessitant Unity Industry/Enterprise, code 198, projet inchangé
  (`ProjectVersion.txt` = 2022.3.40f1) ;
- copie `BattleAces_6000_6_7f1` créée sans `Library`/`Logs`/`Temp`/`obj`
  (0,05 Mo) puis ouverte avec 6000.6.7f1 : **OK**, version 6000.6.7f1,
  code 0, log `migrate_6000_6_7f1.log`, aucune erreur de compilation/shader ;
- aucun prefab ni asset du jeu dans le projet : la consigne de non-conversion
  des prefabs reste à exercer sur un vrai projet.

### 21/10/2026 — garde `change_mode` en UI et serveur stale

- salon 2v2 4/4 (hôte UI lego37 + Invite1/2/3 gRPC) ; clic sur 1v1 ;
- premier essai : serveur 10148 PID 2236 démarré à 16:22:51, **avant** le
  garde (`front_emu.py` modifié à 17:10:12, commit `f342dc8`) ; le serveur a
  accepté `MODE_1V1` avec 4 membres ; `Player.log` :
  `ArgumentOutOfRangeException: Lobby player Invite2 has role slot 2 with only
  2 available slots` -> « ERREUR INATTENDUE » et retour menu ;
- redémarrage du serveur (PID 16284, 18:01:32, code courant), relance du jeu,
  salon 2v2 4/4 recréé ; clic 1v1 à 18:03:30 -> `change_mode refuse : 4
  joueur(s) pour un mode a 2 place(s)` ; l'UI reste en 2v2 avec 4 membres,
  aucun écran d'erreur ;
- preuves locales : `serveur/analysis/change_mode_guard_4p_20261021.txt`
  (échec) et `change_mode_guard_4p_OK_20261021.txt` (succès), captures
  `shot_guard_new_full.png` / `shot_guard_new_1v1.png` ;
- leçon : redémarrer FrontEmu après chaque modification de `front_emu.py`.

### 21/10/2026 — 1re partie 1v1 à froid avec le serveur courant

- client relancé à 18:01:49 (SmartSteamLoader), serveur 10148 PID 16284
  (18:01:32, code courant avec le garde `change_mode`) ;
- partie personnalisée 1v1 avec un invité gRPC (`--count 1 --mode 1`) :
  chargement, QG posé, timer 09:23 -> 09:00, ressources 1277/750 ;
- F1 1v1 : OPTIONS / ABANDON / QUITTER ; ABANDON -> `end_of_game_request`
  à 18:14:14 (`winning_alliance_id: 1`, frame 1688, mode=1) -> écran
  « RÉSULTAT DE LA PARTIE / 1v1 / lego37 CONTRE Invite (2) » -> CONTINUER ->
  menu ;
- différence 2v2 : F1 = OPTIONS / REDÉMARRER / QUITTER ; QUITTER ->
  confirmation RETOUR AU MENU PRINCIPAL -> OUI -> menu, sans résultat ;
- le correctif `debug_game_speed` tient donc sur la **première partie après
  un lancement frais** avec le serveur courant ; captures
  `shot_cold_1v1_game2.png` (QG posé) et `shot_cold_1v1_result.png`.

### 21/10/2026 — échange de slots 2v2 répercuté sur le GameData

- constat (18:47) : après le drag de l'hôte vers le slot 1, le salon affiche
  bien Équipe 1 = Invite1 + Invite2 / Équipe 2 = lego37 + Invite3, mais le
  GameData servi reste celui du témoin (`lego37 + Invite2` contre
  `Invite1 + Invite3`) ; les dumps 03 et 04 (18:47:08) sont identiques ;
- cause : `prepare_lobby_game_data` affectait les joueurs aux armées dans
  l'ordre d'arrivée (`lb.peers`), alors que l'armée `i` porte l'alliance
  `i % 2` et le point de départ de la carte ;
- correctif : affectation par `role_slot` (repli sur le premier slot libre si
  le slot est absent ou en double), journal `armee i (slot s) : army_id=...` ;
- tests : `smoke_lobby_capacity.py` étape 5b (2v2, 4 clients gRPC) ->
  armées `[B, A, C, D]`, alliances `[0, 1, 0, 1]`, puis échange inverse ;
  `smoke_lobby_actions.py` étape 2c (1v1) -> `[invité (slot 0), hôte (slot 1)]` ;
- **validation en UI (21/10 23:07-23:12)** : serveur 10148 redémarré avec le
  code corrigé (PID 8848, 22:54), client reconnecté, salon 2v2 4/4
  (`smoke_custom_guest.py --count 3 --mode 2 --hold 900`, PID 37348) ;
  drag de la carte `lego37` de l'Équipe 1 vers l'Équipe 2 (slot 1) ->
  `update_member : 'lego37' role=1 slot=1 (echange avec 'Invite1')` ;
  l'UI affiche Équipe 1 = Invite1 + Invite2 / Équipe 2 = lego37 + Invite3
  (`lobby_2v2_swap_before_start.png`) ;
- clic sur LANCER UNE PARTIE (le premier clic à 23:10 n'a pas été pris, il a
  fallu ramener la fenêtre au premier plan puis glisser le curseur avant de
  cliquer) -> match lancé à 23:12:38, GameData servi (dump
  `02_20261021-231238_mode2.json`) :
  armée 0 / slot 0 / alliance 0 = Invite1, armée 1 / slot 1 / alliance 1 =
  lego37, armée 2 / slot 2 / alliance 0 = Invite2, armée 3 / slot 3 /
  alliance 1 = Invite3 ; `alliances = [[0, 2], [1, 3]]` ;
- en jeu (`ingame_2v2_swap_01.png`, `ingame_2v2_swap_tab.png`) : la barre du
  bas montre `lego37` en vert (soi-même), `Invite1 (2)` et `Invite2 (3)` en
  rouge (ennemis) — avec l'ancien ordre d'arrivée, l'ennemi aurait été
  `Invite1` + `Invite3` ; l'en-tête de l'allié `Invite3` est masqué par
  l'infobulle « SUPER MORTIER » (souris laissée sur une unité), mais la
  couleur bleue de sa carte et l'absence d'`Invite3` côté ennemi confirment
  l'équipe. Leçon : parquer la souris hors des cartes avant toute capture ;
- la partie s'est terminée pendant la nuit (retour au menu à 04:37), sans
  erreur serveur ; suite QA à reprendre sur les menus et le démarrage.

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

`serveur/frontemu/smoke_lobby_actions.py` : test gRPC des actions de salon
(`update_member`, `promote_host`, `kick_member`, changement de mode direct
sans `leave_lobby`), journal dédié `smoke_lobby_actions.log` pour ne pas
polluer `front_emu.log`.

`serveur/frontemu/smoke_lobby_capacity.py` : test des limites de salon
(1v1 = 2 joueurs, 2v2 = 4), promotion de l'hôte, dissolution et garde
`change_mode`, plus l'échange de slots en 2v2 (les armées du GameData suivent
`role_slot` : `[B, A, C, D]`, alliances `[0, 1, 0, 1]`). Serveur interne sur le
port 10196, 8 workers (5 flux `FrontConnection` ouverts en parallèle), journal
dédié `smoke_lobby_capacity.log` :

```bat
python serveur\frontemu\smoke_lobby_capacity.py
python serveur\frontemu\smoke_lobby_capacity.py --externe --port 10148
```

`serveur/frontemu/smoke_lan.py` : test LAN à deux clients gRPC (identités
distinctes, même salon, même `create_game_response`, GameData 2 armées).
Serveur interne sur le port 10198, ou `--externe` pour un serveur déjà lancé ;
journal dédié `smoke_lan.log`.

`serveur/frontemu/smoke_party.py` : test du groupe (invitations, acceptation,
dissolution par le chef, déconnexion du chef) avec trois clients gRPC.
Serveur interne sur le port 10195, journal dédié `smoke_party.log` :

```bat
python serveur\frontemu\smoke_party.py
python serveur\frontemu\smoke_party.py --externe --port 10148
```

`serveur/frontemu/smoke_custom_guest.py` : invité(s) gRPC pour une **partie
personnalisée ouverte dans l'UI**. À lancer quand l'hôte est sur l'écran
PARTIE PERSONNALISÉE avec un salon 1v1 ou 2v2 :

```bat
python serveur\frontemu\smoke_custom_guest.py --port 10148 --hold 30
python serveur\frontemu\smoke_custom_guest.py --port 10148 --count 3 --mode 2 --hold 120
```

Le script se connecte au FrontEmu externe, se fait décaler par `identity_for`,
rejoint le salon de l'hôte, envoie `ready_to_start` et maintient les
connexions. `--count 3 --mode 2` crée les trois invités du test 2v2 (le
dernier doit voir 4 membres). Les invités n'ont pas de canal partie : leurs
armées restent inactives ; pour un vrai match à quatre, utiliser quatre
clients UI sur deux machines.

## 22/10/2026 — QA des menus (client relancé à 06:39)

Client relancé par SmartSteamLoader (PID 27516, loader 24644), login à
06:39:54 sur le FrontEmu 10148 (PID 8848). Tous les écrans ci-dessous ont été
ouverts par l'UI réelle, captures locales `serveur/analysis/qa_*.png`.

### Écrans vérifiés

| Écran | Résultat |
| --- | --- |
| ACENET (en-tête) | pas un bouton, aucun panneau attendu |
| INFOS RANGS | panneau OK, ligues FER -> ACE DES ACES et seuils |
| CONTRATS | panneau OK mais **vide** : « 0 actif(s) / 0 terminé(s) », « Aucun contrat à afficher. » (aucun proto contrat) |
| Top quotidien | **aucun panneau, aucune requête serveur** |
| Top saisonnier | **aucun panneau, aucune requête serveur** |
| SAISON 0 | Sentier de la guerre OK : 40 tuiles (20 paliers x gratuit/premium), 0/1000 XP, récompenses verrouillées ; flèches G/D fonctionnelles |
| DECK D'UNITÉS | éditeur OK ; sauvegarde sur emplacement occupé -> confirmation puis `save_deck_request` -> `save_deck[0]` ; sur emplacement vide -> `save_deck[1]` sans confirmation ; `save_deck_response { save_ok: true }` |
| OBJETS COSMÉTIQUES | catégories OK (matrice, base, ouvrier, coup de grâce, camouflage, avatar, bannière, emotes) ; équiper une bannière -> `save_cosmetic_loadout_request { banner { id: 113 } }` + télémétrie ; le client renvoie aussi `save_selected_deck_request` |
| AMIS | **aucun panneau, aucune requête** (badge « 1 » affiché) ; social Steam indisponible sous SmartSteamEmu |
| OPTIONS | 5 onglets OK (GRAPHISMES, AUDIO, JOUABILITÉ, RACCOURCIS, GÉNÉRAL) ; réglages persistants ; région : **Europe seule** ; bouton PARAMÈTRES PAR DÉFAUT non cliqué (changerait la résolution) |
| QUITTER | dialogue « QUITTER / Retour bureau » ; ANNULER ramène au menu |

### Points relevés (à traiter ou à documenter)

1. **Onglet TAG** des cosmétiques inerte (le clic ne change pas la catégorie,
   aucun élément affiché) ; les autres catégories répondent.
2. **Top quotidien / Top saisonnier / AMIS** : boutons sans effet et sans
   requête ; à raccorder au jour où le backend social/classement existera.
3. **Fin de piste du battle pass** : en scrollant jusqu'au bout, les libellés
   de paliers se superposent (« 40 » et « 21 » au même endroit, « 29 » sous
   une tuile vide) — artefact de recyclage des tuiles, sans impact serveur.
4. **CONTRATS vide** : le protocole front ne contient aucun message contrat ;
   l'écran restera vide tant qu'un flux dédié n'est pas ajouté.
5. Le menu n'émet aucune requête pour les écrans purement locaux ; seuls les
   decks et cosmétiques déclenchent des messages (`save_deck_request`,
   `save_selected_deck_request`, `save_cosmetic_loadout_request`).
6. Le client a été fermé proprement à 13:27 (fin de session, pas un crash) ;
   les tests restants (files de matchmaking, QUITTER -> bureau, didacticiel)
   demandent un relancement.

### Reste à tester sur les menus

- file 1v1 / 2v2 / 2v1A : entrée en file, partie trouvée (le serveur sert une
  partie contre IA), annulation/retour ;
- QUITTER -> Retour bureau (fermeture réelle) ;
- GÉNÉRAL -> FAIRE LE TUTORIEL et REGARDER LA CINÉMATIQUE ;
- bascule de région (une seule valeur disponible) et PARAMÈTRES PAR DÉFAUT.

## 22/10/2026 — Cas limite : nouveau salon sans `leave_lobby` (corrigé)

Reproduit avec `serveur/analysis/qa_lobby_edges.py` (serveur interne, deux
clients gRPC) :

1. A crée un salon 1v1, B le rejoint (2/2).
2. B envoie un `create_lobby_request` **2v2 sans quitter** le 1v1.
3. Avant correctif, `LOBBIES` gardait B dans les deux salons ; A pouvait
   lancer son 1v1 et B recevait `create_game_response` +
   `lobby_closed_notification` alors qu'il venait de créer son propre 2v2.

Cause : le chemin `create_lobby_request` ne détachait pas le joueur de son
salon précédent. La correction ajoute `detach_from_previous_lobby()`, appelée
avant de créer/rejoindre : elle retire le joueur de l'ancien salon (promotion
de l'hôte suivant, diffusion du nouvel état, dissolution si vide), sans
toucher au salon cible si c'est déjà le sien (`keep=`).

Validation :

- `qa_lobby_edges.py` : après le changement, le 1v1 de A ne contient plus que
  A, le 2v2 de B contient B, et le lancement de A n'envoie plus rien à B ;
- `smoke_lobby_actions.py` : nouveau scénario 7 (« changement de mode direct
  sans leave_lobby ») -> OK, les 7 scénarios passent ;
- `smoke_lan.py`, `smoke_lobby_capacity.py`, `test_patches.py` : OK (aucune
  régression).

Le FrontEmu en écoute (PID 8848) tourne encore l'ancien code : à redémarrer
pour appliquer le correctif à l'UI, quand la machine est libre.
