# 06 — ViewModels et liaisons Bindy

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour le menu principal et les options. Les écrans deck,
boutique et battlepass sont traités dans
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) ; les
dialogues secondaires (achat, loot box, saison, post-partie) dans
[15_dialogues_secondaires.md](15_dialogues_secondaires.md). Certains noms de
classes ne sont pas confirmés par un symbole ; ils sont alors remplacés par le
`fileID` du script et une description du bloc.

## 1. Le modèle mental

Un écran retail n'est pas un script qui met à jour des textes à la main. C'est
un **prefab** qui contient :

- un `UIObject` racine ;
- des composants `ViewModel` (souvent un par bloc fonctionnel) ;
- des composants Bindy qui relient une **propriété source** du ViewModel à une
  ou plusieurs **propriétés cibles** (texte, image, `active`, `interactable`,
  `fillAmount`, etc.).

Le prefab est instancié par le pool, puis `UILifecycleOwner` injecte un
`ISerializableModel` éventuel dans les `ISerializableModelReceiver`. Les
ViewModels lisent ensuite les services (compte, front, quêtes, matchmaking) et
poussent leurs propriétés dans l'UI via Bindy.

```text
ShowUIObject._model
  → UILifecycleOwner.UpdateSerializableModel
  → ISerializableModelReceiver.UpdateModel
  → ViewModel<T>.Model
  → RefreshViewModel()
  → propriétés (Block0, IsFeatureUnlocked, CurrentLevel, ...)
  → Bindy _bindings
  → composants UI (TextMeshPro, Image, Button, GameObject.active, ...)
```

## 2. Schéma YAML d'une liaison

Exemple réel du `WatermarkVM` de `MainMenu.prefab` :

```yaml
_bindings:
  _bindings:
  - _source:
      ConnectionType: 0
      BindyValue:
        Target: {fileID: 114837227276182950}
        VariableName: Block0
        VariableType: 2
      Transformer: {fileID: 0}
    _targets:
    - ConnectionType: 2
      BindyValue:
        Target: {fileID: 114070144503078884}
        VariableName: color
        VariableType: 2
      Transformer: {fileID: 0}
```

- `_source.ConnectionType` : `0` = `Sender`.
- `_targets[].ConnectionType` : `2` = `Receiver`.
- `1` = `Bidirectional`.
- `BindyValue.Target` : `fileID` du composant Unity cible/source.
- `BindyValue.VariableName` : nom de la propriété ou du champ.
- `BindyValue.VariableType` : type de membre (`2` dans la majorité des
  exemples).
- `Transformer` : transformateur optionnel (`{fileID: 0}` = aucun).

Un même source peut avoir plusieurs cibles (par exemple `ReleasesPostOB` →
`BreakingNewsButton.active` **et** `ProfileButton.interactable`).

## 3. ViewModels du menu principal

Les composants sont identifiés par le `fileID` de leur script dans l'export
2026. Les noms marqués « confirmé » existent dans `DiffableCs` ou dans
`names_index.tsv`.

### 3.1 `WatermarkVM` (confirmé, script `1230007570`)

| Propriété source | Cible | Effet |
|---|---|---|
| `Block0` … `Block7` | 8 `Image.color` | blocs du filigrane |
| `SteamID32Obfuscated` | `LocalizeStringBindTMP.Arg1` | ID Steam 32 obfusqué |
| `SteamID32Hex` | `LocalizeStringBindTMP.Arg1` | ID Steam 32 hex |
| `SteamID32HexObfuscated` | 2 × `LocalizeStringBindTMP.Arg1` | ID hex obfusqué |
| `SteamID64Hex` | `LocalizeStringBindTMP.Arg1` | ID Steam 64 hex |

Modèle : `PlayerProfileIdModel`. Le VM implémente
`IInjectMenuDependencies` et utilise `AccountService`.

### 3.2 `FeatureToggleVM` (confirmé, script `1957982039`)

