# 09 — Flow graph et navigation

**Rôle** : décrire comment un clic de bouton devient un changement d'écran. Le retail utilise un `FlowGraph` Doozy Nody (`GlobalMenuFlowGraph`) exécuté par `MenuFlowController`, avec des signaux de bouton et une recherche de chemin dans le graphe.

**Ce que cette fiche n'est pas** : l'inventaire des 31 nœuds et 35 arêtes (voir [`../03_flow_graph.md`](../03_flow_graph.md)). Ici, on documente le **service**, pas le contenu du graphe.

---

## 1. Deux contrôleurs, ne pas les confondre

| Type | Rôle | Où |
|---|---|---|
| `Doozy.Runtime.Nody.FlowController` | exécute un `FlowGraph` générique | intro (`RGameInit._introFlowController`) |
| `MenuFlowController` | implémente `IMenuFlowController` pour le menu | `RGameMainMenuState`, `UIMenuController` |

`MenuFlowController` est une **classe simple** (`I…`), pas un `MonoBehaviour`. Elle détient un `FlowGraph` référencé par le `UIMenuController` et poste des signaux via le `SignalRouter`.

---

## 2. `IMenuFlowController`

```csharp
public interface IMenuFlowController
{
    FlowNode TravelToNode { get; }
    IntKey<UIPrefabType> CheckActiveTarget();
    void TravelToScreen();
    void TravelToScreen(object model);
    void TravelToScreen(UILink link);
    void TravelToScreen(UILinkWithModel link);
    void GoBack();
    void ReturnToRootNode();
}
```

### 2.1 `MenuFlowController`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `_flowGraph` | `FlowGraph` |
| `0x18` | `_travelToNode` | `FlowNode` |
| `0x20` | `_signalRouter` | `SignalRouter` |

Méthodes :

| Méthode | Rôle |
|---|---|
| `Init(SignalRouter, FlowGraph)` | branche le graphe et le bus |
| `TravelToScreen()` | navigation vers la cible courante |
| `TravelToScreen(object model)` | navigation avec modèle générique |
| `TravelToScreen(UILink)` | navigation par prefab |
| `TravelToScreen(UILinkWithModel)` | navigation par prefab + modèle |
| `GoBack()` | remonte d'un nœud |
| `ReturnToRootNode()` | retour au nœud racine |
| `CheckActiveTarget()` | `IntKey<UIPrefabType>` de la cible active |
| `BreadthFirstSearchNode(FlowNode goal)` | calcule le chemin |
| `TravelToNode(FlowNode goal)` | exécute le chemin |
| `OnActiveNodeChanged()` | réagit au changement de nœud |
| `BackToRootNode()` | remontée interne |
| `HandleApplicationQuit()` | nettoyage |

### 2.2 `UILink` et `UILinkWithModel`

```csharp
public class UILink
{
    public IntKey<UIPrefabType> PrefabKey;   // +0x10
}

public class UILinkWithModel : UILink
{
    [SerializeReference] public ISerializableModel Model;   // +0x18
}
```

`UILink` est le format sérialisable d'une cible : un `id` de catalogue. `UILinkWithModel` ajoute un modèle `[SerializeReference]`, donc un objet polymorphe sérialisé dans le graphe.

**Conséquence** : un nœud du flow graph peut porter un modèle par défaut, injecté à l'ouverture de l'écran, sans passer par un ViewModel.

---

## 3. `ShowUIObjectNode`

`ShowUIObjectNode : SimpleNode, IInjectMenuDependencies`, attribut `[NodyMenuPath("RGame", "ShowUIObject")]`. C'est le nœud qui affiche réellement un écran.

### 3.1 Champs

