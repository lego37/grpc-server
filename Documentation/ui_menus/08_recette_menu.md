# 08 — Recette pour recréer un menu

Dernière mise à jour : 30/10/2026.

Statut : **complet** comme méthode. Les exemples sont vérifiés sur `MainMenu`
et `OptionsMenu` ; la recette générique s'applique aux autres écrans.

## 1. Choisir le niveau de fidélité

| Niveau | Objectif | Ce qu'il faut reproduire |
|---|---|---|
| Structurel | même organisation, mêmes écrans | hiérarchie, canvas, tailles, textes, navigation |
| Comportemental | mêmes réactions | ViewModels, liaisons, pooling, modales, retours |
| Pixel | même rendu | matériaux, atlas, polices, animations, post-process |

La reconstruction Unity 6 du dépôt est un **banc d'essai**, pas une preuve.
Elle peut servir aux niveaux structurel et comportemental. Le niveau pixel
demande les assets retail (matériaux TMP, atlas, textures) et ne doit pas être
inventé.

## 2. Phase A — Identifier l'écran

Pour un écran donné, remplir cette fiche avant de coder :

| Question | Où chercher | Exemple `OptionsMenu` |
|---|---|---|
| Quel `id` ? | `UIPrefabTable.asset` | `4` |
| Quel prefab ? | entrée `UIPrefabAsset` / `_uiprefab_table.json` | `OptionsMenu.prefab` |
| Quel type racine ? | `UIObjectType` | `UIOptionsMenu` |
| Quel canvas ? | nœud `Show UI Object` ou `ShowUIObject._canvasLayer` | `2` (`Dialog`) |
| Pool modal ? | `PoolInfo.IsModal` | oui (pool modal) |
| Quel nœud du flow ? | `GlobalMenuFlowGraph` / `_flow_2026.json` | `OptionsMenu` |
| Quelle entrée ? | port d'entrée `CanGoBack` | `true` |
| Quelle sortie ? | `ButtonId` du port de sortie | `MainMenu/Back` |
| Quel modèle ? | `ShowUIObject._model` | `ShowUIBlurModel { ShowBlur = 0 }` |

Si l'écran n'apparaît dans aucun nœud du flow graph, vérifier s'il est :

- affiché par un contrôleur (`MainMenu`, modales de connexion) ;
- une sous-vue d'un autre prefab (popup de deck, confirmation) ;
- un écran hérité/non utilisé (`PlayMainScreen`).

## 3. Phase B — Extraire l'anatomie

### 3.1 Hiérarchie et géométrie

Utiliser `unity_rect_dump.py` sur le prefab. Il affiche pour chaque nœud :

```text
Nom anchor=(min)..(max) pos=(x,y) size=(w,h) pivot=(x,y) scale=(x,y)
```

Reporter les conteneurs principaux, pas les 500 feuilles. Pour `MainMenu` :
`BackgroundContainer`, `LeftMenus`, `PlayContent`, `RightMenus`,
`GameTitleContainer`, `OptionsButtonParent`, `QuitButtonParent`.

### 3.2 États sérialisés

Relever `m_IsActive` et `m_Interactable`, mais **ne pas les prendre pour
l'état final**. Les ViewModels les modifient. La capture retail est la
référence visuelle.

### 3.3 Textes

Repérer les `LocalizeStringBindTMP` et leurs `StringReference`. Noter la
table et la clé. Ne pas copier le texte anglais comme s'il était en dur.

### 3.4 Visuel

Relever :

- les `Image.sprite` et `RawImage.texture` ;
- les `Material` (surtout les variantes TMP `Glow`) ;
- les `Animator` / `UIContainer` et leurs clips ;
- les couleurs et alpha des fonds (`Vignette` alpha `0,615` sur `MainMenu`).

Les sprites non addressables ne sont pas tous résolus dans l'export ; si un
sprite manque, le remplacer par un placeholder **clairement identifié** dans
la reconstruction, pas par une valeur présentée comme retail.

