# Utilitaires et extensions (LOT-20)

**But** : documenter la couche **outillage** du jeu : extensions génériques
(`Uncapped.Extensions`), gestion des *listener stacks* (`Uncapped.Utils`),
instrumentation de profilage (`Uncapped.Instrumentation`), filtres et vues de
débogage de l'IA floue (`Uncapped.FuzzyLogicAI.Debug`) et l'outil éditeur
`Folder` / `FolderInternal`.

**Ce que ce lot n'est pas** : le noyau mathématique fixed-point est dans
[`../fixed_point/`](../fixed_point/README.md) ; le noyau *fuzzy* de gameplay
(`HQRule`, `TacticalGroupRule`, enums `RGame.Generated`) est documenté dans
[`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/) et
[`../ai_managed/`](../ai_managed/). Ici on ne documente que les classes de
**débogage** qui les *lisent*.

**Périmètre** (48 types) :

| Espace de noms | Types | Fiche de service |
|---|---|---|
| `Uncapped.Extensions` | 19 | `01`…`07` |
| `Uncapped.Utils` | 4 | `08` |
| `Uncapped.Instrumentation` | 6 | `09` |
| `Uncapped.FuzzyLogicAI.Debug` | 14 | `10` |
| `Folder` | 4 | `11` |
| `FolderInternal` | 1 | `11` |

**Avertissement de méthode** : `RGame.dll` / `RGame.Util.dll` exportés ont des
**corps IL vides** ; les faits de comportement viennent du désassemblage de
`GameAssembly.dll` (annoté par
[`../../serveur/analysis/il2cpp_disasm.py`](../../serveur/analysis/il2cpp_disasm.py)),
de `names_index.tsv`, de `il2cpp.json` (`find_group.py`) et des assets Unity.
Voir [`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. Toutes les classes `Uncapped.Extensions.*` sont des **classes statiques
   `[Extension]`** : aucune instance, aucun état (sauf constantes statiques
   `BoundsExtensions.EmptyBounds/EmptyBoundingSphere` et la table
   `MathfExtensions.CRC32.Crc32Table`).
2. `Uncapped.Utils` ne contient **qu'une** implémentation concrète
   (`RGameMainListenerStack`) ; `AbstractListenerStack<T>` est la seule
   générique et est testée dans le jeu par exactement **une** instanciation
   (`<RGameListenerSet>`).
3. `ProfilerTimings` est un **singleton de scène** : `Init()` construit le
   dictionnaire, `ProcessUpdate()` est poussé par le système de profilage
   (`ProcessUpdate` appelé au `klass+0x228`, cf. preuve vtable LOT-01).
4. Les filtres de l'IA floue (`FuzzyRuleFilter`, `RuleNameCollection`) sont des
   **`ScriptableObject`** persistés dans le bundle
   `22afcd27e427dc74c718d35a50f695e4.bundle` ; leurs listes sérialisées sont
   prouvées par décodage brut (`03_…`).
5. `Folder` est un utilitaire **éditeur** (persistance dans
   `folder_changes.txt`), pas un système runtime ; il n'est pas dans un
   assembly `RGame*` mais dans `Assembly-CSharp-firstpass.dll`.

**Plan de lecture** :
[`00`](00_sources_et_preuves.md) sources et preuves ·
[`01`](01_cartographie_stack.md) cartographie ·
[`02`](02_flux_execution.md) flux ·
[`03`](03_dependances.md) dépendances ·
[`04`](04_points_entree_et_extensions.md) points d'entrée ·
[`05`](05_contraintes.md) contraintes ·
[`06`](06_recettes.md) recettes ·
[`07`](07_pieges_et_limites.md) pièges ·
[`08`](08_verifications.md) vérifications ·
[`09`](09_extensions_api.md) API exhaustive ·
[`10`](10_dossier_folder_editor.md) dossier éditeur `Folder` ·
[`services/`](services/README.md) fiches par service ·
[`fonctions/`](fonctions/README.md) fiches par algorithme.
