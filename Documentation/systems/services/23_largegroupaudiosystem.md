# 23 — `LargeGroupAudioSystem`

**Identité** : `Uncapped.Systems.LargeGroupAudioSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/LargeGroupAudioSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`,
`ILateUpdateGameSystem` (mais `LateUpdate` est **vide**).

**Adresses** : constructeur `0x183C2EB60`, `Update` `0x183C2FFE0`,
`LateUpdate` `0x186AF170` (**vide**), `Reset` `0x183C30380`,
`ContributeAudioAtPosition` `0x183C2F0A0`,
`Finalize` `0x183C2F3A0`,
`CreateSectorAudioOwnerInstance` `0x183C2FDF0`,
`DrawDebug` (Conditional).

**État** : **complet**.

---

## 1. Rôle et frontière

Il regroupe l'**audio de grands groupes** : au lieu de jouer un son par unité,
il calcule un point audio par **secteur directionnel** et par élément
(`LargeGroupAudioElement`), avec un volume cible.

Il **possède** : `_situationActiveAudio`
(`Dictionary<LargeGroupAudioElement, List<SectorAudioOwner>>`),
`_templateGO`, les `SectorAudioOwner`.
Il **ne possède pas** : les sources audio (`AudioSourceManager`), la table
(`LargeGroupAudioTable`, Addressables).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_dirSectorQuery` | `IDirectionalSectorQuery` |
| `+0x18` | `_largeGroupAudioTable` | `LargeGroupAudioTable` |
| `+0x20` | `_audioSourceManager` | `AudioSourceManager` |
| `+0x28` | `_deps` | `IGameDependenciesProvider` |
| `+0x30` | `_gameObjectPool` | `IGameObjectPool` |
| `+0x38` | `_presentationTime` | `IPresentationTime` |
| `+0x40` | `_simulation` | `Simulation` |
| `+0x48` | `_situationActiveAudio` | `Dictionary<LargeGroupAudioElement, List<SectorAudioOwner>>` |
| `+0x50` | `_templateGO` | `GameObject` |

Types : `LargeGroupAudioElement`, `SectorAudioOwner`, `SectorAudioData`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C2EB60`

```text
LargeGroupAudioSystem(deps):
    _dirSectorQuery      = deps.DirectionalSectorQuery
    _audioSourceManager  = deps.AudioSourceManager
    _deps                = deps
    _gameObjectPool      = deps.GameObjectPool
    _presentationTime    = deps.PresentationTime
    _simulation          = deps.Simulation
    _situationActiveAudio = new Dictionary<...>()
    _templateGO = new GameObject("AudioSector")        // template runtime
    AsyncAssetTables.Load<LargeGroupAudioTable>(handle => _largeGroupAudioTable = handle.Result)
```

**Preuves** : `GameObject("AudioSector")`, `AsyncAssetTables`,
`Action<AsyncOperationHandle<LargeGroupAudioTable>>`.

### 3.2 `Update` — `0x183C2FFE0`

```text
Update():
    pour chaque (element, owners) de _situationActiveAudio:
        dataPoints.Clear()
        pour chaque secteur (via _dirSectorQuery):
            ContributeAudioAtPosition(count, sectorCenter, element, dataPoints)
        Finalize(element, dataPoints)
```

`ContributeAudioAtPosition` (`0x183C2F0A0`) agrège les positions et volumes par
secteur dans `SectorAudioData`.

`Finalize` (`0x183C2F3A0`) :

```text
Finalize(element, dataPoints):
    pour chaque point:
        si aucun owner actif: CreateSectorAudioOwnerInstance(element)
        owner.ProcessUpdate(_presentationTime, data, volume)   // 0x183C32730
    si (!owner.AnyActiveSound())                             // 0x183CB5E10
        owner.Release()                                      // 0x183C32C70
```

`CreateSectorAudioOwnerInstance` (`0x183C2FDF0`) instancie un `SectorAudioOwner`
depuis `_gameObjectPool` et l'initialise avec `element`.

### 3.3 `LateUpdate`

`0x186AF170` : **vide**. Tout le travail est en `Update`.

### 3.4 `Reset` — `0x183C30380`

Libère les `SectorAudioOwner` et vide `_situationActiveAudio`.

---

## 4. Dépendances

`IDirectionalSectorQuery` (secteurs), `AudioSourceManager`,
`LargeGroupAudioTable` (Addressables), `IGameObjectPool`, `Simulation`,
`IPresentationTime`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le regroupement | `LargeGroupAudioTable` + `IDirectionalSectorQuery` |
| changer le volume | `SectorAudioData.Volume` |
| ajouter un élément | nouvelle entrée `LargeGroupAudioElement` |
| instrumenter | `DrawDebug` (dev) |

---

## 6. Contraintes

- **Table asynchrone** : tant que `_largeGroupAudioTable` est null, `Update` ne
  peut rien jouer.
- **Secteurs** : dépend de `DirectionalSectorSystem` ; sans secteurs, un seul
  point audio.
- **Pool** : `SectorAudioOwner` est poolé ; `Release()` obligatoire.
- **LateUpdate vide** : un patch qui n'appelle que `LateUpdate` ne fait rien.

---

## 7. Exemples techniques

Voir `SectorAudioOwner.ProcessUpdate(IPresentationTime, SectorAudioData, float)`
(`0x183C32730`) et `AnyActiveSound()` (`0x183CB5E10`).

---

## 8. Recettes

**Observer** : déplacer une armée de 200 unités ; le son reste continu et
localisé (un point par secteur).

**Reproduire** : regrouper par secteur, agréger volume/position, créer un owner
par point, libérer quand silencieux.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `LateUpdate` vide | prouvé | `0x186AF170` |
| `Update` fait tout | prouvé | `0x183C2FFE0` |
| table Addressables | prouvé | `AsyncAssetTables` + handle |
| template `AudioSector` | prouvé | chaîne `"AudioSector"` |

**État** : complet.