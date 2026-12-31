# 12 — Exigences d'événement

**Rôle** : décrire `IEventRequirement`/`IEventRequirementMonitor` et leurs
implémentations.

---

## 1. `IEventRequirement`

```csharp
public interface IEventRequirement : IEvaluateContext
{
    string Name { get; }
}
```

Une exigence est un `IEvaluateContext` **nommé**. Le nom sert au debug
(`LabelFilterPrereq` compose son nom depuis ses filtres).

## 2. `IEventRequirementMonitor`

```csharp
public interface IEventRequirementMonitor
{
    IEventRequirement Requirement { get; }
    bool IsRepresentativeRequirement(EventContext context);
    bool MeetRequirement(EventContext context);
}
```

- `Requirement` : l'exigence surveillée.
- `MeetRequirement` : décide si l'exigence est satisfaite.
- `IsRepresentativeRequirement` : indique si l'événement est **représentatif**
  de l'exigence (utile pour les sets de labels).

## 3. `EventRequirementElement`

`IntegerElement<EventRequirementElement, EventRequirementTable>` +
`IEventRequirementMonitor`.

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `Name` | string |
| `0x20` | `Requirement` | `IEventRequirement` |
| `0x28` | `Conditions` | `Condition[]` |

Méthodes : `DefaultName()`, `GetName()`, `get_Requirement`.

### Comportement prouvé

- `IEventRequirementMonitor.MeetRequirement` (`0x183E1CFB0`) :
  évalue `Requirement` (`IEvaluateContext`/`0x186B02668`), puis
  `EvaluateRequirement(Conditions, ctx)` (`0x183BD1650`) ; les deux doivent être
  vrais.
- `IEventRequirementMonitor.IsRepresentativeRequirement` (`0x183E1D030`) :
  inspecte si l'exigence est un `LabelFilterPrereq` (`0x186AD8660`) et compare
  les labels de présentation (`IntKey<PresentationLabel>` `0x186AD2048`,
  `IReadOnlySet<uint>` `0x186AB36C0`).

```csharp
// reconstruction
public bool MeetRequirement(EventContext ctx)
{
    return Requirement.Evaluate(ctx)                     // IEvaluateContext
        && EvaluateRequirement(Conditions, ctx);         // 0x183BD1650
}
```

## 4. `EventRequirementConditional`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `EventRequirementFromTable` | `IntKey<EventRequirementElement>` |
| `0x18` | `CustomRequirement` | `EventRequirementElement` |
| `0x20` | `LogicOperator` | `LogicOperator` |

`ResolveEventRequirement()` (`0x183BDA680`) :

```csharp
public EventRequirementElement ResolveEventRequirement()
{
    if (EventRequirementFromTable.Value == -1)       // cmp dword ptr [rbx+0x10], -1
        return CustomRequirement;                    // +0x18
    return StaticTables.Get(EventRequirementFromTable);   // 0x186B41368
}
```

`EventRequirementConditional` implémente aussi `IEvaluateContextConditional`
(`Evaluate` + `LogicOperator`).

## 5. `RequirementList`

`RequirementList : IEventRequirement, IEvaluateContext` :
`Requirements`@`0x10` (`EventRequirementConditional[]`).

```csharp
public bool Evaluate(EventContext ctx)
{
    // ET sur tous les EventRequirementConditional résolus
    foreach (var r in Requirements)
        if (!r.ResolveEventRequirement().MeetRequirement(ctx))
            return false;
    return true;
}
```

## 6. Contextes de monitoring

| Type | Champ (`+0x10`) | Rôle |
|---|---|---|
| `RequirementContextData` | `EventRequirement` (`IEventRequirementMonitor`) | contexte de suivi |
| `MonitorRequirementContextData` | `EventRequirement` (`IEventRequirementMonitor`) | contexte de monitor |

Les deux exposent `static Create(IEventRequirementMonitor)` et implémentent
`IContextData.Release()`.

## 7. `EventTriggerRequirementCache`

`internal class` qui indexe les `UnitStateEvent` par catégorie d'exigence :

