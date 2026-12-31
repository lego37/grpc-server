# 04 — Points d'entrée et extensions

Toutes les classes `Uncapped.Extensions.*` portent l'attribut
`[Extension]` (convention Uncapped) : ce sont des **méthodes d'extension**
appelées en syntaxe pointée (`go.SetLayerRecursively(5)`). Aucune n'est un
point d'entrée moteur ; ce sont des fonctions de bibliothèque.

## 1. Points d'entrée réels (appelés par le moteur / le jeu)

| Point d'entrée | VA | Déclencheur |
|---|---|---|
| `RGameMainListenerStack(Simulation, SignalRouter)` | 0x183C113E0 | construction de `RGameMain` |
| `ProfilerTimings.ProcessUpdate()` | 0x183AE8F80 | vtable `klass+0x228` (update système) |
| `ProfilerTimings.Init()` | 0x183AE7B10 | init du système de profilage |
| `JobExtension.PopulateIndexLookup(...)` | 0x1814BB1D0 | remplissage de tables d'index (jobs Unity) |
| `AIArmyDebug.Clear()` | 0x183D9D7F0 | effacement de l'écran de debug IA |
| `FuzzyDebug.AddInput/AddOutput/AddRule` | 0x1817B4070/0x1817B4170/0x1817B4270 | alimentation du debug IA |
| `FolderAttribute` (constructeur) | 0x1806AF170 | dessin d'inspecteur (éditeur) |

## 2. Points d'extension par service

### 2.1 Tableaux et listes

| Méthode | Signature | Effet |
|---|---|---|
| `ArrayExtensions.ArrayEquals<T>` | `static bool ArrayEquals<T>(T[] a1, T[] a2)` | égalité de longueur puis élément par élément via `EqualityComparer<T>.Default` |
| `ArrayExtensions.RemoveFromDuplicate<T>` | `static T[] RemoveFromDuplicate<T>(T[] array, T element, out bool wasFound)` | retire `element` en décalant (renvoie un tableau de longueur `n-1`, ou `array` inchangé si absent) |
| `ListExtensions.SwapAndRemoveBack<T>` | `static void SwapAndRemoveBack<T>(IList<T> list, int index)` | `list[index] = list[n-1]` puis `RemoveAt(n-1)` (retrait O(1), **désordonné**) |
| `EnumerableExtensions.ExactlyOne<T>` | `static T ExactlyOne<T>(IEnumerable<T>)` / `(IEnumerator<T>)` | renvoie l'unique élément ; lève si 0 ou ≥2 |
| `EnumerableExtensions.ExactlyOneOrDefault<T>` | idem | renvoie `default` au lieu de lever si 0 |
| `EnumerableExtensions.HasExactlyOne<T>` | `static bool` | `true` ssi exactement 1 élément |
| `EnumerableExtensions.AllOrNothing<T>` | `static IEnumerable<T> AllOrNothing<T>(IEnumerable<T>, Func<T,bool>)` | renvoie tous les éléments si **tous** satisfont, sinon vide |
| `EnumerableExtensions.AnyOrNothing<T>` | idem | renvoie tous les éléments si **au moins un** satisfait, sinon vide |

Message d'exception : `"Sequence doesn't contain exactly one element"`.

### 2.2 Géométrie et tests de vue

| Méthode | Sortie |
|---|---|
| `BoundsExtensions.ToBoundingSphere(Bounds)` | sphère englobante : centre = `bounds.center`, rayon = `max(extents.x, extents.y, extents.z)` |
| `GeometryUtilityExtensions.ClassifySpherePlaneIntersection(Plane, BoundingSphere)` | `SpherePlaneIntersection` (0/1/2/3) |
| `GeometryUtilityExtensions.TestPlanesSphere(HitTestData, BoundingSphere)` | booléen (4 plans + arêtes) |
| `HitTestData.From2DRect(Camera, Rect)` | `HitTestData` (structure) |
| `HitTestData.PopulateFrom2DRect(Camera, Rect)` | remplit `_corners` (4 coins, `z = nearClipPlane`), `_normalizedEdges`, `_planes` (4 `Plane`) |

### 2.3 GameObject / Transform

