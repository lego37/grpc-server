# 02 — Le moteur flou (`aiprogram.dll` + assets `AIFuzzyTuning`)

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur la **sémantique** de champs d'une bibliothèque native **sans symboles** (`Simulation.dll`) ; l'épuisement des approches (désassemblage natif, tailles de structures, runtime Frida, `MapFrame` flatbuffer) est consigné dans ../LEDGER/04_points_ouverts.md §3.12. Aucun **contrat d'API** affirmé n'est concerné.


**Rôle** : expliquer comment une observation (`SimFrame`) devient une décision
chiffrée : ensembles flous, règles, opérateurs, sorties crisp, arbitrage.

**Preuves** :

- schémas flatbuffers `Fuzzy`, `FuzzyRules`, `FuzzyRule`, `FuzzySetId`,
  `CrispOutput`, `CrispWeight`, `Arithmetic`, `OperatorMode` (`DiffableCs/RGame.Generated/Uncapped/Flatbuffers/`) ;
- structures d'auteur `FuzzySet`, `RuleEntry<T>`, `CrispOutput<T>`,
  `HQRule`, `UnitRule`, `UnitAbilityRule`, `TacticalGroupRule`, `AIFuzzyTuning`,
  `FuzzySetTuning`, `CrispValues`, `CrispWeightValue` (`DiffableCs/RGame/Uncapped/`) ;
- assets retail : **242 règles** (`HQRule` 105, `TacticalGroupRule` 89,
  `UnitRule` 45, `UnitAbilityRule` 3), `FuzzySetTuning_Normal.asset` (+ 3
  variantes), `DefaultCrispValues.asset` ;
- `AIManager.BuildFlatBuffer` / `BuildFuzzyRules` (managé) et système natif
  `FuzzyLogicAI::SystemFuzzyInput` (`0x18007EED0`) puis
  `SystemDefuzzify` (`0x18007C0E0`).

**Niveau** : structure **prouvée** (assets + schémas + code managé), y compris
la liste des champs de `FuzzySet` et les valeurs des enums `OperatorMode` et
`Arithmetic`. La **forme de l'appartenance** est **prouvée** (trapèze,
`CalculatePertinence` décompilé, §2.2) ; l'ordre de pliage des opérateurs et
l'arbitrage final restent **limites** (corps IL stubs, natif strippé). Chaque
limite(s) est signalée.

---

## 1. Vue d'ensemble du pipeline

```
SimFrame ──► SystemCalculateIntel        (0x1800D21A0)
                écrit les composants miroirs FuzzyLogicAI::*
             ▼
          SystemFuzzyInput               (0x18007EED0)
                pour chaque input scalaire, calcule μ(set) ∈ [0,1]
             ▼
          SystemDefuzzify                (0x18007C0E0)
                pour chaque règle : active la règle, applique ses CrispOutputs
             ▼
          SystemIssueCommand             (0x18009DC80)
                traduit les sorties crisp en SimCommand
```

Trois espaces d'entrée et quatre espaces de sortie, tous indépendants :

| Famille | Entrée | Sortie | Nombre d'assets |
|---|---|---|---:|
| HQ | `HQFuzzyInput` (76) | `HQDecisionOutputs` (63) | 105 `HQRule` |
| Unité | `UnitGroupInput` (33) | `UnitMutuallyExclusiveOutput` (11) | 45 `UnitRule` |
| Aptitude d'unité | `UnitGroupInput` (33) | `UnitGroupAbilityOutput` (5) | 3 `UnitAbilityRule` |
| Groupe tactique | `TacticalGroupInput` (44) | `TacticalGroupOutput` (14) | 89 `TacticalGroupRule` |

Il n'y a **pas** de variable de sortie partagée entre familles : un
`HQRule` ne peut pas écrire dans une sortie tactique.

---

## 2. Ensembles flous

### 2.1 Structure

