# 11 — Animations et transitions des menus

> **Note de preuve** : les mentions « limite » de cette fiche remplacent « inféré ». Elles portent sur l'association **nom ↔ offset** de paramètres HDRP et le sens de `FadeOut`, lues dans du **bytecode DXBC** compilé ; épuisement dans ../../LEDGER/04_points_ouverts.md §3.13.


**But** : expliquer comment les menus retail apparaissent, bougent, clignotent et disparaissent, puis donner une recette fidèle pour rejouer ces transitions dans le projet de reconstruction.

**Périmètre** : les 131 prefabs listés par `UIPrefabTable` dans l'export `ripped_2026_2_0_0` (build `37822`, Unity `2022.3.40f1`, Doozy UI + DOTween). Les scènes et les objets 3D du HUD ne sont traités que lorsqu'ils portent une transition UI.

**Preuves utilisées** :

| Preuve | Source | Fiabilité |
|---|---|---|
| Champs, valeurs, hiérarchie | YAML des prefabs (`_ui_animation_inventory.json`) | **Prouvé** |
| Cycle de vie, sémantique des setters | IL de `DoozyRuntime.dll` (`asm_tool dump`) | **Prouvé** |
| Courbes `Easy`/`InEasy`/`OutEasy`/`InOutEasy` | IL de `Bezier.Calculate` + constantes | **Prouvé** |
| Source de temps | IL de `RuntimeHeartbeat.get_timeSinceStartup` | **Prouvé** (`Time.realtimeSinceStartup`) |
| Effet visuel exact de `Spring` | désassemblage natif `0x180934510` | **Prouvé** |
| Ordre exact aller/retour d'un cycle PingPong | IL de `GetAdjustedProgress` + données | **Limite** |

**Ce que cette fiche n'est pas** : une description de l'éditeur Doozy. Tous les composants sont décrits par leurs champs sérialisés, pas par l'interface Unity.

---

## Sommaire

