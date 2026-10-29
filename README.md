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

### Parcours retail documenté (28/10/2026)

- [Index du parcours retail](retail/README_FR.md)
- [Menu principal](retail/01_menu_principal_FR.md)
- [Unit Deck](retail/02_deck_FR.md)
- [Cosmétiques](retail/03_cosmetiques_FR.md)
- [Warpath / Season 0](retail/04_warpath_FR.md)
- [Boutique — absence et cause](retail/05_boutique_FR.md)
- [1v1, menu en jeu et concession](retail/06_1v1_et_abandon_FR.md)
- [Replay local](retail/07_replay_FR.md)
- [Échecs, pièges et fausses pistes](retail/08_echecs_et_pieges_FR.md)
- [Preuves du 28/10](retail/preuves/2026-10-28/)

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