| Champ | Contenu |
|---|---|
| `_noRequirementEvents` | événements sans exigence |
| `_labelEvents` | exigences de label |
| `_hitEvents` | `HitEventRequirement` |
| `_assetCreationEvents` | `AssetCreationRequirement` |
| `_armyColorChangedEvents` | `ArmyColorChangedRequirement` |
| `_interactionEvents` | `InteractionEventRequirement` |
| `_streakEvents` | exigences de streak |
| `_eventsByEntityState` | `SparseDataSet<List<UnitStateEvent>>` |
| `_eventsByEntityStateTransitions` | idem, transitions |

Méthodes : `RegisterRequirementEvents(UnitStateEvent[], IEventOwner)`,
`MarkAsImmutable`, `TriggerStateEvents`, `TriggerLabelEvents`,
`TriggerHitEvents`, `TriggerInteractionEvents`, `TriggerAssetCreationEvents`,
`TriggerArmyColorChangedEvents`, `TriggerKillStreakEvents`,
`TriggerAnimationsForState`.

Constantes : `MaxEntityStateEvents = 32`,
`MaxEntityStateTransitionEvents = 4`.

## 8. Implémentations concrètes

| Exigence | Champs (offset) | Nature |
|---|---|---|
| `FromToStateRequirement` | `From`@`0x10`, `To`@`0x14` | transition d'état |
| `ToStateRequirement` | `State`@`0x10` | état cible |
| `StateLabelRequirement` | `Prereq`@`0x10`, `PresentationLabelFilter`@`0x18` | état + label |
| `LabelFilterPrereq` | `LabelFilter`@`0x10`, `PresentationLabelFilter`@`0x18` | label seul |
| `HitEventRequirement` | `AttackRequirement`@`0x10` | coup reçu |
| `InteractionEventRequirement` | `Interaction`@`0x10` | interaction |
| `ArmyColorChangedRequirement` | — | changement de couleur |
| `AssetCreationRequirement` | — | création d'asset |
| `BoomStreakStateRequirement` | `Prereq`@`0x10`, `TargetUnitType`@`0x18`, `BoomStreakTargets`@`0x20` | série boom |
| `AlertEventRequirementElement` | `EventName`@`0x18` | alerte |
| `AlertEventRequirementTable` | — | table d'alertes |
| `RequirementList` | `Requirements`@`0x10` | agrégat |

## 9. Prérequis et données

| Type | Champs (offset) | Rôle |
|---|---|---|
| `Prerequisite` | `_requiredFilter`@`0x10`, `_techBuilding`@`0x18`, `_techTier`@`0x1C` | prérequis de construction |
| `EntityStatePrereq` | `AnyState`@`0x10`, `From`@`0x14`, `State`@`0x18`, `LabelFilter`@`0x20` | prérequis d'état |
| `TechRequirement` | `Building`@`0x0`, `Tier`@`0x4`, `AbilityGroup`@`0x8`, `AbilityButton`@`0x10` | prérequis tech |
| `TooltipRequirement` | `_techText`@`0x20`, `_hotkeyText`@`0x28`, `_techImage`@`0x30`, `_requirementsContent`@`0x38` | affichage de prérequis |
| `EventRequirementDataElement` | `Name`@`0x18`, `EventConfig`@`0x20` (`IEvent`) | données d'exigence |
| `EventRequirementDataTable` | — | table |
| `EventTriggerLabelSetIDContextData` | `CurrentLabelOverride`@`0x10` | override de label |

`Prerequisite.FromProto`/`ToProto` convertissent vers protobuf ;
`TechRequirement` est une struct de tooltip (`TooltipRequirement.UpdateRequirement`).

## 10. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `MeetRequirement` = `Requirement` + `Conditions` | prouvé | `0x183E1CFB0` |
| `IsRepresentativeRequirement` | prouvé | `0x183E1D030` |
| `ResolveEventRequirement` (table vs custom) | prouvé | `0x183BDA680` |
| `FromToState`/`ToState`/`StateLabel` | prouvé | `0x183BD9BA0` / `0x183BE4A60` / `0x183BE3F20` |
| champs/offsets | prouvé | `_cond_api` |

**État** : complet.

---

## 11. Voir aussi

- [`11_labels_et_caches.md`](11_labels_et_caches.md)
- [`services/03_exigences.md`](services/03_exigences.md)
- [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md)
