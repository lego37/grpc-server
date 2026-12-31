# fonctions/06 — `ServiceDataConfig` et définitions

**Rôle** : prouver la conversion agrégée des définitions de service.
**État** : **complet**.

---

## 1. `ServiceDataConfigDefinition.ToProto()` — `0x183E14C20`

```text
new GamePb.ServiceDataConfig()
p.ServiceGeneralSettings      = _serviceGeneralSettings.ToProto()
p.SurveyManagement            = _surveyManagement.ToProto()
p.ProgressionManagement       = _progressionManagement.ToProto(serviceConfig)  // 0x183E125E0
p.FreeUnitRotationManagement  = _freeUnitRotationManagement.ToProto(serviceConfig)
p.MatchmakingRegionManagement = _matchmakingRegionManagement.ToProto()
p.AiManagement                = _aiManagement.ToProto()                 // LOT-10
p.SocialLinkConfig            = _socialLinkConfig.ToProto()
p.RestrictedRegionManagement  = _restrictedRegionConfig.ToProto()
```

## 2. `ProgressionManagementConfigDefinition.ToProto` — `0x183E125E0`

```text
p.ProvingGrounds            = _provingGrounds -> ProvingGroundsManagementConfig
p.DailyLoginRewardsTrack    = _dailyLoginRewardsTrack (IntKey<DailyLoginRewardTrackItem>)
p.OnboardingGraduationConditionsConfig
p.MatchmakingQueueRewardConditions[]
p.SoftCurrencyGrantBundleSize[]
p.SeasonConfigDefinition    = _seasonConfigDefinition.ToProto(serviceConfig)
p.DailyQuestsManagement     = _dailyQuestsManagementDefinition.ToProto(serviceConfig)
```

## 3. Patterns `ToProto`

| Pattern | Sens |
|---|---|
| `ToProto()` | config autonome (sondages, social, régions, battle pass, items) |
| `ToProto(ServiceDataConfig)` | config dépendant d'autres données (rotation, quêtes, saisons, progression) |
| `ToJson()` | `BundleDefinition` (export JSON) |

## 4. Items indexés

`ProgressionRewardItemDefinition`, `DailyLoginRewardItemDefinition`,
`SocialLinkRewardItemDefinition`, `WeeklyQuestsDefinition` :

```text
_edit (0x10) | _id/Id (0x14) | payload
ToProto() -> *Config
CompareTo/Equals/GetHashCode sur _id
```

`GetNextAvailableId` (conteneurs) : plus grand id + 1.

## 5. Réimplémentation

```csharp
public GamePb.ServiceDataConfig ToProto()
{
    var p = new GamePb.ServiceDataConfig();
    p.ServiceGeneralSettings = _serviceGeneralSettings.ToProto();
    p.SurveyManagement = _surveyManagement.ToProto();
    p.ProgressionManagement = _progressionManagement.ToProto(new ServiceDataConfig());
    p.FreeUnitRotationManagement = _freeUnitRotationManagement.ToProto(new ServiceDataConfig());
    p.MatchmakingRegionManagement = _matchmakingRegionManagement.ToProto();
    p.SocialLinkConfig = _socialLinkConfig.ToProto();
    p.RestrictedRegionManagement = _restrictedRegionConfig.ToProto();
    return p;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| agrégation `ServiceDataConfig` | prouvé | `0x183E14C20` |
| `ProgressionManagementConfig` | prouvé | `0x183E125E0` |
| signatures `ToProto` | prouvé | `_entityconfig_api.txt` |
| items indexés `_id`@`0x14` | prouvé | `_entityconfig_api.txt` |

**État** : complet.

---

## 7. Voir aussi

- [`../13_definitions_transverses.md`](../13_definitions_transverses.md)
- [`../services/08_definitions_transverses.md`](../services/08_definitions_transverses.md)