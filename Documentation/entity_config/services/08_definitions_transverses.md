# services/08 — Définitions transverses

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 32.

Les champs détaillés sont dans
[`../13_definitions_transverses.md`](../13_definitions_transverses.md).

| Type | Base | Cible proto |
|---|---|---|
| `FreeUnitRotationDefinition` | class | `FreeUnitRotationConfig` |
| `FreeUnitRotationManagementConfigDefinition` | `ScriptableObject` | `FreeUnitRotationManagementConfig` |
| `AttackModifierDefinition` | `ScriptableObject` | — |
| `DeckRecommendationDefinition` | class | — |
| `QuestDefinition` | `ScriptableObject` | — |
| `DailyQuestsDefinition` | class | `DailyQuestsConfig` |
| `DailyQuestsManagementConfigDefinition` | `ScriptableObject` | `DailyQuestsManagementConfig` |
| `WeeklyQuestsDefinition` | `IComparable<...>` | `WeeklyQuestsConfig` |
| `WeeklyQuestsManagementConfigDefinition` | `ScriptableObject` | `WeeklyQuestsManagementConfig` |
| `ProgressionDefinition` | `ScriptableObject` | — |
| `ProgressionRewardItemDefinition` | `IComparable<...>` | `ProgressionItemConfig` |
| `ProgressionManagementConfigDefinition` | `ScriptableObject` | `ProgressionManagementConfig` |
| `SeasonDefinition` | `ScriptableObject` | — |
| `SeasonManagementConfigDefinition` | `ScriptableObject` | `SeasonManagementConfig` |
| `BattlePassDefinition` | class | `BattlePassConfig` |
| `BattlePassProgressionDefinition` | `ProgressionDefinition` | — |
| `DailyLoginRewardTrackDefinition` | `ScriptableObject` | — |
| `DailyLoginRewardItemDefinition` | `IComparable<...>` | `DailyLoginRewardItemConfig` |
| `EntitlementDefinition` | `ScriptableObject` | — |
| `BundleDefinition` | class | (JSON) |
| `CosmeticDefinition` | `ScriptableObject` | — |
| `KeyboardTranslationDefinition` | `ScriptableObject` | — |
| `ABTestingBotConfigDefinition` | `ScriptableObject` | `ABTestingBotConfig` |
| `MatchmakingRegionManagementConfigDefinition` | `ScriptableObject` | `MatchmakingRegionManagementConfig` |
| `RestrictedRegionManagementConfigDefinition` | `ScriptableObject` | `RestrictedRegionManagementConfig` |
| `SocialLinkConfigDefinition` | `ScriptableObject` | `SocialLinkConfig` |
| `SocialLinkRewardItemDefinition` | `IComparable<...>` | `SocialLinkRewardItemConfig` |
| `SurveyConfigDefinition` | class | `SurveyConfig` |
| `SurveyEnvironmentConfigDefinition` | class | `SurveyEnvironmentConfig` |
| `SurveyManagementConfigDefinition` | class | `SurveyManagementConfig` |
| `ServiceDataConfigDefinition` | `ScriptableObject` | `ServiceDataConfig` |
| `ServiceGeneralSettingsDefinition` | class | `ServiceGeneralSettingsConfig` |

---

## Patterns

| Pattern | Types | Sens |
|---|---|---|
| item indexé par `_id` | `ProgressionRewardItemDefinition`, `DailyLoginRewardItemDefinition`, `SocialLinkRewardItemDefinition`, `WeeklyQuestsDefinition` | `_edit`@`0x10`, `_id`/`Id`@`0x14` |
| conteneur + `GetNextAvailableId` | `ProgressionDefinition`, `DailyLoginRewardTrackDefinition`, `WeeklyQuestsManagementConfigDefinition` | id libre suivant |
| `ToProto(ServiceDataConfig)` | `FreeUnitRotationDefinition`, `DailyQuestsDefinition`, `WeeklyQuestsDefinition`, `ProgressionManagementConfigDefinition`, `SeasonManagementConfigDefinition` | config serveur |
| `ToProto()` | les autres | config autonome |
| management racine | `ServiceDataConfigDefinition` | agrège tout |

## Réimplémentation (item indexé)

```csharp
public class ProgressionRewardItemDefinition
    : IComparable<ProgressionRewardItemDefinition>, IEquatable<ProgressionRewardItemDefinition>
{
    private bool _edit;               // 0x10
    private uint _id;                 // 0x14
    private Reward _reward;           // 0x18
    private ProgressionCriteria _criteria; // 0x20

    public uint ID => _id;
    public ProgressionItemConfig ToProto() => new ProgressionItemConfig { /* ... */ };
    public int CompareTo(ProgressionRewardItemDefinition o) => _id.CompareTo(o._id);
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_entityconfig_api.txt` |
| base classes | prouvé | `DiffableCs` |
| cibles `ToProto` | prouvé | signatures |
| `ServiceDataConfigDefinition.ToProto` | prouvé | `0x183E14C20` |

**État** : complet.

---

## Voir aussi

- [`../13_definitions_transverses.md`](../13_definitions_transverses.md)
- [`../14_assets_et_chargement.md`](../14_assets_et_chargement.md)