| Propriété source | Cible | Effet |
|---|---|---|
| `ReleasesInOB` | `CollectionButton.active` | affiche Collection en OB |
| `ReleasesPostOB` | `BreakingNewsButton.active`, `ProfileButton.interactable` | état post-OB |
| `Is3DUIEnabled` | `2DBackground.active` | bascule fond 2D / 3D |
| `CurrentRelease` | `CompetitiveMatchSetting.active` | bloc compétitif |

Modèle : `FeatureToggles`. Le VM lit aussi `BuildRelease`.

### 3.3 `GameActivityVM` (confirmé, script `-218231429`)

| Propriété source | Cible | Effet |
|---|---|---|
| `IsInMatchMakingQueueOrActiveGame` | `RegionDropdown.interactable` | verrouille la région |
| `HasSentPendingCustomGameInvite` | `InviteWarning.active` | avertissement d'invitation |
| `IsInMatchMakingQueue` | `GameTipsContainer.active` | affiche les astuces |

### 3.4 `PlayerProfileIdVM` (confirmé, script `929553812`)

| Propriété source | Cible | Effet |
|---|---|---|
| `ProfileID` | `AceID.Arg1` | ACE ID affiché |

### 3.5 `GameFeatureUnlockVM` (confirmé, script `-86967006`)

| Propriété source | Cible | Effet |
|---|---|---|
| `IsFeatureUnlocked` | 11 cibles sur l'instance principale : `1v1ButtonContainer.active`, `2v2ButtonParent.active`, `PlayButtonContainer.active`, `LeagueInfoContainer.active`, `1vAIButtonContainer.active`, `BattlepassButton.active`, `2vAIButtonContainer.active`, `CustomGameButtonContainer.active`, etc. | déverrouille les fonctions |

Chaque instance porte un tableau `_requiredFeatureFlags`
(`GameFeatureFlags[]`). C'est ce qui permet à des boutons différents d'avoir
des conditions différentes malgré une propriété unique.

### 3.6 `MatchmakingButtonVM` (confirmé, script `-1671102084`)

Cinq instances : `PlayButton`, `1v1Button`, `2v2Button`, `1vAIButton`,
`2vAIButton`.

| Propriété source | Cibles | Effet |
|---|---|---|
| `IsLocked` | `LockedContainer.active` | cadenas |
| `IsMatching` | `QueueSearchingText.active` | recherche en cours |
| `Interactable` | `Button.interactable` | cliquable |
| `Rating` | `CurrentModeRating.text`, `LeagueRankContainer.active` | rating |
| `League` | `LeagueIcon.sprite`, `Text (TMP) Localized.text` | ligue |
| `LockedReason` | `LockedInfoText.text` | raison du verrou |
| `ExternalTeamRating` | `TeamRatingText.text`, `TeamRating.active` | rating d'équipe |
| `ShowRatingAndLeague` | `RatingRankContainer.active` | affichage |

Modèle : `MatchmakingButtonModel`. Le VM expose aussi `LockedReasonEnum`
(`None`, `InMatchmakingQueue`, `InMatchmakingParty`, `InCustomGameLobby`).

### 3.7 Bloc battlepass (script `-1525584774`, nom non confirmé)

| Propriété source | Cibles | Effet |
|---|---|---|
| `CurrentLevel` | `LevelText.Arg1`, `Space_Large.active`, `BindableBoolLogicOperator.FirstValue` | niveau |
| `LevelProgressValue` | `Fill.fillAmount` | progression |
| `IsCompleted` | `CompleteContainer.active`, `ProgressBar.active`, `BindableBoolLogicOperator.SecondValue`, `QuestsContainer.SecondValue`, `Space.active` | fin de saison |

### 3.8 `BindableBoolLogicOperator` (confirmé, script `1436145482`)

`BindableOperator<bool, bool, bool>` avec `_logicOperator` (`LogicOperator`).

| Propriété | Rôle |
|---|---|
| `FirstValue` | opérande 1 |
| `SecondValue` | opérande 2 |
| `OutputValue` | résultat |

Utilisé pour combiner deux conditions, par exemple
`CustomGameButton` (feature débloquée **et** deck valide).