### 3.5 Canvas cible

Vérifier le `CanvasType` et la racine réelle :

```text
Popup → UIPopupCanvas
Menu → UIMenuCanvas
Dialog → UIDialogCanvasLayer
Notification → UINotificationCanvas
WorldCenter/Left/Right → cockpit, sinon UIMenuCanvas
```

Dans ce build, le cockpit est absent : tous les `World*` vont dans
`UIMenuCanvas`.

## 4. Phase C — Extraire le comportement

### 4.1 Liaisons Bindy

Utiliser `unity_bindy_dump.py` sur le prefab. Pour chaque composant source :

```text
Source.Propriété -> cible1.Propriété [transformer], cible2.Propriété ...
```

Classer les cibles par type d'effet :

| Effet | Cible typique |
|---|---|
| visibilité | `GameObject.active` |
| interactivité | `Button.interactable`, `Dropdown.interactable` |
| texte | `TMP_Text.text`, `LocalizeStringBindTMP.Arg1` |
| image | `Image.sprite`, `Image.color`, `RawImage.texture` |
| progression | `Slider.value`, `Image.fillAmount` |
| sélection | `Dropdown.value`, `Toggle.isOn` |

### 4.2 ViewModels et modèles

Pour chaque composant source :

1. retrouver la classe par `m_Script.fileID` (`DiffableCs`, `names_index.tsv`) ;
2. lister ses propriétés publiques et ses champs `[SerializeField]` ;
3. identifier son modèle (`ViewModel<T>`) ;
4. noter les services injectés (`IInjectMenuDependencies`, `AccountService`,
   `FeatureToggles`, etc.).

Si le nom de classe n'est pas confirmé, utiliser le `fileID` et une
description (« bloc battlepass », « bloc avatar »). Ne pas inventer un nom.

### 4.3 Signaux et navigation

Pour un écran du flow graph :

- `ButtonId` d'entrée et de sortie ;
- `CanGoBack` ;
- payloads (`UI:WorldMove*`, `UI:LoadoutScreen`, `UI:MainScreen`) ;
- modèle éventuel.

Pour un écran hors flow graph :

- contrôleur qui l'affiche (`UIMenuController`, `UIPopupController`,
  `UILoginFlowController`) ;
- signal ou méthode ;
- condition de fermeture et de libération.

### 4.4 Cycle de vie

Noter :

- pool (`UIObjectPool`, `UIObjectModalPool`, `UIObjectCollectionPool`) ;
- `Create` / `Initialize` / `Release` / `Destroy` ;
- transition d'entrée/sortie (`UIContainer`) ;
- injection du modèle avant ou après `Initialize`.

## 5. Phase D — Reconstruire

### 5.1 Squelette conceptuel

Le code retail est en IL2CPP ; on ne peut pas le recompiler tel quel. Une
reconstruction fidèle peut suivre ce découpage :

```csharp
// 1. Catalogue : id → prefab + type + politique de pool
[Serializable]
public sealed class UIPrefabEntry
{
    public int Id;
    public GameObject Prefab;
    public string RootType;
    public bool IsModal;
    public int DefaultCapacity;
    public int MaxSize;
}

// 2. Pool : prend et rend un écran, injecte le modèle
public interface IScreenPool
{
    ScreenView Take(int id, CanvasType canvas);
    ScreenView Take(int id, Transform parent);
    void Release(ScreenView view);
}

// 3. Écran : racine avec cycle de vie et réception de modèle
public abstract class ScreenView : MonoBehaviour
{
    public RectTransform Root => (RectTransform)transform;
    public abstract void OnCreate();
    public abstract void OnInitialize();
    public abstract void OnRelease();
    public virtual void UpdateModel(object model) { }
}

// 4. Navigation : id + canvas + modèle
public readonly struct ShowRequest
{
    public readonly int PrefabId;
    public readonly CanvasType Canvas;
    public readonly object Model;
    public ShowRequest(int prefabId, CanvasType canvas, object model = null)
    {
        PrefabId = prefabId;
        Canvas = canvas;
        Model = model;
    }
}

// 5. Contrôleur d'écran : affiche, empile, revient
public sealed class MenuRouter
{
    private readonly IScreenPool _pool;
    private readonly Stack<ScreenView> _stack = new();

    public ScreenView Show(ShowRequest request)
    {
        var view = _pool.Take(request.PrefabId, request.Canvas);
        view.OnCreate();
        view.OnInitialize();
        if (request.Model != null) view.UpdateModel(request.Model);
        _stack.Push(view);
        return view;
    }

    public void Back()
    {
        if (_stack.Count == 0) return;
        var view = _stack.Pop();
        view.OnRelease();
        _pool.Release(view);
    }
}
```

