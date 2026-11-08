# Débogage IA floue (`Uncapped.FuzzyLogicAI.Debug`)

**Identité** : 14 types `Uncapped.FuzzyLogicAI.Debug` — `RGame.dll` —
**prouvé** (assets décodés + corps désassemblés).
**Sources** : `DiffableCs/RGame/Uncapped/FuzzyLogicAI/Debug/*` (14 fichiers) ;
désassemblage `_utils_dis7.u8.txt`, `_utils_dis10.u8.txt`, `_utils_dis16.u8.txt` ;
assets `serveur/analysis/_utils_fuzzy_decoded.u8.txt`.

## 1. Rôle et frontière

Outils d'**inspection** de l'IA floue : filtres de noms (entrées/sorties),
filtre de jeux de règles, vues (`FuzzyDebug`) et structures de résultats
(`RuleSetDebug`/`RuleInfoDebug`/`OutputInfoDebug`). **Ne possède pas** le
moteur flou lui-même (`HQRule`, `TacticalGroupRule`,
`RGame.Generated` — documentés dans `../../IA_Navigation_Collisions/` et
`../../ai_managed/`) : il les **lit** (`GetInstanceID`, enums).

## 2. Cartographie

Voir [`../01_cartographie_stack.md`](../01_cartographie_stack.md) §2.4
(offsets complets de tous les champs).

## 3. Flux d'exécution

### 3.1 Filtre de noms — `RuleNameCollection<T>` (0x182508830)

```
Contains(name):
    if (_cache != null && _cache.Contains(name)) return true;
    if (_ruleName != null && _ruleName.Contains(name)) { _cache.Add(name); return true; }
    return false;

OnValueChange(): _cache.Clear();           // 0x182508900
GetNames():      yield return _ruleName...  // 0x182508980 (IEnumerable<string>)
```

### 3.2 Filtre de jeux de règles — `FuzzyRuleFilter<T,OutputType>.Contains(RuleSetDebug)`
(0x1817B61F0 ; version partagée 0x1817B7510) — **prouvé instruction par instruction**

```
Contains(ruleSet):
    if (_cache != null && _cache.Contains(ruleSet.FilterId))            // 0x1817B62FE..0x1817B631C
        return true;
    if (!_rules.Any(x => x != null && x.GetInstanceID() == (int)ruleSet.FilterId))
        return false;                                                   // 0x1817B6322..0x1817B638B (b__0 = 0x181683E70)
    if (_outputFilters != null && _outputFilters.Count > 0 &&
        !_outputFilters.Any(x => ruleSet.OutputResults.Any(o => o.ApplyToName == x.ToString())))
        return false;                                                   // 0x1817B6391..0x1817B640D (b__1 = 0x181683F70 / b__3 = 0x181686110)
    if (_setIdFilters != null && _setIdFilters.Count > 0 &&
        !_setIdFilters.Any(x => ruleSet.Rules.Any(r => r.FuzzySet == x)))
        return false;                                                   // 0x1817B6413..0x1817B646A (b__2 = 0x181684060 / b__4 = 0x181686580)
    if (ruleSet != null && _cache != null) _cache.Add(ruleSet.FilterId); // 0x1817B6485..0x1817B649A (HashSet<uint>.Add)
    return true;
```

Sémantique : un jeu de règles est **accepté** si (a) déjà en cache, **et** (b) il
appartient à `_rules` (identification par `GetInstanceID() == FilterId`),
**et** (c) s'il y a des filtres de sortie, il en satisfait au moins un,
**et** (d) s'il y a des filtres d'ensembles flous, il en satisfait au moins un ;
alors il est **mémorisé** dans `_cache`.

`OnValueChange()` (0x1817B6170) : `_cache.Clear()`.
`GetFuzzySetIdEnumValues()`/`GetOutputTypeEnumValues()` (0x1817B55D0/0x1817B5B90) :
produisent des `ValueDropdownItem` pour les inspecteurs Odin.

### 3.3 Vue — `FuzzyDebug<TIN,TOUT,TRule>`

```
ctor(inputFilter, outputFilter, ruleFilter)              0x1817B4310
AddInput(name, value)   → _inputLookup  += VariableWithName   0x1817B4070
AddOutput(name, value)  → _outputLookup += VariableWithName   0x1817B4170
AddRule(ruleSet)        → _rulesSetsLookup += RuleSetDebug    0x1817B4270
GetInput(index)         → _inputLookup[index]                 0x1817B3FE0
Inputs    ← _inputLookup filtré  par _inputFilter.Contains(x.RuleName)    0x1817B3C50
Output    ← _outputLookup filtré par _outputFilter.Contains(x.RuleName)   0x1817B3D80
RulesSets ← _rulesSetsLookup filtré par _ruleFilter.Contains(x)           0x1817B3EB0
```

