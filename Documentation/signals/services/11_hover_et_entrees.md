# services/11 — Survol et entrées (6 types)

**Namespace** : `Uncapped.Signals`.
**État** : **complet**.

---

## 1. `PointerStartHoverPlayerDeckUnitSignal`

- **Champs** : `UnitEntityConfig` `EntityConfig` @0x0, `ArmyId` uint @0x8.
- **Post** : `UIPlayerDeckUnit.OnPointerEnter(PointerEventData)` (`0x183B4AA60`).
- **Add** : `UIIntelligenceBar.Initialize()` (`0x183C81AF0`).
- **Rmv** : `UIIntelligenceBar.Release()` (`0x183C81E20`).

## 2. `PointerEndHoverPlayerDeckUnitSignal`

- **Champs** : vide.
- **Post** : `UIPlayerDeckUnit.OnPointerExit(PointerEventData)` (`0x183B4AC40`).
- **Add** : `UIPlayerDeck.IInitializeHandler.Initialize()` (`0x183B48A00`),
  `UIIntelligenceBar.Initialize()` (`0x183C81AF0`).
- **Rmv** : `UIPlayerDeck.IReleaseHandler.Release()` (`0x183B48B10`),
  `UIIntelligenceBar.Release()` (`0x183C81E20`).

## 3. `PointerStartHoverUnitDeckSlotSignal`

- **Champs** : `UnitDeckSlotVM` @0x0.
- **Post** : `UnitDeckSlotVM.OnPointerEnterDeckSlot()` (`0x183CEF740`).
- **Add** : `InGamePlayerProfileDataVM.Initialize()` (`0x183C83D90`),
  `MatchResultVM.Initialize()` (`0x183D60040`).
- **Rmv** : `InGamePlayerProfileDataVM.Release()` (`0x183C84070`),
  `MatchResultVM.Release()` (`0x183D60120`).

## 4. `PointerEndHoverUnitDeckSlotSignal`

- **Champs** : vide.
- **Post** : `UnitDeckSlotVM.OnPointerExitDeckSlot()` (`0x183CEF800`).
- **Add** : `UnitDeckSlotVM.Initialize()` (`0x183CEF080`).
- **Rmv** : `UnitDeckSlotVM.Release()` (`0x183CEF230`).

## 5. `PingStartInputSignal`

- **Champs** : `PingType` `IntKey<PingType>` @0x0 (propriété get-only).
- **Post** : `CommandPanel.OnInsufficientResources(InsufficientResourcesSignal)` (`0x183B3F190`),
  `PingButtonVM.StartPerformPing()` (`0x183C85920`).
- **Add** : `UnitSelector.Init(IGameDependenciesProvider, ServiceManager, CursorManager, UIUnitSelectionBox)` (`0x183BECBB0`),
  `UIPingController.Show()` (`0x183C86790`).
- **Rmv** : `UIPingController.Hide(bool)` (`0x183C86B10`).
- **Note** : le HUD peut transformer une insuffisance de ressources en début de
  ping (ex. ping « j'ai besoin de ressources »).

## 6. `SprayStartInputSignal`

- **Champs** : vide.
- **Post** : `UICosmeticAbilities.StartPerformSpray()` (`0x183C80530`).
- **Add** : `UnitSelector.Init(...)` (`0x183BECBB0`).

---

## Réimplémentation (code propre)

```csharp
public readonly struct PointerStartHoverPlayerDeckUnitSignal
{
    public readonly EntityConfig UnitEntityConfig;
    public readonly uint ArmyId;
}
public readonly struct PointerEndHoverPlayerDeckUnitSignal { }
public readonly struct PointerStartHoverUnitDeckSlotSignal
{
    public readonly UnitDeckSlotVM UnitDeckSlotVM;
}
public readonly struct PointerEndHoverUnitDeckSlotSignal { }
public readonly struct PingStartInputSignal { public IntKey<PingType> PingType { get; } }
public readonly struct SprayStartInputSignal { }
```

Câblage type (le sélecteur s'active pour les deux « start input ») :

```csharp
// UnitSelector.Init
_router.AddSignalReceiver<PingStartInputSignal>(OnPingStart);
_router.AddSignalReceiver<SprayStartInputSignal>(OnSprayStart);
```

---

## Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 1 producteur par signal de survol | prouvé | `_signals_map.tsv` |
| `UnitSelector` écoute ping **et** spray | prouvé | `0x183BECBB0` (2 entrées `add`) |
| champs | prouvé | `DiffableCs` |

État : **complet**.

---

## Voir aussi

- [`../../deck_unite/06_ui_edit_deck.md`](../../deck_unite/06_ui_edit_deck.md)
- [`../../cosmetiques/08_emotes_et_sprays.md`](../../cosmetiques/08_emotes_et_sprays.md)
- [`../../ui_menus/services/10_uipopupcontroller_et_dialogues.md`](../../ui_menus/services/10_uipopupcontroller_et_dialogues.md)