Ce squelette n'est pas du code retail : il reproduit les **responsabilités**
(`catalogue`, `pool`, `ShowUIObject`, `UILifecycleOwner`, `NavigationStack`).
Il doit être adapté au moteur choisi.

### 5.2 Ordre de reconstruction

1. **Racine de scène** : un canvas de menu world-space ou screen-space, avec
   un `CanvasScaler` 1920×1080, match `0,5`.
2. **Catalogue** : les entrées utiles seulement, avec les mêmes `id`.
3. **Prefab de l'écran** : hiérarchie et tailles relevées, sans liaisons.
4. **ViewModels** : un par bloc fonctionnel, avec les mêmes propriétés.
5. **Liaisons** : à la main ou avec un système équivalent à Bindy.
6. **Pool et routeur** : prise, injection du modèle, retour.
7. **Flow graph** : `ButtonId` et transitions, même sans Doozy.
8. **Localisation** : `StringReference` équivalentes + repli anglais.
9. **Visuel** : matériaux, polices, atlas, animations.

### 5.3 Ordre de vérification

| Étape | Test |
|---|---|
| catalogue | chaque `id` charge le bon prefab |
| canvas | l'écran apparaît dans la bonne couche |
| géométrie | les conteneurs sont aux bonnes tailles/positions |
| textes | les clés se résolvent, les arguments sont injectés |
| états | les boutons sont actifs/interactifs comme la capture |
| navigation | chaque `ButtonId` mène au bon écran |
| retour | `Back` dépile et libère |
| modal | une seule modale à la fois, fermeture propre |
| localisation | changer de locale ne casse pas la mise en page |
| résolution | 16:9, 16:10, ultra-wide |

## 6. Exemple 1 — `MainMenu`

### 6.1 Données

| Champ | Valeur |
|---|---|
| `id` | `1` |
| prefab | `Assets/RGame/Content/UI/Prefabs/Menu/MainMenu.prefab` |
| type racine | `PlayScreenVM` |
| canvas | `4` (`WorldCenter`) → repli `UIMenuCanvas` |
| pool | modal `1/1/1/0` |
| affichage | `UIMenuController.UpdateVisibility(true)` |
| flow | nœud `MainMenu`, 12 sorties, aucun `ShowUIObject` |

### 6.2 Composition

| Zone | Contenu | Remarque |
|---|---|---|
| fond | `BackgroundContainer`, `Vignette`, `Grid`, `Grid_Crosses`, `Glow`, `BottomFlair` | `2DBackground` inactif ; piloté par `FeatureToggleVM.Is3DUIEnabled` |
| gauche | `ProfileButton`, `PlayerInfo`, `LeftButtons`, `FTUEButtonContainer`, `BattlepassButton`, `LoadoutButtonContainer`, `CosmeticsButton`, `FriendsListButtonContainer`, `ShopButtonContainer` | `LeftMenus` 250×800, scale 0,9 |
| centre | `PlayContent`, `GameButtons`, `PlayButtonContainer`, `ABTest_1vAIBigButtonContainer`, `2vAIButtonContainer`, `2v2ButtonParent`, `1v1ButtonContainer` | trois cartes visibles au retail, activation par Bindy |
| droite | `Acenet`, `QuestsContainer`, `RegionDropdown`, `UncappedTVButton`, `CompetitiveMatchSetting` | `RightMenus` 250×730, scale 0,9 |
| bas | `GameTitleContainer`, `OptionsButtonParent`, `QuitButtonParent`, `GameCurrencyContainer` | monnaie inactive dans le prefab |
| surimpression | `SurveyContainer`, `BlackFade`, `Watermarks` | `SurveyContainer` 405×225 |