### 3.9 `ValidateDeckVM` (confirmé, script `-1826870752`)

| Propriété source | Cible | Effet |
|---|---|---|
| `IsDeckValid` | `InvalidDeck.active`, `ErrorTag.active` | erreur de deck |

### 3.10 Quêtes

| Composant | script | Propriétés | Cibles |
|---|---:|---|---|
| `QuestMainMenuVM` (confirmé) | `1254497092` | `TimeTillDailyRefresh`, `TimeTillSeasonlyRefresh`, `HasNextDailyQuest`, `HasNextWeeklyQuest` | `EmptyText.Arg1`, `EmptyText.active` |
| `QuestListVM` (confirmé) | `-1301925730` | `IsEmptyQuestList` | `DailyContentScrollView.active`, `EmptyList_Daily.active`, idem weekly |

`QuestMainMenuVM` contient `_dailyQuestList` et `_weeklyQuestList`
(`QuestListVM`).

### 3.11 Régions et matchmaking

| Composant | script | Propriétés | Cibles |
|---|---:|---|---|
| dropdown de région | `64186599` | `CurrentDropdownItem` | `SelectedEnumValue` |
| `RegionMatchMakingQueueVM` (confirmé) | `79412085` | `QueueSize`, `RegionCode`, `CurrentGameMode`, `IsCurrentRegion` | `PlayerText.Arg1`, `RegionAndModeText.Arg1/Arg2`, `CurrentBG.active`, `BG.active`, couleurs |
| `GameActivityVM` | `-218231429` | `IsInMatchMakingQueueOrActiveGame` | `RegionDropdown.interactable` |

Les trois items `Item_US`, `Item_EU`, `Item_AS` sont des instances de
`RegionMatchMakingQueueVM` avec des paramètres différents.

### 3.12 Autres blocs du menu

| Bloc | script | Propriétés | Cibles |
|---|---:|---|---|
| monnaie | `-508172582` | `Count` | `SCText.text`, `HCText.text` |
| astuces | `735775444` | `LocalizedTooltip` | `TipText.text` |
| amis en ligne | `924431818` | `FriendCountOnline` | `NumFriends.text` |
| avatar | `-318385883` | `Material`, `Animation`, `CosmeticType` | `Avatar.material`, `Animator.Clip`, `Animator.enabled`, `CosmeticType` |
| infos joueur | `474684383` | `PlayerName` | `PlayerName.text` |
| nom du joueur | `-2096388861` | `IsTextTruncated`, `Text` | `EnableHover`, `text` |
| FTUE | `-1111146299` | `CurrentLevel`, `MaxLevel`, `IsComplete` | `FTUEProgress.Arg1/Arg2`, `FTUEButtonContainer.active` |
| progression | `1910142337` (`ProgressBarVM`, confirmé) | `FromValue`, `ToValue` | `ProgressBar.fromValue/toValue` |

## 4. ViewModels des options

### 4.1 `UIOptionsMenu` (script `2112155598`)

| Propriété source | Cible | Effet |
|---|---|---|
| `IsScreenFullPercentage` | `Dropdown.interactable` | mode plein écran |
| `ScreenWidth` | `WindowSizeText.Arg1` | largeur |
| `ScreenHeight` | `WindowSizeText.Arg2` | hauteur |
| `IsVSyncControlledExternally` | `VSyncExternalIssuesTooltip.active`, `EnableHover` | avertissement VSync |
| `ActiveTab` | `ResetToDefaultButton.active` | onglet actif |

### 4.2 `ShowUIBlurVM` (confirmé, script `-1544117195`)

| Propriété | Cibles |
|---|---|
| `ShouldBlur` | `Blur.material`, `Blur.active` |

Modèle : `ShowUIBlurModel { bool ShowBlur }`.

### 4.3 `ApplicationVersionVM` (confirmé, script `1465477486`)

| Propriété | Cible |
|---|---|
| `ApplicationVersion` | `GameVersionNum.Arg1` |

### 4.4 Options de type dropdown

