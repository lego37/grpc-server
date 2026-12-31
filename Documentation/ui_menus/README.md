# Menus de Battle Aces (Beta) — documentation fragmentée

**But** : comprendre et documenter la pile retail qui charge, construit et dessine les menus de `Battle Aces (Beta) - free`, afin de pouvoir recréer n'importe quel écran (menu, popup, dialogue) avec une structure et un comportement fidèles.

**Périmètre** : build retail Unity `2022.3.40f1`, IL2CPP, `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe`, build `37822`, HDRP Medium, Direct3D 11.

**Hors périmètre** : le client Unity 6 `E:\BattleAcesPlayer\BattleAces.exe` est un autre build ; le projet Unity 6 du dépôt est une reconstruction, pas une preuve de l'architecture retail.

---

## Par où commencer

| Besoin | Fiche |
|---|---|
| Vue d'ensemble des couches | [01_pile_retail.md](01_pile_retail.md) |
| Comprendre le démarrage et l'apparition du menu principal | [02_boot.md](02_boot.md) |
| Comprendre la navigation entre écrans | [03_flow_graph.md](03_flow_graph.md) |
| Savoir quel canvas reçoit quel écran, et quels prefabs existent | [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md) |
| Comprendre le pooling, le cycle de vie et `ShowUIObject.Show` | [05_runtime.md](05_runtime.md) |
| **Comportement méthode par méthode** (pools, lifecycle, navigation, popups, login) | [fonctions/README.md](fonctions/README.md) |
| Comprendre les ViewModels et les liaisons Bindy | [06_viewmodels_bindy.md](06_viewmodels_bindy.md) |
| Comprendre les shaders, les matériaux et les transitions | [shaders/README.md](shaders/README.md) |
| Refaire un service (bootstrap, tables, pools, canvas, notifications) | [services/README.md](services/README.md) |
| Comprendre les écrans deck, boutique et battlepass | [14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) |
| **Le deck d'unité en détail** (modèle, persistance, écrans, sélection, 3D, Hangar, recettes) | [../deck_unite/README.md](../deck_unite/README.md) |
| **Les cosmétiques en détail** (slots, loadout, écrans, aperçus, RT, couleurs, emotes) | [../cosmetiques/README.md](../cosmetiques/README.md) |
| **Warpath (battle pass)** (modèle, progression, récompenses, premium, achat de niveaux, acquisition cosmétiques) | [../warpath/README.md](../warpath/README.md) |
| **Steam** (init, auth, inventaire, craft, achat, Cloud, amis, watermark) | [../steam/README.md](../steam/README.md) |
| Comprendre les dialogues d'achat, loot box, saison et post-partie | [15_dialogues_secondaires.md](15_dialogues_secondaires.md) |
| Addressables, localisation, polices/sprites, données | [07_donnees_et_localisation.md](07_donnees_et_localisation.md) |
| Comprendre les atlas et découper les sprites | [13_atlas_et_sprites.md](13_atlas_et_sprites.md) |
| Recréer un menu pas à pas | [08_recette_menu.md](08_recette_menu.md) |
| Éviter les chemins déjà cassés | [09_echecs_et_pieges.md](09_echecs_et_pieges.md) |
| Utiliser ou archiver les outils | [10_outils.md](10_outils.md) |
| État courant, preuves et questions ouvertes | [11_etat_et_verifications.md](11_etat_et_verifications.md) |
| Termes techniques | [12_glossaire.md](12_glossaire.md) |

---

## État des fiches

| Fiche | Rôle | État |
|---|---|---|
| `01_pile_retail.md` | Cartographie des couches et des types clés | Complet |
| `02_boot.md` | Chaîne `RGameInit → PersistentManagersSO → RGameManagers → UIMenuController → MainMenu` | Complet |
| `03_flow_graph.md` | Graphe Doozy, nœuds, ports, `ButtonId`, navigation | Complet |
| `04_canvas_et_prefabs.md` | Canvas, `CanvasType`, `UIPrefabTable`, anatomie des prefabs | Complet |
| `05_runtime.md` | Contrôleurs, pooling, cycle de vie, modales | Complet |
| `06_viewmodels_bindy.md` | ViewModels, modèles, bindings Bindy | Complet |
| `07_donnees_et_localisation.md` | Addressables, localisation, polices/sprites | Complet pour la structure et l'audit ; 5 collections exportées, 24 restantes ; sprites non addressables partiels |
| `08_recette_menu.md` | Recette générique + exemples concrets | Complet |
| `09_echecs_et_pieges.md` | Approches qui n'ont pas fonctionné et pièges | Complet |
| `10_outils.md` | Outils d'analyse, usage, archive | Complet |
| `11_etat_et_verifications.md` | Journal d'état, preuves, questions ouvertes | Vivant |
| `12_glossaire.md` | Définitions | Complet |
| `13_atlas_et_sprites.md` | Atlas, pages, crop, `settingsRaw`, maillages | Complet (5 atlas, 813 sprites) |
| `14_ecrans_deck_shop_battlepass.md` | `EditDeckScreen`, `ShopMainScreen`, `BattlepassMainScreen` : structure, Bindy, classes | Complet pour les trois écrans ; dialogues secondaires traités dans la fiche 15 |
| `15_dialogues_secondaires.md` | 22 dialogues d'achat, loot box, battlepass, post-partie et communs : structure, Bindy, déclencheurs, localisation | Complet pour l'inventaire, les liaisons et les déclencheurs (4 prouvés, 5 non ouverts dans ce build) |

### Sous-dossiers

