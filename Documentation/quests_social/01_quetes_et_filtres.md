# 01 — Quêtes et filtres

**Rôle** : décrire les types de quête restants et leur lien avec les filtres.

---

## 1. `QuestUtil`

```csharp
public static int GetResultCount(List<QuestRuntimeState> quests,
                                 IQuestFilter filter);   // 0x183DD6750
```

Parcourt `quests` et compte ceux pour lesquels `filter.Filter(quest)` est vrai.
S'appuie sur `IQuestFilter` (`TypeInfo 0x186B57F80`), documenté dans
[`../conditions/services/05_filtres_quete.md`](../conditions/services/05_filtres_quete.md).

```csharp
// reconstruction
public static int GetResultCount(List<QuestRuntimeState> quests, IQuestFilter filter)
{
    int n = 0;
    foreach (var q in quests)
        if (filter.Filter(q)) n++;
    return n;
}
```

## 2. `QuestItem`

| Offset | Champ |
|---:|---|
| `0x18` | `_definition` (`QuestDefinition`) |

Méthodes : `get_Definition`, `GetName`, `ToProto()` (`0x183DD9D80`) →
`QuestConfig` (protobuf).

`QuestItem : IntegerElement<QuestItem, QuestItemTable>` : élément d'asset
décrivant une quête, converti en proto pour l'envoi au serveur.

## 3. `DailyLoginRewardTrackTable`

`IntTable<DailyLoginRewardTrackDefinition, DailyLoginRewardTrackTable>` : table
des **pistes** de récompenses de connexion quotidienne. Les runtimes
(`DailyLoginRewardTrackRuntime`, `DailyLoginRewardItemRuntime`) sont en
[`../ui_vm/`](../ui_vm/10_models_et_reglages.md).

## 4. Le manager et les filtres (rappel)

| Type | Où |
|---|---|
| `QuestManager` | docs de données (`RGame/06`) |
| `QuestTable`, `QuestDefinition`, `QuestConfig`, `QuestRuntimeState` | docs de données + `conditions/` |
| `QuestFilterManager`, `IQuestFilter`, `Active/All/Completed/CurrentQuestsFilter`, `QuestFilterType` | [`../conditions/services/05_filtres_quete.md`](../conditions/services/05_filtres_quete.md) |
| `QuestProgressModel` (UI) | [`../ui_vm/services/02_models.md`](../ui_vm/services/02_models.md) |

---

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GetResultCount` | prouvé | `0x183DD6750` |
| `QuestItem.ToProto` | prouvé | `0x183DD9D80` |
| `DailyLoginRewardTrackTable` = `IntTable` | prouvé | `_quest_api.txt` |

**État** : complet.

---

## 6. Voir aussi

- [`services/01_quetes.md`](services/01_quetes.md)
- [`../conditions/10_conditions_par_domaine.md`](../conditions/10_conditions_par_domaine.md)
