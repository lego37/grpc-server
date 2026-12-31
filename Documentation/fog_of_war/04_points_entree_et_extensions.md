# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre la visibilité.

---

## 1. Accéder au Fog of War

```csharp
IGameDependenciesProvider deps = ...;
FogOfWarManager fow = deps.FogOfWarManager;      // propriété fournie
// ou
FogOfWarManager fow = RGameSingleton.Instance.FogOfWarManager;

RenderTexture mask = fow.VisibilityTexture;      // masque brut   (0xB0)
Texture blurred    = fow.VisibilityTextureBlurred; // masque lissé (0xB8)
RenderTexture mini = fow.MinimapFogOfWarTexture;  // texture minimap (0xC0)
MapInfo map        = fow.MapInfo;                 // (0x48)
```

## 2. Activer/désactiver un mode

```csharp
fow.UseOverlayFog    = true;   // set_UseOverlayFog    0x183D9E440
fow.UseVolumetricFog = false;  // set_UseVolumetricFog 0x183D9E540
```

Ces drapeaux sont mis à jour par `RefreshMode(RefreshFogOfWarModeSignal)`
(`0x183D9FE70`) selon `FogOfWarQuality` :

| `FogOfWarQuality` | overlay | volumétrique |
|---|---:|---:|
| `Overlay` (0) | vrai | faux |
| `VolumetricLow` (1) | faux | vrai |
| `VolumetricHigh` (2) | faux | vrai |

## 3. Ajouter un mode de qualité

1. étendre `FogOfWarQuality` ;
2. mettre à jour `ShouldUseOverlay` (`0x183D9FE60`) / `ShouldUseVolumetric`
   (`0x18371D710`) ;
3. gérer le nouveau mode dans `RefreshMode` (`0x183D9FE70`) ;
4. si un preset volumétrique est requis, ajouter un
   `VolumetricFogOfWarParameters` et le brancher dans `VolumetricFogOfWar`.

## 4. Rendre une unité « voyante »

```csharp
// via le tracking natif (positions du SimFrame -> _trackedUnits)
// ou directement sur le renderer compute :
renderer.QueueUnit(worldPosition, visionRadius);   // 0x183DA3F50
```

`FogOfWarManager.TrackUnits` (`0x183D9EF80`) remplit `_trackedUnits`
(`ComponentBuffer<FoWUnitData>`) depuis `IReadOnlyUnitSet` + `IReadOnlySimFrame
ComponentBuffers` (`SparseDataSet<Vector3>` positions, `EntityState`,
alliance). `RenderVisibilityMask` (`0x183DA0BA0`) vide puis réalimente le
renderer.

## 5. Changer le lissage

`FogOfWarManager` sérialise `_blurAmount` (`0x78`), `_blurIterations` (`0x7C`),
`_blurType` (`0x80`), `_blurMaterial` (`0xE0`). `Blur.Apply` accepte
`resolution`, `amount`, `iterations`, `BlurType`.

## 6. Minimap

| Objectif | Point d'entrée |
|---|---|
| déplacer la caméra | `MinimapManager.MinimapMoveCamera(Vector2)` (`0x183B4ECE0`) |
| ajouter des unités | `MinimapRenderer.RegisterNewUnits(units, selection)` (`0x183B52080`) |
| retirer des unités | `MinimapRenderer.ReleaseUnits(units)` (`0x183B52240`) |
| forcer un ping | `MinimapRenderer.DrawPing(alertType, worldPosition)` (`0x183B54170`) |
| changer la carte | `MinimapRenderer.SetupMap(map)` (`0x183B4F970`) |
| icône d'unité | `EntitySpriteTable` (`get_EntitySpriteTable`) |
| couleur d'armée | `ArmyColorsManager` + `ArmyMinimapColors` |

## 7. Volumétrique

| Objectif | Point d'entrée |
|---|---|
| régler le brouillard | `VolumetricFogOfWar.Parameters` (asset `VolumetricFogOfWarParameters`) |
| preset haut/bas | `ParametersPresetHigh` / `ParametersPresetLow` + `ApplyHigh/LowParameters` |
| simuler | `VolumetricFogOfWar.RunSimulation(ctx)` (`0x1854A0200`) |
| injecter des unités | `FriendlyUnitData[]` / `EnemyUnitData[]` (`FriendlyUnitCount`/`EnemyUnitCount`) |
| shaders | `FogSimShader`, `RayMarchingShader`, `UpSampleShader` |

## 8. Debug

`DebugModifyFogOfWarCommand(bool enableFogOfWar)` (`Uncapped`) convertit en
`InputAction` (`ToProto`). Le message `GamePb.DebugModifyFogOfWarCommand`
(`EnableFogOfWar`, champ n° 1) transporte le drapeau au serveur.

## 9. Ne pas faire

- appeler `VisibilityRendererCompute` sans avoir assigné
  `_visibilityComputeShader` (log d'erreur, pas de masque) ;
- dépasser `MaxFoWUnitCount = 2000` (buffer dimensionné une fois) ;
- appeler `CompileFogOfWarMinimapTexture` avant `SetupGraphicsResources` ;
- confondre `FogOfWarQuality.Overlay` (0) et l'absence de brouillard ;
- lire `VisibilityTexture` avant `CompileVisibilityTextures`.

---

## 10. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`09_fogofwar_manager.md`](09_fogofwar_manager.md)
- [`services/README.md`](services/README.md)