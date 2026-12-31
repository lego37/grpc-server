# 05 — Récompenses et claim

**Rôle** : documenter les états de récompense, la façon dont le serveur accorde
les paliers, comment le client les détecte (`JustAcquired`) et les anime, et le
rôle de `GrantedNewReward` / `EndOfGameProgressionReward`.

Preuves : `ProgressionRewardItemRuntime.FromProto` `0x183D2D470`,
`UpdateState` `0x183D2D570`, `ProgressionRuntime.UpdateState` `0x183D30BC0`,
`WereAdditionalRewardsGranted` `0x183D30370`,
`GetNewlyGrantedAdditionalReward` `0x183D30780`,
`HasClaimedAllRewards` `0x183D2F9B0`, protos `RewardState`,
`ProgressionItemState`, `GrantedNewReward`, `EndOfGameProgressionReward`.

---

## 1. États d'un palier

```csharp
enum RewardState { None = 0, Pending = 1, Granted = 2 }
```

| État | Sens | UI |
|---|---|---|
| `None` | pas encore atteint / rien à accorder | verrouillé |
| `Pending` | atteint, en attente d'accord serveur | « en attente » |
| `Granted` | récompense accordée par le serveur | coché / claim |

Le client **n'accorde pas** : il lit l'état envoyé par le serveur. Le bouton
« claim » de l'UI est une animation/confirmation, pas une mutation locale.

---

## 2. `ProgressionRewardItemRuntime.FromProto` — VA `0x183D2D470`

```text
FromProto(ProgressionItemConfig config, ProgressionItemState state, bool isFree):
    _id                  = config.id                       // [rdx+0x18] -> +0x10
    _requiresSubscription = !isFree                         // +0x1C
    if state != null:
        _state  = state.state                               // [r8+0x1c] -> +0x18
        _reward.FromProto(state.grantedReward)              // [r8+0x20]
    _reward (config.reward).FromProto(config.reward)        // [rdi+0x20]
    _criteria.FromProto(config.criteria)                    // [rdi+0x28]
    if criteria.Criteria.Length > 0:
        _requiredProgress = criteria.Criteria[0].<valeur>   // +0x48
    RuntimeUpdated?.Invoke()
```

Points prouvés :

- `RequiresSubscription = !isFree` (`xor r9b, 1` puis stockage en `+0x1C`) ;
- l'état vient de `ProgressionItemState.state` (champ 2) ;
- `grantedReward` (champ 3) remplace la récompense de config **quand il est
  présent** : c'est la récompense réellement accordée (par exemple un tirage
  aléatoire résolu côté serveur) ;
- `RequiredProgress` est lu depuis le premier `Criterion` du palier.

---

## 3. `ProgressionRewardItemRuntime.UpdateState` — VA `0x183D2D570`

```text
UpdateState(ProgressionItemState state):
    oldState = _state
    _justAcquired = (oldState != Granted && state.state == Granted)   // +0x14
    _state = state.state                                              // +0x18
    _lastActioned = DateTimeOffset.FromUnixTimeSeconds(state.unixTimeSeconds).ClockDateTime
    if state.grantedReward != null:
        _reward.FromProto(state.grantedReward)
    RuntimeUpdated?.Invoke()
```

- `JustAcquired` n'est vrai qu'à la **transition** vers `Granted` : c'est le
  signal d'animation (`BattlepassPostGameVM`, `TriggerItemJustReachedAnimation`) ;
- `LastActioned` vient de l'horodatage serveur (`unixTimeSeconds`), pas de
  l'heure locale ;
- `steamRequestId` (champ 4) n'est pas lu par ce runtime : il sert au serveur à
  corréler une opération Steam (par exemple une conversion de doublons).

---

## 4. `ProgressionRuntime.UpdateState` — VA `0x183D30BC0`

```text
UpdateState(IEnumerable<ProgressionRewardItemRuntime> rewardItems,
            ProgressionState updatedState):
    if updatedState == null: NRE
    index = updatedState.items.ToDictionary(i => i.id)
    pour chaque item de rewardItems:
        if index.TryGetValue(item.Id, out st):
            item.UpdateState(st)
```

Appariement **par `id`**, pas par position. Un palier sans état reste dans son
état précédent.

`BattlePassRuntime.UpdateState` appelle cette méthode deux fois : une pour la
track gratuite (`battlePassFree`), une pour la premium (`battlePassPaid`), puis
`Interleave` + `UpdateProgressionLevel`.

---

## 5. Détection d'une nouvelle récompense

### 5.1 `WereAdditionalRewardsGranted` — VA `0x183D30370`

```text
bool WereAdditionalRewardsGranted(List<EndOfGameProgressionReward> newRewards,
                                  ProgressionKey key):
    item = GetRewardItemForLevel(CurrentLevel)
    if item == null:
        return IsRewardInProgressionRewardCollection(newRewards, key)
    for each reward in newRewards:
        if reward.key == key
           and reward.rewardState.id == item.Id
           and reward.rewardState.state == Granted:
            return true
    return false
```