```csharp
public struct FuzzySet {
    public FuzzySetId SetId;   // 176 valeurs, 0 = Custom
    public float A, B, C, D;   // bornes du trapèze
    public AnimationCurve Visual; // courbe d'aperçu éditeur, non sérialisée en build
}
```

Un `FuzzySet` **ne porte pas** la variable à laquelle il s'applique : c'est la
règle qui associe `Input` + `SetId`. Un même set (`FundPrimary_Low` par
exemple) est réutilisé par plusieurs règles.

Le schéma flatbuffer `FuzzySet`
(`DiffableCs/RGame.Generated/Uncapped/Flatbuffers/FuzzySet.cs`) confirme
exactement cinq champs sérialisés :

```csharp
public struct FuzzySet {          // table flatbuffer
    public FuzzySetId FuzzySetId; // +0
    public float A, B, C, D;      // +1..+4
}
```

`Visual` (`AnimationCurve`) est un champ d'éditeur : il n'est pas sérialisé
dans le flatbuffer et n'a aucun effet en build.

### 2.2 Appartenance (prouvé — `FuzzySet::CalculatePertinence`)

`Uncapped.FuzzySet::CalculatePertinence(float)` est **managé** (`RGame.dll`) et
compilé en IL2CPP dans `GameAssembly.dll` à **`0x183B16900`** (groupe
`RGame.dll/Uncapped/FuzzySet` dans `il2cpp.json`). Layout du struct :

```c
struct FuzzySet {          // DiffableCs/RGame/Uncapped/FuzzySet.cs
    FuzzySetId SetId;      // +0x00 (u32)
    float A;               // +0x04
    float B;               // +0x08
    float C;               // +0x0C
    float D;               // +0x10
    AnimationCurve Visual; // +0x18 (éditeur, hors build)
};
```

La décompilation du corps donne **exactement** le trapèze :

```
μ(x) = 0                          si x < A ou x > D
     = (x-A)/(B-A)                si A ≤ x < B     (calculé 1 + (x-B)/(B-A))
     = 1                          si B ≤ x ≤ C     (plateau)
     = (D-x)/(D-C)                si C < x ≤ D     (calculé 1 + (x-C)/(C-D))
```

Vérification sur `FuzzySetTuning_Normal.asset` :

| `SetId` | Nom | A | B | C | D | Lecture |
|---:|---|---:|---:|---:|---:|---|
| 9 | `FundPrimary_Low` | 0 | 250 | 400 | 500 | pleine appartenance entre 250 et 400 de minerai |
| 8 | `FundPrimary_Medium` | 250 | 400 | 1000 | 1500 | recouvrement volontaire avec `_Low` et `_Lots` |
| 7 | `FundPrimary_Lots` | 500 | 1000 | 2000 | 2500 | |
| 6 | `FundPrimary_Overflow` | 1000 | 2000 | 2500 | 2500 | épaule droite (`C == D`) : sature au-delà de 2000 |
| 3 | `EnemyDistance_Far` | 20 | 30 | 35 | 50 | distances en mètres |
| 5 | `EnemyDistance_Close` | 0.2 | 0.2 | 5 | 10 | épaule gauche (`A == B`) |
| 132 | `One` | 1 | 1 | 1 | 1 | singleton : test booléen déguisé |
| 82 | `Zero` | 0 | 0 | 0 | 0 | singleton zéro |
| 91 | `Ratio100Percent` | 100 | 100 | 100 | 100 | singleton 100 |

Deux conséquences pratiques :

1. **Les ensembles se recouvrent.** Ce n'est pas un `switch` : à 300 de
   minerai, `FundPrimary_Low` vaut 1 et `FundPrimary_Medium` vaut 0,33.
2. **Les singletons servent de tests booléens.** `SetId: 82` (`Zero`) sur
   `HQFuzzyInput.FinishedTechCount` signifie « tech count == 0 ».

**Pourquoi la formule avait été manquée** : les scans précédents ne couvraient
que `fuzzylogicai.dll`, `aiprogram.dll` et `Simulation.dll`. La méthode est
**managée** (`RGame.dll`, `Uncapped.FuzzySet`) et compilée dans
**`GameAssembly.dll`** (section `il2cpp`) ; elle a été retrouvée via la table
`addressMap` de `il2cpp.json` (entrée `CalculatePertinence`).

