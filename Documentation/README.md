# Documentation Battle Aces (retail 37822) — hub global

**But** : une porte d'entrée unique vers une documentation **fragmentée**, qui
permet d'**écrire du code** (pas seulement de décrire). Chaque domaine a son
propre index ; ce fichier donne la vue d'ensemble (cartographie, flux,
dépendances, points d'entrée, contraintes) et renvoie au détail.

**Mémoire inter-session** : [`LEDGER/`](LEDGER/README.md) est la source de
vérité persistante (preuves, erreurs à ne pas répéter, points ouverts, journal
des sessions). **Lire le LEDGER avant toute nouvelle session.**

---

## 1. Cartographie de la stack

Du plus bas (moteur) au plus haut (services/outils) :

| Couche | Composant | Emplacement | Documentation |
|---|---|---|---|
| Moteur | Unity `2022.3.40f1`, IL2CPP, HDRP Medium, D3D11 | build retail | [`HDRP/01_pile_et_boot.md`](HDRP/01_pile_et_boot.md) |
| Runtime managé | `GameAssembly.dll` (IL2CPP) ; assemblies `RGame`, `RGame.Generated`, `RGame.Collections`, `RGame.Util`, `RGame.UI.DoozyRuntime.Bindy`, `RGame.ObjectiveFramework`, `RGame.Interfaces`, `RGame.VariableRegister`, `RGame.ConfigLoader`, `RGame.Const`, `RGame.Instrumentation` | `Battle Aces_Data` / `DiffableCs` | [`RGame/README.md`](RGame/README.md) |
| Simulation native | `Simulation.dll` (monde, ECS, pathfinding, collisions, sérialisation carte) | `Battle Aces_Data/Plugins/x86_64` | [`HDRP/02_simulation_native.md`](HDRP/02_simulation_native.md) |
| IA native | `aiprogram.dll` (`AIStep`, `SystemFuzzyInput`, `GetAIInputAction`) ; `fuzzylogicai.dll` (non chargée en partie) | idem | [`IA_Navigation_Collisions/`](IA_Navigation_Collisions/README.md) |
| Données de jeu | protobuf `GamePb.GameData`/`GameConfig` ; flatbuffers `MapFrame` ; tables Addressables ; assets ScriptableObject | assets retail | [`reseau_et_steam/rgame_generated/`](reseau_et_steam/rgame_generated/README.md), [`HDRP/04_unites_et_donnees.md`](HDRP/04_unites_et_donnees.md) |
| Réseau client | gRPC sur HTTP/2 : `FrontService`, `GameService` | client → backend | [`reseau_et_steam/03_transport_grpc.md`](reseau_et_steam/03_transport_grpc.md) |
| Backend | 11 services (front, game, account, data, discovery, external, game manager ×2, matchmaking, party, reward) | non livré (à reconstruire) | [`reseau_et_steam/services/`](reseau_et_steam/services/README.md) |
| Steam | `steam_api64.dll` + shim ; tickets, inventaire, générateurs, craft, achat, Cloud, amis, rich presence, locale, watermark | client | [`steam/README.md`](steam/README.md) |
| Warpath (battle pass) | saison, tracks free/paid, niveaux, récompenses/claim, premium, achat de niveaux | client + serveur | [`warpath/README.md`](warpath/README.md) |
| UI | menus retail (Doozy/Bindy), canvas, prefabs, ViewModels, shaders | `ui_menus/` | [`ui_menus/README.md`](ui_menus/README.md) |
| Deck d'unité | modèle `Deck`, persistance TOML, `EditDeckScreen`, `SelectDeckUnitScreen`, aperçu 3D UI, scène Hangar + `UnitPreviewRT`, chargement des unités | `deck_unite/` | [`deck_unite/README.md`](deck_unite/README.md) |
| Cosmétiques | slots/labels/items, loadout 12 slots (profil), `SelectCosmeticScreen`, aperçus 2D/3D/vidéo, `UnitPreviewRT`/`CosmeticPreviewRT`, couleurs d'armée, emotes/sprays | `cosmetiques/` | [`cosmetiques/README.md`](cosmetiques/README.md) |
| VFX | événements, `VisualEffectManager`/pool, `InstancedVFXSystem`/binders GPU, tracers, décalques/sprays/emotes, matériaux, VFX UI, 1 098 assets VFX, scènes | `vfx/` | [`vfx/README.md`](vfx/README.md) |
| Systèmes de gameplay | 31 systèmes managés, contrat, ordre d'init/update, jobs, reset, HUD/capteurs | `systems/` | [`systems/README.md`](systems/README.md) |
| Collections / buffers | 77 types : sparse sets, entity IDs versionnés, `ComponentBuffer<T>`, buffers de frame, sélection, génériques | `collections/` | [`collections/README.md`](collections/README.md) |
| Signaux | bus `SignalRouter`, `HandlerCollection<T>`, 86 signaux : champs, producteurs, abonnés, ordre de distribution | `signals/` | [`signals/README.md`](signals/README.md) |
| Capacités / combat | 118 types + 57 protos : définitions, casters, ciblage, coûts/charges, statuts, commandes | `abilities/` | [`abilities/README.md`](abilities/README.md) |
| Objectifs / FTUE / Proving Grounds | 119 types + 207 assets + 2 StateGraph Visual Scripting : définitions, cycle de vie, unités, UI | `objectives/` | [`objectives/README.md`](objectives/README.md) |
| Animation | 51 types : configs, clips, événements, timeline, sync, pont Animancer, composants | `animation/` | [`animation/README.md`](animation/README.md) |
| Audio | 79 types : conteneurs, collections, playback, canaux, mixage, announcer, musique, localisation | `audio/` | [`audio/README.md`](audio/README.md) |
| EntityConfig | 89 types : données d'unité, valeurs, prédicats, tables, config globale, conversion protobuf, définitions | `entity_config/` | [`entity_config/README.md`](entity_config/README.md) |
| Fog of War | 33 types : visibilité, overlay HDRP, blur, minimap, brouillard volumétrique | `fog_of_war/` | [`fog_of_war/README.md`](fog_of_war/README.md) |
| IA managée | 57 types : profils, règles floues, organisers, flatbuffer, lien natif `AIProgram`, runtime | `ai_managed/` | [`ai_managed/README.md`](ai_managed/README.md) |
| Conditions et labels | 135 types : 55 conditions, exigences d'événement, labels, filtres, caches, lien IA | `conditions/` | [`conditions/README.md`](conditions/README.md) |
| ViewModels et écrans | 202 types : ViewModels de second plan, models, réglages, binding, composants, accessors | `ui_vm/` | [`ui_vm/README.md`](ui_vm/README.md) |
| Carte, caméra et entrées | 13 types : marqueurs, owner d'événements carte, shake, entrées/signaux, colliders | `world_input/` | [`world_input/README.md`](world_input/README.md) |
| Quêtes, alertes et social | 20 types : quêtes, alertes/pings, données joueur, armées, party | `quests_social/` | [`quests_social/README.md`](quests_social/README.md) |
| Replay et spectateur | 3 types : scaling de lecture, sélection du joueur spectaté, compteur de spectateurs | `replay/` | [`replay/README.md`](replay/README.md) |
| Assembly-CSharp | 92 types : scripts globaux (colorblind, plein écran, scène), infrastructure générée | `assembly_csharp/` | [`assembly_csharp/README.md`](assembly_csharp/README.md) |
| RichFX | 60 types : bloom, filtres couleur, blur/distorsion, glitch/cadrage, gradient | `richfx/` | [`richfx/README.md`](richfx/README.md) |
| Fixed-point et maths | 17 types : Q16.16/Q32.32, vecteurs, quaternions, conversions, plugins natifs | `fixed_point/` | [`fixed_point/README.md`](fixed_point/README.md) |
| Utilitaires et extensions | 48 types : extensions (tableaux, géométrie, GameObject, maths, JSON, RefLinq), listener stacks, profilage, debug IA floue, éditeur `Folder` | `utils/` | [`utils/README.md`](utils/README.md) |
| Intégrations tierces | 96 types : tweening DOTween, binding Bindy (42 transformeurs + 9 convertisseurs), WebView Vuplex, TextAnimator Febucci, attributs Odin | `integrations/` | [`integrations/README.md`](integrations/README.md) |
| Packages tiers | 82 assemblies inventoriées, 35 utilisées, 13 inertes : MagicaCloth2, Flexalon, VolumetricWarFog, UI.Compass, Graphy, SimpleFileBrowser, CommandTerminal, ALINE, MEC, Tommy | `packages/` | [`packages/README.md`](packages/README.md) |
| Outils | FrontEmu (front gRPC de test), REA/Ghidra, scripts Python, pilotes Frida | `serveur/` | [`IA_Navigation_Collisions/outils/README.md`](IA_Navigation_Collisions/outils/README.md), [`serveur/frontemu/README_FR.md`](../serveur/frontemu/README_FR.md) |

