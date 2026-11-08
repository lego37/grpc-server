# 12 — Runtime : `AIManager` et `AIPlayerProcess`

**Rôle** : décrire le cycle de vie d'un joueur IA et la boucle de commandes.

---

## 1. `AIManager` (`ScriptableObject, IDisposable`)

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `_aiManagerDebugText` | string |
| `0x20` | `_aiplayer` | `GameObject` |
| `0x28` | `_defaultAI` | `IntKey<AIProfile>` |
| `0x30` | `_armyAISelection` | `IntKey<AIProfile>[]` |
| `0x38` | `_debugArmyAISelection` | `IntKey<AIProfile>[]` |
| `0x40` | `_needAIDebugInfo` | bool |
| `0x48` | `AIIsSetupForTestEvent` | `Action` |
| `0x50` | `_aiPlayers` | `List<AIPlayerProcess>` |
| `0x58` | `_aiPlayersTemp` | `List<AIPlayerProcess>` |
| `0x60` | `_hasDllAI` | bool |
| `0x68` | `_spyOnArmy` | `List<uint>` |
| `0x70` | `_noRejoin` | bool |
| `0x78` | `_simFrameTempBuffers` | `SimFrameComponentBuffers` |
| `0x80` | `_serverManager` | `ServiceManager` |
| `0x88` | `_clientGlobalConfig` | `ClientGlobalConfigDefinition` |
| `0x90` | `_globalConfig` | `GlobalConfigDefinition` |
| `0x98` | `_mapManager` | `MapManager` |
| `0xA0` | `_staticGameDataProvider` | `IStaticGameDataProvider` |
| `0xA8` | `_gameDeps` | `IGameDependenciesProvider` |
| `0xB0` | `_playerSimulation` | `Simulation` |
| `0xB8` | `_armyAIFuzzyTuningPerArmy` | `AIFuzzyTuning[]` |
| `0xC0` | `_aiWorld` | ulong |
| `0xC8` | `_lastUpdatedFrame` | int |

Méthodes principales :

| Méthode | VA |
|---|---|
| `Init(deps, menuDeps, clientGlobal, globalConfig, mapMan)` | `0x183B96D60` |
| `InitForGame(sim, serverManager)` | `0x183B97090` |
| `ProcessUpdate()` | `0x183B9A590` |
| `UpdateAIRuleData(armyId, tuning)` | `0x183B96720` |
| `BuildFlatBuffer(builder, tuning)` | `0x183B94650` |
| `ActiveAIProfile(armyId)` / `ActiveAIProfileId(armyId)` | `0x183B93B80` / `0x183B93E30` |
| `RequestAIWithProfile(handle, armyId, seq)` | `0x183B98580` |
| `AddLocalAI(...)` / `AIHostGame(...)` | `0x183B99170` / `0x183B98830` |
| `AddSpyArmy` / `RemoveSpyArmy` | `0x183B98F90` / `0x183B990B0` |
| `SetDefaultAIOverride` / `SetDebugAIOverride` | `0x183B93FA0` / `0x183B94260` |
| `ProcessLateUpdate` / `Dispose` | `0x183B9A7E0` / `0x183B983B0` |

`AIManager` est créé/possédé par `RGameSingleton` et fourni par
`IGameDependenciesProvider`.

---

## 2. `AIPlayerProcess`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_game` | `IGameInstance` |
| `0x18` | `_joiningStatus` | `AIStatus` |
| `0x20` | `_localPlayer` | `SimPlayer` |
| `0x28` | `_aiManager` | `AIManager` |
| `0x30` | `_aiJoiningHandle` | `CoroutineHandle` |
| `0x34` | `_joinTimeoutHandle` | `CoroutineHandle` |
| `0x38` | `_aiUpdateHandle` | `CoroutineHandle` |
| `0x40` | `_aiScript` | `ScriptGraphAsset` |
| `0x48` | `_clientConfig` | `ClientGlobalConfigDefinition` |
| `0x50` | `_aiType` | `AIType` |
| `0x58` | `_aiplayer` | `AIPlayer` |
| `0x60` | `_isPaused` | bool |
| `0x64` | `_buildOrderIndex` | uint |
| `0x70` | `_currentResources` | `ArmyResources` |
| `0x88` | `_inputActionReaderMemPtr` | `IntPtr` |
| `0x90` | `_inputActionReadBuffer` | `byte[]` |
| `0x98` | `_simFrameTempBuffers` | `SimFrameComponentBuffers` |
| `0xA0` | `_requestedAsArmyId` | uint |

Constantes : `InputActionMemoryBufferSize = 4096`,
`AICastAbilityIntervalSecond = 5`.

Méthodes :

