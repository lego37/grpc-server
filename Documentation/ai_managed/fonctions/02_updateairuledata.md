# fonctions/02 — `UpdateAIRuleData` (lien natif)

**Rôle** : prouver la conversion des règles managées en paquet natif.
**État** : **complet**.

---

## 1. `AIFuzzyTuning.UpdateToDll(uint)` — `0x183B6FC0`

```asm
call 0x183B96720   ; AIManager.UpdateAIRuleData(armyId, tuning)
```

## 2. `AIManager.UpdateAIRuleData(uint armyId, AIFuzzyTuning tuning)` — `0x183B96720`

```text
1. TypeInfo:FlatBufferBuilder                      0x186B02BE0
2. new FlatBufferBuilder(...)                      0x180AF6870
3. BuildFlatBuffer(builder, tuning)                0x183B94650
4. builder.ToSizedArray()                          0x180AF4B60
5. GCHandle.Alloc(byte[], Pinned)                  0x183473550
6. GCHandle.AddrOfPinnedObject()                   0x183473420
7. TypeInfo:AIProgram -> AIProgram.AIUpdateRule(world, armyId, ptr, size)
```

Erreurs exactes :

| Chaîne | Adresse |
|---|---|
| `"AI profile for army {0} does not exist"` | `0x186B02BF0` |
| `"AI profile for army {0} missing setting"` | `0x186B02BF8` |
| `"Handle is not initialized."` (InvalidOperationException) | `0x186B05AB0` |

## 3. `AIManager.BuildFlatBuffer(builder, tuning)` — `0x183B94650`

```text
GetUnitRules()                  0x1837B73F0
GetHQRules()                    0x1837B74A0
GetUnitGroupAbilityRules()      0x183B7550
GetTacticalGroupRules()         0x183B7600
CreateFuzzySet(...)             0x1839F5BA0
CreateAIUnitDataFloat(...)      0x1839F5FE0
CreateAIUnitDataTag(...)        0x1839F6180
CreateFuzzy(...)                0x1839F72A0
StartTable/AddFloat/AddInt/EndTable (CrispWeightValue)
```

`BuildFuzzyRules<TInput,TOutput>` filtre `Enabled` puis `SelectMany(Rules)`.

## 4. Réimplémentation

```csharp
public void UpdateAIRuleData(uint armyId, AIFuzzyTuning tuning)
{
    if (tuning == null)
    {
        Debug.LogError($"AI profile for army {armyId} does not exist");
        return;
    }
    var builder = new FlatBufferBuilder(1 << 16);
    BuildFlatBuffer(builder, tuning);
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

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `UpdateToDll` → `UpdateAIRuleData` | prouvé | `0x183B6FC0` |
| flatbuffer + `AIProgram` | prouvé | `0x183B96720` |
| `BuildFlatBuffer` | prouvé | `0x183B94650` |
| erreurs | prouvé | `0x186B02BF0` / `0x186B02BF8` |

**État** : complet.

---

## 6. Voir aussi

- [`../11_lien_natif.md`](../11_lien_natif.md)
- [`../services/06_runtime_et_lien_natif.md`](../services/06_runtime_et_lien_natif.md)