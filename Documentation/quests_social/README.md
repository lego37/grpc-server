# Quêtes, alertes et social

**But** : documenter les **20 types** quêtes/alertes/social `Uncapped` qui
n'étaient pas encore couverts (le manager de quêtes et les filtres sont dans
[`../conditions/`](../conditions/README.md) ; les protos `*Pb` dans LOT-15).

**Périmètre** (20 types, namespace `Uncapped`) :

- **quêtes** : `QuestUtil`, `QuestItem`, `DailyLoginRewardTrackTable` ;
- **alertes et pings** : `AlertContext`, `AlertEventCreator`,
  `AlertManagerEventConfig`, `AlertPingSignal`, `AlertPrefab`,
  `AlertPrefabsConfig`, `AlertPriority`, `AlertType`, `PlayerPingSignal`,
  `PingType` ;
- **données joueur / social** : `ArmyToProto`, `FTUEArmyToProto`,
  `LocalPlayerInfoCache`, `PartyInvite`, `PlayerMatchEntry`,
  `TailoredUXResponseHandler`, `UIPlayerFunds`.

**Ce que cette documentation n'est pas** :

- ce ne sont pas le manager ni les filtres de quêtes :
  `QuestManager`, `QuestTable`, `QuestDefinition`, `QuestRuntimeState`,
  `QuestFilterManager`, `IQuestFilter`, `QuestFilterType` sont couverts par
  [`../conditions/services/05_filtres_quete.md`](../conditions/services/05_filtres_quete.md)
  et les docs de données ;
- ce ne sont pas les protos `*Pb` (`PartyPb`, `CommonPb`, `RewardPb`) : LOT-15 ;
- ce ne sont pas les récompenses d'UI : voir
  [`../ui_vm/10_models_et_reglages.md`](../ui_vm/10_models_et_reglages.md)
  (`DailyLoginRewardItemRuntime`, `EndOfGame*RewardRuntime`) ;
- ce n'est pas l'audio annonceur : voir [`../audio/`](../audio/README.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `QuestUtil.GetResultCount(List<QuestRuntimeState>, IQuestFilter)`
   (`0x183DD6750`) compte les quêtes qui passent le filtre `IQuestFilter`.
2. `QuestItem.ToProto()` (`0x183DD9D80`) convertit une définition de quête en
   `QuestConfig` (protobuf).
3. `AlertContext.Create(AlertEvent, Vector3)` (`0x183B24450`) récupère un
   `AlertContext` depuis un `GenericPool<AlertContext>` (pooling), puis le
   remplit.
4. `AlertEventCreator.Initialize()` (`0x183B220F0`) s'abonne à
   `GameCreatedEvent` (`0x183E5FA90`) et `SimulationShutdownEvent`
   (`0x183E60230`).
5. `AlertType` = 24 valeurs (`None`, `Warning`, `Confirmation`, `PingGeneric`,
   `Emote`, `Attack`, `Rally`, `MoveTo`, `AllyAction`, `Tech*`, `Ping*`) ;
   `AlertPriority` = `QueuePlay`/`ImmediatePlay`.
6. `PingType : IntegerElement<PingType, PingTable>` porte `Name`, `Cadences`,
   `CastableCondition`, `DisplayVariants` et calcule `DetermineCastPosition`.
7. `FTUEArmyToProto.ToProto` (`0x183DB0A70`) / `ArmyToProto.ToProto`
   construisent un `ArmyConfig` ; `UpdateDynamicConfig` (`0x183DAFE50`) filtre
   les unités.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_quetes_et_filtres.md](01_quetes_et_filtres.md) | quêtes et filtres | **complet** |
| [02_alertes_et_pings.md](02_alertes_et_pings.md) | alertes, prefabs, pings | **complet** |
| [03_donnees_joueur.md](03_donnees_joueur.md) | joueur, armées, party | **complet** |
| [04_dependances_et_flux.md](04_dependances_et_flux.md) | dépendances et flux | **complet** |
| [05_recettes.md](05_recettes.md) | recettes reproductibles | **complet** |
| [06_pieges_et_limites.md](06_pieges_et_limites.md) | pièges et limites | **complet** |
| [07_verifications.md](07_verifications.md) | commandes et résultats | **complet** |
| [08_cartographie_entrees_contraintes.md](08_cartographie_entrees_contraintes.md) | cartographie, points d'entrée, contraintes | **complet** |
| [services/README.md](services/README.md) | index des 3 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 2 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
QUETES
  QuestUtil.GetResultCount(List<QuestRuntimeState>, IQuestFilter)  0x183DD6750
  QuestItem.ToProto() -> QuestConfig                               0x183DD9D80
  DailyLoginRewardTrackTable : table des pistes de récompenses

ALERTES / PINGS
  AlertEventCreator.Initialize  0x183B220F0
    -> GameCreatedEvent 0x183E5FA90 ; SimulationShutdownEvent 0x183E60230
  AlertContext.Create(AlertEvent, Vector3) 0x183B24450 (GenericPool<AlertContext>)
  AlertManagerEventConfig.Trigger 0x183B25330
  AlertPrefabsConfig.OnValidate 0x183E1F8E0 ; AlertPrefab(AlertType, prefab)
  AlertType (24 valeurs) ; AlertPriority (QueuePlay/ImmediatePlay)
  PingType : IntegerElement<PingType, PingTable> (Cadences, DisplayVariants)
  PlayerPingSignal / AlertPingSignal : signaux (type + position)

JOUEUR / SOCIAL
  LocalPlayerInfoCache : Rating/League/WonMatch/NewRewards ; Reset 0x183DB6C80
  PlayerMatchEntry : Player + PlayerWonMatch ; Reset 0x180974980
  ArmyToProto / FTUEArmyToProto : ArmySetup -> ArmyConfig
  PartyInvite : Sender + expiry + PartyType + GameMode
  TailoredUXResponseHandler : réactions actives/inactives
  UIPlayerFunds.UpdateFunds(ArmyResources) 0x183EAE890
```

---

## 3. Avancement

| Livrable | État |
|---|---|
| Index + 8 fiches transverses | **complet** |
| 3 fiches de service (20 types) | **complet** |
| 2 fiches de fonctions | **complet** |
| Audit de couverture (20 types, 0 absent) | **complet** |

---

## 4. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : voir README des autres lots.
  Aucune affirmation « inférée ».
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).
