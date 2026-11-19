# Inventaire des fonctions → documentation de comportement

**But** : garantir qu'**aucune fonction listée** ne reste sans description de
son fonctionnement. Pour chaque domaine, ce fichier donne la fiche qui décrit
le **rôle**, les **entrées/sorties**, l'**algorithme** et la **réimplémentation**.

**Règle** : une fonction ne peut apparaître ici que si sa fiche contient une
section « comportement / algorithme / E-S » ; une simple ligne de tableau de
noms n'est pas suffisante.

---

## 1. Simulation native (`Simulation.dll`)

| Fonction / système | Comportement documenté dans | Type |
|---|---|---|
| `fmath::Fixed` : `mul`, `add`, `sub`, `div`, `sqrt`, `rsqrt`, `recip`, `square`, `near`, `abs`, `to_int` | [`../IA_Navigation_Collisions/fonctions/00_math_fixed.md`](../IA_Navigation_Collisions/fonctions/00_math_fixed.md) | primitives |
| `SystemCollisionFilter::Step` | [`01_collision_filter.md`](../IA_Navigation_Collisions/fonctions/01_collision_filter.md) | système |
| `SystemPositionUpdate::Step` + noyau `0x18018D100` | [`02_position_update.md`](../IA_Navigation_Collisions/fonctions/02_position_update.md) | système + noyau |
| `SystemEntityVelocity::Step` + noyau `0x18017A6C0` | [`03_entity_velocity.md`](../IA_Navigation_Collisions/fonctions/03_entity_velocity.md) | système + noyau |
| `SystemSpatialClustering::Step` | [`04_spatial_clustering.md`](../IA_Navigation_Collisions/fonctions/04_spatial_clustering.md) | système |
| Ordre du sous-monde (10 systèmes, constructeur `0x1800F9100`) | [`05_pipeline_mouvement.md`](../IA_Navigation_Collisions/fonctions/05_pipeline_mouvement.md) | orchestration |
| `SystemLocalSteering::Step` + noyaux `0x180181780` / `0x180182F50` | [`06_local_steering.md`](../IA_Navigation_Collisions/fonctions/06_local_steering.md) | système + noyaux |
| `SystemCircumventObstacles::Step` + noyau `0x180168E30` | [`07_circumvent.md`](../IA_Navigation_Collisions/fonctions/07_circumvent.md) | système + noyau |
| `SystemAttackSurround::Step` (2 passes, 16 catégories) | [`08_attack_surround.md`](../IA_Navigation_Collisions/fonctions/08_attack_surround.md) | système |
| `SystemCirclingBehavior::Step` + noyau `0x180161E60` | [`09_circling.md`](../IA_Navigation_Collisions/fonctions/09_circling.md) | système + noyau |
| `SystemAreaModifier::Step` + type `AreaModifierComponent` | [`10_area_modifier.md`](../IA_Navigation_Collisions/fonctions/10_area_modifier.md) | système |
| `SystemPathValidation::Step` + noyau `0x1800F1290` | [`11_path_validation.md`](../IA_Navigation_Collisions/fonctions/11_path_validation.md) | système + noyau |
| `SystemHeight::Step` + sous-fonctions | [`12_height.md`](../IA_Navigation_Collisions/fonctions/12_height.md) | système |
| `SystemPathfind` / A\* / graphe de coins | [`../IA_Navigation_Collisions/04_pathfinding.md`](../IA_Navigation_Collisions/04_pathfinding.md) | algorithme |
| `SystemPathing` / sous-monde | [`../IA_Navigation_Collisions/04_pathfinding.md`](../IA_Navigation_Collisions/04_pathfinding.md) §5.4 | orchestration |
| `SystemCollision` / contacts / événements | [`../IA_Navigation_Collisions/05_collisions.md`](../IA_Navigation_Collisions/05_collisions.md) | système |
| Exports `SimInit`, `SimCreateWorld`, `SimDestroyWorld`, `SimStep`, `SimProcessMsg`, `SimGetMapFrame`, `SimGetMapFrameSize`, `SimGetSimFrameBuffer` | [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) | exports |

### 1.1 Comportements internes non détaillés (assumés)

| Élément | Pourquoi | Impact |
|---|---|---|
| Corps du `SystemPathfind` (851 lignes) | l'algorithme A\* est décrit dans `04` (g+h, tas min, decrease-key) ; le détail ligne-à-ligne n'apporte pas de contrat supplémentaire | aucun pour réécrire |
| Corps de `SystemCreateDebugView` | debug uniquement, sans effet simulation | aucun |
| ~~Tables polynomiales exactes des primitives `Fixed`~~ | **résolu** : les 3 tables (`0x180427070`, `0x180427110`, `0x180427190`) sont recopiées et l'algorithme Q2.30 vérifié à ≤ 1,4e-9 | — |

---

## 2. IA native (`aiprogram.dll`)

| Fonction / système | Comportement documenté dans |
|---|---|
| `AIInit`, `AICreateWorld`, `AIDestroyWorld`, `AIUpdateSimFrame`, `AIStep`, `GetAIInputAction`, `AIUpdateRule` | [`../IA_Navigation_Collisions/fonctions/13_ai_native.md`](../IA_Navigation_Collisions/fonctions/13_ai_native.md) |
| `SystemCalculateIntel`, `SystemFuzzyInput`, `SystemDefuzzify`, `SystemIssueCommand`, `SystemTacticalGroup`, `SystemEmote`, `SystemCreateDebugView` | [`13_ai_native.md`](../IA_Navigation_Collisions/fonctions/13_ai_native.md) §3 + [`../IA_Navigation_Collisions/02_moteur_fuzzy.md`](../IA_Navigation_Collisions/02_moteur_fuzzy.md) |
| Formule de pertinence (trapèze) | [`02_moteur_fuzzy.md`](../IA_Navigation_Collisions/02_moteur_fuzzy.md) §2.2 |
| Profils / decks / tunings | [`03_profils_et_assets_ia.md`](../IA_Navigation_Collisions/03_profils_et_assets_ia.md) |

