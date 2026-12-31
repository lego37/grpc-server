# 03 — Modèle de données

**Rôle** : décrire les données statiques du battle pass (saison, pass, tracks,
paliers, récompenses) et leurs équivalents proto, avec les champs exacts.

Preuves : `SeasonDefinition.cs`, `SeasonSource.cs`, `SeasonTable.cs`,
`BattlePassDefinition.cs`, `ProgressionDefinition.cs`,
`ProgressionRewardItemDefinition.cs`, `Reward.cs`, `ProgressionCriteria.cs`,
protos `CommonPb`, et désassemblage `BattlePassDefinition.ToProto` `0x183E14540`.

---

## 1. Table des saisons

```csharp
[CreateAssetMenu(fileName = "SeasonTable", menuName = "Scriptable Objects/Tables/Season Table")]
public class SeasonTable : IntTable<SeasonSource, SeasonTable> { }

public class SeasonSource : IntegerElement<SeasonSource, SeasonTable>
{
    private string _name;                       // +0x18
    private SeasonDefinition _seasonDefinition; // +0x20
    public SeasonDefinition SeasonDefinition { get; }
    public virtual string GetName();
    public SeasonConfig ToProto();              // -> CommonPb.SeasonConfig
}

[CreateAssetMenu(fileName = "SeasonDefinition", menuName = "Scriptable Objects/Season Definition")]
public class SeasonDefinition : ScriptableObject
{
    private BattlePassDefinition _battlePass;   // +0x18
    public BattlePassDefinition BattlePass { get; }
}
```

`SeasonConfig` (proto) :

| # | Champ | Type |
|---:|---|---|
| 1 | `seasonId` | `uint` |
| 2 | `battlePass` | `BattlePassConfig` |

---

## 2. Battle pass

```csharp
public class BattlePassDefinition
{
    private IntKey<ProgressionItem> _freeBattlePass;           // +0x10
    private IntKey<ProgressionItem> _paidBattlePass;           // +0x14
    private IntKey<Entitlement> _paidBattlePassEntitlement;    // +0x18
    public IntKey<ProgressionItem> FreeBattlePass { get; }
    public IntKey<ProgressionItem> PaidBattlePass { get; }
    public IntKey<Entitlement> PaidBattlePassEntitlement { get; }
    public BattlePassConfig ToProto();   // VA 0x183E14540
}

public class BattlePassProgressionDefinition : ProgressionDefinition { }
```

`BattlePassConfig` (proto) :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `battlePassFreeProgressionId` | `uint` | id de la track gratuite |
| 2 | `battlePassPaidProgressionId` | `uint` | id de la track premium |
| 3 | `battlePassEntitlementId` | `uint` | entitlement du pass premium |

`ToProto` mappe `FreeBattlePass.Id → 1`, `PaidBattlePass.Id → 2`,
`PaidBattlePassEntitlement.Id → 3`.

---

## 3. Tracks de progression

```csharp
[CreateAssetMenu(fileName = "ProgressionTable", menuName = "Scriptable Objects/Tables/Progression Table")]
public class ProgressionTable : IntTable<ProgressionItem, ProgressionTable> { }

public class ProgressionItem : IntegerElement<ProgressionItem, ProgressionTable>
{
    private ProgressionDefinition _definition;  // +0x18
    public ProgressionDefinition Definition { get; }
}

public class ProgressionDefinition : ScriptableObject
{
    private ProgressionRewardItemDefinition[] _items;  // +0x18
    public ProgressionRewardItemDefinition[] Items { get; }
    public uint GetNextAvailableId(ProgressionRewardItemDefinition newItem);
}
```

- une `ProgressionDefinition` **est** une track : son tableau `Items` contient un
  palier par niveau ;
- l'ordre du tableau définit l'ordre des niveaux (voir
  [04](04_progression_et_niveaux.md)) ;
- `BattlePassProgressionDefinition` et `BattlePassItemSource` sont des
  spécialisations (marqueurs) de ces types.

---

## 4. Palier de récompense

```csharp
public class ProgressionRewardItemDefinition :
    IComparable, IComparable<ProgressionRewardItemDefinition>,
    IEquatable<ProgressionRewardItemDefinition>
{
    private bool _edit;                     // +0x10
    private uint _id;                       // +0x14
    private Reward _reward;                 // +0x18
    private ProgressionCriteria _criteria;  // +0x20
    public uint ID { get; set; }
    public Reward Reward { get; }
    public ProgressionCriteria Criteria { get; }
    public ProgressionItemConfig ToProto();  // -> id + reward + criteria
}
```

`ProgressionItemConfig` (proto) : 1 `id`, 2 `reward`, 3 `criteria`.

---

## 5. Récompense