**Identité du build de référence** (voir [`LEDGER/03_preuves_et_versions.md`](LEDGER/03_preuves_et_versions.md)) :
`37822`, Unity `2022.3.40f1`, `GameAssembly.dll` SHA-256
`E59D08C0…4C7C2BDF80C4E758`.

---

## 2. Flux d'exécution global

```
[1] Boot moteur + GameAssembly (IL2CPP)
      └─ RGameInit : tables Addressables, services, FSM (14 états)
[2] Login
      └─ FrontService (gRPC) : steam_login → login_response / version_response
      └─ Account/Data/External/Reward (backend découpé ou FrontEmu monolithe)
[3] Menu
      └─ UIMenuController + UIPrefabTable + Canvas + ViewModels/Bindy
      └─ Flow graph Doozy (navigation)
[4] Matchmaking
      └─ MatchmakingService → GameManagerService → created_game (adresse/port)
[5] Entrée en partie
      └─ RGameJoiningGameState → GameServerIntegration.ProcessJoinedGame
      └─ Simulation.CreateGame :
           GameData (protobuf) ← GlobalConfigDefinition + MapMeta + GameModeConfig
           MapManager.Load → scène de carte en additif
           SimInit / SimCreateWorld → monde ECS natif
           SimGetMapFrame → tampon carte pour l'IA
           Simulation.StartSimThread
[6] Partie
      └─ boucle : SimStep (pas 25 ms) → systèmes ECS (Pathfind, Pathing, Collision, …)
      └─ aiprogram.dll : AIStep / SystemFuzzyInput / GetAIInputAction
      └─ HUD : UIInGameContent
[7] Fin de partie
      └─ game_ended → end_of_game_request/response → CommonPb.EndOfGameResponse
[8] Replay (optionnel)
      └─ GamePb.Replay (GameData + InputActions) → Replay.Load → playback
```