| Composant | script | Propriétés | Cibles |
|---|---:|---|---|
| `OptionEnumDropdownVM` | `64186599` | `OptionSettingIntKey`, `CurrentDropdownItem`, `WhiteListedEnumValues` | `OptionText.text`, `Dropdown.SelectedEnumValue`, `WhitelistDropdownOptions` |
| `OptionStringArrayDropdownVM` | `-1690210688` | `OptionSettingIntKey`, `StringArraydropdownItems`, `CurrentDropdownItem` | `OptionText.text`, `Dropdown.DropdownOptions`, `CurrentOption` |
| `GraphicsPreset` | `-1135832242` | `OptionSettingIntKey`, `CurrentDropdownItem` | `OptionText.text`, `Dropdown.SelectedEnumValue` |

Les options graphiques utilisent `OptionEnumDropdownVM` (qualité, VSync, AA,
upscale, fog of war, etc.) ou `OptionStringArrayDropdownVM` (résolution,
fréquence de rafraîchissement).

### 4.5 Sliders

`OptionSliderVM` (script `-493147453`) :

| Propriété | Cible |
|---|---|
| `MinValueOptionSlider` | `Slider.minValue` |
| `MaxValueOptionSlider` | `Slider.maxValue` |
| `CurrentValueOptionSlider` | `Slider.value`, `SliderValue.text` |

Utilisé pour les volumes, la sensibilité souris, la vitesse de scroll, la
taille du curseur.

### 4.6 Checkboxes

`OptionCheckBoxVM` (script `1128427961`) :

| Propriété | Cible |
|---|---|
| `IsChecked` | `Checkbox.isOn` |

Utilisé pour `MenuFrameCap`, `EnableAudioWhileNotInFocus`, `InvertMousePan`,
`EnableAutoControlGroup`.

### 4.7 Hotkeys

| Composant | script | Propriétés | Cibles |
|---|---:|---|---|
| binding | `1753029813` | `HasProperBinding`, `HotkeyInputActionIntKey` | `ErrorIcon.active`, `HotkeyTypeLabel.text` |
| affichage | `-1095163581` | `HotkeyName` | `Hotkey.text` |

Chaque action a une entrée `CustomizeAbility1..4`, `CustomizeAttack`,
`CustomizeUnit1..8`, `CustomizeExpand`, `CustomizeFoundry`,
`CustomizeStarforge`, `HotkeyArmyButton`, `HotkeyCoreButton`, et une série
`Hotkey - ...` (Cancel, Hold Position, Intelligence Bar, Ping, PingAttack,
PingDefend, PingExpand, PingTechFoundry, PingTechStarforge, Show Cosmetic
Abilities, Spray, Emote1..4, Control Group 1..4, Hold Pan Camera, Cam
Up/Down/Left/Right).

### 4.8 Confirmation de bind

| Composant | script | Propriétés | Cibles |
|---|---:|---|---|
| `BindConfirmationTag` | `1954260286` | `HasUnboundHotkey`, `TargetHotkeyDisplayName`, `ShowConflictBindConfirmation`, `TargetHotkeyIntKey`, `ConflictHotkeyIntKey`, `ShowNonConflictBindConfirmation`, `ShowBindConfirmation` | `ErrorTag.active`, `ConflictConfirmationText`, `ConfirmationText`, `BackgroundConflictConfirmation`, `BackgroundConfirmation`, `UIVisibility` |
| `BindPrompt` | `-1189030782` | `IsPromptActive`, `BindPromptHotkeyIntKey`, `IsInvalidKeybindPromptActive`, `InvalidInputKeyName` | `BindPrompt.active`, `UIInputBlocker.active`, `BindKeyPrompt.Arg1`, `ErrorTag.active`, `ErrorText.Arg1` |

### 4.9 Autres options

| Bloc | script | Propriétés | Cibles |
|---|---:|---|---|
| `MusicSelectionContainer` | `763073110` | `SelectedFactionFilter`, `SelectedMusicTrackCount` | `FactionDropdown.SelectedEnumValue`, `TrackListText.Arg1` |
| `Container - General` (`GameActivityVM`) | `-218231429` | `IsInQueueOrActiveGameOrParty` | 7 cibles : `PlayTutorialButton.interactable`, `RegionDropdown.interactable`, `DisabledBackground.active`, `Label.color`, `Arrow.color`, etc. |