### 6.3 ViewModels à prévoir

| Bloc | Propriétés minimales |
|---|---|
| identité | `ProfileID`, `PlayerName`, `SteamID*` |
| fonctionnalités | `IsFeatureUnlocked`, `ReleasesInOB`, `ReleasesPostOB`, `Is3DUIEnabled`, `CurrentRelease` |
| activité | `IsInMatchMakingQueue`, `IsInMatchMakingQueueOrActiveGame`, `HasSentPendingCustomGameInvite` |
| matchmaking | `IsLocked`, `IsMatching`, `Interactable`, `Rating`, `League`, `LockedReason`, `ShowRatingAndLeague` |
| deck | `IsDeckValid` |
| quêtes | `IsEmptyQuestList`, `TimeTillDailyRefresh`, `TimeTillSeasonlyRefresh` |
| région | `QueueSize`, `RegionCode`, `CurrentGameMode`, `IsCurrentRegion` |
| battlepass | `CurrentLevel`, `LevelProgressValue`, `IsCompleted` |
| monnaie | `Count` |
| amis | `FriendCountOnline` |
| FTUE | `CurrentLevel`, `MaxLevel`, `IsComplete` |

### 6.4 Pièges spécifiques

- Ne pas utiliser `PlayMainScreen` (id `15`) : ce n'est pas le menu de ce
  build.
- Le menu est affiché par le contrôleur, pas par le flow graph.
- Les trois cartes de mode sont activées par `GameFeatureUnlockVM` et
  `FeatureToggleVM`, pas par les `m_IsActive` du prefab.
- Le canvas est world-space : les tailles sont en unités locales.

## 7. Exemple 2 — `OptionsMenu`

### 7.1 Données

| Champ | Valeur |
|---|---|
| `id` | `4` |
| prefab | `Assets/RGame/Content/UI/Prefabs/OptionsMenu.prefab` |
| type racine | `UIOptionsMenu` |
| canvas | `2` (`Dialog`) |
| pool | modal |
| flow | `MainMenu/OptionMenu` → `OptionsMenu`, retour `MainMenu/Back` |
| modèle | `ShowUIBlurModel { ShowBlur = 0 }` |

### 7.2 Composition

- racine plein écran ;
- panneau centré `1020×830` ;
- `Blur`, `DarkerBg`, `Corners`, `Background`, `OptionsTitle_loc` ;
- `Top Expanded` avec les onglets `GraphicsTab`, `SoundTab`, `GameplayTab`,
  `HotkeysTab`, `GeneralTab` ;
- sous-onglets `CoreTab` / `ArmyTab` pour les hotkeys ;
- `Bottom Buttons` avec `ResetToDefaultButton` et `BackButton` ;
- `Prompt with Input Blocker` pour la capture de touche.

### 7.3 ViewModels à prévoir