Détails par étape : [`LEDGER/05_cartographie_et_flux.md`](LEDGER/05_cartographie_et_flux.md)
et les fiches de chaque domaine.

---

## 3. Dépendances entre domaines

| De | Vers | Nature |
|---|---|---|
| `RGame` | `RGame.Generated` | protobuf/gRPC générés |
| `RGame` | `RGame.Collections`, `RGame.Util`, `RGame.VariableRegister`, `RGame.ConfigLoader` | services internes |
| `RGame` | `Simulation.dll` | P/Invoke (`Simulation.cs` : `SimCreateWorld`, `SimStep`, `SimGetMapFrame`, …) |
| `RGame` | `aiprogram.dll` | P/Invoke IA (`AIStep`, `GetAIInputAction`) |
| `Simulation.dll` | `aiprogram.dll` | IA native (monde IA) |
| `Simulation.dll` | `fuzzylogicai.dll` | chargement dynamique, **non chargée en partie** |
| client | `FrontService` | gRPC bidirectionnel |
| client | `GameService` | gRPC bidirectionnel (une connexion par partie) |
| front | 9 services backend | gRPC (**limite externe** : topologie non capturée, backend non livré — `LEDGER/04` §2) |
| UI | services UI | bootstrap, tables, localisation, pools, canvas, notifications |
| HDRP | shaders/matériaux | HDRP 17.6 (Unity 6) vs retail 2022 |

