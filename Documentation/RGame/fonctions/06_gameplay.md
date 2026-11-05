# Gameplay — `RGameInstance`, unités, caméra, FOW, sélection, IA

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.

---

## 1. Rôle et frontière

- `RGameInstance` : instance de partie ; possède et fait tourner les **30
  systèmes** de présentation (unités, VFX, sons, labels, sélection).
- `UnitManager` : crée/actualise/détruit les `Unit` à partir des frames de
  simulation.
- `CameraController`, `CommandPanel`, `UnitSelector` : caméra, HUD d'ordres,
  sélection.
- `FogOfWarManager` : brouillard de guerre (overlay et volumétrique).
- `AIManager` : pilote `aiprogram.dll` côté client.

Aucun de ces systèmes ne possède la simulation : ils **lisent** les frames
(`ISimFrameCollection`) et publient des événements.

---

## 2. `RGameInstance`

### 2.1 `Init(UnitManager, Simulation, ServiceManager)` — `0x3DE1390`

Stocke les trois dépendances.

### 2.2 `InitSystems(IGameDependenciesProvider)` — `0x3DE1510`

Construit et enregistre, **dans cet ordre** :

| # | Système | Constructeur |
|---:|---|---|
| 1 | `DirectionalSectorSystem` | `0x3C1AB10` |
| 2 | `RepresentativeSystem` | `0x3C46190` |
| 3 | `MapSystem` | `0x3C36540` |
| 4 | `FundSystem` | `0x3C252C0` |
| 5 | `SpawnWorkerSystem` | `0x3C4B8E0` |
| 6 | `ExpansionCreatedSystem` | `0x3C235A0` |
| 7 | `ActivationSystem` | `0x3C11B40` |
| 8 | `HealthSystem` | `0x3C25D30` |
| 9 | `UnitFadeSystem` | `0x3C51CC0` |
| 10 | `TechSystem` | `0x3C4EB40` |
| 11 | `SelectionCircleSystem` | `0x3C49CA0` |
| 12 | `KillStreakSystem` | `0x3C2DB70` |
| 13 | `UnitInterpolationSystem` | `0x3C53100` |
| 14 | `TimeSystem` | `0x3C50E90` |
| 15 | `TimelineSystem` | `0x3C50350` |
| 16 | `RangePreviewSystem` | `0x3C40940` |
| 17 | `BalanceOfPowerSystem` | `0x3C12B30` |
| 18 | `CapacitySystem` | `0x3C13910` |
| 19 | `TracerSystem` | `0x3C5E090` |
| 20 | `LightSystem` | `0x3C35650` |
| 21 | `InstancedVFXSystem` | `0x3C28130` |
| 22 | `LargeGroupAudioSystem` | `0x3C2EB60` |
| 23 | `EmoteSystem` | `0x3C220E0` |
| 24 | `SpraySystem` | `0x3C4D230` |
| 25 | `ConditionStatsTrackingSystem` | `0x3C140D0` |
| 26 | `LightLimiterSystem` | `0x3C32DE0` |
| 27 | `DeathSpawnPrefabSystem` | `0x3C17480` |
| 28 | `DynamicResolutionSystem` | `0x3C21970` |
| 29 | `PresentationLabelsSystem` | `0x3C39DA0` |
| 30 | `FrameRateLimiterSystem` | `0x3C248B0` |

> Ces systèmes sont **de présentation** (pas la simulation `Simulation.dll`).
> L'`Init` reçoit `IGameDependenciesProvider` : ils lisent tous le même contexte.

### 2.3 `ProcessUpdate()` — `0x3DE3A20`

```text
ProcessUpdate():
  Simulation.PresentAvailableSimFrame()      # 0x3E65C70
  JobHandle.ScheduleBatchedJobs()            # 0x18501C230 (jobs Unity)
```

### 2.4 `ProcessLateUpdate()` — `0x3DE3CC0`

```text
ProcessLateUpdate(): UpdateSelectionAndPreviewCircleVisuals()   # 0x3C4A970
```

### 2.5 `ResetSystems(ResetMode)` — `0x3DE2810`

