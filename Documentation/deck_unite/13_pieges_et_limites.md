# 13 — Pièges, erreurs et limites

**Rôle** : garder la trace de ce qui casse, de ce qui a été essayé sans succès, et de ce qui reste non prouvé. À lire avant de « corriger » une valeur.

---

## 1. Les dix erreurs qui coûtent le plus de temps

1. **Croire que le deck est un `ScriptableObject`.** C'est une classe sérialisée en JSON dans `[account] decks` du TOML.
2. **Chercher un fichier `decks.json`.** Il n'existe pas.
3. **Remplacer `SelectedDeck` par une nouvelle instance.** Utiliser `CopyFromDeck` ; sinon les ViewModels gardent l'ancienne.
4. **Coder les 8 flags de slot en dur.** Ils viennent de `GlobalConfig.DeckConfiguration`.
5. **Confondre `UnitDefinition` et `EntityConfig`.** Le premier porte le prefab/les flags, le second les stats.
6. **Instancier `UnitDefinition.PrefabAsset` directement.** Les sous-meshes/VFX/matériaux ne sont pas chargés.
7. **Appeler `UIPresentationTake` avant `LoadUnitAsset`.** Le pool n'a pas de prefab.
8. **Mettre les `3DUnit` sur le mauvais layer.** Layer 5, rendu par la caméra UI (mask 32).
9. **Utiliser `PreviewRender3DUnitConfig` dans le deck.** Le deck utilise `UIRender3DUnitConfig` (layer 5).
10. **Croire que `UnitPreviewRT` est absent.** Il est dans `8779b5…bundle`.

---

## 2. Pièges par domaine

### 2.1 Données

| Piège | Réalité |
|---|---|
| `_id: 0` est une unité | absence |
| le deck a une taille variable | 8 + 4 |
| `DeckConfiguration` est dans le code | asset `GlobalConfigDefinition._deckConfiguration` |
| `UnitType` contient le prefab | `UnitDefinition.PrefabAsset` |
| `UnitTable` suffit pour le 3D | il faut `UnitDefinition` + prefab + catalogue |
| `EntitlementKey` est optionnel | il conditionne l'affichage |

### 2.2 Persistance

| Piège | Réalité |
|---|---|
| sauvegarder dans un fichier dédié | `VariableRegister` → `[account] decks` |
| éditer le TOML à la main | échappement JSON fragile |
| utiliser `_accountService.SaveDecks` pour le local | local = `LocalDeckStorage` |
| confondre JSON et protobuf | structures différentes |
| oublier `LocalDeckStorage.Save` après `SetDeck` | perte au redémarrage |
| compter sur `RemoteDeckStorage` | classe vide |

### 2.3 UI

| Piège | Réalité |
|---|---|
| `DeckVM` crée les slots | ils sont sérialisés dans le prefab |
| `EditDeckVM.RefreshViewModel` fait quelque chose | il est vide |
| les unités se déplacent par drag | non ; passer par `SelectDeckUnitScreen` |
| `ValidateDeckVM` suffit pour lancer | il faut aussi `GameActivityVM` |
| les filtres changent la validité | non, seulement l'affichage |
| `EquipState` = `EquipErrorState` | deux enums |

### 2.4 3D dans l'UI

| Piège | Réalité |
|---|---|
| layer UI par défaut | layer 5 dédié |
| `z = 0` | `z = -100` pour compenser le canvas à 100 |
| `_renderConfig` sérialisé | vient de `ClientGlobalConfig.UIRender3DUnitConfig` |
| rendre sans `LoadUnitAsset` | prefab absent |
| `ShowUnit` immédiat | `ShowUnitAtEndOfFrame` |
| oublier `CleanupUnit` | fuite de pool |

### 2.5 Hangar

| Piège | Réalité |
|---|---|
| charger la scène à chaque preview | `_unitPreviewScene` réutilisé |
| oublier `InjectAndCreate` | scène non initialisée |
| mask caméra ≠ layer | 1024 = layer 10 |
| oublier `CheckDone` | rendu trop tôt |
| confondre GUID export/catalogue de la RT | `86f2a700…` vs `39e9649b…` |
| compter sur le cockpit | scène absente |

### 2.6 Chargement

| Piège | Réalité |
|---|---|
| instancier le prefab directement | sous-meshes/événements absents |
| ignorer `UnitLoadedResultCache` | rechargements |
| libérer sans `Release` | fuite |
| lire `2fa2…` en masse | `access violation` |
| supposer que `PrefabAsset` est exporté | AssetReference catalogue |
| confondre `Unit` (présentation) et `UnitType` (table) | types différents |

---

## 3. Approches qui n'ont pas fonctionné

| Approche | Résultat | Remplacement |
|---|---|---|
| chercher `UnitPreviewRT` dans l'export | absent | UnityPy `8779b5…bundle` |
| chercher un `.renderTexture` | absent | catalogue + UnityPy |
| utiliser `PreviewRender3DUnitConfig` pour le deck | unités invisibles | `UIRender3DUnitConfig` |
| mettre `3DUnit` sur le layer UI standard | invisibles | layer 5 + mask 32 |
| instancier `PrefabAsset` sans `LoadUnitAsset` | pas de sous-meshes | pipeline Addressables |
| croire `RemoteDeckStorage` | classe vide | `AccountService` |
| lire `IDeckStorage` | stub | `LocalDeckStorage` |
| lire les 95 555 MonoBehaviours du bundle `2fa2…` | crash | cibler `RenderTexture`/`PathID` |
| éditer le TOML à la main | corruption | passer par `VariableRegister` |