---

## 3. Assembly managée `RGame` / `RGame.Generated`

**Comportement méthode par méthode** : [`../RGame/fonctions/README.md`](../RGame/fonctions/README.md)
(9 fiches : boot/init, FSM, pont `Simulation`, carte, réseau client, gameplay,
replay, données, plateforme).

| Groupe de fonctions | Comportement documenté dans |
|---|---|
| Boot, tables, FSM 14 états, transitions | [`../RGame/02_cycle_de_vie_et_etats.md`](../RGame/02_cycle_de_vie_et_etats.md) |
| Services, composition, `ServiceManager` | [`../RGame/03_services_et_composition.md`](../RGame/03_services_et_composition.md) |
| `FrontServerIntegration` / `GameServerIntegration` | [`../RGame/04_reseau_front_et_game.md`](../RGame/04_reseau_front_et_game.md) |
| `Simulation`, `RGameInstance`, unités, caméra, IA | [`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md) |
| Tables, données, progression | [`../RGame/06_donnees_tables_et_progression.md`](../RGame/06_donnees_tables_et_progression.md) |
| Options, variables, `ParseVariableArguments` / `ParseAliases` | [`../RGame/07_options_variables_et_config.md`](../RGame/07_options_variables_et_config.md) |
| UI / ViewModels / Bindy | [`../RGame/08_ui_et_viewmodels.md`](../RGame/08_ui_et_viewmodels.md) |
| Replay (`Load`, `Play`, `Seek`, `AutoSaveReplay`, FSM) | [`../RGame/09_replay.md`](../RGame/09_replay.md) + [`../HDRP/10_replays.md`](../HDRP/10_replays.md) |
| Steam, audio, télémétrie | [`../RGame/10_plateforme_audio_et_telemetrie.md`](../RGame/10_plateforme_audio_et_telemetrie.md) |
| Debug, terminal, smoke tests | [`../RGame/11_debug_outils_et_smoke_tests.md`](../RGame/11_debug_outils_et_smoke_tests.md) |

**Contrainte** : les **corps IL** de `RGame.dll` exporté sont des **stubs**.
La preuve de comportement vient de `GameAssembly.dll` (désassemblage ciblé) et
des observations runtime ; les fiches indiquent le niveau de preuve.

---

## 4. HDRP / scènes / unités / rendu

| Sujet | Comportement documenté dans |
|---|---|
| Pile et boot | [`../HDRP/01_pile_et_boot.md`](../HDRP/01_pile_et_boot.md) |
| Simulation native / `CreateGame` | [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) |
| Scènes et cartes | [`../HDRP/03_scenes_et_cartes.md`](../HDRP/03_scenes_et_cartes.md) |
| Unités et données | [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md) |
| Menus et HUD | [`../HDRP/05_menus_et_ui.md`](../HDRP/05_menus_et_ui.md) |
| HDRP et rendu (passes, volumes, shaders) | [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) |
| Outils | [`../HDRP/07_outils.md`](../HDRP/07_outils.md) |
| Replays | [`../HDRP/10_replays.md`](../HDRP/10_replays.md) |
| Exports natifs | [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) |

---

## 5. UI / menus

| Groupe | Comportement documenté dans |
|---|---|
| Pile retail, boot | [`../ui_menus/01_pile_retail.md`](../ui_menus/01_pile_retail.md), [`02_boot.md`](../ui_menus/02_boot.md) |
| Flow graph Doozy | [`../ui_menus/03_flow_graph.md`](../ui_menus/03_flow_graph.md) |
| Canvas et prefabs | [`../ui_menus/04_canvas_et_prefabs.md`](../ui_menus/04_canvas_et_prefabs.md) |
| Runtime (pools, lifecycle) | [`../ui_menus/05_runtime.md`](../ui_menus/05_runtime.md) |
| ViewModels / Bindy | [`../ui_menus/06_viewmodels_bindy.md`](../ui_menus/06_viewmodels_bindy.md) |
| Données / localisation / atlas | [`../ui_menus/07_donnees_et_localisation.md`](../ui_menus/07_donnees_et_localisation.md), [`13_atlas_et_sprites.md`](../ui_menus/13_atlas_et_sprites.md) |
| 13 services UI | [`../ui_menus/services/README.md`](../ui_menus/services/README.md) |
| Fonctions runtime UI (pools, lifecycle, navigation, popups, login) | [`../ui_menus/fonctions/README.md`](../ui_menus/fonctions/README.md) |
| Shaders (12 fiches + recettes) | [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md) |

---

## 6. Réseau / Steam / backend

| Groupe | Comportement documenté dans |
|---|---|
| Boot, transport gRPC, configuration | [`../reseau_et_steam/01_pile_et_boot.md`](../reseau_et_steam/01_pile_et_boot.md), [`02_configuration_et_decouverte.md`](../reseau_et_steam/02_configuration_et_decouverte.md), [`03_transport_grpc.md`](../reseau_et_steam/03_transport_grpc.md) |
| Contrats front | [`../reseau_et_steam/04_contrats_front.md`](../reseau_et_steam/04_contrats_front.md) |
| Contrats game / discovery | [`../reseau_et_steam/05_contrats_game_et_discovery.md`](../reseau_et_steam/05_contrats_game_et_discovery.md) |
| Steam / relais | [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md) |
| Sécurité | [`../reseau_et_steam/07_securite_et_modele_de_confiance.md`](../reseau_et_steam/07_securite_et_modele_de_confiance.md) |
| Recettes d'implémentation | [`../reseau_et_steam/08_recettes_implementation.md`](../reseau_et_steam/08_recettes_implementation.md) |
| 11 services (rôle, flux, dépendances, entrées, contraintes, recettes) | [`../reseau_et_steam/services/README.md`](../reseau_et_steam/services/README.md) |
| Comportement du serveur de référence (FrontEmu, handler par handler) | [`../reseau_et_steam/services/12_serveur_de_reference.md`](../reseau_et_steam/services/12_serveur_de_reference.md) |
| Messages / enums protobuf | [`../reseau_et_steam/rgame_generated/annexes/README.md`](../reseau_et_steam/rgame_generated/annexes/README.md) |

---

## 7. Blocages externes (seuls points non résolus)

| Point | Pourquoi il n'est pas documentable en comportement |
|---|---|
| Ordre des appels **backend retail** | le backend n'est pas livré ; seul le client et FrontEmu sont observables |
| **GUID Addressables non-UI** | les entrées ne sont pas dans les bundles extraits |
| **Usage debug / A-B** | dépend du backend retail |

Ces trois points sont listés dans
[`04_points_ouverts.md`](04_points_ouverts.md) §2 avec les approches tentées.

---

## 8. Vérification

- `_check_ui_links.py --root ui_menus deck_unite cosmetiques LEDGER HDRP` :
  **998 liens, 0 cassé**, 0 fence impaire.
- Chaque fiche de `fonctions/` contient les sections 1–7 du template
  ([`../IA_Navigation_Collisions/fonctions/README.md`](../IA_Navigation_Collisions/fonctions/README.md)).
- Chaque service backend/UI contient les rubriques cartographie, flux,
  dépendances, points d'entrée, contraintes, exemples et recette.

---

## 9. Deck d'unité et cosmétiques

| Fonction | Comportement documenté dans |
|---|---|
| `Deck.*` (`UpdateUnitSlot`, `AutoAssignAbilities`, `CopyFromDeck`, `ToHexString`…) | [`../deck_unite/fonctions/01_modele_deck.md`](../deck_unite/fonctions/01_modele_deck.md), [`03_serialisation_et_hex.md`](../deck_unite/fonctions/03_serialisation_et_hex.md) |
| `DeckUtil.*`, validation | [`../deck_unite/fonctions/02_abilities_et_validation.md`](../deck_unite/fonctions/02_abilities_et_validation.md) |
| `LocalDeckStorage`, `ClientDeckSelector`, `AccountService` | [`../deck_unite/fonctions/04_persistance_et_compte.md`](../deck_unite/fonctions/04_persistance_et_compte.md) |
| `AssetMemoryExtension.*` | [`../deck_unite/fonctions/05_chargement_assets.md`](../deck_unite/fonctions/05_chargement_assets.md) |
| `UnitPoolManager`, `UnitPool`, `Unit.*` | [`../deck_unite/fonctions/06_pools_et_unite.md`](../deck_unite/fonctions/06_pools_et_unite.md) |
| `UIUnit3DRenderer`, `Unit3DRenderer` | [`../deck_unite/fonctions/07_rendu_3d_ui.md`](../deck_unite/fonctions/07_rendu_3d_ui.md) |
| `MenuSceneManager`, `UnitPreviewScene`, `UnitPreviewVM` | [`../deck_unite/fonctions/08_scene_preview.md`](../deck_unite/fonctions/08_scene_preview.md) |
| `EditDeckVM`, `DeckVM`, `UnitDeckSlotVM` | [`../deck_unite/fonctions/09_ui_deck.md`](../deck_unite/fonctions/09_ui_deck.md) |
| `SelectDeckUnit*` | [`../deck_unite/fonctions/10_ui_selection.md`](../deck_unite/fonctions/10_ui_selection.md) |
| `LoadSaveDeckVM`, `ImportDeckVM`, `DeckRotationVM` | [`../deck_unite/fonctions/11_ui_gestion.md`](../deck_unite/fonctions/11_ui_gestion.md) |
| `Cosmetics.*`, `CosmeticDefinition.*` | [`../cosmetiques/fonctions/01_modele_cosmetic.md`](../cosmetiques/fonctions/01_modele_cosmetic.md) |
| `CosmeticsUtils.*`, `LoadProfileData`, `SaveCosmetic` | [`../cosmetiques/fonctions/02_persistance_loadout.md`](../cosmetiques/fonctions/02_persistance_loadout.md) |
| `SelectCosmeticVM`, `CosmeticItemVM` | [`../cosmetiques/fonctions/03_ui_select_cosmetic.md`](../cosmetiques/fonctions/03_ui_select_cosmetic.md) |
| `CosmeticItemPreviewVM`, aperçus | [`../cosmetiques/fonctions/04_apercu_cosmetic.md`](../cosmetiques/fonctions/04_apercu_cosmetic.md) |
| `ArmyColorsManager`, `MapArmyColors` | [`../cosmetiques/fonctions/05_couleurs_d_armee.md`](../cosmetiques/fonctions/05_couleurs_d_armee.md) |
| `EmoteSystem`, `SpraySystem` | [`../cosmetiques/fonctions/06_emotes_sprays.md`](../cosmetiques/fonctions/06_emotes_sprays.md) |
| `CosmeticsSlotItemVM`, collection | [`../cosmetiques/fonctions/07_collection_et_entrees.md`](../cosmetiques/fonctions/07_collection_et_entrees.md) |
| `CosmeticAssetExtensions`, entitlements | [`../cosmetiques/fonctions/08_assets_et_entitlements.md`](../cosmetiques/fonctions/08_assets_et_entitlements.md) |

---

## 10. Steam et Warpath

| Fonction | Comportement documenté dans |
|---|---|
| `SteamInventory.Init`, `Reset`, `RunCallbacks`, `OnSteamServersConnected/Disconnected`, `OnSteamDefinitionsUpdated` | [`../steam/fonctions/01_init_et_callbacks.md`](../steam/fonctions/01_init_et_callbacks.md) |
| `OnSteamInventoryUpdated`, `UpdateInventoryFromSteam`, `IsOwned`, `TryGetEntitlementConfig`, `ForceRefresh` | [`../steam/fonctions/02_inventaire.md`](../steam/fonctions/02_inventaire.md) |
| `RunSteamGenerator`, `FinalizeGeneratorContext` | [`../steam/fonctions/03_generators.md`](../steam/fonctions/03_generators.md) |
| `CraftItems`, `ConvertDuplicatesToCurrency`, `FinalizeConvertDuplicates`, `SplitStacksIfNecessary` | [`../steam/fonctions/04_craft_et_doublons.md`](../steam/fonctions/04_craft_et_doublons.md) |
| `StartPurchase`, `PostPurchaseTaskAsync`, `OnSteamMicroTxnAuthorizationResponse` | [`../steam/fonctions/05_achat_et_microtxn.md`](../steam/fonctions/05_achat_et_microtxn.md) |
| `SeasonRuntime.FromProto`, `BattlePassRuntime.FromProto`, `ProgressionRuntime.FromProto`, `ProgressionRewardItemRuntime.FromProto` | [`../warpath/fonctions/01_fromproto.md`](../warpath/fonctions/01_fromproto.md) |
| `UpdateProgressionLevel`, `AssignProgressionRequiredLevel` | [`../warpath/fonctions/02_updateprogressionlevel.md`](../warpath/fonctions/02_updateprogressionlevel.md) |
| `InterleaveFreeAndPaidRewardItems`, `MergeRewardsByRequiredProgress`, `GetRewardItemForLevel`, `GetAllLockedItemsToLevel`, `WereAdditionalRewardsGranted`, `GetNewlyGrantedAdditionalReward` | [`../warpath/fonctions/03_interleave_rewarditems.md`](../warpath/fonctions/03_interleave_rewarditems.md) |
| `IsSubscribed`, `SubscriptionPrice`, `UpdatePaidBattlepassPrice`, `CraftItems` | [`../warpath/fonctions/04_premium_prix.md`](../warpath/fonctions/04_premium_prix.md) |
| `ProgressionVM`, `BattlepassMainScreenVM`, `UIBattlepassPurchaseLevelsVM`, `BattlepassPostGameVM` | [`../warpath/fonctions/05_ui_progressionvm.md`](../warpath/fonctions/05_ui_progressionvm.md) |
| Émulateur (inventaire, générateurs, craft, achat, Cloud, battle pass) | [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) |

---

## 11. VFX

| Fonction | Comportement documenté dans |
|---|---|
| `EventRunner.Trigger*`, `EventHandleManager.TriggerUpdatableAndMonitorRequirement`, `VisualEffectEventConfig.Trigger/Play/CreateEventHandle` | [`../vfx/fonctions/01_event_pipeline.md`](../vfx/fonctions/01_event_pipeline.md) |
| `VisualEffectManager.Init/PlayGlobalVisualEffect/PlayVisualEffectInstance/PlayLocalVisualEffect/ReclaimVisualEffects/AssignArmyColors`, `ActiveVisualEffect.IsFinished/Release` | [`../vfx/fonctions/02_visual_effect_manager.md`](../vfx/fonctions/02_visual_effect_manager.md) |
| `InstancedVFXSystem..ctor/LateUpdate/ExecuteRootedVFXSignal/OnRootedVFXEvent`, `VFXAttachBinder` | [`../vfx/fonctions/03_instanced_vfx.md`](../vfx/fonctions/03_instanced_vfx.md) |
| `TracerEffectEventConfig.Trigger/CreateEventHandle`, `TracerSystem..ctor/OnTracerEvent/LateUpdate/ProcessState/PlayHit` | [`../vfx/fonctions/04_tracer_system.md`](../vfx/fonctions/04_tracer_system.md) |
| `SpraySystem.OnSpray/GetSprayTemplate`, `SprayFadeController.ScheduleFadeAndRelease`, `EmoteSystem.TriggerEmote`, `GroundDecalController.Awake` | [`../vfx/fonctions/05_spray_emote_decal.md`](../vfx/fonctions/05_spray_emote_decal.md) |

---

## 12. Systemes de gameplay

| Fonction | Comportement documente dans |
|---|---|
| `RGameInstance.InitSystems` | [`../systems/fonctions/01_initsystems.md`](../systems/fonctions/01_initsystems.md) |
| `RGameInstance.ProcessUpdate`, `ProcessLateUpdate`, `ResetSystems`, `Dispose` | [`../systems/fonctions/02_boucles.md`](../systems/fonctions/02_boucles.md) |
| `RGameInstance.Init`, `ISystemAccessor.GetSystem<T>`, `SetTimeScale`, `HandleApplicationQuit`, `Load/UnloadPlayerAssets` | [`../systems/fonctions/03_init_getsystem_timescale.md`](../systems/fonctions/03_init_getsystem_timescale.md) |
| Contrats `IGameplaySystem`, `IUpdateGameSystem`, `ILateUpdateGameSystem`, `IJobUpdate`, `ResetMode`, requetes | [`../systems/fonctions/04_contrats_par_interface.md`](../systems/fonctions/04_contrats_par_interface.md) |
| `TryGetMapBaseFund`, `TransferEventHandle`, `SetFloatMaterialShaderParam`, `ScheduleBatchedJobs`, `PresentAvailableSimFrame`, `UnitManager.Reset` | [`../systems/fonctions/05_helpers_partages.md`](../systems/fonctions/05_helpers_partages.md) |
| Les 31 systemes (ctor, Reset, Update/LateUpdate, handlers) | [`../systems/services/README.md`](../systems/services/README.md) |

---

## 13. Collections et component buffers

| Fonction | Comportement documenté dans |
|---|---|
| `AbstractSparseSet.Lookup`, `Add`, `GetIndex`, `TryFindIndex`, `Contains`, `Remove`, `AddUnchecked`, `RemoveUnchecked`, `Fill*`, opérations d'ensembles | [`../collections/fonctions/01_sparse_core.md`](../collections/fonctions/01_sparse_core.md) |
| `EntityIdSet.CreateVersionedId`, `GetMaskedId`, `GetVersionNum` | [`../collections/fonctions/02_entityid.md`](../collections/fonctions/02_entityid.md) |
| `UnitSelectionSet.GetSelectionLeader`, `PickBestLeader`, `CalculateCentermostUnit`, `FindControlGroupFocusUnit`, `StreamSubsetByAbilityGroup`, `GetUnitsOfType` | [`../collections/fonctions/03_selection.md`](../collections/fonctions/03_selection.md) |
| `ComponentArrayBuffer.AddValuesAndMapRange/MapRange/Remove/TryGetValue/Clear`, `ComponentBufferExtensions.Fill_Unchecked`, `ComponentLookup.Rebuild`, `SimFrameComponentBuffers.Update/FlipPerspective/Populate*`, `RingBuffer.Pop` | [`../collections/fonctions/04_component_buffers.md`](../collections/fonctions/04_component_buffers.md) |
| Constructeurs des sparse sets/data sets, capacités, `Dispose`, `MarshallForJob` | [`../collections/fonctions/05_constructeurs_et_capacites.md`](../collections/fonctions/05_constructeurs_et_capacites.md) |

---

## 14. Signaux

| Fonction | Comportement documenté dans |
|---|---|
| `SignalRouter..ctor`, `PostSignal<T>`, `PostSignal(object)`, `AddSignalReceiver<T>`, `RemoveSignalReceiver<T>` | [`../signals/fonctions/01_signalrouter_core.md`](../signals/fonctions/01_signalrouter_core.md) |
| `HandlerCollection<T>.Handle/Add/Remove/HandlePendingCollectionChanges`, `IHandlerCollection.Handle(object)` | [`../signals/fonctions/02_handler_collection_et_ordre.md`](../signals/fonctions/02_handler_collection_et_ordre.md) |
| Cycle d'abonnement (Initialize/Release, objectifs `Await`, objets poolés) | [`../signals/fonctions/03_cycle_abonnement.md`](../signals/fonctions/03_cycle_abonnement.md) |
| Carte des 86 signaux (producteurs, abonnés, retraits) | [`../signals/fonctions/04_carte_producteurs_consommateurs.md`](../signals/fonctions/04_carte_producteurs_consommateurs.md) |
| Ajouter un signal (type, producteur, abonné, tests) | [`../signals/fonctions/05_ajouter_un_signal.md`](../signals/fonctions/05_ajouter_un_signal.md) |
| Signaux morts / orphelins / génériques | [`../signals/services/12_signaux_morts_et_generiques.md`](../signals/services/12_signaux_morts_et_generiques.md) |

---

## 15. Capacités et combat

| Fonction | Comportement documenté dans |
|---|---|
| `AbilityDefinition.ToProto`, `AbilityConfig.CreateAbilityByType/FromProto` | [`../abilities/fonctions/01_ability_lifecycle.md`](../abilities/fonctions/01_ability_lifecycle.md) |
| `AbilityCasterFactory.GetAbilityCaster/InstantiateCasterForAbility` | [`../abilities/fonctions/02_caster_factory.md`](../abilities/fonctions/02_caster_factory.md) |
| `CompositeAbilityCaster.AddToStack/ProcessPointerInput` | [`../abilities/fonctions/03_composite_caster.md`](../abilities/fonctions/03_composite_caster.md) |
| `AbilityConfig.MetCost`, `CanCast`, `SimAbilityChargeExtensions.CanCast` | [`../abilities/fonctions/04_metcost_et_can_cast.md`](../abilities/fonctions/04_metcost_et_can_cast.md) |
| `TargetPassesRuntimeConstraint`, `PlaceUnitAbilityCaster.ProcessMapInput` | [`../abilities/fonctions/05_ciblage_et_placement.md`](../abilities/fonctions/05_ciblage_et_placement.md) |
| `TargetAbilityConstraintConfig.FromProto`, `StatusEffect.ToProto`, `TargetPriorityFilterConfig.FromProto` | [`../abilities/fonctions/06_conversion_proto.md`](../abilities/fonctions/06_conversion_proto.md) |

---

## 16. Objectifs, FTUE et Proving Grounds

| Fonction | Comportement documenté dans |
|---|---|
| `ObjectiveController.Init`, `StartMission`, `ProcessLateUpdate` | [`../objectives/fonctions/01_objective_controller.md`](../objectives/fonctions/01_objective_controller.md) |
| `ObjectiveOwner.EnterObjective`, `ExitObjective`, `UpdateActiveTask`, `LoadAsset`, `CleanUpTaskHistory` | [`../objectives/fonctions/02_objective_owner_enter_exit.md`](../objectives/fonctions/02_objective_owner_enter_exit.md) |
| `ObjectiveOwner.CheckConditions`, `PrewarmConditions`, `ObjectiveExtensions.RefreshIContextValue` | [`../objectives/fonctions/03_conditions_et_meta.md`](../objectives/fonctions/03_conditions_et_meta.md) |
| `ObjectiveUpdateNode.Await/GetStatus` | [`../objectives/fonctions/04_objective_update_node.md`](../objectives/fonctions/04_objective_update_node.md) |
| `EnterOpponentObjective.Await` | [`../objectives/fonctions/05_enter_opponent_objective.md`](../objectives/fonctions/05_enter_opponent_objective.md) |
| chargement des StateGraph et transitions | [`../objectives/fonctions/06_graph_loading_et_etats.md`](../objectives/fonctions/06_graph_loading_et_etats.md) |
| focus UI, tips, clavier flottant | [`../objectives/fonctions/07_ui_focus_et_tips.md`](../objectives/fonctions/07_ui_focus_et_tips.md) |

---

## 17. Animation, Animancer et événements

| Fonction | Comportement documenté dans |
|---|---|
| `AnimationEventConfig.Trigger`, `Play`, `CreateEventHandle` | [`../animation/fonctions/01_event_trigger_and_play.md`](../animation/fonctions/01_event_trigger_and_play.md) |
| `AnimationEventRunTime.PlayInternal` (Animancer) | [`../animation/fonctions/02_play_internal.md`](../animation/fonctions/02_play_internal.md) |
| `AnimationEventPostUpdater`, `AnimationSyncPostUpdater` | [`../animation/fonctions/03_post_updaters.md`](../animation/fonctions/03_post_updaters.md) |
| `CommonAnimationComponent.Play` | [`../animation/fonctions/04_common_animation_play.md`](../animation/fonctions/04_common_animation_play.md) |
| `OneOffAnimation.Play`, `AudioContainerPlayable` | [`../animation/fonctions/05_oneoff_and_audio.md`](../animation/fonctions/05_oneoff_and_audio.md) |

---

## 18. Audio, mixage, announcer et musique

| Fonction | Comportement documenté dans |
|---|---|
| `AudioManager.PlayAudio`, `CanPlaySoundEvent`, `TryGetPlaybackContext` | [`../audio/fonctions/01_play_audio.md`](../audio/fonctions/01_play_audio.md) |
| `AudioSourceManager.GetAvailableAudioSource`, `InternalUpdate`, `ActiveAudioSource.FadeIn`/`ScheduleEndTime` | [`../audio/fonctions/02_playback_sources.md`](../audio/fonctions/02_playback_sources.md) |
| `AudioContainerState.Play` (6 états), `SoundCollectionState.GetNextSoundClip` | [`../audio/fonctions/03_container_play.md`](../audio/fonctions/03_container_play.md) |
| `AudioChannelState.CanPlaySound`/`ProcessUpdate`, `AudioManager.ApplyLimitLoop` | [`../audio/fonctions/04_canaux_et_limites.md`](../audio/fonctions/04_canaux_et_limites.md) |
| `AudioEventConfig.Trigger`/`Play`/`CreateEventHandle` | [`../audio/fonctions/05_evenement_audio.md`](../audio/fonctions/05_evenement_audio.md) |
| `AnnouncerManager.PlayFTUEAnnouncerAudio`/`TriggerAlertEvent`, `MusicManager` | [`../audio/fonctions/06_announcer_et_musique.md`](../audio/fonctions/06_announcer_et_musique.md) |

---

## 19. EntityConfig, valeurs, tables et conversion

| Fonction | Comportement documenté dans |
|---|---|
| `EntityConfig.FromProto` | [`../entity_config/fonctions/01_entityconfig_fromproto.md`](../entity_config/fonctions/01_entityconfig_fromproto.md) |
| `GetAttributeValue`, `HasLabel`, `DoesSplashDamage`, `ConditionalValueMultiplier`, `PerCost`, `PerSupply`, `OverrideUnitRange` | [`../entity_config/fonctions/02_valeurs_et_predicats.md`](../entity_config/fonctions/02_valeurs_et_predicats.md) |
| `IntegerElement`, `IntKey`, `IntTable` | [`../entity_config/fonctions/03_tables_et_cles.md`](../entity_config/fonctions/03_tables_et_cles.md) |
| `GenericLabelFilter.Passes`/`PassesFilter`/`FromProto`/`ToProto`, `LabelFilterPrereq.Evaluate` | [`../entity_config/fonctions/04_label_filters.md`](../entity_config/fonctions/04_label_filters.md) |
| `GlobalConfigToProto.ToProto`, `GlobalConfig.FromProto`, `GameTimeConversion` | [`../entity_config/fonctions/05_conversion_global.md`](../entity_config/fonctions/05_conversion_global.md) |
| `ServiceDataConfigDefinition.ToProto`, `ProgressionManagementConfigDefinition.ToProto` | [`../entity_config/fonctions/06_service_data.md`](../entity_config/fonctions/06_service_data.md) |

---

## 20. Fog of War, minimap et volumétrique

| Fonction | Comportement documenté dans |
|---|---|
| `FogOfWarManager.Init` | [`../fog_of_war/fonctions/01_fogofwar_init.md`](../fog_of_war/fonctions/01_fogofwar_init.md) |
| `TrackUnits`, `RenderVisibilityMask`, `CompileVisibilityTextures` | [`../fog_of_war/fonctions/02_track_and_render.md`](../fog_of_war/fonctions/02_track_and_render.md) |
| `VisibilityRendererCompute`, `FogOfWarOverlayPass.Render`, `Blur.Apply` | [`../fog_of_war/fonctions/03_visibility_and_overlay.md`](../fog_of_war/fonctions/03_visibility_and_overlay.md) |
| `MinimapManager.Initialize`, `ProcessUpdate`, `RegisterNewUnits` | [`../fog_of_war/fonctions/04_minimap.md`](../fog_of_war/fonctions/04_minimap.md) |
| `VolumetricFogOfWar.OnEnable`, `RunSimulation`, `DoSimulation` | [`../fog_of_war/fonctions/05_volumetrique.md`](../fog_of_war/fonctions/05_volumetrique.md) |

---

## 21. IA managée, règles et lien natif

| Fonction | Comportement documenté dans |
|---|---|
| `IRuleOrganizer.GetRules`, `HQRule.get_Rules`, `AIFuzzyTuning.GetAllRules` | [`../ai_managed/fonctions/01_regles_et_getrules.md`](../ai_managed/fonctions/01_regles_et_getrules.md) |
| `AIManager.UpdateAIRuleData`, `BuildFlatBuffer`, `AIProgram.AIUpdateRule` | [`../ai_managed/fonctions/02_updateairuledata.md`](../ai_managed/fonctions/02_updateairuledata.md) |
| `AIProfile.ToProto`, `AIConfigDefinition.ToProto`, `AIManagementConfigDefinition.ToProto` | [`../ai_managed/fonctions/03_profils_to_proto.md`](../ai_managed/fonctions/03_profils_to_proto.md) |
| `AIPlayerProcess.Init`, `UpdateAI`, `AIUpdateSimData` | [`../ai_managed/fonctions/04_aiplayer_process.md`](../ai_managed/fonctions/04_aiplayer_process.md) |
| `AIProgram` (delegates), `SetFuzzyLogicDll` | [`../ai_managed/fonctions/05_ai_program.md`](../ai_managed/fonctions/05_ai_program.md) |

---

## 22. Conditions, exigences et labels

| Fonction | Comportement documenté dans |
|---|---|
| `EvaluateRequirement` (combineur AND/OR) | [`../conditions/fonctions/01_combineur.md`](../conditions/fonctions/01_combineur.md) |
| `CheckCurrentSimFrameLabelRequirement`, `PassesSimFrameLabels` | [`../conditions/fonctions/02_conditions_label.md`](../conditions/fonctions/02_conditions_label.md) |
| `FromToStateRequirement`, `ToStateRequirement`, `StateLabelRequirement` | [`../conditions/fonctions/03_exigences_etat.md`](../conditions/fonctions/03_exigences_etat.md) |
| `PresentationLabelCache.SyncSimFedLabels` | [`../conditions/fonctions/04_labels_cache.md`](../conditions/fonctions/04_labels_cache.md) |
| `AIManager.UpdateLabelBufferFromSim` | [`../conditions/fonctions/05_lien_ia.md`](../conditions/fonctions/05_lien_ia.md) |

---

## 23. ViewModels et écrans restants

| Fonction | Comportement documenté dans |
|---|---|
| Cycle `Initialize`/`Inject`/`RefreshViewModel`/`Release` | [`../ui_vm/fonctions/01_cycle_viewmodel.md`](../ui_vm/fonctions/01_cycle_viewmodel.md) |
| `BindableIntSumOperator`, `BindableIntDifferenceOperator`, `TagTextWithColorOperator` | [`../ui_vm/fonctions/02_operateurs_binding.md`](../ui_vm/fonctions/02_operateurs_binding.md) |
| `OptionSettingModel`, `FullScreenModeSettingModel`, interpolation, convertisseurs | [`../ui_vm/fonctions/03_reglages_et_convertisseurs.md`](../ui_vm/fonctions/03_reglages_et_convertisseurs.md) |
| `UIGameCompletedContent` | [`../ui_vm/fonctions/04_fin_de_partie.md`](../ui_vm/fonctions/04_fin_de_partie.md) |
| Accessors et signaux d'UI | [`../ui_vm/fonctions/05_accessors_et_signaux.md`](../ui_vm/fonctions/05_accessors_et_signaux.md) |

---

## 24. Carte, caméra et entrées

| Fonction | Comportement documenté dans |
|---|---|
| `MapMarkerDefExtension.FindMarker` | [`../world_input/fonctions/01_findmarker.md`](../world_input/fonctions/01_findmarker.md) |
| `SignalInputAction.Subscribe`/`Unsubscribe` | [`../world_input/fonctions/02_input_signaux.md`](../world_input/fonctions/02_input_signaux.md) |

---

## 25. Quêtes, alertes et social

| Fonction | Comportement documenté dans |
|---|---|
| `QuestUtil.GetResultCount` | [`../quests_social/fonctions/01_comptage_quetes.md`](../quests_social/fonctions/01_comptage_quetes.md) |
| `AlertContext.Create`, `AlertEventCreator.Initialize` | [`../quests_social/fonctions/02_alertes_pooling.md`](../quests_social/fonctions/02_alertes_pooling.md) |

---

## 26. Protos secondaires

| Fonction | Comportement documenté dans |
|---|---|
| `rgame_generated_inventory.py` (rendu des annexes) | [`../reseau_et_steam/rgame_generated/annexes/README.md`](../reseau_et_steam/rgame_generated/annexes/README.md) |
| messages / oneofs / services / infra par namespace | [`../reseau_et_steam/rgame_generated/annexes/index_services.md`](../reseau_et_steam/rgame_generated/annexes/index_services.md) |

---

## 27. Replay et spectateur

| Fonction | Comportement documenté dans |
|---|---|
| `SpectatorPlaybackScalar.GetScaledValue` | [`../replay/fonctions/01_scaled_value.md`](../replay/fonctions/01_scaled_value.md) |
| `UIObserverContent.UpdateSpectatorCount` | [`../replay/fonctions/02_spectator_count.md`](../replay/fonctions/02_spectator_count.md) |

---

## 28. Assembly-CSharp global

| Fonction | Comportement documenté dans |
|---|---|
| `Colorblindness.Setup` / `Render` | [`../assembly_csharp/fonctions/01_colorblind_render.md`](../assembly_csharp/fonctions/01_colorblind_render.md) |

---

## 29. IE.RichFX

| Fonction | Comportement documenté dans |
|---|---|
| Chargement de shader/matériau | [`../richfx/fonctions/01_shader_et_materiau.md`](../richfx/fonctions/01_shader_et_materiau.md) |
| Dégradés vers le matériau | [`../richfx/fonctions/02_gradient.md`](../richfx/fonctions/02_gradient.md) |

---

## 30. Fixed-point et maths

| Fonction | Comportement documenté dans |
|---|---|
| Conversions float/int/double ↔ fixe | [`../fixed_point/fonctions/01_conversions.md`](../fixed_point/fonctions/01_conversions.md) |
| Approximations polynomiales (`FixedUtil`) | [`../fixed_point/fonctions/02_polynomes.md`](../fixed_point/fonctions/02_polynomes.md) |

---

## 31. Utilitaires et extensions

| Fonction | Comportement documenté dans |
|---|---|
| `HashCombine`, `Normalize`, `Crc32`, `ArrayEquals`, `RemoveFromDuplicate`, `SwapAndRemoveBack` | [`../utils/fonctions/01_algebre_et_hash.md`](../utils/fonctions/01_algebre_et_hash.md) |
| `ToBoundingSphere`, `ClassifySpherePlaneIntersection`, `TestPlanesSphere`, `PopulateFrom2DRect` | [`../utils/fonctions/02_geometrie.md`](../utils/fonctions/02_geometrie.md) |
| `JsonArrayHelper.*`, `DeepClone`, `ExactlyOne*`, `HasExactlyOne`, `AllOrNothing`, `AnyOrNothing` | [`../utils/fonctions/03_serialisation.md`](../utils/fonctions/03_serialisation.md) |
| `Push`, `Pop`, `Clear`, `RegisterListeners`, `UnregisterListeners`, `CheckEqual` | [`../utils/fonctions/04_listeners.md`](../utils/fonctions/04_listeners.md) |
| `RuleNameCollection.Contains`, `FuzzyRuleFilter.Contains`, `FuzzyDebug.*`, `AIArmyDebug.Clear` | [`../utils/fonctions/05_fuzzy_debug.md`](../utils/fonctions/05_fuzzy_debug.md) |

---

## 32. Intégrations tierces

| Fonction | Comportement documenté dans |
|---|---|
| `UITweenRunner.RequestTween/Clean/RequestStop/RequestBackward`, `SequenceList.Merge` | [`../integrations/fonctions/01_uitween_lifecycle.md`](../integrations/fonctions/01_uitween_lifecycle.md) |
| `Binding.Create/Initialize/InjectContext/Release/IsValid`, `BindingCollection.Update`, `CanSendTo` | [`../integrations/fonctions/02_bindy_bind_lifecycle.md`](../integrations/fonctions/02_bindy_bind_lifecycle.md) |
| 42 transformeurs (`Transform`, `CanFormat`) | [`../integrations/fonctions/03_bindy_transform.md`](../integrations/fonctions/03_bindy_transform.md) |
| 9 convertisseurs (`CanConvert`, `Convert`, `SafeToString`) | [`../integrations/fonctions/04_bindy_convert.md`](../integrations/fonctions/04_bindy_convert.md) |
| WebView (`OnCanvasInitialized`, `OnMessageEmitted`, `OnCloseRequested`) | [`../integrations/fonctions/05_webview_messages.md`](../integrations/fonctions/05_webview_messages.md) |
| Emote (`RefreshViewModel`, `set_Dialog`, `set_IsTypeWriter`, `PlayAnimation`) | [`../integrations/fonctions/06_textanimator_typewriter.md`](../integrations/fonctions/06_textanimator_typewriter.md) |

---

## 33. Packages tiers : algorithmes de preuve

| Fonction | Comportement documenté dans |
|---|---|
| `resoudre(MonoBehaviour)` → `MonoScript` → classe (PPtr, inter-bundle) | [`../packages/fonctions/01_resolution_pptr.md`](../packages/fonctions/01_resolution_pptr.md) |
| attribution `classe → assembly` (clé `assembly|classe`) | [`../packages/fonctions/02_attribution_assembly.md`](../packages/fonctions/02_attribution_assembly.md) |
| scan d'un bundle UnityPy (`BundleFile` / `SerializedFile` / `externals`) | [`../packages/fonctions/03_scan_bundles_unitypy.md`](../packages/fonctions/03_scan_bundles_unitypy.md) |
| classement d'un package (assets × code) | [`../packages/fonctions/04_classement_package.md`](../packages/fonctions/04_classement_package.md) |

---

## 34. Types `Uncapped` restants : algorithmes prouvés

| Fonction | Comportement documenté dans |
|---|---|
| `AudioUtil.ConvertDecibelToGainMultiplier` (`0x183AFD540`) | [`../uncapped_reste/01_cartographie.md`](../uncapped_reste/01_cartographie.md) §3.1 |
| `AudioUtil.ConvertSemitoneToPlayspeedMultiplier` (`0x183AFD5D0`) | idem |
| `AudioUtil.ConvertPlayspeedMultipliterToSemitone` (`0x183AFD640`) | idem |
| `BitOperations.TrailingZeroCount` (`0x183AFE010`, De Bruijn) | [`../uncapped_reste/01_cartographie.md`](../uncapped_reste/01_cartographie.md) §3.2 |


| `FullscreenSamplesEffectSelection.InstantiateNewEffect` | [`../assembly_csharp/fonctions/02_fullscreen_effect.md`](../assembly_csharp/fonctions/02_fullscreen_effect.md) |