```text
ResetSystems(mode): unitManager.Reset()      # 0x3C05BC0
```

### 2.6 `HandleApplicationQuit()` — `0x3DE2C00`

Libère les systèmes et les assets joueur.

---

## 3. `UnitManager`

### 3.1 `Init(UnitPresentationFactory, Simulation, StaticGameData, IGameDependenciesProvider)` — `0x3C05790`

Stocke les dépendances (fabrique de présentation, simulation, données
statiques).

### 3.2 `ProcessSimulationUpdate(IReadOnlySimFrameCollection)` — `0x3C08010`

Cœur de la mise à jour des unités à partir d'une frame :

```text
ProcessSimulationUpdate(frames):
  Clear(...) x4
  units = frames.GetComponentBuffers(...).AsSpan()
  pour chaque unité de la frame :
      unit.SimFrameUpdate(prevBuffers, curBuffers)      # 0x3C110D50
      if unit.état == nouveau: unitSet.Add(unit)        # 0x3C6C280
  IntersectWith(idsVivants)                             # 0x3B7830F0 : retire les morts
  pour les nouvelles unités :
      player = Simulation.GetSimPlayerByArmyId(armyId)  # 0x3E5EF50
      unit = Unit.TakeForSim(handle, buffers)           # 0x3BE89A0
      unit.Initialize(entityConfig)                     # 0x3BFB780
      LoadUnit(unitType, deck, armyId)                  # 0x3C07780
      LoadEventCollection(...)                          # 0x3B1D940 (fatality/cosmétiques)
  ProcessHits(hitEvents)                                # 0x3C06000
  ReleaseFromSim(deadSet)                               # 0x3C079F0
  FrameUpdatedEventArgs(frames, unitSet) triggered      # 0x180964010
  TriggerStateEvents(nullableOldState, newState, bool)  # 0x3BD60F0
```

Points clés :
- **`TakeForSim`** : crée un `Unit` managé depuis un handle natif.
- **`ReleaseFromSim`** : détruit les unités absentes.
- **`Initialize(EntityConfig)`** : configure le visuel (modèle, taille).
- **`TriggerStateEvents`** : émet les transitions d'état (`EntityState`).
- Les cosmétiques (fatality, couleurs) sont résolus par `FindFatalityAssets`
  (`0x3DA4C80`).

### 3.3 `ProcessHits(...)` — `0x3C06000`

Traite les événements d'impact (`HitByEventData`).

### 3.4 `Reset()` — `0x3C05BC0`

Vide les unités.

---

## 4. `FogOfWarManager`

### 4.1 `Init(Simulation, UnitManager, MapManager, SignalRouter, PresentationComponentBuffers)` — `0x3D9E680`

```text
Init(...):
  si compute shader de visibilité absent:
      LogError("Visibility compute shader missing on FogOfWarManager")
  Simulation.GameCreatedEvent   += ...
  Simulation.GameCompletedEvent += ...
  Simulation.SimulationShutdownEvent += ...
  UnitManager.UnitsInitialized  += ...
  UnitManager.UnitsReleased     += ...
  UseOverlayFog     = VariableRegister.Instance.<option>
  UseVolumetricFog  = VariableRegister.Instance.<option>
```

### 4.2 `TrackUnits(IReadOnlyUnitSet, IReadOnlySimFrameComponentBuffers, uint)` — `0x3D9EF80`

```text
TrackUnits(units, buffers, armyId):
  pour chaque unité ennemie:
      cfg = StaticGameData.GetEntityConfig(unitType)       # 0x3E720B0
      xf  = transform.GetTransformByLabel(label, true)     # 0x180891420
      CaptureEnemyUnitData(pos, nullablePos)               # 0x3D9F640
```

### 4.3 `RenderVisibilityMask()` — `0x3DA0BA0`

```text
RenderVisibilityMask():
  pour chaque unité amie:
      idx = labelIndex.GetIndex(id)                        # 0x183782430
      CaptureFriendlyUnitData(pos, radius)                 # 0x3D9F5B0
  dispatch du compute shader
```

