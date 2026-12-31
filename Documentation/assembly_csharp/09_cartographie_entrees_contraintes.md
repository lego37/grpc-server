# 09 — Cartographie, points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-17 (sections 1.3, 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Les faits sont repris des
fiches de service et de fonctions ; aucune affirmation nouvelle.

**Niveau** : `prouvé` (désassemblage `GameAssembly.dll`, `Field offset` du dump
managé) — aucune mention inférée.

---

## 1. Cartographie de la stack

| Couche | Composants | Détail |
|---|---|---|
| Assembly | `Assembly-CSharp` (namespace global) | 10 scripts de jeu + 3 types générés, compilés dans `GameAssembly.dll` |
| Moteur | `UnityEngine`, `UnityEngine.UI`, `TMPro` | `MonoBehaviour`, `Volume`, `VolumeProfile`, `Light`, `TextMesh`, `Collider2D` |
| Rendu | HDRP | `CustomPostProcessVolumeComponent`, `ClampedFloatParameter`, `CommandBuffer`, `HDCamera`, `RTHandle` |
| Build | Unity `2022.3.40f1` | cf. [`00_sources_et_preuves.md`](00_sources_et_preuves.md) |

**Types et familles** (13 types uniques — détail dans
[`services/`](services/README.md)) :

| Famille | Types | Rôle |
|---|---|---|
| Post-process | `Colorblindness`, `colorblindness_Types`, `colorblindness_Types_Parameter`, `FullscreenEffectsEnum`, `TimeOfDayEnum` | accessibilité + sélecteur de démo |
| Démonstration | `FullscreenSamplesEffectSelection`, `SamplesShowcase` | effets plein écran, prefabs |
| Petits scripts | `CustomizeHighlightColor`, `InteractiveSquishSSU`, `LinkDirectionalToCustomNightSky` | surbrillance, squish, ciel |
| Généré | `MonoScriptData`, `__StaticArrayInitTypeSize`, `__JobReflectionRegistrationOutput__<hash>` | infrastructure compilateur Unity/Burst |

**Données lues/écrites** : champs sérialisés des `MonoBehaviour` (scènes/options),
shader `HDRPSamples/ColorblindFilter`, `VolumeProfile` HDRP. Aucun protobuf,
aucun flatbuffer.

**Amont / aval** : amont = HDRP + `UnityEngine` ; aval = pipeline de
post-process HDRP et scène de démonstration. Ce lot ne possède **ni** les
systèmes de jeu (LOT-01) **ni** l'UI (LOT-12).

---

## 2. Points d'entrée

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Activer / régler le daltonisme | `Colorblindness.intensity` (`0x48`), `Colorblindness.Type` (`0x50`) ; `Setup` `0x1807CE4A0`, `Render` `0x1807CE680`, `IsActive` `0x1807CE390`, `Cleanup` `0x1807CEC00` | [`02_colorblindness.md`](02_colorblindness.md) |
| Changer de démo plein écran | `FullscreenSamplesEffectSelection.SwitchEffect` `0x1807CF140`, `InstantiateNewEffect` `0x1807CFA50`, `RemoveEffect` `0x1807CFE80`, `Update` `0x1807CF340` | [`03_fullscreen.md`](03_fullscreen.md) |
| Changer la couleur de surbrillance | `CustomizeHighlightColor.selectionColor`, `SetColor` `0x1807CEEC0` | [`01_scripts_globaux.md`](01_scripts_globaux.md) |
| Ajouter un sample | `SamplesShowcase.samplesPrefabs`, `InstantiateSample`, `CleanChildren` | [`01_scripts_globaux.md`](01_scripts_globaux.md) |
| Reproduire le shader | `Shader.Find("HDRPSamples/ColorblindFilter")` + keywords `_TYPE_*` | [`06_recettes.md`](06_recettes.md) |
| Ne **pas** modifier | `MonoScriptData`, `__StaticArrayInitTypeSize`, `__JobReflectionRegistrationOutput__<hash>` | [`04_infrastructure_generee.md`](04_infrastructure_generee.md) |

---

## 3. Contraintes

1. **HDRP obligatoire** : `Colorblindness` est un `CustomPostProcessVolumeComponent` ;
   il doit être enregistré dans un `VolumeProfile` HDRP pour être exécuté.
2. **Shader requis** : `Setup` fait `Shader.Find` puis `new Material` ; si le
   shader est absent du build, l'effet logue une erreur et ne s'applique pas.
3. **Render thread** : `Render(cmd, ...)` s'exécute dans le `CommandBuffer` HDRP
   (thread de rendu) ; ne pas y manipuler d'objets managés Unity.
4. **IL2CPP / stubs** : les corps réels sont dans `GameAssembly.dll` ; le
   `RGame.dll` exporté n'a que des stubs.
5. **Types générés** : `MonoScriptData` / `__StaticArrayInitTypeSize` /
   `__JobReflectionRegistrationOutput__<hash>` sont produits par le compilateur ;
   toute édition est écrasée.
6. **Version** : Unity `2022.3.40f1` — les API HDRP associées ne sont pas
   celles d'Unity 6 (voir [`../HDRP/`](../HDRP/README.md)).

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 13 types, 0 absent | `_audit_roadmap_types.py "(global)"` → 92 types, 0 absent |
| VAs des scripts | désassemblage `GameAssembly.dll` (fiches `01`–`03`) |
| Offsets `0x48`/`0x50` | `Field offset` du dump managé |
| État | **complet** |