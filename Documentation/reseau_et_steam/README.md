# Réseau et Steam — pile de communication du build retail

**Rôle** : documenter, pour permettre d'écrire du code, toute la pile de
communication du build retail `Battle Aces (Beta) - free` avec Steam et les
serveurs d'origine : boot, configuration, découverte, transport gRPC, contrats
front et partie, authentification Steam, modèle de confiance et recettes
d'implémentation.

**Public** : développeur qui doit reconstruire un serveur, un client de test,
un proxy ou une couche de sécurité. La documentation est orientée
implémentation : champs protobuf, octets, adresses, ordre des messages,
symptômes et correctifs.

**Ce que cette documentation n'est pas** :

- ce n'est pas une deuxième fiche « menus » : les écrans et le FlowGraph sont
  dans [`../ui_menus/`](../ui_menus/README.md) ;
- ce n'est pas une deuxième fiche « partie » : la simulation, les cartes et le
  HDRP sont dans [`../HDRP/`](../HDRP/README.md) ;
- ce n'est pas une deuxième cartographie de `RGame` : la vue par assemblys est
  dans [`../RGame/`](../RGame/README.md) ;
- ce n'est pas le journal du démarrage retail : il est dans
  [`../../demarrage/README_FR.md`](../../demarrage/README_FR.md) ;
- ce n'est pas le relais communautaire Resurrection : il est dans
  [`../../../relay/docs/`](../../../relay/docs/) et
  [`../../serveur/analysis/`](../../serveur/analysis/). Le relais TLS
  communautaire n'est **pas** représentatif du retail, qui parle en clair.

Cette documentation **complète** `Documentation/RGame/04_reseau_front_et_game.md`.
Elle corrige notamment l'ordre supposé du login : le client envoie d'abord
`steam_login_request`, pas `check_client_version`.

**Copie de référence** : `E:\Battle Aces (Beta)\default` est une copie quasi
pure du build livré (DLL Valve d'origine, aucun `steam_appid.txt`, configs non
éditées). Le dossier `Battle Aces (Beta) - free` est l'**installation de
test** : shim Steam, `steam_appid.txt = 480`, configs locales, captures
`h2_dumps` et SmartSteamEmu. Les deux partagent le même `GameAssembly.dll`.
Les affirmations « retail » sont vérifiées dans `default` ou dans
`GameAssembly.dll` ; les écarts du montage sont listés dans
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt).

---

## 1. Index

| Fiche | Contenu | Statut |
|---|---|---|
| [`01_pile_et_boot.md`](01_pile_et_boot.md) | processus, DLL réseau, chaîne `RGameSingleton` → `ServiceManager` → `FrontServerIntegration` → `ConnectToService` | complet |
| [`02_configuration_et_decouverte.md`](02_configuration_et_decouverte.md) | TOML, `-frontoverride`, environnements, adresse front, port jeu, discovery | complet |
| [`03_transport_grpc.md`](03_transport_grpc.md) | canal insecure, HTTP/2, framing, métadonnées, cycle de vie, erreurs | complet |
| [`04_contrats_front.md`](04_contrats_front.md) | `FrontConnection`, enveloppes, login Steam/debug, profil, decks, matchmaking, lobby | complet |
| [`05_contrats_game_et_discovery.md`](05_contrats_game_et_discovery.md) | `GameConnection`, `connect_request`, `join_game`, GameData, inputs, fin de partie, discovery | complet |
| [`06_steam_et_relais.md`](06_steam_et_relais.md) | Facepunch, App ID, ticket, shim `steam_api64.dll`, amis, rich presence | complet |
| [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md) | absence de TLS, identité déclarative, validation du ticket, menaces, exigences | complet |
| [`08_recettes_implementation.md`](08_recettes_implementation.md) | parseur de trames, serveur minimal, tests, TLS, validation Steam | complet |
| [`09_echecs_et_pieges.md`](09_echecs_et_pieges.md) | approches qui n'ont pas fonctionné, pièges de configuration et de protocole | complet |
| [`10_etat_limites_et_questions.md`](10_etat_limites_et_questions.md) | couverture, inconnues, contradictions résolues, prochaines mesures | complet |
| [`preuves/2026-10-31/`](preuves/2026-10-31/) | extraits bruts, hachages, configuration, chaîne de boot, comparaison copie livrée / montage | complet |

### 1.1 Documentation exhaustive de `RGame.Generated`

Les fiches `01`–`10` ci-dessus décrivent le **comportement observé** du retail.
La documentation [`rgame_generated/`](rgame_generated/README.md) décrit le
**contrat complet** du code protobuf/gRPC généré : 596 messages, 81
énumérations, 11 services, 2 060 champs. C'est la référence pour savoir ce que
le client est **capable** d'envoyer et de recevoir, au-delà de ce que FrontEmu
exerce.

