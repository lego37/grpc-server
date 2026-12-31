# 11 — Lien natif (`AIFuzzyTuning` → flatbuffer → `AIProgram`)

**Rôle** : prouver comment les assets de règles deviennent des règles **natives**.

---

## 1. `AIFuzzyTuning`

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `Rules` | `[SerializeReference] IRuleOrganizer[]` |
| `0x20` | `FuzzySetTuning` | `FuzzySetTuning` |
| `0x28` | `FuzzySetTuningOverride` | `FuzzySetTuning` |
| `0x30` | `CrispValueTuning` | `CrispValues` |
| `0x38` | `CrispValueTuningOverride` | `CrispValues` |
| `0x40` | `AllowedUnits` | `IntKey<UnitType>[]` |
| `0x48` | `_cachedLookup` | `Dictionary<uint, IRuleId>` |

| Méthode | VA | Rôle |
|---|---|---|
| `GetAllRules()` | `0x1837B7340` | énumère les `IRuleId` |
| `GetUnitRules()` | `0x1837B73F0` | `IRuleSet<UnitGroupInput, UnitMutuallyExclusiveOutput>` |
| `GetHQRules()` | `0x1837B74A0` | `IRuleSet<HQFuzzyInput, HQDecisionOutputs>` |
| `GetUnitGroupAbilityRules()` | `0x183B7550` | `IRuleSet<UnitGroupInput, UnitGroupAbilityOutput>` |
| `GetTacticalGroupRules()` | `0x183B7600` | `IRuleSet<TacticalGroupInput, TacticalGroupOutput>` |
| `LookUpRuleById(uint)` | `0x1837B7050` | résout un `IRuleId` via `GetAllRules` |
| `UpdateToDll(uint armyId)` | `0x183B6FC0` | `jmp` `AIManager.UpdateAIRuleData` (`0x183B96720`) |

**Ordre d'énumération** (prouvé par `MoveNext` `0x1837B7B90`) :
`GetUnitRules` → `GetHQRules` → `GetUnitGroupAbilityRules` →
`GetTacticalGroupRules`.

---

## 2. `AIManager.UpdateAIRuleData(uint, AIFuzzyTuning)` — `0x183B96720`

```text
1. new FlatBufferBuilder(...)                          0x180AF6870
2. BuildFlatBuffer(builder, tuning)                    0x183B94650
3. byte[] = builder.ToSizedArray()                     0x180AF4B60
4. GCHandle.Alloc(byte[], GCHandleType.Pinned)         0x183473550
5. IntPtr ptr = handle.AddrOfPinnedObject()            0x183473420
6. AIProgram.AIUpdateRule(world, armyId, ptr, size)
```

Erreurs exactes :

| Chaîne | Adresse |
|---|---|
| `"AI profile for army {0} does not exist"` | `0x186B02BF0` |
| `"AI profile for army {0} missing setting"` | `0x186B02BF8` |

Une `InvalidOperationException("Handle is not initialized.")` peut être levée si
le handle natif n'est pas prêt.

---

## 3. `AIManager.BuildFlatBuffer(FlatBufferBuilder, AIFuzzyTuning)` — `0x183B94650`

```text
1. GetUnitRules()                  0x1837B73F0
   -> pour chaque IRuleSet : CreateFuzzySet, CreateAIUnitDataFloat/Tag
2. GetHQRules()                    0x1837B74A0
3. GetUnitGroupAbilityRules()      0x183B7550
4. GetTacticalGroupRules()         0x183B7600
5. CreateFuzzy(...)                0x1839F72A0
6. CrispWeightValue (Offset)       StartTable/AddFloat/AddInt/EndTable
7. retourne un VectorOffset
```

Sérialisation prouvée :

| Appel | VA |
|---|---|
| `CreateFuzzySet(builder, id, A, B, C, D)` | `0x1839F5BA0` |
| `CreateAIUnitDataFloat(builder, id, type, value)` | `0x1839F5FE0` |
| `CreateAIUnitDataTag(builder, id, type)` | `0x1839F6180` |
| `CreateFuzzy(builder, ... 9 vector offsets)` | `0x1839F72A0` |
| `CreateCrispWeightValue` (StartTable/AddFloat/AddInt) | `0x180AF77E0` / `0x180AF8280` / `0x180AF7EC0` |

`BuildFuzzyRules<TInput,TOutput>` (générique) filtre les `IRuleSet` :

