# 06 — Recettes reproductibles

**Rôle** : commandes et patches exacts pour reproduire le comportement du bus,
tracer un signal, ou greffer un signal dans une reconstruction.

Toutes les commandes partent de `E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Reconstruire le bus à l'identique (C#)

Le code complet, méthode par méthode, est dans
[`fonctions/01_signalrouter_core.md`](fonctions/01_signalrouter_core.md) et
[`fonctions/02_handler_collection_et_ordre.md`](fonctions/02_handler_collection_et_ordre.md).
Version condensée :

```csharp
public sealed class SignalRouter
{
    private readonly Dictionary<Type, int> _typeLookup = new();
    private readonly List<IHandlerCollection> _handlerCollections = new();

    public void AddSignalReceiver<TSignal>(Action<TSignal> action)
    {
        if (!_typeLookup.TryGetValue(typeof(TSignal), out int index))
        {
            index = _handlerCollections.Count;
            _typeLookup[typeof(TSignal)] = index;
            _handlerCollections.Add(new HandlerCollection<TSignal>());
        }
        ((HandlerCollection<TSignal>)_handlerCollections[index]).Add(action);
    }

    public void RemoveSignalReceiver<TSignal>(Action<TSignal> action)
    {
        if (_typeLookup.TryGetValue(typeof(TSignal), out int index))
            ((HandlerCollection<TSignal>)_handlerCollections[index]).Remove(action);
    }

    public void PostSignal<TSignal>(TSignal signal)
    {
        if (_typeLookup.TryGetValue(typeof(TSignal), out int index))
            ((HandlerCollection<TSignal>)_handlerCollections[index]).Handle(signal);
    }

    public void PostSignal(object signal)
    {
        if (signal == null) return;
        if (_typeLookup.TryGetValue(signal.GetType(), out int index))
            _handlerCollections[index].Handle(signal);
    }

    private interface IHandlerCollection { void Handle(object signal); }
}
```

`HandlerCollection<T>` : voir
[`fonctions/02_handler_collection_et_ordre.md`](fonctions/02_handler_collection_et_ordre.md).

---

## 2. Reproduire l'ordre de distribution (test)

```csharp
var router = new SignalRouter();
var log = new List<string>();
router.AddSignalReceiver<MapLoadedSignal>(_ => log.Add("A"));
router.AddSignalReceiver<MapLoadedSignal>(_ => log.Add("B"));
router.AddSignalReceiver<MapLoadedSignal>(_ => log.Add("C"));
router.PostSignal(default(MapLoadedSignal));
// attendu : A, B, C  (ordre d'abonnement)
```

Test de réentrance :

```csharp
router.AddSignalReceiver<MapLoadedSignal>(_ => {
    log.Add("A");
    router.AddSignalReceiver<MapLoadedSignal>(_ => log.Add("D")); // différé
});
router.AddSignalReceiver<MapLoadedSignal>(_ => log.Add("B"));
router.PostSignal(default(MapLoadedSignal));
// attendu 1er post : A, B  (D pas encore)
// attendu 2e post  : A, D, B  (D inséré en fin -> après B ? voir ci-dessous)
```

> **Attention** : `D` est ajouté à la **fin** de `_handlers` à la fin du premier
> `Handle`. Au second post, l'ordre est `A, B, D` (A et B étaient déjà là).
> Le test doit donc attendre `A, B` puis `A, B, D`.

Test de retrait différé :

```csharp
Action<MapLoadedSignal> b = _ => log.Add("B");
router.AddSignalReceiver<MapLoadedSignal>(_ => { log.Add("A"); router.RemoveSignalReceiver<MapLoadedSignal>(b); });
router.AddSignalReceiver<MapLoadedSignal>(b);
router.PostSignal(default(MapLoadedSignal));
// 1er post : A, B (B est encore dans la liste itérée) puis retiré
// 2e post  : A
```

---

## 3. Tracer les signaux au runtime (Frida)

Objectif : journaliser chaque `PostSignal<T>` avec son type.

1. Trouver l'adresse de `PostSignal<T>` pour le signal voulu :

```powershell
python -u find_group.py "MapLoadedSignal" | Select-String "PostSignal"
```

2. Poser un hook Frida sur l'adresse (le signal est passé en `rdx` pour un
   struct de 8 octets ; l'ABI dépend de la taille) :

```javascript
// ba_signal_trace.js — exemple MapLoadedSignal (struct 8 octets, rdx = pointeur)
const base = Module.findBaseAddress('GameAssembly.dll');
const post = base.add(0x1811F3260 - 0x180000000);
Interceptor.attach(post, {
  onEnter(args) {
    const map = args[1]; // rdx = Map*
    console.log('[MapLoadedSignal] Map=' + map);
  }
});
```

3. Lancer le client avec le loader Steam, déclencher un chargement de carte,
   lire la console Frida.

> Pour un `struct` de taille > 16 octets, le signal est passé **par pointeur**
> sur la pile (voir l'ABI Windows x64) ; lire `args[1]` comme adresse et
> déréférencer selon les offsets de
> [`01_cartographie_stack.md`](01_cartographie_stack.md) §3.

---

## 4. Dumper la carte producteurs/abonnés

```powershell
python -u _signals_map.py > _signals_map.tsv
python -u _signals_report.py > _signals_report.tsv
```

Attendu : `_signals_map.tsv` = 628 lignes de données ;
`_signals_report.tsv` = 86 lignes + en-tête.

Filtrer un signal :

```powershell
Select-String -Path _signals_map.tsv -Pattern "`tMapLoadedSignal$"
```

Lire : `caller_va`, `caller_group`, `caller_sig`, `kind` (`post`/`add`/`remove`).

---

## 5. Ajouter un signal dans une reconstruction

```csharp
// 1) le message
namespace Uncapped.Signals;
public readonly struct MyFeatureSignal
{
    public readonly uint EntityId;
    public readonly int Value;
    public MyFeatureSignal(uint entityId, int value) { EntityId = entityId; Value = value; }
}

