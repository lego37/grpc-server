# services/02 — Plein écran et infrastructure générée (6)

**Namespace** : global (`Assembly-CSharp`) et généré. **État** : **complet**.
**Types** : 6.

| Type | Genre | Champs clés (offset) | Rôle |
|---|---|---|---|
| `FullscreenSamplesEffectSelection` | class (`MonoBehaviour`) | `fullscreenEffect`@`0x20`, `effectPrefabs`@`0x30`, `timeOfDay`@`0x70`, `sceneVolume`@`0x78` | sélecteur de démo |
| `FullscreenEffectsEnum` | enum | — | effets plein écran |
| `TimeOfDayEnum` | enum | — | jour/nuit |
| `MonoScriptData` | struct généré | `FilePathsData`@`0x0`, `TypesData`@`0x8`, `TotalTypes`@`0x10`, `TotalFiles`@`0x14`, `IsEditorOnly`@`0x18` | description des scripts |
| `__StaticArrayInitTypeSize` | struct généré | — (taille) | tableau statique |
| `__JobReflectionRegistrationOutput__<hash>` | class générée | — | réflexion des jobs DOTS |

## Comportement prouvé

- `FullscreenSamplesEffectSelection.SwitchEffect` (`0x1807CF140`),
  `InstantiateNewEffect` (`0x1807CFA50`), `RemoveEffect` (`0x1807CFE80`).
- `MonoScriptData` : 5 champs, généré par
  `Unity.MonoScriptGenerator.MonoScriptInfoGenerator`.
- `__StaticArrayInitTypeSize=N` : struct vide, une par taille.
- `__JobReflectionRegistrationOutput__13868738786055675395` (et ses variantes
  `__JobReflectionRegistrationOutput__<hash>` dans les autres assemblies) :
  `[DOTSCompilerGenerated]`, `EarlyInit()` avec
  `[RuntimeInitializeOnLoadMethod(AfterAssembliesLoaded)]`.

> Ces 3 types générés sont identiques dans **tous** les assemblies (15
> `MonoScriptData`, 51 `__StaticArrayInitTypeSize`) : documentés une fois.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `InstantiateNewEffect`/`SwitchEffect`/`RemoveEffect` | prouvé | `0x1807CFA50` / `0x1807CF140` / `0x1807CFE80` |
| `MonoScriptData` | prouvé | `UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs` |
| `__JobReflectionRegistrationOutput` | prouvé | fichier généré |
| 15 + 51 occurrences | prouvé | `_audit_roadmap_types.py "(global)"` |

**État** : complet.

---

## Voir aussi

- [`../03_fullscreen.md`](../03_fullscreen.md)
- [`../04_infrastructure_generee.md`](../04_infrastructure_generee.md)