Détails de la décompilation (`0x183B16900`) :

- `A` lu en `+4`, `B` en `+8`, `C` en `+0xC`, `D` en `+0x10` ;
- rampe montante calculée `1 + (x-B)/(B-A)` (constante `1.0` en `0x1864E44C8`) ;
- rampe descendante calculée `1 + (x-C)/(C-D)` ;
- les épaules `A==B` / `C==D` et les singletons `A==B==C==D` passent par des
  branches dégénérées (limite : comportement non authoré si l'on author des sets
  non trapézoïdaux).

### 2.3 Où sont les valeurs

`FuzzySetTuning` est un `ScriptableObject` avec une `List<FuzzySet>`.
`AIFuzzyTuning` en référence **deux** :

| Champ | Offset | Rôle |
|---|---:|---|
| `FuzzySetTuning` | `0x20` | base |
| `FuzzySetTuningOverride` | `0x28` | surcharge par profil |
| `CrispValueTuning` | `0x30` | base des poids nommés |
| `CrispValueTuningOverride` | `0x38` | surcharge par profil |

Retail : `FuzzySetTuning_Normal`, `_RecallSpecialist`, `_RushSpecialist`,
`_TimingAttackSpecialist`. Les quatre partagent la même grille d'IDs et ne
changent que les bornes — c'est ainsi qu'on spécialise une IA sans réécrire
une seule règle.

> **Piège** : `SetId: 0` (`Custom`) existe et est utilisé dans
> `FuzzySetTuning_Normal` (A=12,B=20,C=25,D=25). Une règle qui référence
> `Custom` utilise les bornes littérales `A/B/C/D` de son `RuleEntry`, pas
> celles du tuning. Les champs `A/B/C/D` de `RuleEntry` sont à 0 dans tous
> les assets retail observés → en pratique `Custom` n'est pas utilisé par les
> règles livrées.

---

## 3. Les espaces d'entrée

Chaque entrée est un **scalaire** produit par `SystemFuzzyInput` à partir des
composants miroirs. Les noms sont auto-documentés ; les tables complètes sont
en [10_annexe_enums.md](10_annexe_enums.md).

### 3.1 `HQFuzzyInput` — 76 entrées

Décisions macro : économie, expansion, tech, posture globale.

| Groupe | Exemples |
|---|---|
| Économie | `FundPrimary`, `FundSecondary`, `ReservedPrime`, `ReservedSecondary`, `FundInbalancePrimeBehindSecondary` |
| Armée | `ArmySizeDelta`, `ArmySizeDeltaPercent`, `TotalUsedSupply`, `TotalAntiAirPower`, `TotalAirArmySupply` |
| Menace | `HQThreat`, `AllBaseThreat`, `HighestThreatBase`, `HighestThreatBaseHealthPercent`, `ThreatDistanceToPossibleRallyPoints` |
| Renseignement | `DetectedEnemyTotalSupply`, `SpyedEnemyTotalSupply`, `DetectedEnemyTotalFundCost`, `MaxEnemyTechCount` |
| Temps | `GameTimeSinceStart`, `TimeSinceAnyCombat`, `TimeSinceEnemyExpand`, `TimeSinceSendAttackIssued` |
| Avance/retard | `ExpansionBehindEnemy`, `TechBehindEnemy`, `AdvantageBehindEnemy`, `GetAheadCount` |
| Groupes | `TacticalGroupAttacking`, `TacticalGroupDefending` |

**Couverture réelle** : sur les 76 valeurs de l'enum, les 105 `HQRule` n'en
utilisent que **37**. Les entrées `Unused_`, `Deprecated_` ou `Unussed_` de
l'espace HQ ne sont **jamais** référencées (vérifié entrée par entrée) : ce
sont des emplacements réservés ou abandonnés, pas des variables actives.