Matrice service par service : [`LEDGER/06_matrice_services.md`](LEDGER/06_matrice_services.md).

---

## 4. Points d'entrée (où intervenir)

| Objectif | Point d'entrée | Fiche |
|---|---|---|
| Reconstruire le backend | `serveur/frontemu` (front monolithe) + `services/` | [`reseau_et_steam/services/README.md`](reseau_et_steam/services/README.md) |
| Ajouter/étendre un service gRPC | `rgame_generated/annexes/` (contrats) + `services/` | [`reseau_et_steam/services/README.md`](reseau_et_steam/services/README.md) |
| Modifier le boot / la FSM | `RGameInit`, `RGameSingleton` | [`RGame/02_cycle_de_vie_et_etats.md`](RGame/02_cycle_de_vie_et_etats.md) |
| Ajouter un écran / menu | `UIMenuController`, `UIPrefabTable`, flow Doozy | [`ui_menus/08_recette_menu.md`](ui_menus/08_recette_menu.md) |
| Ajouter une unité | `UnitDefinition`/`EntityConfig` | [`HDRP/04_unites_et_donnees.md`](HDRP/04_unites_et_donnees.md) |
| Ajouter une carte | `MapMeta`, scène, `.cells.bytes` | [`HDRP/03_scenes_et_cartes.md`](HDRP/03_scenes_et_cartes.md) |
| Modifier l'IA / le pathfinding / les collisions | `Simulation.dll`, `aiprogram.dll` | [`IA_Navigation_Collisions/`](IA_Navigation_Collisions/README.md) |
| Modifier un shader | `ui_menus/shaders/` | [`ui_menus/shaders/README.md`](ui_menus/shaders/README.md) |
| Lire l'état de simulation (PV, position, statuts) | `ComponentBuffer<T>`, `SimFrameComponentBuffers` | [`collections/services/07`](collections/services/07_componentbuffer.md), [`collections/services/10`](collections/services/10_simframe_buffers.md) |
| Publier/écouter/ajouter un signal | `SignalRouter`, `AddSignalReceiver<T>` | [`signals/04`](signals/04_points_entree_et_extensions.md), [`signals/fonctions/05`](signals/fonctions/05_ajouter_un_signal.md) |
| Ajouter/modifier une capacité | `AbilityDefinition`, `AbilityCasterFactory`, `AbilityGroup.CastType` | [`abilities/04`](abilities/04_points_entree_et_extensions.md), [`abilities/fonctions/02`](abilities/fonctions/02_caster_factory.md) |
| Ajouter une étape FTUE/objectif | `ObjectiveDefinition`, `ObjectiveController`, StateGraph | [`objectives/04`](objectives/04_points_entree_et_extensions.md), [`objectives/10`](objectives/10_assets_et_graphes.md) |
| Ajouter une animation/événement | `AnimationEventConfig`, `CommonAnimationComponent`, Animancer | [`animation/04`](animation/04_points_entree_et_extensions.md), [`animation/10`](animation/10_animancer_et_bridge.md) |
| Ajouter un son / un canal / une musique | `AudioContainer`, `AudioEventConfig`, `AudioManager`, `MusicManager` | [`audio/04`](audio/04_points_entree_et_extensions.md), [`audio/11`](audio/11_mixage_et_canaux.md), [`audio/12`](audio/12_announcer_et_musique.md) |
| Ajouter une valeur, un prédicat, une définition ou un convertisseur | `IEntityConfig*`, `IntKey`, `IntTable`, `BaseToProto` | [`entity_config/04`](entity_config/04_points_entree_et_extensions.md), [`entity_config/11`](entity_config/11_tables_et_integer_element.md), [`entity_config/12`](entity_config/12_conversion_config.md) |
| Ajouter un mode de visibilité / une unité voyante | `FogOfWarManager`, `VisibilityRendererCompute`, `FogOfWarQuality` | [`fog_of_war/04`](fog_of_war/04_points_entree_et_extensions.md), [`fog_of_war/09`](fog_of_war/09_fogofwar_manager.md) |
| Ajouter une règle IA / un profil / un organiser | `AIFuzzyTuning`, `IRuleOrganizer`, `AIProfile`, `AIManager` | [`ai_managed/04`](ai_managed/04_points_entree_et_extensions.md), [`ai_managed/10`](ai_managed/10_regles_et_organizers.md), [`ai_managed/11`](ai_managed/11_lien_natif.md) |
| Ajouter une condition / un filtre de label / une exigence | `Condition`, `LabelFilter`, `IEventRequirement`, `EvaluateRequirement` | [`conditions/04`](conditions/04_points_entree_et_extensions.md), [`conditions/09`](conditions/09_contrat_conditions.md), [`conditions/10`](conditions/10_conditions_par_domaine.md) |
| Ajouter un ViewModel / un réglage / un convertisseur | `Initialize`/`Inject`/`RefreshViewModel`, `OptionSettingModel`, `ConverterRegistry` | [`ui_vm/04`](ui_vm/04_points_entree_et_extensions.md), [`ui_vm/09`](ui_vm/09_viewmodels.md), [`ui_vm/11`](ui_vm/11_binding_et_convertisseurs.md) |
| Ajouter un marqueur / une entrée remappable | `MapMarkerDefExtension`, `SignalInputAction`, `BindButtonToInputAction`, `ColliderFilter` | [`world_input/01`](world_input/01_carte_et_marqueurs.md), [`world_input/03`](world_input/03_entrees_et_bindings.md) |
| Ajouter une commande/debug | terminal, smoke tests | [`RGame/11_debug_outils_et_smoke_tests.md`](RGame/11_debug_outils_et_smoke_tests.md) |
| Étendre/émuler Steam | `SteamInventory`, `steam_api64.dll`, `serveur/steam_emu/` | [`steam/12_points_entree_et_extensions.md`](steam/12_points_entree_et_extensions.md) |
| Étendre le battle pass | `BattlePassRuntime`, `ProgressionRuntime`, `SeasonRuntime` | [`warpath/09_recettes.md`](warpath/09_recettes.md) |
| Obtenir un cosmétique | `Reward`/`Entitlement`, coffres, craft | [`warpath/08_acquisition_cosmetiques.md`](warpath/08_acquisition_cosmetiques.md) |
| Ajouter/modifier un VFX | `VisualEffectEventConfig`, `EventCollection`, `InstancedVFXEventConfig` | [`vfx/03_evenements_et_eventowner.md`](vfx/03_evenements_et_eventowner.md), [`vfx/12_points_entree_et_extensions.md`](vfx/12_points_entree_et_extensions.md) |
| Étendre le rendu VFX GPU | `InstancedVFXSystem`, `VFXAttachBinder` | [`vfx/05_instanced_vfx_et_binders.md`](vfx/05_instanced_vfx_et_binders.md) |

