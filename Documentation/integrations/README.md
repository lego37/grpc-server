# Intégrations tierces (LOT-21)

**But** : documenter **comment le jeu utilise** les bibliothèques tierces —
contrat, cycle de vie, points d'entrée, contraintes — et non les bibliothèques
elles-mêmes (déjà présentes dans `DiffableCs/`).

**Périmètre** : les points d'intégration **dans les assemblies de jeu**
(`RGame*`, `Assembly-CSharp*`), prouvés par `_integ_inventory.py`.

| Domaine | Bibliothèque | Types du jeu |
|---|---|---:|
| Tweening UI | **DOTween** (`DG.Tweening`) | 24 |
| Binding UI | **Doozy / Bindy** | 8 + 42 |
| Convertisseurs Bindy | **Doozy / Bindy** | 9 |
| Runtime Doozy | **Doozy** | 2 |
| WebView | **Vuplex.WebView** | 2 |
| Texte animé | **Febucci TextAnimator** | 1 (`EmoteDisplayVM`) |
| Inspecteur | **Sirenix Odin** | 8 |
| Animation | **Animancer** | *couvert par LOT-06* → voir [`09`](09_animancer_et_soloanimation.md) |

**Avertissement de méthode** : les stubs `DiffableCs/**` ont des **corps IL
vides**. Tout fait de comportement vient du désassemblage de
`GameAssembly.dll` (`serveur/analysis/il2cpp_disasm.py`,
`_utils_summarize.py`, `_integ_tf_sem.py`). Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. **DOTween n'est jamais appelé directement par l'UI** : tout passe par
   `UITween` (ScriptableObject/MonoBehaviour de tween) + `UITweenRunner`
   qui possède le handle `Tween` et le cycle de vie (`Kill`, `PlayBackwards`,
   priorité d'interruption).
2. **Bindy** est le système de binding des `ViewModel` : `ViewModel` implémente
   `IBindingCollectionSource`, `Set(ref champ, valeur, "NomRéactive")` pousse
   la valeur vers tous les `Binding`.
3. Les **42 transformeurs** sont des `ScriptableObject` (`ValueTransformer`)
   qui convertissent valeur source → valeur cible ; les `9 convertisseurs`
   (`IValueConverter`) sont le filet de sécurité implicite du
   `ConverterRegistry`.
4. **Vuplex** est utilisé par **un seul écran** (conformité coréenne), piloté
   par messages JavaScript (`KRComplianceInjectedMessage`).
5. **Febucci** est utilisé par **un seul écran** (`EmoteDisplayVM`) via
   `TAnimCore` (typewriter + formatage du dialogue).
6. **Odin** est utilisé en éditeur uniquement (`[Conditional("UNITY_EDITOR")]`) :
   8 attributs maison qui étendent l'inspecteur.

**Avancement** :

| Fiche | Sujet | État |
|---|---|---|
| [00](00_sources_et_preuves.md) | sources et preuves | complet |
| [01](01_cartographie_stack.md) | cartographie de la stack | complet |
| [02](02_flux_execution.md) | flux d'exécution | complet |
| [03](03_dependances.md) | dépendances | complet |
| [04](04_points_entree_et_extensions.md) | points d'entrée / extension | complet |
| [05](05_contraintes.md) | contraintes Unity / IL2CPP | complet |
| [06](06_recettes.md) | recettes reproductibles | complet |
| [07](07_pieges_et_limites.md) | pièges et limites | complet |
| [08](08_verifications.md) | vérifications | complet |
| [09](09_animancer_et_soloanimation.md) | Animancer / SoloAnimation | complet |
| [`services/`](services/README.md) | 13 fiches de service | complet |
| [`fonctions/`](fonctions/README.md) | 6 fiches de fonction | complet |