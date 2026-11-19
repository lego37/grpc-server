# Assembly-CSharp — scripts globaux

**But** : documenter les **10 scripts de jeu** de l'assembly `Assembly-CSharp`
(namespace global) et les **3 types d'infrastructure générée**, ainsi que leur
place dans la pile de présentation/options.

**Périmètre** :

- **scripts de jeu** (10) : `Colorblindness`, `colorblindness_Types`,
  `colorblindness_Types_Parameter`, `CustomizeHighlightColor`,
  `FullscreenSamplesEffectSelection`, `FullscreenEffectsEnum`, `TimeOfDayEnum`,
  `InteractiveSquishSSU`, `LinkDirectionalToCustomNightSky`, `SamplesShowcase` ;
- **infrastructure générée** (3) : `MonoScriptData`, `__StaticArrayInitTypeSize`,
  `__JobReflectionRegistrationOutput__<hash>` (compilateur Unity/Burst).

**Ce que cette documentation n'est pas** :

- ce ne sont pas les systèmes de jeu (LOT-01…) ni l'UI (LOT-12) : ce sont des
  scripts de **présentation / démonstration / options** ;
- le namespace `Folder` (`ArrayExtensions`, `FolderAttribute`, `FolderInfo`,
  `StringExtensions`) est un **utilitaire** → enregistré pour LOT-20 ;
- `GUITHREADINFO` cité par la roadmap **n'existe pas** dans `DiffableCs`.

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `Colorblindness` est un **post-process HDRP** (`CustomPostProcessVolumeComponent`)
   qui charge le shader `HDRPSamples/ColorblindFilter` (`0x1807CE4A0`) et active
   un keyword selon `colorblindness_Types` (`0x1807CE680`).
2. `FullscreenSamplesEffectSelection` est un **sélecteur de démo plein écran**
   (effets, jour/nuit, profils de Volume).
3. `SamplesShowcase` instancie des prefabs de démonstration.
4. `InteractiveSquishSSU`, `LinkDirectionalToCustomNightSky` et
   `CustomizeHighlightColor` sont des **petits scripts de scène** (squish,
   ciel, surbrillance).
5. `MonoScriptData` / `__StaticArrayInitTypeSize` /
   `__JobReflectionRegistrationOutput` sont **générés** par le compilateur dans
   chaque assembly : ne pas les éditer.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_scripts_globaux.md](01_scripts_globaux.md) | surbrillance, showcase, squish, ciel | **complet** |
| [02_colorblindness.md](02_colorblindness.md) | post-process colorblind | **complet** |
| [03_fullscreen.md](03_fullscreen.md) | sélecteur plein écran | **complet** |
| [04_infrastructure_generee.md](04_infrastructure_generee.md) | types générés | **complet** |
| [05_dependances_et_flux.md](05_dependances_et_flux.md) | dépendances et flux | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges et limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_cartographie_entrees_contraintes.md](09_cartographie_entrees_contraintes.md) | cartographie, points d'entrée, contraintes | **complet** |
| [services/README.md](services/README.md) | index des 2 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 2 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
COLORBLIND (post-process HDRP)
  Colorblindness : CustomPostProcessVolumeComponent, IPostProcessComponent
    kShaderName = "HDRPSamples/ColorblindFilter"
    intensity (ClampedFloatParameter 0x48) ; Type (0x50)
    Setup 0x1807CE4A0  -> Shader.Find + new Material ; erreur si absent
    Render 0x1807CE680 -> SetFloat("_Intensity") + EnableKeyword("_TYPE_*")
    IsActive / Cleanup / injectionPoint
  colorblindness_Types : Protanopia..Achromatopsia (0..4)

FULLSCREEN (démo)
  FullscreenSamplesEffectSelection : MonoBehaviour
    fullscreenEffect (FullscreenEffectsEnum) ; timeOfDay (TimeOfDayEnum)
    effectPrefabs ; dayVolumeProfile / nightVolumeProfile ; directionalLight
    SwitchEffect / InstantiateNewEffect / RemoveEffect / Update

SHOWCASE
  SamplesShowcase : headline, linkColor, samplesPrefabs
    CleanChildren / InstantiateSample / SwitchEffect

PETITS SCRIPTS
  CustomizeHighlightColor.selectionColor ; SetColor  0x1807CEEC0
  InteractiveSquishSSU.squishSpeed / duration ; OnTriggerStay2D
  LinkDirectionalToCustomNightSky.SkyMat / update ; Update

INFRA GÉNÉRÉE
  MonoScriptData, __StaticArrayInitTypeSize,
  __JobReflectionRegistrationOutput__<hash>
```

---

## 3. Avancement

| Livrable | État |
|---|---|
| Index + 10 fiches transverses | **complet** |
| 2 fiches de service (13 types) | **complet** |
| 2 fiches de fonctions | **complet** |
| Audit de couverture (13 types uniques, 0 absent) | **complet** |

---

## 4. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les offsets (`+0x20`, ...) sont ceux du dump managé (`Field offset`).