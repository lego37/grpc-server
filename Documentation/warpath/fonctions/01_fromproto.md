# 01 — `FromProto` (saison, battle pass, track, palier)

**Rôle** : construire les runtimes Warpath depuis les messages protobuf reçus du
serveur.

| Méthode | VA | Signature |
|---|---|---|
| `SeasonRuntime.FromProto` | `0x183E279C0` | `void (SeasonRuntimeState, StatSourceCollections, QuestManager, StateUpdateSource)` |
| `BattlePassRuntime.FromProto` | `0x183E25390` | `void (SeasonRuntimeState, StatSourceCollection, StateUpdateSource)` |
| `ProgressionRuntime.FromProto` | `0x183D30E60` | `List<ProgressionRewardItemRuntime> (ProgressionRuntimeState, bool isFree)` |
| `ProgressionRewardItemRuntime.FromProto` | `0x183D2D470` | `void (ProgressionItemConfig, ProgressionItemState, bool isFree)` |

---

## 1. `SeasonRuntime.FromProto` — `0x183E279C0`

```text
FromProto(SeasonRuntimeState state, StatSourceCollections stats,
          QuestManager quests, StateUpdateSource source):
    if state == null || stats == null: NRE
    _seasonId = state.seasonId                     // [state+0x20]
    chestKey  = (seasonId, 0, 1)
    _battlePass.FromProto(state, stats, source)
    pour chaque q de state.weeklyQuests:
        quests.Update(q)
```

- `_seasonId` (`+0x10`) = `SeasonRuntimeState.seasonId` (champ 2, offset `+0x20`) ;
- le `BattlePassRuntimeState` est `state.battlePass` (champ 1, offset `+0x18`) ;
- les quêtes hebdomadaires sont déléguées au `QuestManager`.

### Appelants

`AccountService.HandleProgressionUpdate` → `SeasonRuntime.FromProto` (au login)
ou `SeasonRuntime.UpdateState` (mises à jour).

---

## 2. `BattlePassRuntime.FromProto` — `0x183E25390`

```text
FromProto(SeasonRuntimeState state, StatSourceCollection stats,
          StateUpdateSource source):
    bp = state.battlePass
    BattlePassEntitlementKey = bp.battlePassEntitlementId   // [+0x28] -> [+0x98]
    UpdatePaidBattlepassPrice()

    _freeBattlePassKey = bp.battlePassFree.key               // ProgressionKey -> [+0x80]
    _freeRewardItems   = ProgressionRuntime.FromProto(bp.battlePassFree, true)   // [+0xb8]

    _paidBattlePassKey = bp.battlePassPaid.key               // -> [+0x88]
    _paidRewardItems   = ProgressionRuntime.FromProto(bp.battlePassPaid, false)  // [+0xc0]

    InterleaveFreeAndPaidRewardItems()
    UpdateProgressionLevel(GetStatValue(_battlepassStat), source)
```

### Champs touchés

| Offset | Champ |
|---:|---|
| `+0x80` | `_freeBattlePassKey` |
| `+0x88` | `_paidBattlePassKey` |
| `+0x98` | `BattlePassEntitlementKey` |
| `+0xa0` | `EntitlementExchangeCost` (via `UpdatePaidBattlepassPrice`) |
| `+0xb8` | `_freeRewardItems` |
| `+0xc0` | `_paidRewardItems` |

### Piège

`BattlePassEntitlementKey` est un `IntKey<Entitlement>` de 4 octets ; le
désassemblage écrit un `dword` à `+0x98`. Ne pas le confondre avec
`BattlePassId`.

---

## 3. `ProgressionRuntime.FromProto` — `0x183D30E60`

```text
FromProto(ProgressionRuntimeState track, bool isFree):
    config = track.progressionConfig                 // [+0x18]
    state  = track.progressionState                  // [+0x20]
    result = new List<ProgressionRewardItemRuntime>()
    pour chaque itemConfig de config.items:
        itemState = state.items.SingleOrDefault(i => i.id == itemConfig.id)
        item = new ProgressionRewardItemRuntime()
        item.FromProto(itemConfig, itemState, isFree)
        result.Add(item)
    MergeRewardsByRequiredProgress(result)
    return result
```

- appariement **par id** (`i.id == itemConfig.id`) ;
- `itemState` peut être `null` (palier jamais atteint) ;
- `isFree` est propagé à chaque palier (`RequiresSubscription = !isFree`) ;
- `MergeRewardsByRequiredProgress` fusionne les paliers de même seuil.

### Appelants

`BattlePassRuntime.FromProto` (deux fois : free puis paid).

---

## 4. `ProgressionRewardItemRuntime.FromProto` — `0x183D2D470`

```text
FromProto(ProgressionItemConfig config, ProgressionItemState state, bool isFree):
    _id = config.id                                  // +0x10
    _requiresSubscription = !isFree                  // +0x1c
    if state != null:
        _state = state.state                         // +0x18
        _reward.FromProto(state.grantedReward)       // +0x20
    _reward.FromProto(config.reward)                  // si pas de grantedReward
    _criteria.FromProto(config.criteria)             // +0x30
    if config.criteria.Criteria.Length > 0:
        _requiredProgress = config.criteria.Criteria[0].<valeur>  // +0x48
    RuntimeUpdated?.Invoke()
```

### Pièges

| Piège | Réalité |
|---|---|
| `isFree == false` ⇒ `RequiresSubscription = true` | oui, c'est `!isFree` |
| `state == null` | palier non atteint, `_state = None` |
| `grantedReward` absent | la récompense de config est utilisée |
| `Criteria` vide | `RequiredProgress` reste 0 |

---

## 5. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E279C0 0x183E25390 0x183D30E60 0x183D2D470
```

Voir aussi : [../02_flux_execution.md](../02_flux_execution.md),
[../03_modele_de_donnees.md](../03_modele_de_donnees.md).