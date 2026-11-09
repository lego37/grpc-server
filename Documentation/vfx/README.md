# VFX — documentation opérationnelle

**Identité** : build retail `37822`, Unity `2022.3.40f1`, IL2CPP, HDRP `17.6` ;
sources, outils et niveaux de preuve dans [`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**But** : documenter **toute la pile VFX** de Battle Aces (retail `37822`) :
système d'événements (`UnitStateEvent`, `EventCollection`, `EventRunner`),
`VisualEffectManager` / `VisualEffectPool`, `InstancedVFXSystem` + binders
GPU, tracers/projectiles/impacts, décalques/sprays, emotes, matériaux et
propriétés de shader, VFX UI, assets Addressables et scènes qui les chargent.

**Périmètre** : Unity `2022.3.40f1`, IL2CPP, HDRP `17.6`, Visual Effect Graph,
Addressables. Builds de référence : `E:\Battle Aces (Beta)\default` et exports
`ripped_2022_3_40f1` / `ripped_2026_2_0_0`.

**Avertissement** : les ébauches du dépôt (projets Unity 6, `frontemu`, docs
antérieures) sont **incomplètes** et ne servent pas de preuve. Cette
documentation s'appuie uniquement sur :

- `work\DiffableCs\` (code décompilé, y compris VFX Graph et Addressables) ;
- le désassemblage natif (`GameAssembly.dll`, `names_index.tsv`, `il2cpp.json`) ;
- les assets réels (`RGame/Content/VFX`, `EventCollectionTable`, `*-Events-*.asset`) ;
- le catalogue Addressables (`_catalog_guid_addr.tsv`, `assets_map.json`) ;
- les scènes exportées (`RGame1v1`, `RGame2v2`, `RGameMenuScene`, etc.).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, preuves | Complet |
| [01_cartographie_stack.md](01_cartographie_stack.md) | tous les composants/modules | Complet |
| [02_flux_execution.md](02_flux_execution.md) | ordre d'init et cycle de vie | Complet |
| [03_evenements_et_eventowner.md](03_evenements_et_eventowner.md) | `UnitStateEvent`, `EventCollection`, `EventRunner`, `EventContext` | Complet |
| [04_visual_effect_manager_et_pool.md](04_visual_effect_manager_et_pool.md) | `VisualEffectManager`, `VisualEffectPool`, `ActiveVisualEffect` | Complet |
| [05_instanced_vfx_et_binders.md](05_instanced_vfx_et_binders.md) | `InstancedVFXSystem`, signaux, `GraphicsBuffer` | Complet |
| [06_tracers_projectiles_et_impacts.md](06_tracers_projectiles_et_impacts.md) | `TracerSystem`, `TracerData`, impacts | Complet |
| [07_decals_sprays_et_emotes.md](07_decals_sprays_et_emotes.md) | décalques, sprays, emotes | Complet |
| [08_materiaux_et_shader_properties.md](08_materiaux_et_shader_properties.md) | `MaterialPropertyEffectComponent`, swaps, tweens | Complet |
| [09_ui_vfx_et_shaders.md](09_ui_vfx_et_shaders.md) | VFX UI, `UI Particle *`, `SG_UIHologram` | Complet |
| [10_assets_et_addressables.md](10_assets_et_addressables.md) | 1 098 entrées, catégories, bundles | Complet |
| [11_scenes_et_chargement.md](11_scenes_et_chargement.md) | scènes, 173 `VisualEffect`, chargement | Complet |
| [12_points_entree_et_extensions.md](12_points_entree_et_extensions.md) | où intervenir | Complet |
| [13_recettes.md](13_recettes.md) | recettes complètes | Complet |
| [14_pieges_et_limites.md](14_pieges_et_limites.md) | pièges, échecs, limites | Complet |
| [15_verifications.md](15_verifications.md) | commandes de vérification | Complet |
| [fonctions/README.md](fonctions/README.md) | comportement par méthode (5 fiches) | Complet |

---

## 2. Résumé en une page

```text
Données
  EventCollectionTable (34 EventConfigAsset)
    -> EventCollection { Labels, Comment, EventConfigAsset }
    -> EventConfigAsset { UnitStateEvent[] }
         UnitStateEvent { EventRequirement, CustomRequirement, EventData, OnceInALifeTime }
         EventData = VisualEffectEventConfig | InstancedVFXEventConfig |
                     TracerEffectEventConfig | MaterialSwapEventConfig |
                     MaterialPropertyEffectEventConfig | SpawnPrefabEventConfig |
                     AudioEventConfig | EventDataList | StartStopLoopingEvent | ...

Unités
  EntityConfig (asset par unité)
  EventOwnerComponent (par instance) { Events, EventCollections, _childVisualEffects }
  EventRunner { RegisterRequirementEvents, TriggerStateEvents, TriggerHitEvents, ... }
  AssetMemoryExtension.LoadEventCollection(s) -> Addressables (EventConfigAsset)

Rendu
  VisualEffectManager (singleton de dépendances, +0x188)
    ├─ VisualEffectPool (Pool<VisualEffect>)
    ├─ ActiveVisualEffect (handle, IsFinished, Release)
    ├─ ProcessUpdate -> ReclaimVisualEffects
    └─ PlayGlobalVisualEffect / PlayVisualEffectInstance / PlayLocalVisualEffect
  InstancedVFXSystem (gameplay system, LateUpdate)
    ├─ RootedVFXSignal / LooseVFXSignal / PrewarmVFXSignal / ClearRootedVFXSignal
    ├─ VFXAttachBinder / VFXEndpointAttachBinder (GraphicsBuffer)
    └─ EffectInstance { PoolObject<VisualEffect>, VFXEventAttribute }
  TracerSystem (LateUpdate)
    ├─ TracerEvent -> TracerState -> ProcessState
    └─ PlayHit(VisualEffect, ...)

Effets spéciaux
  GroundDecalController / SprayFadeController (DecalProjector)
  SpraySystem (SpraySignal, SprayGroundCaster, SprayMapCommand)
  EmoteSystem (EmoteSignal, UIEmoteDisplay, EmoteDisplayVM.Vfx)
  MaterialPropertyEffectComponent (shader properties, swaps, tweens)
```

---

## 3. Ce qui est prouvé

- **1 098** entrées VFX dans le catalogue, dont **123 `.vfx`**, **266 prefabs**,
  **412 textures**, **89 meshes**, **38 matériaux**, **32 `.shadergraph`** ;
- `VisualEffectManager` : `Init`, `PlayGlobalVisualEffect`,
  `PlayVisualEffectInstance`, `PlayLocalVisualEffect`, `ReclaimVisualEffects`,
  `ProcessUpdate` (VA dans [04](04_visual_effect_manager_et_pool.md)) ;
- `InstancedVFXSystem` : 5 signaux, binders `GraphicsBuffer`, `LateUpdate`,
  `GetEffectInstance`, `SetFloat/SetInt`, `Play(VFXEventAttribute)` ;
- `TracerSystem` : `TracerEvent` → `TracerState` → `ProcessState` →
  `PlayHit` ; `TracerData`/`TracerEffectEventConfig` ;
- `TracerEffectEventConfig.CreateEventHandle` lève `NotImplementedException`
  (les tracers sont **non-looping** : ils passent par `Trigger`) ;
- les assets `*-Events-*.asset` contiennent les `VisualEffectEventConfig` et
  les références de prefabs (`_visualEffects`, `Data.VFX`) ;
- les scènes de map contiennent **173** composants `VisualEffect`
  (`RGame1v1` 73, `RGame2v2` 43, `RGameTemplate` 32, `RGamePlaneLarge` 17,
  `RGamePlane` 8) ;
- `UI EmoteDisplay` / `EmoteDisplayVM` utilisent `VisualEffectAsset` et
  `VisualEffect` pour les emotes.

---

## 4. Conventions

- `VA = 0x180000000 + RVA` ; vérifier le nom avec `il2cpp_disasm.py`.
- **Prouvé** : lu dans un asset/désassemblage/proto.
- **Contrat** : signature + effets observables ; détail interne reconstruit.
- **Reconstruction** : proposition pour reproduire, non retail.
- `EventCollection`/`EventConfigAsset` : données **sérialisées** (YAML) ; les
  `VisualEffect` sont des références `{fileID, guid}`.

---

## 5. Fiches liées (à ne pas dupliquer)

| Sujet déjà traité | Fiche |
|---|---|
| Shaders UI (`SG_UIHologram`, `SG_UI_Portrait`, etc.) | [`../ui_menus/shaders/`](../ui_menus/shaders/README.md) |
| RenderTextures / pipeline UI | [`../ui_menus/services/12_canvas_et_rendu.md`](../ui_menus/services/12_canvas_et_rendu.md) |
| HDRP / scènes / cartes | [`../HDRP/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md), [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) |
| Aperçus 3D UI / Hangar | [`../deck_unite/08_apercu_3d_dans_ui.md`](../deck_unite/08_apercu_3d_dans_ui.md) |
| Emotes/sprays cosmétiques | [`../cosmetiques/08_emotes_et_sprays.md`](../cosmetiques/08_emotes_et_sprays.md) |
| Chargement des unités / Addressables | [`../deck_unite/10_chargement_unites_3d.md`](../deck_unite/10_chargement_unites_3d.md) |
| Caméra, lumières, post-process | [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) |

Cette documentation **complète** ces fiches ; elle ne les remplace pas.

---

## 6. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Refaire le pipeline d'événements | 03 → `fonctions/01` |
| Refaire `VisualEffectManager` | 04 → `fonctions/02` |
| Refaire l'instanciation GPU (`GraphicsBuffer`) | 05 → `fonctions/03` |
| Refaire les tracers/impacts | 06 → `fonctions/04` |
| Refaire décalques/sprays/emotes | 07 → `fonctions/05` |
| Refaire les matériaux animés | 08 |
| Refaire les VFX UI | 09 |
| Reconstruire les assets/scènes | 10 → 11 → 13 |
| Diagnostiquer un VFX invisible | 14 → 15 |