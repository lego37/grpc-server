# 02 — Flux d'exécution

**Rôle** : de l'asset `AIProfileTable` au flatbuffer natif, puis à l'`InputAction`
qui pilote les unités.

---

## 1. Vue d'ensemble

```text
[AIManager.Init]                                          0x183B96D60
  deps, menuDeps, clientGlobal, globalConfig, mapManager
[AIManager.InitForGame]                                   0x183B97090
  playerSimulation, serverManager ; _aiWorld

[création d'un joueur IA]
  AIManager.AIHostGame / AddLocalAI / AddSpyArmy
    -> AIPlayerProcess.Init                               0x183B7A0D0
         (aiManager, game, aiType, clientGlobalConfig, armyId)
    -> AIPlayerProcess.Host / Join                        0x183B7AA30 / 0x183B7AB00
    -> AIPlayerProcess.UpdateAI (coroutine)               0x183B7B3A0

[push des règles]
  AIManager.UpdateAIRuleData(armyId, tuning)              0x183B96720
    -> new FlatBufferBuilder
    -> BuildFlatBuffer(builder, tuning)                   0x183B94650
         GetUnitRules / GetHQRules /
         GetUnitGroupAbilityRules / GetTacticalGroupRules
         -> FuzzySet, CrispWeightValue, AIUnitDataFloat/Tag
    -> ToSizedArray + GCHandle.Alloc
    -> AIProgram.AIUpdateRule(world, armyId, ptr, size)

[frame]
  AIPlayerProcess.ProcessUpdate / AIUpdateSimData
    -> AIProgram.AIUpdateSimFrame / AISpyOnSimFrame
    -> AIProgram.AIStep
    -> AIProgram.GetAIInputAction(world, armyId, buffer, size)
    -> lecture du buffer -> InputAction -> commandes
```

---

## 2. Initialisation

| Méthode | VA | Rôle |
|---|---|---|
| `AIManager.Init(deps, menuDeps, clientGlobal, globalConfig, mapMan)` | `0x183B96D60` | dépendances + carte |
| `AIManager.InitForGame(sim, serverManager)` | `0x183B97090` | simulation + serveur |
| `AIManager.ProcessUpdate()` | `0x183B9A590` | boucle IA |
| `AIManager.ProcessLateUpdate()` | `0x183B9A7E0` | post-frame |
| `AIPlayerProcess.Init(aiManager, game, aiType, clientConfig, armyId)` | `0x183B7A0D0` | un joueur IA |
| `AIPlayerProcess.Host(...)` / `Join(...)` | `0x183B7AA30` / `0x183B7AB00` | hôte / client |
| `AIPlayerProcess.UpdateAI()` | `0x183B7B3A0` | coroutine de pilotage |
| `AIPlayerProcess.AIUpdateSimData(bool spying)` | `0x183B7AE80` | pousse la frame |

---

## 3. Sélection du profil

`AIManager` conserve :

| Champ | Offset | Rôle |
|---|---:|---|
| `_defaultAI` | `0x28` | profil par défaut |
| `_armyAISelection` | `0x30` | profil par armée |
| `_debugArmyAISelection` | `0x38` | override debug |
| `_armyAIFuzzyTuningPerArmy` | `0xB8` | tuning par armée |
| `_aiWorld` | `0xC0` | handle du monde natif |

| Méthode | VA |
|---|---|
| `ActiveAIProfile(uint)` | `0x183B93B80` |
| `ActiveAIProfileId(uint)` | `0x183B93E30` |
| `SetDefaultAIOverride(uint, IntKey<AIProfile>)` | `0x183B93FA0` |
| `SetDebugAIOverride(uint, IntKey<AIProfile>)` | `0x183B94260` |
| `RequestAIWithProfile(handle, armyId, seqId)` | `0x183B98580` |

Le profil (`AIProfile`) porte `AIFuzzyTuning` (`+0x30`) et
`AIConfigDefinition` (`+0x28`).

---

## 4. Assemblage des règles

`AIFuzzyTuning` expose `IRuleOrganizer[] Rules` (`+0x18`). Chaque organiser
retourne ses `IRuleId` via `IRuleOrganizer.GetRules()` :

| Organiser | Champ | Retourne |
|---|---|---|
| `AIProfileOrganizer` | `Profile` (`AIProfileObject`, `+0x10`) | `Profile.Rules` |
| `HQRuleSingle` | `Rule` (`HQRule`, `+0x10`) | ce `HQRule` |
| `HQRuleGroup` | `Rules` (`HQRules`, `+0x10`) | `Rules.Rules[]` |
| `HQRuleInlineGroup` | `Rules` (`HQRule[]`, `+0x10`) | ces `HQRule[]` |
| `UnitRuleSingle` | `Rule` (`UnitRule`, `+0x10`) | ce `UnitRule` |
| `UnitRuleGroup` | `Rules` (`UnitRules`, `+0x10`) | `Rules.Rules[]` |
| `UnitAbilityRuleGroup` | `Rules` (`UnitAbilityRules`, `+0x10`) | `Rules.Rules[]` |
| `TacticalRuleGroup` | `Rules` (`TacticalGroupRules`, `+0x10`) | `Rules.Rules[]` |