```text
ruleList.OfType<IRuleSet<TInput,TOutput>>()
        .Where(r => r.Enabled)                    // get_Enabled
        .SelectMany(r => r.Rules)                 // get_Rules
        .Select(...)                              // CrispWeightValue
```

---

## 4. `AIProgram` (pont P/Invoke)

| Champ | Type | Rôle |
|---|---|---|
| `PluginOptions` | `string[]` (static) | DLL candidates |
| `PluginIdx` | int (static) | DLL active |
| `AIInit` | `AIInitDelegate` | `int(bool enableProfiling)` |
| `AIDestroy` | `AIDestroyDelegate` | `int()` |
| `AIStep` | `AIStepDelegate` | `int(ulong world, int gameTimeMS)` |
| `AIUpdateSimFrame` | `AIUpdateSimFrameDelegate` | `int(ulong, uint armyId, IntPtr, uint)` |
| `AISpyOnSimFrame` | `AISpyOnSimFrameDelegate` | idem |
| `AIUpdateLabel` | `AIUpdateLabelDelegate` | `int(ulong, uint labelType, IntPtr, uint)` |
| `GetAIInputAction` | `GetAIInputActionDelegate` | `int(ulong, uint armyId, IntPtr, uint)` |
| `AIUpdateRule` | `AIUpdateRuleDelegate` | `int(ulong, uint armyId, IntPtr, uint)` |
| `AISetLogCallBack` | `AISetLogCallBackDelegate` | `int(LogCallBack)` |
| `AISetLogFlags` | `AISetLogFlagsDelegate` | `int(uint flags)` |
| `AIAddAIArmyId` | `AIAddAIArmyIdDelegate` | `int(ulong, uint armyId)` |
| `AIRemoveAIArmyId` | `AIRemoveAIArmyIdDelegate` | `int(ulong, uint armyId)` |
| `AICreateWorld` | `AICreateWorldDelegate` | `int(out byte[], uint, ref ulong, in IntPtr, uint)` |
| `AIDestroyWorld` | `AIDestroyWorldDelegate` | `int(ulong)` |

`SetFuzzyLogicDll(int)` (`0x183DAEC90`) : sélectionne la DLL ; en cas d'index
invalide, log `"Dll switch failed: invalid index"` ; en éditeur,
`"Restart game in editor to apply the changes"`. `BeforeScene` (`0x183DAEBA0`)
initialise les delegates.

---

## 5. Réimplémentation

```csharp
// côté jeu
public void PushRules(uint armyId, AIFuzzyTuning tuning)
{
    using var builder = new FlatBufferBuilder(1 << 16);
    BuildFlatBuffer(builder, tuning);                 // 0x183B94650
    byte[] data = builder.SizedByteArray();
    var handle = GCHandle.Alloc(data, GCHandleType.Pinned);
    try
    {
        AIProgram.AIUpdateRule(_aiWorld, armyId,
            handle.AddrOfPinnedObject(), (uint)data.Length);
    }
    finally { handle.Free(); }
}
```

`BuildFlatBuffer` (structure prouvée) :

```csharp
void BuildFlatBuffer(FlatBufferBuilder b, AIFuzzyTuning t)
{
    var unitRules  = BuildFuzzyRules<UnitGroupInput, UnitMutuallyExclusiveOutput>(
                         b, t, t.GetUnitRules());
    var hqRules    = BuildFuzzyRules<HQFuzzyInput, HQDecisionOutputs>(
                         b, t, t.GetHQRules());
    var ability    = BuildFuzzyRules<UnitGroupInput, UnitGroupAbilityOutput>(
                         b, t, t.GetUnitGroupAbilityRules());
    var tactical   = BuildFuzzyRules<TacticalGroupInput, TacticalGroupOutput>(
                         b, t, t.GetTacticalGroupRules());
    // + FuzzySetTuning / CrispValues / AllowedUnits
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `UpdateAIRuleData` → flatbuffer → `AIProgram` | prouvé | `0x183B96720` |
| `BuildFlatBuffer` appelle les 4 `Get*Rules` | prouvé | `0x183B94650` |
| erreurs exactes | prouvé | `0x186B02BF0` / `0x186B02BF8` |
| delegates natifs | prouvé | `AIProgram.cs` |
| `SetFuzzyLogicDll` | prouvé | `0x183DAEC90` |

**État** : complet.

---

## 7. Voir aussi

- [`10_regles_et_organizers.md`](10_regles_et_organizers.md)
- [`12_runtime_aiplayer.md`](12_runtime_aiplayer.md)
- [`fonctions/02_updateairuledata.md`](fonctions/02_updateairuledata.md)