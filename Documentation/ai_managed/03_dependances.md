# 03 — Dépendances

**Rôle** : qui dépend de quoi dans l'IA managée.

---

## 1. Sens des dépendances

```text
UnityEngine (ScriptableObject, SerializeReference, LocalizedString)
      ▲
FlatBuffers (FlatBufferBuilder, Offset<T>, VectorOffset)
      ▲
Flatbuffers générés (HQFuzzyInput, UnitGroupInput, TacticalGroupInput,
      FuzzySetId, OperatorMode, AIUnitDataFloat/Tag, Fuzzy, CrispWeightValue)
      ▲
Uncapped.AI (règles, collections, organisers)
Uncapped (profils, configs, decks, runtime)
      ▲
Services : StaticGameData, Simulation, UnitManager, MapManager,
      ServiceManager, ClientGlobalConfigDefinition, GlobalConfigDefinition,
      IGameDependenciesProvider, IMenuDependenciesProvider
      ▲
Moteur natif : AIProgram (DLL fuzzy)
```

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| `HQRule`, `UnitRule`, `UnitAbilityRule`, `TacticalGroupRule` | `RuleEntry<T>`, `RulesList<T>`, `IRuleSet<,>`, `IRuleId` | `AIFuzzyTuning`, `AIManager.BuildFlatBuffer` |
| `*Rules` / `*RuleEntries` | `ScriptableObject`, `RuleEntry<T>` | `*RuleGroup`, `AIProfileObject` |
| `AIProfileObject` | `IRuleOrganizer[]` | `AIProfileOrganizer` |
| `AIProfileOrganizer` | `AIProfileObject` | `AIFuzzyTuning` |
| `AIFuzzyTuning` | `IRuleOrganizer[]`, `FuzzySetTuning`, `CrispValues`, `IntKey<UnitType>[]` | `AIProfile`, `AIManager` |
| `AIProfile` | `AIConfigDefinition`, `AIFuzzyTuning`, `IntKey<UnitType>` | `AIProfileTable`, `AIManager` |
| `AIConfigDefinition` | `AIRating`, `AICheatModifier*`, `AIDeck` | `AIProfile.ToProto` |
| `AIDeck` | `Deck`, `AICharacter`, `AIDeckPreset` | `AIConfigDefinition.ToProto` |
| `AIManagementConfigDefinition` | `AIProfilesByGameMode`, `AIPlayerNameManagementConfigDefinition`, `AICharacterTable`, `AICosmeticCollection`, `ABTestingBotConfigDefinition` | `ToProto` |
| `AIManager` | `AIPlayerProcess`, `AIFuzzyTuning`, `AIProgram`, `StaticGameData`, `Simulation`, `MapManager` | jeu |
| `AIPlayerProcess` | `AIManager`, `IGameInstance`, `AIProgram`, `SimFrame` | jeu |
| `AIProgram` | DLL native, `PluginOptions` | `AIManager` |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| profil ↔ règles | `AIProfile.AIFuzzyTuning` | [`09`](09_modele_de_donnees.md) |
| règles ↔ flatbuffer | `AIManager.BuildFlatBuffer` | [`11`](11_lien_natif.md) |
| managé ↔ natif | `AIProgram` (P/Invoke) | [`11`](11_lien_natif.md) |
| natif ↔ commandes | `GetAIInputAction` → `AIPlayerProcess` | [`12`](12_runtime_aiplayer.md) |
| IA ↔ unités | `UnitGroupInput`, `ActiveAbilityGroup`, `AbilityGroup` | LOT-04 (`abilities/`) |
| IA ↔ cosmétiques | `Cosmetics`, `AICosmeticCollection` | `cosmetiques/` |
| IA ↔ réseau | `PlayerGameHandle`, `GameModeConfig` | LOT-03/réseau |
| IA ↔ carte | `MapManager`, `MapSystem` | `systems/`, `RGame/fonctions/04_carte.md` |

---

## 4. Ce que LOT-10 ne duplique pas

| Domaine | Où |
|---|---|
| moteur flou natif (fuzzy sets, inférence, pathfinding) | [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md) |
| graphe d'assets détaillé (`AIProfileTable`, `AIFuzzyTuning`, `AIProfileObject`) | [`../IA_Navigation_Collisions/03_profils_et_assets_ia.md`](../IA_Navigation_Collisions/03_profils_et_assets_ia.md) |
| unités et aptitudes | LOT-04 (`abilities/`) |
| cosmétiques | `cosmetiques/` |
| conditions/labels | LOT-11 |
| protos secondaires | LOT-15 |

---

## 5. Dépendances de génération

- Les types `Uncapped.Flatbuffers.*` sont **générés** (flatc) : ne pas les éditer.
- `RuleEntry<T>`/`RulesList<T>` vivent dans `Uncapped` (pas `Uncapped.AI`) mais
  sont le **modèle de règle** commun.
- `AIDeck.DeckType` est un enum **imbriqué** dans `AIDeck`.
- `AIManager.BuildFuzzyRules<TInput,TOutput>` est **générique** : son corps est
  partagé (voir LOT-02), d'où l'usage de `_dis_fixed.py` pour les détails.

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)