- compare la `ProgressionKey` (saison + progression) ;
- compare l'`id` du palier ;
- exige `RewardState.Granted`.

### 5.2 `GetNewlyGrantedAdditionalReward` — VA `0x183D30780`

```text
Reward GetNewlyGrantedAdditionalReward(EndOfGameProgressionReward reward,
                                       ProgressionKey key):
    if reward == null: return null
    if reward.key != key: return null
    item = GetRewardItemForLevel(CurrentLevel)
    if item == null: return null
    if reward.rewardState.id == item.Id: return null
    if reward.rewardState.state != Granted: return null
    return reward.rewardState.grantedReward
```

Utilisé par `BattlePassRuntime.GetNewlyGrantedAdditionalFreeReward/PaidReward`
(qui passent respectivement `_freeBattlePassKey` / `_paidBattlePassKey`).

### 5.3 `HasClaimedAllRewards` — VA `0x183D2F9B0`

```text
bool HasClaimedAllRewards:
    pour chaque item de _rewardItems:
        if item.State != Granted: return false
    return true
```

Vrai uniquement si **tous** les paliers sont `Granted`.

---

## 6. `GrantedNewReward` — le transport serveur → client

```text
message GrantedNewReward {
    oneof reward {
        EndOfGameProgressionReward progressionReward = 10;
        EndOfGameGamePlayedReward   gamePlayedReward  = 11;
        EndOfGameQuestReward        questReward       = 12;
        DailyLoginReward            dailyLoginReward  = 13;
        SocialLinkReward            socialLinkReward  = 14;
    }
}
```

Un `GrantedNewReward` de type `progressionReward` porte :

```text
message EndOfGameProgressionReward {
    ProgressionKey       key         = 1;   // saison + progression
    ProgressionItemState rewardState = 2;   // id + state + grantedReward + ...
}
```

Le client ne « claim » donc rien : il **reçoit** ces messages dans
`ReconcileProgressionResponse.newRewards` ou `EndOfGameResponse`, puis
`AccountService.HandleNewRewards` les distribue aux runtimes concernés.

---

## 7. Flux complet (prouvé)

```text
Serveur
  calcule la progression et les récompenses
  -> ReconcileProgressionResponse { playerProgression, newRewards[] }
     ou EndOfGameResponse { newRewards[], progression }

Client
  FrontServerIntegration.ProcessReconcileProgressionResponse
    -> AccountService.FrontServer_OnReconcileProgression
         -> HandleNewRewards(newRewards)
         -> HandleProgressionUpdate(playerProgression, flags, source)
              -> SeasonRuntime.UpdateState(...)
                   -> BattlePassRuntime.UpdateState(...)
                        -> ProgressionRuntime.UpdateState(items, state)
                             -> ProgressionRewardItemRuntime.UpdateState(state)
                                  -> _justAcquired si passage à Granted
                                  -> RuntimeUpdated -> UI

  GameServerIntegration.ProcessEndOfGameResponse
    -> AccountService.GameServer_EndOfGameResponse
         -> même chemin
```

### 7.1 Le « claim » visuel

`ProgressionVM` expose `ShouldPlayItemClaimAnimation` et
`ShouldPlayItemGlitchAnimation`. `BattlepassPostGameVM` joue
`FinishClaimRewardItemAnimation` / `FinishGlitchRewardItemAnimation` quand
`JustAcquired` est vrai. Le clic « claim » ferme le dialogue, il ne modifie pas
l'état.

---

## 8. Récompenses premium

Un palier premium a `RequiresSubscription = true`. Il reste verrouillé tant que
`BattlePassRuntime.IsSubscribed()` est faux :

```csharp
public override bool IsSubscribed()
    => SteamInventory.IsOwned(BattlePassEntitlementKey);
```

`ProgressionRewardItemVM` expose `RequiresSubscription` et `ItemLocked` ;
`ClosedBetaTooltip` indique que, pendant la CBT, les récompenses premium sont
claim gratuitement (comportement de test, pas la règle générale).

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| « claim » = requête client | le serveur accorde, le client anime |
| `JustAcquired` persiste | il n'est vrai qu'à la transition |
| apparier par position | l'appariement se fait par `id` |
| `state` absent = `None` | un item absent garde son état précédent |
| récompense de config = récompense accordée | `grantedReward` prime |
| `HasClaimedAllRewards` = au moins un | exige **tous** `Granted` |
| `RewardState.Pending` = erreur | c'est un état normal (en attente) |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183D2D470 0x183D2D570 0x183D30BC0
python -u il2cpp_disasm.py 0x183D30370 0x183D30780 0x183D2F9B0
```

Voir aussi : [04_progression_et_niveaux.md](04_progression_et_niveaux.md),
[06_premium_et_achat_de_niveaux.md](06_premium_et_achat_de_niveaux.md),
[fonctions/03_interleave_rewarditems.md](fonctions/03_interleave_rewarditems.md).