# 02 — Flux d'exécution

**Rôle** : documenter l'ordre réel d'initialisation et d'usage du battle pass,
du chargement des données jusqu'à l'affichage et la mise à jour.

Preuves : `SeasonRuntime.Init` `0x183E26BE0`, `SeasonRuntime.FromProto`
`0x183E279C0`, `SeasonRuntime.UpdateState` `0x183E27E30`,
`BattlePassRuntime.FromProto` `0x183E25390`, `BattlePassRuntime.UpdateState`
`0x183E25910`, `ProgressionRuntime.FromProto` `0x183D30E60`,
`UpdateProgressionLevel` `0x183D2F510`, `AccountService.LoadProfileData`
`0x183E2CE60`, `AccountService.HandleProgressionUpdate` `0x183E2BD40`,
`AccountService.FrontServer_OnReconcileProgression` `0x183E2C1F0`.

---

## 1. Vue d'ensemble

```text
[A] Démarrage (données statiques)
      StaticGameData charge SeasonTable, ProgressionTable, EntitlementTable...
      ProgressionManagementConfigDefinition -> SeasonManagementConfigDefinition
        -> CurrentSeason : IntKey<SeasonSource>
      SeasonRuntime.Init(accountService)
        └─ _battlePass._accountService = accountService  (offset +0x78)

[B] Connexion
      LoginResponse.ProfileData
        -> AccountService.LoadProfileData
             -> HandleProgressionUpdate(profileData.playerProgression, flags, source)
                  -> SeasonRuntime.FromProto(seasonRuntimeState, statSources, quests, source)
                       -> BattlePassRuntime.FromProto(seasonRuntimeState, stats, source)
                       -> init des quêtes / coffres de saison

[C] Mise à jour en jeu
      ReconcileProgressionResponse (front)   ou   EndOfGameResponse (game)
        -> AccountService.FrontServer_OnReconcileProgression / GameServer_EndOfGameResponse
             -> HandleNewRewards(newRewards)
             -> HandleProgressionUpdate(progression, flags, source)
                  -> SeasonRuntime.UpdateState(playerSeasonalProgression, quests, source)
                       -> BattlePassRuntime.UpdateState(...)
                            -> ProgressionRuntime.UpdateState(itemsFree/paid, progressionState)
                            -> InterleaveFreeAndPaidRewardItems()
                            -> UpdateProgressionLevel(GetStatValue(stat), source)
                  -> ProgressionUpdated (événement UI)
```

---

## 2. `SeasonRuntime.Init` — VA `0x183E26BE0`

```text
SeasonRuntime.Init(AccountService accountService):
    _battlePass._accountService (offset +0x78) = accountService
```

C'est la **seule** initialisation de `BattlePassRuntime` dans le flux de
saison. Elle est inlinée ici ; la méthode autonome existe aussi :

| Méthode | VA | Corps |
|---|---|---|
| `SeasonRuntime.Init` | `0x183E26BE0` | écrit `_battlePass._accountService` (`+0x78`) |
| `BattlePassRuntime.Init` | `0x180845F80` | `this._accountService = accountService` (`+0x78`) |

Les deux écrivent le même champ ; `BattlePassRuntime.Init` est le setter
autonome (corps IL prouvé, voir [00](00_sources_et_preuves.md) §2.3).

`SeasonRuntime.InitSeasonItems` construit ensuite `SeasonItemsIntKey` (tous les
entitlements de récompenses de la saison) et `_legendarySeasonItemsIntKey`.

---

## 3. `SeasonRuntime.FromProto` — VA `0x183E279C0`

```text
SeasonRuntime.FromProto(SeasonRuntimeState state, StatSourceCollections stats,
                        QuestManager quests, StateUpdateSource source):
    if state == null || stats == null: NRE
    _seasonId = state.seasonId                     // [state+0x20]
    # coffres de saison
    ChestIntKey = (seasonId, 0, 1)                 // clé de coffre de saison
    _battlePass.FromProto(state, stats, source)    // BattlePassRuntime.FromProto
    # quêtes hebdomadaires
    pour chaque weeklyQuest de state.weeklyQuests: quests.Update(...)
```

Le champ `battlePass` de `SeasonRuntimeState` (offset `+0x18`) est le
`BattlePassRuntimeState`. `seasonId` est lu à `+0x20`.

---

## 4. `BattlePassRuntime.FromProto` — VA `0x183E25390`

