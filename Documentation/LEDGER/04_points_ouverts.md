# Points ouverts et limites

**Règle** : ce fichier est le **seul** endroit où un point non résolu peut
exister. Un point est soit `résolu`, soit `limite` (non actionnable avec les
artefacts disponibles). Il ne doit **pas** rester de point implicite dans une
fiche.

## 1. Points actionnables restants

**Aucun.** Tous les points identifiés ont été soit résolus, soit classés
`limite` ci-dessous avec une justification vérifiable.

## 2. Limites de méthode (non actionnables)

| Sujet | Statut | Pourquoi | Impact |
|---|---|---|---|
| Emplacement de chargement de `RGame.dll`/`Simulation.dll` dans le player | **limite** | le player retail complet n'est pas dans le dépôt ; le player reconstruit n'a pas la même disposition | aucun sur l'authoring |
| Corps réels de `RGame.dll` retail | **limite** | l'assembly exportée a des corps IL vides (stubs) | preuves d'exécution via `GameAssembly.dll` |
| 710/728 shaders exportés factices | **limite** | export AssetRipper incomplet | rendu 3D HDRP non reproductible à l'identique |
| GUID Addressables non résolus | **limite** | entrées non extraites | certains assets semblent absents à tort |
| Chemin exact de création de simulation pour un `.rep` | **limite** | `Replay.Load` ne l'appelle pas ; l'ordonnancement n'est pas capturé | playback retail non automatisable sans instrumentation |
| Sélecteur retail de replay local | **limite** | `ReplayUI` est un overlay, pas un navigateur | pas de recette retail de sélection |
| Ordre exact des appels backend retail | **limite** | le backend retail n'est pas disponible ; aucune capture des flux Account/Data/Party/Matchmaking/Reward/External/GameManager | les contrats de messages sont prouvés ; le montage est inféré |
| Propriétaire de `RewardConnection` en fin de partie | **limite** | serveur de jeu ou front, les deux ont l'objet | deux montages décrits |
| Frontière `AccountService` / `DataService` | **limite** | messages presque identiques | les deux exposent les mêmes contrats |
| Usage réel des champs debug / A/B | **limite** | pas de backend retail | champs documentés, non exercés |
| Noms d'arguments CLI de replay | **limite** | adresse partagée non désassemblable | comportement prouvé par les lectures, pas les noms |
| `MinObstacleWidthInv` | **résolu** | champ exporté, aucun lecteur runtime | aucun |
| Bits de `CollisionFilterComponent` | **résolu** | aucune enum dans le binaire ; bits utilisés prouvés | catégories anonymes |
| Pliage `OperatorMode` / `_Post` | **limite** | évaluateur natif inliné, jeu fermé | conventions documentées ; sans effet sur les règles retail à 1 entrée |

## 3. Registre des résolutions (IA / navigation / collisions)

| Point | Résolution |
|---|---|
| Formule floue | `FuzzySet::CalculatePertinence`, trapèze, `GameAssembly+0x3B16900` |
| `FootprintComponent` | rayon = `UnitRadius` ; carré dérivé ; `+0x08/+0x24..` résidus |
| `CollidedComponent` | `a` tâche, `b` index contact, `c` nombre, `d` profondeur |
| `dt` / tick | `dt=0.025 s` = pas de simulation ; 2 pas par frame |
| `EdgeAirSpace` | champ d'authoring, absent du protobuf `MapConfig` |
| `0x87D08F8F` | `ClassPool<std::vector<Entity>>` |
| Second graphe de `Step` | taskflow |
| Bits `+0x25` 3-4 | jamais posés |
| Loader grille → nœuds | localisé (`SimCreateWorld → 0x180033120 → 0x180041690`) |
| `MinObstacleWidthInv` | export-only |
| `ClosestContainedPositionTo` | API managée, hors solveur natif |

## 4. Comment ajouter un point

1. Vérifier qu'il n'est pas déjà `résolu` ou `limite` ici.
2. L'inscrire avec : sujet, statut, **preuve/justification**, impact.
3. Mettre à jour [`01_journal_des_sessions.md`](01_journal_des_sessions.md).
4. Si c'est une erreur de méthode, l'ajouter aussi à
   [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md).

---

## 5. Sections « ouvert » des fiches de domaine (consolidées)

Les fiches de domaine gardent leurs listes locales pour le contexte, mais le
**statut fait foi ici**. Toute liste locale est une liste de **limites**
(artefacts absents), pas un TODO.

| Fiche | Section locale | Statut |
|---|---|---|
| `HDRP/09_etat_et_limites.md` | §5 | limites (DLL, shaders, GUID, replay) |
| `HDRP/10_replays.md` | §9 | limites (création sim `.rep`, sélecteur) |
| `RGame/12_echecs_limites_et_questions.md` | §8 | limites (stubs IL, CLI) |
| `reseau_et_steam/09_echecs_et_pieges.md` | §8 | limites (backend retail absent) |
| `reseau_et_steam/10_etat_limites_et_questions.md` | §5 | limites (topologie backend) |
| `reseau_et_steam/services/README.md` | §9 | limites (ordre backend, propriétaire Reward) |
| `ui_menus/11_etat_et_verifications.md` | §3/§9 | limites (collections non exportées, dialogues inutilisés) |
| `ui_menus/README.md` | « limites » | limites (idem) |
| `demarrage/08_etat_et_reste_a_faire_FR.md` | §5/§7 | limites (diagnostic retail) |
| `serveur/frontemu/README_FR.md` | « points ouverts » | limites (comportement backend) |
| `serveur/analysis/ECHECS_GRPC_FR.md` | §4 | limites (pool gRPC) |