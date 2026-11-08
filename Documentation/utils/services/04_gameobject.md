# GameObject / Transform

**Identité** : `Uncapped.Extensions.GameObjectExtensions` — `RGame.Util.dll` —
statique `[Extension]` — **prouvé**.
**Sources** : `DiffableCs/RGame.Util/Uncapped/Extensions/GameObjectExtensions.cs`
(349 lignes, 16 méthodes + 5 machines à états) ; désassemblage
`_utils_dis5.u8.txt`, `_utils_dis15.u8.txt`, `_utils_dis16.u8.txt`.

## 1. Rôle et frontière

Manipulation d'activité et de couche, recherche récursive d'objets par nom/tag,
destruction récursive. **Ne possède pas** : la hiérarchie (Unity) ; les
recherches par composant typé (`GetComponentsInChildren`) sont déléguées à Unity.

## 2. Cartographie

| Membre | VA |
|---|---|
| `AsGameObject(object)` | 0x183B042A0 |
| `CanBeEnabled(Component)` | 0x183B03420 |
| `SetEnabled(Component,bool)` | 0x183B03750 |
| `IsEnabled(Component)` | 0x183B039D0 |
| `SetLayerRecursively(GameObject,int)` | 0x183B04010 |
| `DestroyChildrenRecursive(GameObject)` | 0x183B03180 |
| `DestroyChildrenRecursive(Transform)` | 0x183B031F0 |
| `IsOnSameLayerAs` ×4 | 0x183B03BD0 / 0x183B03CE0 / 0x183B03DF0 / 0x183B03EB0 |
| `FindChildrenByName(GameObject,String[])` | 0x183B02DF0 (MoveNext 0x183B04650) |
| `FindChildrenByTag(Transform,String[])` | 0x183B03070 (MoveNext 0x183B05210) |
| `FindInSceneByName(Scene,string)` | 0x183B02F00 (MoveNext 0x183B06380) |
| `FindInGameByName(string)` | 0x183B02FC0 (MoveNext 0x183B05D10) |
| `GetEnableableComponentsInChildren(GameObject,bool)` | 0x183B041E0 (MoveNext 0x183B069C0) |
| `EnsureComponent<T>(GameObject)` | 0x181463B90 |

Champs des machines à états (offsets, ex. `<FindChildrenByName>d__0`) :
`<>1__state` 0x10, `<>2__current` 0x18, `<>l__initialThreadId` 0x20,
paramètres 0x28/0x30/0x38/0x40, closures/énumérateurs 0x48-0x58.

## 3. Flux d'exécution

- `AsGameObject` (0x183B042A0) : `obj as GameObject` ; si `null`, teste
  `obj as Component` puis retourne `.gameObject` ; sinon `null`.
- `CanBeEnabled` (0x183B03420) : chaîne de tests de type (`is Behaviour`,
  `Renderer`, `Collider`, `Rigidbody`, `MeshFilter`, `Transform`,
  `CharacterJoint`, `HingeJoint`, `CanvasRenderer`) → `true` ; sinon
  `Debug.LogWarning("Unable to determine if {0} is enableable")` et `false`.
- `SetEnabled` (0x183B03750) : `AudioSource` → avertissement
  `"We're enabling/disabling an AudioSource! We shouldn't do this!"` ;
  `Behaviour`/`Renderer`/`Collider` → `enabled = value` ; `Rigidbody` →
  `isKinematic = !value` ; sinon
  `"Unable to enable/disable this type of component!: {0}"`.
- `IsEnabled` (0x183B039D0) : `Behaviour`/`Renderer` → `enabled` ;
  `Collider` → `enabled` ; `Rigidbody` → `!isKinematic` ; sinon `false`.
- `SetLayerRecursively` (0x183B04010) : `gameObject.layer = layer` puis
  récursion sur `transform.GetChild(i)` pour `i ∈ [0, childCount)`.
- `DestroyChildrenRecursive` (0x183B03180/0x183B031F0) : parcours **à rebours**
  (`for (i = childCount-1; i >= 0; --i)`) + récursion +
  `Object.Destroy(child.gameObject)`.
- `IsOnSameLayerAs(a,b)` : `a.gameObject.layer == b.gameObject.layer` (avec
  déréférencements Unity sûrs).
