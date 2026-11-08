# services/05 — Filtres de quête (6)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 6.

---

## `IQuestFilter`

```csharp
public interface IQuestFilter
{
    bool Filter(QuestRuntimeState quest);
}
```

## Implémentations

| Type | Base | Champs (offset) | `Filter` |
|---|---|---|---|
| `AllQuestsFilter` | `IQuestFilter` (class) | — | `0x1806E1550` (`return true`) |
| `CurrentQuestsFilter` | `IQuestFilter` (struct) | — | `0x183DD66E0` |
| `CompletedQuestsFilter` | `IQuestFilter` (struct) | — | `0x183DD6670` |
| `ActiveQuestsFilter` | `IQuestFilter` (class) | `_tailoredUXManager`@`0x10` | `0x183DD6650` |

## `QuestFilterType`

`ALL=0`, `CURRENT=1`, `COMPLETE=2`, `ACTIVE=3`.

## `QuestFilterManager`

| Offset | Champ |
|---:|---|
| `0x10` | `_allQuestsFilter` (`AllQuestsFilter`) |
| `0x18` | `_currentQuestsFilter` (`CurrentQuestsFilter`) |
| `0x19` | `_completedQuestsFilter` (`CompletedQuestsFilter`) |
| `0x20` | `_activeQuestsFilter` (`ActiveQuestsFilter`) |
| `0x28` | `_tailoredUXManager` (`TailoredUXManager`) |

`QuestFilterManager(TailoredUXManager)` (`0x183DD6980`) ;
`GetQuestFilter(QuestFilterType)` (`0x183DD6B70`) renvoie le filtre
correspondant.

## Comportement

Le manager crée les quatre filtres et les renvoie selon `QuestFilterType` :

```csharp
public IQuestFilter GetQuestFilter(QuestFilterType type)   // 0x183DD6B70
{
    switch (type)
    {
        case QuestFilterType.ALL:      return _allQuestsFilter;
        case QuestFilterType.CURRENT:  return _currentQuestsFilter;
        case QuestFilterType.COMPLETE: return _completedQuestsFilter;
        case QuestFilterType.ACTIVE:   return _activeQuestsFilter;
        default: return null;
    }
}
```

`AllQuestsFilter.Filter` (`0x1806E1550`) partage son corps avec un getter
constant : elle renvoie toujours `true`. `ActiveQuestsFilter.Filter`
(`0x183DD6650`) s'appuie sur `TailoredUXManager` pour savoir quelles quêtes
sont actives.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `QuestFilterType` | prouvé | `QuestFilterType.cs` |
| `GetQuestFilter` | prouvé | `0x183DD6B70` |
| champs/offsets | prouvé | `_cond_api.txt` |

**État** : complet.

---

## Voir aussi

- LOT-14 (`quests/`, à venir) pour `QuestRuntimeState`/`TailoredUXManager`
