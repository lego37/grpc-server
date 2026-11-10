# 04 — Progression et niveaux

**Rôle** : documenter le calcul exact du niveau, des seuils cumulés et de la
barre de progression, ainsi que l'assignation des niveaux aux paliers.

Preuves : `UpdateProgressionLevel` `0x183D2F510`,
`AssignProgressionRequiredLevel` `0x183D317C0`,
`MergeRewardsByRequiredProgress` `0x183D312E0`,
`GetRewardItemForLevel` `0x183D302C0`,
`GetAllLockedItemsToLevel` `0x183D300D0`,
`GetTotalProgressToLevel` (contrat), `ProgressionRuntime.cs`.

---

## 1. Modèle

Chaque palier (`ProgressionRewardItemRuntime`) porte :

| Champ | Offset | Sens |
|---|---:|---|
| `RequiredLevel` | `+0x40` | numéro de niveau (1-based) |
| `RequiredProgress` | `+0x48` | **total cumulé** d'XP pour atteindre ce palier |
| `State` | `+0x18` | `None` / `Pending` / `Granted` |

Le `ProgressionRuntime` porte :

| Champ | Offset | Sens |
|---|---:|---|
| `_rewardItems` | `+0x10` | liste des paliers (free+paid intercalés) |
| `CurrentLevel` | `+0x34` | niveau courant |
| `CurrentTotalProgress` | `+0x38` | XP totale du joueur |
| `CurrentProgressToNextLevel` | `+0x40` | XP dans le niveau courant |
| `TotalProgressToNextLevel` | `+0x48` | XP requise pour le niveau suivant |
| `MaxLevelProgress` | `+0x20` | seuil du dernier palier |
| `Previous*` | `+0x50..+0x68` | valeurs avant la dernière mise à jour |
| `ProgressionUpdated` | `+0x28` | événement UI |

---

## 2. `UpdateProgressionLevel` — VA `0x183D2F510`

**Algorithme prouvé** :

```text
UpdateProgressionLevel(ulong progress, StateUpdateSource source):
    if source == 1:                       # StateUpdateSource.EndofGame
        PreviousTotalProgress          = CurrentTotalProgress
        PreviousLevel                  = CurrentLevel
        PreviousProgressToNextLevel    = CurrentProgressToNextLevel
        PreviousTotalProgressToNextLevel = TotalProgressToNextLevel

    CurrentTotalProgress = progress

    # trouver le niveau : premier palier dont le seuil dépasse progress
    level = 0
    while level < rewardItems.Count and rewardItems[level].RequiredProgress <= progress:
        level += 1

    if level >= rewardItems.Count:
        # au-delà du dernier palier
        CurrentLevel = rewardItems.Count
        total = rewardItems[Count-1].RequiredProgress
        CurrentProgressToNextLevel = progress - total
        TotalProgressToNextLevel   = 0
    else:
        current       = rewardItems[level].RequiredProgress
        previous      = 0 if level == 0 else rewardItems[level-1].RequiredProgress
        CurrentLevel  = level
        CurrentProgressToNextLevel = progress - previous
        TotalProgressToNextLevel   = current - previous

    MaxLevelProgress = rewardItems[Count-1].RequiredProgress
    ProgressionUpdated?.Invoke()
```

Points prouvés par le désassemblage :

- comparaison `rewardItems[i].RequiredProgress <= progress` pour avancer
  (`0x183D2F606` : `cmp qword ptr [rdx + 0x48], rsi` / `ja`) ;
- `CurrentProgressToNextLevel = progress - seuil_précédent` (`0x183D2F64E`) ;
- `TotalProgressToNextLevel = seuil_courant - seuil_précédent` (`0x183D2F654`) ;
- `MaxLevelProgress = rewardItems[last].RequiredProgress` (`0x183D2F803`) ;
- `Previous*` copiés quand `source == 1` (`0x183D2F560`).

### 2.1 Conséquence importante

`CurrentLevel` est **l'index du premier palier non atteint**, pas
« nombre de paliers franchis + 1 ». Quand le joueur a exactement le seuil du
palier `i`, il est encore au niveau `i` (le `<=` fait avancer tant que le seuil
est atteint). Cela se traduit par un niveau affiché 1-based via `RequiredLevel`.

```text
progress <  seuil[0]        -> CurrentLevel = 0  (aucun palier)
seuil[i] <= progress < seuil[i+1] -> CurrentLevel = i+1
progress >= seuil[last]     -> CurrentLevel = Count (max)
```

La barre UI utilise `CurrentLevel`, `CurrentProgressToNextLevel` et
`TotalProgressToNextLevel` (voir [07](07_ui_et_scenes.md)).

---

