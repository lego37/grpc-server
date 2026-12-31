# 14 — Pièges et limites

**Rôle** : regrouper les erreurs fréquentes sur la pile VFX et les limites
réelles (preuves partielles, assets absents, mesures non faites).

---

## 1. Erreurs de modèle

| Piège | Réalité |
|---|---|
| « VFX » = `ParticleSystem` | le gameplay utilise **VFX Graph** (`VisualEffect`) |
| `VisualEffectManager` crée les événements | il **pool** et **joue** |
| `EventCollection` = prefab | c'est une table → `EventConfigAsset` |
| `UnitStateEvent.EventData` = enum | `IUnitEventData` polymorphe (`SerializeReference`) |
| un tracer est un `LoopEventData` | `CreateEventHandle` lève `NotImplementedException` |
| `InstancedVFXSystem` = MonoBehaviour | `IGameplaySystem` |
| les VFX sont réseau | présentationnels, locaux |

## 2. Erreurs de pool

| Piège | Réalité |
|---|---|
| instancier un `VisualEffect` à la main | passer par `VisualEffectPool` |
| libérer sans `Release` | fuite de `PoolObject` |
| réutiliser un `PoolObject` actif | double `Play` |
| oublier `SetInvalid` (binder) | slots fantômes |
| dépasser `_bufferSize` | index hors borne |
| dépasser `MaxExpectedVFXSignals` (2048) | buffers sous-dimensionnés |

## 3. Erreurs d'événement

| Piège | Réalité |
|---|---|
| `OnceInALifeTime` = par frame | par **vie** de l'unité |
| `VisualEffect` sérialisé par nom | par `{fileID, guid}` |
| `EventRunner` = MonoBehaviour | classe injectée |
| `EventHandleManager` = simple dict | update/late-update + interruptions |
| attacher un looping via `Trigger` | passer par `TriggerUpdatableAndMonitorRequirement` |

## 4. Erreurs de scène/asset

| Piège | Réalité |
|---|---|
| chercher les VFX de partie dans `RGameMenuScene` | scènes de map |
| `RGameManagers` contient des VFX | 0 `VisualEffect` sérialisé |
| un VFX d'événement est dans la scène | dans un `EventConfigAsset` |
| GUID export = adresse | deux espaces |
| asset « absent » car introuvable dans l'export | vérifier les bundles |

## 5. Erreurs de matériau

| Piège | Réalité |
|---|---|
| modifier `sharedMaterial` | `MaterialPropertyEffectComponent` |
| swap = texture | matériau (`AssetReferenceT<Material>`) |
| `MaterialPropertyName` = chaîne | table → `PropertyId` |
| tween sans `Duration` | durée infinie |

## 6. Erreurs UI

| Piège | Réalité |
|---|---|
| `UI Particle *` = VFX Graph | shaders de `ParticleSystem` legacy |
| emote UI = texte | `VisualEffectAsset` joué |
| `UIFadeEffect` = VFX | fade de `CanvasGroup` |

---

## 7. Limites explicites

| Sujet | Statut | Raison |
|---|---|---|
| sites de `new VisualEffectManager` / `VisualEffectPool` | **résolu** | `RGameSingleton..ctor` `0x183DEA900` (TypeInfos `0x186AC51F0`, `0x186B15990`) |
| corps exact de `<ProcessUpdate>d__11.MoveNext` | **contrat** | la coroutine appelle `ReclaimVisualEffects` ; le reste est du timing |
| contenu intégral des 34 `EventConfigAsset` | **données** | volumineux ; la structure est prouvée par échantillon |
| 2 GUID de swaps hologramme (`39af84c3`, `84234e9d`) | **RESOLU (2026-11-09)** : `Unit_Hologram_Mat.mat` / `Unit_Glass_Hologram_Mat.mat`, bundle `22afcd27...` (UnityPy) | voir [`../deck_unite/09_scene_hangar_et_preview_rt.md`](../deck_unite/09_scene_hangar_et_preview_rt.md) §5.9 |
| rendu exact des VFX Graph (nodes) | **asset** | `.vfx` binaires ; le graphe est reconstructible par Unity |
| trajectoire exacte des projectiles | **simulation** | côté `Simulation.dll`, pas VFX |

Ces limites sont **explicites** : elles n'empêchent pas la reproduction du
pipeline, mais imposent de lire les assets/la simulation pour les valeurs.

---

## 8. Pièges d'outillage

| Erreur | Réalité |
|---|---|
| faire confiance à `names_index.tsv` | noms parfois ambigus (code fusionné) |
| conclure à l'absence depuis l'export | vérifier `assets_map.json` + bundles |
| confondre export et catalogue | deux GUID |
| oublier `0x180000000` | VA = base + RVA |

---

## 9. Voir aussi

- [02_flux_execution.md](02_flux_execution.md)
- [10_assets_et_addressables.md](10_assets_et_addressables.md)
- [15_verifications.md](15_verifications.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)