### 4.4 `ProcessUpdate()` — `0x3DA0B00` (coroutine)

```text
ProcessUpdate():  # chaque frame
  TrackUnits(...) ; RenderVisibilityMask() ; CompileVisibilityTextures()
```

### 4.5 `CompileVisibilityTextures()` / `CompileFogOfWarMinimapTexture()` — `0x3DA1170` / `0x3DA12A0`

Convertissent la visibilité en textures (écran + minimap).

---

## 5. `CameraController`

| Méthode | RVA | Comportement |
|---|---:|---|
| `Init(CadenceManager, SignalRouter, ServiceManager, UnitManager, MapManager, ClientGlobalConfigDefinition, CameraController, IGameSettingController)` | `0x3E63BF0`? | non — voir `Simulation.Init` ; le vrai `CameraController.Init` est appelé en ligne. |
| `ProcessUpdate()` | `0x3E9F020` | met à jour la caméra (position, zoom) selon les entrées et les indices de custom passes. |
| `OnApplicationFocus(bool)` | `0x3E9F070` | suspend/reprend. |

`CameraController` détient `ICameraControllerModifier _cameraModifier` (`0xA8`).
Les indices de passes (0–5) sont codés en dur (voir
[`../../HDRP/06_hdrp_et_rendu.md`](../../HDRP/06_hdrp_et_rendu.md)).

---

## 6. `UnitSelector`

### 6.1 `Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox)` — `0x3BECBB0`

```text
Init(...):
  Simulation.FrameUpdatedEvent        += ...
  Simulation.GameCreatedEvent         += ...
  Simulation.GamePresentationStartedEvent += ...
  Simulation.SimulationShutdownEvent  += ...
  Simulation.GameCompletedEvent       += ...
  selectedFriendly = new UnitSelectionSet(staticData, frames)   # 0x3C63A70 ×3
  selectedEnemy    = new UnitSelectionSet(...)
  selectedNeutral  = new UnitSelectionSet(...)
  selectionHelper  = new SelectionChangeHelper(this)            # 0x3BF91C0
  abilityCasterFactory = new AbilityCasterFactory(...)          # 0x3B79D780
  contextualCaster = new ContextualAbilityCaster(...)           # 0x3B7A1890
  GetAbilityCaster(AbilityGroup)
```

### 6.2 `ProcessClickSelect()` — `0x3BF4A60`

```text
ProcessClickSelect():
  if HitTestFriendlyUnits(mousePos, out unit):     # 0x3BF6080
      if HasMouseMovedOnlySlightly(mousePos, ...): # 0x3BF4900
          HandleAsSingleClick(...)                 # 0x3BF8C30
      else:
          HandleAsDoubleClick(...)                 # 0x3BF8E40
```

### 6.3 Autres

| Méthode | RVA | Comportement |
|---|---:|---|
| `UpdateProcess()` | `0x3BF12A0` | boucle d'entrée. |
| `UpdatePreviewSelection()` | `0x3BF1340` | aperçu. |
| `UpdateDragBoxSelection()` | `0x3BF27B0` | sélection au rectangle. |
| `ProcessActiveAbilityCast_Pointer` | `0x3BF4000` | lancement de sort. |
| `ProcessContextualRightClick_Pointer` | `0x3BF5080` | ordre contextuel. |
| `SelectAllOnScreenUnitsOfType` | `0x3BF4500` | double-clic type. |

---

## 7. `CommandPanel`

| Méthode | RVA | Comportement |
|---|---:|---|
| `Initialize()` | `0x3B3D450` | `RefreshPlayer(player)` (`0x3B402B0`) puis `UpdateAbilityButtons()`. |
| `ProcessUpdate()` | `0x3B406D0` | coroutine de rafraîchissement. |
| `UpdateAbilityButtons()` | `0x3B40C10` | reconstruit les boutons de sorts. |
| `UpdateAbilityButton(...)` | `0x3B41120` | met à jour un bouton. |

---

## 8. `AIManager`

