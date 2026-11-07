# services/12 — Signaux morts, orphelins et génériques

**Rôle** : documenter les cas **prouvés** de signaux qui ne participent pas (ou
plus) au flux, et le seul type générique. Ces cas sont importants pour ne pas
« reconstruire » du code qui n'existe pas dans le build `37822`.

**État** : **complet**.

---

## 1. Signaux absents du binaire (2)

| Type | Occurrences `il2cpp.json` | Méthodes | `TypeInfo` |
|---|---:|---|---|
| `UIPostGamePGRewardDismissSignal` | **0** | 0 | 0 |
| `UIPostGamePGUnitChoicePopupSignal` | **0** | 0 | 0 |

Preuve :

```powershell
foreach ($n in @("UIPostGamePGRewardDismissSignal","UIPostGamePGUnitChoicePopupSignal")) {
  (Select-String -Path 'serveur\Il2CppInspector_output\il2cpp.json' -Pattern $n -SimpleMatch | Measure-Object).Count
}
# 0 / 0
```

**Interprétation** : ces types existent dans le **dump managé**
(`DiffableCs`) mais ont été **retirés ou jamais compilés** dans le binaire
retail. Aucun `PostSignal`, aucun `AddSignalReceiver`, aucun `HandlerCollection`,
aucun `TypeInfo` : impossible qu'ils circulent.

**Conséquence pour une reconstruction** : ne pas les implémenter « parce qu'ils
sont déclarés ». Le flux Proving Grounds utilise
`UIPostGamePGUnitChoiceSelectedSignal` (présent, §4) ; le popup et le dismiss
sont peut-être gérés autrement (UI directe) ou supprimés du jeu.

---

## 2. Signaux postés sans abonné (4)

| Signal | `PostSignal<T>` | `AddSignalReceiver<T>` | `RemoveSignalReceiver<T>` |
|---|---|---|---|
| `UIPostGamePopUpDismissSignal` | `0x1811F3650` | **non** | **non** |
| `UIPostGamePGUnitChoiceSelectedSignal` | `0x1811F3A50` | **non** | **non** |
| `UIShopRewardUnlockContinueSignal` | `0x1811F3650` | **non** | **non** |
| `UIShopRewardUnlockEquipSignal` | `0x1811F3650` | **non** | **non** |

Les producteurs existent (`PostGameLevelUpNoticeVM`, `ProvingGroundsUnitChoiceDialogVM`,
`UIShopRewardUnlockVM`) mais **aucun** `HandlerCollection<T>` n'est créé pour ces
types : le `PostSignal<T>` fait un lookup qui échoue et **retourne sans rien
faire** (voir [`../02_flux_execution.md`](../02_flux_execution.md) §3).

**Interprétation** : ces boutons « continuer/équiper » appellent une logique
directe (méthode du VM) **et** postent un signal que personne n'écoute — reste
d'une ancienne architecture ou point d'extension laissé inactif.

---

## 3. Signaux écoutés sans producteur (3)

| Signal | `AddSignalReceiver<T>` | `PostSignal<T>` |
|---|---|---|
| `CycleLoadingScreenTipSignal` | oui (`0x1811F2090`, abonné `OverlayCanvasController.Create` `0x183B55480`) | **non** |
| `ToggleDynamicResolutionTuningSignal` | oui (`0x1811F2090`, abonné `DynamicResolutionSystem..ctor` `0x183C21970`) | **non** |
| `DebugDrawPopupTextSignal` | oui (`0x1811F2090`, abonné `DebugDrawSystem..ctor` `0x183C1A110`) | **non** |

Recherche d'un chemin `object` : **aucun** appelant de `PostSignal(object)`
(`0x183E57C80`) dans `RGame*`, `Assembly-CSharp*`, `DoozyRuntime`. Ces trois
signaux ne sont donc **jamais émis** par le code compilé scanné.

**Interprétation** : abonnements defensifs / debug, ou producteur prévu mais
non compilé (console de debug, build de dev). Ne pas supposer qu'ils se
déclenchent en jeu.

---

## 4. `UIObjectRequestSignal<T>` (générique)

### 4.1 Définition

```csharp
namespace Uncapped.Signals;
public struct UIObjectRequestSignal<T>
{
    public Action<T> Callback; // Field offset: 0x0
}
```