## 3. `AssignProgressionRequiredLevel` — VA `0x183D317C0`

Appelé après `InterleaveFreeAndPaidRewardItems` et
`MergeRewardsByRequiredProgress`. Il parcourt `_rewardItems` dans l'ordre et :

```text
pour i de 0 à Count-1:
    item[i].RequiredLevel = i + 1
    si i > 0 et item[i].RequiredProgress <= item[i-1].RequiredProgress:
        Debug.LogError("Required progress for level {0} is the same as the
                        previous level in progression {1}.")
```

**Conséquences** :

- les `RequiredLevel` sont **toujours** recalculés (1-based), jamais lus du proto ;
- deux paliers ne doivent pas avoir le même seuil, sinon le second est
  inatteignable et un log d'erreur est émis ;
- l'ordre du tableau `_rewardItems` fixe l'ordre des niveaux.

---

## 4. `MergeRewardsByRequiredProgress` — VA `0x183D312E0`

Fusionne les paliers qui partagent le même `RequiredProgress`. Utilisé quand
plusieurs récompenses (free et paid) tombent au même niveau : elles sont
regroupées dans un seul palier logique via `Reward.MergeWithRewards`.

```text
MergeRewardsByRequiredProgress(List<ProgressionRewardItemRuntime> items):
    trier par RequiredProgress (comparateur `b__69_0`)
    pour chaque groupe de même RequiredProgress:
        fusionner les Reward des items
        conserver un seul item représentatif
```

Le comparateur est `<>c.<MergeRewardsByRequiredProgress>b__69_0` (tri croissant
sur `RequiredProgress`).

---

## 5. `GetRewardItemForLevel` — VA `0x183D302C0`

```text
ProgressionRewardItemRuntime GetRewardItemForLevel(uint level):
    if level < 1 or level > rewardItems.Count: return null
    return rewardItems[level - 1]
```

Attention : `level` est **1-based**, mais `CurrentLevel` est 0-based (index).
C'est pourquoi les appelants font `GetRewardItemForLevel(CurrentLevel)` et
obtiennent le palier **suivant** quand `CurrentLevel` est un index.

---

## 6. `GetAllLockedItemsToLevel` — VA `0x183D300D0`

```text
IEnumerable<ProgressionRewardItemRuntime> GetAllLockedItemsToLevel(uint level):
    return Enumerable.Range(1, level)
        .Select(i => GetRewardItemForLevel(i))
        .Where(item => item != null && <prédicat de verrou>)
```

Le prédicat `b__61_1` filtre les items non réclamés / verrouillés. Utilisé par
les écrans post-partie pour lister ce qui reste à débloquer.

---

## 7. `GetTotalProgressToLevel` (contrat)

```text
ulong GetTotalProgressToLevel(uint level):
    item = GetRewardItemForLevel(level)
    return item != null ? item.RequiredProgress : MaxLevelProgress
```

Seuil cumulé nécessaire pour atteindre `level`.

---

## 8. Exemple numérique

**Données réelles** : voir [`12_donnees_reelles_battlepass.md`](12_donnees_reelles_battlepass.md)
(seuils CBT2 : free `16500…110000`, paid `5500…104500`). L'exemple ci-dessous
est **illustratif** : 5 paliers, seuils `[0, 100, 250, 450, 700]` (XP cumulée),
joueur à `progress = 300`.

```text
level = 0
seuil[0]=0     <= 300 -> level=1
seuil[1]=100   <= 300 -> level=2
seuil[2]=250   <= 300 -> level=3
seuil[3]=450   >  300 -> stop

CurrentLevel = 3
previous      = seuil[2] = 250
current       = seuil[3] = 450
CurrentProgressToNextLevel = 300 - 250 = 50
TotalProgressToNextLevel   = 450 - 250 = 200
MaxLevelProgress           = 700
```

Affichage : niveau 3, barre `50 / 200`, prochain palier au niveau 4.

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| utiliser `CurrentLevel` comme 1-based | c'est un index 0-based |
| `GetRewardItemForLevel(CurrentLevel)` = palier courant | c'est le palier **suivant** |
| seuils non strictement croissants | `AssignProgressionRequiredLevel` log une erreur |
| `TotalProgressToNextLevel == 0` au dernier niveau | normal (pas de niveau suivant) |
| recalculer les seuils depuis les `Reward` | les seuils viennent des `Criteria` |
| oublier la copie `Previous*` | animations de level-up cassées |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183D2F510 0x183D317C0 0x183D302C0 0x183D312E0
```

Voir aussi : [05_recompenses_et_claim.md](05_recompenses_et_claim.md),
[fonctions/02_updateprogressionlevel.md](fonctions/02_updateprogressionlevel.md).