| Fiche | Contenu |
|---|---|
| [`rgame_generated/README.md`](rgame_generated/README.md) | chiffres, répartition, index, niveaux de preuve, régénération |
| [`rgame_generated/01_modele_des_echanges.md`](rgame_generated/01_modele_des_echanges.md) | services, enveloppes, `oneof`, `MessageContext`, erreurs, version |
| [`rgame_generated/02_front.md`](rgame_generated/02_front.md) | les 32 + 32 cas du front |
| [`rgame_generated/03_game.md`](rgame_generated/03_game.md) | les 8 + 10 cas du jeu, `GameData`, lockstep, IA, reconnexion |
| [`rgame_generated/04_common_et_config.md`](rgame_generated/04_common_et_config.md) | identité, profil, progression, arbre des 55 configs |
| [`rgame_generated/05_services_serveur_et_bi.md`](rgame_generated/05_services_serveur_et_bi.md) | Account, Data, Party, Matchmaking, Reward, External, GameManager, Discovery, BI |
| [`rgame_generated/06_sim_et_flatbuffers.md`](rgame_generated/06_sim_et_flatbuffers.md) | enums `Sim`, structures, tables FlatBuffers, debug |
| [`rgame_generated/07_messages_sans_descripteur.md`](rgame_generated/07_messages_sans_descripteur.md) | les 56 messages sans `.proto` |
| [`rgame_generated/08_recettes_et_verification.md`](rgame_generated/08_recettes_et_verification.md) | régénérer, vérifier, décoder, reconstruire |
| [`rgame_generated/annexes/`](rgame_generated/annexes/README.md) | 18 annexes exhaustives générées |

### 1.2 Contrats opérationnels par service

La fiche `05` inventorie les enveloppes ; le dossier
[`services/`](services/README.md) explique **comment coder chaque service** :
qui ouvre le flux, quand, quels messages envoyer, quels champs remplir, quelle
réponse produire, quelles erreurs gérer et quel minimum implémentable.

| Fiche | Service | Contenu |
|---|---|---|
| [`services/README.md`](services/README.md) | les 11 | topologie, séquences de bout en bout, routage client → backend, règles communes |
| [`services/01_front_service.md`](services/01_front_service.md) | `FrontService` | login, profil, decks, file, lobby, progression |
| [`services/02_game_service.md`](services/02_game_service.md) | `GameService` | connexion, `GameData`, lockstep, IA, fin de partie |
| [`services/03_account_service.md`](services/03_account_service.md) | `AccountService` | session, profil, notes, progression, verrous |
| [`services/04_data_service.md`](services/04_data_service.md) | `DataService` | persistance, `LoginError`, social, `SteamWipe` inversé |
| [`services/05_discovery_service.md`](services/05_discovery_service.md) | `DiscoveryService` | environnements, tag 4 |
| [`services/06_external_service.md`](services/06_external_service.md) | `ExternalService` | Steam, A/B, juge, social, sondages |
| [`services/07_game_manager_service.md`](services/07_game_manager_service.md) | `GameManagerService` | création et versions de partie |
| [`services/08_game_manager_internal_game_service.md`](services/08_game_manager_internal_game_service.md) | `GameManagerInternalGameService` | enregistrement et arrêt d'une instance |
| [`services/09_matchmaking_service.md`](services/09_matchmaking_service.md) | `MatchmakingService` | file, deck courant, formation du match |
| [`services/10_party_service.md`](services/10_party_service.md) | `PartyService` | invitations, groupe, lobby, inventaire |
| [`services/11_reward_service.md`](services/11_reward_service.md) | `RewardService` | fin de partie, réconciliation, événement périodique, conversion client |

**Règle de référence** : les `.proto` de `serveur/frontemu/proto/` et les
`.recovered.proto` sont des sources **secondaires**. Ils aident à nommer les
champs, mais ne bornent pas le contrat. La référence exhaustive est le C# de
`work/DiffableCs/RGame.Generated`.

---

## 2. Niveaux de preuve

Les mêmes niveaux que dans le reste du dépôt :

| Niveau | Signification | Exemple |
|---|---|---|
| **prouvé** | lu dans un binaire, un dump ou un fichier, ou observé en exécution | `ChannelCredentials.Insecure` dans `ConnectToService` |
| **observé** | constaté dans un journal ou une capture, sans garantie que ce soit le seul chemin | `steam_login_request` en premier dans `h2_dumps` |
| **inféré** | déduction à partir de plusieurs faits concordants, sans observation directe | **aucun cas restant** : ce qui n'est pas capturé est classé **limite externe** (ex. valeur de l'en-tête `unified-build-version`, capture HTTP/2 non réalisée) |
| **reconstruction** | code du projet Unity 6 ou du relais, pas le retail | relais Resurrection |

Chaque affirmation importante est accompagnée de sa source. Les adresses sont
des adresses absolues dans `GameAssembly.dll` du build `37822` ; elles ne sont
valables que pour ce build.

---

## 3. Conclusions opérationnelles