### 4.2 Usage prouvé

| Classe | Méthode | Rôle |
|---|---|---|
| `UIObjectAccessorComponent<T>` (`Uncapped.UI`) | `HandleUIObjectRequest(UIObjectRequestSignal<T>)` | reçoit un objet UI et le passe au callback |
| `UIObjectInstanceAccessorComponent<T>` (MonoBehaviour) | `HandleUIObjectRequest(UIObjectRequestSignal<T>)`, `Register()`, `Unregister()` | idem pour une instance sérialisée |

Ces composants implémentent `IInjectMenuDependencies` : ils récupèrent le
`SignalRouter` des dépendances de menu, puis `Register()` fait un
`AddSignalReceiver<UIObjectRequestSignal<T>>` et `Unregister()` le retrait.
Preuve : `DiffableCs/RGame/Uncapped/UI/UIObjectAccessorComponent<T>.cs` et
`UIObjectInstanceAccessorComponent<T>.cs`.

### 4.3 Pourquoi la carte ne le voit pas

Le `PostSignal`/`AddSignalReceiver` est **générique dans une méthode
générique** : `T` vient de `UIObjectAccessorComponent<T>`, donc
`PostSignal<UIObjectRequestSignal<T>>` est compilé en code **partagé** et n'a
pas de `MethodInfo` par `T` dans `methodInfoPointers`. On trouve néanmoins
`HandlerCollection<UIObjectRequestSignal<System.Object>>` (678 occurrences du
nom `UIObjectRequestSignal` dans `il2cpp.json`), ce qui prouve l'usage réel.

### 4.4 Réimplémentation

```csharp
public struct UIObjectRequestSignal<T>
{
    public Action<T> Callback;
}

public class UIObjectAccessorComponent<T> : UIObject, IInjectMenuDependencies
{
    private SignalRouter _signalRouter;

    public void Inject(IMenuDependenciesProvider deps)
        => _signalRouter = deps.SignalRouter;

    public virtual void Initialize()
        => _signalRouter.AddSignalReceiver<UIObjectRequestSignal<T>>(HandleUIObjectRequest);

    public virtual void Release()
        => _signalRouter.RemoveSignalReceiver<UIObjectRequestSignal<T>>(HandleUIObjectRequest);

    private void HandleUIObjectRequest(UIObjectRequestSignal<T> signal)
        => signal.Callback(GetObject());
}
```

### 4.5 Point d'entrée

Un producteur qui veut un objet UI typé :

```csharp
router.PostSignal(new UIObjectRequestSignal<MyVM>(vm => Use(vm)));
```

L'accesseur abonné répond via `Callback`. C'est un **request/response one-shot**
(callback porté par le signal), pas un événement.

---

## 5. Bilan

| Catégorie | Nombre | Signaux |
|---|---:|---|
| Absents du binaire | 2 | `UIPostGamePGRewardDismissSignal`, `UIPostGamePGUnitChoicePopupSignal` |
| Postés sans abonné | 4 | `UIPostGamePopUpDismissSignal`, `UIPostGamePGUnitChoiceSelectedSignal`, `UIShopRewardUnlockContinueSignal`, `UIShopRewardUnlockEquipSignal` |
| Écoutés sans producteur | 3 | `CycleLoadingScreenTipSignal`, `ToggleDynamicResolutionTuningSignal`, `DebugDrawPopupTextSignal` |
| Génériques | 1 | `UIObjectRequestSignal<T>` |

Les autres 76 types ont au moins un producteur **et** un abonné (ou sont des
enums imbriqués).

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 2 types à 0 occurrence | prouvé | `Select-String` sur `il2cpp.json` |
| 4 types postés sans `AddSignalReceiver` | prouvé | `methodInfoPointers` / `constructedGenericMethods` |
| 3 types sans `PostSignal` | prouvé | idem |
| `UIObjectAccessorComponent<T>` utilise le signal | prouvé | `DiffableCs` + 678 occurrences |

État : **complet**.

---

## Voir aussi

- [`01_signalrouter.md`](01_signalrouter.md)
- [`../07_pieges_et_limites.md`](../07_pieges_et_limites.md)
- [`../../ui_menus/`](../../ui_menus/README.md)