| Offset | Champ | Type |
|---:|---|---|
| `0xB0` | `Payloads` | `SignalPayload[]` |
| `0xB8` | `ShowUIObject` | `ShowUIObject[]` |
| `0xC0` | `ClearBehaviour` | `ClearBehaviour` (enum) |
| `0xC4` | `SelfClearOnExit` | `bool` |
| `0xC8` | `_pool` | `IUIObjectPool` |
| `0xD0` | `_signalRouter` | `SignalRouter` |
| `0xD8` | `_flowController` | `IMenuFlowController` |
| `0xE0` | `_fromPort` | `string` |
| `0xE8` | `_uiObject` | `UIObject[]` |
| `0xF0` | `StreamListeners` | `List<StreamNodyListener>` |
| `0xF8` | `UIButtonListener` | `UIButtonNodyListener` |
| `0x100` | `UIToggleListener` | `UIToggleNodyListener` |
| `0x108` | `UIViewListener` | `UIViewNodyListener` |
| `0x110` | `TimerReaction` | `FloatReaction` |

### 3.2 Cycle de vie du nœud

```text
OnEnter(previousNode, previousPort)
  ├─ si Payloads non vide : poster les signaux (ex. son, monde)
  ├─ pour chaque ShowUIObject : obj = ShowUIObject.Show(_pool)
  │     → _uiObject[i] = obj
  ├─ StartListeners()   (UIButton / UIToggle / UIView / Timer)
  └─ StartTimer() si TimerReaction configurée

OnExit(goingBackwards)
  ├─ StopListeners()
  ├─ StopTimer()
  └─ si SelfClearOnExit ou ClearBehaviour : CleanUp(goingBackwards)

CleanUp(goingBackwards, isInstant)
  └─ libère les _uiObject selon ClearBehaviour

GoBack(isInstant)
  └─ retourne au nœud précédent en libérant l'écran

SetModel(index, model)
  └─ injecte un modèle dans le ShowUIObject d'index
```

### 3.3 Ce que le nœud ne fait pas

- Il **ne crée pas** `MainMenu` : le nœud `MainMenu` a `ShowUIObject: []` (voir [`../03_flow_graph.md`](../03_flow_graph.md) §1).
- Il **ne joue pas** les `UIAnimator` : l'entrée est portée par `UILifecycleOwner.TransitionIn` (voir [07](07_uilifecycleowner_et_viewmodels.md)).
- Il **ne connaît pas** les classes d'écran : seulement des `IntKey<UIPrefabType>` et des modèles sérialisés.

---

## 4. Signaux

### 4.1 Signaux de navigation

| Signal | Champs | Émetteur |
|---|---|---|
| `UIButtonSignalData` | `buttonCategory`, `buttonName`, `trigger`, `playerIndex`, `button` | `UIButton` Doozy |
| `UIToggleSignalData` | catégorie/nom/valeur | `UIToggle` Doozy |
| `UIViewSignalData` | `viewCategory`, `viewName`, `execute` | commandes `Show`/`Hide` |
| `UIBackSignal` | (vide) | bouton retour |
| `UIFlowGraphNavigationCompleteSignal` | `NewRoot : IntKey<UIPrefabType>` | fin de navigation |
| `UIObjectRequestSignal<T>` | `Callback : Action<T>` | demande d'objet UI générique |

`ButtonId` est le couple `Category/Name` : par exemple `MainMenu/OptionMenu`. C'est la clé d'un `UIButton` Doozy, pas un `id` de catalogue.

### 4.2 Abonnements

```text
RGameMainMenuState.TransitionIn
  ├─ UIMenuController.Initialize()
  └─ SignalRouter.AddSignalReceiver<UIObjectRequestSignal<object>> × 3
```

Les trois `UIObjectRequestSignal<object>` permettent d'ouvrir/fermer un prefab **sans** passer par le flow graph : un composant demande `UIObjectRequestSignal<FooVM>`, reçoit l'instance par `Callback`.

`UIMenuController.HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal)` compare `NewRoot` à la cible précédente pour décider du tutoriel.

---

## 5. Recette de reconstruction

### 5.1 Graphe simple

