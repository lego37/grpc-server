# 25 — `SpraySystem`

**Identité** : `Uncapped.Systems.SpraySystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/SpraySystem.cs`.
**Niveau** : **prouvé** (contrat) + renvoi.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C4D230`, `Reset` `0x183C4E6A0`,
`OnSpray` `0x183C4DDC0`, `GetSprayTemplate` `0x183C4D8F0`,
`Simulation_GameCreated` `0x183C4D540`.

**État** : **complet** — détail dans
[`../../vfx/07_decals_sprays_et_emotes.md`](../../vfx/07_decals_sprays_et_emotes.md).

---

## 1. Rôle et frontière

Il instancie les **sprays** (décalques cosmétiques au sol), les fait fondre et
les libère, avec une limite par joueur.

Il **possède** : `_gameObjectPool`, `_cosmeticArmySpray`,
`_existingSprays` (files par armée), `_settings`.
Il **ne possède pas** : le prefab de spray (`GetSprayTemplate`), le fondu
(`SprayFadeController`), l'input (`SprayGroundCaster`).

---

## 2. Cartographie (contrat système)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_clientConfig` | `ClientGlobalConfigDefinition` |
| `+0x18` | `_gameObjectPool` | `IGameObjectPool` |
| `+0x20` | `_simulation` | `Simulation` |
| `+0x28` | `_settings` | `SpraySystemSettings` |
| `+0x30` | `_cosmeticArmySpray` | `SparseDataSet<GameObject>` |
| `+0x38` | `_existingSprays` | `Queue<SprayFadeController>[]` |

`SpraySystemSettings` : `MaxConcurrentSprayPerPlayer`, `SprayRadius`.

---

## 3. Flux d'exécution

```text
SpraySystem(deps):
    _clientConfig  = deps.ClientGlobalConfig
    _gameObjectPool = deps.GameObjectPool
    _simulation    = deps.Simulation
    _settings      = deps.GlobalConfig.SpraySystemSettings
    _simulation.GameCreatedEvent += Simulation_GameCreated
    subscribe SpraySignal -> OnSpray
```

`OnSpray` :

```text
player = sim.GetPlayer(armyId)
si invalide: LogWarning
template = GetSprayTemplate(player)
obj = pool.Take(template)
obj.transform.SetPositionAndRotation(signal.Position, rotation)   // rotation non portée par le signal
fade = obj.GetComponent<SprayFadeController>()
fade.ScheduleFadeAndRelease(obj, () => pool.Release(obj))
_existingSprays[armyId].Enqueue(fade)
si file > MaxConcurrentSprayPerPlayer: Dequeue().RemoveImmediately()
```

`Reset` vide les files et libère les objets actifs.

---

## 4. Dépendances

`Simulation`, `IGameObjectPool`, `SprayFadeController`, `SpraySystemSettings`,
`SpraySignal`, `SprayGroundCaster`/`SprayMapCommand` (input).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer la limite | `MaxConcurrentSprayPerPlayer` |
| changer le rayon | `SprayRadius` |
| changer le fondu | `SprayFadeController` |
| ajouter un spray | cosmétique + `GetSprayTemplate` |

---

## 6. Contraintes

- **Prefab obligatoire avec `SprayFadeController`** : sinon warning et pas de
  libération.
- **Limite par joueur** : le plus ancien est retiré.
- **Pool** : `Release` est passé en callback au fade.

---

## 7. Exemples techniques

Voir [`../../vfx/07`](../../vfx/07_decals_sprays_et_emotes.md) §2.

---

## 8. Recettes

Voir [`../../vfx/13_recettes.md`](../../vfx/13_recettes.md) §5.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `OnSpray` actif | prouvé | `0x183C4DDC0` |
| limite par joueur | prouvé | settings + file |
| `Reset` libère | prouvé | `0x183C4E6A0` |

**État** : complet (contrat) ; détail dans `vfx/07`.