# Points ouverts, statuts et blocages

**Règle** : un point n'est **jamais** reclassé en « limite » pour le fermer.
Il est soit `résolu` (preuve), soit `PARTIAL`/`BLOCKER` dans
[`07_plan_de_completion.md`](07_plan_de_completion.md). Ce fichier ne garde que
les **blocages réels**.

## 1. Blocages réels (justifiés)

| Sujet | Statut | Pourquoi (preuve) | Ce qui est déjà documenté |
|---|---|---|---|
| Ordre des appels backend retail | **BLOCKER** | le backend retail n'est pas dans les artefacts ; le client n'ouvre que `FrontConnection`/`GameConnection` | ordre client → front (observé), ordre FrontEmu (référence), contrats des 11 services |
| GUID Addressables non-UI | **BLOCKER** | les entrées ne sont pas dans les bundles extraits | inventaire `_ui_visual_inventory.json` ; GUID UI résolus |
| Usage réel debug / A-B | **BLOCKER** | dépend du backend retail | champs protobuf documentés, client usage partiel |
| Casse exacte des arguments CLI | **PARTIAL** | `ParseVariableArguments`/`ParseAliases` lus, mais table de clés non extraite | syntaxe `--Clé valeur` + `-frontoverride`, clés `ReplayFiles`/`ReplaySmokeTest`/… |

## 2. Points résolus (extraits du registre)

| Point | Résolution | Preuve |
|---|---|---|
| Chargement des DLL | retail `Battle Aces_Data/Plugins/x86_64/*.dll` | fichiers présents + `[PluginFunctionAttr]` |
| Création simulation `.rep` | `ReadyReplayState.Update` → `Simulation.CreateGame(recordFrames=1)` | `0x183DDF07D` |
| Sélecteur replay | aucun (overlay seulement) | absence de référence flow graph |
| `MinObstacleWidthInv` | champ exporté, aucun lecteur | `MapFrame.cs` seul |
| Bits `CollisionFilter` | bits utilisés prouvés, pas d'enum | `0x18016EE20` |
| `_Post` | sans effet retail (1 entrée) | assets |
| 710 shaders « factices » | code réel en DXBC, 8 familles décodées | `shaders/` |

## 3. Travail restant (PARTIAL, non bloqué)

Voir [`07_plan_de_completion.md`](07_plan_de_completion.md) §3 :

1. sous-fonctions natives (catégories de `PositionUpdate`, `LocalSteering`,
   `EntityVelocity`, etc.) — décompilation ;
2. GUID non-UI + debug/A-B — artefacts absents ;
3. casse des arguments CLI.

## 4. Règle d'ajout

1. Vérifier que le point n'est pas déjà résolu.
2. Statut obligatoire : `résolu` / `PARTIAL` / `BLOCKER` (pas « limite »).
3. Preuve ou raison exacte du blocage.
4. Mettre à jour [`01_journal_des_sessions.md`](01_journal_des_sessions.md) et
   [`07_plan_de_completion.md`](07_plan_de_completion.md).