1. **Un seul transport** : gRPC bidi sur HTTP/2 **en clair**, avec
   `ChannelCredentials.Insecure`, sans `ChannelOption`. Le client ne sait pas
   faire de TLS vers le front retail.
2. **Un seul port** : dans le montage local, front et jeu utilisent le même
   port (`10148`). Le jeu ouvre ensuite une seconde `GameConnection` vers
   l'adresse/port fournis par le front. Rien n'impose ce partage : ce sont
   deux services distincts.
3. **Un flux par service** : pas de RPC par action. Toutes les requêtes et
   réponses sont des champs d'un `oneof` dans un flux duplex.
4. **Le login commence par `steam_login_request`** : `check_client_version` est
   du code mort dans ce build ; le front doit pousser `version_response` de sa
   propre initiative pour que `IsVersionAcceptable()` passe.
5. **L'identité est déclarative** : le client envoie `player_handle.steam_id` et
   un ticket optionnel. Un serveur sécurisé doit valider le ticket auprès de
   Steam et ne jamais faire confiance au `steam_id` brut.
6. **Le ticket réel fait 234 octets** ; les captures `h2_dumps` sont des logins
   **debug** sans ticket (`76561198000000000`). Ne pas les prendre pour le
   login Steam réel.
7. **Les clés `[client]` de `frontconfig-client.toml` sont inertes** :
   `skip_version_check`, `bypass_steam_auth` et `dev_mode` ne sont pas
   référencées par `GameAssembly.dll`. Elles sont **absentes du fichier livré**
   et ont été ajoutées par le montage de test.
8. **Le GameData vient du serveur** : `joined_game.game_data_encoded` contient
   un `GameData` protobuf compressé en gzip. Le client ne peut pas jouer sans
   un GameData valide.
9. **Les trames d'inputs du flux ne sont pas gzippées** malgré le nom
   `input_actions_encoded` : ce sont des `InputActions` protobuf bruts.
10. **La sécurité ne peut pas être ajoutée uniquement côté serveur** : le client
    retail n'authentifie pas le serveur. Il faut soit terminer le clair
    localement, soit patcher le client pour TLS.

---

## 4. Conventions

- Les chemins sont donnés pour la machine de test :
  `E:\Battle Aces (Beta)\Battle Aces (Beta) - free` pour le jeu,
  `E:\Battle Aces (Beta)\work` pour le dépôt.
- Les numéros de champ protobuf sont ceux du C# généré
  (`work/DiffableCs/RGame.Generated`). Les `.proto` de
  `serveur/frontemu/proto/` et les `.recovered.proto` sont des sources
  secondaires, incomplètes ; ils ne doivent pas être traités comme la
  référence.
- Les tailles sont en octets, les ports en TCP sauf mention UDP.
- « front » = `FrontService`, « jeu » = `GameService`, « discovery » =
  `DiscoveryService`.
- Les extraits de code sont des squelettes fonctionnels, pas des copies de
  FrontEmu. Ils supposent les modules générés dans `serveur/frontemu/gen/`.
- Aucun secret, ticket ou clé réelle n'est inclus. Les identités Steam sont
  celles observées dans les journaux de test.

---

## 5. Avertissement

Le protocole en clair et l'absence d'authentification serveur sont des
propriétés du build retail, pas des recommandations. Un serveur exposé sur
Internet doit ajouter TLS, validation du ticket, autorisation par identité,
limites de débit et journalisation. Voir
[`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).

---

## 6. Sources principales

| Source | Usage |
|---|---|
| `E:\Battle Aces (Beta)\default` | copie quasi pure : configs livrées, DLL Valve, absence de shim |
| `GameAssembly.dll` (build `37822`) | désassemblage, chaîne de boot, canal, métadonnées |
| `work/DiffableCs/RGame/Uncapped/*.cs` | signatures, champs, offsets |
| `work/DiffableCs/RGame.Generated` | **référence exhaustive** : 596 messages, 81 enums, 11 services |
| `work/serveur/analysis/rgame_generated_inventory.py` | extracteur et générateur des annexes |
| `work/Documentation/reseau_et_steam/rgame_generated/` | documentation du contrat complet |
| `work/serveur/frontemu/proto/*.proto` | contrats de test, source secondaire |
| `work/serveur/frontemu/front_emu.py` | comportement serveur de référence, séquences observées |
| `work/serveur/analysis/disasm_*.txt`, `il_*.txt` | preuves d'instructions |
| `work/serveur/analysis/STEAM_TEST_REEL_20261026_FR.md` | ticket Steam réel, App ID, relais |
| `work/serveur/analysis/proto_inventory.md` | inventaire des champs et réponses |
| `work/demarrage/03_contrats_front_FR.md` | séquence minimale observée |
| `work/Documentation/RGame/04_reseau_front_et_game.md` | base côté client |
| `relay/docs/SECURITE_FR.md`, `relay/shim/README_FR.md` | modèle de confiance et shim Steam |
