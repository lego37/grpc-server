# 08 — Cartographie, points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-14 (sections 1.3, 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris des fiches
`01`–`04` ; aucune affirmation nouvelle.

**Niveau** : `prouvé` (désassemblage `GameAssembly.dll`).

---

## 1. Cartographie de la stack

| Couche | Composants | Détail |
|---|---|---|
| Assembly | `RGame` (`Uncapped`) | 20 types quêtes/alertes/social |
| Amont | `UnityEngine` (`GameObject`, `Vector3`, `Color`, `Sprite`, `DateTime`, `UnityEvent`) | affichage et événements |
| Amont jeu | `Simulation`, `TechSystem`, `UnitManager`, `AnnouncerManager`, `SignalRouter`, `ServiceManager`, `Cosmetics` | données et bus |
| Protos | `QuestConfig`, `ArmyConfig`, `PartyPb` | conversion / réseau (LOT-15) |

**Types et familles** :

| Famille | Types | Rôle |
|---|---|---|
| Quêtes | `QuestUtil`, `QuestItem`, `DailyLoginRewardTrackTable` | comptage, conversion proto, table de récompenses |
| Alertes | `AlertContext`, `AlertEventCreator`, `AlertManagerEventConfig`, `AlertPingSignal`, `AlertPrefab`, `AlertPrefabsConfig`, `AlertPriority`, `AlertType` | affichage in-game, prefabs, priorités |
| Pings | `PlayerPingSignal`, `PingType` | position de cast, cadences, variantes |
| Joueur / social | `ArmyToProto`, `FTUEArmyToProto`, `LocalPlayerInfoCache`, `PartyInvite`, `PlayerMatchEntry`, `TailoredUXResponseHandler`, `UIPlayerFunds` | armées, cache local, party, fonds |

**Ce qui est hors périmètre** : le manager et les filtres de quêtes
(`conditions/services/05_filtres_quete.md`), les récompenses UI (`ui_vm/10`),
les protos (LOT-15), l'audio annonceur (`audio/`).

---

## 2. Points d'entrée

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Compter les quêtes filtrées | `QuestUtil.GetResultCount(List<QuestRuntimeState>, IQuestFilter)` `0x183DD6750` | [`01_quetes_et_filtres.md`](01_quetes_et_filtres.md) |
| Convertir une quête en proto | `QuestItem.ToProto()` `0x183DD9D80` → `QuestConfig` | [`01_quetes_et_filtres.md`](01_quetes_et_filtres.md) |
| Brancher les alertes au jeu | `AlertEventCreator.Initialize()` `0x183B220F0` (`GameCreatedEvent` `0x183E5FA90`, `SimulationShutdownEvent` `0x183E60230`) | [`02_alertes_et_pings.md`](02_alertes_et_pings.md) |
| Créer une alerte (pool) | `AlertContext.Create(AlertEvent, Vector3)` `0x183B24450` (`GenericPool<AlertContext>`) | [`02_alertes_et_pings.md`](02_alertes_et_pings.md) |
| Déclencher une alerte | `AlertManagerEventConfig.Trigger` `0x183B25330` | [`02_alertes_et_pings.md`](02_alertes_et_pings.md) |
| Associer un prefab à un type | `AlertPrefabsConfig.OnValidate` `0x183E1F8E0`, `AlertPrefab(AlertType, prefab)` | [`02_alertes_et_pings.md`](02_alertes_et_pings.md) |
| Émettre un ping | `PlayerPingSignal` / `AlertPingSignal` (type + position) | [`02_alertes_et_pings.md`](02_alertes_et_pings.md) |
| Réinitialiser le cache joueur | `LocalPlayerInfoCache.Reset` `0x183DB6C80` ; `PlayerMatchEntry.Reset` `0x180974980` | [`03_donnees_joueur.md`](03_donnees_joueur.md) |
| Mettre à jour les fonds HUD | `UIPlayerFunds.UpdateFunds(ArmyResources)` `0x183EAE890` | [`03_donnees_joueur.md`](03_donnees_joueur.md) |

---

## 3. Contraintes

1. **Bus de signaux** : `AlertPingSignal`/`PlayerPingSignal` passent par
   `SignalRouter` ; publication et handlers sur le **thread principal Unity**
   (voir [`../signals/05_contraintes.md`](../signals/05_contraintes.md)).
2. **Pooling** : les `AlertContext` viennent d'un `GenericPool` ; les rendre au
   pool après affichage, ne pas en `new`.
3. **Dépendance de conditions** : `AlertEventCreator` consomme
   `AlertEventRequirementElement` (LOT-11) ; une condition absente empêche
   l'alerte.
4. **Protobuf** : `QuestItem.ToProto` produit un `QuestConfig` ; les champs
   doivent respecter LOT-15.
5. **IL2CPP / stubs** : corps réels dans `GameAssembly.dll`.
6. **Version** : Unity `2022.3.40f1`.
7. **Périmètre** : ce lot n'implémente ni le manager de quêtes ni les filtres
   (dans `conditions/`).

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 20 types, 0 absent | `_audit_roadmap_types.py --types-file _quest_types.txt` → 20 |
| VAs des alertes | désassemblage `GameAssembly.dll` |
| État | **complet** |