1. [Résumé opérationnel](#1-résumé-opérationnel)
2. [Le composant `UIAnimator`](#2-le-composant-uianimator)
3. [Enums exacts](#3-enums-exacts)
4. [Cycle de vie et déclencheurs](#4-cycle-de-vie-et-déclencheurs)
5. [Sémantique des canaux et des valeurs](#5-sémantique-des-canaux-et-des-valeurs)
6. [Statistiques du retail](#6-statistiques-du-retail)
7. [Le motif visuel global](#7-le-motif-visuel-global)
8. [`MainMenu`](#8-mainmenu)
9. [`LoadingScreen`](#9-loadingscreen)
10. [Écrans, popups et dialogues](#10-écrans-popups-et-dialogues)
11. [HUD : `UIInGameContent`](#11-hud-uiingamecontent)
12. [Autres mécanismes d'animation](#12-autres-mécanismes-danimation)
13. [Recette de réimplémentation](#13-recette-de-réimplémentation)
14. [Pièges](#14-pièges)
15. [Annexes](#15-annexes)

---

## 1. Résumé opérationnel

### 1.1 Trois mécanismes, pas quatre

| Mécanisme | Occurrences | Rôle réel |
|---|---:|---|
| `Doozy.Runtime.Reactor.Animators.UIAnimator` | **3 043** composants, **3 383** canaux actifs | toutes les transitions d'écran, de bouton, de fond et de texte |
| `Animator` + `AnimationClip` | **1** (`WarningIcon`) | clignotement d'alerte in-game |
| `PlayableDirector` | **1** (`IntroDirector`) | activation séquencée des 5 blocs du HUD |
| `UIFadeEffect` (RGame) | **1** (`OptionsMenu/BindConfirmationTag`) | fondu alpha d'un tag de confirmation |

Il n'y a **aucun** `DOTweenAnimation`, **aucun** `Animation` (classe 111) dans les prefabs, **aucune** animation de propriété de matériau, **aucun** `Animator` avec contrôleur en dehors de `WarningIcon`, et **aucune** Timeline en dehors de `IntroDirector`.

### 1.2 Où sont les animations

Sur 131 prefabs, **95** contiennent au moins un `UIAnimator` et **36** n'en contiennent aucun. Les 36 sans animation sont des items de liste, des aperçus de récompense et des lignes de collection : ils apparaissent avec leur parent, ou instantanément.

| Prefab | `UIAnimator` | Canaux actifs |
|---|---:|---:|
| `UIInGameContent` | 293 | 342 |
| `PlayerProfileScreen` | 336 | 336 |
| `UncappedTVMainScreen` | 321 | 321 |
| `PlayerAnchoredIntelligenceBar` | 192 | 192 |
| `WatcherIntelligenceBar` | 192 | 192 |
| `PostGame_BattlepassRewardsScreen` | 125 | 155 |
| `PostGame_MatchResultScreen` | 120 | 135 |
| `MainMenu` | 101 | 120 |
| `FTUERewardsScreen` | 82 | 90 |
| `BattlepassMainScreen` | 78 | 85 |
| `PostGame_FTUEUnitRevealScreen` | 74 | 83 |
| `SelectCosmeticScreen` | 57 | 65 |
| `PostGame_LeaguePromotionScreen` | 54 | 63 |
| `SelectDeckUnitScreen` | 51 | 59 |
| `LoadSaveDeckPopup` | 55 | 57 |
| `PostGame_QuestProgressScreen` | 48 | 55 |
| `CustomGameMainScreen` | 48 | 54 |
| `EditDeckScreen` | 47 | 52 |
| `CollectionUnitInfoScreen` | 46 | 51 |
| `FriendsListMainScreen` | 46 | 50 |
| `CollectionScreen` | 45 | 49 |
| `Common_RejoinGameDialog` | 42 | 47 |
| `PlayMainScreen` | 19 | 19 |
| `LoadingScreen` | 7 | 8 |

La liste complète des 95 prefabs animés est dans `_ui_animation_inventory.json` (`prefabs.*.ui_animators`).

### 1.3 Le signal visuel dominant

**1 152 canaux** (34 % du total) sont exactement :

```text
Fade · 0,3 s · OutQuart · 0 → 1 · aucun délai
```

C'est la signature des menus Battle Aces : chaque élément de contenu apparaît en fondu rapide, souvent en cascade avec des délais de 0,1 à 2,25 s. `PlayerProfileScreen` en contient 336, `UncappedTVMainScreen` 320, `PostGame_MatchResultScreen` 64.

### 1.4 Ce qui ne bouge pas

- **511** canaux `Fade` et **83** canaux `Scale` ont `FromValue == ToValue` : ils sont joués mais ne changent rien. C'est volontaire (valeurs de repos) ou un reste d'auteur.
- **86** des 113 `Fade` en `PlayMode.Spring` sont dans ce cas.
- Les petits dialogues (7 à 9 canaux) sont presque tous des no-op : leur apparition est instantanée. Voir §10.3.

---

## 2. Le composant `UIAnimator`

### 2.1 Identité

| Élément | Valeur |
|---|---|
| Classe | `Doozy.Runtime.Reactor.Animators.UIAnimator` |
| Assembly | `DoozyRuntime.dll` |
| `m_Script.fileID` | `1908799270` |
| `m_Script.guid` | `4e759da709754c0311d5c0d3717a2ea4` |
| Menu Unity | `Reactor/Animators/UI Animator` |
| Prérequis | `[RequireComponent(typeof(RectTransform))]`, `[RequireComponent(typeof(CanvasGroup))]` |

Le composant vit sur le **même GameObject** que le `RectTransform` et le `CanvasGroup` animés. Si le `CanvasGroup` manque, Unity l'ajoute à l'éditeur ; à l'exécution, un `Fade` sans `CanvasGroup` ne s'applique pas.

### 2.2 Bloc YAML

Un `UIAnimator` est un `MonoBehaviour` (classe `114`) dont le corps commence ainsi :

```yaml
MonoBehaviour:
  m_GameObject: {fileID: ...}
  m_Enabled: 1
  m_Script: {fileID: 1908799270, guid: 4e759da709754c0311d5c0d3717a2ea4, type: 3}
  m_Name:
  m_EditorClassIdentifier:
  AnimatorName: TransitionIn
  OnStartBehaviour: 1
  OnEnableBehaviour: 1
  Animation:
    OnPlayCallback:
      m_PersistentCalls:
        m_Calls: []
    OnStopCallback:
      m_PersistentCalls:
        m_Calls: []
    OnFinishCallback:
      m_PersistentCalls:
        m_Calls: []
    AnimationType: 0
    Move:
      Settings: { ... }
      FromValue: [-75, 13.19995, 0]
      ToValue: [0, 13.19995, 0]
      CurrentValue: ...
      Enabled: 1
      StartPosition: [0, 12.19995, 0]
      FromReferenceValue: 0
      ToReferenceValue: 2
      FromCustomValue: [-75, 13.19995, 0]
      ToCustomValue: [0, 13.19995, 0]
      FromOffset: [0, 0, 0]
      ToOffset: [0, 0, 0]
      FromDirection: 13
      ToDirection: 13
    Rotate: { ... }
    Scale: { ... }
    Fade: { ... }
```

Les quatre catégories `Move`, `Rotate`, `Scale`, `Fade` sont **toujours sérialisées**, même désactivées. Les valeurs des catégories désactivées peuvent être absurdes (`Vignette.Move.FromValue.x = -3860`, `Enabled: 0`) : ne jamais les interpréter.

### 2.3 Champs du composant

| Champ | Type | Rôle |
|---|---|---|
| `AnimatorName` | `string` | nom libre, utilisé par le code jeu (`TransitionIn`, `FadeOut`, …) |
| `OnStartBehaviour` | `AnimatorBehaviour` | action dans `Start()` |
| `OnEnableBehaviour` | `AnimatorBehaviour` | action à chaque activation du GameObject |
| `Animation` | `UIAnimation` | conteneur des 4 canaux |

`Animation` porte trois `UnityEvent` (`OnPlayCallback`, `OnStopCallback`, `OnFinishCallback`) et un `AnimationType`. **Les 3 043 composants du retail ont les trois callbacks vides** : aucun prefab ne branche de logique sur le début, la fin ou la boucle.

### 2.4 Champs d'un canal

Chaque canal (`Move`, `Rotate`, `Scale`, `Fade`) répète la même structure :

| Champ | Type | Sens |
|---|---|---|
| `Settings` | `ReactionSettings` | durée, ease, boucles, délais, mode |
| `FromValue` | `Vector3` / `float` | **endpoint effectif de départ** |
| `ToValue` | `Vector3` / `float` | **endpoint effectif d'arrivée** |
| `CurrentValue` | idem | valeur courante sérialisée (état d'éditeur) |
| `Enabled` | `bool` | le canal participe ou non |
| `StartPosition` / `StartRotation` / `StartScale` / `StartAlpha` | idem | valeur de repos d'auteur |
| `FromReferenceValue` / `ToReferenceValue` | `ReferenceValue` | comment résoudre l'endpoint |
| `FromCustomValue` / `ToCustomValue` | idem | valeur custom d'auteur |
| `FromOffset` / `ToOffset` | idem | offset ajouté à `Start*` ou `Current*` |
| `FromDirection` / `ToDirection` | `MoveDirection` | utilisé par l'éditeur pour les présets de position |

`Settings` est **répété dans chaque canal** : un même `UIAnimator` peut avoir une durée et un ease différents pour `Move` et pour `Fade`.

---

## 3. Enums exacts

### 3.1 `AnimatorBehaviour`

| Valeur | Nom | Effet |
|---:|---|---|
| 0 | `Disabled` | ne rien faire |
| 1 | `PlayForward` | jouer de `FromValue` vers `ToValue` |
| 2 | `PlayReverse` | jouer de `ToValue` vers `FromValue` |
| 3 | `SetFromValue` | appliquer `FromValue` sans animation |
| 4 | `SetToValue` | appliquer `ToValue` sans animation |

### 3.2 `PlayMode`

| Valeur | Nom | Effet |
|---:|---|---|
| 0 | `Normal` | une passe `From → To` |
| 1 | `PingPong` | aller-retour ; la progression est repliée par `p' = 1 - \|2p - 1\|` |
| 2 | `Spring` | progression ressort (formule exacte, §13.5) |
| 3 | `Shake` | secousse ; **jamais utilisé** dans le retail |

### 3.3 `UIAnimationType`

| Valeur | Nom |
|---:|---|
| 0 | `Show` |
| 1 | `Hide` |
| 2 | `Loop` |
| 3 | `Button` |
| 4 | `State` |
| 5 | `Reset` |
| 6 | `Custom` |

`AnimationType` est un **label de preset**, pas le canal animé. Ce sont les booléens `Move.Enabled`, `Rotate.Enabled`, `Scale.Enabled`, `Fade.Enabled` qui décident de ce qui joue. Un seul composant du retail porte `AnimationType: 1` : `UIInGameContent/ResearchAnims/FadeOut`.

### 3.4 `ReferenceValue`

| Valeur | Nom | Résolution |
|---:|---|---|
| 0 | `StartValue` | `Start* + Offset` |
| 1 | `CurrentValue` | valeur courante du transform/canvas + `Offset` |
| 2 | `CustomValue` | `*CustomValue`, **offset ignoré** |

### 3.5 `EaseMode`

| Valeur | Nom | Retail |
|---:|---|---|
| 0 | `Ease` | **3 383 canaux** |
| 1 | `AnimationCurve` | 0 |

Aucune `AnimationCurve` n'est utilisée. Le champ `Curve` est toujours la courbe linéaire par défaut.

### 3.6 `MoveDirection`

`Left=0`, `Top=1`, `Right=2`, `Bottom=3`, `TopLeft=4`, `TopCenter=5`, `TopRight=6`, `MiddleLeft=7`, `MiddleCenter=8`, `MiddleRight=9`, `BottomLeft=10`, `BottomCenter=11`, `BottomRight=12`, `CustomPosition=13`.

Le retail utilise presque exclusivement `CustomPosition` : `FromValue`/`ToValue` portent les coordonnées. On trouve seulement 9 canaux `Bottom (3) → CustomPosition`, 1 `Left (0) → CustomPosition` et 1 `Left → Left`.

### 3.7 `Ease` — table complète

| # | Nom | # | Nom | # | Nom |
|---:|---|---:|---|---:|---|
| 0 | `Linear` | 12 | `OutCubic` | 24 | `OutCirc` |
| 1 | `Easy` | 13 | `InOutCubic` | 25 | `InOutCirc` |
| 2 | `InEasy` | 14 | `InQuart` | 26 | `InBack` |
| 3 | `OutEasy` | 15 | `OutQuart` | 27 | `OutBack` |
| 4 | `InOutEasy` | 16 | `InOutQuart` | 28 | `InOutBack` |
| 5 | `InSine` | 17 | `InQuint` | 29 | `InElastic` |
| 6 | `OutSine` | 18 | `OutQuint` | 30 | `OutElastic` |
| 7 | `InOutSine` | 19 | `InOutQuint` | 31 | `InOutElastic` |
| 8 | `InQuad` | 20 | `InExpo` | 32 | `InBounce` |
| 9 | `OutQuad` | 21 | `OutExpo` | 33 | `OutBounce` |
| 10 | `InOutQuad` | 22 | `InOutExpo` | 34 | `InOutBounce` |
| 11 | `InCubic` | 23 | `InCirc` | 35 | `Spring` |

> **Piège** : l'ordre de l'enum Doozy n'est **pas** celui de `DG.Tweening.Ease`. Ne jamais faire `(DG.Tweening.Ease)doozyEase`. `Doozy.Ease.OutQuart = 15`, alors que `DG.Tweening.Ease.OutQuart` a une autre valeur numérique. Utiliser une table de correspondance (§13.4).

### 3.8 Courbes `Easy`

Les quatre easings `Easy` sont des Bézier cubiques, prouvées dans `EasyEaseEasing.Calculate` :

| Nom | Points de contrôle |
|---|---|
| `Easy` | `cubic-bezier(0.25, 0.1, 0.25, 1.0)` |
| `InEasy` | `cubic-bezier(0.42, 0.0, 1.0, 1.0)` |
| `OutEasy` | `cubic-bezier(0.0, 0.0, 0.58, 1.0)` |
| `InOutEasy` | `cubic-bezier(0.42, 0.0, 0.58, 1.0)` |

`Easy` est de loin le plus utilisé (1 484 canaux). Ce n'est pas un `OutQuad` : la courbe démarre vite puis s'arrête doucement, avec une pente initiale proche de 0,4.

---

## 4. Cycle de vie et déclencheurs

### 4.1 Pseudo-code prouvé par IL

```csharp
// ReactorAnimator.Start()
if (Application.isPlaying)
    RunBehaviour(OnStartBehaviour);

// UIAnimator.OnEnable()
if (Application.isPlaying)
{
    Initialize();                       // idempotent, lance InitializeLater en coroutine
    RunBehaviour(OnEnableBehaviour);
    UpdateLayout();                     // recale le RectTransform dans un LayoutGroup
    updateStartPositionInLateUpdate = true;
}

// UIAnimator.OnDisable()
if (Application.isPlaying)
    Stop();
RefreshLayout();

// ReactorAnimator.RunBehaviour(behaviour)
if (behaviour == Disabled) return;
Stop();
switch (behaviour)
{
    case PlayForward:  PlayForward();  break;   // Play(PlayDirection.Forward)
    case PlayReverse:  PlayReverse();  break;   // Play(PlayDirection.Backward)
    case SetFromValue: SetProgressAtZero(); break;
    case SetToValue:   SetProgressAtOne();  break;
}

// UIAnimator.PlayEnableBehaviourAnimations()
if (isActiveAndEnabled)
    RunBehaviour(OnEnableBehaviour);
```

### 4.2 Conséquences

1. **`OnEnable` est le déclencheur universel.** Activer un GameObject qui porte un `UIAnimator` suffit à jouer sa transition, sans appel de code.
2. **`Start` ne joue pas deux fois.** `Start` applique `OnStartBehaviour` une seule fois. `OnEnable` s'applique à chaque activation, y compris après un retour de pool.
3. **Rien ne joue en mode éditeur.** Les deux chemins sont gardés par `Application.isPlaying`.
4. **`Initialize()` est différé.** Il démarre la coroutine `InitializeLater` ; les références et la validation du `CanvasGroup` sont donc prêtes au plus tôt à la frame suivante (**Limite** à partir du nom et de la structure IL).
5. **`Stop()` à la désactivation.** Couper un écran interrompt ses animations ; elles ne reprennent pas à la réactivation, elles **redémarrent** depuis le début.
6. **`SetFromValue` / `SetToValue`** sont des poses instantanées, utiles pour un état initial sans flash.

### 4.3 `UIAnimatorGroup`

`Uncapped.UI.UIAnimatorGroup` est un `MonoBehaviour` qui :

- collecte ses `UIAnimator` enfants dans `Animators` ;
- expose `PlayAllEnableAnimations()`, qui appelle `PlayEnableBehaviourAnimations()` sur chaque animator ;
- appelle `PlayAllEnableAnimations()` dans son `ICreateHandler.Create()`.

Il ne crée pas d'animation supplémentaire : il force seulement le déclenchement quand le GameObject était déjà actif avant l'initialisation du groupe.

### 4.4 `UIContainer.Show()` ne joue rien

`Doozy.Runtime.UIManager.Containers.UIContainer.Show()` ne parcourt **aucun** `UIAnimator`. Il gère l'activation, le `CanvasGroup.blocksRaycasts`, les `ShowHideProgressor` et l'événement `ExecutedCommand`.

Les 170 `UIContainer` du retail ont tous leurs listes `ShowProgressors`, `HideProgressors` et `ShowHideProgressors` **vides**. Conclusion : **le `Show()` d'un `UIContainer` ne produit aucune transition**. Le mouvement vient uniquement de l'activation du GameObject et donc de `OnEnable` sur les `UIAnimator`.

### 4.5 Checklist de reproduction d'un écran

Pour qu'un écran se comporte comme le retail :

1. instancier le prefab **inactif** ;
2. l'activer (`SetActive(true)`) au moment de l'afficher ;
3. laisser les `UIAnimator` jouer leur `OnEnableBehaviour` ;
4. ne pas compter sur `UIContainer.Show()` pour animer ;
5. si un élément doit rejouer à chaque ouverture, le désactiver/réactiver, ou appeler explicitement `PlayForward()`.

---

## 5. Sémantique des canaux et des valeurs

### 5.1 Propriétés animées

| Canal | Propriété écrite | Preuve |
|---|---|---|
| `Move` | `RectTransform.anchoredPosition3D` | `UIMoveReaction.set_currentPosition` → `set_anchoredPosition3D` |
| `Rotate` | `Transform.localEulerAngles` | `UIRotateReaction.set_currentRotation` → `set_localEulerAngles` |
| `Scale` | `Transform.localScale` | `UIScaleReaction.set_currentScale` → `set_localScale_Injected` |
| `Fade` | `CanvasGroup.alpha` | `UIFadeReaction.set_currentAlpha` → `set_alpha` |

`Move` écrit la position **ancrée** (pas la position monde) et **écrase le Z** avec la valeur animée. Tous les presets retail ont `z = 0`, ce qui remet le Z ancré à 0.

`Fade` borne la valeur à `[0, 1]` avant écriture. Les valeurs d'auteur hors bornes sont donc écrêtées.

### 5.2 Résolution des endpoints

| Référence | Formule |
|---|---|
| `StartValue` | `Start* + Offset` |
| `CurrentValue` | valeur actuelle du composant + `Offset` |
| `CustomValue` | `*CustomValue` (offset ignoré) |

Exemples prouvés :

- `BottomFlair` : `StartPosition.y = 59`, mais `FromValue.y = 39` → c'est `FromValue` qui joue.
- `Watermarks/id5` : `ToCustomValue = -300`, mais `ToValue = -250` → c'est `ToValue` qui joue.
- `colorbar_right/0` : `StartScale = (2,1,1)` et `FromOffset.x = 1` → `FromValue = (3,1,1)`.

> **Règle d'or** : lire `FromValue` / `ToValue`. Les champs d'auteur (`Start*`, `FromCustomValue`, offsets, directions) peuvent être périmés ou incohérents ; ils ne servent qu'à l'éditeur.

### 5.3 `Settings`

| Champ | Unité | Sémantique |
|---|---|---|
| `PlayMode` | enum | `Normal`, `PingPong`, `Spring`, `Shake` |
| `EaseMode` | enum | toujours `Ease` |
| `Ease` | enum | courbe |
| `StartDelay` | secondes | attente avant le premier cycle |
| `Duration` | secondes | durée d'un cycle |
| `Loops` | entier | `0`/`1` = une passe, `n` = n cycles, `-1` = infini |
| `LoopDelay` | secondes | pause entre deux cycles |
| `UseRandom*` | bool | **tous à 0** dans le retail |
| `Strength` / `Vibration` / `Elasticity` | — | valeurs par défaut `1` / `8` / `1` |
| `FadeOutShake` | bool | `false` partout |

`Loops = 0` signifie **une seule passe**. `Loops = -1` signifie **infini**. `Loops = 5` produit 5 cycles : c'est ce que montrent les `CountdownTimer` (5 brackets qui pulsent 5 fois sur 5 secondes) et les `FinalSeconds` du `BalanceOfPower` (10 pulses sur 10 secondes) — **Limite** pour la convention exacte, mais cohérent avec les durées.

`LoopDelay` n'a d'effet que s'il reste au moins un cycle après.

### 5.4 Temps réel, pas temps de jeu

`RuntimeHeartbeat.get_timeSinceStartup` appelle `UnityEngine.Time.realtimeSinceStartup`, et `RuntimeTicker.Update` s'en sert pour `Tick()`. Les animations Doozy sont donc **non scalées** : elles continuent quand `Time.timeScale = 0`.

Conséquence pour un menu de pause : si le jeu met `timeScale` à 0, les transitions UI continuent de jouer. Pour les figer aussi, il faut les arrêter explicitement ou utiliser un composant maison piloté par `Time.deltaTime`.

### 5.5 Ordre d'application

Les quatre canaux sont indépendants et démarrent ensemble au même `OnEnable`, chacun avec son `StartDelay`. Il n'y a **aucune** séquence implicite entre `Move`, `Scale` et `Fade` : si un élément doit grossir puis apparaître, l'auteur règle des délais différents.

Les délais sont la seule mécanique de cascade. Sur `MainMenu`, les boutons ont des délais de 0,95 à 1,25 s, les grilles 0,8/0,9 s, la vignette et le glow 1 s.

---

## 6. Statistiques du retail

### 6.1 Volumétrie

| Mesure | Valeur |
|---|---:|
| Prefabs UI | 131 |
| Prefabs avec `UIAnimator` | 95 |
| Prefabs sans `UIAnimator` | 36 |
| `UIAnimator` | 3 043 |
| Canaux actifs | 3 383 |
| `Move` | 141 |
| `Rotate` | 17 |
| `Scale` | 618 |
| `Fade` | 2 607 |
| `CanvasGroup` | 4 994 |
| `Animator` | 370 (1 avec contrôleur) |
| `Animation` (classe 111) | 0 |
| `PlayableDirector` | 1 |

### 6.2 Déclencheurs

| `OnStartBehaviour` | `OnEnableBehaviour` | Composants |
|---:|---:|---:|
| 1 `PlayForward` | 1 `PlayForward` | 2 662 |
| 0 `Disabled` | 1 `PlayForward` | 364 |
| 0 `Disabled` | 0 `Disabled` | 17 |
| 1 `PlayForward` | 0 `Disabled` | 0 |

Il n'y a **aucun** `PlayReverse` ni `SetFromValue`/`SetToValue` sérialisé : le retail ne joue jamais une transition à l'envers via `OnEnable`.

### 6.3 Eases réellement utilisés

| # | Nom | Canaux |
|---:|---|---:|
| 0 | `Linear` | 182 |
| 1 | `Easy` | 1 484 |
| 2 | `InEasy` | 144 |
| 3 | `OutEasy` | 25 |
| 4 | `InOutEasy` | 16 |
| 6 | `OutSine` | 4 |
| 9 | `OutQuad` | 8 |
| 10 | `InOutQuad` | 9 |
| 11 | `InCubic` | 19 |
| 12 | `OutCubic` | 7 |
| 14 | `InQuart` | 1 |
| 15 | `OutQuart` | 1 161 |
| 17 | `InQuint` | 2 |
| 18 | `OutQuint` | 120 |
| 19 | `InOutQuint` | 1 |
| 20 | `InExpo` | 20 |
| 21 | `OutExpo` | 63 |
| 22 | `InOutExpo` | 2 |
| 23 | `InCirc` | 4 |
| 24 | `OutCirc` | 23 |
| 25 | `InOutCirc` | 7 |
| 31 | `InOutElastic` | 5 |
| 34 | `InOutBounce` | 70 |
| 35 | `Spring` | 6 |

23 valeurs sur 36 sont utilisées. `Easy` + `OutQuart` couvrent **78 %** des canaux.

### 6.4 Durées, délais, boucles

| Canal | Durées dominantes | Délais dominants | Boucles |
|---|---|---|---|
| `Move` | 1,0 s (89), 10 s (18), 0,25 s (15) | 0 s (88), 0,5 s (21), 1,0 s (12) | 0 (115), -1 (18) |
| `Rotate` | 3 s (10), 45 s (3), 35 s (3) | 0 s | -1 (17) |
| `Scale` | 0,45 s (74), 1,5 s (65), 2 s (65), 1 s (64), 0,5 s (64) | 0 s (402), 1,05 s (29), 0,35 s (25) | 0 (358), -1 (256) |
| `Fade` | 0,3 s (1 171), 1 s (421), 2 s (211), 0,45 s (146) | 0 s (1 715), 0,35 s (195), 1 s (119) | 0 (2 131), -1 (466) |

### 6.5 PlayModes

| Canal | `Normal` | `PingPong` | `Spring` | `Shake` |
|---|---:|---:|---:|---:|
| `Move` | 139 | 2 | 0 | 0 |
| `Rotate` | 17 | 0 | 0 | 0 |
| `Scale` | 321 | 297 | 0 | 0 |
| `Fade` | 2 015 | 479 | 113 | 0 |

Le `PingPong` est massif sur `Scale` (48 %) : c'est le mécanisme des pulsations de fond. `Spring` n'apparaît que sur `Fade`, et 86 fois sur 113 avec `From == To`, donc sans effet.

### 6.6 Canaux sans effet

| Canal | `FromValue == ToValue` | Sur |
|---|---:|---:|
| `Move` | 0 | 141 |
| `Rotate` | 0 | 17 |
| `Scale` | 83 | 618 |
| `Fade` | 511 | 2 607 |

Ces no-op ne sont pas des erreurs à corriger : ils font partie du prefab et produisent le même rendu que l'absence de canal, mais consomment un `UIAnimator` et un `CanvasGroup`.

---

## 7. Le motif visuel global

### 7.1 Apparition de contenu

Le schéma standard d'un écran de menu :

```text
CanvasGroup.alpha : 0 → 1     en 0,3 s   OutQuart
RectTransform      : décalage de 20–50 px vers l'extérieur, 1 s  Easy
```

Sur les gros écrans, tous les éléments d'une liste partagent le même `0,3 s OutQuart` avec des délais échelonnés (0, 0,1, 0,2, …). L'œil perçoit une vague, pas une animation par élément.

### 7.2 Fond de menu

Le fond de `MainMenu` combine quatre couches :

1. **Vignette** : fondu 2 s, délai 1 s.
2. **Grille** : `Scale` PingPong 1 → 1,3 en 0,85 s (OutExpo, délai 0,8/0,9) + fondu 2 s.
3. **Glow** : fondu 2 s, délai 1 s.
4. **Watermarks** : translation linéaire 10 s de `x = 250` à `x = -250`, boucle infinie, plus un fondu ressort 1 → 0,75 sur 5 s.

Les `FlairAnims` ajoutent des scintillements : `Boxes` (1 s, pause 5 s), `BoxesTop` (1,5 s, pause 5 s), `Circles` (2 s, pause 6 s), et huit `colorbar_right` qui pulsent en échelle entre 1,02 et 1,1.

### 7.3 Rotation

Les rotations sont rares et toujours décoratives :

- 10 canaux : 0 → -360° en 3 s, boucle infinie, `Linear` ;
- 3 canaux : 0 → 360° en 45 s ;
- 3 canaux : 0 → -360° en 35 s ;
- 1 canal : 360° → 0 en 2,5 s.

Elles servent aux cercles, aux starbursts et aux icônes de league.

### 7.4 Délais en cascade

Les délais sont très présents : 1 s (119 fades), 1,5 s (62), 2 s (37), 1,25 s (24), 0,35 s (195). Un même écran peut avoir une cascade de plus de 2 s avant que le dernier bouton apparaisse.

Pour une reproduction fidèle, il faut conserver ces délais, même s'ils paraissent longs : ils donnent le rythme « console » des menus.

---

## 8. `MainMenu`

`MainMenu` = 101 `UIAnimator`, 120 canaux : 91 `Fade`, 21 `Scale`, 8 `Move`. Aucun `Rotate`.

### 8.1 Fond

| Objet | Canal | Durée | Ease | Mode | Boucles | Délai | De → À |
|---|---|---:|---|---|---:|---:|---|
| `Vignette` | Fade | 2 | Easy | Normal | 0 | 1 | 0 → 1 |
| `Grid` | Scale | 0,85 | OutExpo | PingPong | 0 | 0,8 | 1 → 1,3 |
| `Grid` | Fade | 2 | Easy | Normal | 0 | 0,8 | 0 → 1 |
| `Grid_Crosses` | Scale | 0,85 | OutExpo | PingPong | 0 | 0,9 | 1 → 1,3 |
| `Grid_Crosses` | Fade | 2 | Easy | Normal | 0 | 0,9 | 0 → 1 |
| `Glow` | Fade | 2 | Easy | Normal | 0 | 1 | 0 → 1 |
| `BottomFlair` | Move | 1 | Linear | Normal | 0 | 0 | (0, 39) → (0, 59) |
| `BottomFlair` | Fade | 1 | Easy | Normal | 0 | 0 | 1 → 1 |
| `Watermarks/id1` | Move | 10 | Linear | Normal | -1 | 0 | (250, 0) → (-250, 0) |
| `Watermarks/id5` | Fade | 5 | Easy | Spring | -1 | 0 | 1 → 0,75 |
| `Watermarks` | Fade | 1,5 | Easy | Normal | 0 | 1 | 1 → 1 |
| `Boxes/*/Bright` | Fade | 1 | Easy | PingPong | -1 | 5 | 1 → 0 |
| `BoxesTop/*/Bright` | Fade | 1,5 | Easy | PingPong | -1 | 5 | 1 → 0 |
| `Circles/*/Bright` | Fade | 2 | Easy | PingPong | -1 | 6 | 1 → 0 |
| `colorbar_right/0` | Scale | 1,5 | Easy | PingPong | -1 | 2 | 3 → 1,1 |
| `colorbar_right/1` | Scale | 2 | Easy | PingPong | -1 | 1 | 2 → 1,02 |
| `colorbar_right/2` | Scale | 1,25 | Easy | PingPong | -1 | 1,2 | 2 → 1,03 |
| `colorbar_right/3` | Scale | 1,5 | Easy | PingPong | -1 | 2 | 3 → 1,1 |
| `colorbar_right/4` | Scale | 1,65 | Easy | PingPong | -1 | 2 | 3 → 1,1 |
| `colorbar_right/5` | Scale | 1,75 | Easy | PingPong | -1 | 1,75 | 3 → 1,1 |
| `colorbar_right/6` | Scale | 2 | Easy | PingPong | -1 | 1 | 3 → 1,1 |
| `colorbar_right/7` | Scale | 1,8 | Easy | PingPong | -1 | 2,1 | 3 → 1,1 |

Les `colorbar` partent de `x = 3` (échelle d'auteur 2 + offset 1). Le `Bright` des `Circles` part de 0,25, pas de 1.

### 8.2 Menus latéraux

| Objet | Canal | Durée | Ease | Mode | Délai | De → À |
|---|---|---:|---|---|---:|---|
| `LeftMenus` | Move | 1 | Linear | Normal | 0 | (0, -100) → (52, -100) |
| `LeftMenus` | Fade | 1 | Easy | Spring | 0 | 1 → 1 |
| `RightMenus` | Move | 1 | Linear | Normal | 0 | (0, -100) → (-50, -100) |
| `RightMenus` | Fade | 1 | Easy | Spring | 0 | 1 → 1 |
| `RightMenus/RightBorder` | Scale | 1 | Easy | Normal | 1 | (1, 0) → (1, 1) |
| `RightMenus/RightBorder` | Fade | 1 | Easy | Normal | 1 | 0 → 1 |
| `ProfileButton` | Scale | 0,75 | OutExpo | Normal | 1 | 1 → 1,2 |
| `ProfileButton` | Fade | 1 | Easy | Normal | 1 | 0 → 1 |
| `PlayerInfo` | Scale | 0,75 | OutExpo | Normal | 1,1 | 1 → 1,2 |
| `PlayerInfo` | Fade | 1 | Easy | Normal | 1,1 | 0 → 1 |
| `FTUEButtonContainer` | Scale | 0,75 | OutExpo | Normal | 1,15 | 0,85 → 1 |
| `FTUEButtonContainer` | Fade | 1 | Easy | Normal | 1,15 | 0 → 1 |
| `LoadoutButtonContainer` | Scale | 0,75 | OutExpo | Normal | 1,2 | 0,85 → 1 |
| `LoadoutButtonContainer` | Fade | 1 | Easy | Normal | 1,2 | 0 → 1 |
| `LoadoutButton/NewItems` | Fade | 2 | Easy | PingPong | 0 | 0,5 → 1 |
| `FriendsListButtonContainer` | Scale | 0,75 | OutExpo | Normal | 1,25 | 1 → 1,2 |
| `FriendsListButtonContainer` | Fade | 1 | Easy | Normal | 1,25 | 0 → 1 |
| `Acenet` | Scale | 0,75 | OutExpo | Normal | 1 | 0,85 → 1 |
| `Acenet` | Fade | 1 | Easy | Normal | 1 | 0 → 1 |
| `CustomGameButtonContainer` | Scale | 0,75 | OutExpo | Normal | 1,1 | 0,85 → 1 |
| `CustomGameButtonContainer` | Fade | 1 | Easy | Normal | 1,1 | 0 → 1 |
| `GameCurrencyContainer` | Move | 0,85 | Linear | Normal | 0 | (-30, -50) → (-50, -50) |
| `GameCurrencyContainer` | Fade | 1 | Easy | Normal | 0 | 0 → 1 |

`RightBorder` n'anime que l'axe X : l'échelle passe de `(1, 0, 1)` à `(1, 1, 1)`, la bordure se déploie verticalement.

### 8.3 Bouton Play

| Objet | Canal | Durée | Ease | Mode | Boucles | Délai | De → À |
|---|---|---:|---|---|---:|---:|---|
| `PlayButtonContainer` | Scale | 0,65 | OutCirc | PingPong | 0 | 1,1 | 1 → 1,2 |
| `PlayButtonContainer` | Fade | 1 | Easy | Normal | 0 | 0,95 | 0 → 1 |
| `PlayButton/PulseAnim` | Fade | 2 | Easy | PingPong | -1 | 0 | 0,25 → 1 |
| `PlayButton/Flair` | Fade | 5 | Easy | Spring | -1 | 0 | 1 → 1 |
| `MapBlurred_Glitch1 (1)` | Fade | 0,2 | InCubic | PingPong | -1 | 0 | 0 → 1 |
| `MapBlurred_Glitch1 (2)` | Fade | 0,15 | Linear | PingPong | -1 | 0,65 | 0 → 1 |
| `MapBlurred_Glitch1 (3)` | Fade | 0,236 | OutQuint | PingPong | -1 | 1,95 | 0 → 1 |
| `MapBlurred_Glitch1 (4)` | Fade | 0,175 | OutCirc | PingPong | -1 | 2,15 | 0 → 1 |

Les quatre `Map_Glitch` (non floutés) ont exactement les mêmes réglages que les `MapBlurred_Glitches` : deux jeux superposés, l'un flouté, l'autre net.

Les `loopDelay` valent 4 / 4,35 / 4,45 / 4,72 s : le cycle complet de glitch dure environ 5 s, avec des décalages internes.

### 8.4 Chronologie perçue

| Temps | Événement |
|---:|---|
| 0 | `BottomFlair` remonte et `GameCurrencyContainer` glisse ; `LeftMenus`/`RightMenus` entrent |
| 0,8–0,9 | la grille et les croix apparaissent et font un aller-retour d'échelle |
| 0,95–1,25 | les boutons et les panneaux apparaissent en cascade |
| 1,0 | vignette, glow et bordures |
| 1,1 | le bouton Play apparaît ; il pulse ensuite |
| 2,15 | dernier glitch de carte |
| 5 s | les watermarks continuent, les scintillements bouclent |

---

## 9. `LoadingScreen`

7 `UIAnimator`, 8 canaux (le conteneur `WaitingForPlayersContainer` porte un `Scale` et un `Fade`).

| Objet | Canal | Durée | Ease | Mode | Boucles | Délai | De → À |
|---|---|---:|---|---|---:|---:|---|
| `LoadingTextShadow/LoadingTextAnim` | Fade | 0,75 | Easy | PingPong | -1 | 0 | 0 → 1 |
| `LoadingTextText/LoadingTextAnim` | Fade | 0,75 | Easy | PingPong | -1 | 0 | 0 → 1 |
| `WaitingForPlayersContainer/GameObject` | Scale | 2 | Easy | Normal | 0 | 0 | (0, 1, 1) → (1, 1, 1) |
| `WaitingForPlayersContainer/GameObject` | Fade | 1 | Easy | Normal | 0 | 0,15 | 0 → 1 |
| `WaitingForPlayersContainer/TextShadow` | Fade | 1 | Easy | Normal | 0 | 0,5 | 0 → 1 |
| `WaitingForPlayersContainer/TextShadow/LoadingTextAnim` | Fade | 0,75 | Easy | PingPong | -1 | 0 | 0 → 1 |
| `WaitingForPlayersContainer/Text` | Fade | 1 | Easy | Normal | 0 | 0,5 | 0 → 1 |
| `WaitingForPlayersContainer/Text/LoadingTextAnim` | Fade | 0,75 | Easy | PingPong | -1 | 0 | 0 → 1 |

Le `Scale` du conteneur n'anime que l'axe X : `0 → 1` en 2 s, ce qui déploie la barre horizontalement.

Les quatre textes « Loading » clignotent en `PingPong` infini : chaque cycle dure 0,75 s, donc un aller-retour de 1,5 s. Les deux textes du conteneur « waiting for players » ont un simple fondu d'entrée.

Les textes glow (`GameModeText`, `FlairPlanetText`, `LoadingTipText`, `LoadingText`, `WaitingForPlayersText`) ne sont **pas** animés par des `UIAnimator` de matériau : leur halo est porté par les matériaux `Bold Glow`, `Bold Glow Dark`, `Medium Glow`, `Medium Glow Dark` (voir [08](08_tmp_sdf.md)). Les copies shadow utilisent `Bold_0`/`Medium_0` et un `CanvasGroup` à 0,025.

---

## 10. Écrans, popups et dialogues

### 10.1 Motif commun des grands écrans

| Écran | Canaux | Motif |
|---|---:|---|
| `PlayerProfileScreen` | 336 | 336 × `Fade 0,3 OutQuart 0→1`, aucun délai |
| `UncappedTVMainScreen` | 321 | 320 × `Fade 0,3 OutQuart 0→1` + 1 × `Fade 1 s` |
| `PlayerAnchoredIntelligenceBar` | 192 | 128 × `0,3 OutQuart`, 32 × `0,25 Easy`, 32 × `0,6 Easy 1→1` |
| `WatcherIntelligenceBar` | 192 | identique |
| `PostGame_MatchResultScreen` | 135 | 64 × `0,3 OutQuart 0→1`, 10 × `1 s`, 9 × `1 s PingPong -1 loopDelay 5 1→0`, 5 × `2 s PingPong -1 loopDelay 6`, 18 `Scale`, 14 `Move` |
| `PostGame_BattlepassRewardsScreen` | 155 | 91 `Fade`, 52 `Scale`, 8 `Move`, 4 `Rotate` |
| `CollectionScreen` | 49 | fond commun + 9 fades `1 s PingPong -1 loopDelay 5` |
| `EditDeckScreen` | 52 | fond commun + 19 `Scale` |
| `SelectCosmeticScreen` | 65 | fond commun + 24 `Scale` + 1 `Rotate` |
| `FTUERewardsScreen` | 90 | 50 `Fade`, 32 `Scale`, 7 `Move`, 1 `Rotate` |
| `BattlepassMainScreen` | 85 | 47 `Fade`, 31 `Scale`, 6 `Move`, 1 `Rotate` |

Les écrans de collection et de deck partagent le même fond animé que `MainMenu` : grille, vignette, watermarks, colorbars, scintillements. Ce sont les mêmes prefabs de fond réutilisés, pas des animations différentes.

### 10.2 Popups à liste

`LoadSaveDeckPopup` est le contre-exemple aux dialogues instantanés : 55 `UIAnimator`, 57 canaux.

| Canal | Réglage | Nombre |
|---|---|---:|
| Fade | 0,3 s OutQuart 0 → 1 | 48 |
| Fade | 0,45 s InEasy 1 → 1 | 4 |
| Fade | 0,5 s InOutBounce 1 → 1 | 2 |
| Fade | 1 s Easy 1 → 1 | 1 |
| Scale | 0,45 s OutQuint 1 → 1 | 2 |

Les 48 fades réels sont les lignes de sauvegarde : chaque ligne apparaît en fondu, avec des délais de 0, 0,3 et 0,35 s. Les autres canaux sont des no-op.

### 10.3 Dialogues

Les petits dialogues (`Common_SimpleDialog`, `Shop_PurchaseItemDialog`, `Common_RejoinGameDialog`, `Menu_TwitchRewardDialog`, `OptionsMenu`, …) ont 7 à 42 canaux. Leur schéma est presque toujours :

| Canal | Réglage | Effet |
|---|---|---|
| Fade | 0,45 s InEasy 1 → 1 | aucun |
| Fade | 0,5 s InOutBounce 1 → 1 | aucun |
| Fade | 1 s Easy 1 → 1 | aucun |
| Scale | 0,45 s OutQuint 1 → 1 | aucun |

Conclusion : **un dialogue standard apparaît instantanément**. Il n'a ni fondu, ni zoom, ni glissement. Le `UIContainer.Show()` active le GameObject, les animators jouent des no-op, et l'écran est déjà là.

Les exceptions réelles :

- `LoadSaveDeckPopup` (48 fades de lignes, §10.2) ;
- `Menu_TwitchRewardDialog` (14 fades 1 s 0 → 1, 3 fades 2 s Spring 1 → 1, 3 rotations) ;
- `Common_RejoinGameDialog` (4 fades 0,45 InEasy, 4 fades 1 s, 2 fades 0,5 InOutBounce, 1 fade 5 s Spring 1 → 0,75 infini) ;
- les `PostGame_*` (fades et scales de récompenses).

### 10.4 `PlayMainScreen`

19 canaux, tous `Fade` :

| Réglage | Nombre | Boucles | Délai | LoopDelay |
|---|---:|---:|---:|---:|
| 0,2 s InCubic 0 → 1 | 4 | -1 | 0 | 4 |
| 0,15 s Linear 0 → 1 | 4 | -1 | 0,65 | 4,35 |
| 0,236 s OutQuint 0 → 1 | 4 | -1 | 1,95 | 4,45 |
| 0,175 s OutCirc 0 → 1 | 4 | -1 | 2,15 | 4,72 |
| 5 s Easy 1 → 1 | 2 | -1 | 0 | 0 |
| 0,5 s Linear 0 → 1 | 1 | 0 | 0 | 0 |

Ce sont les mêmes quatre glitchs que `MainMenu`, dupliqués sur un écran différent.

### 10.5 Les 36 prefabs sans animation

Ils n'ont aucune transition propre et apparaissent avec leur parent ou instantanément. La liste complète est en annexe B. Ce sont principalement :

- des **items de liste** : `Collection_UnitItem`, `Progression_TrackItem`, `Shop_RewardItem`, `FriendItem`, `UnitCounterItem`, `UnitAttackModifierItem`, `BadgeSeasonStatsItem` ;
- des **aperçus de récompense** : `BundleRewardPreview`, `CosmeticItemRewardPreview*`, `CurrencyRewardPreview*`, `LootboxRewardPreview`, `UnitRewardPreview*` ;
- des **previews de drag** : `AbilityDeckSlotDragPreview`, `CustomGameLobbyMember_DragPreview` ;
- des **écrans techniques** : `ReplayUI`, `UIDebugContent`, `SelectDeckUnitSlotGrid`.

Ne pas leur ajouter d'animation pour « faire comme le retail » : le retail ne les anime pas. Ils sont souvent animés par le parent (une liste qui apparaît en fondu) ou par un `UIAnimator` placé sur le conteneur.

---

## 11. HUD : `UIInGameContent`

`UIInGameContent` est le prefab le plus animé : 293 `UIAnimator`, 342 canaux (263 `Fade`, 47 `Scale`, 32 `Move`). Il contient aussi l'unique `PlayableDirector` et l'unique `Animator` avec contrôleur.

### 11.1 `IntroDirector`

`UIInGameContent._introPlayableDirector` référence `IntroDirector` (`PlayableDirector`, fileID `320107872784586850`), qui joue `IntroDirectorAnimDefault.playable` :

| Propriété | Valeur |
|---|---|
| Durée | 2,033 s |
| `m_WrapMode` | 2 (`None`) |
| `m_DirectorUpdateMode` | 3 (`UnscaledGameTime`) |
| `m_InitialState` | 0 |

Le timeline ne contient **aucune piste d'animation** : uniquement des pistes d'activation (`ActivationTrack`). Il active cinq GameObjects du HUD dans cet ordre :

| Piste | GameObject | Fenêtre |
|---|---|---|
| 1 | `BalanceOfPower` | 0 → 2,033 |
| 2 | `BottomFlair_Left` | 0,308 → 2,008 |
| 3 | `TimelineControlledCommandPanel` | 0,4 → 2,033 |
| 4 | `Minimap` | 0,6 → 2,033 |
| 5 | `RightExpandableMenus` (piste `OptionsConcedeFlow`) | 0,6 → 2,033 |

Chaque activation déclenche les `UIAnimator` du GameObject correspondant. Le timeline ne fait donc pas l'animation : il ne fait qu'activer les objets au bon moment.

### 11.2 Les 5 `_outroUIAnimators`

`UIInGameContent._outroUIAnimators` contient exactement 5 références, sur les **mêmes 5 GameObjects** que les pistes du timeline :

| GameObject | Canal | Durée | Ease | De → À |
|---|---|---:|---|---|
| `BottomFlair_Left` | Move | 1 | InOutQuad | (0, 13,19995) → (-75, 13,19995) |
| `BottomFlair_Left` | Fade | 1 | Easy | 1 → 0 |
| `TimelineControlledCommandPanel` | Move | 1 | InOutQuad | (0, 13,19995) → (-75, 13,19995) |
| `TimelineControlledCommandPanel` | Fade | 1 | Easy | 1 → 0 |
| `BalanceOfPower` | Move | 1 | InOutQuad | (0, 0) → (0, 110) |
| `BalanceOfPower` | Fade | 0,75 | Easy | 1 → 0 |
| `Minimap` | Move | 1 | InOutQuad | (0, 0) → (75, 0) |
| `Minimap` | Fade | 1 | Easy | 1 → 0 |
| `RightExpandableMenus` | Move | 1 | Easy | (0, 312) → (75, 312) |
| `RightExpandableMenus` | Fade | 1 | Easy | 1 → 0 |

Ce sont des transitions de **sortie** : elles glissent vers l'extérieur et disparaissent. Elles sont portées par des `UIAnimator` distincts, pas par le timeline.

### 11.3 `WarningIcon`

L'unique `Animator` avec contrôleur du retail :

| Élément | Valeur |
|---|---|
| GameObject | `WarningIcon` |
| Contrôleur | `Icon.controller` |
| État | `WarningAnim` |
| Clip | `WarningAnim.anim` (GUID `089ae5033bf63ad49925ca8cc41098c9`) |
| Durée | 1,2 s |
| `m_LoopTime` | 0 |
| Transitions | aucune |

Courbes :

| Propriété | Temps → valeur |
|---|---|
| `localScale` | 0 → 3,5 ; 0,233 s → 1 |
| `m_Color.a` | 0 → 0 ; 0,233 s → 0,87058824 ; 0,3 s → 0,2 ; 0,383 s → 0,87 ; puis alternance 0,2 / 0,8 toutes les ~0,083 s jusqu'à 1,2 s |
| `m_Color.r/g/b` | 1 → 1 |

L'icône apparaît donc en gros puis rétrécit, avec un clignotement irrégulier qui s'accélère. Elle ne boucle pas : `m_LoopTime: 0`.

### 11.4 `TimelineControlledCommandPanel`

Deux `UIAnimator` nommés sur le même GameObject :

| Animator | Canal | Durée | Ease | Mode | De → À |
|---|---|---|---:|---|---|
| `TransitionIn` | Move | 1 | InOutQuad | Normal | -75 → 0 (x), y 13,19995 |
| `TransitionIn` | Fade | 1,5 | Spring | Spring | 1 → 1 |
| `TransitionOut` | Move | 1 | InOutQuad | Normal | 0 → -75 |
| `TransitionOut` | Fade | 1 | Easy | Normal | 1 → 0 |

`TransitionIn` glisse le panneau depuis la gauche. Son `Fade` est un no-op (`1 → 1`) en mode Spring : il ne produit aucun effet visible. `TransitionOut` glisse vers la gauche et disparaît.

### 11.5 `ResearchAnims`

Deux `UIAnimator` sur le GameObject `ResearchAnims`, tous deux avec `OnStartBehaviour: 0` et `OnEnableBehaviour: 0` : ils ne se déclenchent **jamais** tout seuls.

| Animator | `AnimationType` | Move | Fade |
|---|---|---:|---|
| `FadeIn` | 0 `Show` | 1 s Easy -345 → 0 | 0,2 s Easy 1 → 1 |
| `FadeOut` | 1 `Hide` | 1 s Easy -345 → 0 | 0,2 s Easy 1 → 1 |

`CommandPanel` les référence :

```csharp
[SerializeField] private UIAnimator _fadeInTechAnimations;   // → ResearchAnims/FadeIn
[SerializeField] private UIAnimator _fadeOutTechAnimations;  // → ResearchAnims/FadeOut
```

Le câblage est prouvé dans `UIInGameContent.prefab`. Le corps IL exact qui les joue n'a pas été récupéré (`Invalid instruction` sur `CommandPanel`), mais `PlayTechResearchChangedAnim` est appelé par `TechSystem_ResearchCompleted` et `TechSystem_ResearchStarted`. La lecture de `FadeOut` en reverse est **limite** : son `Move` va de -345 vers 0, donc le jouer en avant ferait entrer le panneau, pas sortir. Pour produire l'effet sortant, il faut `PlayReverse()`.

### 11.6 Autres animations du HUD

- `BalanceOfPower` : `FinalSeconds` fades 0 → 1 sur 1 s, **10 boucles** ; `SuddenDeathContainer/Arrow` Move 350 → 326,7 sur 1 s, **3 boucles**, délai 0,25.
- `CountdownTimer` : `BracketLeft`/`BracketRight` Move ±50 → 0 sur 1 s, **5 boucles**, Fade 0 → 1 ; `RightLine`/`LeftLine` Move 187 → 347, Scale 1 → 0,25, Fade 1 → 0, **5 boucles**.
- Les textes et barres de HUD utilisent massivement `Fade 0,3 OutQuart 0 → 1` (136 canaux) et `Scale` courts (0,25 à 1 s).

### 11.7 `UIAnimatorAudioComponent`

Le type existe (`RequireComponent(typeof(UIAnimator))`, champs `_type`, `_channel`, `_event`), mais **aucun prefab ne sérialise `_channel`** (0 occurrence) et aucun `UIAnimatorAudioTable` n'est référencé. Les animations ne jouent donc aucun son via ce composant. Ne pas le documenter comme actif.

---

## 12. Autres mécanismes d'animation

### 12.1 `Animator`

370 `Animator` dans les 131 prefabs, mais **369 n'ont pas de contrôleur**. Ils sont des restes ou des emplacements vides. Seul `WarningIcon` en a un (§11.3).

### 12.2 `PlayableDirector`

Un seul : `IntroDirector` (§11.1). Aucun autre timeline, aucun `SignalReceiver`, aucun `PlayableAsset` d'UI.

### 12.3 `UIFadeEffect`

`Uncapped.UI.UIFadeEffect` est un `MonoBehaviour` RGame avec :

```csharp
[SerializeField] private float _uiFadeSpeed;
private CanvasGroup _canvasGroup;
private bool _uiVisibility;
public bool UIVisibility { get; set; }
protected void Update() { UpdateUIVisibility(); }
```

Une seule occurrence dans les prefabs : `OptionsMenu/BindConfirmationTag`, `_uiFadeSpeed: 0.1`. **Comportement prouvé** (`UpdateUIVisibility`, RVA `0x3D4EE50`) : pas de `Lerp`/`MoveTowards`, mais un **pas linéaire par frame** :

```csharp
void UpdateUIVisibility() {
    var cg = _canvasGroup ?? GetComponent<CanvasGroup>();
    float target = _uiVisibility ? 1f : 0f;
    if (cg.alpha == target) return;
    float step = _uiVisibility ? _uiFadeSpeed : -_uiFadeSpeed;
    cg.alpha = cg.alpha + step;   // CanvasGroup clampe à [0,1]
}
```

Ce n'est pas le mécanisme principal : ne pas le généraliser.

### 12.4 Ce qui n'existe pas

- Aucun `DOTweenAnimation`, `DOTweenPath` ou `DOTweenTimeline` sérialisé dans les prefabs.
- Aucune `Animation` (classe 111) en dehors de `WarningAnim.anim` référencée par `Icon.controller`.
- Aucune animation de `Material`/`Shader`/`_MainTex_ST` par `AnimationClip`.
- Aucun `Animator` avec `RuntimeAnimatorController` autre que `Icon.controller`.
- Aucun `PlayableDirector` autre que `IntroDirector`.
- Aucun `CanvasGroup.interactable` ou `blocksRaycasts` animé : ces champs sont pilotés par les ViewModels et `UIContainer`.

---

## 13. Recette de réimplémentation

### 13.1 Option A — garder Doozy

Si le projet Unity 6 contient `DoozyRuntime.dll` et les mêmes prefabs, **ne réécrivez rien** : les `UIAnimator` fonctionnent tels quels. Vérifiez seulement :

1. que `DoozyRuntime.dll` est chargé ;
2. que les prefabs ne sont pas réimportés en perdant les `MonoBehaviour` (script GUID `4e759da709754c0311d5c0d3717a2ea4`) ;
3. que `Application.isPlaying` est vrai (les animations ne jouent pas en mode éditeur) ;
4. que les GameObjects sont activés après instanciation.

### 13.2 Option B — composant maison sans dépendance

Le composant ci-dessous reproduit les champs utiles et le comportement observé. Il utilise `Time.unscaledDeltaTime` pour respecter le temps réel de Doozy.

```csharp
using System;
using System.Collections;
using UnityEngine;

public enum RetailPlayMode { Normal = 0, PingPong = 1, Spring = 2, Shake = 3 }

public enum RetailEase
{
    Linear = 0, Easy = 1, InEasy = 2, OutEasy = 3, InOutEasy = 4,
    InSine = 5, OutSine = 6, InOutSine = 7,
    InQuad = 8, OutQuad = 9, InOutQuad = 10,
    InCubic = 11, OutCubic = 12, InOutCubic = 13,
    InQuart = 14, OutQuart = 15, InOutQuart = 16,
    InQuint = 17, OutQuint = 18, InOutQuint = 19,
    InExpo = 20, OutExpo = 21, InOutExpo = 22,
    InCirc = 23, OutCirc = 24, InOutCirc = 25,
    InBack = 26, OutBack = 27, InOutBack = 28,
    InElastic = 29, OutElastic = 30, InOutElastic = 31,
    InBounce = 32, OutBounce = 33, InOutBounce = 34, Spring = 35
}

[Serializable]
public class Vector3Channel
{
    public bool enabled;
    public float duration = 1f;
    public float startDelay;
    public int loops;                 // 0/1 = une passe, -1 = infini
    public float loopDelay;
    public RetailPlayMode playMode;
    public RetailEase ease = RetailEase.Easy;
    public Vector3 from;
    public Vector3 to;

    public IEnumerator Run(Transform target, Vector3ChannelKind kind, bool reverse)
    {
        if (!enabled) yield break;
        if (startDelay > 0f) yield return WaitUnscaled(startDelay);

        Vector3 a = reverse ? to : from;
        Vector3 b = reverse ? from : to;
        int cycles = loops < 0 ? int.MaxValue : Mathf.Max(1, loops);

        for (int c = 0; c < cycles; c++)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float e = RetailEaseUtil.Evaluate(ease, p);
                if (playMode == RetailPlayMode.PingPong)
                    e = 1f - Mathf.Abs(2f * e - 1f);   // aller-retour
                Apply(target, kind, Vector3.LerpUnclamped(a, b, e));
                yield return null;
            }
            Apply(target, kind, b);
            if (c + 1 < cycles && loopDelay > 0f)
                yield return WaitUnscaled(loopDelay);
        }
    }

    static void Apply(Transform t, Vector3ChannelKind kind, Vector3 v)
    {
        switch (kind)
        {
            case Vector3ChannelKind.Move:   ((RectTransform)t).anchoredPosition3D = v; break;
            case Vector3ChannelKind.Rotate: t.localEulerAngles = v; break;
            case Vector3ChannelKind.Scale:  t.localScale = v; break;
        }
    }

    static IEnumerator WaitUnscaled(float seconds)
    {
        float end = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < end) yield return null;
    }
}

[Serializable]
public class FloatChannel
{
    public bool enabled;
    public float duration = 1f;
    public float startDelay;
    public int loops;
    public float loopDelay;
    public RetailPlayMode playMode;
    public RetailEase ease = RetailEase.Easy;
    public float from;
    public float to;

    public IEnumerator Run(CanvasGroup group, bool reverse)
    {
        if (!enabled) yield break;
        if (startDelay > 0f) yield return WaitUnscaled(startDelay);

        float a = reverse ? to : from;
        float b = reverse ? from : to;
        int cycles = loops < 0 ? int.MaxValue : Mathf.Max(1, loops);

        for (int c = 0; c < cycles; c++)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float e = RetailEaseUtil.Evaluate(ease, p);
                if (playMode == RetailPlayMode.PingPong)
                    e = 1f - Mathf.Abs(2f * e - 1f);
                group.alpha = Mathf.Clamp01(Mathf.LerpUnclamped(a, b, e));
                yield return null;
            }
            group.alpha = Mathf.Clamp01(b);
            if (c + 1 < cycles && loopDelay > 0f)
                yield return WaitUnscaled(loopDelay);
        }
    }

    static IEnumerator WaitUnscaled(float seconds)
    {
        float end = Time.realtimeSinceStartup + seconds;
        while (Time.realtimeSinceStartup < end) yield return null;
    }
}
```

`Vector3ChannelKind` est un simple enum `Move`, `Rotate`, `Scale`.

Le composant hôte :

```csharp
[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class RetailUIAnimator : MonoBehaviour
{
    public Vector3Channel move, rotate, scale;
    public FloatChannel fade;

    CanvasGroup _group;

    void Awake() => _group = GetComponent<CanvasGroup>();

    void OnEnable()
    {
        if (Application.isPlaying) PlayForward();
    }

    void OnDisable() => StopAllCoroutines();

    public void PlayForward() => Play(false);
    public void PlayReverse() => Play(true);

    public void Play(bool reverse)
    {
        StopAllCoroutines();
        StartCoroutine(move.Run(transform, Vector3ChannelKind.Move, reverse));
        StartCoroutine(rotate.Run(transform, Vector3ChannelKind.Rotate, reverse));
        StartCoroutine(scale.Run(transform, Vector3ChannelKind.Scale, reverse));
        StartCoroutine(fade.Run(_group, reverse));
    }
}
```

Les quatre coroutines démarrent ensemble. Chacune gère son `startDelay` et ses `loops`, ce qui reproduit l'indépendance des canaux.

### 13.3 Évaluation des courbes

```csharp
public static class RetailEaseUtil
{
    public static float Evaluate(RetailEase ease, float t)
    {
        t = Mathf.Clamp01(t);
        switch (ease)
        {
            case RetailEase.Linear:    return t;
            case RetailEase.Easy:      return Bezier(0.25f, 0.10f, 0.25f, 1.00f, t);
            case RetailEase.InEasy:    return Bezier(0.42f, 0.00f, 1.00f, 1.00f, t);
            case RetailEase.OutEasy:   return Bezier(0.00f, 0.00f, 0.58f, 1.00f, t);
            case RetailEase.InOutEasy: return Bezier(0.42f, 0.00f, 0.58f, 1.00f, t);

            case RetailEase.InSine:    return 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
            case RetailEase.OutSine:   return Mathf.Sin(t * Mathf.PI * 0.5f);
            case RetailEase.InOutSine: return -(Mathf.Cos(Mathf.PI * t) - 1f) * 0.5f;

            case RetailEase.InQuad:    return t * t;
            case RetailEase.OutQuad:   return 1f - (1f - t) * (1f - t);
            case RetailEase.InOutQuad: return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;

            case RetailEase.InCubic:   return t * t * t;
            case RetailEase.OutCubic:  return 1f - Mathf.Pow(1f - t, 3f);
            case RetailEase.InOutCubic:return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) * 0.5f;

            case RetailEase.InQuart:   return t * t * t * t;
            case RetailEase.OutQuart:  return 1f - Mathf.Pow(1f - t, 4f);
            case RetailEase.InOutQuart:return t < 0.5f ? 8f * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 4f) * 0.5f;

            case RetailEase.InQuint:   return t * t * t * t * t;
            case RetailEase.OutQuint:  return 1f - Mathf.Pow(1f - t, 5f);
            case RetailEase.InOutQuint:return t < 0.5f ? 16f * t * t * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 5f) * 0.5f;

            case RetailEase.InExpo:    return t <= 0f ? 0f : Mathf.Pow(2f, 10f * t - 10f);
            case RetailEase.OutExpo:   return t >= 1f ? 1f : 1f - Mathf.Pow(2f, -10f * t);
            case RetailEase.InOutExpo:
                if (t <= 0f) return 0f;
                if (t >= 1f) return 1f;
                return t < 0.5f
                    ? Mathf.Pow(2f, 20f * t - 10f) * 0.5f
                    : (2f - Mathf.Pow(2f, -20f * t + 10f)) * 0.5f;

            case RetailEase.InCirc:    return 1f - Mathf.Sqrt(1f - t * t);
            case RetailEase.OutCirc:   return Mathf.Sqrt(1f - Mathf.Pow(t - 1f, 2f));
            case RetailEase.InOutCirc:
                return t < 0.5f
                    ? (1f - Mathf.Sqrt(1f - Mathf.Pow(2f * t, 2f))) * 0.5f
                    : (Mathf.Sqrt(1f - Mathf.Pow(-2f * t + 2f, 2f)) + 1f) * 0.5f;

            case RetailEase.InOutElastic:
                if (t <= 0f) return 0f;
                if (t >= 1f) return 1f;
                return t < 0.5f
                    ? -(Mathf.Pow(2f, 20f * t - 10f) * Mathf.Sin((20f * t - 11.125f) * (2f * Mathf.PI / 4.5f))) * 0.5f
                    :  Mathf.Pow(2f, -20f * t + 10f) * Mathf.Sin((20f * t - 11.125f) * (2f * Mathf.PI / 4.5f)) * 0.5f + 1f;

            case RetailEase.InOutBounce: return InOutBounce(t);

            // Spring : formule exacte, voir §13.5
            case RetailEase.Spring:    return SpringEase(t);

            default: return t; // InBack/OutBack/Elastic/Bounce non utilisés
        }
    }

    static float InOutBounce(float t)
    {
        const float n1 = 7.5625f, d1 = 2.75f;
        if (t < 0.5f) return (1f - OutBounce(1f - 2f * t)) * 0.5f;
        return (1f + OutBounce(2f * t - 1f)) * 0.5f;
    }

    static float OutBounce(float t)
    {
        const float n1 = 7.5625f, d1 = 2.75f;
        if (t < 1f / d1)      return n1 * t * t;
        if (t < 2f / d1)      { t -= 1.5f / d1;   return n1 * t * t + 0.75f; }
        if (t < 2.5f / d1)    { t -= 2.25f / d1;  return n1 * t * t + 0.9375f; }
        t -= 2.625f / d1;     return n1 * t * t + 0.984375f;
    }

    static float Bezier(float x1, float y1, float x2, float y2, float x)
    {
        if (x <= 0f) return 0f;
        if (x >= 1f) return 1f;

        float t = x;
        for (int i = 0; i < 8; i++)
        {
            float xt = BezierX(t, x1, x2) - x;
            float dx = BezierDX(t, x1, x2);
            if (Mathf.Abs(dx) < 1e-6f) break;
            t -= xt / dx;
            t = Mathf.Clamp01(t);
        }
        return BezierY(t, y1, y2);
    }

    static float BezierX(float t, float x1, float x2)
    {
        float u = 1f - t;
        return 3f * u * u * t * x1 + 3f * u * t * t * x2 + t * t * t;
    }

    static float BezierDX(float t, float x1, float x2)
    {
        float u = 1f - t;
        return 3f * u * u * x1 + 6f * u * t * (x2 - x1) + 3f * t * t * (1f - x2);
    }

    static float BezierY(float t, float y1, float y2)
    {
        float u = 1f - t;
        return 3f * u * u * t * y1 + 3f * u * t * t * y2 + t * t * t;
    }
}
```

Les formules Penner ci-dessus sont la reconstruction standard ; seules les quatre `Easy` et `OutQuart` sont directement vérifiées dans le binaire. Pour un rendu identique au retail, préférer DOTween quand l'ease existe (§13.4).

### 13.4 Correspondance Doozy → DOTween

| Doozy | DOTween | Exactitude |
|---|---|---|
| `Linear` | `Ease.Linear` | exact |
| `Easy` | courbe custom `cubic-bezier(0.25, 0.1, 0.25, 1)` | exact si on passe une `AnimationCurve` |
| `InEasy` | `Ease.InQuad` | approximatif |
| `OutEasy` | `Ease.OutQuad` | approximatif |
| `InOutEasy` | `Ease.InOutQuad` | approximatif |
| `OutSine` | `Ease.OutSine` | exact |
| `OutQuad` | `Ease.OutQuad` | exact |
| `InOutQuad` | `Ease.InOutQuad` | exact |
| `InCubic` | `Ease.InCubic` | exact |
| `OutCubic` | `Ease.OutCubic` | exact |
| `InQuart` | `Ease.InQuart` | exact |
| `OutQuart` | `Ease.OutQuart` | exact |
| `InQuint` | `Ease.InQuint` | exact |
| `OutQuint` | `Ease.OutQuint` | exact |
| `InOutQuint` | `Ease.InOutQuint` | exact |
| `InExpo` | `Ease.InExpo` | exact |
| `OutExpo` | `Ease.OutExpo` | exact |
| `InOutExpo` | `Ease.InOutExpo` | exact |
| `InCirc` | `Ease.InCirc` | exact |
| `OutCirc` | `Ease.OutCirc` | exact |
| `InOutCirc` | `Ease.InOutCirc` | exact |
| `InOutElastic` | `Ease.InOutElastic` | exact |
| `InOutBounce` | `Ease.InOutBounce` | exact |
| `Spring` | formule exacte (§13.5) | exact |

> Ne pas convertir l'entier Doozy en cast. Passer par ce tableau ou par les noms.

### 13.5 `Spring`

Le retail n'utilise `Spring` que sur des `Fade` :

- 113 canaux ;
- 86 avec `FromValue == ToValue` (aucun effet) ;
- 27 réels, dont `Watermarks/id5` (1 → 0,75 sur 5 s, infini) et `Flair` de boutons (1 → 1, no-op).

**Formule exacte (prouvée)** : `SpringEasing.Calculate` est à `0x180934510`
(RVA `0x934510`) ; le corps a été désassemblé. Les constantes sont lues dans
`.rdata` (`2.5`, `0.2`, `π`, `2.2`, `1.2`, `1.0`) et les appels sont `powf`
(`0x18068FA30`) et `sinf` (`0x1806A5EB0`).

```csharp
// t = valeur normalisée [0,1] ; from / to = bornes du canal
static float SpringEase(float t)
{
    t = Mathf.Clamp01(t);
    float p = (2.5f * Mathf.Pow(t, 3f) + 0.2f) * (Mathf.PI * t);
    float g = Mathf.Sin(p);                 // sinf
    float r = Mathf.Pow(1f - t, 2.2f);      // powf
    float s = 1.2f * (1f - t) + 1f;
    return (g * r + t) * s;                 // 0 -> 0, 1 -> 1
}

static float Spring(float from, float to, float t)
    => from + (to - from) * SpringEase(t);
```

Vérification aux bornes : `SpringEase(0) = 0`, `SpringEase(1) = 1`. Entre les
deux, le terme `sin` produit le dépassement caractéristique. Cette formule
remplace l'approximation `1 - exp(-6t)·cos(10t)` ; elle est **exacte** et ne
doit plus être marquée « reconstruction ».

### 13.6 Protocole de validation

1. **Valeurs finales** : après la durée, chaque canal doit être exactement à `ToValue`. Vérifier `anchoredPosition3D`, `localEulerAngles`, `localScale`, `CanvasGroup.alpha`.
2. **Valeurs initiales** : avant la première frame, l'état doit être `FromValue` (ou l'état de repos si le canal est désactivé).
3. **Temps** : mesurer à 60 fps et comparer les temps d'arrivée à ±1 frame. Les animations utilisent le temps réel : un `timeScale = 0` ne doit pas les figer.
4. **PingPong** : vérifier le retour à la valeur de départ à la fin d'un cycle. `Grid` doit revenir à `1`, pas rester à `1,3`.
5. **Cascades** : comparer l'ordre d'apparition des boutons de `MainMenu` à 0 / 0,8 / 1 / 1,25 / 2 s.
6. **No-op** : un canal `From == To` ne doit rien changer, mais doit quand même bloquer/occuper son `CanvasGroup`.
7. **Dialogues** : vérifier qu'un `Common_SimpleDialog` apparaît instantanément, sans fondu.

---

## 14. Pièges

1. **`OnStartBehaviour` par défaut = 1, pas 0.** La majorité des composants jouent leur animation au `Start`, puis encore à chaque `OnEnable`. Ne pas supposer qu'un `UIAnimator` est inerte.
2. **`AnimationType` n'est pas le canal.** `AnimationType: 0` (`Show`) ne dit pas que `Move` joue ; seul `Move.Enabled` le dit.
3. **`FromValue`/`ToValue` font foi.** Ne pas recalculer depuis `StartPosition` + `FromCustomValue` + offset + direction.
4. **Les catégories désactivées contiennent des valeurs fausses.** `Vignette.Move.FromValue.x = -3860` est un reste d'éditeur, pas une intention.
5. **`CanvasGroup.m_Alpha` sérialisé n'est pas l'état final.** C'est l'alpha de repos ; les fades le pilotent.
6. **`UIAnimator` exige `CanvasGroup`.** Un Fade sur un GameObject sans `CanvasGroup` ne fait rien.
7. **`OnEnable` est le déclencheur.** Instancier un prefab actif déclenche l'animation immédiatement, avant que le pool ou l'écran ne soit prêt.
8. **`UIContainer.Show()` n'anime pas.** Ne pas chercher un `ShowProgressor` : ils sont tous vides.
9. **Les petits dialogues sont instantanés.** 7 à 9 canaux no-op. Ne pas inventer un fondu.
10. **`From == To` ne signifie pas « canal inutile ».** 511 fades et 83 scales sont dans ce cas ; ils font partie du prefab.
11. **`Spring` sur `Fade` est souvent un no-op.** 86 des 113 canaux ont `1 → 1`. Ne pas les traiter comme des ressorts visibles.
12. **`PingPong` avec `Loops: 0` fait un aller-retour complet.** `Grid` revient à 1, il ne reste pas à 1,3.
13. **`Loops: -1` est infini.** Ne pas le convertir en `0` ou en `1` dans un tween maison.
14. **`LoopDelay` est en secondes réelles.** Ce n'est pas un nombre de frames.
15. **Les animations sont non scalées.** `Time.realtimeSinceStartup` ; un menu de pause avec `timeScale = 0` continue de bouger.
16. **Les délais sont indispensables.** `MainMenu` a des boutons jusqu'à 1,25 s ; les supprimer casse le rythme.
17. **Pas d'animation de matériau.** Les variations de glow/portrait viennent de matériaux distincts, pas de `_GlowColor` animé.
18. **Pas de `DOTweenAnimation` dans les prefabs.** Doozy utilise DOTween en interne, mais aucun composant DOTween n'est sérialisé.
19. **Un seul `Animator` avec contrôleur.** Les 369 autres sont vides ; ne pas les utiliser comme preuve d'animation.
20. **`WarningAnim` ne boucle pas.** `m_LoopTime: 0` ; l'icône clignote 1,2 s puis s'arrête.
21. **`ResearchAnims` ne se déclenche jamais seul.** `OnStart = OnEnable = 0` ; il faut un appel code.
22. **`ResearchAnims/FadeOut` doit être joué en reverse.** Son `Move` va de -345 vers 0 ; en avant, il ferait entrer le panneau.
23. **`TimelineControlledCommandPanel.TransitionIn.Fade` est un no-op.** `1 → 1` en Spring ; seul le `Move` est visible.
24. **`_outroUIAnimators` sont des transitions de sortie.** Ne pas les jouer à l'ouverture.
25. **Le `PlayableDirector` n'anime rien.** Il active cinq GameObjects ; les mouvements sont les `UIAnimator` de ces objets.
26. **Les `UIAnimator` de `WarningIcon` n'existent pas.** C'est un `Animator` classique avec `Icon.controller`.
27. **Ne pas confondre `Doozy.UIManager.UIContainer` et `UIAnimator`.** Le premier gère l'ouverture/fermeture, le second les canaux.
28. **Les `CanvasGroup` ne changent pas l'ordre de rendu.** Un fondu ne résout pas un problème de profondeur ; il faut le `sortingOrder`/la hiérarchie.

---

## 15. Annexes

### Annexe A — les 17 `OnEnableBehaviour: 0`

| Prefab | Objet | Canaux actifs |
|---|---|---|
| `UIInGameContent` | `ResearchAnims/FadeIn` | Move 1 s Easy -345→0 ; Fade 0,2 s 1→1 |
| `UIInGameContent` | `ResearchAnims/FadeOut` | Move 1 s Easy -345→0 ; Fade 0,2 s 1→1 |
| `SelectCosmeticBannerItem` | `Border` | Fade 0,75 s OutExpo 1→0 |
| `SelectCosmeticBannerItem` | `WhiteBg` | Fade 0,25 s OutExpo 0→1 |
| `SelectCosmeticItem` | `Border` | Fade 0,75 s OutExpo 1→0 |
| `SelectCosmeticItem` | `whiteBg` | Fade 0,25 s OutExpo 0→1 |
| `PostGame_BattlepassRewardsScreen` | `Fill` | Scale 1 s Easy 0→1 (X) |
| `PostGame_FTUEUnitRevealScreen` | `Fill` | Scale 1 s Easy 0→1 (X) |
| `SelectCosmeticAvatarItem` | `Border` | Fade 0,75 s OutExpo 1→0 |
| `SelectCosmeticAvatarItem` | `WhiteBg` | Fade 0,3 s OutExpo 0→1 |
| `SelectCosmeticEmoteItem` | `Border` | Fade 0,75 s OutExpo 1→0 |
| `SelectCosmeticEmoteItem` | `whiteBg` | Fade 0,25 s OutExpo 0→1 |
| `Progression_TrackItem_PostGame` | `SelectedBorder_Earned1` | Scale 0,75 s OutExpo 1,5→1 ; Fade 1,5 s 0→1 |
| `Progression_TrackItem_PostGame` | `SelectedBorder_Earned2` | Scale 1 s OutExpo 1,7→1 ; Fade 1,75 s 0→1 |
| `Progression_TrackItem_PostGame` | `SelectedItem_Earned` | Fade 1 s OutExpo 0→1 |
| `SelectCosmeticEmoteItem_DragPreview` | `Border` | Fade 0,75 s OutExpo 1→0 |
| `SelectCosmeticEmoteItem_DragPreview` | `whiteBg` | Fade 0,25 s OutExpo 0→1 |

Ces composants sont des **effets de sélection** joués par le code du ViewModel quand le joueur choisit un item. Ils ne doivent pas partir à l'activation.

### Annexe B — les 36 prefabs sans `UIAnimator`

`AbilityDeckSlotDragPreview`, `BadgeSeasonStatsItem`, `BattlePassPageButton`, `BundleRewardPreview`, `Collection_UnitItem`, `CosmeticItemRewardPreview`, `CosmeticItemRewardPreview_Bundle`, `CosmeticItemRewardPreview_PostGame`, `CurrencyRewardPreview`, `CurrencyRewardPreviewPreview_PostGame`, `CurrencyRewardPreview_Bundle`, `CustomGameLobbyMember_DragPreview`, `CustomGameLobbyMember_Draggable_Player`, `CustomGameLobbyMember_Draggable_Spectator`, `CustomGame_InvitePlayerItem`, `FriendItem`, `LootboxRewardPreview`, `OptionsItem_MusicTrack`, `ProgressionBundleListItem`, `Progression_TrackItem`, `ReplayUI`, `SelectArmyColorPreviewUnitContainer`, `SelectArmyColorPreviewUnitContainer_BP`, `SelectDeckUnitItem`, `SelectDeckUnitSlotGrid`, `Shop_PreviewItem`, `Shop_ProbabilityItem`, `Shop_RewardItem`, `Shop_RewardSummaryItem`, `UIDebugContent`, `UnitAttackModifierItem`, `UnitAttackModifierItem_SubBullet`, `UnitCounterItem`, `UnitRewardPreview`, `UnitRewardPreviewPreview_PostGame`, `UnitRewardPreview_Bundle`.

### Annexe C — les 4 `AnimatorName` du retail

| Prefab | Objet | Nom |
|---|---|---|
| `UIInGameContent` | `TimelineControlledCommandPanel` | `TransitionIn` |
| `UIInGameContent` | `TimelineControlledCommandPanel` | `TransitionOut` |
| `UIInGameContent` | `ResearchAnims` | `FadeIn` |
| `UIInGameContent` | `ResearchAnims` | `FadeOut` |

Tous les autres `AnimatorName` sont vides. Le nom n'a aucun effet runtime : il sert au code qui fait `GetComponent`/référence sérialisée.

### Annexe D — fichiers et outils

| Fichier | Contenu |
|---|---|
| `work/serveur/analysis/_ui_animation_inventory.py` | inventaire des 131 prefabs, 3 043 `UIAnimator`, 3 383 canaux |
| `work/serveur/analysis/_ui_animation_inventory.json` | données complètes par prefab, échantillons, histogrammes |
| `work/serveur/analysis/_tmp_animator_records.json` | 3 383 enregistrements plats (prefab, chemin, canal, réglages) |
| `work/serveur/analysis/_tmp_anim_stats.txt` | histogrammes lisible |
| `work/serveur/analysis/_tmp_screen_presets.txt` | réglages regroupés par écran |
| `work/serveur/analysis/_tmp_special_anim_utf8.txt` | les 4 animators nommés et les 17 `OnEnable = 0` |
| `work/serveur/analysis/asm_tool` | désassemblage IL de `DoozyRuntime.dll` |
| `work/DiffableCs/DoozyRuntime/.../UIAnimator.cs` | champs et API |
| `work/DiffableCs/DoozyRuntime/.../ReactorAnimator.cs` | cycle de vie |
| `work/DiffableCs/DoozyRuntime/.../UIMoveReaction.cs` | propriétés cibles |

Régénération :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _ui_animation_inventory.py
```

---

## Liens

- Pile de rendu et composition : [01_pipeline_et_compositing.md](01_pipeline_et_compositing.md)
- Textes glow de `LoadingScreen` : [08_tmp_sdf.md](08_tmp_sdf.md)
- Valeurs de matériaux : [09_materiaux_et_valeurs.md](09_materiaux_et_valeurs.md)
- Recettes HLSL / Shader Graph : [10_recettes_hlsl_et_shadergraph.md](10_recettes_hlsl_et_shadergraph.md)
- Runtime des écrans et pooling : [`../05_runtime.md`](../05_runtime.md)