### 3.2 `UnitGroupInput` — 33 entrées

Décisions d'un groupe d'unités : engage, retraite, recall, défense.

`TotalPower`, `EffectiveGroundPower`, `EffectiveAntiAirPower`,
`MainEnemyDistance`, `AvgPosX`, `AvgPosY`, `GroupId`,
`MainKeepAwayDistance`, `NearestNonMainEnemyDistance`, `MyBaseHealth`,
`MaxPossibleReinforcementPercent`, `TotalUsedSupply`,
`MainEngagePowerBehindEnemyPower`, `MainRetreatPowerBehindEnemyPower`,
`NearestNonMainEngagePowerBehindEnemyPower`,
`NearestNonMainRetreatPowerBehindEnemyPower`.
17 entrées sur 33 sont `Unused_`.

**Attention** : contrairement à l'espace HQ, certaines entrées `Unused_` sont
bel et bien utilisées par des `UnitRule` retail : `7`
(`Unused_NextFallBackThesdhold`), `18`
(`Unused_ClosestEnemyBaseHealthPercent`), `20` (`Unused_RetreatTargetDist`),
`21` (`Unused_BopPercentageOfPower`), `22` (`Unused_FundLostRatio`),
`23` (`Unused_HighestThreatBaseHealthPercent`) et `24`
(`Unused_TimeCampingInEmptyEnemyExpansion`). Le préfixe `Unused_`
signale « prévu pour être supprimé », pas « jamais lu ». **Ne pas s'y fier
pour conclure qu'une entrée est morte** : vérifier les assets.

### 3.3 `TacticalGroupInput` — 44 entrées

Décisions d'un groupe tactique (harass aérien, défense de base, attaque de
base, timing attack) : `MoveToRemainingDist`, `DistanceToEnemyHQ`,
`PurposeType`, `TimeSinceLastCombat`, `DistanceToNearestEnemyBase`,
`TimeSinceGroupFilled`, `SupplySize`, `SelfAntiAirPercent`,
`AttackingBaseHealthPercent`, `TargetEntityId`, `TargetAirUnitPercent`,
`TargetRankScore`, `ThreateningScore`, `AllInActive`,
`DamageTakenSinceRetreat`, `TimeSinceRecallAttack`, `LeaderEntity`,
`TargetX`, `TargetY`, `Concentration`, `BestArrvialRatio`,
`KeepOffToggle`, `TargetBaseCount`.

`PurposeType` est un entier qui distingue harass / défense / attaque ;
`LeaderEntity` et `TargetEntityId` sont des identifiants d'entité, pas des
mesures — ils servent au ciblage, pas au calcul d'appartenance.

**Couverture réelle** : 28 entrées sur 44 utilisées par les 89
`TacticalGroupRule`. Cet espace ne contient aucune entrée préfixée `Unused_`.

---

## 4. Les quatre familles de règles

### 4.1 Structure commune

```
ScriptableObject
├─ Comment           string
├─ RuleInputs[]      RuleEntry<TInput>
│    ├─ Input        TInput (enum)
│    ├─ SetId        FuzzySetId
│    ├─ A,B,C,D      float (override si SetId == Custom)
│    └─ Operator     OperatorMode
├─ SharedRuleInputs  (HQ et Tactical seulement)
├─ Enable           bool
└─ CrispOutputs[]   CrispOutput<TOutput>
     ├─ Weight       CrispWeight (enum, 0 = Custom)
     ├─ CustomWeight float
     ├─ ApplyTo      TOutput (enum)
     └─ Arithmetic   Arithmetic
```

`SharedRuleInputs` permet de réutiliser un lot d'entrées entre règles :
`HQRules`/`TacticalGroupRules` sont des `ScriptableObject` contenant un
`Rule[]`. Les assets retail les plus utilisés sont `EnableRushRules.asset`
(guid `722894fa…`), `EnableTimingAttackRules`, etc. C'est un simple
**include** : les entrées partagées sont concaténées aux entrées locales.

