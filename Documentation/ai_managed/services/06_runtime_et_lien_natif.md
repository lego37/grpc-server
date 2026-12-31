# services/06 — Runtime et lien natif

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 6.

| Type | Base | Champs clés (offset) | Rôle |
|---|---|---|---|
| `AIFuzzyTuning` | `ScriptableObject` | `Rules`@`0x18`, `FuzzySetTuning`@`0x20`, `FuzzySetTuningOverride`@`0x28`, `CrispValueTuning`@`0x30`, `CrispValueTuningOverride`@`0x38`, `AllowedUnits`@`0x40`, `_cachedLookup`@`0x48` | tuning de règles |
| `AIManager` | `ScriptableObject, IDisposable` | `_aiPlayers`@`0x50`, `_armyAISelection`@`0x30`, `_armyAIFuzzyTuningPerArmy`@`0xB8`, `_aiWorld`@`0xC0` | orchestrateur |
| `AIPlayer` | `MonoBehaviour` | — | porteur de scène |
| `AIPlayerProcess` | class | `_game`@`0x10`, `_aiManager`@`0x28`, `_aiType`@`0x50`, `_buildOrderIndex`@`0x64` | joueur IA |
| `AIProgram` | class (static) | `PluginOptions`, `PluginIdx`, 15 delegates | pont P/Invoke |
| `AIFuzzyInfoBuffer` | `FlatBufferByteBuffer` | `_armyFuzzyTuning`@`0x28`, `_aiFuzzyInfoFlatBuffer`@`0x30`, `_pointsCache`@`0x40`, `_aiDebugCommands`@`0x48` | debug flatbuffer |

---

## `AIFuzzyTuning`

| Méthode | VA |
|---|---|
| `GetAllRules()` | `0x1837B7340` |
| `GetUnitRules()` | `0x1837B73F0` |
| `GetHQRules()` | `0x1837B74A0` |
| `GetUnitGroupAbilityRules()` | `0x183B7550` |
| `GetTacticalGroupRules()` | `0x183B7600` |
| `LookUpRuleById(uint)` | `0x1837B7050` |
| `UpdateToDll(uint)` | `0x183B6FC0` (→ `UpdateAIRuleData`) |

## `AIManager`

`Init` (`0x183B96D60`), `InitForGame` (`0x183B97090`), `ProcessUpdate`
(`0x183B9A590`), `UpdateAIRuleData` (`0x183B96720`), `BuildFlatBuffer`
(`0x183B94650`), `ActiveAIProfile` (`0x183B93B80`), `RequestAIWithProfile`
(`0x183B98580`), `ProcessLateUpdate`, `Dispose`, `AddLocalAI`, `AIHostGame`.

## `AIPlayerProcess`

`Init` (`0x183B7A0D0`), `Host` (`0x183B7AA30`), `Join` (`0x183B7AB00`),
`UpdateAI` (`0x183B7B3A0`), `AIUpdateSimData` (`0x183B7AE80`), `ProcessUpdate`
(`0x183B7A990`), `SetAIPause`, `Destroy`/`RemoveFromGame`.

## `AIProgram`

15 delegates (voir [`../11_lien_natif.md`](../11_lien_natif.md) §4) ;
`SetFuzzyLogicDll` (`0x183DAEC90`), `BeforeScene` (`0x183DAEBA0`).

## `AIFuzzyInfoBuffer`

`SetArmyFuzzyTuning` (`0x1806F9FF0`), `Update(AIArmyDebug)` (`0x183DAD370`), `AppendAIDebugCommand` (`0x183DAD300`),
`AppendAIMovePointDebug`.

---

## Comportement prouvé

- `AIFuzzyTuning.UpdateToDll` (`0x183B6FC0`) → `AIManager.UpdateAIRuleData`
  (`0x183B96720`).
- `AIManager.UpdateAIRuleData` → `BuildFlatBuffer` → `AIProgram.AIUpdateRule`.
- `AIPlayerProcess.UpdateAI` lit `GetAIInputAction` et commande les unités.
- `AIPlayer` est un `MonoBehaviour` vide (porteur).

## Réimplémentation

Voir [`../11_lien_natif.md`](../11_lien_natif.md) §5 et
[`../12_runtime_aiplayer.md`](../12_runtime_aiplayer.md) §7.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_ai_api.txt` |
| `UpdateToDll` → `UpdateAIRuleData` | prouvé | `0x183B6FC0` |
| `AIManager`/`AIPlayerProcess` | prouvé | VAs ci-dessus |
| `AIProgram` | prouvé | `AIProgram.cs` |

**État** : complet.

---

## Voir aussi

- [`../11_lien_natif.md`](../11_lien_natif.md)
- [`../12_runtime_aiplayer.md`](../12_runtime_aiplayer.md)
- [`../fonctions/README.md`](../fonctions/README.md)