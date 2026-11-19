# 11 — Matrice de conformité par domaine

**But** : vérifier, domaine par domaine, que la documentation couvre les
**6 aspects exigés** — cartographie de la stack, flux d'exécution,
dépendances, points d'entrée, contraintes, exemples techniques — et donner
le fichier où chacun est traité.

**Méthode (reproductible)** : pour chaque domaine, on parcourt tous ses `.md`
et on retient la **première section** (`#`-titre) dont le libellé contient un
mot-clé de l'aspect. C'est une mesure de **présence**, pas de qualité
rédactionnelle : la qualité se vérifie en lisant la fiche pointée.

**Résultat** : **35/35** domaines couvrent les 6 aspects.

| Domaine | Fiches | Cartographie | Flux | Dépendances | Points d'entrée | Contraintes | Exemples |
|---|---:|---|---|---|---|---|---|
| `HDRP` | 14 | `HDRP/10_replays.md`:19 | `HDRP/01_pile_et_boot.md`:79 | `HDRP/14_dependances_et_points_entree.md`:1 | `HDRP/14_dependances_et_points_entree.md`:1 | `HDRP/04_unites_et_donnees.md`:280 | `HDRP/02_simulation_native.md`:109 |
| `IA_Navigation_Collisions` | 28 | `IA_Navigation_Collisions/01_architecture_ia.md`:1 | `IA_Navigation_Collisions/01_architecture_ia.md`:65 | `IA_Navigation_Collisions/11_dependances_et_points_entree.md`:1 | `IA_Navigation_Collisions/11_dependances_et_points_entree.md`:1 | `IA_Navigation_Collisions/02_moteur_fuzzy.md`:561 | `IA_Navigation_Collisions/01_architecture_ia.md`:413 |
| `RGame` | 23 | `RGame/01_identite_et_structure.md`:183 | `RGame/02_cycle_de_vie_et_etats.md`:1 | `RGame/01_identite_et_structure.md`:149 | `RGame/01_identite_et_structure.md`:199 | `RGame/04_reseau_front_et_game.md`:458 | `RGame/04_reseau_front_et_game.md`:91 |
| `abilities` | 38 | `abilities/01_cartographie_stack.md`:1 | `abilities/02_flux_execution.md`:1 | `abilities/03_dependances.md`:1 | `abilities/04_points_entree_et_extensions.md`:1 | `abilities/05_contraintes.md`:1 | `abilities/02_flux_execution.md`:46 |
| `ai_managed` | 27 | `ai_managed/01_cartographie_stack.md`:1 | `ai_managed/02_flux_execution.md`:1 | `ai_managed/03_dependances.md`:1 | `ai_managed/04_points_entree_et_extensions.md`:1 | `ai_managed/05_contraintes.md`:1 | `ai_managed/06_recettes.md`:1 |
| `animation` | 30 | `animation/01_cartographie_stack.md`:1 | `animation/02_flux_execution.md`:1 | `animation/03_dependances.md`:1 | `animation/04_points_entree_et_extensions.md`:1 | `animation/05_contraintes.md`:1 | `animation/06_recettes.md`:1 |
| `assembly_csharp` | 17 | `assembly_csharp/09_cartographie_entrees_contraintes.md`:1 | `assembly_csharp/05_dependances_et_flux.md`:1 | `assembly_csharp/05_dependances_et_flux.md`:1 | `assembly_csharp/09_cartographie_entrees_contraintes.md`:1 | `assembly_csharp/07_pieges_et_limites.md`:1 | `assembly_csharp/06_recettes.md`:1 |
| `audio` | 33 | `audio/01_cartographie_stack.md`:1 | `audio/02_flux_execution.md`:1 | `audio/03_dependances.md`:1 | `audio/04_points_entree_et_extensions.md`:1 | `audio/02_flux_execution.md`:132 | `audio/04_points_entree_et_extensions.md`:7 |
| `collections` | 31 | `collections/01_cartographie_stack.md`:1 | `collections/02_flux_execution.md`:1 | `collections/03_dependances.md`:1 | `collections/04_points_entree_et_extensions.md`:1 | `collections/00_sources_et_preuves.md`:67 | `collections/00_sources_et_preuves.md`:114 |
| `conditions` | 27 | `conditions/01_cartographie_stack.md`:1 | `conditions/02_flux_execution.md`:1 | `conditions/03_dependances.md`:1 | `conditions/04_points_entree_et_extensions.md`:1 | `conditions/05_contraintes.md`:1 | `conditions/06_recettes.md`:1 |
| `cosmetiques` | 25 | `cosmetiques/01_cartographie_stack.md`:1 | `cosmetiques/02_flux_execution.md`:1 | `cosmetiques/01_cartographie_stack.md`:169 | `cosmetiques/09_collection_et_entrees.md`:1 | `cosmetiques/00_sources_et_preuves.md`:147 | `cosmetiques/00_sources_et_preuves.md`:138 |
| `deck_unite` | 29 | `deck_unite/01_cartographie_stack.md`:1 | `deck_unite/02_flux_execution.md`:1 | `deck_unite/01_cartographie_stack.md`:192 | `deck_unite/10_chargement_unites_3d.md`:43 | `deck_unite/00_sources_et_preuves.md`:171 | `deck_unite/03_modele_de_donnees.md`:94 |
| `entity_config` | 32 | `entity_config/01_cartographie_stack.md`:1 | `entity_config/02_flux_execution.md`:1 | `entity_config/03_dependances.md`:1 | `entity_config/04_points_entree_et_extensions.md`:1 | `entity_config/05_contraintes.md`:1 | `entity_config/02_flux_execution.md`:31 |
| `fixed_point` | 19 | `fixed_point/11_cartographie_entrees_contraintes.md`:1 | `fixed_point/07_dependances_et_flux.md`:1 | `fixed_point/07_dependances_et_flux.md`:1 | `fixed_point/11_cartographie_entrees_contraintes.md`:1 | `fixed_point/09_pieges_et_limites.md`:1 | `fixed_point/08_recettes.md`:1 |
| `fog_of_war` | 30 | `fog_of_war/01_cartographie_stack.md`:1 | `fog_of_war/02_flux_execution.md`:1 | `fog_of_war/03_dependances.md`:1 | `fog_of_war/04_points_entree_et_extensions.md`:1 | `fog_of_war/05_contraintes.md`:1 | `fog_of_war/06_recettes.md`:1 |
| `integrations` | 32 | `integrations/01_cartographie_stack.md`:1 | `integrations/01_cartographie_stack.md`:76 | `integrations/03_dependances.md`:1 | `integrations/04_points_entree_et_extensions.md`:1 | `integrations/05_contraintes.md`:1 | `integrations/06_recettes.md`:1 |
| `objectives` | 36 | `objectives/01_cartographie_stack.md`:1 | `objectives/02_flux_execution.md`:1 | `objectives/03_dependances.md`:1 | `objectives/04_points_entree_et_extensions.md`:1 | `objectives/05_contraintes.md`:1 | `objectives/06_recettes.md`:1 |
| `packages` | 28 | `packages/services/01_magicacloth2.md`:19 | `packages/services/01_magicacloth2.md`:71 | `packages/05_packages_non_utilises.md`:60 | `packages/04_packages_utilises.md`:136 | `packages/00_sources_et_preuves.md`:71 | `packages/02_methode_de_preuve.md`:84 |
| `quests_social` | 17 | `quests_social/08_cartographie_entrees_contraintes.md`:1 | `quests_social/04_dependances_et_flux.md`:1 | `quests_social/04_dependances_et_flux.md`:1 | `quests_social/08_cartographie_entrees_contraintes.md`:1 | `quests_social/06_pieges_et_limites.md`:1 | `quests_social/05_recettes.md`:1 |
| `replay` | 15 | `replay/07_cartographie_entrees_contraintes.md`:1 | `replay/03_dependances_et_flux.md`:1 | `replay/03_dependances_et_flux.md`:1 | `replay/07_cartographie_entrees_contraintes.md`:1 | `replay/05_pieges_et_limites.md`:1 | `replay/04_recettes.md`:1 |
| `reseau_et_steam` | 52 | `reseau_et_steam/01_pile_et_boot.md`:1 | `reseau_et_steam/03_transport_grpc.md`:75 | `reseau_et_steam/services/03_account_service.md`:222 | `reseau_et_steam/services/12_serveur_de_reference.md`:262 | `reseau_et_steam/01_pile_et_boot.md`:329 | `reseau_et_steam/02_configuration_et_decouverte.md`:321 |
| `richfx` | 22 | `richfx/01_cartographie.md`:1 | `richfx/07_dependances_et_flux.md`:1 | `richfx/07_dependances_et_flux.md`:1 | `richfx/06_gradient_et_utilitaires.md`:34 | `richfx/09_pieges_et_limites.md`:1 | `richfx/04_blur_et_deformation.md`:47 |
| `shaders_globaux` | 10 | `shaders_globaux/01_cartographie_stack.md`:1 | `shaders_globaux/02_flux_execution.md`:1 | `shaders_globaux/03_dependances.md`:1 | `shaders_globaux/01_cartographie_stack.md`:111 | `shaders_globaux/05_contraintes.md`:1 | `shaders_globaux/06_recettes.md`:1 |
| `signals` | 29 | `signals/01_cartographie_stack.md`:1 | `signals/01_cartographie_stack.md`:76 | `signals/03_dependances.md`:1 | `signals/04_points_entree_et_extensions.md`:1 | `signals/05_contraintes.md`:1 | `signals/06_recettes.md`:1 |
| `stack` | 25 | `stack/services/00_loader.md`:8 | `stack/01_boot_et_chargement.md`:23 | `stack/01_boot_et_chargement.md`:65 | `stack/01_boot_et_chargement.md`:6 | `stack/02_transport_et_services.md`:129 | `stack/04_runtime_et_boucles.md`:92 |
| `steam` | 25 | `steam/01_cartographie_stack.md`:1 | `steam/05_generators_et_lootbox.md`:161 | `steam/01_cartographie_stack.md`:123 | `steam/12_points_entree_et_extensions.md`:1 | `steam/00_sources_et_preuves.md`:40 | `steam/13_recettes.md`:1 |
| `steam_stack` | 29 | `steam_stack/01_cartographie_stack.md`:1 | `steam_stack/02_flux_execution.md`:1 | `steam_stack/03_dependances.md`:1 | `steam_stack/04_points_entree_et_extensions.md`:1 | `steam_stack/04_points_entree_et_extensions.md`:59 | `steam_stack/04_points_entree_et_extensions.md`:22 |
| `systems` | 51 | `systems/01_cartographie_stack.md`:1 | `systems/02_contrat_et_ordre.md`:1 | `systems/03_dependances_et_services.md`:1 | `systems/01_cartographie_stack.md`:56 | `systems/00_sources_et_preuves.md`:149 | `systems/00_sources_et_preuves.md`:100 |
| `ui_menus` | 47 | `ui_menus/05_runtime.md`:9 | `ui_menus/01_pile_retail.md`:109 | `ui_menus/10_outils.md`:552 | `ui_menus/fonctions/01_pools_et_prefabs.md`:149 | `ui_menus/01_pile_retail.md`:151 | `ui_menus/08_recette_menu.md`:1 |
| `ui_vm` | 27 | `ui_vm/01_cartographie_stack.md`:1 | `ui_vm/02_flux_execution.md`:1 | `ui_vm/03_dependances.md`:1 | `ui_vm/04_points_entree_et_extensions.md`:1 | `ui_vm/05_contraintes.md`:1 | `ui_vm/06_recettes.md`:1 |
| `uncapped_reste` | 17 | `uncapped_reste/01_cartographie.md`:1 | `uncapped_reste/05_flux_entrees_contraintes.md`:1 | `uncapped_reste/05_flux_entrees_contraintes.md`:31 | `uncapped_reste/05_flux_entrees_contraintes.md`:1 | `uncapped_reste/03_pieges_et_limites.md`:1 | `uncapped_reste/02_recettes.md`:1 |
| `utils` | 31 | `utils/01_cartographie_stack.md`:1 | `utils/02_flux_execution.md`:1 | `utils/01_cartographie_stack.md`:173 | `utils/01_cartographie_stack.md`:37 | `utils/05_contraintes.md`:1 | `utils/06_recettes.md`:1 |
| `vfx` | 23 | `vfx/01_cartographie_stack.md`:1 | `vfx/02_flux_execution.md`:1 | `vfx/01_cartographie_stack.md`:104 | `vfx/12_points_entree_et_extensions.md`:1 | `vfx/00_sources_et_preuves.md`:39 | `vfx/03_evenements_et_eventowner.md`:218 |
| `warpath` | 21 | `warpath/01_cartographie_stack.md`:1 | `warpath/02_flux_execution.md`:1 | `warpath/01_cartographie_stack.md`:106 | `warpath/12_points_entree_et_contraintes.md`:1 | `warpath/02_flux_execution.md`:169 | `warpath/00_sources_et_preuves.md`:123 |
| `world_input` | 17 | `world_input/08_cartographie_entrees_contraintes.md`:1 | `world_input/04_dependances_et_flux.md`:1 | `world_input/04_dependances_et_flux.md`:1 | `world_input/01_carte_et_marqueurs.md`:7 | `world_input/06_pieges_et_limites.md`:1 | `world_input/05_recettes.md`:1 |

