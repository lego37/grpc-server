# 28 — `DeathSpawnPrefabSystem`

**Identité** : `Uncapped.Systems.DeathSpawnPrefabSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/DeathSpawnPrefabSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`.

**Adresses** : constructeur `0x183C17480`, `Update` `0x183C184E0`,
`Reset` `0x183C19AF0`, `OnSpawnPrefabSignal` (`SpawnPrefabSignal`),
`TransferAnimationPose`, `GetTurretMaps`, `FillTurretMap`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il gère les **prefabs de mort** : débris, ragdolls, pièces détachées. Il
instancie depuis `IGameObjectPool`, transfère la pose d'animation et la vélocité,
puis libère après un délai.

Il **possède** : `_pendingSpawns`, `_pendingRelease`, `_turretMaps`.
Il **ne possède pas** : la décision de mort (simulation), les prefabs
(`DeathPrefabComponent`), le pool.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_dependencies` | `IGameDependenciesProvider` |
| `+0x18` | `_objectPool` | `IGameObjectPool` |
| `+0x20` | `_pendingSpawns` | `List<SpawnPrefabSignal>` |
| `+0x28` | `_pendingRelease` | `List<PendingReleaseData>` |
| `+0x30` | `_turretMaps` | `Dictionary<uint, TurretMaps>` |

`PendingReleaseData` :

```csharp
public struct PendingReleaseData
{
    public float ReleaseTime;            // +0x00
    public PoolObject<GameObject> ToRelease; // +0x08
    public float PendingRagdollTime;     // +0x18
    public Vector3? TransferredVelocity; // +0x1C
    public Vector3? TransferredTorque;   // +0x2C
    public DeathPrefabComponent DeathPrefabComponent; // +0x40
}
```

`TurretMaps` : `HorizontalTurretMap`, `VerticalTurretMap`
(`ValueTuple<int,int>[]`) pour rattacher les tourelles du ragdoll.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C17480`

```text
DeathSpawnPrefabSystem(deps):
    _dependencies = deps
    _objectPool   = deps.GameObjectPool
    _pendingSpawns  = new List<SpawnPrefabSignal>()
    _pendingRelease = new List<PendingReleaseData>()
    _turretMaps     = new Dictionary<uint, TurretMaps>()
    subscribe SpawnPrefabSignal -> OnSpawnPrefabSignal
```

### 3.2 `Update` — `0x183C184E0`

```text
Update():
    // 1. spawns en attente
    pour chaque signal de _pendingSpawns:
        prefab = signal.Prefab
        obj = _objectPool.Take(prefab)
        placer/orienter
        TransferAnimationPose(owner, deathPrefabComponent)   // pose au moment de la mort
        maps = GetTurretMaps(owner, component, aiming)       // mapping tourelles
        _pendingRelease.Add(new PendingReleaseData {
            ReleaseTime = now + component.Lifetime,
            ToRelease = obj,
            TransferredVelocity = ...,
            TransferredTorque = ...,
            DeathPrefabComponent = component,
        })
    _pendingSpawns.Clear()

    // 2. libérations
    pour chaque PendingReleaseData:
        si now >= ReleaseTime:
            ragdoll velocity/torque appliqués
            _objectPool.Release(ToRelease)
```

`TransferAnimationPose` copie la pose du `SkinnedMeshRenderer` source vers le
prefab de mort (les `FillTurretMap` associent chaque tourelle visuelle à son
os).

### 3.3 `Reset` — `0x183C19AF0`

Libère tous les `_pendingRelease`, vide `_pendingSpawns` et `_turretMaps`.

---

## 4. Dépendances

`IGameObjectPool`, `DeathPrefabComponent`, `AimingRotationComponent`,
`SkinnedMeshRenderer`, `Rigidbody` (vélocité/torque), `SpawnPrefabSignal`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le prefab de mort | `DeathPrefabComponent` |
| changer la durée | `DeathPrefabComponent.Lifetime` |
| changer la physique | `TransferredVelocity` / `TransferredTorque` |
| envoyer un spawn | `SpawnPrefabSignal` |

---

## 6. Contraintes

- **Pool** : `ToRelease` doit être rendu, sinon fuite.
- **Pose** : `TransferAnimationPose` dépend des `SkinnedMeshRenderer` ; un
  prefab sans skin garde la pose par défaut.
- **Tourelles** : `_turretMaps` par entité ; une entité réutilisée doit être
  ré-enregistrée.
- **`Update` obligatoire** : sans lui, rien n'est instancié ni libéré.

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new SpawnPrefabSignal {
    EventConfig = deathSpawnPrefabEventConfig,   // DeathSpawnPrefabEventConfig
    EventOwner  = unit,
    Velocity    = new Vector3(0, 2, 0),
});
```

---

## 8. Recettes

**Observer** : tuer une unité avec `DeathPrefabComponent` → débris, puis
disparition après `Lifetime`.

**Reproduire** : pool.Take, copie de pose, application de vélocité, release
différé.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| pool + libération différée | prouvé | champs + `Update` |
| transfert de pose | prouvé | `TransferAnimationPose` |
| maps de tourelles | prouvé | `FillTurretMap` |
| vélocité / torque | prouvé (champs) | `TransferredVelocity`/`TransferredTorque` stockés puis appliqués au rigidbody ; valeurs runtime |

**État** : complet.