| Méthode | VA |
|---|---|
| `Init(aiManager, game, aiType, clientConfig, armyId)` | `0x183B7A0D0` |
| `Host(address, port, modeConfig, gameName, handle, aiType)` | `0x183B7AA30` |
| `Join(address, port, gameName, handle, aiType)` | `0x183B7AB00` |
| `UpdateAI()` (coroutine) | `0x183B7B3A0` |
| `AIUpdateSimData(bool spying)` | `0x183B7AE80` |
| `ProcessUpdate()` | `0x183B7A990` |
| `SetAIPause` / `get_IsPaused` | `0x183B7B090` / `0x18084ABC0` |
| `AICastActiveAbility(...)` | `0x183B7C7D0` |
| `TargetGroundAbility(...)` | `0x183B7C0C0` |
| `TimedTargetGroundAbility(...)` | `0x183B7BD60` |
| `SelectAllAliveCombatUnit(...)` | `0x183B7BC30` |
| `FindFirstEnemyArmyId()` | `0x183B7BA60` |
| `DebugStatus()` / `RemoveFromGame()` | `0x183B7B0A0` / `0x183B7A2C0` |

---

## 3. `AIPlayer`

`MonoBehaviour` **vide** (9 lignes) : sert de **porteur de scène** pour le
processus IA (`AIManager._aiplayer`, `AIPlayerProcess._aiplayer`).

---

## 4. `AIFuzzyInfoBuffer`

`FlatBufferByteBuffer` :

| Offset | Champ | Type |
|---:|---|---|
| `0x28` | `_armyFuzzyTuning` | `AIFuzzyTuning` |
| `0x30` | `_aiFuzzyInfoFlatBuffer` | `AIFuzzyInfo` |
| `0x40` | `_pointsCache` | `List<AIDebugPosition>` |
| `0x48` | `_aiDebugCommands` | `List<AIDebugCommand>` |

Méthodes : `SetArmyFuzzyTuning(AIFuzzyTuning)`, `Update(AIArmyDebug)`,
`AppendAIDebugCommand`, `AppendAIMovePointDebug`.

---

## 5. Enums runtime

| Enum | Valeurs |
|---|---|
| `AIType` | `Code=0`, `SmokeTest=1`, `DONothing=2`, `Dll=3` |
| `AIStatus` | `Connecting=0`, `Joining=1`, `WaitingForLocalPlayer=2`, `WaitingForHQ=3`, `Playing=4` |
| `AIDifficultyCategory` | `Losing=0`, `Easy=1`, `Normal=2`, `Hard=3` |

---

## 6. Cycle d'un joueur IA

```text
AddLocalAI / AIHostGame / RequestAIWithProfile
  -> new AIPlayerProcess(...)
  -> Init(aiManager, game, aiType, clientConfig, armyId)   0x183B7A0D0
  -> Host / Join (connexion)                               0x183B7AA30 / 0x183B7AB00
  -> AIStatus : Connecting -> Joining -> WaitingForLocalPlayer
                -> WaitingForHQ -> Playing
  -> UpdateAI (coroutine)                                  0x183B7B3A0
       AIUpdateSimData -> AIProgram.AIUpdateSimFrame
       AIProgram.AIStep
       AIProgram.GetAIInputAction
       lire buffer -> commandes
  -> DestroyAI / RemoveFromGame
```

## 7. Réimplémentation (extrait)

```csharp
public void ProcessUpdate()
{
    foreach (var p in _aiPlayers)
    {
        p.ProcessUpdate();
    }
    // pousse la frame aux IA Dll
    if (_hasDllAI)
        AIProgram.AIStep(_aiWorld, simulation.GameTimeMs);
}

public void UpdateAIRuleData(uint armyId, AIFuzzyTuning tuning)
{
    var builder = new FlatBufferBuilder(1 << 16);
    BuildFlatBuffer(builder, tuning);
    byte[] bytes = builder.SizedByteArray();
    var h = GCHandle.Alloc(bytes, GCHandleType.Pinned);
    try { AIProgram.AIUpdateRule(_aiWorld, armyId, h.AddrOfPinnedObject(), (uint)bytes.Length); }
    finally { h.Free(); }
}
```

> `SizedByteArray()`/`ToSizedArray()` : le désassemblage montre
> `ToSizedArray` (`0x180AF4B60`) ; les deux APIs existent selon la version
> FlatBuffers.

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_ai_api.txt` |
| `AIManager.Init` / `InitForGame` | prouvé | `0x183B96D60` / `0x183B97090` |
| `AIPlayerProcess.Init` / `UpdateAI` | prouvé | `0x183B7A0D0` / `0x183B7B3A0` |
| `AIProgram` P/Invoke | prouvé | `AIProgram.cs` |
| `AIPlayer` vide | prouvé | `AIPlayer.cs` |

**État** : complet.

---

## 9. Voir aussi

- [`11_lien_natif.md`](11_lien_natif.md)
- [`services/06_runtime_et_lien_natif.md`](services/06_runtime_et_lien_natif.md)
- [`fonctions/04_aiplayer_process.md`](fonctions/04_aiplayer_process.md)