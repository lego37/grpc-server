# Cœur des tweens UI (DOTween)

**Identité** : `Uncapped.IUITween`, `Uncapped.IUITweenRunnerProvider`,
`Uncapped.UITween`, `Uncapped.UITweenComponent`, `Uncapped.UITweenRunner`,
`Uncapped.UITweenSequence` (+ `SequenceList`) — `RGame.dll` — **prouvé**.
**Sources** : `DiffableCs/RGame/Uncapped/{IUITween,IUITweenRunnerProvider,UITween,
UITweenComponent,UITweenRunner,UITweenSequence}.cs` ; désassemblage
`_integ_dis_tween.u8.txt`.

## 1. Rôle et frontière

Orchestrer **un tween DOTween par runner**, avec priorités d'interruption,
annulation, lecture inversée et restauration. **Ne possède pas** le moteur
DOTween (les `Tween` viennent de `DG.Tweening`) ni les valeurs cibles (fournies
par les sous-classes `UITween*`).

## 2. Cartographie

Voir [`../01_cartographie_stack.md`](../01_cartographie_stack.md) §2. Résumé :

| Type | Champs (offset) |
|---|---|
| `UITween` | `_interruptPriority` 0x10, `_activePriority` 0x14, `_holdAtEnd` 0x18 |
| `UITweenComponent` | `_runners` 0x20, `_internalHandle` 0x28 |
| `UITweenRunner` | `_tweenHandle` 0x10, `_activeTween` 0x18, `_tweenHandleGen` 0x20, `_cleanAction` 0x28, `_activeEventProvider` 0x30 |
| `UITweenSequence` | `_loops` 0x20, `_sequenceConfig` 0x28, `_handle` 0x30 |
| `SequenceList` | `ConcurrentTweens` 0x10 |

## 3. Flux d'exécution

Voir [`../02_flux_execution.md`](../02_flux_execution.md) §1. Points clés :

- `UITweenComponent.RequestTween` choisit le runner par
  `tween.InterruptPriority` puis délègue à `UITweenRunner.RequestTween`.
- `UITweenRunner.RequestTween` refuse un tween de priorité `<=` à l'actif,
  sinon `Kill(false)` l'ancien et démarre le nouveau.
- `CanInterrupt => !HoldAtEnd`.
- `UITweenSequence` : groupes concurrents insérés séquentiellement dans un
  `Sequence`.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `RequestTween` | `DG.Tweening` | `IUITween` + provider | handle |
| `Clean` | `TweenExtensions.Kill` | handle | tween tué |
| `RequestBackward` | `TweenExtensions.PlayBackwards` | handle | lecture inversée |
| `SequenceList.Merge` | `Sequence.DoInsert` | `Sequence` | groupe inséré |
| `EnsureCachedCleanAction` | `Action` (allocation unique) | — | callback `OnComplete` |

## 5. Points d'entrée

`UITweenComponent.RequestTween` (0x183B8BDE0) est **l'unique** entrée
d'exécution pour l'UI. Étendre = fournir de nouvelles sous-classes `UITween`
(voir [`03_uitween_targets.md`](03_uitween_targets.md)).

## 6. Contraintes

- Un `UITweenRunner` = un tween actif ; handle générationnel
  (`_tweenHandleGen`), `IsHandleOwner` compare `_tweenHandleGen == handle`.
- `Kill(false)` n'invoque pas `OnComplete`.
- `Sequence` n'accepte pas de tweens imbriqués (`ValidateAddToSequence`).
- `SetTarget(this)` obligatoire pour le nettoyage par cible.

## 7. Exemples techniques

```csharp
public class UITweenComponent : MonoBehaviour, IUITweenRunnerProvider
{
    private List<UITweenRunner> _runners;   // 0x20
    private int _internalHandle;            // 0x28

    public bool RequestTween(IUITween tweenData, IMonoEventProvider eventProvider)
    {
        var runner = Runner(tweenData.InterruptPriority);   // index = priorité
        return runner.RequestTween(tweenData, eventProvider, ref _internalHandle);
    }
    public UITweenRunner Runner(int index) { /* alloue _runners si besoin */ }
    public void RequestStop()     { /* foreach runner → RequestStop(ref _internalHandle) */ }
    public void RequestBackward() { /* foreach runner → RequestBackward(ref _internalHandle) */ }
    public void Clean()           { /* foreach runner → Clean() */ }
    private void OnDisable() => Clean();
}
```

## 8. Recettes

```powershell
python -u _integ_methods.py
$v = (Get-Content _integ_va_tween.txt)
python -u il2cpp_disasm.py @v > _integ_dis_tween.txt 2>&1
python -u _utils_summarize.py _integ_dis_tween.u8.txt 0x183B898B0 0x183B8A190
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `CanInterrupt = !HoldAtEnd` | prouvé | 0x183B87B00 (`cmp byte [rcx+0x18],0 ; sete al`) |
| `RequestTween` refuse priorité `<=` | prouvé | 0x183B898B0 (`cmp ebx,eax ; jle`) |
| `Clean` = `Kill(false)` + cleanup | prouvé | 0x183B89770 (`TweenExtensions.Kill`) |
| `RequestBackward` = `PlayBackwards` | prouvé | 0x183B8A190 (`0x1809A9DA0`) |
| `SequenceList.Merge` = `DoInsert(...,0)` | prouvé | 0x183B8AFD0 (`0x1809AC750`) |
| `UITweenComponent.OnDisable → Clean` | prouvé | 0x183B8BB40 |

**État** : complet.