| Bloc | Propriétés |
|---|---|
| écran | `IsScreenFullPercentage`, `ScreenWidth`, `ScreenHeight`, `IsVSyncControlledExternally`, `ActiveTab` |
| flou | `ShouldBlur` |
| version | `ApplicationVersion` |
| dropdown enum | `OptionSettingIntKey`, `CurrentDropdownItem`, `WhiteListedEnumValues` |
| dropdown string | `OptionSettingIntKey`, `StringArraydropdownItems`, `CurrentDropdownItem` |
| slider | `MinValueOptionSlider`, `MaxValueOptionSlider`, `CurrentValueOptionSlider` |
| checkbox | `IsChecked` |
| hotkey | `HasProperBinding`, `HotkeyInputActionIntKey`, `HotkeyName` |
| confirmation | `HasUnboundHotkey`, `TargetHotkeyDisplayName`, `ShowConflictBindConfirmation`, `ShowBindConfirmation` |
| prompt | `IsPromptActive`, `BindPromptHotkeyIntKey`, `IsInvalidKeybindPromptActive` |
| musique | `SelectedFactionFilter`, `SelectedMusicTrackCount` |

### 7.4 Pièges spécifiques

- Le flou est un modèle injecté, pas un simple `SetActive`.
- Les dropdowns sont typés : enum ou tableau de chaînes.
- Les hotkeys ont deux niveaux d'onglets et un mode de capture qui bloque
  les entrées.
- Le canvas `Dialog` n'est pas le même que le canvas `Menu`.

## 8. Exemple 3 — une modale

### 8.1 Données

| Champ | Valeur |
|---|---|
| exemples | `ModalConfirmVM` id `67` / `121`, `SimpleDialogVM` id `89`, `SpinnerDialogVM` id `107` |
| canvas | `0` (`Popup`) |
| pool | `UIObjectModalPool` |
| modèle | `ModalConfirmModel` ou modèle de dialogue |
| affichage | `UIPopupController` ou `UILoginFlowController` |

### 8.2 Comportement

- une seule modale active à la fois ;
- `ShowModal` masque l'ancienne puis affiche la nouvelle ;
- `Release` rend l'objet au pool modal ;
- `CloseOnConfirm` décide si le clic confirme ferme la modale ;
- `ConfirmPerformed` / `CancelPerformed` sont des callbacks.

### 8.3 Pièges spécifiques

- Ne pas instancier une modale « à côté » du pool : elle ne serait pas
  libérée.
- Ne pas oublier `OnModalReleased` : sinon `_activeModal` reste occupé.
- Le texte de la modale est localisé + arguments, pas une concaténation.

## 9. Checklist finale

- [ ] `id`, prefab, type racine et canvas vérifiés dans les assets.
- [ ] nœud de flow et `ButtonId` vérifiés, ou contrôleur identifié.
- [ ] hiérarchie et géométrie relevées.
- [ ] états sérialisés recoupés avec la capture retail.
- [ ] ViewModels et propriétés listés.
- [ ] liaisons source → cibles relevées.
- [ ] modèle et moment d'injection connus.
- [ ] pool et cycle de vie connus.
- [ ] clés de localisation et arguments connus.
- [ ] polices et matériaux identifiés.
- [ ] navigation et retour testés.
- [ ] test en plusieurs résolutions et locales.
- [ ] différences assumées documentées (placeholder, asset manquant).

## 10. Erreurs à ne pas refaire

| Erreur | Pourquoi | À la place |
|---|---|---|
| prendre `m_IsActive` pour l'état final | les ViewModels pilotent l'affichage | recouper avec la capture |
| coder les textes en dur | la localisation casse | `StringReference` + arguments |
| utiliser le GUID racine dans le catalogue | les GUID diffèrent | adresse / table |
| afficher `MainMenu` par le flow graph | le nœud n'a aucun `ShowUIObject` | `UIMenuController.UpdateVisibility(true)` |
| utiliser `PlayMainScreen` | écran hérité, non référencé | `MainMenu` |
| instancier une modale hors pool | fuite et doublons | `UIObjectModalPool` |
| lire tout un bundle | crash UnityPy | cibler par container |
| croire que le cockpit est chargé | scène absente | repli `UIMenuCanvas` |

Voir [09_echecs_et_pieges.md](09_echecs_et_pieges.md) pour l'historique des
tentatives et [11_etat_et_verifications.md](11_etat_et_verifications.md) pour
l'état des preuves.
