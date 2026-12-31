# 05 — Contraintes

## 1. Contraintes de plateforme / exécution

| Contrainte | Détail |
|---|---|
| Mono/IL2CPP AOT | Les méthodes génériques (`ArrayEquals<T>`, `ExactlyOne<T>`, `OfType<…>`, `FindAssets<T>`, `LoadFolder<T>`, `DeepClone<T>`, `JsonArrayHelper.*<T>`) ne sont compilées que pour les instanciations **réellement utilisées**. Les adresses citées sont celles des instanciations présentes dans `GameAssembly.dll` ; une instanciation inédite n'existe pas dans le binaire. |
| Instanciations partagées | Certaines méthodes génériques sont compilées en version « shared generic » (`__Il2CppFullySharedGenericType`) et réutilisent le même corps (ex. `DeepClone`, `FuzzyDebug`). |
| Pas d'état | Les extensions sont sans état ; les seuls états statiques sont `BoundsExtensions.EmptyBounds/EmptyBoundingSphere`, `MathfExtensions.CRC32.Crc32Table`, `FolderInternal.Utils._folders`. |
| Threading | Aucune de ces extensions n'est thread-safe par construction, mais aucune ne partage d'état mutable (hormis `_folders`, éditeur mono-thread). |

## 2. Contraintes engendrées par Unity

| Contrainte | Impact |
|---|---|
| `JsonUtility` ne sérialise pas un tableau racine | `JsonArrayHelper` **encapsule** dans `Wrapper<T> { T[] Items; }` — c'est la raison d'être de la classe `Wrapper`. |
| `JsonUtility` n'appelle pas les constructeurs | `Wrapper<T>.Items` est le seul champ ; désérialisation par réflexion. |
| `BinaryFormatter` requiert `[Serializable]` | `DeepCloneHelper` ne clone correctement que des graphes sérialisables (attention : désérialisation de données non fiables = risque). |
| `ProfilerRecorder` doit être `Dispose()` | `PerformanceData._metricRecorder` doit être libéré : voir `PerformanceData.RemoveRef()` et le nettoyage lors du retrait du dictionnaire. |
| `Resources.LoadAll` n'accepte qu'un chemin sous `Resources/` | `Folder.StringExtensions.LoadFolder<T>` **refuse** (via `Debug.LogError`) un chemin hors `Resources/`. |
| `ScriptableObject` sérialisation | Les filtres fuzzy ne se sérialisent que par leurs champs `[SerializeField]` (`_ruleName`, `_rules`, `_outputFilters`, `_setIdFilters`) ; `_cache` (`HashSet`) n'est **jamais** persisté et doit être vidé (`OnValueChange`). |

## 3. Contraintes numériques et d'API

| Contrainte | Détail |
|---|---|
| `MathfExtensions.Normalize` | Si `oldmax == oldmin`, division par zéro (`float` → ±∞/NaN) ; aucun garde-fou prouvé. |
| `MathfExtensions.CRC32` | `buf == null` → exception ; CRC-32 standard réfléchi (polynôme `0xEDB88320`). |
| `HashCombine` | Ordre des combinaisons significatif (non commutatif) ; utilise la constante `0x9E3779B9` (golden ratio 32 bits). |
| `EnumerableExtensions.ExactlyOne` | Lève sur 0 ou ≥2 éléments ; utiliser `HasExactlyOne` pour tester sans lever. |
| `ListExtensions.SwapAndRemoveBack` | **désordonné** : ne préserve pas l'ordre ; interdit si `index == n-1` doit être géré comme un simple `RemoveAt`. |
| `FolderInternal.Utils` | Écrit `folder_changes.txt` en **concaténant** `FolderInfo.ToString() + Environment.NewLine` ; le séparateur interne est un **espace** (cf. `GetFolders` qui découpe sur `' '`). |

## 4. Contraintes de l'IA floue (debug)

| Contrainte | Détail |
|---|---|
| Sérialisation de `FuzzyRuleFilter` | `_rules` est la **liste blanche** des règles acceptées ; `Contains` l'exige. |
| `_outputFilters` / `_setIdFilters` vides | Signifient « pas de filtrage sur les sorties / les ensembles flous » (court-circuit `Count == 0`). |
| `FilterId` | `uint` identifié à `GetInstanceID()` de l'objet `HQRule`/`TacticalGroupRule` correspondant (prouvé par `b__0`). |
| Cache | `_cache` (`HashSet<uint>`) est un cache **mémoire uniquement** ; invalidé par `OnValueChange()` (callback OAV/Odin). |
| Assets | Les filtres sont des assets `ScriptableObject` : ne pas modifier `_rules` sans repasser par l'inspecteur (le cache ne serait pas invalidé automatiquement). |
