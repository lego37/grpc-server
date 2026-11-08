# MEC (Movement Effect Corporation)

**Identité** : **MEC** – coroutines performantes (`MEC.dll`, 1 classe
`MonoScript` (`Timing`), aucune `MonoBehaviour`) — **prouvé** (code).
**Sources** : `Assets/Plugins/MEC.dll` ; `DiffableCs/MEC/**` ; 49 fichiers de
jeu référencent `CoroutineHandle`.

## 1. Rôle et frontière

Remplaçant de `UnityEngine.Coroutine` : un **scheduler** de coroutines
(`IEnumerator<float>`) avec handles, segments (`Update`/`LateUpdate`/`FixedUpdate`),
layers, tags et arrêt par handle. MEC **possède** le scheduler ; le jeu
**possède** les coroutines.

## 2. Cartographie

| Type | Rôle |
|---|---|
| `MEC.Timing` (static) | point d'entrée : `RunCoroutine`, `KillCoroutines`, `IsRunning`, `PauseCoroutines`, … |
| `MEC.CoroutineHandle` (struct) | handle retourné par `RunCoroutine`, permet `KillCoroutines(handle)` |
| `MEC.Segment` | `Update`, `LateUpdate`, `FixedUpdate`, `SlowUpdate` |

Aucun composant : `Timing` est une classe statique, pas un `MonoBehaviour`
(c'est pourquoi la preuve par assets est **nulle** pour MEC).

## 3. Flux d'exécution

```
RGameInit / RGameSingleton / AudioManager / ...
   -> CoroutineHandle h = Timing.RunCoroutine(MaCoroutine(), Segment.Update)
   -> Timing met a jour ses listes a chaque segment Unity
   -> Timing.IsRunning(h) / Timing.KillCoroutines(h)
```

Fichiers référençant `CoroutineHandle` (échantillon prouvé) :
`AIPlayerProcess.cs`, `AudioManager.cs`, `CommandPanel.cs`,
`EventHandleManager.cs`, `InGameTimelineController.cs`,
`ManagedLifecyclePoolManager`3.cs`, `MenuSceneManager.cs`, `MinimapManager.cs`,
`RGameInit.cs`, `RGameSingleton.cs`.

Le désassemblage LOT-21 confirme l'appel runtime :
`UISelectableColorAnimatorBindReceiver.Initialize` (`0x183D6D1A0`) appelle
`Timing.RunCoroutineLate(IEnumerator<float>)` et manipule un
`CoroutineHandle`.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `Timing.RunCoroutine(IEnumerator<float>)` | `MEC` | coroutine | `CoroutineHandle` |
| `Timing.KillCoroutines(CoroutineHandle)` | `MEC` | handle | coroutine arrêtée |
| `Timing.IsRunning(CoroutineHandle)` | `MEC` | handle | booléen |
| `Timing.RunCoroutineLate(...)` | `MEC` | coroutine | handle (segment `LateUpdate`) |

## 5. Points d'entrée

- `Timing.RunCoroutine(...)` : démarrer.
- Le **handle** doit être conservé pour arrêter (`KillCoroutines`).
- `Segment` : choisir `Update`/`LateUpdate`/`FixedUpdate`.
- `layer`/`tag` : regroupement pour `KillCoroutines` en masse.

## 6. Contraintes

- Une coroutine MEC doit être un `IEnumerator<float>` (et non
  `IEnumerator`) : `yield return Timing.WaitForSeconds(t)`.
- Un `CoroutineHandle` non arrêté survit au `MonoBehaviour` appelant : le jeu
  stocke donc les handles (`RGameInit._smokeTestTimeout`, etc.) et les tue
  explicitement.
- `Timing` est un singleton statique : appeler `Timing.RunCoroutine` avant
  l'initialisation peut échouer.
- Ne **pas** mélanger avec `StartCoroutine` (deux schedulers distincts).

## 7. Exemples techniques

```csharp
using MEC;

public class Exemple : MonoBehaviour
{
    private CoroutineHandle _handle;

    private void Start()
    {
        _handle = Timing.RunCoroutine(MaCoroutine(), Segment.Update);
    }

    private IEnumerator<float> MaCoroutine()
    {
        yield return Timing.WaitForSeconds(1f);
        // ...
    }

    private void OnDestroy()
    {
        Timing.KillCoroutines(_handle);
    }
}
```

## 8. Recettes

```powershell
python -u _lot22_asm_refs.py MEC
python -u find_group.py "MEC/Timing" | Select-Object -Last 1
# preuve runtime :
python -u _utils_summarize.py _integ_dis_misc.u8.txt 0x183D6D1A0
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| `CoroutineHandle` référencé dans 49 fichiers de jeu | **prouvé** | `_lot22_asm_refs.txt` |
| `CoroutineHandle` n'existe que dans `MEC.dll` | **prouvé** | `_lot22_whois_type.py` |
| `Timing.RunCoroutineLate` appelé au runtime | **prouvé** | désassemblage `0x183D6D1A0` (LOT-21) |
| 0 composant | **prouvé** | `_audit_prefab_scripts.json` |

**État** : complet.