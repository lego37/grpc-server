# Settings — les 6 classes de configuration

**Rôle** : documenter les six `*SystemSettings` consommés par les systèmes.
Elles sont chargées avec `GlobalConfigDefinition` et exposées par
`IGameDependenciesProvider.GlobalConfig`.

**Niveau** : **prouvé** (champs et types lus dans `DiffableCs`).

Toutes vivent dans `DiffableCs/RGame/Uncapped/Systems/Settings/` et sont
regroupées par `GameSystemSettings`.

---

## 1. `GameSystemSettings`

```csharp
public class GameSystemSettings
{
    public DirectionalSectorSystemSettings DirectionalSectorSystemSettings; // +0x10
    public SpraySystemSettings             SpraySystemSettings;             // +0x18
    public DynamicResolutionSettings       DynamicResolution;               // +0x20
    public RangePreviewSystemSettings      RangePreviewSystemSettings;      // +0x28
    public UnitFadeSystemSettings          UnitFadeSystemSettings;          // +0x30
}
```

C'est le point d'accès unique : `deps.GlobalConfig.GameSystemSettings`.

---

## 2. `DirectionalSectorSystemSettings`

| Champ | Type | Contrainte | Effet |
|---|---|---|---|
| `SectorCount` | `int` | `[Range(1,16)]` | nombre de secteurs |
| `RepresentativePerSituation` | `int` | — | représentants par situation |
| `MaxRepresentativeDistance` | `float` | — | distance max d'un représentant |
| `InnerRadius` | `float` | `[Range(1,100)]` | rayon interne |
| `OutterRadius` | `float` | `[Range(1,300)]` | rayon externe |
| `SampleRate` | `float` | `[Range(0,1)]` | % d'entités échantillonnées |
| `MinSampleSize` | `int` | — | taille d'échantillon minimale |
| `DebugFontSize` | `float` | `[Range(0,50)]` | taille du texte de debug |

Utilisé par `DirectionalSectorSystem` (`+0xA0`).

---

## 3. `SpraySystemSettings`

| Champ | Type | Effet |
|---|---|---|
| `MaxConcurrentSprayPerPlayer` | `int` | sprays simultanés par joueur |
| `SprayRadius` | `float` | rayon du décalque |

Utilisé par `SpraySystem` (`+0x28`) et `SprayGroundCaster`.

---

## 4. `DynamicResolutionSettings`

| Champ | Type | Effet |
|---|---|---|
| `ProportionalGain` | `float` | terme P du PID |
| `IntegralGain` | `float` | terme I |
| `DerivativeGain` | `float` | terme D |
| `DerivativeFilterCoefficient` | `float` | filtre du terme D |
| `TargetGpuFrameTimeReservePercent` | `float` | marge sous la cible |

Utilisé par `DynamicResolutionSystem` (`+0x10`).

---

## 5. `RangePreviewSystemSettings`

| Champ | Type | Effet |
|---|---|---|
| `FullScreenDecalCompute` | `ComputeShader` | shader du pass |
| `DecalLayerMask` | `int` | layer mask |
| `RenderingYRange` | `Vector2` | plage Y de rendu |
| `StartAngleFade`, `EndAngleFade` | `float` | fondu angulaire (180 = off) |
| `OuterBorderWidth` | `float` | bordure externe |
| `InnerCircleWidth` | `float` | largeur du cercle interne |
| `FriendlyDecalColor`, `EnemyDecalColor` | `Color` | couleurs de décalque |
| `FriendlyBorderColor`, `EnemyBorderColor` | `Color` | couleurs de bordure |
| `FriendlyInnerCircleColor`, `EnemyInnerCircleColor` | `Color` | cercle interne |
| `RotationSpeed` | `float` | rotation de l'aperçu |
| `RadialTiling` | `float` | répétition radiale |
| `InnerRadialTexture`, `OuterRadialTexture` | `Texture2D` | motifs |
| `GlobalFadeInAnimation` | `AnimationCurve` | apparition |

Utilisé par `RangePreviewSystem` (`+0x60`).

---

## 6. `UnitFadeSystemSettings`

| Champ | Type | Effet |
|---|---|---|
| `UnitInFogLabel` | `IntKey<PresentationLabel>` | label « dans le brouillard » |
| `FadeFactorDecayPerSimFrame` | `float` | vitesse de retour à 1 |
| `FogFadeOutShaderProperty` | `IntKey<MaterialPropertyName>` | propriété shader |

Utilisé par `UnitFadeSystem` (`+0x10`).

---

## 7. Où les modifier

| Méthode | Portée |
|---|---|
| asset `GlobalConfigDefinition` | build / données |
| `GameSystemSettings` en mémoire | runtime (tests) |
| `VariableRegister` | réglages utilisateur (VSync, frame rate) |

**Piège** : les settings sont lus **au constructeur** des systèmes ; les
modifier après `InitSystems` n'a d'effet que si le système relit le champ
(certains le font, d'autres non — voir chaque fiche).

---

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\Systems\Settings'
Get-ChildItem *.cs | Select-Object Name
```

Attendu : 6 fichiers (`DirectionalSectorSystemSettings`, `DynamicResolutionSettings`,
`GameSystemSettings`, `RangePreviewSystemSettings`, `SpraySystemSettings`,
`UnitFadeSystemSettings`).

---

## 9. Voir aussi

- [`../03_dependances_et_services.md`](../03_dependances_et_services.md)
- [`../../RGame/05_partie_simulation_et_gameplay.md`](../../RGame/05_partie_simulation_et_gameplay.md)