```text
BattlePassRuntime.FromProto(SeasonRuntimeState seasonalProgression,
                            StatSourceCollection stats, StateUpdateSource source):
    bp = seasonalProgression.battlePass             // [rsi+0x18]
    BattlePassEntitlementKey = bp.battlePassEntitlementId   // [+0x28] -> [this+0x98]
    UpdatePaidBattlepassPrice()                     // lit EntitlementExchangeCost
    _freeBattlePassKey = bp.battlePassFree.key      // ProgressionKey [+0x80]
    _freeRewardItems   = ProgressionRuntime.FromProto(bp.battlePassFree, isFree=true)   // [+0xb8]
    _paidBattlePassKey = bp.battlePassPaid.key       // ProgressionKey [+0x88]
    _paidRewardItems   = ProgressionRuntime.FromProto(bp.battlePassPaid, isFree=false)  // [+0xc0]
    InterleaveFreeAndPaidRewardItems()
    UpdateProgressionLevel(GetStatValue(_battlepassStat), source)
```

Points prouvés :

- `BattlePassEntitlementKey = BattlePassRuntimeState.battlePassEntitlementId`
  (`[bp+0x28]` → `[this+0x98]`) ;
- les deux clés de progression viennent de `battlePassFree.key` et
  `battlePassPaid.key` (`ProgressionKey{seasonId, progressionId}`) ;
- les listes free/paid sont construites avec `isFree` = `true` puis `false` ;
- `Interleave` fusionne les deux tracks en un seul `_rewardItems` ;
- le niveau est calculé à partir du stat de battle pass.

---

## 5. `BattlePassRuntime.UpdateState` — VA `0x183E25910`

```text
BattlePassRuntime.UpdateState(PlayerSeasonalProgression p, StateUpdateSource source):
    ps = p.battlePass                                 // [rdx+0x20]
    ProgressionRuntime.UpdateState(_freeRewardItems, ps.battlePassFree)  // [ps+0x18]
    ProgressionRuntime.UpdateState(_paidRewardItems, ps.battlePassPaid)  // [ps+0x20]
    InterleaveFreeAndPaidRewardItems()
    UpdateProgressionLevel(GetStatValue(_battlepassStat), source)
```

`ProgressionRuntime.UpdateState(items, ProgressionState)` (`0x183D30BC0`) apparie
chaque `ProgressionItemState` à l'item de même `id` et appelle
`ProgressionRewardItemRuntime.UpdateState(state)`.

---

## 6. `ProgressionRuntime.FromProto` — VA `0x183D30E60`

```text
ProgressionRuntime.FromProto(ProgressionRuntimeState track, bool isFree):
    config  = track.progressionConfig                 // [track+0x18]
    state   = track.progressionState                  // [track+0x20]
    pour chaque itemConfig de config.items:
        itemState = state.items.Single(i => i.id == itemConfig.id)   // par id
        item = new ProgressionRewardItemRuntime()
        item.FromProto(itemConfig, itemState, isFree)
        result.Add(item)
    MergeRewardsByRequiredProgress(result)
    return result
```

`MergeRewardsByRequiredProgress` (`0x183D312E0`) fusionne les paliers partageant
le même `RequiredProgress`.

---

## 7. Cycle de vie résumé

```text
StaticGameData ──> SeasonRuntime.Init(account)
LoginResponse  ──> SeasonRuntime.FromProto(SeasonRuntimeState)
                       └─ BattlePassRuntime.FromProto (free + paid)
boucle jeu     ──> ReconcileProgression / EndOfGame
                       └─ SeasonRuntime.UpdateState
                              └─ UpdateProgressionLevel -> ProgressionUpdated
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| appeler `SeasonRuntime.FromProto` sans `StatSourceCollections` | NRE |
| supposer que `Init` et `FromProto` ont le même effet | `Init` pose l'`AccountService`, `FromProto` construit les paliers |
| recalculer le niveau côté client | le serveur envoie l'état ; le client recalcule **seulement** les seuils |
| oublier `Interleave` | l'UI n'a que la moitié des paliers |
| ignorer `isFree` | `RequiresSubscription` faux pour tout |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E26BE0 0x183E279C0 0x183E25390 0x183E25910
python -u il2cpp_disasm.py 0x183D30E60 0x183D30BC0 0x183D2F510
```

Voir aussi : [03_modele_de_donnees.md](03_modele_de_donnees.md),
[04_progression_et_niveaux.md](04_progression_et_niveaux.md).
