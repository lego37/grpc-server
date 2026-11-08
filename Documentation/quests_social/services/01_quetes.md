# services/01 — Quêtes (3)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 3.

| Type | Genre | Champs/méthodes | Preuve |
|---|---|---|---|
| `QuestUtil` | class (static) | `GetResultCount(List<QuestRuntimeState>, IQuestFilter)` | `0x183DD6750` |
| `QuestItem` | class (`IntegerElement<QuestItem, QuestItemTable>`) | `_definition`@`0x18` ; `GetName`, `ToProto()` | `0x183DD9D80` |
| `DailyLoginRewardTrackTable` | class (`IntTable`) | — | `_quest_api.txt` |

## Comportement prouvé

- `QuestUtil.GetResultCount` (`0x183DD6750`) compte les `QuestRuntimeState`
  qui passent `IQuestFilter.Filter` (`TypeInfo:IQuestFilter` `0x186B57F80`).
- `QuestItem.ToProto` (`0x183DD9D80`) convertit la `QuestDefinition` en
  `QuestConfig`.

## Types liés (déjà couverts)

`QuestManager`, `QuestTable`, `QuestDefinition`, `QuestConfig`,
`QuestRuntimeState` (docs de données) ; `QuestFilterManager`, `IQuestFilter`,
`Active/All/Completed/CurrentQuestsFilter`, `QuestFilterType`
([`../../conditions/services/05_filtres_quete.md`](../../conditions/services/05_filtres_quete.md)) ;
`QuestProgressModel` ([`../../ui_vm/services/02_models.md`](../../ui_vm/services/02_models.md)).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GetResultCount` | prouvé | `0x183DD6750` |
| `QuestItem.ToProto` | prouvé | `0x183DD9D80` |

**État** : complet.

---

## Voir aussi

- [`../01_quetes_et_filtres.md`](../01_quetes_et_filtres.md)