## 5. Modèles

| Modèle | Champs / usage |
|---|---|
| `ShowUIBlurModel` | `bool ShowBlur` |
| `ModalConfirmModel` | titre, corps, argument de corps, textes des boutons, `CloseOnConfirm`, `ConfirmPerformed`, `CancelPerformed` |
| `PlayerProfileIdModel` | identité du joueur |
| `MatchmakingButtonModel` | état du bouton de matchmaking |
| `ProgressBarModel` | valeurs de progression |
| `ValidateDeckModel` | validité du deck |
| `GameFeatureUnlockModel` | flags de déblocage |
| `List<QuestRuntimeState>` | liste de quêtes |

`ModalConfirmVM` dérive de `UINavigationStackVM<ModalConfirmModel>` et expose
`Title`, `Body`, `BodyArg`, `ConfirmButtonText`, `CancelButtonText`,
`CloseOnConfirm`, `ConfirmPerformed`, `CancelPerformed`.

## 6. Transformateurs

Les transformateurs sont des `ScriptableObject` référencés par
`Transformer: {fileID: ...}`. Types rencontrés dans le projet :

- `IntToBoolTransformer` ;
- `TimeSpanTransformer` ;
- `EnumToSpriteTransformer` ;
- `IntKeyToBoolTransformer` ;
- `IntKeyToSpriteTransformer` ;
- `IntKeyToLocalizedStringTransformer` ;
- `IntKeyToIntTransformer` ;
- `IntKeyToVector2Transformer` / `IntKeyToVector3Transformer` ;
- `IntKeyToEntityConfigPredicate`.

Ils convertissent une valeur source avant de l'écrire dans la cible. Dans les
liaisons du menu principal et des options, la majorité des `Transformer` sont
`{fileID: 0}` (aucun).

## 7. Ce qu'il faut retenir pour recréer un écran

1. Identifier les **blocs fonctionnels** de l'écran (identité, progression,
   quêtes, matchmaking, options, etc.).
2. Créer un ViewModel par bloc, avec des propriétés publiques lisibles.
3. Relier chaque propriété à une ou plusieurs cibles via Bindy, ou à la main
   dans une reconstruction.
4. Garder les mêmes sémantiques : `IsFeatureUnlocked` → `active`,
   `Interactable` → `Button.interactable`, `Rating` → texte + conteneur.
5. Injecter le modèle dans les `ISerializableModelReceiver` du prefab.
6. Ne pas oublier les `BindableBoolLogicOperator` : certaines conditions sont
   des combinaisons de deux booléens.
7. Les textes passent par `LocalizeStringBindTMP` (`Arg0..Arg3`) et non par un
   `string` direct.

## 8. Pièges

- Un `fileID` de script n'est pas un nom de classe : deux builds peuvent
  changer les noms, pas les `fileID` observés.
- Les propriétés `private set` ne sont pas accessibles depuis l'extérieur ;
  Bindy passe par réflexion, un reconstruction en C# doit exposer des setters
  ou des méthodes.
- Les `GameObject.active` sont pilotés par Bindy : un état `m_IsActive: 0` dans
  le prefab peut devenir `1` au runtime.
- Un modèle injecté trop tôt (avant `Initialize`) peut être écrasé par
  `RefreshViewModel`.
- Les `LocalizeStringBindTMP` attendent des arguments numérotés (`Arg1`,
  `Arg2`), pas une chaîne complète.
- Les transformateurs sont optionnels : ne pas en ajouter si la source et la
  cible ont déjà le même type.

Voir [07_donnees_et_localisation.md](07_donnees_et_localisation.md) pour les
tables de localisation, [08_recette_menu.md](08_recette_menu.md) pour la
recette complète et
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) pour les
bindings de `EditDeckScreen`, `ShopMainScreen` et `BattlepassMainScreen`.