```csharp
public class Reward
{
    private RewardType _rewardType;                  // +0x10
    private RewardItemEntitlement[] _items;          // +0x18
    private RewardItemFeatureUnlock[] _features;      // +0x20
    private RewardItemStat[] _stats;                  // +0x28
    public bool IsEmpty();
    public void MergeWithRewards(IEnumerable<Reward> rewards);
    public void FromProto(CommonPb.Reward reward);
    public CommonPb.Reward ToProto();
}

public class RewardItemEntitlement { private IntKey<Entitlement> _id; }   // entitlement accordé
public class RewardItemFeatureUnlock { private FeatureUnlockBit _feature; }
public class RewardItemStat { private StatSource _statSource; }
```

`CommonPb.RewardType` (proto) : `Entitlement = 0`, `FeatureUnlock = 1`,
`Stat = 2`. Le message `Reward` est un `oneof` : son champ `rewardType` (1)
indique le type, et le `RewardItemOneofCase` a les numéros de champ
`None = 0`, `Entitlement = 5`, `FeatureUnlock = 6`, `Stats = 7`
(ne pas confondre les valeurs de l'enum avec les numéros de champ).

Exemples d'`Entitlement` d'un palier : unité, cosmétique, monnaie douce/dure,
bundle (`BundleDefinition`), coffre (`GeneratorDefinition`).

---

## 6. Critère (seuil de niveau)

```csharp
public class ProgressionCriteria
{
    private ProgressionOperator _operator;  // +0x10
    private Criterion[] _criteria;          // +0x18
    public bool CriteriaMet(StatSourceCollection statSource);
    public ProgressionCriteria ToProto();
}
```

Le **premier** `Criterion` porte la valeur du seuil ; lors de
`ProgressionRewardItemRuntime.FromProto`, `RequiredProgress` est copié depuis
`criteria.Criteria[0].??` (voir [04](04_progression_et_niveaux.md) et
`fonctions/01_fromproto.md`). Le `stat` est le `CriterionStat` de battle pass
(`_battlepassStat`) : l'XP de pass accumulée par le joueur.

---

## 7. Configuration globale

```csharp
public class ProgressionManagementConfigDefinition : ScriptableObject
{
    private ProvingGroundsManagementConfig _provingGrounds;                  // +0x18
    private IntKey<DailyLoginRewardTrackItem> _dailyLoginRewardsTrack;       // +0x20
    private OnboardingGraduationConditionsConfig _onboarding;               // +0x28
    private MatchmakingQueueRewardConditions[] _matchmakingQueueRewards;     // +0x30
    private SoftCurrencyGrantBundleSize[] _softCurrencyBundleSizes;          // +0x38
    private SeasonManagementConfigDefinition _seasonConfigDefinition;        // +0x40
    private DailyQuestsManagementConfigDefinition _dailyQuests;              // +0x48
    public ProgressionManagementConfig ToProto(ServiceDataConfig serviceConfig);
}

public class SeasonManagementConfigDefinition : ScriptableObject
{
    private IntKey<SeasonSource> _currentSeason;   // +0x18
    public IntKey<SeasonSource> CurrentSeason { get; }
    public SeasonManagementConfig ToProto(ServiceDataConfig serviceConfig);
}
```

---

## 8. Coffres et bundles liés à la saison

| Type | Fichier | Rôle |
|---|---|---|
| `GeneratorDefinition` | `GeneratorDefinition.cs` | table de tirage (coffre) |
| `GeneratorItemDescriptor` | `GeneratorItemDescriptor.cs` | `{ EntitlementKey, Weight }` |
| `BundleDefinition` / `BundleItemDescriptor` | `BundleDefinition.cs` | lot `{ EntitlementKey, Quantity }` |
| `RuntimeGeneratorItem` | `RuntimeGeneratorItem.cs` | `{ Entitlement, Weight, DropChance }` |
| `MockSeasonChestData` | `MockSeasonChestData.cs` | données de test de saison |

Les coffres de saison sont ouverts via `SteamInventory.RunSteamGenerator`
(voir [`../steam/05_generators_et_lootbox.md`](../steam/05_generators_et_lootbox.md)).

---

## 9. État runtime (par palier)

```csharp
public class ProgressionRewardItemRuntime : IObservableModel
{
    private uint _id;                       // +0x10
    private bool _justAcquired;             // +0x14
    private RewardState _state;             // +0x18
    private bool _requiresSubscription;     // +0x1C
    private Reward _reward;                 // +0x20
    private DateTime _lastActioned;         // +0x28
    private ProgressionCriteria _criteria;  // +0x30
    public Action RuntimeUpdated;           // +0x38
    private uint _requiredLevel;            // +0x40
    private ulong _requiredProgress;        // +0x48
    // ...
    public void FromProto(ProgressionItemConfig config, ProgressionItemState state, bool isFree);
    public void UpdateState(ProgressionItemState state);
}
```

`RewardState` (proto) : `None = 0`, `Pending = 1`, `Granted = 2`.
`RequiresSubscription = !isFree`.

---

## 10. Voir aussi

- [04_progression_et_niveaux.md](04_progression_et_niveaux.md) — calcul des niveaux.
- [05_recompenses_et_claim.md](05_recompenses_et_claim.md) — états et claim.
- [fonctions/01_fromproto.md](fonctions/01_fromproto.md) — construction des paliers.
