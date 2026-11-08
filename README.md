# gRPC Server
Repository for the gRPC Server project

## Documentation

- [**Hub global** (cartographie, flux, dépendances, points d'entrée)](Documentation/README.md)
- [**Registre inter-session** (preuves, erreurs à ne pas répéter, points ouverts)](Documentation/LEDGER/README.md)
- [Fonctionnement de FrontEmu](serveur/frontemu/FONCTIONNEMENT_FR.md) / [How FrontEmu works](serveur/frontemu/FONCTIONNEMENT_EN.md)
- [Se connecter à FrontEmu - guide court](serveur/frontemu/CONNEXION_FR.md)
- [FrontEmu - documentation technique](serveur/frontemu/README_FR.md)
- [Outils d'analyse et de test](serveur/analysis/OUTILS_FR.md)

### Analyse gRPC et pool de threads

- [`grpc_csharp_ext.dll` — analyse du client retail](serveur/analysis/GRPC_CSHARP_EXT_FR.md)
- [Saturation du pool gRPC — défaut et correctif](serveur/analysis/FRONTEMU_POOL_THREADS_FR.md)
- [Échecs et fausses pistes gRPC](serveur/analysis/ECHECS_GRPC_FR.md)
- [Preuves de la validation du 29/10](demarrage/preuves/2026-10-29/README_FR.md)

### Démarrage du client retail

- [Dossier de référence — démarrage retail](demarrage/README_FR.md)
- [Chronologie du démarrage](demarrage/02_chronologie_FR.md)
- [Lancement et diagnostic](demarrage/05_lancement_et_diagnostic_FR.md)
- Copie FrontEmu de correction/test : dossier local non versionne
  (`serveur/frontemu_correction_test/README_AMELIORATIONS_FR.md`).

### Menus et UI retail

- [Index des menus retail — 15 fiches](Documentation/ui_menus/README.md)
- [Deck d'unité — modèle, persistance, écrans, 3D et scène Hangar](Documentation/deck_unite/README.md)
- [Cosmétiques - modèle, loadout 12 slots, écrans, aperçus et scènes](Documentation/cosmetiques/README.md)
- [VFX - événements, manager/pool, instanced GPU, tracers, décalques, matériaux, UI](Documentation/vfx/README.md)
- [Systèmes de gameplay - contrat, ordre d'init/update, 31 systèmes, jobs, reset](Documentation/systems/README.md)
- [Collections et component buffers - sparse sets, entity IDs, buffers de frame, sélection](Documentation/collections/README.md)
- [Signaux - bus `SignalRouter`, 86 signaux, producteurs/abonnés, ordre de distribution](Documentation/signals/README.md)
- [Capacités et combat - définitions, casters, ciblage, coûts, statuts, protos](Documentation/abilities/README.md)
- [Objectifs, FTUE et Proving Grounds - définitions, graphes Visual Scripting, cycle de vie](Documentation/objectives/README.md)
- [Animation - événements, clips, timeline, synchronisation, pont Animancer](Documentation/animation/README.md)
- [Audio - conteneurs, playback, canaux, mixage, announcer, musique](Documentation/audio/README.md)
- [EntityConfig - données d'unité, valeurs, prédicats, tables, conversion protobuf](Documentation/entity_config/README.md)
- [Fog of War et minimap - visibilité, overlay HDRP, blur, brouillard volumétrique](Documentation/fog_of_war/README.md)
- [IA managée - profils, règles floues, organisers, lien natif et runtime](Documentation/ai_managed/README.md)
- [Conditions, exigences et labels - 55 conditions, filtres, caches et lien IA](Documentation/conditions/README.md)
- [ViewModels et écrans restants - VMs, models, réglages, binding, composants](Documentation/ui_vm/README.md)
- [Carte, caméra et entrées - marqueurs, shake, entrées/signaux, colliders](Documentation/world_input/README.md)
- [Quêtes, alertes et social - quêtes, alertes/pings, données joueur](Documentation/quests_social/README.md)
- [Replay et spectateur - scaling de lecture, sélection, compteur de spectateurs](Documentation/replay/README.md)
- [Assembly-CSharp - scripts globaux (colorblind, plein écran) et infrastructure générée](Documentation/assembly_csharp/README.md)
- [RichFX - effets d'image (bloom, filtres couleur, blur, glitch, gradient)](Documentation/richfx/README.md)
- [Fixed-point et maths - Q16.16/Q32.32, vecteurs, conversions, plugins natifs](Documentation/fixed_point/README.md)
- [Utilitaires et extensions - extensions, listeners, profilage, debug IA floue, éditeur Folder](Documentation/utils/README.md)
- [Intégrations tierces - DOTween, Bindy, WebView, TextAnimator, Odin](Documentation/integrations/README.md)
- [Packages tiers - usage réel prouvé : MagicaCloth2, Flexalon, Graphy, ALINE, MEC, Tommy…](Documentation/packages/README.md)
- [Types Uncapped restants - 276 types non rattachés (utilitaires, config, composants)](Documentation/uncapped_reste/README.md)
- [Steam - init, auth, inventaire, générateurs, craft, achat, Cloud, amis, watermark](Documentation/steam/README.md)
- [Warpath (battle pass) - modèle, progression, récompenses, premium, achat de niveaux](Documentation/warpath/README.md)
- [Émulateur Steam + Warpath (implémentation de référence, 31 tests)](serveur/steam_emu/README_FR.md)
- [Shaders, matériaux et transitions](Documentation/ui_menus/shaders/README.md)
- [Services UI (bootstrap, pools, canvas, notifications)](Documentation/ui_menus/services/README.md)
- [Boot et chaîne d'affichage](Documentation/ui_menus/02_boot.md)
- [Canvas et prefabs](Documentation/ui_menus/04_canvas_et_prefabs.md)
- [Recette d'un nouvel écran](Documentation/ui_menus/08_recette_menu.md)
- [Échecs et pièges UI](Documentation/ui_menus/09_echecs_et_pieges.md)

### Pile de partie, scènes, unités et HDRP

- [Index HDRP / simulation](Documentation/HDRP/README.md)
- [Pile du client et démarrage](Documentation/HDRP/01_pile_et_boot.md)
- [Simulation native (`Simulation.dll`, `aiprogram.dll`)](Documentation/HDRP/02_simulation_native.md)
- [Scènes et cartes](Documentation/HDRP/03_scenes_et_cartes.md)
- [Unités et données](Documentation/HDRP/04_unites_et_donnees.md)
- [Menus et HUD](Documentation/HDRP/05_menus_et_ui.md)
- [HDRP et rendu](Documentation/HDRP/06_hdrp_et_rendu.md)
- [Outils d'analyse](Documentation/HDRP/07_outils.md)
- [Échecs et pièges](Documentation/HDRP/08_echecs_et_pieges.md)
- [État et limites](Documentation/HDRP/09_etat_et_limites.md)
- [Replays retail : création, stockage, chargement, lecture](Documentation/HDRP/10_replays.md)

Le retail se pilote **à la souris** : le clavier synthétique est ignoré par le
nouvel Input System. La boutique n'est pas accessible dans cet état (bouton
inactif, données Steam absentes). Les sondes Frida d'UI abandonnées sont
archivées dans
[`serveur/analysis/_archive/2026-10-28/`](serveur/analysis/_archive/2026-10-28/README_FR.md).

### Assembly RGame (client managé)

- [Index RGame — cartographie de l'assembly managée](Documentation/RGame/README.md)
- [Identité et structure](Documentation/RGame/01_identite_et_structure.md)
- [Cycle de vie et états](Documentation/RGame/02_cycle_de_vie_et_etats.md)
- [Services et composition](Documentation/RGame/03_services_et_composition.md)
- [Réseau front et partie](Documentation/RGame/04_reseau_front_et_game.md)
- [Partie, simulation et gameplay](Documentation/RGame/05_partie_simulation_et_gameplay.md)
- [Données, tables et progression](Documentation/RGame/06_donnees_tables_et_progression.md)
- [Options, variables et configuration](Documentation/RGame/07_options_variables_et_config.md)
- [UI et ViewModels](Documentation/RGame/08_ui_et_viewmodels.md)
- [Replay](Documentation/RGame/09_replay.md)
- [Plateforme, audio et télémétrie](Documentation/RGame/10_plateforme_audio_et_telemetrie.md)
- [Debug, outils et smoke tests](Documentation/RGame/11_debug_outils_et_smoke_tests.md)
- [Échecs, limites et questions ouvertes](Documentation/RGame/12_echecs_limites_et_questions.md)

### Client Unity

- [Index du client Unity](unity/README_FR.md)
- [Migration Unity 6](unity/MIGRATION_FR.md)
- [UI retail](unity/UI_REELLE_FR.md)
- [Replay visuel](unity/REPLAY_FR.md)
- [Echecs et faux departs](unity/ECHECS_FR.md)