- `FindChildrenByName` (itérateur) : DFS sur les enfants ; pour chaque nœud,
  `names.Any(n => n == go.name)` (lambda `b__0`, 0x183B04370, compare avec
  `GameObject.get_name()` et `SequenceEqual`) ; récursion via
  `FindChildrenByName` (appel 0x183B02DF0).
- `FindChildrenByTag` : identique avec les tags (`b__0` 0x183B043E0).
- `FindInSceneByName(scene,name)` : `scene.GetRootGameObjects()` puis
  `FindChildrenByName(root, new[]{name})` (0x183B06380 → 0x1850AD710 +
  0x183B02DF0).
- `FindInGameByName(name)` : itère `SceneManager.GetSceneAt(i)` (0x183B05D10 →
  0x1850AE410) et délègue à `FindInSceneByName`.
- `GetEnableableComponentsInChildren(go, includeInactive)` : pool
  `CollectionPool<List<Component>,Component>` + filtrage par `CanBeEnabled`
  (0x183B069C0 → 0x183B03420).
- `EnsureComponent<T>` (0x181463B90) : `GetComponent<T>()` ; si absent
  `AddComponent<T>()`.

## 4. Dépendances

| fonction | module | attend | produit |
|---|---|---|---|
| `CanBeEnabled`/`IsEnabled`/`SetEnabled` | `UnityEngine` | `Component` | booléen / mutation |
| recherches | `Transform`, `Scene`, `SceneManager` | hiérarchie | `IEnumerable` paresseux |
| `GetEnableableComponentsInChildren` | `CollectionPool` | `GameObject` | `IEnumerable<Component>` |

## 5. Points d'entrée

`EnsureComponent<T>` (0x181463B90) est le seul point d'extension générique ;
les itérateurs sont des points de couture naturels (paresseux). Les
avertissements `Debug.LogWarning` sont des points d'observation.

## 6. Contraintes

- **`GetOrAddComponent`/`HasComponent` ne font PAS partie de ce type** (ils
  appartiennent à `DoozyRuntime.dll/Doozy/Runtime/Common/Extensions` :
  0x181463980/0x181463A90). Seul `EnsureComponent` (0x181463B90) est LOT-20.
- `Rigidbody` est « désactivé » par `isKinematic = true`, pas par `enabled`.
- Les itérateurs **allouent** une machine à états à chaque appel ; ne pas les
  appeler dans une boucle chaude sans mise en cache.

## 7. Exemples techniques

```csharp
go.SetLayerRecursively(LayerMask.NameToLayer("Units"));
foreach (var c in go.GetEnableableComponentsInChildren(includeInactive: false))
    c.SetEnabled(false);
foreach (var child in root.FindChildrenByName(new[]{"Hardpoint","Turret"}))
    child.SetActive(false);
var comp = go.EnsureComponent<AudioSource>();
```

## 8. Recettes

```powershell
python -u find_group.py "Extensions/GameObjectExtensions"
python -u _utils_summarize.py _utils_dis16.u8.txt 0x183B04650 0x183B06380 0x183B05D10
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `CanBeEnabled`/`SetEnabled`/`IsEnabled` : listes de types et messages | prouvé | 0x183B03420/0x183B03750/0x183B039D0 (chaînes indexées) |
| `AsGameObject` = `as GameObject` → `(as Component).gameObject` | prouvé | 0x183B042A0 |
| `FindInGameByName` itère `SceneManager.GetSceneAt` | prouvé | 0x183B05D10 → 0x1850AE410 |
| `FindInSceneByName` = `GetRootGameObjects` + `FindChildrenByName` | prouvé | 0x183B06380 → 0x1850AD710 + 0x183B02DF0 |
| `GetEnableableComponentsInChildren` filtre par `CanBeEnabled` | prouvé | 0x183B069C0 → 0x183B03420 |
| `EnsureComponent<T>` = `GetComponent ?? AddComponent` | prouvé | 0x181463B90 (appel 0x181463550 = `GetComponent<T>`) |

**État** : complet (le détail d'optimisation interne des `MoveNext` reste
inliné, mais la sémantique est prouvée).