| Méthode | Effet (prouvé) |
|---|---|
| `AsGameObject(object)` | `obj as GameObject`, sinon `(obj as Component)?.gameObject`, sinon `null` |
| `CanBeEnabled(Component)` | `true` pour `Behaviour`, `Renderer`, `Collider`, `Rigidbody`, `MeshFilter`, `Transform`, `CharacterJoint`, `HingeJoint`, `CanvasRenderer` ; sinon `Debug.LogWarning("Unable to determine if {0} is enableable")` |
| `SetEnabled(Component,bool)` | `AudioSource` → avertissement ; `Behaviour/Renderer/Collider` → `enabled` ; `Rigidbody` → `isKinematic = !enabled` ; sinon avertissement |
| `IsEnabled(Component)` | inverse de `SetEnabled` ; `false` par défaut |
| `SetLayerRecursively(GameObject,int)` | `gameObject.layer = layer` puis récursion enfants |
| `DestroyChildrenRecursive(GameObject/Transform)` | parcours **à rebours** + récursion + `Object.Destroy(child.gameObject)` |
| `IsOnSameLayerAs(a,b)` (4 surcharges) | `a.gameObject.layer == b.gameObject.layer` |
| `FindChildrenByName(GameObject,String[])` | itérateur : DFS, `go.name` ∈ `names` |
| `FindChildrenByTag(Transform,String[])` | itérateur : DFS, tag ∈ `tags` |
| `FindInSceneByName(Scene,string)` | itérateur : `scene.GetRootGameObjects()` puis `FindChildrenByName` |
| `FindInGameByName(string)` | itérateur : parcourt `SceneManager` scène par scène |
| `GetEnableableComponentsInChildren(GameObject,bool)` | itérateur : pool `CollectionPool<List<Component>,Component>` + `CanBeEnabled` |
| `EnsureComponent<T>(GameObject)` | `GetComponent<T>()` sinon `AddComponent<T>()` |

### 2.4 Mathématiques, hachage, sérialisation

| Méthode | Formule / effet |
|---|---|
| `MathfExtensions.HashCombine(ref uint seed, uint v)` | `seed = (v + (seed >> 2) + (seed << 6) + 0x9E3779B9) ^ seed` |
| `MathfExtensions.Normalize(value, oldmin, oldmax, newmin=0, newmax=1)` (nom il2cpp : `Remap`) | `newmin + (value-oldmin)/(oldmax-oldmin) * (newmax-newmin)` |
| `MathfExtensions.CRC32.Crc32(uint crc, byte[] buf)` | CRC-32 réfléchi standard, `~seed` en entrée et en sortie, table 256×`uint` |
| `JsonArrayHelper.ToJson<T>(T[])` / `(T[],bool)` | `JsonUtility.ToJson(new Wrapper<T>{Items=array}, prettyPrint)` |
| `JsonArrayHelper.FromJson<T>(string)` | `JsonUtility.FromJson<Wrapper<T>>(json).Items` |
| `DeepCloneHelper.DeepClone<T>(T)` | `BinaryFormatter.Serialize` dans un `MemoryStream` puis `Deserialize` |
| `RefLinqExtensions.OfType<T,TPrevious,NewType>(seq, RefLinqOfTypeParam<NewType> _)` | `seq.Where(x => x is NewType).Select(x => (NewType)x)` (prouvé par le type de retour `Select<…,Where<…>>`) |
| `RefLinqExtensions.FirstOrDefault<T,TEnum>(seq, Func<T,bool>)` | premier élément satisfaisant, sinon `default` |
| `TimelineExtensions.GetBehaviours<T>(PlayableGraph, List<T>)` | parcourt les sorties/playables du graphe et filtre par type (`Playable.GetPlayableType()`, `PlayableOutput.GetOutput(int)`) |
| `TimelineExtensions.GetBehaviours<T>(Playable, List<T>)` | idem à partir du graphe du playable |

### 2.5 Données joueur et cosmétiques

| Méthode | Effet |
|---|---|
| `CommonPbExtensions.GetDisplayName(PlayerHandleWithName, bool)` | si `Handle.Something == 0` → `Name` (ou `AliasName`) ; sinon suffixe `"-Aliased"` via `string.Concat` |
| `CommonPbExtensions.ToSemVerString(VersionConfig)` | `string.Format("{0}.{1}.{2}", v.Major, v.Minor, v.Patch)` (offsets +0x18/+0x1C/+0x20) |
| `CosmeticAssetExtensions.FindAssets<T>(…)` | itérateur qui extrait des assets cosmétiques (voir [`services/`](services/README.md)) |
| `CosmeticAssetExtensions.FindDefaultFatalityAsset(ClientGlobalConfigDefinition)` | cherche l'asset de fatalité par défaut |
| `CosmeticAssetExtensions.FindFatalityAssets(label, local, owner, ISimulation)` | sélection par label + joueurs |
| `CosmeticAssetExtensions.FindSkinCosmeticEvents(IntKey<UnitType>, IntKey<CosmeticItem>[])` | table d'`EventCollection` par unité |
| `CosmeticAssetExtensions.FindCosmeticItems(labelFilter, …)` | itérateur d'items cosmétiques |

### 2.6 Listeners, profilage, debug IA, éditeur

Voir respectivement [`services/08_listeners.md`](services/08_listeners.md),
[`services/09_profilertimings.md`](services/09_profilertimings.md),
[`services/10_fuzzy_debug.md`](services/10_fuzzy_debug.md),
[`10_dossier_folder_editor.md`](10_dossier_folder_editor.md).
