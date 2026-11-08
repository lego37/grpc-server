# RefLinq et Timeline

**Identité** : `Uncapped.Extensions.RefLinqExtensions` +
`Uncapped.Extensions.RefLinqOfTypeParam<T>` + `Uncapped.Extensions.TimelineExtensions`
— `RGame.Util.dll` — **prouvé** (sémantique) / **observé** (détail interne
inliné).
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/{RefLinqExtensions.cs,
RefLinqOfTypeParam`1.cs,TimelineExtensions.cs}` ; désassemblage `_utils_dis12`
(0x181233D90/0x181234320/0x181587DB0/0x181588160).

## 1. Rôle et frontière

Adapter LINQ (**HonkPerf.NET / RefLinq**, *value-delegates* sans allocation) et
énumérer les *behaviours* d'un arbre `Playable`. **Ne possède pas** les
*enumerators* (`RefLinq` les fournit) ni le graphe Playables (Unity).

## 2. Cartographie

| Membre | Signature |
|---|---|
| `RefLinqExtensions.FirstOrDefault<T,TEnumerator>` | `static T FirstOrDefault<T,TEnumerator>(RefLinqEnumerable<T,TEnumerator> seq, Func<T,bool> pred)` |
| `RefLinqExtensions.OfType<T,TPrevious,NewType>` | `static RefLinqEnumerable<NewType, Select<T,NewType,PureValueDelegate<T,NewType>,Where<T,PureValueDelegate<T,bool>,TPrevious>>> OfType<T,TPrevious,NewType>(RefLinqEnumerable<T,TPrevious> seq, RefLinqOfTypeParam<NewType> _)` |
| `RefLinqOfTypeParam<NewType>` | struct vide (marqueur : porte `NewType` sans valeur) |
| `TimelineExtensions.GetBehaviours<T>` | `static void GetBehaviours<T>(PlayableGraph, List<T>)` |
| `TimelineExtensions.GetBehaviours<T>` | `static void GetBehaviours<T>(Playable, List<T>)` |

## 3. Flux d'exécution

`OfType<T,TPrevious,NewType>` : le **type de retour encode déjà l'algorithme** —
`Select<PureValueDelegate<T,NewType>, Where<PureValueDelegate<T,bool>,TPrevious>>`
⇒ `seq.Where(x => x is NewType).Select(x => (NewType)x)`, implémenté via les
*value-delegates* `b__1_0` (prédicat `x is NewType`) et `b__1_1` (conversion).
VA : 0x181588160, 0x181588530, 0x1815889E0 (+ partagé 0x181588E80).

`FirstOrDefault<T,TEnumerator>` : itère `seq` et retourne le premier élément
satisfaisant `pred`, sinon `default(T)`. VA : 0x181587DB0 (+ partagé
0x181588010).

`TimelineExtensions.GetBehaviours<T>(PlayableGraph, List<T>)` (0x181233D90) :
- valide le graphe (`0x180012030` → `PlayableGraph.IsValid`/équivalent) ;
- `count = graph.GetOutputCount()` (`0x180014630`) ;
- pour `i ∈ [0,count)` : `output = graph.GetOutput(i)` (`PlayableOutput.GetOutput(int)`
  via `TypeInfo:PlayableOutput`/`PlayableOutputHandle`), obtient le
  `Playable` source, lit son type (`Playable.GetPlayableType()` avec
  `TypeInfo:Type`), et si le type est assignable à `typeof(T)` l'ajoute à
  `behaviours`.

`GetBehaviours<T>(Playable, List<T>)` (0x181234320) : idem à partir du graphe du
`Playable`.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `RefLinqExtensions.OfType` | `RefLinqEnumerable<,>`, `Where<,>`, `Select<,>` | séquence | séquence filtrée/convertie |
| `TimelineExtensions.GetBehaviours` | `UnityEngine.Playables` | graphe + liste | liste complétée |

## 5. Points d'entrée

`TimelineExtensions.GetBehaviours` est le point d'entrée pour inspecter un
graphe Playables (audio/anim) ; `RefLinqExtensions.OfType` est utilisé par
`CosmeticAssetExtensions` (`FindAssets`) et l'IA.

## 6. Contraintes

- `OfType` n'alloue pas (value-delegates) ; il **ne** fait **pas** de cast
  `as` : c'est un vrai `(NewType)x` après le test `is` (donc jamais de `null`
  implicite pour un type valeur).
- `GetBehaviours` **ajoute** à la liste passée (ne la vide pas).
- `GetBehaviours` est générique AOT : seules les instanciations compilées
  existent.

## 7. Exemples techniques

```csharp
var list = new List<AudioPlayableOutput>();
TimelineExtensions.GetBehaviours(graph, list);          // remplit list

var assets = seq.OfType(new RefLinqOfTypeParam<CosmeticItemEventCollectionKey>());
var first = assets.FirstOrDefault(x => x.IsValid);
```

## 8. Recettes

```powershell
python -u find_group.py "Extensions/RefLinqExtensions"
python -u _utils_summarize.py _utils_dis12.u8.txt 0x181233D90 0x181234320
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `OfType` = `Where(is).Select(cast)` | observé | type de retour `…Select<…,Where<…>>` (`_utils_index.txt` ligne 328) |
| `GetBehaviours` utilise `PlayableOutput.GetOutput(int)` + `Playable.GetPlayableType()` | prouvé | 0x181233D90 (annotations `TypeInfo:PlayableOutput`, `GetPlayableType`) |
| La surcharge `BoundingSphere`… (sans objet) | — | — |

**État** : complet (sémantique) ; l'inlining des *value-delegates* est un détail
d'implémentation qui ne change pas le contrat d'API.
