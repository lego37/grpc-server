# Filtres flous (débogage)

## 1. `RuleNameCollection<T>.Contains(string name)` — 0x182508830

```csharp
if (_cache != null && _cache.Contains(name)) return true;
if (_ruleName != null && _ruleName.Contains(name)) { _cache.Add(name); return true; }
return false;
```

`OnValueChange()` (0x182508900) : `_cache?.Clear()`.
`GetNames()` (0x182508980) : énumère `_ruleName`.

## 2. `FuzzyRuleFilter<T,OutputType>.Contains(RuleSetDebug ruleSet)` — 0x1817B61F0

```csharp
if (_cache != null && _cache.Contains(ruleSet.FilterId)) return true;              // A
if (!_rules.Any(x => x != null && x.GetInstanceID() == (int)ruleSet.FilterId))
    return false;                                                                  // B (b__0)
if (_outputFilters != null && _outputFilters.Count > 0 &&
    !_outputFilters.Any(x => ruleSet.OutputResults.Any(o => o.ApplyToName == x.ToString())))
    return false;                                                                  // C (b__1/b__3)
if (_setIdFilters != null && _setIdFilters.Count > 0 &&
    !_setIdFilters.Any(x => ruleSet.Rules.Any(r => r.FuzzySet == x)))
    return false;                                                                  // D (b__2/b__4)
if (_cache != null) _cache.Add(ruleSet.FilterId);                                  // E
return true;
```

- **Preuve** : adresses `0x1817B62FE` (A), `0x1817B6322`→`0x1817B638B` (B),
  `0x1817B6391`→`0x1817B640D` (C), `0x1817B6413`→`0x1817B646A` (D),
  `0x1817B6485`→`0x1817B649A` (E, `HashSet<uint>.Add`).
- Lambdas : `b__0` 0x181683E70 (`GetInstanceID == FilterId`),
  `b__1` 0x181683F70 (`Any` sur `OutputResults` via `b__3` 0x181686110),
  `b__2` 0x181684060 (`Any` sur `Rules` via `b__4` 0x181686580).
- `OnValueChange()` (0x1817B6170) : `_cache?.Clear()`.

## 3. `FuzzyDebug<TIN,TOUT,TRule>`

```csharp
AddInput(string name, float value)   // 0x1817B4070 → _inputLookup += VariableWithName
AddOutput(string name, float value)  // 0x1817B4170 → _outputLookup += VariableWithName
AddRule(RuleSetDebug rule)           // 0x1817B4270 → _rulesSetsLookup += rule
GetInput(int index)                  // 0x1817B3FE0 → _inputLookup[index] (ThrowArgumentOutOfRange_IndexException)

Inputs    // 0x1817B3C50 = _inputLookup .Where(x => _inputFilter.Contains(x.RuleName))
Output    // 0x1817B3D80 = _outputLookup .Where(x => _outputFilter.Contains(x.RuleName))
RulesSets // 0x1817B3EB0 = _rulesSetsLookup.Where(x => _ruleFilter.Contains(x))
```

Lambdas : 0x1817B45F0 (`b__1_0`), 0x1817B46F0 (`b__3_0`), 0x1817B47F0 (`b__5_0`).

## 4. `AIArmyDebug.Clear()` — 0x183D9D7F0

```csharp
HQFuzzy.Clear();            // +0x50
TacticalGroup.Clear();      // +0x58
UnitGroupsFuzzy.Clear();    // +0x60
UnitAbilityFuzzy.Clear();   // +0x68
```

- **Preuve** : 4 appels `List<T>.Clear` sur les offsets 0x50/0x58/0x60/0x68.