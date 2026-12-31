# services/10 — Enums et structures auxiliaires

**Namespace** : `Uncapped.ObjectiveFramework` (+ `Uncapped`). **État** : **complet**.

## 1. Enums

| Enum | Valeurs |
|---|---|
| `ObjectiveStatus` | `Pending=0`, `DependencyFailed=1`, `CanSkip=2`, `Complete=3` |
| `AbilityButtonMapping` | `None=-1`, `Q..V` = 0..11 |
| `MainMenuButtonEnum` | `ProvingGrounds=0`, `Loadout=1`, `PracticeVAI=2` |
| `TutorialTipHighlightElement` | `None=0`, `CommandButton=1`, `BuildExpansion=2`, `UpgradeFoundry=3`, `UpgradeStarForge=4`, `BuildMenu=5`, `SelectAllArmy=6`, `ResourcePanel=7` |
| `TutorialTipPosition` | `Top=0`, `Middle=1`, `Bottom=2` |
| `UICounterSquareEnum` (`[Flags]`) | `None=0`, `SmallAntiBig=1`, `BigSplash=2`, `SplashSmall=4`, `AntiBigBig=8` |
| `TargetPopupUITypeEnum` | `TargetingAbility=0`, `Conditional=1` |
| `DeckRecommendationUIEnum` | `EntranceButton=0`, `DeckContainer=1` |
| `HighlightTarget` (imbriqué) | `UnitSlot=0`, `AbilitySlot=1`, `PracticeButton=2`, `BackButton=3`, `None=4` |
| `HighlightArrowDirection` (imbriqué) | `None=0`, `LeftSide_LeftArrow=1`, `LeftSide_RightArrow=2`, `RightSide_LeftArrow=3`, `RightSide_RightArrow=4` |

## 2. Structures / classes auxiliaires

| Type | Champs | Rôle |
|---|---|---|
| `CurrentOutOfRequired` | `CurrentValue`@0x10, `RequiredValue`@0x14 | paire de valeurs (compteur) |
| `HighlightStyles` | — | style de highlight (asset) |
| `InvolvedUnitCache` | `UnitId`@0x10, `CommandCache`@0x14, `HasEngagedTarget`@0x1C, `TempMarker`@0x1D | cache d'unité pour popup |
| `SimCommandCache` | `AbilityId`@0x0, `Target`@0x4 | commande simulée |
| `UnitTypeProductionDef` | `UnitDefinition`@0x0, `UnitCount`@0x8 | production adverse |

## 3. Comportement

- `UICounterSquareEnum` est un **flags** : `HighlightCounterSquare` combine les
  quatre cases.
- `CurrentOutOfRequired` sert aux compteurs de type « X sur Y ».
- `InvolvedUnitCache.MatchCommand(SimCommand)` compare `AbilityId`/`Target`
  pour suivre les unités d'un focus fire.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| valeurs d'enums | prouvé | fichiers `DiffableCs` |
| `UICounterSquareEnum` flags | prouvé | `[Flags]` |
| champs | prouvé | `_objectives_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../01_cartographie_stack.md`](../01_cartographie_stack.md) §1
- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)