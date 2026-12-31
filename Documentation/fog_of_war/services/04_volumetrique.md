# services/04 — Volumétrique (LQT)

**Namespace** : `LQT`. **État** : **complet**. **Types** : 11.

| Type | Base | Rôle |
|---|---|---|
| `VolumetricFogOfWar` | `MonoBehaviour` | composant principal |
| `VolumetricWarFogSimulation` | class (internal) | LBM + advection |
| `VolumetricFogSimData` | class | textures/buffers de simulation |
| `VolumetricWarFogRenderer` | class (internal) | mesh/matériau de rendu |
| `VolumetricFogOfWarCustomPass` | `CustomPass` (internal) | ray marching |
| `VolumetricFogOfWarParameters` | `ScriptableObject` | paramètres/presets |
| `EnemyUnitFogData` | struct | `Position`@`0x0`, `Velocity`@`0xC` |
| `FriendlyUnitFogData` | struct | `Position`@`0x0`, `Radius`@`0xC` |
| `SGParam` | class | paramètre Shader Graph |
| `SGParamType` | enum | `Texture`…`Max` |
| `SimProfileId` | enum | 9 étapes de simulation |

---

## Constantes

| Constante | Valeur |
|---|---:|
| `MaxFriendlyFoWUnitCount` | 1204 |
| `MaxEnemyFoWUnitCount` | 602 |
| `MaxRenderDenMipCount` | 7 |

## Pipeline

```text
OnEnable     0x1854A0430 -> simulation.Init, renderer.Init, AddPassOfType, abonnement
RunSimulation 0x1854A0200 -> CommandBufferPool.Get("VolumetricWarFog")
                            -> DoSimulation 0x18549BD40
                            -> ExecuteCommandBuffer + Release
```

`DoSimulation` enchaîne les kernels de `SimProfileId` (Init, force/confine,
LBM D3Q19/D3Q27, rmin, fog, advect, mipgen) et `Internal_DispatchCompute`.

## Réimplémentation

Voir [`../12_volumetrique.md`](../12_volumetrique.md) §1–§8.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `OnEnable` (pass + pipeline) | prouvé | `0x1854A0430` |
| `RunSimulation` | prouvé | `0x1854A0200` |
| kernels | prouvé | `0x18549BD40` |

**État** : complet.

---

## Voir aussi

- [`../12_volumetrique.md`](../12_volumetrique.md)
- [`../fonctions/05_volumetrique.md`](../fonctions/05_volumetrique.md)