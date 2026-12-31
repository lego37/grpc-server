# fonctions/05 — Accessors et signaux d'UI

**Rôle** : prouver le rôle des accessors et les signaux.
**État** : **complet**.

---

## 1. Accessors d'écran (12)

Un accessor est un `MonoBehaviour` **mince** : `SignalRouter` → écran.

| Accessor | Cible |
|---|---|
| `EditDeckBackAccessor` | retour édition de deck |
| `EditDeckButtonAccessor` | bouton édition de deck |
| `EditDeckPracticeAccessor` | pratique |
| `EditDeckScreenAccessor` | écran édition de deck |
| `PracticeVAIButtonAccessor` | VS IA (pratique) |
| `ProvingGroundsButtonAccessor` | bouton Proving Grounds |
| `ProvingGroundsScreenAccessor` | écran PG |
| `ProvingGroundsScreenBackAccessor` | retour PG |
| `RecommendedDeckContainerAccessor` | conteneur de decks recommandés |
| `SelectUnitsScreenAccessor` | écran de sélection d'unités |
| `UIIntelligenceBarAccessor` | barre d'intelligence |
| `UnitOverviewTabAccessor` | onglet d'aperçu d'unité |

```csharp
public sealed class MyAccessor : MonoBehaviour
{
    private SignalRouter _signalRouter;
    public void Open() => _signalRouter.Emit(new MyScreenSignal());
}
```

## 2. Signaux d'UI (8)

| Signal | Contenu |
|---|---|
| `BattlepassFinalRewardSelectedSignal` | — |
| `InvalidKeyBindRequestSignal` | `KeyControlPath` |
| `RefreshPresetDisplaySignal` | `NewPreset` (`GraphicsPreset`) |
| `SelectNextCollectionUnitSignal` | `CurrentUnit`, `IsPrevious` |
| `ShopPreviewElementClickedSignal` | `Model` (`EntitlementModel`) |
| `ShopPreviewItemClickedSignal` | `Model` (`EntitlementModel`) |
| `AllianceProfileVMs` (struct) | `PlayerVMs`, `EnemyVMs` |
| `GameSceneAssetDisplayNamePair` (struct) | `GameSceneAsset`, `MapDisplayName` |

## 3. Chaîne

```text
[interaction UI]
  -> Accessor / Receiver : _signalRouter.Emit(signal)
  -> SignalRouter (LOT-03)
  -> écran / navigation (ui_menus/)
  -> VM.RefreshViewModel()
```

Exemples concrets : `GraphicsPresetSettingModel.RefreshPresetDisplayValue(
RefreshPresetDisplaySignal)` réagit au signal
`RefreshPresetDisplaySignal` ; `ShopMainScreenPreviewElementVM.
SendItemPreviewClickedSignal` émet `ShopPreviewElementClickedSignal`.

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| accessors minces | prouvé | `_uivm_api.txt` |
| signaux | prouvé | champs des structs |
| réaction au signal | prouvé | `RefreshPresetDisplayValue` |

**État** : complet.

---

## 5. Voir aussi

- [`../services/06_enums_interfaces_signaux.md`](../services/06_enums_interfaces_signaux.md)
- [`../../signals/README.md`](../../signals/README.md)