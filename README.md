# gRPC Server
Repository for the gRPC Server project

## Documentation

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

### Client Unity

- [Index du client Unity](unity/README_FR.md)
- [Migration Unity 6](unity/MIGRATION_FR.md)
- [UI retail](unity/UI_REELLE_FR.md)
- [Replay visuel](unity/REPLAY_FR.md)