| Méthode | RVA | Comportement |
|---|---:|---|
| `Init(IGameDependenciesProvider, IMenuDependenciesProvider, ClientGlobalConfigDefinition, GlobalConfigDefinition, MapManager)` | `0x3B96D60` | `Clear(...)` + `new SimFrameComponentBuffers(n)`. |
| `InitForGame(Simulation, ServiceManager)` | `0x3B97090` | prépare l'IA pour la partie. |
| `ProcessUpdate()` | `0x3B9A590` | `AIUpdateSimData()` (`0x3B97450`) puis `Clear(...)`. |
| `UpdateLabelBufferFromSim()` | `0x3B972B0` | labels IA. |
| `DestroyAI` / `DestroyAllAI` | `0x3B99E70` / `0x3B9A060` | destruction. |
| `HandleApplicationQuit()` | `0x3B9A2F0` | arrêt. |

`AIUpdateSimData` pousse l'observation vers `aiprogram.dll` via
`AIUpdateSimFrame`, puis `GetAIInputAction` récupère les commandes (voir
[`../../IA_Navigation_Collisions/fonctions/13_ai_native.md`](../../IA_Navigation_Collisions/fonctions/13_ai_native.md)).

---

## 9. Dépendances

| Système | Dépend de |
|---|---|
| `RGameInstance` | `Simulation`, `UnitManager`, `ServiceManager`, 30 systèmes |
| `UnitManager` | `Simulation` (frames), `StaticGameData`, `UnitPresentationFactory` |
| `FogOfWarManager` | `Simulation`, `UnitManager`, `MapManager`, compute shader |
| `UnitSelector` | `Simulation` (frames/événements), `AbilityCasterFactory` |
| `AIManager` | `aiprogram.dll`, `Simulation` |

---

## 10. Points d'entrée

- **Ajouter un système de présentation** : l'insérer dans `InitSystems`
  (`0x3DE1510`) — l'ordre = ordre d'exécution.
- **Changer la sélection** : `UnitSelector` (`Process*`).
- **Brancher un effet sur un événement de jeu** : s'abonner aux événements
  `Simulation` (`GameCreatedEvent`, `FrameUpdatedEvent`, `GameCompletedEvent`).

---

## 11. Contraintes

1. **Présentation ≠ simulation** : ces systèmes lisent `IReadOnlySimFrame*` ;
   ils ne modifient pas la simulation.
2. **Burst/Jobs** : `ScheduleBatchedJobs` est appelé dans `ProcessUpdate` ; les
   systèmes doivent utiliser `IJob`/Burst pour la performance.
3. **`FogOfWarManager` exige le compute shader** : sinon `LogError` et pas de
   brouillard.
4. **Unity** : tous sont des `MonoBehaviour` ou des systèmes pilotés par
   `RGameInstance`.

---

## 12. Exemples techniques

```csharp
void RGameInstance.ProcessUpdate() {
    simulation.PresentAvailableSimFrame();
    JobHandle.ScheduleBatchedJobs();
}

void UnitManager.ProcessSimulationUpdate(IReadOnlySimFrameCollection frames) {
    foreach (var u in frames.Units) u.SimFrameUpdate(prev, cur);
    foreach (var id in aliveSet) TakeForSim(id, cur);
    ReleaseFromSim(dead);
    FrameUpdated?.Invoke(new FrameUpdatedEventArgs(frames, unitSet));
}
```

**Réimplémentation** : conserver `TakeForSim`/`ReleaseFromSim` comme point
unique de création/destruction des `Unit`, et publier
`FrameUpdatedEventArgs` pour les abonnés (caméra, FOW, minimap).

---

## 13. Preuves

| Affirmation | Preuve |
|---|---|
| Liste des 30 systèmes | `il2cpp_disasm.py 0x3de1510` |
| `ProcessUpdate` = présent + jobs | `0x3de3a20` |
| Création d'unités | `0x3c08010` (`TakeForSim`, `ReleaseFromSim`, `Initialize`) |
| FOW | `0x3d9e680`, `0x3d9ef80`, `0x3da0ba0` |
| Sélection | `0x3becbb0`, `0x3bf4a60` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3de1510 0x3c08010 0x3d9e680 0x3becbb0 0x3b9a590
```