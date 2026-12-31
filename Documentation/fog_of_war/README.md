# Fog of War et minimap

**But** : documenter **toute la pile** de visibilité du client retail `37822` :
le **Fog of War** (`Uncapped.FogOfWar`), la **minimap** (`Uncapped`) et le
plugin **volumétrique** (`LQT.VolumetricWarFogRuntime`), soit **33 types** —
de façon à **écrire du code** qui masque les unités non vues, génère la texture
de visibilité et dessine la minimap.

**Périmètre** :

- `DiffableCs/RGame/Uncapped/FogOfWar/` (`FogOfWarManager`,
  `VisibilityRendererCompute`, `FogOfWarOverlayPass`, `Blur`, `BlurType`,
  `MapInfo`, `OverlayFogPreview`, `RefreshFogOfWarModeSignal`) ;
- minimap `Uncapped` (`MinimapManager`, `MinimapRenderer`,
  `MinimapComputeLayer`, `MinimapFootprint`, `MinimapInfo`,
  `MinimapElementComponent`, `MinimapElementPool`, `MinimapInputHandler`,
  `ArmyMinimapColors`) ;
- plugin `VolumetricWarFogRuntime` (`VolumetricFogOfWar*`,
  `VolumetricWarFog*`, `EnemyUnitFogData`, `FriendlyUnitFogData`) ;
- qualité (`FogOfWarQuality`) et commande de debug
  (`DebugModifyFogOfWarCommand`).

**Ce que cette documentation n'est pas** :

- ce n'est pas une fiche caméra/minimap UI : `CameraFrustumRenderer`,
  `CameraController`, `RawImage` sont décrits comme dépendances ;
- ce n'est pas une fiche signaux : `RefreshFogOfWarModeSignal`,
  `LocalArmyChangedSignal`, `MapLoadedSignal`, `AlertPingSignal` appartiennent à
  LOT-03 ; ici on documente **leur usage** par le Fog of War ;
- ce n'est pas une fiche HDRP : `CustomPostProcessVolumeComponent`,
  `CustomPass`, `CustomPassVolume`, `RTHandle` sont des types du moteur ;
- le brouillard HDRP `Fog`/`VolumetricFog` d'Unity n'est pas le Fog of War du
  jeu.

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `FogOfWarManager` est un `MonoBehaviour` accessible via
   `IGameDependenciesProvider.FogOfWarManager` et `RGameSingleton`
   (`[RequireComponent]`). Son `Init` crée un `VisibilityRendererCompute` et un
   `Blur`, et s'abonne aux événements (unités, map, game, signaux).
2. `VisibilityRendererCompute` dessine la **texture de visibilité** par un
   `ComputeShader` (`MaskTextureId`, `UnitCountId`, `UnitVisionRangeBufferId`,
   `TextureSizeId`), `MaxFoWUnitCount = 2000`, thread group 8.
3. La texture est lissée par `Blur.Apply` (mots-clés `GAUSSIAN3`/`GAUSSIAN5`/
   `ANTIALIAS`, `_BlurAmount`, `Graphics.Blit`) puis exposée via
   `VisibilityTexture`/`VisibilityTextureBlurred`.
4. `FogOfWarOverlayPass` est un `CustomPostProcessVolumeComponent` HDRP qui
   dessine l'overlay (`HDUtils.DrawFullScreen`) ; `FogOfWarQuality` choisit
   `Overlay` (0) ou `Volumetric*` (1, 2).
5. Le plugin `LQT` simule un brouillard volumétrique par **Lattice Boltzmann**
   (`SimLBMD3Q19`/`D3Q27`) dans une grille 3D, avec deux presets (High/Low).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 33 types, enums | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | init → tracking → masque → overlay/minimap | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | HDRP, compute, buffers, threads | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_fogofwar_manager.md](09_fogofwar_manager.md) | `FogOfWarManager` | **complet** |
