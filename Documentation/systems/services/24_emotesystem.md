# 24 — `EmoteSystem`

**Identité** : `Uncapped.Systems.EmoteSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/EmoteSystem.cs`.
**Niveau** : **prouvé** (contrat) + renvoi.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C220E0`, `Reset` `0x183C22FD0`,
`TriggerEmote` `0x183C22D20`, `OnFrameUpdated` `0x183C22AB0`,
`OnGameCreated` `0x183C22820`.

**État** : **complet** — détail dans
[`../../vfx/07_decals_sprays_et_emotes.md`](../../vfx/07_decals_sprays_et_emotes.md)
et [`../../cosmetiques/08_emotes_et_sprays.md`](../../cosmetiques/08_emotes_et_sprays.md).

---

## 1. Rôle et frontière

Il reçoit les `EmoteSignal`, résout l'emote cosmétique de l'armée et l'affiche
via `UIEmoteDisplay`.

Il **possède** : `_armyEmoteStates`, `_emoteDisplay`.
Il **ne possède pas** : le chargement des assets (`CosmeticEmoteAssetReference`),
l'UI (`UIEmoteDisplay`, `EmoteDisplayVM`).

---

## 2. Cartographie (contrat système)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_clientConfig` | `ClientGlobalConfigDefinition` |
| `+0x18` | `_simulation` | `Simulation` |
| `+0x20` | `_gameServer` | `GameServerIntegration` |
| `+0x28` | `_emoteDisplay` | `UIEmoteDisplay` |
| `+0x30` | `_armyEmoteStates` | `ArmyEmoteState[]` |

---

## 3. Flux d'exécution

```text
EmoteSystem(deps):
    _clientConfig  = deps.ClientGlobalConfig
    _simulation    = deps.Simulation
    _gameServer    = deps.ServiceManager.GameServer
    _emoteDisplay  = deps.GameUIRoot.UIEmoteDisplay
    _simulation.GameCreatedEvent     += OnGameCreated
    _simulation.FrameUpdatedEvent    += OnFrameUpdated
    subscribe EmoteSignal / RegisterEmoteSignal / UnregisterEmoteSignal
```

`TriggerEmote(signal)` résout l'asset et appelle `UIEmoteDisplay.Show(...)` ;
`OnFrameUpdated` borne la durée des emotes par indices de frame.

`Reset` vide les états d'armée.

---

## 4. Dépendances

`Simulation`, `GameServerIntegration`, `UIEmoteDisplay`,
`CosmeticEmoteAssetReference`, `ArmyEmoteState`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer l'affichage | `UIEmoteDisplay` / `EmoteDisplayVM` |
| changer la durée | `ArmyEmoteState.LastEmoteStartFrame/EndFrame` |
| ajouter une emote | asset cosmétique + `CosmeticEmoteAssetReference` |

---

## 6. Contraintes

- **Réseau** : l'emote vient d'un ordre joueur (`GameServerIntegration`).
- **Par armée** : `_armyEmoteStates[armyId]` ; un `armyId` invalide est ignoré.
- **UI** : dépend de `UIEmoteDisplay` monté.

---

## 7. Exemples techniques

Voir [`../../vfx/07`](../../vfx/07_decals_sprays_et_emotes.md) §3.

---

## 8. Recettes

Voir [`../../vfx/13_recettes.md`](../../vfx/13_recettes.md) §6.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `TriggerEmote` actif | prouvé | `0x183C22D20` |
| état par armée | prouvé | champ `+0x30` |
| `Reset` vide | prouvé | `0x183C22FD0` |

**État** : complet (contrat) ; détail dans `vfx/07`.