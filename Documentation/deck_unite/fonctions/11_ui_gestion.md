# 11 — Gestion de decks (sauvegarde, chargement, import, rotation)

**Rôle de la fiche** : décrire `LoadSaveDeckVM`, `ImportDeckVM`,
`DeckRotationVM` et `DeckRecommendationVM` : sauvegarder/charger un deck,
importer un code hexadécimal, gérer une rotation de saison, afficher un deck
recommandé.

Preuves : `0x183CE1330`, `0x183CE18B0`, `0x183CE1E60`, `0x183CE1F00`,
`0x183CE1F30`, `0x183CE20E0`, `0x183CE2350`, `0x183CE2640`, `0x183CE2A00`,
`0x183CE2C80`, `0x183CE2ED0`, `0x183CE2FC0`, `0x183CDF1F0`, `0x183CDF400`,
`0x183CDF520`, `0x183CDF860`, `0x183CDF8C0`, `0x183CDF9B0`, `0x183CE34C0`,
`0x183CE3B60`, `0x183CE3BC0`, `0x183CDB780`.

---

## 1. `LoadSaveDeckVM` (id `6`)

```csharp
public class LoadSaveDeckVM : ViewModel<LoadSaveDeckModel>,
    IInjectMenuDependencies, ISerializableModelReceiver
{
    internal enum ModeType { Save = 0, Load = 1 }

    [SerializeField] private LoadSaveDeckItemVM[] _deckButtons;            // 8
    [SerializeField] private ShowUIObject<ModalConfirmVM> _confirmSaveOverwritePrompt;
    [SerializeField] private UIEventConfigList _onDeckSaved;
    [SerializeField] private UIEventConfigList _onDeckLoaded;
    private ModeType _mode;
    private bool _canConfirm;
    private ConfirmError _confirmError;
    private ClientGlobalConfigDefinition _clientGlobalConfig;
    private FrontServerIntegration _frontServerIntegration;
    private SignalRouter _signalRouter;
    private IDeckSelector _deckSelector;
    private LocalDeckStorage _localDeckStorage;
    private IStaticGameDataProvider _staticGameDataProvider;
    private AccountService _accountService;
    private IUIObjectPool _pool;
    private IMenuFlowController _menuFlowController;
}
```

### 1.1 Modèle

```csharp
public sealed class LoadSaveDeckModel
{
    public ModeType Mode { get; set; }
    public int SelectedDeckIndex { get; set; }
    public LoadSaveDeckModel(ModeType mode);
}
```

### 1.2 `Initialize()` — VA `0x183CE1330`

```text
_signalRouter.Subscribe<MatchmakingStatusSignal>(OnMatchmakingStatusChanged)
_deckButtons[i].Selected     += OnDeckSelected          // Action<int>
_deckButtons[i].Confirmed    += OnDeckSelectionConfirmed // Action<int>
InitializeBindings(false)
```

```csharp
public void Initialize()
{
    _signalRouter.Subscribe<MatchmakingStatusSignal>(OnMatchmakingStatusChanged);

    for (int i = 0; i < _deckButtons.Length; i++)
    {
        int index = i;
        _deckButtons[i].Selected += _ => OnDeckSelected(index);
        _deckButtons[i].Confirmed += _ => OnDeckSelectionConfirmed(index);
    }

    InitializeBindings(false);
}
```

`Release()` (`0x183CE18B0`) désabonne tout puis appelle `base.Release()`.

### 1.3 `UpdateModel(ISerializableModel)` — VA `0x183CE1E60`

```csharp
public void UpdateModel(ISerializableModel model)
{
    Model = (LoadSaveDeckModel)model;
    _mode = Model.Mode;
}
```

### 1.4 `OnDeckSelected(int)` — VA `0x183CE1F30`

```csharp
private void OnDeckSelected(int index)
{
    Model.SelectedDeckIndex = index;
    UpdateCanConfirm();
}
```

### 1.5 `OnDeckSelectionConfirmed(int)` — VA `0x183CE1F00`