| [10_visibility_compute.md](10_visibility_compute.md) | compute + blur | **complet** |
| [11_overlay_et_blur.md](11_overlay_et_blur.md) | overlay HDRP | **complet** |
| [12_volumetrique.md](12_volumetrique.md) | plugin LQT | **complet** |
| [13_minimap.md](13_minimap.md) | minimap complète | **complet** |
| [14_modele_de_donnees.md](14_modele_de_donnees.md) | structs, buffers, textures | **complet** |
| [services/README.md](services/README.md) | index des 6 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |
| [annexes/shaders_et_kernels.md](annexes/shaders_et_kernels.md) | compute shaders extraits des bundles | **complet** |

---

## 2. Résumé en une page

```text
FogOfWarManager (MonoBehaviour, RequireComponent via RGameSingleton)
  Init(sim, unitManager, mapManager, signalRouter, presentationBuffers)
    ├─ VisibilityRendererCompute(visibilityComputeShader)   (compute -> RenderTexture)
    ├─ Blur(blurMaterial)                                    (GAUSSIAN3/5, ANTIALIAS)
    ├─ abonnements :
    │     GameCreated/GameCompleted/SimulationShutdown
    │     UnitsInitialized/UnitsReleased
    │     LocalArmyChangedSignal, MapLoadedSignal
    │     RefreshFogOfWarModeSignal
    ├─ VariableRegister (overlay/volumetric activés ?)
    └─ SetupGraphicsResources(MapInfo)

  TrackUnits(units, frameBuffers, localAllianceId)
     positions (SparseDataSet<Vector3>), EntityState, alliance
     -> _trackedUnits (ComponentBuffer<FoWUnitData>)
  RenderVisibilityMask()   -> QueueUnit(position, radius) / CaptureFriendlyUnitData
  CompileVisibilityTextures()  -> VisibilityRendererCompute.FireGpuCompute()
                                  + Blur.Apply(...)
  CompileFogOfWarMinimapTexture() -> Graphics.Blit(..., MinimapFogOfWarTexture)

MINIMAP
  MinimapManager.Initialize
    ├─ SetupMap(Map), InitFrustrum(), StartRendering() (Timing.RunCoroutine)
    ├─ MinimapRenderer.RegisterNewUnits -> GenerateUnitFootprint (SparseDataSet)
    ├─ UpdateUnitFootprints (positions du SimFrame) -> UpdateMappedUIElement
    ├─ MinimapComputeLayer.Draw (compute) + MinimapElementComponent (UI pool)
    └─ minimap input (drag -> MinimapMoveCamera / right click)

VOLUMÉTRIQUE (LQT)
  VolumetricFogOfWar.OnEnable
    ├─ VolumetricWarFogSimulation.Init(simShader, 1204, 602)
    ├─ VolumetricWarFogRenderer.Init()
    ├─ CustomPassVolume.AddPassOfType(VolumetricFogOfWarCustomPass)
    └─ RenderPipelineManager.beginContextRendering += BeginContextRendering
  VolumetricFogOfWar.RunSimulation(ctx)
    ├─ CommandBufferPool.Get("VolumetricWarFog")
    ├─ VolumetricWarFogSimulation.DoSimulation(cmd, dt, friendly[], enemy[])
    └─ ctx.ExecuteCommandBuffer(cmd) + Release
```

**Chaîne de visibilité** :

```text
unités (positions/alliances) -> TrackUnits -> _trackedUnits
   -> QueueUnit -> ComputeShader (mask) -> RenderTexture
   -> Blur.Apply -> VisibilityTextureBlurred
   -> FogOfWarOverlayPass.Render (HDRP)   [rendu 3D]
   -> CompileFogOfWarMinimapTexture       [minimap 2D]
```

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre le manager | `09_fogofwar_manager.md` |
| Comprendre le masque | `10_visibility_compute.md` |
| Comprendre l'overlay | `11_overlay_et_blur.md` |
| Comprendre le volumétrique | `12_volumetrique.md` |
| Comprendre la minimap | `13_minimap.md` |
| Ajouter un mode de qualité | `04_points_entree_et_extensions.md` |
| Diagnostiquer une carte noire | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 15 fiches transverses | **complet** |
| 6 fiches de service (33 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| Annexe shaders/kernels | **complet** |
| Audit de couverture (33 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-09).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).