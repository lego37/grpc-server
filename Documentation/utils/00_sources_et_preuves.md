# 00 — Sources et preuves

## 1. Binaires et assemblies

| Artefact | Chemin | Rôle |
|---|---|---|
| Code natif | `Battle Aces (Beta)_Data/il2cpp_data/...` → `GameAssembly.dll` | **seule** source de vérité du comportement |
| Métadonnées | `serveur/Il2CppInspector_output/il2cpp.json` (298 Mo) | RVA, `group` (namespace/classe), signatures |
| Index | `serveur/analysis/names_index.tsv` | RVA ↔ nom simple ↔ signature |
| Stubs managés | `DiffableCs/<Assembly>/<Namespace>/…` | signatures exactes, offsets de champs (`//Field offset`), enums, noms de types |
| Assets | `Battle Aces (Beta)_Data/StreamingAssets/aa/StandaloneWindows64/*.bundle` | `ScriptableObject` fuzzy (LOT-20 §4) |

**VA = 0x180000000 + RVA.** Toutes les adresses citées dans ce dossier sont des
**VA** (ex. `0x183B08170`), sauf mention contraire.

**Modules concernés** :

| Assembly | Types LOT-20 |
|---|---|
| `RGame.Util.dll` | `Uncapped.Extensions.{Array,Bounds,DeepCloneHelper,Enumerable,GameObject,GeometryUtility,HitTestData,JsonArrayHelper,List,Mathf,RefLinq,RefLinqOfTypeParam,Timeline}Extensions` |
| `RGame.dll` | `Uncapped.Extensions.{CommonPb,CosmeticAsset,Job}Extensions` ; `Uncapped.Utils.*` ; `Uncapped.FuzzyLogicAI.Debug.*` |
| `RGame.Instrumentation.dll` | `Uncapped.Instrumentation.ProfilerTimings` (+ types imbriqués) |
| `Assembly-CSharp-firstpass.dll` | `Folder.*`, `FolderInternal.Utils` |

## 2. Outils utilisés et commandes exactes

| Outil | Commande | Résultat |
|---|---|---|
| Désassembleur annoté | `python -u il2cpp_disasm.py <VA…> > _utils_disN.txt` | désassemblage + résolution `;= TypeInfo:/chaine/methode` |
| Index des méthodes | `_utils_index.txt` (334 lignes) | RVA, nom, signature |
| Adresses génériques | `python -u find_group.py "FuzzyLogicAI/Debug/FuzzyDebug"` | VAs des instanciations génériques |
| Appelants (E8) | `_utils_callers.py` | qui appelle qui (VA) |
| Résumé de preuve | `_utils_summarize.py _utils_disN.u8.txt <VA>` | annotations + appels résolus + contrôle par fonction |
| Dump d'assets | `_utils_dump_fuzzy.py` | typetree/attributs des `ScriptableObject` |
| Décodage brut | `_utils_decode_fuzzy.py` | listes sérialisées (compteurs + valeurs) |
| Recherche de chaînes | `Select-String names_index.tsv` | identification des appels (ex. `5119630` → `JsonUtility.ToJson`) |

Fichiers de preuve produits (non versionnés) :

```
serveur/analysis/_utils_index.txt
serveur/analysis/_utils_dis1.u8.txt  … _utils_dis16.u8.txt
serveur/analysis/_utils_fuzzy_assets.u8.txt
serveur/analysis/_utils_fuzzy_raw.u8.txt
serveur/analysis/_utils_fuzzy_decoded.u8.txt
serveur/analysis/_utils_summarize.py, _utils_decode_fuzzy.py,
                 _utils_dump_fuzzy.py, _utils_dump_fuzzy_raw.py,
                 _utils_dump_fuzzy_refs.py
```

## 3. Comptage des types

Liste figée produite par l'audit de namespace (`_lot20.txt`) :
**43 types** dans `Uncapped.Extensions` (19) + `Uncapped.Utils` (4) +
`Uncapped.Instrumentation` (6) + `Uncapped.FuzzyLogicAI.Debug` (14), plus
**5 types** `Folder`/`FolderInternal` = **48**.

Les types imbriqués de `ProfilerTimings` (6) sont comptés dans les 6 de
`Uncapped.Instrumentation` : `KnownStatGroups`, `PerformanceData`,
`PerformanceDataKey`, `PerformanceDataReport`, `PerformanceDataSetting`,
`ProfilerTimings`.

## 4. Preuve des `ScriptableObject` de débogage fuzzy

Les filtres sont persistés dans le bundle
`…/aa/StandaloneWindows64/22afcd27e427dc74c718d35a50f695e4.bundle`
(1 598 047 559 octets). Le *typetree* n'est pas résolu par UnityPy pour les
filtres (script absent du bundle), donc les octets ont été **décodés
manuellement** (`_utils_decode_fuzzy.py`) :

