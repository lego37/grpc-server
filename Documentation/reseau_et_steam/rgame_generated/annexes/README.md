# Annexes — inventaire exhaustif de `RGame.Generated`

Généré le 2026-11-08 par `serveur/analysis/rgame_generated_inventory.py`.
**Ne pas éditer à la main** : relancer le script après toute mise à jour
de l'inventaire.

Source primaire : `DiffableCs/RGame.Generated` (surface C# du build
`37822`). Source secondaire : `serveur/analysis/proto/*.recovered.proto`
(noms snake_case, labels, packages). Les champs sans descripteur portent
un `†` : leur nom proto est dérivé du nom C#.

- Fichiers C# : **816**
- Messages : **596** (2060 champs)
- Énumérations : **81** (823 valeurs)
- Services : **11**

| Annexe | Contenu | Messages | Enums |
|---|---|---:|---:|
| [`FrontPb.md`](FrontPb.md) | namespace `FrontPb` | 93 | 3 |
| [`GamePb.md`](GamePb.md) | namespace `GamePb` | 127 | 10 |
| [`CommonPb.md`](CommonPb.md) | namespace `CommonPb` | 211 | 35 |
| [`AccountPb.md`](AccountPb.md) | namespace `AccountPb` | 38 | 0 |
| [`DataPb.md`](DataPb.md) | namespace `DataPb` | 45 | 1 |
| [`DiscoveryPb.md`](DiscoveryPb.md) | namespace `DiscoveryPb` | 4 | 0 |
| [`ExternalPb.md`](ExternalPb.md) | namespace `ExternalPb` | 21 | 0 |
| [`GameManagerPb.md`](GameManagerPb.md) | namespace `GameManagerPb` | 8 | 0 |
| [`MatchmakingPb.md`](MatchmakingPb.md) | namespace `MatchmakingPb` | 2 | 0 |
| [`PartyPb.md`](PartyPb.md) | namespace `PartyPb` | 9 | 0 |
| [`RewardPb.md`](RewardPb.md) | namespace `RewardPb` | 6 | 1 |
| [`BusinessIntelligencePb.md`](BusinessIntelligencePb.md) | namespace `BusinessIntelligencePb` | 32 | 7 |
| [`sans_descripteur.md`](sans_descripteur.md) | 56 messages sans `.recovered.proto` | 56 | 0 |
| [`Sim_et_Flatbuffers.md`](Sim_et_Flatbuffers.md) | types non protobuf (`Sim`, `Uncapped.Flatbuffers`) | — | 24 |
| [`index_messages.md`](index_messages.md) | index des 596 messages | 596 | — |
| [`index_enums.md`](index_enums.md) | index des 81 énumérations | — | 81 |
| [`index_services.md`](index_services.md) | index des 11 services et RPC | — | — |

## Conventions

- `singulier` = champ proto3 sans `repeated` ; la présence d'un message
  est portée par l'objet (`null` côté C#), pas par un `has_*`.
- `répété` = `RepeatedField<T>` / `repeated`.
- `map` = `MapField<K,V>` ; le descripteur récupéré le rend comme une
  entrée synthétique `XxxEntry`, le C# fait foi.
- Les libellés d'enums C# perdent le préfixe proto
  (`BUILD_RELEASE_CBT3` → `Cbt3`) : comparer par **numéro**.
- Les fichiers `*.proto.recovered.proto` vides sont ignorés.

## Sections d'une annexe de namespace

- **Messages** : champs (numéro, nom proto, type, label, `oneof`) et
  **usage client** (reçu / envoyé / échange / interne).
- **Énumérations** : valeurs et libellés proto.
- **Énumérations `oneof`** : cas d'un `oneof` de message (`*OneofCase`).
- **Services** : classes `*Service` et RPC (flux duplex).
- **Infrastructure gRPC** : `*ServiceBase`, `*ServiceClient`,
  `*PbReflection`, `__Helper_MessageCache`.
- **Inventaire des types** : tous les types du namespace (messages,
  enums, oneofs, services, infrastructure).
