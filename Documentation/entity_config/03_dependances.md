# 03 — Dépendances

**Rôle** : qui dépend de quoi dans la couche de données.

---

## 1. Sens des dépendances

```text
UnityEngine (ScriptableObject, SerializeReference, AnimationCurve)
      ▲
Google.Protobuf (GamePb.*)
      ▲
RGame.Collections (SparseSet, RandomCollection, RefLinqEnumerable)
      ▲
Uncapped (EntityConfig, valeurs, prédicats, tables, définitions, convertisseurs)
      ▲
Services : StaticGameData/StaticTables, ClientGlobalConfigDefinition,
      Cosmetics, DynamicGameConfig, FrontServerIntegration, ServiceDataConfig
```

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| `EntityConfig` (runtime) | `GameAttribute`, `ResourceCost`, `Prerequisite`, `Charges`, `AttackConfig`, `AbilityConfig`, `DeckSlotFlags` (Sim), `UnitPlacementRules`, `SparseSet` | simulation, tooltips, IA |
| `GamePb.EntityConfig` | protobuf (`RepeatedField`, `FieldCodec`), `EntityAttribute`, `UnitUpgrade`, `Hardpoint`, `OutOfCombatUpgrade`, `ResourceCost`, `Prerequisite`, `Charges`, `AttackConfig` | `EntityConfig.FromProto` |
| Valeurs | `EntityConfig`, `StaticGameData`, `EntityConfigConditionalValueMultiplier` → `IEntityConfigPredicate` | tooltips, éditeur |
| Prédicats | `EntityConfig`, `IntKey<EntityLabel>`, `GenericLabelFilter`, `StaticGameData` | valeurs/pool |
| `IntegerElement` / `IntKey` / `IntTable` | `IInt*`, `ScriptableObject` | toutes les tables indexées |
| `LabelFilter` | `GenericLabelFilter<EntityLabel>`, `SparseSet` | entités, objectifs, conditions |
| `GlobalConfig` (runtime) | `LabelFilter`, `DeckConfiguration`, `CadenceRules` | simulation |
| `GlobalConfigDefinition` | `DeckConfiguration`, `CadenceRules`, `GameFilters`, `GlobalOutOfCombat`, `SuddenDeathRules` | `GlobalConfigToProto` |
| Convertisseurs | `ClientGlobalConfigDefinition`, `Cosmetics`, `DynamicGameConfig`, `FrontServerIntegration`, `ServiceDataConfig` | `GameDataConverter` |
| Définitions | `LocalizedString`, `IntKey<>`, `Reward`, `UncappedDateTime`, `Deck`, `SteamPrice` | `*ToProto`, runtime méta |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| EntityConfig ↔ capacités | `Abilities` (`AbilityConfig[]`) via `StaticTables` | [`../abilities/`](../abilities/README.md) (LOT-04) |
| EntityConfig ↔ combat | `AttackConfig`, `GameAttribute` (`AttrDamage`, `AttrSplashDamageRadius`) | [`../abilities/`](../abilities/README.md) |
| EntityConfig ↔ collections | `SparseSet` (`LabelSet`), `IntKey` | [`../collections/`](../collections/README.md) |
| EntityConfig ↔ VFX/événements | `CreateUnitAbilityVisual` | [`../vfx/`](../vfx/README.md) |
| GlobalConfig ↔ signaux | `GameFilters`, cadences de ping/spray/emote | [`../signals/`](../signals/README.md) |
| définitions ↔ progression | `ProgressionDefinition`, `BattlePassDefinition`, `SeasonDefinition` | LOT-13/14 (runtime) |
| définitions ↔ quêtes | `DailyQuestsDefinition`, `WeeklyQuestsDefinition`, `QuestDefinition` | LOT-14 |
| définitions ↔ social/sondages | `SocialLinkConfigDefinition`, `Survey*` | LOT-14 |
| définitions ↔ régions | `MatchmakingRegionManagementConfigDefinition`, `RestrictedRegionManagementConfigDefinition` | LOT-14 |
| EntityConfig ↔ unités | `UnitType` (`IntKey<UnitType>`) | [`../deck_unite/`](../deck_unite/README.md) |

---

## 4. Ce que LOT-08 ne duplique pas

| Domaine | Où |
|---|---|
| `AbilityDefinition`, `AttackDefinition`, `UnitDefinition`, `ModifierDefinition`, `StatusEffectDefinition`, `GeneratorDefinition` | LOT-04 (`abilities/`) |
| `ProvingGroundsDefinition`, `ObjectiveFramework/*` | LOT-05 (`objectives/`) |
| `AI*Definition`, `AIManagementConfigDefinition` | LOT-10 |
| audio (containers) | LOT-07 (`audio/`) |
| animation/événements | LOT-06 (`animation/`) |
| runtime des quêtes/social/régions | LOT-14 |
| `SparseSet`, `IntKey` (mécanique d'index) | LOT-02 (`collections/`) |

---

## 5. Dépendances de génération

- `GamePb.*` est **généré** : ne pas éditer, ne pas s'en servir comme source de
  vérité runtime (le runtime est `Uncapped.*`).
- `IntegerElement`2` et `IntTable`2` sont **abstraits** ; les tables concrètes
  sont `EntityConfigPredicateTable`, ou les tables de LOT-04/LOT-11.
- Les `*Definition` sérialisent des `IntKey<>` : la table correspondante
  **doit** être chargée pour résoudre `IntKey.Name` (sinon `[Invalid Key ...]`).

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)