| Asset | Champ | Compteur | Contenu |
|---|---|---|---|
| `RuleNameCollectionHQInput` | `_ruleName` | **25** | `TotalUsedSupply`, `FundPrimary`, `FundSecondary`, `ArmySizeDelta`, `HQThreat`, `AllBaseThreat`, `ExpansionBehindAlly`, `ExpansionBehindEnemy`, `ExpansionBuilt`, `GetAheadCount`, `TechCount`, `TechBehindAlly`, `TechBehindEnemy`, `FoundryTechCount`, `MaxEnemyTechCount`, `FinishedTechCount`, `SecondaryWealthAgainstEnemy`, `TimeSinceAnyUpgradeComplete`, `Tier2UpgradeRemaningTime`, `ArmySupplyBehindSpyedEnemyArmy`, `AirThreatDefenseless`, `AntiAirPowerBehindSpyedTotalAirPowerPercent`, `AdvantageBehindEnemy`, `PrimaryWealthAgainstEnemy`, `FundInbalancePrimeBehindSecondary` |
| `RuleNameCollectionHQOutput` | `_ruleName` | **21** | `BuildAnyUnit`, `BuildAirUnit`, `BuildPrimeORSecondaryCostUnitGate`, `BuildUnitIncrementalAny`, `BuildUnitPrimeFundMatchSecondaryFund`, `BuildAnyUnitMatchingSpyedPercent`, `BuildPrimeFundUnit`, `BuildAntiAirUnitMatchSpyedPowerIncrement`, `RushTactic`, `HarassEnemyBase`, `IgnoreUnsafeGroundThreatForBaseTradePercent`, `AttackInDescendingExpansionOrder`, `AttackOnlyHQ`, `NoBaseAttackAllowed`, `BuildAnyUpgrade`, `BuildExpansion`, `GetAheadByTechOrExpansion`, `GetAheadByTechOrExpansionPerPlayer`, `MaxRallyAHeadDistancePercent`, `MaxExpansionCount`, `MaxUpgradeTechCount` |
| `RuleNameCollectionTacticalGroupInput` | `_ruleName` | **30** | `EntityId`, `PurposeType`, `SupplySize`, `TargetEntityId`, `EngagePowerBehindEnemyPower`, `RetreatPowerBehindEnemyPower`, `TargetRankScore`, `DefendPriorityScore`, `FriendlyPowerSize`, `DefendEnemyPowerSize`, `ArmySupplyUsed`, `AdvantageBehindEnemy`, `Target_AntiAirPower`, `AllInActive`, `LeaderEntity`, `ConcentrationPercent`, `TargetY`, `TargetX`, `AirThreatDefenseless`, `ThreateningScore`, `NearestThreatToAnyUnitDistance`, `Concentration`, `AssistTargetEntityId`, `RecallUnitPercent`, `RecallEngagePowerBehindEnemyPower`, `KeepOffToggle`, `BestArrvialRatio`, `SelfAntiAirPercent`, `TargetAirUnitPercent`, `AttackingBaseHealthPercent` |
| `RuleNameCollectionTacticalGroupOutput` | `_ruleName` | **7** | `EngageTargetThreshold`, `ActivateRetreatRecall`, `FocusKillBase`, `BaseTradeAttack`, `ShouldGather`, `ActivateAttackRecall`, `AllowAssist` |
| `HQRuleFilter` | `_rules` (PPtr) | **81** | références `RuleSetDebug` ; `_outputFilters` = 0 ; `_setIdFilters` = 0 |
| `TacticalGroupRuleFilter` | `_rules` (PPtr) | **89** | références `RuleSetDebug` |
| `TacticalGroupRuleFilterAirDefenselessOnly` | `_rules` (PPtr) | **6** | références `RuleSetDebug` |
| `AIArmyDebug_Army_0..3` | `OnlyShowNonZero` + 6 filtres | 0/1 | références nulles pour `Army_0/2/3` ; `Army_1` référence les 6 filtres ci-dessus |

Le *layout* décodé est celui de `MonoBehaviour` : `m_GameObject` (PPtr 12 o),
`m_Enabled` (int32 4 o), `m_Script` (PPtr 12 o), `m_Name` (string aligné 4),
puis les listes de la classe. Chaque `List<T>` = `int32 count` + éléments
(`string` = `int32 len` + caractères aligné 4 ; `PPtr` = `int32 fileID` +
`int64 pathID` = 12 o).

## 5. Niveaux de preuve

- **prouvé** : désassemblage direct du corps, ou décodage binaire de l'asset.
- **observé** : structure obtenue par `il2cpp.json`/`names_index.tsv` (ex.
  signatures, offsets) sans lecture du corps.
Aucune affirmation de comportement n'est laissée au niveau « hypothèse » dans ce
dossier ; les points non tranchables par ces moyens sont listés dans
[`07_pieges_et_limites.md`](07_pieges_et_limites.md) §5.
