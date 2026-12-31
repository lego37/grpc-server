# 22 — `InstancedVFXSystem`

**Identité** : `Uncapped.Systems.InstancedVFXSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/InstancedVFXSystem.cs`.
**Niveau** : **prouvé** (contrat) + renvoi.

**Interfaces** : `IGameplaySystem`, `ILateUpdateGameSystem`.

**Adresses** : constructeur `0x183C28130`, `LateUpdate` `0x183C2AA70`,
`Reset` `0x183C29010`, `OnRootedVFXEvent` `0x183C2CD70`,
`OnLooseVFXEvent` `0x183C2CED0`, `OnPrewarmVFXEvent` `0x183C2CFB0`,
`ExecuteRootedVFXSignal` `0x183C29BF0`, `GetEffectInstance` `0x183C2CFD0`.

**État** : **complet** — détail dans
[`../../vfx/05_instanced_vfx_et_binders.md`](../../vfx/05_instanced_vfx_et_binders.md)
et [`../../vfx/fonctions/03_instanced_vfx.md`](../../vfx/fonctions/03_instanced_vfx.md).

---

## 1. Rôle et frontière

Il joue N émetteurs avec **un seul `VisualEffect`** grâce à des
`GraphicsBuffer` (positions/directions) et des binders HDRP.

Il **possède** : `_instancedEffectsMap`, `_bindings`, `_endpointBindings`,
les listes de signaux, `EffectInstance`.
Il **ne possède pas** : le choix des VFX (assets), les binders (prefabs).

---

## 2. Cartographie (contrat système)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_presentationTime` | `IPresentationTime` |
| `+0x18` | `_simulation` | `Simulation` |
| `+0x20` | `_visualEffectPool` | `IVisualEffectPool` |
| `+0x28` | `_eventHandlerManager` | `EventHandleManager` |
| `+0x30` | `_presentationBuffers` | `PresentationComponentBuffers` |
| `+0x38` | `_looseSignals` | `List<LooseVFXSignal>` |
| `+0x40` | `_rootedSignals` | `List<RootedVFXSignal>` |
| `+0x48` | `_delayedRootSignals` | `List<(RootedVFXSignal, DelayedVFXData)>` |
| `+0x50` | `_activeClearSignals` | `List<ClearRootedVFXSignal>` |
| `+0x60` | `_instancedEffectsMap` | `Dictionary<VisualEffect, EffectInstance>` |
| `+0x68` | `_attachIDGenerators` | `List<EffectAttachBinding>` |
| `+0x70` | `_endpointAttachIDGenerators` | `List<EffectEndpointAttachBinding>` |
| `+0x78` | `_dirtyTimeScale` | `bool` |
| `+0x80` | `_bindings` | `List<ActiveBinding>` |
| `+0x88` | `_endpointBindings` | `List<ActiveEndpointBinding>` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C28130`

```text
InstancedVFXSystem(deps):
    _presentationTime = deps.PresentationTime
    _simulation       = deps.Simulation
    _visualEffectPool = deps.VisualEffectPool
    _eventHandlerManager = deps.EventHandleManager
    _presentationBuffers = deps.PresentationComponentBuffers
    subscribe RootedVFXSignal / LooseVFXSignal / PrewarmVFXSignal /
              ClearRootedVFXSignal / GameSpeedChangedSignal
```

### 3.2 `LateUpdate` — `0x183C2AA70`

```text
UpdateVFXPlayRate()
pour chaque delayedRootSignal: ExecuteRootedVFXSignal(signal, delay)
pour chaque RootedVFXSignal:   ExecuteRootedVFXSignal(signal, null)
pour chaque LooseVFXSignal:    SetFloat/SetInt/Play(VFXEventAttribute)
mettre à jour les binders (SetPositionDirectionFade / SetEndpoint / SetInvalid)
```

### 3.3 `Reset` — `0x183C29010`

Vide les listes de signaux et libère les instances actives
(`_instancedEffectsMap`).

---

## 4. Dépendances

`IVisualEffectPool`, `EventHandleManager`, `PresentationComponentBuffers`,
`Simulation`, `VFXAttachBinder`, `VFXEndpointAttachBinder`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| émettre un VFX instancié | `RootedVFXSignal` / `LooseVFXSignal` |
| préchauffer | `PrewarmVFXSignal` |
| nettoyer | `ClearRootedVFXSignal` |
| changer la cadence | `GameSpeedChangedSignal` |

---

## 6. Contraintes

- **Buffer** : `VFXAttachBinder` doit être dimensionné au nombre d'instances ;
  `SetInvalid` obligatoire.
- **Pool** : `_visualEffectPool` doit être fourni avant la première frame.
- **Threading** : `LateUpdate` sur le thread principal.

---

## 7. Exemples techniques

Voir [`../../vfx/05`](../../vfx/05_instanced_vfx_et_binders.md) §8.

---

## 8. Recettes

Voir [`../../vfx/13_recettes.md`](../../vfx/13_recettes.md) §3.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 5 signaux | prouvé | constructeur |
| `LateUpdate` actif | prouvé | `0x183C2AA70` |
| `Reset` vide et libère | prouvé | `0x183C29010` |

**État** : complet (contrat) ; détail dans `vfx/05`.