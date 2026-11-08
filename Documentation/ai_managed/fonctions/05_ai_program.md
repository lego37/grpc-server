# fonctions/05 — `AIProgram` (pont P/Invoke)

**Rôle** : prouver le contrat natif et la sélection de DLL.
**État** : **complet**.

---

## 1. Delegate natifs

| Delegate | Invoke |
|---|---|
| `AIInitDelegate` | `int(bool enableProfiling)` |
| `AIDestroyDelegate` | `int()` |
| `AIStepDelegate` | `int(ulong world, int gameTimeMS)` |
| `AIUpdateSimFrameDelegate` | `int(ulong world, uint armyId, in IntPtr buffer, uint size)` |
| `AISpyOnSimFrameDelegate` | idem |
| `AIUpdateLabelDelegate` | `int(ulong world, uint labelType, in IntPtr, uint)` |
| `GetAIInputActionDelegate` | `int(ulong world, uint armyId, in IntPtr, uint)` |
| `AIUpdateRuleDelegate` | `int(ulong world, uint armyId, in IntPtr, uint)` |
| `AISetLogCallBackDelegate` | `int(LogCallBack cb)` |
| `AISetLogFlagsDelegate` | `int(uint flags)` |
| `AIAddAIArmyIdDelegate` | `int(ulong world, uint armyId)` |
| `AIRemoveAIArmyIdDelegate` | `int(ulong world, uint armyId)` |
| `AICreateWorldDelegate` | `int(out byte[] buffer, uint bytes, ref ulong handle, in IntPtr mapFrame, uint mapFrameSize)` |
| `AIDestroyWorldDelegate` | `int(ulong world)` |
| `LogCallBack` | `void(SimLogType type, string data)` |

## 2. Sélection de DLL

```csharp
private const string FozzyLogicDllIdx = "?aiprogramDllPathIdxStandAlone";
public static readonly string[] PluginOptions;
public static int PluginIdx;
public int SetFuzzyLogicDll(int setDllTo)   // 0x183DAEC90
{
    // index invalide -> Debug.Log("Dll switch failed: invalid index")
    // éditeur -> Debug.Log("Restart game in editor to apply the changes")
    return PluginIdx;
}
```

`BeforeScene()` (`0x183DAEBA0`) initialise les delegates depuis la DLL
sélectionnée.

## 3. Séquences

```text
AIInit(enableProfiling)
AICreateWorld(buffer, bytes, ref world, mapFrame, mapFrameSize)
AIAddAIArmyId(world, armyId)
AIUpdateRule(world, armyId, rulePtr, ruleSize)     <- UpdateAIRuleData
boucle :
  AIUpdateSimFrame(world, armyId, framePtr, frameSize)
  AIStep(world, gameTimeMS)
  GetAIInputAction(world, armyId, inputPtr, inputSize)
AIDestroyWorld(world)
AIDestroy()
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| 15 delegates | prouvé | `AIProgram.cs` |
| `SetFuzzyLogicDll` | prouvé | `0x183DAEC90` |
| messages DLL | prouvé | `0x186ABDAA0` / `0x186ABDAA8` |
| `BeforeScene` | prouvé | `0x183DAEBA0` |

**État** : complet.

---

## 5. Voir aussi

- [`../11_lien_natif.md`](../11_lien_natif.md)
- [`../services/06_runtime_et_lien_natif.md`](../services/06_runtime_et_lien_natif.md)