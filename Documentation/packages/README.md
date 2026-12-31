# Packages tiers : présence, usage réel et exclusion (LOT-22)

**But** : répondre de façon **prouvée** à une question que la lecture du C# ne
tranche pas : *tel package livré dans le build est-il réellement utilisé ?*
Un `MonoBehaviour` peut être posé sur un prefab **sans aucune référence C#**
(le cas de `MagicaCloth`), et inversement un package peut être référencé par
du code **sans aucun composant** (le cas de `MEC`, `Tommy`).

**Périmètre** : les 82 assemblies tiers/Unity présents dans la table
`MonoScript` du joueur + les DLL livrées (`Assets/Plugins`), sur le build
retail `37822` non modifié (`E:\Battle Aces (Beta)\default`).

**Méthode** (détail en [`02_methode_de_preuve.md`](02_methode_de_preuve.md)) :

1. **Preuve « asset »** : scan de **tous** les fichiers de données du joueur
   (`Battle Aces_Data/*.assets`, une seule scène `RGameInit`) et des **133
   bundles Addressables** (6,7 Go) ; pour chaque `MonoBehaviour`, résolution de
   `m_Script` (référence externe inter-bundle comprise) vers le `MonoScript`
   réel, puis agrégation par classe et par assembly.
2. **Preuve « code »** : recherche des noms de types de l'assembly cible dans
   les sources des assemblies de jeu (`DiffableCs/RGame*`, …) — les `using`
   sont perdus à la décompilation, **pas** les types.

**Résultat global** : **114 880 `MonoBehaviour`** résolus, **886 classes**
distinctes, **35 assemblies** posés sur des assets, **23** références non
résolues (0,02 %).

## Ce que la vérification a changé

| Croyance initiale (`LEDGER/04` §5d) | Résultat prouvé |
|---|---|
| `MagicaCloth2` : statut initial inconnu | **UTILISÉ** — 5 classes / 21 composants sur les unités **Kraken** et **RecallShocker** |
| `Flexalon` : statut initial inconnu | **UTILISÉ** — 3 classes / 1 253 composants (mise en page UI) |
| `VolumetricWarFogRuntime` : statut initial inconnu | **UTILISÉ** — 2 classes / 12 composants sur les scènes de carte (`RGame1v1`, `RGamePlane`, …) |
| `ALINE` : 1 référence (sample) | **UTILISÉ par le code de jeu** (`Drawing.CommandBuilder` dans `AIManager`, `DebugDrawingJob`) ; 0 composant |
| `Sirenix` (Odin) : statut initial inconnu | **éditeur seulement** — 0 composant ; 1 asset de config `GlobalSerializationConfig` ; attributs `[Conditional]` |
| `Febucci` : partiel | **UTILISÉ** — 17 classes / 79 composants (déjà LOT-21) |
| — (non listés) | **UTILISÉS** : `Tayx.Graphy`, `SimpleFileBrowser`, `CommandTerminal`, `UI.Compass`, `UnityUIExtensions` |
| — (non listés) | **NON UTILISÉS** : `UltEvents`, `HonkPerf.*`, `GoogleApiFree`, `CsvUtil`, `Hextant`, `UniversalRenameTool`, `AutoTranslateUI`, `SimpleInterfaceTranslateApi` |

## Avancement

| Fiche | Sujet | État |
|---|---|---|
| [00](00_sources_et_preuves.md) | sources et preuves | complet |
| [01](01_inventaire_packages.md) | inventaire des 82 assemblies (versions, nature) | complet |
| [02](02_methode_de_preuve.md) | méthode de preuve (asset + code) | complet |
| [03](03_resultats_et_verdicts.md) | verdicts par assembly | complet |
| [04](04_packages_utilises.md) | packages utilisés (détail + emplacements) | complet |
| [05](05_packages_non_utilises.md) | packages livrés mais non utilisés | complet |
| [06](06_librairies_code_seulement.md) | libs sans composant (usage par code) | complet |
| [07](07_recettes.md) | recettes reproductibles | complet |
| [08](08_pieges_et_limites.md) | pièges et limites | complet |
| [09](09_verifications.md) | vérifications | complet |
| [`services/`](services/README.md) | 11 fiches de package | complet |
| [`fonctions/`](fonctions/README.md) | 4 fiches d'algorithme | complet |

**Rappel** : les points ouverts vivent dans
[`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md), jamais ici.