`AIFuzzyTuning.GetAllRules()` (`0x1837B7340`) énumère dans l'ordre
**Unit → HQ → UnitAbility → Tactical** (prouvé par `MoveNext` `0x1837B7B90`).

---

## 5. Règles effectives

`HQRule.get_Rules()` (`0x183DA6D00`) construit une `List<RuleEntry<HQFuzzyInput>>`
en concaténant `RuleInputs` (`+0x20`) et les `SharedRuleInputs` (`+0x28`).
`TacticalGroupRule.get_Rules()` fait de même.
`UnitRule`/`UnitAbilityRule` n'ont pas de `SharedRuleInputs` : `Rules` =
`RuleInputs`.

Chaque `RuleEntry<T>` porte `Input`, `SetId`, `A`, `B`, `C`, `D`, `Operator`.

---

## 6. Conversion en flatbuffer

`AIManager.UpdateAIRuleData(uint armyId, AIFuzzyTuning tuning)` —
`0x183B96720` :

```text
1. new FlatBufferBuilder(...)                         0x180AF6870
2. BuildFlatBuffer(builder, tuning)                   0x183B94650
3. byte[] = builder.ToSizedArray()                    0x180AF4B60
4. GCHandle.Alloc(byte[], Pinned)                     0x183473550
5. ptr = handle.AddrOfPinnedObject()                  0x183473420
6. AIProgram.AIUpdateRule(world, armyId, ptr, size)
```

Erreurs : `"AI profile for army {0} does not exist"` et
`"AI profile for army {0} missing setting"`.

`BuildFlatBuffer` (`0x183B94650`) appelle :

| Appel | VA |
|---|---|
| `AIFuzzyTuning.GetUnitRules()` | `0x1837B73F0` |
| `AIFuzzyTuning.GetHQRules()` | `0x1837B74A0` |
| `AIFuzzyTuning.GetUnitGroupAbilityRules()` | `0x183B7550` |
| `AIFuzzyTuning.GetTacticalGroupRules()` | `0x183B7600` |
| `FlatBuffers.CreateFuzzySet(...)` | `0x1839F5BA0` |
| `FlatBuffers.CreateAIUnitDataFloat(...)` | `0x1839F5FE0` |
| `FlatBuffers.CreateAIUnitDataTag(...)` | `0x1839F6180` |
| `FlatBuffers.CreateFuzzy(...)` | `0x1839F72A0` |

---

## 7. Moteur natif et input

`AIProgram` (P/Invoke) expose :

| Delegate | Signature |
|---|---|
| `AIInit` | `int(bool enableProfiling)` |
| `AIDestroy` | `int()` |
| `AIStep` | `int(ulong world, int gameTimeMS)` |
| `AIUpdateSimFrame` | `int(ulong world, uint armyId, IntPtr buffer, uint size)` |
| `AISpyOnSimFrame` | idem |
| `AIUpdateLabel` | `int(ulong world, uint labelType, IntPtr, uint)` |
| `GetAIInputAction` | `int(ulong world, uint armyId, IntPtr, uint)` |
| `AIUpdateRule` | `int(ulong world, uint armyId, IntPtr, uint)` |
| `AISetLogCallBack` / `AISetLogFlags` | logs |
| `AIAddAIArmyId` / `AIRemoveAIArmyId` | armées |
| `AICreateWorld` / `AIDestroyWorld` | monde |

`AIPlayerProcess` lit le buffer d'input (`InputActionMemoryBufferSize = 4096`)
et émet les commandes (`TargetGroundAbility`, `AICastActiveAbility`,
`TimedTargetGroundAbility`, `SelectAllAliveCombatUnit`).

---

## 8. Ordre d'initialisation (prouvé)

```text
1. AIManager.Init (deps/carte) + InitForGame (sim/serveur)
2. sélection du profil (AIProfileTable -> AIProfile)
3. AIFuzzyTuning.Rules -> organisers -> IRuleSet[]
4. AIManager.UpdateAIRuleData -> BuildFlatBuffer -> AIProgram.AIUpdateRule
5. AIProgram.AICreateWorld (une fois) + AIAddAIArmyId (par armée)
6. boucle : AIUpdateSimFrame -> AIStep -> GetAIInputAction
7. AIPlayerProcess lit l'InputAction et commande les unités
```

---

## 9. Voir aussi

- [`11_lien_natif.md`](11_lien_natif.md)
- [`12_runtime_aiplayer.md`](12_runtime_aiplayer.md)
- [`fonctions/README.md`](fonctions/README.md)