## Domaines sans grille canonique

Les domaines anciens (HDRP, IA, RGame, `ui_menus`, `reseau_et_steam`,
`stack`, `replay`, `packages`, `uncapped_reste`, `fixed_point`,
`quests_social`, `world_input`, etc.) n'ont pas de fichiers
`01_cartographie_stack.md` … `06_recettes.md`, mais couvrent les mêmes
aspects sous des noms fusionnés (`07_cartographie_entrees_contraintes.md`,
`09_pieges_et_limites.md`, …). La colonne « fichier:ligne » le prouve.

Deux fiches ont été créées pour combler les seuls trous mesurés :

- [`../HDRP/14_dependances_et_points_entree.md`](../HDRP/14_dependances_et_points_entree.md)
- [`../IA_Navigation_Collisions/11_dependances_et_points_entree.md`](../IA_Navigation_Collisions/11_dependances_et_points_entree.md)

## Régénérer

Le script ne lit que `Documentation/` et n'écrit que cette fiche. Mots-clés
utilisés par aspect (première section dont le titre les contient) :

| Aspect | Mots-clés |
|---|---|
| cartographie | `cartographie`, `vue d'ensemble`, `architecture`, `pile et boot` |
| flux | `flux`, `ordre d'ex`, `sequence`, `séquence`, `cycle de vie`, `boucle` |
| dependances | `dépendance`, `dependance`, `dépend de`, `modules impliqués` |
| entrees | `point d'entrée`, `points d'entrée`, `extension`, `points d'entr`, `où intervenir` |
| contraintes | `contrainte`, `limite`, `piège`, `piege` |
| exemples | `recette`, `exemple`, `signature`, `code`, `proto`, `pseudo` |