---

## 4. Limites connues

| # | Limite | Impact | Contournement |
|---:|---|---|---|
| 1 | ~~le repli exact du deck quand `SelectedDeck` est vide est inféré~~ **résolu** (`GetSelectedDeck` décodé par IL : `PremadeDecks[0]` → `Decks[0]` → deck vide nommé `"SelectedDeck"`, puis `Save`) | — | voir [04](04_persistance_et_comptes.md) §3.2 |
| 2 | ~~le format hex `Deck.ToHexString` n'est pas documenté~~ **résolu** : `u0-u1_..._a0-a1`, hex majuscule, `-` et `_`, slots de fin coupés | — | voir [fonctions/03](fonctions/03_serialisation_et_hex.md) |
| 3 | ~~les valeurs de `GlobalConfig.DeckConfiguration` ne sont pas extraites slot par slot~~ **résolu** : `_deck` lu dans l'asset (identique 2022/2026) = 2 Core, Foundry, Starforge, AdvancedFoundry, AdvancedStarforge, 2 wildcards | — | voir [03](03_modele_de_donnees.md) §2.2 |
| 4 | ~~`UnitPreviewInstance.RenderContextId` au-delà de `GetInstanceID()`~~ **résolu** : c'est `context.GetInstanceID()`, clé d'identité du demandeur | — | voir [09](09_scene_hangar_et_preview_rt.md) §5.2.1 |
| 5 | ~~la formule exacte de `CalculateViewParams` (FOV) n'est pas entièrement décodée~~ **résolue** (`2·asin(\|extents\|/\|cameraPos−lookAt\|)·180/π`, offsets `_3dUIFOVOffset` + `InGamePreviewFOVOffset` unité + cosmétique) | — | voir [09](09_scene_hangar_et_preview_rt.md) §2.2.1 |
| 6 | ~~`_cockpitSceneAsset` pointe une scène absente~~ **résolu** : la scène n'est **pas** dans le catalogue Addressables (seul `RGameMenuScene.unity` y est) ; le repli `UIMenuCanvas` est le chemin livré ; reconstruction possible (voir [09](09_scene_hangar_et_preview_rt.md) §5.9) | — | repli `UIMenuCanvas` |
| 7 | `PlayMainScreen` hérité | aucun | ne pas l'utiliser |
| 8 | le format exact des `UIEventConfigList` dépend du prefab | audio/événements | les relire |
| 9 | ~~certaines propriétés de matériaux hologramme sont des GUID sans nom~~ **résolu** : `_Hologram_Noise` = `scanline_distorted.png` (GUID export `31a687e3…`, catalogue `60dca22f…`, `Assets/RGame/Content/Basic/Textures/scanline_distorted.png`, bundle `c072a1a9…`) ; `Hologram_Subtle.mat` = `25c1b9cf…`. Les **2 swaps sont resolus (2026-11-09)** : `Unit_Hologram_Mat.mat` (`39af84c3` x2) et `Unit_Glass_Hologram_Mat.mat` (`84234e9d` x1), tous deux dans le bundle `22afcd27e427dc74c718d35a50f695e4.bundle` (UnityPy : 2 `Material` Hologram) | — | voir [`../ui_menus/shaders/03_sg_ui_hologram.md`](../ui_menus/shaders/03_sg_ui_hologram.md) §3.1 |
| 10 | le rendu exact des sous-meshes dépend des `UnitStateEvent` | VFX | charger via `LoadUnitAsset` |

---

## 5. Ne pas refaire

- Ne pas relancer les sondes Frida d'UI (crash).
- Ne pas lire le bundle `2fa2…` en masse.
- Ne pas modifier les builds ni `prompt_en_cours.txt`.
- Ne pas supprimer les `_tmp_*` archivés sans manifeste.
- Ne pas conclure qu'un asset est absent parce qu'il n'est pas dans l'export : vérifier les bundles.

---

## 6. Signaux d'alarme dans un portage

| Symptôme | Cause probable |
|---|---|
| `Deck` vide au démarrage | `LocalDeckStorage.Load` non appelé ou JSON invalide |
| slots remplis mais bouton inactif | `ValidateDeckVM` / `GameActivityVM` |
| unité dans le slot mais pas de 3D | `LoadUnitAsset` non terminé |
| unité 3D invisible | layer/mask/z |
| unité 3D noire | matériaux non restaurés / `CleanupUnit` |
| aperçu Hangar vide | scène non chargée / `RenderUnit` non appelé |
| `RawImage` blanc | RT non assignée |
| deck non sauvegardé | `SetDeck` non appelé |
| deck écrasé au redémarrage | mauvaise clé TOML |
| doublons | `ClearDuplicatesForUnitSlot` absent |

---

## 7. Voir aussi

- Sources : [00_sources_et_preuves.md](00_sources_et_preuves.md)
- Vérifications : [14_verifications.md](14_verifications.md)
- Pièges généraux UI : [`../ui_menus/09_echecs_et_pieges.md`](../ui_menus/09_echecs_et_pieges.md)
- Pièges shaders : [`../ui_menus/shaders/12_pieges_et_limites.md`](../ui_menus/shaders/12_pieges_et_limites.md)