# `RGame.Generated` — inventaire et documentation exhaustifs

**Rôle** : documenter **tout** le code protobuf/gRPC généré du build retail
`37822`, pas seulement les `.proto` du serveur de test. Cette documentation
sert de cahier des charges pour un serveur qui doit accepter **tout ce que le
jeu est capable d'envoyer** et produire **tout ce qu'il est capable de
recevoir**.

**Source primaire** : `E:\Battle Aces (Beta)\work\DiffableCs\RGame.Generated`,
extrait du `GameAssembly.dll` du build retail. Les corps de méthodes sont des
stubs, mais les **types, numéros de champ, `oneof`, énumérations, services et
signatures** sont ceux du binaire.

**Source secondaire** : `serveur/analysis/proto/*.recovered.proto`, descripteurs
`FileDescriptorProto` récupérés dans le binaire. Ils fournissent les noms
snake_case, les packages et les labels. Ils sont **incomplets** : deux fichiers
n'ont jamais été récupérés.

**Ce que cette documentation n'est pas** : une copie des `.proto` de
`frontemu/proto`. Ces fichiers sont des aides de test, incomplets, et ne
bornent pas le contrat. La référence est le C#.

---

## 1. Chiffres de référence

| Élément | Nombre | Détail |
|---|---:|---|
| Fichiers C# | **816** | 2 535 173 octets |
| Messages protobuf | **596** | 2 060 champs |
| Énumérations | **81** | 823 valeurs ; 57 protobuf + 24 hors protobuf |
| Services gRPC | **11** | 11 RPC, tous duplex |
| Messages appariés à un descripteur | **540** | tags vérifiés |
| Messages sans descripteur | **56** | 55 `CommonPb` + `DispatchBase` |
| Descripteurs récupérés | **37** | 39 classes `*Reflection`, 2 manquantes |
| Tables FlatBuffers | **81** | 72 + 9 debug |
| Enums FlatBuffers / Sim | **24** | 17 + 1 debug + 6 Sim |
| Structures Sim | **4** | 3 `struct`, 1 classe |

Les 56 messages sans descripteur sont détaillés dans
[`07_messages_sans_descripteur.md`](07_messages_sans_descripteur.md) et
[`annexes/sans_descripteur.md`](annexes/sans_descripteur.md).

**Contenu de chaque annexe de namespace** (régénérée par
`serveur/analysis/rgame_generated_inventory.py`) : messages (champs + numéro +
`oneof` + **usage client**), énumérations, **énumérations `oneof`**
(`*OneofCase`), **services** (`*Service` + RPC duplex), **infrastructure gRPC**
(`*ServiceBase`, `*ServiceClient`, `*PbReflection`, `__Helper_MessageCache`) et
un **inventaire exhaustif des types**. L'**usage client** indique si un message
est reçu (`*ClientConsumer`), envoyé (`*ServerConsumer`), échangé (les deux) ou
interne.

---

## 2. Répartition par namespace

| Namespace | Fichiers | Messages | Enums | Service | Annexe |
|---|---:|---:|---:|---|---|
| `FrontPb` | 101 | 93 | 3 | `FrontService` | [`annexes/FrontPb.md`](annexes/FrontPb.md) |
| `GamePb` | 145 | 127 | 10 | `GameService` | [`annexes/GamePb.md`](annexes/GamePb.md) |
| `CommonPb` | 258 | 211 | 35 | — | [`annexes/CommonPb.md`](annexes/CommonPb.md) |
| `AccountPb` | 41 | 38 | 0 | `AccountService` | [`annexes/AccountPb.md`](annexes/AccountPb.md) |
| `DataPb` | 48 | 45 | 1 | `DataService` | [`annexes/DataPb.md`](annexes/DataPb.md) |
| `DiscoveryPb` | 6 | 4 | 0 | `DiscoveryService` | [`annexes/DiscoveryPb.md`](annexes/DiscoveryPb.md) |
| `ExternalPb` | 24 | 21 | 0 | `ExternalService` | [`annexes/ExternalPb.md`](annexes/ExternalPb.md) |
| `GameManagerPb` | 11 | 8 | 0 | `GameManagerService`, `GameManagerInternalGameService` | [`annexes/GameManagerPb.md`](annexes/GameManagerPb.md) |
| `MatchmakingPb` | 4 | 2 | 0 | `MatchmakingService` | [`annexes/MatchmakingPb.md`](annexes/MatchmakingPb.md) |
| `PartyPb` | 11 | 9 | 0 | `PartyService` | [`annexes/PartyPb.md`](annexes/PartyPb.md) |
| `RewardPb` | 9 | 6 | 1 | `RewardService` | [`annexes/RewardPb.md`](annexes/RewardPb.md) |
| `BusinessIntelligencePb` | 46 | 32 | 7 | — | [`annexes/BusinessIntelligencePb.md`](annexes/BusinessIntelligencePb.md) |
| `Sim` | 10 | 0 | 6 | — | [`annexes/Sim_et_Flatbuffers.md`](annexes/Sim_et_Flatbuffers.md) |
| `Uncapped.Flatbuffers` | 89 | 0 | 17 | — | [`annexes/Sim_et_Flatbuffers.md`](annexes/Sim_et_Flatbuffers.md) |
| `Uncapped.Flatbuffers.Debug` | 10 | 0 | 1 | — | [`annexes/Sim_et_Flatbuffers.md`](annexes/Sim_et_Flatbuffers.md) |