```text
OnDeckSelected(index)
ConfirmPressed()
```

### 1.6 `ConfirmPressed()` — VA `0x183CE20E0`

**Algorithme prouvé** :

```text
si Mode == Save :
    si le slot sélectionné est occupé :
        _confirmSaveOverwritePrompt.Show(_pool)   // demander confirmation
    sinon : Save()
sinon (Load) :
    Load()
```

```csharp
private void ConfirmPressed()
{
    if (_mode == ModeType.Save && !IsSlotEmpty(Model.SelectedDeckIndex))
    {
        _confirmSaveOverwritePrompt.Show(_pool);
        return;
    }

    if (_mode == ModeType.Save) Save();
    else Load();
}
```

### 1.7 `Load()` — VA `0x183CE2350`

**Algorithme prouvé** :

```text
deck = _localDeckStorage.Decks[Model.SelectedDeckIndex]
_deckSelector.SelectedDeck.CopyFromDeck(deck)
deck.AutoAssignAbilities(staticData, account)     // 0x183CD28B0
Trigger(_onDeckLoaded, UIEventContextData)        // 0x183C7F720
_menuFlowController.CloseCurrentPopup()
```

```csharp
private void Load()
{
    var deck = _localDeckStorage.Decks[Model.SelectedDeckIndex];
    _deckSelector.SelectedDeck.CopyFromDeck(deck);
    _deckSelector.SelectedDeck.AutoAssignAbilities(
        _staticGameDataProvider.StaticGameData, _accountService);
    _signalRouter.Publish(new UIEventContextData("DeckLoaded"));
    _menuFlowController.CloseCurrentPopup();
}
```

### 1.8 `Save()` — VA `0x183CE2640`

**Algorithme prouvé** :

```text
deck = AppendCustomDeck()                     // 0x183CE2FC0 si le slot est vide
deck.CopyFromDeck(_deckSelector.SelectedDeck)
_localDeckStorage.Decks[index] = deck
VariableRegister.Instance...ToJson(...)       // 0x185119630
LocalDeckStorage.Save(_localDeckStorage)      // 0x183DAC4B0
_accountService.SaveDeckAtIndex(deck, index)  // 0x183E2DE40
Trigger(_onDeckSaved, ...)                    // 0x183C7F720
close popup
```

```csharp
private void Save()
{
    int index = Model.SelectedDeckIndex;
    var deck = _localDeckStorage.Decks[index] ?? AppendCustomDeck(index);

    deck.CopyFromDeck(_deckSelector.SelectedDeck);
    _localDeckStorage.Decks[index] = deck;

    LocalDeckStorage.Save(_localDeckStorage);
    _accountService.SaveDeckAtIndex(deck, (uint)index);

    _signalRouter.Publish(new UIEventContextData("DeckSaved"));
    _menuFlowController.CloseCurrentPopup();
}
```

### 1.9 `AppendCustomDeck()` — VA `0x183CE2FC0`

**Rôle** : créer un deck nommé `"Custom Deck N"` (N = index + 1) quand on
sauvegarde dans un slot vide.

```csharp
private Deck AppendCustomDeck(int index)
{
    var deck = new Deck { Name = "Custom Deck " + (index + 1) };
    _localDeckStorage.Decks[index] = deck;
    return deck;
}
```

### 1.10 `RefreshViewModel()` — VA `0x183CE2A00`

Construit un `LoadSaveDeckItemModel` par slot :

```csharp
public override void RefreshViewModel()
{
    for (int i = 0; i < _deckButtons.Length; i++)
        _deckButtons[i].Model = new LoadSaveDeckItemModel(
            _localDeckStorage.Decks[i], i, _mode, i == Model.SelectedDeckIndex);

    UpdateCanConfirm();
}
```

### 1.11 `UpdateCanConfirm()` — VA `0x183CE2C80`

L'enum réel (`ConfirmError.cs`) est :

