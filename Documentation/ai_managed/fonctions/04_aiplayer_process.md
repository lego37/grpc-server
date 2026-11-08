# fonctions/04 — `AIPlayerProcess` (pilotage d'un bot)

**Rôle** : prouver le cycle de vie et la boucle d'un joueur IA.
**État** : **complet**.

---

## 1. Cycle de vie

| Méthode | VA | Rôle |
|---|---|---|
| `Init(aiManager, game, aiType, clientConfig, armyId)` | `0x183B7A0D0` | initialise |
| `Host(address, port, modeConfig, gameName, handle, aiType)` | `0x183B7AA30` | hôte |
| `Join(address, port, gameName, handle, aiType)` | `0x183B7AB00` | client |
| `ProcessUpdate()` | `0x183B7A990` | boucle |
| `UpdateAI()` | `0x183B7B3A0` | coroutine |
| `AIUpdateSimData(bool spying)` | `0x183B7AE80` | pousse la frame |

`AIStatus` : `Connecting → Joining → WaitingForLocalPlayer → WaitingForHQ →
Playing`.

## 2. Entrées / sorties

- En entrée : `IReadOnlySimFrameComponentBuffers` (positions, alliances).
- En sortie : `InputAction` (buffer `4096` octets) → commandes :
  - `TargetGroundAbility(gameInstance, units, attackPos, abilityGroup)`
  - `TimedTargetGroundAbility(...)` (`commandDelay`)
  - `AICastActiveAbility(gameInstance, entityId, activeAbilityGroups)`
  - `SelectAllAliveCombatUnit(staticGameData, simFrame, armyId)`

## 3. Constantes

| Constante | Valeur |
|---|---:|
| `InputActionMemoryBufferSize` | 4096 |
| `AICastAbilityIntervalSecond` | 5 |

## 4. Réimplémentation

```csharp
public void Init(AIManager aiManager, IGameInstance game, AIType aiType,
                 ClientGlobalConfigDefinition clientConfig, uint armyId)
{
    _aiManager = aiManager;
    _game = game;
    _aiType = aiType;
    _clientConfig = clientConfig;
    _requestedAsArmyId = armyId;
    _joiningStatus = AIStatus.Connecting;
}

private IEnumerator<float> UpdateAI()
{
    while (true)
    {
        // pousser la frame
        AIUpdateSimData(spying: false);
        // lire l'input natif
        AIProgram.GetAIInputAction(aiManager.AIWorld, _requestedAsArmyId,
            _inputActionReaderMemPtr, (uint)_inputActionReadBuffer.Length);
        // décoder et émettre les commandes
        yield return Timing.WaitForOneFrame;
    }
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Init` / `UpdateAI` | prouvé | `0x183B7A0D0` / `0x183B7B3A0` |
| `Host` / `Join` | prouvé | `0x183B7AA30` / `0x183B7AB00` |
| constante buffer 4096 | prouvé | `AIPlayerProcess.cs` |
| commandes | prouvé | signatures |

**État** : complet.

---

## 6. Voir aussi

- [`../12_runtime_aiplayer.md`](../12_runtime_aiplayer.md)
- [`../services/06_runtime_et_lien_natif.md`](../services/06_runtime_et_lien_natif.md)