Les 813 fichiers des namespaces incluent les 39 classes `*Reflection` et
`CommonPbExtensions` (dans `CommonPb`). Hors namespaces, il ne reste que
**3 fichiers** à la racine : `UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs`,
`_Module_.cs` et `_PrivateImplementationDetails_.cs`.

---

## 3. Index des fiches

| Fiche | Contenu |
|---|---|
| [`01_modele_des_echanges.md`](01_modele_des_echanges.md) | services, enveloppes, `oneof`, `MessageContext`, corrélation, erreurs, en-tête de version |
| [`02_front.md`](02_front.md) | les 32 + 32 cas du front, login, profil, decks, matchmaking, party, lobby, debug, juge, sondages |
| [`03_game.md`](03_game.md) | les 8 + 10 cas du jeu, connexion, `GameData`, lockstep, checksums, fin de partie, IA, reconnexion |
| [`04_common_et_config.md`](04_common_et_config.md) | `CommonPb`, identité, profil, progression, `ServiceDataConfig` et l'arbre des 55 configs |
| [`05_services_serveur_et_bi.md`](05_services_serveur_et_bi.md) | `Account`, `Data`, `Party`, `Matchmaking`, `Reward`, `External`, `GameManager`, `Discovery`, télémétrie BI |
| [`../services/README.md`](../services/README.md) | contrats opérationnels par service : qui ouvre le flux, séquences, messages à envoyer/recevoir, minimum implémentable |
| [`06_sim_et_flatbuffers.md`](06_sim_et_flatbuffers.md) | enums `Sim`, structures, tables FlatBuffers, debug de simulation |
| [`07_messages_sans_descripteur.md`](07_messages_sans_descripteur.md) | les 56 messages sans `.proto`, noms dérivés, arbre de config, portée réelle |
| [`08_recettes_et_verification.md`](08_recettes_et_verification.md) | régénérer l'inventaire, vérifier un message, décoder une trame, ajouter un champ |
| [`annexes/README.md`](annexes/README.md) | index des annexes générées |
| [`annexes/index_messages.md`](annexes/index_messages.md) | les 596 messages avec fichier et descripteur |
| [`annexes/index_enums.md`](annexes/index_enums.md) | les 81 énumérations |
| [`annexes/index_services.md`](annexes/index_services.md) | les 11 services et leurs RPC |

---

## 4. Niveaux de preuve

| Niveau | Signification dans cette documentation |
|---|---|
| **prouvé** | lu dans le C# généré : classe, numéro de champ, type, `oneof`, enum, service |
| **prouvé (descripteur)** | nom snake_case, package et label lus dans un `.recovered.proto` |
| **observé** | constaté dans une capture, un journal ou le code appelant (frontemu, client) |
| **inféré** | déduit du nom, de la topologie ou du sens du flux, sans observation directe |
| **reconstruction** | code du projet Unity 6, du relais ou d'un serveur de test, pas le retail |

Un champ sans descripteur est marqué `†` dans les annexes : son **numéro et son
type sont prouvés**, son **nom proto est dérivé** du nom C#.

---

## 5. Ce qui est prouvé, ce qui est une limite

**Prouvé** :

- le contrat binaire de chaque message : tags, types, labels, `oneof` ;
- les 11 services et leur unique RPC duplex ;
- les enveloppes `*ServerConsumer` / `*ClientConsumer` et leurs champs hors
  `oneof` (`message_context`, `error`, `experiments`) ;
- les 56 messages sans descripteur et leurs champs ;
- les enums, y compris ceux dont les libellés C# ont perdu le préfixe proto.

**Limites de méthode** (pas des TODO ; détail dans
[`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md)) :

- les noms proto exacts des 56 messages (`common_service_data_pb.proto`,
  `bi_server_common_pb.proto`) ne sont pas dans le code généré ;
- les unités/plages de certains champs de config ne sont pas dans le code
  généré ;
- le code généré prouve la **capacité**, pas l'**usage** ; l'usage observé vient
  des captures et du code appelant.

---

## 6. Régénération

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
py -3.11 rgame_generated_inventory.py
```

Sorties :

- `Documentation/reseau_et_steam/preuves/2026-10-31/rgame_generated/` :
  `inventory.json`, `champs.tsv`, `messages.tsv`, `enums.tsv`, `services.tsv`,
  `rapport.txt` ;
- `Documentation/reseau_et_steam/rgame_generated/annexes/` : annexes Markdown.

Le script ne devine jamais un descripteur manquant : il marque le message
`matched: false`, le liste dans `rapport.txt` et l'annote `†` dans les annexes.
