# Validité IL des assemblages reconstruits — mesure du 26/10/2026

> But : décider si la réparation méthode par méthode de `RGame.dll` peut
> débloquer le client Mono (`MainProjectBuild2`) dans un délai raisonnable.
> Réponse courte : **non**, le volume est structurel (voir § 2 et § 5).

## 1. Méthode

L'outil `serveur/analysis/ilcheck/ilcheck.cs` est compilé avec le `mcs` de
Unity **2022.3.40f1** et exécuté avec le `mono.exe` de la **même** édition :
c'est le runtime exact du jeu. Pour chaque méthode :

1. `RuntimeHelpers.PrepareMethod` ;
2. `MethodHandle.GetFunctionPointer()`, qui force la compilation JIT.

Mono lève alors la même `InvalidProgramException` que celle observée dans
`Player.log` (`Invalid IL code in …: IL_xxxx: add`). `scan.ps1` découpe le
balayage par lots de types et relance le processus après un plantage du JIT
(SIGSEGV interne à Mono), en sautant le type fautif.

## 2. Résultats

| Assemblage | Types | Méthodes fautives | `InvalidProgramException` | `FieldAccessException` | autres |
| --- | ---: | ---: | ---: | ---: | ---: |
| `RGame.dll` | 2 767 | **≥ 823** | 655 | 163 | 5 |
| `DoozyRuntime.dll` | 879 | **3 234** | 2 545 | 647 | 42 |

Précisions :

- `RGame.dll` : le JIT Mono plante (code `0xC0000005`) au **70ᵉ type** ; le
  balayage n'a pas pu aller plus loin. **823 est donc un minimum**, pas un
  total.
- `DoozyRuntime.dll` : balayage complet malgré 12 plantages du JIT. Le dernier
  lot traité (types 761 à 879) donne 399 méthodes fautives sur 425 vérifiées,
  soit ~94 % — le taux ne diminue pas en fin d'assemblage.
- Les types les plus touchés sont précisément ceux dont dépend l'UI :
  `Doozy…UIContainer` 61, `FlowGraph` 52, `Signal` 52, `Reaction` 50,
  `UIAnimation` 42, `UITooltip` 42, `SignalsService` 38 ; côté `RGame` :
  `Deck` 39, `AudioManager` 37, `SoundCollectionState` 23,
  `AssetMemoryExtension` 23, `AnnouncerManager` 22, `MusicManager` 19,
  `AssetMemoryManager` 13.

## 3. Nature des défauts

1. **Fausse adresse de champ** — signature de `RGameInit` `IL_03D5` :
   `ldarg.0; ldc.i4 <offset>; add; stloc V` puis, plus loin, `stloc V` pour
   écrire. `add` sur une référence et `stloc` d'un pointeur dans un `object`
   sont invalides. Cpp2IL a remplacé `ldflda`/`stfld` par une arithmétique de
   pointeur et un local `object`.
2. **`ldnull; throw`** à la place d'une expression (chargement de
   `_managersSceneSO`, branche morte, etc.).
3. **Tokens génériques faux** : `AsyncOperationHandle<object>` au lieu de
   `<GameSceneSO>`, `Task::get_IsCompleted` au lieu de
   `TaskAwaiter<T>::get_IsCompleted`, `stfld` sur un champ d'une autre
   instanciation.
4. **Accès à des champs privés d'une autre classe** — 163 + 647
   `FieldAccessException` : Cpp2IL a perdu l'accessibilité d'origine
   (`internal`, `InternalsVisibleTo`) ; `fix-access` n'en couvre qu'une partie.
5. **Types inexistants** (`System.Int32Enum`, 19 + 3 `TypeLoadException`) et
   quelques `MissingMethodException`.

Aucun de ces défauts n'est isolé : ce sont des artefacts systématiques du
décompilateur sur les méthodes à machine à états, les propriétés et les
génériques.

## 4. Conséquence pour `RGameInit/<Start>d__20`

La réparation de `MoveNext` (offsets, `ldnull; throw`, dispatch d'états,
`<loadTableTasks>`) reste faisable et a été cartographiée, mais **elle ne
débloque pas le menu** :

- l'UI est portée par Doozy, dont `UIContainer` (61), `UIView` (25),
  `Reaction` (50) et `FlowGraph` (52) sont cassés ;
- `RGame.dll` casse dès les types de deck, d'audio et de gestion d'assets
  utilisés au démarrage.

Autrement dit, réparer `RGameInit` déplace le premier message d'erreur de
quelques secondes, sans rendre le client utilisable.

## 5. Recommandation

1. **Ne pas poursuivre la réparation méthode par méthode comme voie
   principale.** Le client retail (IL2CPP) + FrontEmu + relais reste la voie
   jouable et validée : LAN 1v1/2v2, amis Steam réels (App ID 480), replays.
2. Si le projet Mono doit avancer, repartir d'une **régénération complète**
   (Cpp2IL récent, Il2CppInterop, ou reconstruction C# à partir du dump)
   plutôt que de corriger les artefacts un par un.
3. Garder `ilcheck` comme **tableau de bord** : il donne la liste complète des
   méthodes fautives en quelques minutes, au lieu d'un plantage par lancement
   du jeu. Toute passe de correction peut être mesurée avant/après.
4. Ne pas confondre les deux voies dans la documentation : `LanTestBuild` et le
   client retail sont supportés ; `MainProjectBuild2` est un laboratoire.

## 6. Reproduire

```powershell
$mono = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\MonoBleedingEdge\bin\mono.exe'
$mcs  = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Data\MonoBleedingEdge\lib\mono\4.5\mcs.exe'

& $mono $mcs -out:serveur\analysis\ilcheck\ilcheck.exe serveur\analysis\ilcheck\ilcheck.cs
powershell -ExecutionPolicy Bypass -File serveur\analysis\ilcheck\scan.ps1 -Assembly DoozyRuntime.dll
powershell -ExecutionPolicy Bypass -File serveur\analysis\ilcheck\scan.ps1 -Assembly RGame.dll
```

Les résultats sont écrits dans `%TEMP%\ba_ilcheck_<assemblage>.txt`. Pour un
type précis :

```powershell
& $mono serveur\analysis\ilcheck\ilcheck.exe `
  'E:\Battle Aces (Beta)\unity\MainProjectBuild2\BattleAces_Data\Managed' `
  DoozyRuntime.dll 'Doozy.Runtime.UIManager.Containers.UIView'
```

`ilcheck.exe` n'est pas versionné (`.gitignore` : `*.exe`).