```csharp
public enum ConfirmError
{
    None = 0,
    MissingUnitsWhileMatchmaking = 1,
    MissingUnitsWhileInParty = 2,
    MissingUnitsWhileInCustomGame = 3,
}
```

```text
si Mode == Save :
    CanConfirm = !SelectedDeck.IsEmpty
    ConfirmError = None
sinon (Load) :
    CanConfirm = DeckUtil.IsValid(deck, data, account)   // 0x183DAA480
    si CanConfirm : ConfirmError = None
    sinon : ConfirmError = MissingUnitsWhileMatchmaking / InParty / InCustomGame
            selon le contexte serveur (FrontServerIntegration)
```

```csharp
private void UpdateCanConfirm()
{
    if (_mode == ModeType.Save)
    {
        CanConfirm = !_deckSelector.SelectedDeck.IsEmpty;
        ConfirmError = ConfirmError.None;
    }
    else
    {
        bool valid = DeckUtil.IsValid(
            _localDeckStorage.Decks[Model.SelectedDeckIndex],
            _staticGameDataProvider.StaticGameData, _accountService);

        CanConfirm = valid;

        if (valid) ConfirmError = ConfirmError.None;
        else if (_frontServerIntegration.IsInMatchmaking)
            ConfirmError = ConfirmError.MissingUnitsWhileMatchmaking;
        else if (_frontServerIntegration.IsInParty)
            ConfirmError = ConfirmError.MissingUnitsWhileInParty;
        else if (_frontServerIntegration.IsInCustomGameLobby)
            ConfirmError = ConfirmError.MissingUnitsWhileInCustomGame;
        else ConfirmError = ConfirmError.None;
    }
}
```

### 1.12 `ReplaceEmptyDeckWithPremadeDeck(int, ref Deck)` — VA `0x183CE2ED0`

**Rôle** : si le deck du slot est vide, le remplacer par un premade
(`ClientGlobalConfig.PremadeDecks[index]`, sinon le premier).

```csharp
private void ReplaceEmptyDeckWithPremadeDeck(int index, ref Deck deck)
{
    if (!DeckUtil.IsEmpty(deck)) return;
    if (_clientGlobalConfig.PremadeDecks is not { Length: > 0 }) return;

    deck = _clientGlobalConfig.PremadeDecks[
        Math.Min(index, _clientGlobalConfig.PremadeDecks.Length - 1)];
}
```

---

## 2. `ImportDeckVM` (id `9`)

```csharp
public class ImportDeckVM : ViewModel<string>
{
    [SerializeField] private DeckVM _deckVM;
    [SerializeField] private TMP_InputField _hexCodeInput;

    private bool _isValidHexString;
    private bool _isValidDeck;
    private bool _isDeckEmpty;
    private bool _isMissingUnitsWhileMatchmaking;
    private Deck _deck;

    public bool CanImport { get; }
    public void UpdateDeck(string hexString);
    public void ImportDeck();
}
```

### 2.1 `Initialize()` — VA `0x183CDF1F0`

```text
_signalRouter.Subscribe<MatchmakingStatusSignal>(OnMatchmakingStatusChanged)
_hexCodeInput.SetText("")
_hexCodeInput.characterLimit = DeckSize * 12 (>= 96)
InitializeBindings(false)
```

```csharp
public void Initialize()
{
    _signalRouter.Subscribe<MatchmakingStatusSignal>(OnMatchmakingStatusChanged);
    _hexCodeInput.SetTextWithoutNotify("");
    _hexCodeInput.characterLimit = 96;
    InitializeBindings(false);
}
```

### 2.2 `RefreshViewModel()` — VA `0x183CDF520`

**Algorithme prouvé** :

```text
okHex = _deck.LoadFromHexString(_hexCodeInput.text, isDebug:false)  // 0x183CD4D70
IsValidHexString = okHex
si !okHex : CanImport = false ; return

IsValidDeck = (tous les slots ValidateSlot) et (GetNumActiveAbilities > 0)
IsDeckEmpty = DeckUtil.IsEmpty(_deck)
CanImport = IsValidHexString && IsValidDeck && !IsDeckEmpty
UpdateMatchmaking()
```

