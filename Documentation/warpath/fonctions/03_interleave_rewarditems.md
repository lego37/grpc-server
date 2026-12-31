# 03 — Récompenses : interleave, merge et sélection

**Rôle** : documenter comment les deux tracks (gratuite et premium) sont
fusionnées en une seule liste de paliers, comment les paliers de même seuil sont
fusionnés, et comment on retrouve un palier/nouvelle récompense.

| Méthode | VA | Signature |
|---|---|---|
| `InterleaveFreeAndPaidRewardItems` | `0x183E25630` | `void ()` |
| `MergeRewardsByRequiredProgress` | `0x183D312E0` | `void (List<ProgressionRewardItemRuntime>)` |
| `GetRewardItemForLevel` | `0x183D302C0` | `ProgressionRewardItemRuntime (uint level)` |
| `GetAllLockedItemsToLevel` | `0x183D300D0` | `IEnumerable<...> (uint level)` |
| `WereAdditionalRewardsGranted` | `0x183D30370` | `bool (List<EndOfGameProgressionReward>, ProgressionKey)` |
| `GetNewlyGrantedAdditionalReward` | `0x183D30780` | `Reward (EndOfGameProgressionReward, ProgressionKey)` |

---

## 1. `InterleaveFreeAndPaidRewardItems` — `0x183E25630`

### 1.1 Contrat prouvé

```text
InterleaveFreeAndPaidRewardItems():
    free = _freeRewardItems        // [+0xb8]
    paid = _paidRewardItems        // [+0xc0]
    merged = fusion(free, paid, clé = RequiredProgress)   // lambda b__35_0
    _rewardItems = merged          // [+0x10]
    AssignProgressionRequiredLevel()
```

### 1.2 Points prouvés

| Comportement | Instruction |
|---|---|
| lecture des deux listes | `0x183E256C8` `[rsi+0xc0]`, `0x183E256CF` `[rsi+0xb8]` |
| lambda `Func<ProgressionRewardItemRuntime, ulong>` | TypeInfo `0x186AD7E10` |
| stockage du résultat | `0x183E25883` `[rsi+0x10]` |
| `AssignProgressionRequiredLevel` | `0x183E258E6` `jmp 0x183D317C0` |

La lambda `b__35_0` extrait `RequiredProgress` de chaque palier
(`0x183E25ED0`), ce qui indique une **fusion ordonnée par seuil** et non une
simple alternance free/paid.

### 1.3 Conséquence

`_rewardItems` contient **une seule séquence** de paliers, triée par
`RequiredProgress`, mêlant gratuit et premium. C'est cette liste que l'UI
parcourt et que `GetRewardItemForLevel` indexe.

### 1.4 Pièges

| Piège | Réalité |
|---|---|
| alternance 1 free / 1 paid | la fusion se fait par seuil, pas par position |
| `_rewardItems` = free + paid concaténés | c'est une fusion ordonnée |
| oublier `AssignProgressionRequiredLevel` | `RequiredLevel` faux |

---

## 2. `MergeRewardsByRequiredProgress` — `0x183D312E0`

### 2.1 Contrat

```text
MergeRewardsByRequiredProgress(items):
    trier items par RequiredProgress       // comparateur b__69_0
    pour chaque groupe de même RequiredProgress:
        fusionner les Reward (Reward.MergeWithRewards)
        conserver un item représentatif
```

### 2.2 Points prouvés

- comparateur `<>c.<MergeRewardsByRequiredProgress>b__69_0` (TypeInfo
  `0x186AD7E10`-like) ;
- `Reward.MergeWithRewards(IEnumerable<Reward>)` dans `Reward.cs` ;
- appelé par `ProgressionRuntime.FromProto` après la construction des paliers.

### 2.3 Conséquence

Quand un palier gratuit et un palier premium tombent au même seuil, ils
deviennent **un seul** palier logique dont le `Reward` contient les deux
récompenses. L'UI affiche alors un palier avec plusieurs items.

### 2.4 Piège

| Piège | Réalité |
|---|---|
| deux paliers même seuil = deux lignes | fusionnés en une |
| la récompense premium est perdue | elle est fusionnée dans le `Reward` |

---

## 3. `GetRewardItemForLevel` — `0x183D302C0`

```text
GetRewardItemForLevel(uint level):
    if level < 1 or level > _rewardItems.Count: return null
    return _rewardItems[level - 1]
```

### Piège

`level` est **1-based**, `CurrentLevel` est **0-based**. Donc
`GetRewardItemForLevel(CurrentLevel)` renvoie le palier d'index `CurrentLevel-1`
(le palier précédent) ou `null` si `CurrentLevel == 0`. Les appelants qui
veulent le **prochain** palier utilisent `CurrentLevel + 1`.

---

## 4. `GetAllLockedItemsToLevel` — `0x183D300D0`

```text
GetAllLockedItemsToLevel(uint level):
    return Enumerable.Range(1, level)
        .Select(i => GetRewardItemForLevel(i))
        .Where(item => item != null && <verrouillé>)
```

Le prédicat `b__61_1` filtre les items non réclamés. Utilisé par
`UIShopBPPurchaseVM.FinalizeBattlePassPurchase` pour lister les récompenses
débloquées par l'achat du pass.

---

## 5. `WereAdditionalRewardsGranted` — `0x183D30370`

```text
WereAdditionalRewardsGranted(List<EndOfGameProgressionReward> newRewards,
                             ProgressionKey key):
    item = GetRewardItemForLevel(CurrentLevel)
    if item == null:
        return IsRewardInProgressionRewardCollection(newRewards, key)
    for each r in newRewards:
        if r.key == key
           and r.rewardState.id == item.Id
           and r.rewardState.state == Granted:
            return true
    return false
```

### Points prouvés

- `GetRewardItemForLevel(CurrentLevel)` (`0x183D30401`) ;
- comparaison de `ProgressionKey` (`0x183D30524` `Equals`) ;
- comparaison d'id (`0x183D30539` `cmp eax,[r14+0x10]`) ;
- test `state == 2` (`0x183D30543` `cmp [rcx+0x1c],2`).

### Piège

Le `CurrentLevel` 0-based fait que `GetRewardItemForLevel(CurrentLevel)`
sélectionne le palier **précédent**. C'est volontaire : on vérifie la récompense
du palier **atteint** lors de la dernière montée.

---

## 6. `GetNewlyGrantedAdditionalReward` — `0x183D30780`

```text
GetNewlyGrantedAdditionalReward(EndOfGameProgressionReward reward,
                                ProgressionKey key):
    if reward == null: return null
    if reward.key != key: return null
    item = GetRewardItemForLevel(CurrentLevel)
    if item == null: return null
    if reward.rewardState.id == item.Id: return null   // déjà connu
    if reward.rewardState.state != Granted: return null
    return reward.rewardState.grantedReward
```

Utilisé par `BattlePassRuntime.GetNewlyGrantedAdditionalFreeReward` et
`...PaidReward` avec les clés `_freeBattlePassKey` / `_paidBattlePassKey`.

---

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E25630 0x183D312E0 0x183D302C0
python -u il2cpp_disasm.py 0x183D300D0 0x183D30370 0x183D30780
```

Voir aussi : [../05_recompenses_et_claim.md](../05_recompenses_et_claim.md),
[../04_progression_et_niveaux.md](../04_progression_et_niveaux.md).