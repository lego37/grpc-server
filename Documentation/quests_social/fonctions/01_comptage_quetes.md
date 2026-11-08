# fonctions/01 — Comptage filtré de quêtes

**Rôle** : prouver `QuestUtil.GetResultCount`.
**État** : **complet**.

---

## 1. Signature

```csharp
public static int GetResultCount(List<QuestRuntimeState> quests,
                                 IQuestFilter filter);   // 0x183DD6750
```

## 2. Comportement prouvé

```text
1. TypeInfo:IQuestFilter (0x186B57F80)
2. parcourt la List<QuestRuntimeState>
3. appelle filter.Filter(quest) pour chaque élément
4. incrémente le compteur quand vrai
5. renvoie le total
```

## 3. Réimplémentation

```csharp
public static int GetResultCount(List<QuestRuntimeState> quests, IQuestFilter filter)
{
    if (quests == null) return 0;
    int n = 0;
    for (int i = 0; i < quests.Count; i++)
        if (filter.Filter(quests[i])) n++;
    return n;
}
```

## 4. Usage

```csharp
var filter = questFilterManager.GetQuestFilter(QuestFilterType.ACTIVE);
int active = QuestUtil.GetResultCount(allQuestStates, filter);
```

`IQuestFilter` et `QuestFilterType` sont documentés dans
[`../../conditions/services/05_filtres_quete.md`](../../conditions/services/05_filtres_quete.md).

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GetResultCount` filtre via `IQuestFilter` | prouvé | `0x183DD6750` |
| `TypeInfo:IQuestFilter` | prouvé | `0x186B57F80` |

**État** : complet.

---

## 6. Voir aussi

- [`../01_quetes_et_filtres.md`](../01_quetes_et_filtres.md)
- [`../services/01_quetes.md`](../services/01_quetes.md)