Lambdas de filtrage : `<get_Inputs>b__1_0` (0x1817B45F0),
`<get_Output>b__3_0` (0x1817B46F0), `<get_RulesSets>b__5_0` (0x1817B47F0).

### 3.4 Assets sérialisés (décodage binaire)

Voir [`../00_sources_et_preuves.md`](../00_sources_et_preuves.md) §4 :

- `RuleNameCollectionHQInput._ruleName` = **25** noms ;
- `RuleNameCollectionHQOutput._ruleName` = **21** noms ;
- `RuleNameCollectionTacticalGroupInput._ruleName` = **30** noms ;
- `RuleNameCollectionTacticalGroupOutput._ruleName` = **7** noms ;
- `HQRuleFilter._rules` = **81** `RuleSetDebug`, `_outputFilters`/`_setIdFilters` **vides** ;
- `TacticalGroupRuleFilter._rules` = **89** ;
- `TacticalGroupRuleFilterAirDefenselessOnly._rules` = **6** ;
- `AIArmyDebug_Army_1` référence les 6 filtres ci-dessus ; `Army_0/2/3` = références **nulles**.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `Contains` | `HashSet<uint>` | `FilterId` | booléen + cache |
| `Contains` | `HQRule`/`TacticalGroupRule` | `GetInstanceID()` | identification |
| `FuzzyDebug.*` | `RuleNameCollection`/`FuzzyRuleFilter` | noms / `RuleSetDebug` | vues filtrées |

## 5. Points d'entrée

- `AIArmyDebug` (ScriptableObject) : point d'entrée de l'écran de debug ; ses 6
  filtres sont affectables par l'inspecteur.
- `FuzzyDebug.AddInput/AddOutput/AddRule` : alimentation de la vue.
- `OnValueChange` : callback d'invalidation des caches (à appeler après édition
  d'un filtre hors inspecteur).

## 6. Contraintes

- Les filtres sont des **assets** ; `_cache` n'est **pas** sérialisé et doit être
  invalidé manuellement (`OnValueChange`).
- `Contains` **exige** `_rules` : un jeu de règles non listé est toujours refusé.
- `FilterId` = `GetInstanceID()` de la règle : il change si l'objet règle est
  recréé.
- Les items d'un filtre vide (`_outputFilters`/`_setIdFilters.Count == 0`) ne
  filtrent rien (court-circuit).

## 7. Exemples techniques

```csharp
var dbg = ScriptableObject.CreateInstance<HQRuleFilter>();
// _rules = [ r1, r2, … ] (List<HQRule>)
bool ok = dbg.Contains(ruleSetDebug);   // true si ruleSetDebug.FilterId ∈ _rules.GetInstanceID()
var view = new FuzzyDebug<HQFuzzyInput,HQDecisionOutputs,HQRule>(inF, outF, dbg);
view.AddInput("HQThreat", 0.7f);
var shown = view.Inputs;                // filtré par inF.Contains(name)
```

## 8. Recettes

```powershell
python -u find_group.py "FuzzyLogicAI/Debug/FuzzyDebug"
python -u find_group.py "FuzzyLogicAI/Debug/FuzzyRuleFilter"
python -u _utils_decode_fuzzy.py > _utils_fuzzy_decoded.txt 2>&1
python -u _utils_summarize.py _utils_dis7.u8.txt 0x1817B61F0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `Contains` : ordre cache → `_rules` → `_outputFilters` → `_setIdFilters` → cache | prouvé | 0x1817B61F0 (cf. §3.2, adresses de branche) |
| `b__0` = `GetInstanceID() == FilterId` | prouvé | 0x181683E70 (`GetInstanceID`, `cmp rax, [rcx+0x28]`) |
| `b__1`/`b__3` = `ruleSet.OutputResults.Any(o => o.ApplyToName == x.ToString())` | prouvé | 0x181683F70/0x181686110 |
| `b__2`/`b__4` = `ruleSet.Rules.Any(r => r.FuzzySet == x)` | prouvé | 0x181684060/0x181686580 |
| Compteurs de listes sérialisées (25/21/30/7/81/89/6) | prouvé | décodage binaire §3.4 |
| `RuleNameCollection.Contains` + cache | prouvé | 0x182508830 |

**État** : complet pour `RuleNameCollection`, `FuzzyRuleFilter`, les vues et les
assets. Le **détail interne** des getters `Inputs`/`Output`/`RulesSets`
(ordre de matérialisation de la liste) est prouvé au niveau du graphe d'appels ;
point résiduel consigné dans
[`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md).