// 2) le producteur
public void OnFeatureHappened(uint id, int value)
{
    _signalRouter.PostSignal(new MyFeatureSignal(id, value));
}

// 3) l'abonné
public void Initialize()
{
    _signalRouter.AddSignalReceiver<MyFeatureSignal>(OnMyFeatureSignal);
}
public void Release()
{
    _signalRouter.RemoveSignalReceiver<MyFeatureSignal>(OnMyFeatureSignal);
}
private void OnMyFeatureSignal(MyFeatureSignal s) { /* ... */ }
```

Aucun enregistrement central : le premier `AddSignalReceiver<MyFeatureSignal>`
crée la collection.

---

## 6. Vérifier qu'un signal est vivant

```powershell
# 1) présence dans le binaire
Select-String -Path 'serveur\Il2CppInspector_output\il2cpp.json' -Pattern 'MonSignal' -SimpleMatch |
  Measure-Object

# 2) présence d'un PostSignal / AddSignalReceiver
python -u find_group.py "MonSignal" | Select-String "PostSignal|AddSignalReceiver|Handle"

# 3) appelants
python -u _signals_map.py > _signals_map.tsv
Select-String -Path _signals_map.tsv -Pattern "`tMonSignal$"
```

Si (1) = 0 : le type est **mort** dans ce build (voir §7).

---

## 7. Vérifier un signal mort

```powershell
foreach ($n in @("UIPostGamePGRewardDismissSignal","UIPostGamePGUnitChoicePopupSignal")) {
  $c = (Select-String -Path 'serveur\Il2CppInspector_output\il2cpp.json' -Pattern $n -SimpleMatch | Measure-Object).Count
  "$n : $c"
}
# attendu : 0 pour les deux
```

---

## 8. Vérifier l'absence de régression (documentation)

```powershell
python -u _audit_roadmap_types.py Uncapped.Signals          # 86 types, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                   # odd_fences 0
```

---

## 9. Voir aussi

- [`fonctions/05_ajouter_un_signal.md`](fonctions/05_ajouter_un_signal.md)
- [`08_verifications.md`](08_verifications.md)