```csharp
public sealed class ScreenNode
{
    public UiId Id;
    public UiId? Parent;
    public List<UiId> Children = new();
    public UILink DefaultLink;
    public Action<UiView> OnEnter;
    public Action<UiView> OnExit;
}

public sealed class ScreenGraph
{
    readonly Dictionary<UiId, ScreenNode> _nodes = new();
    public UiId Root { get; init; }
    public UiId Active { get; private set; }

    public ScreenNode Get(UiId id) => _nodes[id];

    public IEnumerable<UiId> PathTo(UiId goal)
    {
        var chain = new List<UiId>();
        for (UiId? cur = goal; cur.HasValue; cur = _nodes[cur.Value].Parent)
            chain.Add(cur.Value);
        chain.Reverse();

        // remonter au plus proche ancêtre commun
        int i = 0;
        while (i < chain.Count && _nodes[chain[i]] != null) i++;
        return chain;
    }
}
```

### 5.2 Contrôleur de navigation

```csharp
public sealed class FlowService : IMenuFlowController
{
    readonly ScreenGraph _graph;
    readonly UiPoolManager _pool;
    readonly SignalRouter _signals;

    UiView _current;
    UILink _pendingLink;

    public UiId Active => _current != null ? _current.PrefabId : default;

    public void TravelToScreen(UILink link)
    {
        if (_current != null && _current.PrefabId == link.PrefabKey) return;
        ExitCurrent();
        _current = _pool.Take(link.PrefabKey, CanvasType.Menu);
        _current.Initialize();
        _signals.Post(new NavigationComplete { NewRoot = link.PrefabKey });
    }

    public void GoBack()
    {
        var parent = _graph.Get(Active).Parent;
        if (parent.HasValue) TravelToScreen(new UILink { PrefabKey = parent.Value });
    }

    public void ReturnToRootNode() => TravelToScreen(new UILink { PrefabKey = _graph.Root });

    void ExitCurrent()
    {
        if (_current == null) return;
        _current.Release();
        _pool.Release(_current);
        _current = null;
    }
}
```

### 5.3 Règles

| Règle | Raison |
|---|---|
| un nœud = un écran, pas un script | le graphe reste sérialisable |
| les modèles voyagent dans `UILinkWithModel` | pas de singleton caché |
| `OnExit` libère l'écran | évite les instances orphelines |
| `SelfClearOnExit` = sortie automatique | sinon l'écran reste affiché |
| poster `NavigationComplete` après `Initialize` | le tutoriel et le son en dépendent |

---

## 6. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| clic sans effet | `ButtonId` (catégorie/nom) ne correspond à aucun port | vérifier le `ButtonId` |
| écran affiché deux fois | `TravelToScreen` appelé par le bouton **et** par un signal | ignorer si `Active` est déjà la cible |
| écran non libéré | `SelfClearOnExit = false` et pas de `CleanUp` manuel | libérer dans `OnExit` |
| modèle `null` à l'ouverture | `UILinkWithModel.Model` non sérialisé | vérifier `[SerializeReference]` |
| retour à la racine sans effet | `Root` non défini dans le graphe | définir le nœud racine |
| logique dupliquée entre bouton et nœud | les deux tentent d'afficher | laisser le nœud afficher |
| `TravelToScreen(model)` ignore le modèle | type de modèle non compatible avec le receiver | aligner le type |

---

## 7. Vérification

1. Le nœud `MainMenu` du graphe doit avoir `ShowUIObject` vide.
2. Un `TravelToScreen` sur la cible courante ne doit rien ré-afficher.
3. `CheckActiveTarget()` doit retourner l'`id` de l'écran affiché.
4. `GoBack` doit passer au parent défini dans le graphe, pas à la racine.
5. `UIFlowGraphNavigationCompleteSignal.NewRoot` doit correspondre à la cible après navigation.
6. Les `UIObjectRequestSignal<T>` doivent fournir l'instance via `Callback` sans passer par le graphe.

---

## Liens

- Flow graph (contenu, 31 nœuds) : [`../03_flow_graph.md`](../03_flow_graph.md)
- Cycle de vie : [07_uilifecycleowner_et_viewmodels.md](07_uilifecycleowner_et_viewmodels.md)
- Contrôleur de menu : [08_uimenucontroller_et_navigation.md](08_uimenucontroller_et_navigation.md)
- Pools : [06_uipoolmanager_et_pools.md](06_uipoolmanager_et_pools.md)
- Runtime (fiche générale) : [`../05_runtime.md`](../05_runtime.md)
