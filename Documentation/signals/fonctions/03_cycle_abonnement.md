# fonctions/03 — Cycle d'abonnement

**Rôle** : comment les abonnés s'inscrivent et se désinscrivent, avec les
patterns réellement utilisés dans le retail.

**État** : **complet**.

---

## 1. Contrat de cycle de vie

Le client définit des interfaces de cycle de vie (`RGame.Interfaces/Uncapped/Lifecycle/`) :

| Hook | Moment | Usage typique |
|---|---|---|
| `IInitializeHandler.Initialize()` | après injection des dépendances | `AddSignalReceiver` |
| `ICreateHandler.Create()` | création d'un objet de scène/UI | `AddSignalReceiver` |
| `IReleaseHandler.Release()` | avant destruction | `RemoveSignalReceiver` |
| `IDestroyHandler.Destroy()` | destruction effective | `RemoveSignalReceiver` |

Preuve : les appelants de `AddSignalReceiver` sont presque tous des
`Initialize`/`Create` et leurs symétriques `Release`/`Destroy`
(`_signals_map.tsv`).

---

## 2. Pattern « paire symétrique »

```csharp
private void Initialize() => _router.AddSignalReceiver<XSignal>(OnX);
private void Release()    => _router.RemoveSignalReceiver<XSignal>(OnX);
private void OnX(XSignal s) { /* ... */ }
```

Exemples prouvés :

| Classe | Add (VA) | Rmv (VA) | Signaux |
|---|---|---|---|
| `UIBackListenerComponent` | `0x183D4E2F0` | `0x183D4E3F0` | `UIBackSignal` |
| `UIShowContextMenu` | `0x183D69130` | `0x183D69210` | `DragAndDropStartedSignal` |
| `UnitDeckSlotVM` | `0x183CEF080` | `0x183CEF230` | `PointerStart/EndHoverUnitDeckSlot` |
| `IngameMusicSelectionVM` | `0x183D13C50` | `0x183D14320` | `PlayerMusicSelectionChanged`, `PreviewMusicTrackChanged` |
| `BundlePreviewVM` | `0x183C96D30` | `0x183C96E00` | `SelectedBundleItemChanged` |
| `ProgressionVM` | `0x183D32AF0` | `0x183D32C40` | `SelectedBundleItemChanged`, `SelectedProgressionRewardItemChanged` |

---

## 3. Pattern « abonnement tardif, retrait en traitant »

Utilisé par les objectifs (coroutines `Await`) : on s'abonne juste avant
d'attendre, on se retire dès que le signal est traité.

```csharp
private IEnumerator Await()
{
    _router.AddSignalReceiver<UIBackSignal>(OnBack);
    _flag = false;
    while (!_flag) yield return null;
    _router.RemoveSignalReceiver<UIBackSignal>(OnBack);
}
private void OnBack(UIBackSignal s) => _flag = true;
```

Preuves : `HighlightAbilityFromUnitSelect+<Await>d__30.MoveNext()`
(`0x183D8D550`) apparaît **à la fois** en `add` et en `remove` ; idem pour
`WaitForAnyScreenTransition` (`0x183D9B570`).

**Conséquence** : pendant l'attente, le handler est actif ; il est retiré même
si la coroutine est interrompue **seulement si** un `finally`/`CleanUp` le fait
(à vérifier au cas par cas).

---

## 4. Pattern « s'abonner à un flux de durée de vie »

Certains objets s'abonnent à des signaux de **session** pour se réinitialiser :

| Abonné | Signal | But |
|---|---|---|
| `UIUnit3DRenderer` (`0x183D3BA30`) | `ResetSystemsAndManagersSignal` | vider les rendus 3D |
| `RGameTutorial01State.TransitionIn` (`0x183DEF240`) | `ResetSystemsAndManagersSignal` | reset avant tutoriel |
| `OverlayCanvasController.Create` (`0x183B55480`) | `ShowLoadingScreen`, `HideLoadingScreen`, `CycleLoadingScreenTip`, `ReadyToPlay` | piloter l'overlay |
| `RGameMainListenerStack.RegisterListeners` (`0x183C11790`) | `UIPostGameFlowEndSignal` | fin de flux post-game |

---

## 5. Objets poolés

Les ViewModels et écrans sont souvent **poolés** (voir
[`../../ui_menus/services/06_uipoolmanager_et_pools.md`](../../ui_menus/services/06_uipoolmanager_et_pools.md)).
Un objet poolé doit :

1. s'abonner dans `Initialize()` (appelé à chaque sortie du pool) ;
2. se désabonner dans `Release()` (appelé à chaque retour au pool).

Sinon : double abonnement au 2e usage → handler appelé deux fois.

---

## 6. Fuites (prouvé par conception)

Le routeur garde `Action<TSignal>` (référence **forte**). Si un abonné ne se
désabonne pas :

- il reste vivant (mémoire managée) ;
- son handler est appelé après la destruction de son `GameObject` →
  `MissingReferenceException` / `NullReferenceException` dans le handler.

Les scènes qui détruisent des abonnés doivent donc appeler `Release`/`Destroy`.
Les appelants prouvés le font (paire symétrique) ; les cas sans `Rmv`
(`AudioManager.Init` `0x183B343B0`) suggèrent un abonnement **permanent** voulu.

---

## 7. Réimplémentation d'un abonné propre

```csharp
public sealed class MyController : IInitializeHandler, IReleaseHandler
{
    private readonly SignalRouter _router;
    public MyController(IGameDependenciesProvider deps) => _router = deps.SignalRouter;

    public void Initialize()
    {
        _router.AddSignalReceiver<MapLoadedSignal>(OnMapLoaded);
        _router.AddSignalReceiver<ReadyToPlaySignal>(OnReady);
    }

    public void Release()
    {
        _router.RemoveSignalReceiver<MapLoadedSignal>(OnMapLoaded);
        _router.RemoveSignalReceiver<ReadyToPlaySignal>(OnReady);
    }

    private void OnMapLoaded(MapLoadedSignal s) { /* ... */ }
    private void OnReady(ReadyToPlaySignal s)   { /* ... */ }
}
```

---

## 8. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| paires Initialize/Release | prouvé | `_signals_map.tsv` |
| abonnement tardif des objectifs | prouvé | `0x183D8D550` en add et remove |
| abonnements permanents (`AudioManager`) | prouvé | `0x183B343B0` sans `remove` |
| delegates forts | prouvé | `List<Action<T>>`, pas de `WeakReference` |

État : **complet**.

---

## 9. Voir aussi

- [`../02_flux_execution.md`](../02_flux_execution.md) §9
- [`../../systems/06_recettes.md`](../../systems/06_recettes.md)
- [`../../ui_menus/services/06_uipoolmanager_et_pools.md`](../../ui_menus/services/06_uipoolmanager_et_pools.md)