---

## 5. Contraintes

1. **Unity 2022.3.40f1** pour le retail ; le projet cible Unity 6 / HDRP 17.6
   n'est **pas** une preuve du retail.
2. **IL2CPP** : `RGame.dll` exporté a des **corps IL vides** (stubs) ; les
   preuves d'exécution viennent de `GameAssembly.dll` désassemblé ou du runtime.
3. **Pas de PDB** : les noms viennent de la RTTI, des chaînes et du metadata.
4. **Build unique** `37822` : les VA changent à chaque mise à jour.
5. **Simulation en `Fixed` Q32.32**, pas en float ; pas de collision 3D.
6. **Steam** : ne pas utiliser un émulateur Steam comme source retail ; le
   client exige un ticket réel.
7. **gRPC** : enveloppes `ClientConsumer`/`ServerConsumer`, `MessageContext`,
   tags numériques ; ne pas réutiliser un tag.
8. **Assets** : **729/729** `.shader` exportés sont des dumps
   (`//DummyShaderTextExporter`, corps synthétisé) ; le code réel est en DXBC
   dans les bundles. Voir [`shaders_globaux/README.md`](shaders_globaux/README.md).
   Les GUID Addressables ne résolvent pas toujours.

---

## 6. Index des domaines

| Domaine | Index | État | Contenu |
|---|---|---|---|
| UI / menus | [`ui_menus/README.md`](ui_menus/README.md) | complet + services + shaders + fonctions | 15 fiches, 13 services, 12 fiches shaders, 3 fiches fonctions runtime |
| Deck d'unité | [`deck_unite/README.md`](deck_unite/README.md) | complet | 14 fiches : modèle `Deck`, persistance TOML, `EditDeckScreen`, `SelectDeckUnitScreen`, 3D UI, scène Hangar, `LoadUnitAsset`, recettes |
| Cosmétiques | [`cosmetiques/README.md`](cosmetiques/README.md) | complet | 15 fiches + 9 fonctions : slots/labels/items, loadout 12 slots, `SelectCosmeticScreen`, aperçus 2D/3D/vidéo, RT, couleurs d'armée, emotes/sprays |
| HDRP / scènes / unités / replays | [`HDRP/README.md`](HDRP/README.md) | complet | 13 fiches (dont exports natifs, unités Addressables, dépendances/points d'entrée) |
| **Shaders (global)** | [`shaders_globaux/README.md`](shaders_globaux/README.md) | complet | 9 fiches : 729 shaders inventoriés, 540 noms, 10 familles, recette générique + 5 cas |
| Assembly managée | [`RGame/README.md`](RGame/README.md) | cartographie + fonctions | 12 fiches + `fonctions/` (9 fiches) |
| Réseau / Steam / backend | [`reseau_et_steam/README.md`](reseau_et_steam/README.md) | complet | 10 fiches + 11 services + serveur de référence + annexes protobuf |
| Steam | [`steam/README.md`](steam/README.md) | complet | 18 fiches + 5 fonctions : init/auth/inventaire/générateurs/craft/achat/Cloud/amis/presence/locale/watermark/scènes/pont d'inventaire |
| Stack Steam native | [`steam_stack/README.md`](steam_stack/README.md) | complet | 9 transverses + 11 services + 4 fonctions : proxy, Facepunch, caches, entitlements, monnaie, bundles/générateurs, microtxn, Cloud, amis, locale |
| Stack du jeu (par service) | [`stack/README.md`](stack/README.md) | complet | 6 transverses + 15 services : boot, transport gRPC, front, game, discovery, account, data, external, game manager, matchmaking, party, reward, BI, données, simulation, présentation |
| Warpath (battle pass) | [`warpath/README.md`](warpath/README.md) | complet | 12 fiches + 5 fonctions : modèle, progression, récompenses, premium, achat de niveaux, UI, acquisition cosmétiques |
| VFX | [`vfx/README.md`](vfx/README.md) | complet | 16 fiches + 5 fonctions : événements, manager/pool, instanced GPU, tracers, décalques/sprays/emotes, matériaux, UI, assets, scènes |
| Systèmes de gameplay | [`systems/README.md`](systems/README.md) | complet | 9 fiches transverses + 31 fiches système + 2 non enregistrés + settings + 5 fonctions : contrat, ordre, dépendances, recettes |
| Collections / buffers | [`collections/README.md`](collections/README.md) | complet | 9 fiches transverses + 14 fiches de service (77 types) + 5 fonctions : sparse sets, entity IDs, buffers de composants, frame de simulation, sélection |
| Signaux | [`signals/README.md`](signals/README.md) | complet | 9 fiches transverses + 12 fiches de service (86 types) + 5 fonctions : bus, ordre de distribution, cycle d'abonnement, carte producteurs/abonnés |
| Capacités / combat | [`abilities/README.md`](abilities/README.md) | complet | 15 fiches transverses + 12 fiches de service (118 types) + 6 fonctions + annexes protos/flatbuffers : cast, ciblage, coûts, statuts |
| Objectifs / FTUE / Proving Grounds | [`objectives/README.md`](objectives/README.md) | complet | 14 fiches transverses + 11 fiches de service (119 types) + 7 fonctions + annexe graphes : définitions, cycle de vie, unités Visual Scripting, UI, 207 assets |
| Animation | [`animation/README.md`](animation/README.md) | complet | 13 fiches transverses + 8 fiches de service (51 types) + 5 fonctions + annexe Animancer : événements, clips, timeline, sync, composants |
| Audio | [`audio/README.md`](audio/README.md) | complet | 14 fiches transverses + 10 fiches de service (79 types) + 6 fonctions : conteneurs, playback, canaux, mixage, announcer, musique |
| EntityConfig | [`entity_config/README.md`](entity_config/README.md) | complet | 15 fiches transverses + 8 fiches de service (89 types) + 6 fonctions : valeurs, prédicats, tables, conversion, définitions |
| Fog of War / minimap | [`fog_of_war/README.md`](fog_of_war/README.md) | complet | 15 fiches transverses + 6 fiches de service (33 types) + 5 fonctions : visibilité, overlay, minimap, volumétrique |
| IA managée | [`ai_managed/README.md`](ai_managed/README.md) | complet | 13 fiches transverses + 6 fiches de service (57 types) + 5 fonctions : profils, règles, flatbuffer, lien natif, runtime |
| Conditions et labels | [`conditions/README.md`](conditions/README.md) | complet | 13 fiches transverses + 6 fiches de service (135 types) + 5 fonctions : contrat, 55 conditions, labels, exigences, lien IA |
| ViewModels et écrans | [`ui_vm/README.md`](ui_vm/README.md) | complet | 13 fiches transverses + 6 fiches de service (202 types) + 5 fonctions : VMs, models/réglages, binding, composants, accessors |
| Carte, caméra et entrées | [`world_input/README.md`](world_input/README.md) | complet | 9 fiches transverses + 3 fiches de service (13 types) + 2 fonctions : marqueurs, caméra, entrées |
| Quêtes, alertes et social | [`quests_social/README.md`](quests_social/README.md) | complet | 9 fiches transverses + 3 fiches de service (20 types) + 2 fonctions : quêtes, alertes/pings, joueur/social |
| Replay et spectateur | [`replay/README.md`](replay/README.md) | complet | 8 fiches transverses + 2 fiches de service (3 types) + 2 fonctions : scaling, spectateurs |
| Assembly-CSharp | [`assembly_csharp/README.md`](assembly_csharp/README.md) | complet | 10 fiches transverses + 2 fiches de service (13 types uniques / 92 occurrences) + 2 fonctions : colorblind, plein écran |
| RichFX | [`richfx/README.md`](richfx/README.md) | complet | 12 fiches transverses + 5 fiches de service (60 types) + 2 fonctions : shader/matériau, dégradés |
| Fixed-point et maths | [`fixed_point/README.md`](fixed_point/README.md) | complet | 12 fiches transverses + 2 fiches de service (17 types) + 2 fonctions : conversions, polynômes |
| Utilitaires et extensions | [`utils/README.md`](utils/README.md) | complet | 11 fiches transverses + 12 fiches de service (48 types) + 5 fonctions : algèbre/hash, géométrie, sérialisation, listeners, filtres flous |
| Intégrations tierces | [`integrations/README.md`](integrations/README.md) | complet | 10 fiches transverses + 13 fiches de service (96 types) + 6 fonctions : DOTween, Bindy, WebView, TextAnimator, Odin |
| Packages tiers (usage réel) | [`packages/README.md`](packages/README.md) | complet | 10 fiches transverses + 11 fiches de package + 4 fonctions : preuve asset+code, verdicts des 82 assemblies, 13 packages inertes |
| Types `Uncapped` restants | [`uncapped_reste/README.md`](uncapped_reste/README.md) | complet | 5 fiches transverses + 8 fiches de service (276 types) : utilitaires, config, collections, composants — API exacte + 4 comportements prouvés |
| **Feuille de route (lots)** | [`LEDGER/09_roadmap_documentation.md`](LEDGER/09_roadmap_documentation.md) | feuille de route | **34 lots** : LOT-01 systèmes … LOT-23 types `Uncapped`, puis LOT-24→34 (backend, Steam, boutique, multi, Warpath, Proving Grounds, RewardService) — **tous terminés** ; couverture 3 720 / 3 764 (99 %) ; **44 mentions / 41 noms** hors périmètre, tous tiers ou générés ([`09`](LEDGER/09_roadmap_documentation.md) §13) |
| Émulateur Steam + Warpath | [`../serveur/steam_emu/README_FR.md`](../serveur/steam_emu/README_FR.md) | complet | implémentation Python (31 tests) + serveur HTTP + guide natif |
| IA / navigation / collisions | [`IA_Navigation_Collisions/README.md`](IA_Navigation_Collisions/README.md) | complet | 11 fiches + `fonctions/` (14 systèmes, IA native, primitives) + outils |
| Démarrage retail | [`../demarrage/README_FR.md`](../demarrage/README_FR.md) | — | chronologie, diagnostic |
| Reconstruction Unity 6 | [`../unity/README_FR.md`](../unity/README_FR.md) | — | migration, UI, replay |

---

## 7. Registre inter-session

[`LEDGER/README.md`](LEDGER/README.md) :

| Fichier | Rôle |
|---|---|
| `00_contrat_de_documentation.md` | template obligatoire de chaque fiche + règles anti-répétition |
| `01_journal_des_sessions.md` | journal daté des sessions et décisions |
| `02_erreurs_a_ne_pas_repeter.md` | pièges consolidés (tous domaines) |
| `03_preuves_et_versions.md` | build, hashes, adresses, conventions d'outils |
| `04_points_ouverts.md` | **seul** endroit où vit un point ouvert (statut : résolu / BLOCKER / PARTIAL) |
| `05_cartographie_et_flux.md` | cartographie et flux détaillés |
| `06_matrice_services.md` | matrice service → fiche → état |
| `07_plan_de_completion.md` | checklist COMPLETED/PARTIAL/BLOCKER |
| `08_inventaire_fonctions.md` | fonction → fiche de comportement (tous domaines) |
| [`09_roadmap_documentation.md`](LEDGER/09_roadmap_documentation.md) | **feuille de route** : lots P0–P3, priorités, dépendances, définition de « terminé », suivi |
| [`09_roadmap_annexes/`](LEDGER/09_roadmap_annexes/annexe_a_inventaire_types.md) | annexe A : inventaire exhaustif des types par lot ; annexe B : scripts, mesures, méthode d'audit |
| [`10_traitement_inferences.md`](LEDGER/10_traitement_inferences.md) | dispositions des mentions « inféré » (claim / limite / méthode) |
| [`11_matrice_conformite_par_domaine.md`](LEDGER/11_matrice_conformite_par_domaine.md) | **35/35** domaines couvrent les 6 aspects exigés (cartographie, flux, dépendances, entrées, contraintes, exemples) |
| [`12_audit_des_compteurs.md`](LEDGER/12_audit_des_compteurs.md) | chaque chiffre affirmé : valeur mesurée, méthode, commande de reproduction |

---

## 8. Règle de mise à jour

1. Toute nouvelle affirmation est **marquée** : prouvé / observé / inféré /
   reconstruction.
2. Toute preuve pointe vers un fichier ou une commande reproductible.
3. Un point non résolu est **inscrit dans `LEDGER/04_points_ouverts.md`** avec
   un statut ; il ne doit pas rester implicite dans une fiche.
4. Une erreur déjà rencontrée est **ajoutée à `LEDGER/02_erreurs_a_ne_pas_repeter.md`**
   avant de continuer.
5. Les fiches restent **courtes** ; on fragmente plutôt que d'allonger.
