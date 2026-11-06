# 02 — `UpdateProgressionLevel` et `AssignProgressionRequiredLevel`

**Rôle** : calculer le niveau courant à partir de l'XP totale, et assigner les
numéros de niveau aux paliers.

| Méthode | VA | Signature |
|---|---|---|
| `UpdateProgressionLevel` | `0x183D2F510` | `void (ulong playerProgress, StateUpdateSource source)` |
| `AssignProgressionRequiredLevel` | `0x183D317C0` | `void ()` |

---

## 1. `UpdateProgressionLevel` — `0x183D2F510`

### 1.1 Algorithme

```text
UpdateProgressionLevel(progress, source):
    if source == 1:
        PreviousTotalProgress           = CurrentTotalProgress
        PreviousLevel                   = CurrentLevel
        PreviousProgressToNextLevel     = CurrentProgressToNextLevel
        PreviousTotalProgressToNextLevel= TotalProgressToNextLevel

    CurrentTotalProgress = progress

    level = 0
    while level < rewardItems.Count
          and rewardItems[level].RequiredProgress <= progress:
        level += 1

    if level >= rewardItems.Count:
        CurrentLevel = rewardItems.Count
        total        = rewardItems[Count-1].RequiredProgress
        CurrentProgressToNextLevel = progress - total
        TotalProgressToNextLevel   = 0
    else:
        current  = rewardItems[level].RequiredProgress
        previous = (level == 0) ? 0 : rewardItems[level-1].RequiredProgress
        CurrentLevel = level
        CurrentProgressToNextLevel = progress - previous
        TotalProgressToNextLevel   = current - previous

    MaxLevelProgress = rewardItems[Count-1].RequiredProgress
    ProgressionUpdated?.Invoke()
```

### 1.2 Points prouvés

| Comportement | Instruction |
|---|---|
| copie `Previous*` si `source == 1` (`EndofGame`) | `0x183D2F560` `cmp edi,1` |
| avance tant que `RequiredProgress <= progress` | `0x183D2F606` `cmp [rdx+0x48], rsi` / `ja` |
| `CurrentProgressToNextLevel = progress - previous` | `0x183D2F64E` `sub rsi, r14` |
| `TotalProgressToNextLevel = current - previous` | `0x183D2F654` `sub rbp, r14` |
| `MaxLevelProgress = last.RequiredProgress` | `0x183D2F803` |
| événement | `0x183D2F81C` `call [rax+0x18]` |

### 1.3 Champs

| Offset | Champ |
|---:|---|
| `+0x20` | `MaxLevelProgress` |
| `+0x28` | `ProgressionUpdated` |
| `+0x34` | `CurrentLevel` |
| `+0x38` | `CurrentTotalProgress` |
| `+0x40` | `CurrentProgressToNextLevel` |
| `+0x48` | `TotalProgressToNextLevel` |
| `+0x50` | `PreviousLevel` |
| `+0x58` | `PreviousProgressToNextLevel` |
| `+0x60` | `PreviousTotalProgressToNextLevel` |
| `+0x68` | `PreviousTotalProgress` |

### 1.4 Exemple

Seuils `[0, 100, 250, 450, 700]`, `progress = 300` :

```text
CurrentLevel = 3
CurrentProgressToNextLevel = 300 - 250 = 50
TotalProgressToNextLevel   = 450 - 250 = 200
MaxLevelProgress           = 700
```

### 1.5 Pièges

| Piège | Réalité |
|---|---|
| `CurrentLevel` 1-based | non, index 0-based |
| seuils inclusifs | `<=` : un palier au seuil exact est franchi |
| dernier palier | `TotalProgressToNextLevel = 0` |
| `source != 1` | pas de copie `Previous*` (pas d'animation level-up) |

---

## 2. `AssignProgressionRequiredLevel` — `0x183D317C0`

### 2.1 Algorithme

```text
AssignProgressionRequiredLevel():
    pour i de 0 à rewardItems.Count-1:
        rewardItems[i].RequiredLevel = i + 1          // [+0x40]
        if i > 0
           and rewardItems[i].RequiredProgress <= rewardItems[i-1].RequiredProgress:
            Debug.LogError(
              "Required progress for level {0} is the same as the previous level in progression {1}.",
              i + 1, Id)
```

### 2.2 Points prouvés

| Comportement | Instruction |
|---|---|
| `RequiredLevel = i + 1` | `0x183D31892` `lea eax,[rbx+1]` / `mov [rdx+0x40],eax` |
| comparaison avec le précédent | `0x183D318DF` `cmp rdi,[rax+0x48]` |
| log d'erreur | `0x183D3194E` avec la chaîne littérale |

### 2.3 Conséquences

- `RequiredLevel` **n'est jamais lu du proto** : il est toujours recalculé ;
- l'ordre du tableau `_rewardItems` définit les niveaux ;
- deux seuils égaux ⇒ log d'erreur et palier inatteignable ;
- appelé après `Interleave` + `Merge`.

### 2.4 Pièges

| Piège | Réalité |
|---|---|
| lire `RequiredLevel` du proto | il est recalculé |
| croire que le log est bloquant | c'est un `Debug.LogError`, pas une exception |
| seuils non triés | `Merge` trie avant, mais `Interleave` doit produire un ordre cohérent |

---

## 3. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183D2F510 0x183D317C0
```

Voir aussi : [../04_progression_et_niveaux.md](../04_progression_et_niveaux.md).