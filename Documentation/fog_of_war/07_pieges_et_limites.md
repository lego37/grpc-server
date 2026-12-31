# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| « Overlay 0 » = pas de brouillard | `Overlay` = mode overlay actif (`ShouldUseOverlay` = `quality == 0`) | utiliser `UseOverlayFog` |
| le compute shader est optionnel | sans lui : `LogError("Visibility compute shader missing on FogOfWarManager")` | assigner `_visibilityComputeShader` |
| la texture est disponible dès `Init` | elle est produite par `CompileVisibilityTextures` | attendre le premier frame |
| `Blur.Apply` est neutre | il change les mots-clés `GAUSSIAN3/5/ANTIALIAS` | choisir un seul `BlurType` |
| le volumétrique remplace l'overlay | ce sont deux modes exclusifs (`ShouldUseOverlay`/`ShouldUseVolumetric`) | un seul actif |
| la minimap est du CPU pur | icônes UI + `MinimapComputeLayer` GPU | les deux |

## 2. Pièges GPU

| Piège | Détail |
|---|---|
| plafond visibilité | `MaxFoWUnitCount = 2000` (buffer fixe) |
| plafond minimap | `MaxMinimapLayerUnitCount = 2000` |
| plafond volumétrique | amies `1204`, ennemies `602` |
| buffer non libéré | `OnDestroy` doit `Dispose` les `ComputeBuffer` |
| `SetData` incorrect | la taille doit correspondre au buffer alloué |
| thread group | 8×8 ; dimensions dispatch `ceil(res/8)` |
| `Clear` | oublier `ClearUnits`/`Clear` laisse les unités du frame précédent |

## 3. Pièges HDRP

| Piège | Détail |
|---|---|
| confusion avec le fog HDRP | `Fog`/`VolumetricFog` d'Unity ≠ Fog of War |
| injection | l'overlay est un `CustomPostProcessVolumeComponent` |
| full screen | nécessite `HDUtils.DrawFullScreen` + `RTHandle` |
| custom pass | le volumétrique s'ajoute via `CustomPassVolume.AddPassOfType` |
| pipeline | abonnement à `beginContextRendering` (désabonner dans `OnDisable`) |

## 4. Pièges de la minimap

| Piège | Détail |
|---|---|
| `MinimapInfo` | `GameToMinimapWidth/Height` doivent être cohérents avec la carte |
| footprint | poolé (`SparseDataSet`) : `Dispose` rend au pool |
| blink | `NextBlinkTime`/`CurrentBlink`/`MaxBlink` doivent être initialisés |
| icône | `EntitySpriteTable` + `SpriteIndex` + `ZPriority` |
| couleur | `ArmyColorsManager` + `ArmyMinimapColors` (active/inactive) |
| input | `MinimapMoveCamera` dépend du `CameraController` |

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| shaders GPU | interface extraite (kernels/bindings/cbuffers) ; corps HLSL non récupérable | [`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md) |
| maths LBM | plugin tiers (package `com.tencent.lqt.volumetric-war-fog`) → LOT-21 | [`12`](12_volumetrique.md) |
| caméra/entrées (`CameraController`, `PlayerInputHandler`, `CameraFrustumRenderer`, `MinimapInputHandler`) | LOT-13 (`world_input/`) — enregistré dans [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md) | — |
| UI réglages (`FogOfWarSettingModel`), `ApplyBlurRT` | LOT-12 (`ui_vm/`) — enregistré dans la feuille de route | — |
| signaux `AlertPingSignal`/`PlayerPingSignal`/`PingType` | LOT-14 — enregistré dans la feuille de route | — |
| signaux (LOT-03) | **documentés** | [`../signals/`](../signals/README.md) |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

## 6. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `FogOfWarManager` est un système ECS » | c'est un `MonoBehaviour` |
| « `VisibilityRendererCompute` lit les unités » | il reçoit `QueueUnit` |
| « le masque est la texture finale » | il est lissé par `Blur` |
| « `MinimapRenderer` est un camera renderer » | il dessine des icônes UI + compute |
| « `FogOfWarQuality` a 1 mode » | 3 valeurs (Overlay, VolumetricLow/High) |
| « le plugin LQT est du jeu » | c'est un package tiers (`com.tencent.lqt.volumetric-war-fog`) |

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`10_visibility_compute.md`](10_visibility_compute.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)