| Dossier | Rôle | État |
|---|---|---|
| [`shaders/`](shaders/README.md) | shaders, matériaux, composition HDRP, animations et transitions (12 fiches) | Complet |
| [`services/`](services/README.md) | services UI : bootstrap, tables, Addressables, localisation, catalogue, pools, cycle de vie, navigation, flow graph, popups, connexion, canvas, notifications (README + 13 fiches) | Complet |
| [`fonctions/`](fonctions/README.md) | comportement méthode par méthode : pools/prefabs, lifecycle/navigation, popups/login (3 fiches, désassemblage annoté) | Complet |

### Dossier associé

| Dossier | Rôle | État |
|---|---|---|
| [`../deck_unite/`](../deck_unite/README.md) | **deck d'unité** : modèle `Deck`, persistance TOML, `EditDeckScreen`, `SelectDeckUnitScreen`, aperçu 3D dans l'UI, scène Hangar + `UnitPreviewRT`, chargement des unités 3D, recettes (14 fiches) | Complet |
| [`../cosmetiques/`](../cosmetiques/README.md) | **cosmétiques** : slots/labels/items, loadout 12 slots (profil serveur), `SelectCosmeticScreen`, aperçus 2D/3D/vidéo, `UnitPreviewRT`/`CosmeticPreviewRT`, couleurs d'armée, emotes/sprays (15 fiches + 9 fonctions) | Complet |

---

## Niveau de preuve

| Niveau | Signification | Exemples |
|---|---|---|
| **Prouvé** | Lu dans un asset, un dump ou un désassemblage | `MainMenu` id `1`, `UIMenuCanvas` 2086,9565 × 1173,913, `ShowUIObject.Show` appelle `TakeByKey` |
| **Prouvé (désassemblage)** | Lu dans un binaire, même sans source C# | `MenuSceneManager.IsCockpitLoaded` (`0x3B6F910`) ; repli `CanvasType.World*` → `UIMenuCanvas` |
| **Reconstruction** | Code du projet Unity 6, utile pour tester mais non retail | `MenuController`, `ScreenCatalog`, prefabs instanciés à la main |

Aucune affirmation de ce dossier n'est « inférée » : chaque point est prouvé par
un asset, un désassemblage ou une observation ; ce qui n'est pas observable est
classé en limite externe (`05_audit_inference.md` : 0 claim).

---

## Conventions

- `id` : identifiant `UIPrefabTable._id` (entier).
- `canvas` : valeur de `CanvasType` (`Popup=0`, `Menu=1`, `Dialog=2`, `Notification=3`, `WorldCenter=4`, `WorldLeft=5`, `WorldRight=6`).
- `ButtonId` : couple `Category/Name` d'un signal Doozy. Exemple : `MainMenu/OptionMenu`.
- `fileID` de script : identifiant stable du MonoBehaviour dans les exports AssetRipper. Il sert de clé de correspondance entre 2022 et 2026.
- Les chemins `Assets/...` sont ceux du projet exporté ; les adresses Addressables sont dans `catalog.json`.
- Les valeurs de RectTransform sont en unités locales du prefab, pas en pixels écran.

---

## Ce qui est prouvé, ce qui est une limite

**Prouvé** :
- la chaîne de boot et l'apparition du menu principal ;
- les 31 nœuds et 35 arêtes du `GlobalMenuFlowGraph`, avec les `ButtonId` exacts ;
- les 131 entrées de `UIPrefabTable` ;
- l'anatomie de `MainMenu`, `OptionsMenu` et `PlayMainScreen` ;
- les liaisons Bindy du menu principal, des options, de `EditDeckScreen`, de `ShopMainScreen` et de `BattlepassMainScreen` ;
- l'inventaire des 22 dialogues secondaires (134 composants liés, 299 liaisons, 415 cibles), leurs classes racines et leurs liens d'ouverture prouvés ;
- le repli des canvas `World*` vers `UIMenuCanvas` quand le cockpit est absent ;
- les polices Tomorrow et les tables de localisation (29 collections, 16 locales, 1 504 IDs, 1 503 clés, 13 973 entrées) ;
- les 5 atlas de sprites, 18 pages et 813 sprites, dont `MenuSpriteAtlas` (228 sprites, 13 pages) et la formule de découpe ;
- la pile de rendu des menus (shaders UI, matériaux, composition HDRP) et les transitions `Doozy.Runtime.Reactor.Animators.UIAnimator` ;
- les services UI : répartition des 50 tables (`12` pré-menu, `37` complètes, `1` en fond), les 8 buckets d'`AssetMemoryManager`, les 10 canvas, la localisation (`LocalizeStringBindTMP`), le pool `UIPoolManager`, la navigation, les popups et les notifications.

**Limites de méthode** (détail dans [`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md)) :
- le contenu textuel des 24 collections non exportées (5 sont dans `_loc_ui_menus.json`, dont `OptionsMenu`, `PlayMain`, `EditDeck`, `Shop` et `Battlepass`) ;
- les sprites hors atlas et les matériaux non addressables ;
- le statut réel de `PlayMainScreen` (hérité/inutilisé — **limite**) ;
- les cinq dialogues catalogués mais jamais ouverts (`38`, `43`, `44`, `45`, `75`) : **non utilisés en retail** ; aucun déclencheur sérialisé ni code identifié (voir [15_dialogues_secondaires.md](15_dialogues_secondaires.md) § 8.2).

**À ne pas refaire** : les sondes Frida d'UI et la lecture massive des 95 555 MonoBehaviours du bundle `2fa2…` (voir [09_echecs_et_pieges.md](09_echecs_et_pieges.md)).

---

## Sources principales

- `E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1\ExportedProject\Assets\`
- `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\`
- `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\`
- `E:\Battle Aces (Beta)\work\DiffableCs\`
- `E:\Battle Aces (Beta)\work\serveur\analysis\`
- `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json`

Dernière mise à jour : 2026-11-05.
