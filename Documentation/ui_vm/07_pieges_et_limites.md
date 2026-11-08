# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de ViewModel

| Piège | Réalité prouvée | Parade |
|---|---|---|
| un VM rafraîchit tout seul | il faut `RefreshViewModel()` | appeler après changement |
| un VM peut tout résoudre via `FindObjectOfType` | injection via `Inject(...)` | passer par les providers |
| `Release()` est optionnel | il désabonne signaux/models | toujours l'appeler |
| tous les VMs ont les mêmes méthodes | `Inject` menu **ou** jeu selon le VM | vérifier la signature |
| les coroutines sont synchrones | `TimerBoolVM`, `HotkeyBindingResultVM` sont asynchrones | tenir compte du délai |

## 2. Pièges de models

| Piège | Détail |
|---|---|
| un model non observé ne notifie pas | `Observe`/`Unobserve` requis |
| `IModelObserver` a 4 surcharges | `OnModelChanged()` à 0–3 arguments |
| `MatchmakingStateModel` dépend du front | construire avec `FrontServerIntegration` + `SignalRouter` |
| runtimes de récompense | `FromProto(...)` puis `Observe` ; `RuntimeUpdated` |
| `MockPlayerProfile`/`MockSeasonStats`/`MockShopData` | données de debug, pas le retail |

## 3. Pièges de réglages

| Piège | Détail |
|---|---|
| `ApplyChange` sans `OptionSettingChanged` | l'UI ne se met pas à jour |
| `CreateModel` avant `LoadSetting` | l'ordre compte (valeurs puis valeur courante) |
| `ResetSetting` ≠ `RevertSetting` | reset = défaut ; revert = valeur précédente |
| `RequiresClientRestart` | certaines options l'exigent |
| volumes | courbe `_transferFunctionCurvature` + `_exposedParameter` audio |
| `FullScreenMode` | convertir via `UncappedToUnityScreenMode` (`0x183D0F570`) |

## 4. Pièges de binding

| Piège | Détail |
|---|---|
| un convertisseur non enregistré n'est jamais appelé | `registerToConverterRegistry` |
| `BeginInvoke`/`EndInvoke` des delegates | présents (`ToggleOptionChangedCallback`, `FontTextureRebuildCallback`) |
| opérateur non commutatif | `DifferenceOperator` = `a - b` (ordre compte) |
| `TagTextWithColorOperator` | produit du **rich text** TMP |

## 5. Pièges de composants

| Piège | Détail |
|---|---|
| `UIAudioComponent.Play` | nécessite `_audioManager` injecté |
| `UICanvasOverride` | `UpdateCanvas(bool)` gère l'ajout/retrait du canvas/raycaster |
| `UIShowTooltip` | nécessite un `UIView` |
| `UIMenuScreenInputBlocker` | bloque l'input quand `_enableBlocking` |
| `BetterContentSizeFitter` | taille bornée `_sizeMin`/`_sizeMax` |

## 6. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| écrans principaux | hors périmètre | [`../ui_menus/`](../ui_menus/README.md) |
| shaders UI | hors périmètre | [`../ui_menus/shaders/`](../ui_menus/shaders/README.md) |
| signaux | LOT-03 | [`../signals/`](../signals/README.md) |
| audio | LOT-07 | [`../audio/`](../audio/README.md) |
| config/données | LOT-08 | [`../entity_config/`](../entity_config/README.md) |
| conditions d'événement | LOT-11 | [`../conditions/`](../conditions/README.md) |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

## 7. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `*SettingModel` est un `ScriptableObject` » | c'est un model (`OptionSettingModel` + interfaces) |
| « un VM est un `MonoBehaviour` » | c'est un VM référencé par l'écran |
| « `UncappedConverterRegistry` convertit » | il **enregistre** les convertisseurs |
| « `InputDisplayBehaviour` possède les champs de `UIIntelligenceBar` » | artefact de fichier partagé ; ce sont des types distincts |
| « `UIGameCompletedContent` est un simple popup » | il pilote la fin de simulation (`Coroutine_EndSimulation`) |
| « `Accessor` contient la logique d'écran » | c'est un pont mince vers `SignalRouter` |

## 8. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`12_composants_ui_et_accessors.md`](12_composants_ui_et_accessors.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)