```csharp
public override void RefreshViewModel()
{
    IsValidHexString = _deck.LoadFromHexString(_hexCodeInput.text, false);
    if (!IsValidHexString) { CanImport = false; return; }

    bool slotsValid = true;
    for (int i = 0; i < Deck.DeckSize; i++)
        slotsValid &= _deck.ValidateSlot(
            i, _staticData.StaticGameData, _accountService);

    IsValidDeck = slotsValid && _deck.ActiveAbilities.Any(a => a.Id != 0);
    IsDeckEmpty = DeckUtil.IsEmpty(_deck);
    CanImport = IsValidHexString && IsValidDeck && !IsDeckEmpty;

    UpdateMatchmaking();
}
```

### 2.3 `UpdateDeck(string)` — VA `0x183CDF860`

```csharp
public void UpdateDeck(string hexString)
{
    _hexCodeInput.SetTextWithoutNotify(hexString);
    RefreshViewModel();
}
```

### 2.4 `ImportDeck()` — VA `0x183CDF8C0`

```text
si !CanImport : return
_deckSelector.SelectedDeck.CopyFromDeck(_deck)      // 0x183CD19C0
_deckSelector.SelectedDeck.AutoAssignAbilities(...) // 0x183CD28B0
close popup
```

```csharp
public void ImportDeck()
{
    if (!CanImport) return;
    _deckSelector.SelectedDeck.CopyFromDeck(_deck);
    _deckSelector.SelectedDeck.AutoAssignAbilities(
        _staticData.StaticGameData, _accountService);
    _menuFlowController.CloseCurrentPopup();
}
```

### 2.5 `UpdateMatchmaking()` — VA `0x183CDF9B0`

**Rôle** : en matchmaking, on ne peut pas importer un deck incomplet.

```text
IsMissingUnitsWhileMatchmaking = en matchmaking && !DeckUtil.IsFull(_deck)
CanImport = CanImport && !IsMissingUnitsWhileMatchmaking
```

```csharp
private void UpdateMatchmaking()
{
    IsMissingUnitsWhileMatchmaking =
        _matchmaking.IsInQueueOrGame && !DeckUtil.IsFull(_deck);

    if (IsMissingUnitsWhileMatchmaking) CanImport = false;
}
```

---

## 3. `DeckRotationVM` (id `42`)

```csharp
public class DeckRotationVM : ViewModel<DeckRotationModel>
{
    [SerializeField] private DeckVM _previousDeck;   // deck tel qu'il était
    [SerializeField] private DeckVM _newDeck;        // deck après rotation
    private DeckRotationUnitReplacedItemModel[] _unitsReplaced;
}
```

### 3.1 `Initialize()` — VA `0x183CE34C0`

**Algorithme prouvé** :

```text
InitializeBindings(false)
_previousDeck.Deck = new Deck()
_previousDeck.Deck.CopyFromDeck(_deckSelector.SelectedDeck)
pour chaque slot i :
    unit = _deckSelector.SelectedDeck.Units[i]
    si unit vide : continuer
    flags = staticData.GetUnitUnlockedFlags(unit)          // 0x183E2E320
    si unit encore débloquée et valide : continuer
    replacement = première unité de GetValidUnitsForSlot(i) // 0x183CD3AA0
    si replacement trouvée :
        _unitsReplaced.Add(new DeckRotationUnitReplacedItemModel(ancienne, nouvelle))
        _newDeck.Deck.UpdateUnitSlot(i, replacement)
    sinon :
        _newDeck.Deck.ResetUnitSlot(i)
```

