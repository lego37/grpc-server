# 11 — Scènes et chargement

**Rôle** : dire **ce qui charge les VFX**, dans quelle scène, et dans quel ordre.

Preuves : scènes exportées 2026 (`RGame1v1.unity`, `RGame2v2.unity`,
`RGameTemplate.unity`, `RGamePlane.unity`, `RGamePlaneLarge.unity`,
`RGameManagers.unity`, `RGameMenuScene.unity`),
`RGameInstance.InitSystems` `0x183DE1510`, `AssetMemoryExtension.cs`.

---

## 1. Chaîne de scènes

```text
RGameInit (splash)
  -> RGameManagers (additive)
       ├─ IGameInstance / RGameSingleton
       ├─ UIPoolManager (UIPoolManagerList)
       ├─ VisualEffectManager (dépendance, pas un objet de scène)
       └─ canvas UI
  -> RGameMenuScene (menu)
       ├─ MenuSceneManager
       ├─ Hangar / UnitPreviewRT
       └─ prefabs UI (VFX UI inclus)
  -> scène de map (RGame1v1 / RGame2v2 / ...)
       └─ 173 VisualEffect (décor)
```

## 2. Composants `VisualEffect` par scène

| Scène | `VisualEffect` |
|---|---:|
| `RGame1v1.unity` | 73 |
| `RGame2v2.unity` | 43 |
| `RGameTemplate.unity` | 32 |
| `RGamePlaneLarge.unity` | 17 |
| `RGamePlane.unity` | 8 |
| **total** | **173** |

`RGameManagers` et `RGameMenuScene` ont **0** `VisualEffect` sérialisé : les
VFX de menu sont dans des **prefabs** chargés à la demande, pas dans la scène.

Le composant est `!u!2083052967` (`UnityEngine.VFX.VisualEffect`).

---

## 3. Chargement des VFX de gameplay

### 3.1 Par événement (Addressables)

```text
EventOwnerComponent.RegisterEvents
  -> AssetMemoryExtension.LoadEventCollection(key, armyColors, bucket, onLoaded)
       -> Addressables.LoadAssetAsync<EventConfigAsset>(adresse)
       -> EventConfigAsset.Events (UnitStateEvent[])
       -> EventRunner.RegisterRequirementEvents(...)
```

Le `EventConfigAsset` contient des **références** de prefabs VFX
(`_visualEffects`, `Data.VFX`) ; ces prefabs sont des dépendances de l'adresse,
chargées avec l'asset.

### 3.2 Par unité (prefab + sous-meshes)

```text
AssetMemoryExtension.LoadUnitAsset(unitType, staticGameData, bucket,
                                   unitCosmeticEvents, armyColors, cache, onFinish)
  -> LoadUnitAsset_Internal
       -> prefab d'unité
       -> sous-meshes / matériaux / audio
       -> LoadEventCollections(unitCosmeticEvents, ...)
```

`AssetMemoryExtension` porte aussi :

```csharp
public IntKey<EventCollection>[] unitCosmeticEvents; // +0x18
public static void LoadEventCollection(IntKey<EventCollection> key, CosmeticItem armyColors,
                                       uint bucket, Action<List<GameObject>> onSubmeshLoaded);
public static void LoadEventCollections(IntKey<EventCollection>[] keys, CosmeticItem armyColors,
                                        uint bucket, Action<List<GameObject>> onSubmeshLoaded);
```

### 3.3 `UnitCosmeticEvents` (flatbuffer)

```csharp
public struct UnitCosmeticEvents : IFlatbufferObject
{
    public uint Unit { get; }
    public int EventCollectionKeysLength { get; }
    public uint EventCollectionKeys(int j);
    public uint[] GetEventCollectionKeysArray();
}
```

Le serveur envoie, par unité, la liste des `EventCollection` (cosmétiques
équipés) ; le client charge les `EventConfigAsset` correspondants.

---

## 4. Les trois chemins de rendu

| Chemin | Chargement | Scène |
|---|---|---|
| `VisualEffectManager` (one-shot/local) | pool runtime, prefab déjà chargé | partie |
| `InstancedVFXSystem` (GPU) | `RootedVFXSignal` → pool | partie |
| `TracerSystem` | `TracerEvent` → `ObjectPool` | partie |
| VFX UI | prefab UI (Addressables) | menu |
| Décor | sérialisé dans la scène de map | map |

---

## 5. Ordre résumé

```text
[1] RGameManagers : dépendances (pool, managers, event manager)
[2] RGameMenuScene : prefabs UI, VFX UI
[3] map : 173 VisualEffect de décor
[4] GameCreated : EventOwnerComponent.RegisterEvents (Addressables)
[5] presentation : VisualEffectManager / InstancedVFXSystem / TracerSystem
```

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| chercher les VFX de partie dans `RGameMenuScene` | ils sont dans les scènes de map |
| `RGameManagers` contient des VFX | 0 `VisualEffect` sérialisé |
| le décor de map est un prefab | il est sérialisé dans la scène |
| un VFX d'événement est dans la scène | il est dans un `EventConfigAsset` |
| charger les `EventConfigAsset` au boot | ils sont chargés par unité |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\Documentation\..'
python -u -c "import os;b=r'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets';[print(n,t.count('!u!2083052967')) for dp,dn,fn in os.walk(b) for n in fn if n.endswith('.unity') for t in [open(os.path.join(dp,n),encoding='utf-8-sig',errors='replace').read()] if t.count('!u!2083052967')]"
```

Attendu : `RGame1v1` 73, `RGame2v2` 43, `RGameTemplate` 32,
`RGamePlaneLarge` 17, `RGamePlane` 8.

Voir aussi : [10_assets_et_addressables.md](10_assets_et_addressables.md),
[`../HDRP/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md).