`UnitRule` et `UnitAbilityRule` n'ont **pas** de `SharedRuleInputs`
(vérifié sur les classes et sur les 48 assets).

### 4.2 `OperatorMode` — 5 valeurs

```csharp
public enum OperatorMode { Default = 0, And = 1, Or = 2, Or_Post = 3, And_Post = 4 }
```

Les cinq valeurs sont **prouvées** par le schéma flatbuffer
(`Flatbuffers/OperatorMode.cs`) ; seule la sémantique de pliage ci-dessous est
limite.

Distribution réelle sur les 242 assets (486 entrées de règle) :

| Valeur | Occurrences | HQ | Tactique | Unité | Aptitude |
|---|---:|---:|---:|---:|---:|
| `Default` (0) | 202 | 54 | 79 | 66 | 3 |
| `And` (1) | 144 | 36 | 93 | 14 | 1 |
| `Or` (2) | 97 | 58 | 13 | 26 | 0 |
| `Or_Post` (3) | 3 | 0 | 0 | 3 | 0 |
| `And_Post` (4) | 40 | 30 | 1 | 9 | 1 |

**Sémantique limite** : les entrées sont pliées de gauche à droite, et
l'opérateur porté par l'entrée `i` combine l'accumulé avec la pertinence de
cette entrée :

```
acc = μ(entrée 0)
pour i de 1 à n-1 :
    acc = acc OP(i) μ(entrée i)
```