```csharp
public void Initialize()
{
    InitializeBindings(false);

    _previousDeck.Deck = new Deck();
    _previousDeck.Deck.CopyFromDeck(_deckSelector.SelectedDeck);

    for (int i = 0; i < Deck.DeckSize; i++)
    {
        var unit = _deckSelector.SelectedDeck.Units[i];
        if (unit.Id == 0) continue;
        if (IsStillUsable(unit)) continue;

        var replacement = _deckSelector.SelectedDeck
            .GetValidUnitsForSlot(i, _staticData.StaticGameData, _accountService)
            .FirstOrDefault();

        if (replacement != null)
        {
            _unitsReplaced.Add(new DeckRotationUnitReplacedItemModel(
                unit, replacement.UnitType));
            _newDeck.Deck.UpdateUnitSlot(i, replacement.UnitType);
        }
        else _newDeck.Deck.ResetUnitSlot(i);
    }
}
```

### 3.2 `UpdateAndContinue()` — VA `0x183CE3BC0`

```text
_deckSelector.SelectedDeck.CopyFromDeck(_newDeck.Deck)
close popup
```

```csharp
public void UpdateAndContinue()
{
    _deckSelector.SelectedDeck.CopyFromDeck(_newDeck.Deck);
    _menuFlowController.CloseCurrentPopup();
}
```

### 3.3 `PurchaseMissingUnits()` — VA `0x183CE3B60`

Ouvre le flux d'achat (`PurchaseUnitVM`) pour les unités remplacées qui ne sont
pas débloquées.

```csharp
public void PurchaseMissingUnits()
{
    foreach (var replaced in _unitsReplaced)
        if (!_accountService.IsUnitUnlocked(replaced.NewUnit))
            _menuFlowController.TravelToScreen(new UILinkWithModel
            {
                PrefabKey = 88, // PurchaseUnitVM
                Model = new PurchaseUnitModel(replaced.NewUnit)
            });
}
```

---

## 4. `DeckRecommendationVM` (id `154`)

```csharp
public class DeckRecommendationVM : ViewModel<DeckRecommendationModel>
{
    [SerializeField] private DeckVM _deckVM;
    [SerializeField] private DeckTipVM[] _tipsVM;
    public LocalizedString DeckName { get; private set; }
    public LocalizedString PlayStyleTip { get; private set; }
}
```

### 4.1 `RefreshViewModel()` — VA `0x183CDB780`

**Rôle** : lire un deck recommandé dans
`ClientGlobalConfigDefinition.RecommendedDecks` et alimenter `DeckVM`, `DeckName`
et `PlayStyleTip`.

```csharp
public override void RefreshViewModel()
{
    var rec = _clientConfig.RecommendedDecks[Model.Index];
    _deckVM.Model = rec.Deck;
    DeckName = rec.Name;
    PlayStyleTip = rec.PlayStyleTip;

    for (int i = 0; i < _tipsVM.Length && i < rec.Tips.Length; i++)
        _tipsVM[i].Model = rec.Tips[i];
}
```

### 4.2 `CreateMockModel(IMenuDependenciesProvider)` — VA `0x183CDBA80`

Construit un modèle de démonstration (éditeur / preview) à partir des
`RecommendedDecks`.

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| sauvegarder dans un slot vide | créer d'abord un `Deck` (`AppendCustomDeck`) |
| charger sans `AutoAssignAbilities` | capacités incohérentes |
| importer un deck vide | `CanImport` doit être faux |
| importer en matchmaking | `IsMissingUnitsWhileMatchmaking` |
| rotation : garder une unité verrouillée | la remplacer via `GetValidUnitsForSlot` |
| oublier `LocalDeckStorage.Save` | la sauvegarde n'est pas persistée |
| oublier `AccountService.SaveDeckAtIndex` | pas de synchro serveur |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183CE2350 0x183CE2640 0x183CE2A00 0x183CE2C80
python -u il2cpp_disasm.py 0x183CDF520 0x183CDF8C0 0x183CDF9B0
python -u il2cpp_disasm.py 0x183CE34C0 0x183CE3BC0 0x183CDB780
```

Voir aussi : [03](03_serialisation_et_hex.md) (format hex),
[04](04_persistance_et_compte.md) (TOML), `../04_persistance_et_comptes.md`.