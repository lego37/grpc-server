# 05 — Contraintes

**Rôle** : ce que la pile de visibilité impose.

---

## 1. Contraintes HDRP

| Contrainte | Détail |
|---|---|
| overlay | `FogOfWarOverlayPass : CustomPostProcessVolumeComponent` (`[VolumeComponentMenu("FogOfWarVisualPass")]`) |
| injection | `injectionPoint` (post-process) |
| full screen | `HDUtils.DrawFullScreen(cmd, material, destination, mpb, pass)` |
| RT | `RTHandle` (source/destination), `RTHandle.op_Implicit(Texture)` |
| custom pass | `VolumetricFogOfWarCustomPass : CustomPass` ; `CustomPassVolume.AddPassOfType` |
| pipeline | `RenderPipelineManager.beginContextRendering` |
| composants | `Volume`, `VolumeComponent`, `FloatParameter`/`ColorParameter`/`TextureParameter` |

Le Fog of War **n'est pas** le brouillard HDRP d'Unity (`Fog`,
`VolumetricFog`, `LocalVolumetricFog`) : ce sont deux systèmes distincts.

## 2. Contraintes compute / GPU

| Contrainte | Détail |
|---|---|
| compute visibilité | `ComputeShader` + `ComputeBuffer` + `RenderTexture` |
| plafond unités | `VisibilityRendererCompute.MaxFoWUnitCount = 2000` |
| thread group | 8 × 8 |
| tampon | `_unitVisionRangeBuffer` (stride `Marshal.SizeOf`) |
| clear | `_clearValue` / `_clearColor` |
| résolution | `MapInfo.Resolution` |
| compute minimap | `MinimapComputeLayer.MaxMinimapLayerUnitCount = 2000`, thread 8 |
| clear minimap | `Clear()` puis `Draw()` |
| volumétrique | 3D `RenderTexture` + `ComputeBuffer` (`rmin`, `enemyRmin`, `sdfMinMax`) |
| compute shaders | interface extraite des bundles (kernels + bindings) — [`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md) |
| plafonds volumétriques | `MaxFriendlyFoWUnitCount = 1204`, `MaxEnemyFoWUnitCount = 602` |

## 3. Contraintes de blur

| Contrainte | Détail |
|---|---|
| mots-clés | `GAUSSIAN3`, `GAUSSIAN5`, `ANTIALIAS` (exclusifs) |
| paramètre | `_BlurAmount` (float) |
| cibles | `_source` / `_target` (`RenderTexture`) recréés si la résolution change |
| implémentation | `Graphics.Blit(source, target, _blurMaterial)` |

## 4. Contraintes de cycle de vie

| Contrainte | Détail |
|---|---|
| `FogOfWarManager` | `RequireComponent` sur le singleton ; `Init` unique |
| compute shader manquant | `Debug.LogError` + pas de masque |
| textures | `RenderTexture` créées dans `Init`/`SetupGraphicsResources` ; `OnDestroy` libère |
| volumétrique | `OnEnable` crée la simulation/renderer/pass ; `OnDisable` `DeInit` |
| command buffers | `CommandBufferPool.Get("VolumetricWarFog")` / `Release` |
| minimap | `Timing.RunCoroutine(ProcessUpdate)` ; `IsRunning` évite les doublons |

## 5. Contraintes de données

| Contrainte | Détail |
|---|---|
| `MapInfo.Resolution` | dimensionne le masque et le buffer |
| alliances | `TrackUnits` filtre via `SparseDataSet<uint>` (`localAllianceId`) |
| `FogOfWarQuality` | détermine overlay vs volumétrique |
| `MinimapInfo` | `GameToMinimapWidth/Height` convertissent monde ↔ minimap |
| `MinimapFootprint` | poolé (`SparseDataSet`), blinks gérés par `UpdateMinimapBlink` |

## 6. Limites connues

- Les **corps** de `RGame.dll` exportés sont vides : le comportement vient du
  désassemblage de `GameAssembly.dll`.
- Les shaders (HLSL/compute) : l'**interface** (kernels, bindings, cbuffers) est
  extraite des bundles et documentée dans
  [`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md) ; le **corps
  HLSL** n'est pas récupérable (bytecode DXBC compilé, export AssetRipper
  `Dummy`).
- `VolumetricWarFogRuntime` est un **plugin tiers** (Tencent LQT) : on documente
  son API et son ordonnancement, pas ses maths LBM.
- `CameraFrustumRenderer`, `CameraController`, `PlayerInputHandler` sont décrits
  comme dépendances (LOT-13).
- `FogOfWarSettingModel` (UI) est LOT-12.

## 7. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`10_visibility_compute.md`](10_visibility_compute.md)
- [`12_volumetrique.md`](12_volumetrique.md)