`Default` sur une entrée intermédiaire se comporte comme une **assignation**
(le terme remplace l'accumulé), ce qui permet d'écrire des règles
« A OU B, ET C » en laissant `Default` sur le dernier terme.

Preuve indirecte : `HQRule - Attack with tier 2` porte les opérateurs
`[Or, And, Default]` sur trois entrées et se lit naturellement
« (primary low OU secondary low) ET tier2 récent ».

Les variantes `_Post` ne sont pas expliquées par les données ; elles
apparaissent sur des règles à une seule entrée (`And_Post` seul) où elles sont
équivalentes à `Default`. **Ne pas les utiliser dans une nouvelle règle sans
test** : préférer `And`/`Or`/`Default`.

> **Piège** : l'opérateur de la **première** entrée est ignoré par le pliage
> ci-dessus, mais il est renseigné dans les assets (`Or` très souvent). Si un
> jour le moteur plie à droite, la lecture change. Toujours écrire une règle
> de façon à ce que la lecture gauche-droite soit celle voulue.

### 4.3 Activation d'une règle

Une règle dont `Enable == false` est ignorée. Pour les autres :

```
activation = fold(μ(entrée_i))
si activation == 0 : aucun CrispOutput n'est appliqué
```

Aucun seuil global n'est appliqué : c'est l'`Arithmetic` de la sortie qui
décide de l'effet d'une activation faible (une `Addition` de 0,02 a un effet
marginal, un `Max` peut verrouiller une sortie).

---

## 5. Les sorties crisp

### 5.1 `CrispOutput<T>`

```csharp
public abstract class CrispOutput<T> {
    public float CustomWeight;     // littéral, utilisé si Weight == Custom
    public CrispWeight Weight;     // poids nommé (45 valeurs)
    public T ApplyTo;              // variable de sortie
    public Arithmetic Arithmetic;  // opération de pliage
}
```

### 5.2 `Weight` vs `CustomWeight` — précédence **prouvée par les données**

Le couple `(Weight, CustomWeight)` observé dans les 249 assets :

| `Weight` | `CustomWeight` | Occurrences | Sens |
|---|---:|---:|---|
| `Custom` (0) | littéral ≠ 0 | 108 | utiliser le littéral |
| nommé (≠0) | 0 | ~120 | utiliser la valeur nommée |
| nommé (≠0) | littéral ≠ 0 | 8 | cas mixte, non expliqué (résidu d'éditeur) |

`Weight` ne prend **que** les valeurs `{0..13, 17, 18, 43}` : c'est bien
l'enum `CrispWeight`, jamais un littéral. `CustomWeight` prend des valeurs
arbitraires (`-1000`, `0.125`, `180000`…) : c'est le littéral.

Règle de lecture retenue :

```
poids = (Weight == CrispWeight.Custom) ? CustomWeight : CrispValues[Weight]
```

### 5.3 `CrispWeight` — 45 poids nommés

Les poids nommés sont résolus par `CrispValues` (`List<CrispWeightValue>`),
chargé depuis `DefaultCrispValues.asset` puis éventuellement surchargé par
`AIFuzzyTuning.CrispValueTuning(Override)`.

Extrait de `DefaultCrispValues.asset` :

| Id | Nom | Valeur | Usage typique |
|---:|---|---:|---|
| 1 | `ArmySize_Max` | 200 | plafond d'armée |
| 2 | `ArmySize_Large` | 100 | |
| 3 | `ArmySize_Medium` | 20 | |
| 4 | `ArmySize_Small` | 10 | |
| 5 | `ArmySize_insignificant` | 5 | |
| 8 | `Commitment_Small` | 1 | petit engagement |
| 9 | `Commitment_Medium` | 3 | |
| 10 | `Commitment_Large` | 5 | |
| 11 | `Discourage_Small` | -1 | pénalité |
| 12 | `Discourage_Medium` | -3 | |
| 13 | `Discourage_Large` | -5 | |
| 17 | `Upgrade_FoundryTech_Count` | 2 | |
| 18 | `Upgrade_StarForgeTech_Count` | 2 | |
| 24 | `AntiAirDirectCombatPowerMultiplier` | 1.75 | |
| 25 | `RecallToAttackPowerLossThreshold` | 0.8 | |
| 26 | `ChanceNeverRageQuit` | 0 | |
| 30 | `EngageCommitTime_Min` | 30 | |
| 31 | `EngageCommitTime_Max` | 100 | |

Les ids `6`, `7`, `20`, `32`, `34`, `35`, `41`, `44` sont marqués `Unused_`
dans l'enum mais restent définis dans l'asset — ne pas les réutiliser.

### 5.4 `Arithmetic` — 6 opérations

```csharp
public enum Arithmetic { Addition=0, Subtraction=1, Multiplication=2, Division=3, Min=4, Max=5 }
```

Les six valeurs sont **prouvées** par le schéma flatbuffer
(`Flatbuffers/Arithmetic.cs`).

Distribution retail : `Addition` 284, `Subtraction` 14, `Multiplication` 8,
`Min` 0, `Max` 8, `Division` 0.

Interprétation (limite) : l'activation est multipliée par le poids, puis
plié dans la variable de sortie :

```
sortie[ApplyTo] = sortie[ApplyTo]  OP  (poids * activation)
```

- `Addition` : accumulation de score (le cas normal) ;
- `Subtraction` : pénalité (souvent avec un poids `Discourage_*`) ;
- `Multiplication` : modulation d'un score existant ;
- `Max` : verrouillage d'un seuil — une fois atteint, il ne redescend pas ;
- `Min` / `Division` : jamais utilisés en retail, disponibles.

**Conséquence** : une même variable de sortie peut être écrite par plusieurs
règles ; leurs contributions s'additionnent (ou se maximisent). L'ordre
d'évaluation des règles n'a donc pas d'importance pour `Addition`, mais en a
pour `Multiplication`/`Division`.

### 5.5 Sorties mutuellement exclusives

`UnitMutuallyExclusiveOutput` est le seul espace dont le nom dit explicitement
qu'une seule valeur doit survivre. Après accumulation, `SystemDefuzzify` (ou
`SystemIssueCommand`) sélectionne **la sortie de score maximal** ; les autres
sont ignorées pour ce tick. C'est le mécanisme « l'unité fait une seule chose
par tick » : `RecallRetreat` OU `DefendClosestBase` OU `AttackClosestEnemyBase`,
jamais deux.

Les autres espaces (`HQDecisionOutputs`, `TacticalGroupOutput`,
`UnitGroupAbilityOutput`) sont des **paramètres** : plusieurs peuvent être
actifs simultanément (`SendAttack` + `AttackOnlyHQ` + `MaxExpansionCount`).

---

## 6. Exemples retail décodés

### 6.1 `HQRule - Attack with tier 2`

```yaml
Comment: attack when resources all used up, meaning finished building
RuleInputs:
- {Input: 0,  SetId: 9,  Operator: 2}   # FundPrimary      ∈ Low
- {Input: 1,  SetId: 13, Operator: 1}   # FundSecondary    ∈ Low
- {Input: 40, SetId: 88, Operator: 0}   # TimeSinceTier2Complete ∈ Recent
CrispOutputs:
- {CustomWeight: 1,    Weight: 0, ApplyTo: 23, Arithmetic: 5}  # Max   → SendAttackTier2Bias_Percent
- {CustomWeight: 2,    Weight: 0, ApplyTo: 18, Arithmetic: 0}  # Add   → SendAttack
- {CustomWeight: 1000, Weight: 0, ApplyTo: 8,  Arithmetic: 0}  # Add   → SendAttackSupplyAmount
```

Lecture : « si les deux réserves sont basses ET que le tier 2 vient d'être
terminé, alors pousse une attaque massive (biais tier 2 = max 1, attaque = +2,
approvisionnement d'attaque = +1000) ». Le `+1000` sur
`SendAttackSupplyAmount` est un **verrou** : aucun autre score ne peut le
dépasser, donc l'attaque est prioritaire ce tick.

`Max` sur `SendAttackTier2Bias_Percent` avec un poids de 1 est un verrou
binaire : la valeur ne peut que monter.

### 6.2 `HQRule - attack hq only`

```yaml
RuleInputs:
- {Input: 67, SetId: 161, Operator: 2}   # FinishedTechCount ∈ TechCount_Few
- {Input: 67, SetId: 162, Operator: 2}   #                  ∈ TechCount_Med
- {Input: 67, SetId: 163, Operator: 4}   #                  ∈ TechCount_Full
CrispOutputs:
- {CustomWeight: 0, Weight: 10, ApplyTo: 53, Arithmetic: 0}  # + Commitment_Large → AttackOnlyHQ
```

Les trois sets `TechCount_*` couvrent tout l'univers : la condition est
toujours vraie, la règle est un **flag statique** activé par le profil. C'est
la façon retail d'écrire « ce profil n'attaque que le QG » sans toucher au
code. Le `And_Post` sur la dernière entrée n'a pas d'effet observable ici.

### 6.3 `HQRule - dont attack until rush ready`

```yaml
RuleInputs:
- {Input: 67, SetId: 82, Operator: 4}    # FinishedTechCount == Zero
CrispOutputs:
- {CustomWeight: 0, Weight: 10, ApplyTo: 52, Arithmetic: 0}  # + Commitment_Large → NoBaseAttackAllowed
```

`SetId: 82` = `Zero`, un singleton : test booléen « aucune tech terminée ».
Tant que c'est vrai, `NoBaseAttackAllowed` reçoit +5, ce qui bloque les
attaques de base. La règle est incluse via `SharedRuleInputs` dans les profils
« rush ».

---

## 7. Comment `SystemFuzzyInput` calcule les entrées

Prouvé : `SystemFuzzyInput::Step` = `0x18007EED0`, système de `0x40` octets.
Il lit les composants miroirs écrits par `SystemCalculateIntel` et remplit un
tableau de flottants indexé par l'enum d'entrée. Les formules exactes par
entrée ne sont pas récupérables sans symboles.

Ce qui est **certain** par les noms et les assets :

- les distances sont en mètres et les temps en secondes ou millisecondes
  selon le préfixe (`MS` absent des noms → secondes) ;
- les `*Percent` sont des ratios 0–100 (les sets `Ratio100Percent` /
  `Ratio0Percent` le confirment) ;
- les `*Delta` et `*BehindEnemy` peuvent être négatifs (les sets
  `ArmySizeDelta_Behind_*` et `_AHead_*` couvrent les deux signes) ;
- `GroupId`, `LeaderEntity`, `TargetEntityId`, `EntityId`, `PurposeType`,
  `TargetBaseCount` sont des entiers, pas des mesures floues : ils sont
  comparés par des singletons ou utilisés directement par les systèmes.

---

## 8. Écrire une règle — recette

1. **Choisir la famille** : macro → `HQRule` ; groupe d'unités → `UnitRule` ;
   aptitude → `UnitAbilityRule` ; groupe tactique → `TacticalGroupRule`.
2. **Choisir la sortie** : lire l'enum de sortie de la famille et vérifier
   qu'aucune règle existante ne couvre déjà le besoin (grep sur `ApplyTo:`).
3. **Choisir les entrées** : uniquement des entrées non `Unused_`, non
   `Deprecated_`.
4. **Choisir les sets** : vérifier leurs bornes dans
   `FuzzySetTuning_Normal.asset`. Ne pas utiliser `Custom` sans renseigner
   `A/B/C/D` dans l'entrée.
5. **Écrire les opérateurs** en pensant gauche→droite :
   `[Or, And, Default]` = `(A OU B) ET C`.
6. **Choisir le poids** : nommé (`Commitment_*`, `Discourage_*`,
   `ArmySize_*`) si une valeur du tuning convient ; sinon
   `Weight: 0` + `CustomWeight: <littéral>`.
7. **Choisir l'arithmétique** : `Addition` par défaut, `Max` pour un verrou,
   `Subtraction` pour une pénalité.
8. **Rendre la règle atteignable** : l'ajouter à un `AIFuzzyTuning` via un
   `IRuleOrganizer` (`HQRuleSingle`, `HQRuleInlineGroup`, `HQRuleGroup`,
   `UnitRuleSingle`, `UnitRuleGroup`, `TacticalRuleGroup`,
   `UnitAbilityRuleGroup`, `AIProfileOrganizer`).
9. **Tester** : `AIFuzzyTuning.UpdateToDll()` reconstruit le flatbuffer et
   l'envoie par `AIUpdateRule`. Un profil absent de `AIProfileTable` ne
   s'exécutera jamais.

> **Piège** : `Enable: 0` désactive la règle **sans** la retirer du
> flatbuffer. C'est le moyen retail de garder une variante sous la main.

---

## 9. Limites (assumées)

| Question | Résolution |
|---|---|
| Formule exacte de `CalculatePertinence` | **prouvée** : trapèze, `GameAssembly.dll+0x3B16900` (IL2CPP managé, §2.2) |
| Localisation du moteur flou | **prouvée** : managé `RGame.dll` (`Uncapped.FuzzySet`) + `aiprogram.dll` ; `fuzzylogicai.dll` n'est **pas chargée** en partie |
| Valeurs de `OperatorMode` / `Arithmetic` | **prouvées** (schémas flatbuffers) |
| Pliage `OperatorMode` | **gauche→droite** (ordre de la liste d'entrées du flatbuffer) |
| `Or_Post` / `And_Post` | **sans effet retail** : les 3 occurrences n'ont qu'une entrée ; `Default` = assignation |
| Précédence `Weight`/`CustomWeight` | **prouvée** par les données (somme pondérée) |
| Sorties mutuellement exclusives | **argmax** (type `UnitMutuallyExclusiveOutput`) |
| Rôle de `Visual` (`AnimationCurve`) | éditeur uniquement, non sérialisé dans le flatbuffer `FuzzySet` |

La DLL `fuzzylogicai.dll` contient un chemin PDB
(`E:\plastic\RGame_2\game\fuzzylogicai\libs\release\fuzzylogicai.pdb`) mais le
PDB n'est **pas livré** : il ne peut pas servir de source de symboles.

Voir [08_echecs_et_pieges.md](08_echecs_et_pieges.md) et
[09_etat_et_limites.md](09_etat_et_limites.md).
