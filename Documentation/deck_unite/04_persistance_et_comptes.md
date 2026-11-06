# 04 — Persistance, compte et partage de deck

**Rôle** : documenter où et comment le deck est sauvegardé, lu, synchronisé avec le compte, et partagé par code hexadécimal. C'est le service qui relie l'écran de deck au disque et au serveur.

---

## 1. `LocalDeckStorage`

```csharp
public class LocalDeckStorage
{
    public Deck SelectedDeck;       // +0x10
    public List<Deck> Decks;        // +0x18

    public static LocalDeckStorage Load();
    public static void Save(LocalDeckStorage storage);
    public void Save();
}
```

`Load()` (`0x183DAC3B0`) — prouvé par IL :

```text
VariableRegister.Instance
  → Variable.Get<object>(...)
  → JsonUtility.FromJson<object>(json)
  → LocalDeckStorage
```

`Save(storage)` / `Save()` (`0x183DAC4B0`) — prouvé par IL :

```text
json = JsonUtility.ToJson(storage, prettyPrint: false)
VariableRegister.Instance.GetVariable("decks").Set(json)
VariableRegister.Write(ConfigUser)
```

**Ce n'est pas un fichier dédié** : le JSON est une valeur du registre de variables, écrite dans le TOML utilisateur.

---

## 2. `VariableRegister` et le TOML

### 2.1 Chaîne

```text
LocalDeckStorage.Save()
  → VariableRegister.Instance
      ├─ _decks : Variable          (champ privé, +0x30)
      ├─ ReaderWriters : ConfigDefault / ConfigUser / ConfigCmdLine
      └─ Write(ConfigUser)
          → RGameLocalUserConfigTomlLoader.Save()
              → gameconfig-localuser.toml
```

`RGameConfigTomlLoaderBase.Save(bool force)` écrit le `TomlTable`. `RGameLocalUserConfigTomlLoader.GetFileLocation()` retourne le chemin du fichier.

### 2.2 Fichier réel

Chemin (Windows) :

```text
%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\gameconfig-localuser.toml
```

Extrait réel :

```toml
# Uncapped client user configuration

[account]
PlayIntroCinematic = false
menuuistates = "{\"States\":[]}"
decks = "{\"SelectedDeck\":{\"_name\":\"SelectedDeck\",\"_units\":[{\"_id\":75},{\"_id\":25},{\"_id\":20},{\"_id\":73},{\"_id\":37},{\"_id\":12},{\"_id\":8},{\"_id\":11}],\"_activeAbilities\":[{\"_id\":9},{\"_id\":1},{\"_id\":0},{\"_id\":0}]},\"Decks\":[{\"_name\":\"\",\"_units\":[{\"_id\":75},{\"_id\":74},{\"_id\":76},{\"_id\":73},{\"_id\":77},{\"_id\":12},{\"_id\":80},{\"_id\":11}],\"_activeAbilities\":[{\"_id\":0},{\"_id\":0},{\"_id\":0},{\"_id\":0}]}]}"
```

- section : `[account]` (l'`IDType` `ConfigUser = 2` de `AccountReaderWriterType`) ;
- clé : `decks` ;
- valeur : **chaîne JSON échappée** (guillemets `\"`).
- ne pas éditer à la main avec un éditeur qui casse l'échappement.

### 2.3 Autres clés utiles

| Clé | Section | Contenu |
|---|---|---|
| `decks` | `[account]` | `LocalDeckStorage` |
| `menuuistates` | `[account]` | `MenuUIState[]` |
| `PlayIntroCinematic` | `[account]` | booléen |
| `HotKeyBindOverride` | `[options]` | JSON des bindings |
| `MasterVolume`, etc. | `[options]` | réglages |

---

## 3. `ClientDeckSelector`

```csharp
public class ClientDeckSelector : IDeckSelector, IDisposable
{
    private LocalDeckStorage _localDeckStorage;          // +0x10
    private AccountService _accountService;              // +0x18
    private IStaticGameDataProvider _staticGameDataProvider; // +0x20
    private Action DeckChanged;                          // +0x28
    private Deck SelectedDeck;                           // +0x30
}
```

### 3.1 Construction

```text
ClientDeckSelector(IMenuDependenciesProvider deps)
  ├─ _localDeckStorage = LocalDeckStorage.Load()
  ├─ _accountService = deps.AccountService
  ├─ _staticGameDataProvider = deps.StaticGameDataProvider
  └─ SelectedDeck = GetSelectedDeck(clientConfig, _localDeckStorage)
```

`deps` fournit aussi `ClientGlobalConfig` (premade decks) et `FeatureToggles`.

### 3.2 `GetSelectedDeck(ClientGlobalConfigDefinition, LocalDeckStorage)` (`0x183CD0190`)

Décodé par IL (`asm_tool dump`), sans inférence :

```text
GetSelectedDeck(clientConfig, localDeckStorage) :
  si localDeckStorage.SelectedDeck != null
     et localDeckStorage.SelectedDeck.IsEmpty == false :
         retourner localDeckStorage.SelectedDeck        // cas normal

  // repli : le deck sélectionné est absent ou vide
  deck = new Deck()
  deck.Name = "SelectedDeck"
  si clientConfig.PremadeDecks != null et clientConfig.PremadeDecks.Length > 0 :
      deck.CopyFromDeck(clientConfig.PremadeDecks[0])
  sinon si localDeckStorage.Decks != null et localDeckStorage.Decks.Count > 0 :
      deck.CopyFromDeck(localDeckStorage.Decks[0])
  // sinon : deck reste vide (8 slots à 0 + 4 capacités à 0), juste nommé

  localDeckStorage.SelectedDeck = deck
  LocalDeckStorage.Save()
  retourner localDeckStorage.SelectedDeck
```

Points prouvés par l'IL :

- le repli n'a lieu que si `SelectedDeck == null` **ou** `SelectedDeck.IsEmpty()` ;
- l'ordre de priorité est **`PremadeDecks[0]` d'abord**, puis **`Decks[0]`** ; un deck vide nommé `"SelectedDeck"` sinon ;
- le résultat est **écrit dans `localDeckStorage.SelectedDeck`** puis **sauvegardé** (`LocalDeckStorage.Save()`), donc le repli est persistant dès la construction de `ClientDeckSelector`.

`IsEmpty` est vrai quand les 8 unités **et** les 4 capacités sont toutes à `_id: 0`.

### 3.3 `SetDeck(Deck deck)` (`0x183CD03A0`)

```text
SelectedDeck.CopyFromDeck(deck)   // copie dans l'instance existante
DeckChanged?.Invoke()
```

Ne remplace **pas** la référence : les autres ViewModels gardent la même instance.

### 3.4 `OnDeckContentsChanged()`

```text
LocalDeckStorage.Save()
DeckChanged?.Invoke()
```

Appelé après une modification de deck (slot, capacité).

---

## 4. Compte et serveur

`AccountService` détient `_deckSelector` (+0x78) et `_localDeckStorage` (+0x90).

| Méthode | Rôle |
|---|---|
| `SaveDeckAtIndex(Deck deck, uint index)` | sauvegarde un deck à un index |
| `SaveDecks(Deck selectedDeck, List<Deck> decks)` | sauvegarde l'ensemble |
| `SaveSelectedDeck()` | sauvegarde le deck courant |

Le format réseau est `CommonPb.Deck` :

```csharp
UnitsFieldNumber = 1;             RepeatedField<uint> units_;
ActiveAbilityGroupsFieldNumber = 2; RepeatedField<uint> activeAbilityGroups_;
EntitlementsFieldNumber = 3;      RepeatedField<Entitlement> entitlements_;
```

Messages associés : `SaveDeckRequest/Response`, `SaveDecksRequest/Response`, `SaveSelectedDeckRequest`, `CurrentDeckRequest/Response`.

> `RemoteDeckStorage` est une classe **vide** : la synchronisation distante passe par `AccountService`/`FrontServerIntegration`, pas par cette classe.
> `IDeckStorage` (namespace `Uncapped.Assets.RGame.Scripts.Decks`) est un **stub sans membre**.

---

## 5. Gestion de decks dans l'UI

### 5.1 `LoadSaveDeckVM` (id `6`)

```csharp
public class LoadSaveDeckVM : ViewModel<LoadSaveDeckModel>,
    IInjectMenuDependencies, ISerializableModelReceiver
{
    internal enum ModeType { Save = 0, Load = 1 }

    [SerializeField] private LoadSaveDeckItemVM[] _deckButtons;       // 8 boutons
    [SerializeField] private ShowUIObject<ModalConfirmVM> _confirmSaveOverwritePrompt;
    [SerializeField] private UIEventConfigList _onDeckSaved;
    [SerializeField] private UIEventConfigList _onDeckLoaded;
    private ModeType _mode;
    private bool _canConfirm;
    private ConfirmError _confirmError;
    // deps : ClientGlobalConfig, FrontServerIntegration, SignalRouter,
    //        IDeckSelector, LocalDeckStorage, StaticGameDataProvider,
    //        AccountService, CustomGameLobbyManager, IUIObjectPool, IMenuFlowController, IAudioManager
}
```

Séquence :

```text
Save :
  AppendCustomDeck() → Save() → DeckSelector.SetDeck(...) → LocalDeckStorage.Save()
  si slot occupé → _confirmSaveOverwritePrompt.Show(pool)
Load :
  OnDeckSelected(index) → OnDeckSelectionConfirmed(index) → DeckSelector.SetDeck(deck)
```

`ReplaceEmptyDeckWithPremadeDeck(index, ref deck)` remplit un slot vide avec un deck premade.

### 5.2 `ImportDeckVM` (id `9`)

```csharp
public class ImportDeckVM : ViewModel<String>
{
    [SerializeField] private DeckVM _deckVM;
    [SerializeField] private TMP_InputField _hexCodeInput;
    private bool _isValidHexString, _isValidDeck, _isDeckEmpty, _isMissingUnitsWhileMatchmaking;
    private Deck _deck;
    public bool CanImport { get; }
    public void UpdateDeck(string hexString);
    public void ImportDeck();
}
```

Le code hexadécimal est produit par `Deck.ToHexString()` et relu par `Deck.LoadFromHexString(string, bool isDebug)`.

### 5.3 `DeckRotationVM` (id `42`)

```csharp
[SerializeField] private DeckVM _previousDeck;
[SerializeField] private DeckVM _newDeck;
private UnitDeckSlotRotationReplacedVM[] _unitsReplaced;
public void UpdateAndContinue();
public void PurchaseMissingUnits();
```

Affiche les unités remplacées lors d'un changement de saison, puis applique le nouveau deck.

### 5.4 `DeckRecommendationVM` (id `154`)

```csharp
[SerializeField] private DeckVM _deckVM;
[SerializeField] private DeckTipVM[] _tipsVM;
public LocalizedString DeckName, PlayStyleTip;
```

Utilise `ClientGlobalConfig.RecommendedDecks`.

---

## 6. Recette : persistance fidèle

### 6.1 Modèle

```csharp
[Serializable] public sealed class DeckStorage {
    public DeckData SelectedDeck;
    public List<DeckData> Decks = new();
}
```

### 6.2 Lecture

```csharp
public static DeckStorage Load(string tomlPath)
{
    var toml = Toml.Parse(File.ReadAllText(tomlPath));
    if (!toml.TryGet("account", "decks", out var raw)) return new DeckStorage();
    return JsonUtility.FromJson<DeckStorage>(raw);
}
```

### 6.3 Écriture

```csharp
public static void Save(string tomlPath, DeckStorage storage)
{
    var toml = Toml.Parse(File.ReadAllText(tomlPath));
    toml.Set("account", "decks", JsonUtility.ToJson(storage, false));
    File.WriteAllText(tomlPath, toml.ToString());
}
```

> En reconstruction, on peut aussi utiliser un fichier JSON dédié ; mais pour **relire un profil retail**, il faut accepter la forme `[account] decks = "<json>"`.

### 6.4 Partage hexadécimal

```csharp
string code = deck.ToHexString();
bool ok = otherDeck.LoadFromHexString(code, isDebug: false);
```

Le format est **entièrement documenté** dans
[`fonctions/03_serialisation_et_hex.md`](fonctions/03_serialisation_et_hex.md) :
`unite0-unite1_..._capacite0-capacite1`, ids en hexadécimal majuscule sans
padding, `-` entre ids, `_` entre les deux sections, slots de fin vides coupés.

Exemple pour le deck réel `[75,25,20,73,37,12,8,11]` / `[9,1,0,0]` :
`4B-19-14-49-25-C-8-B_9-1`.

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| chercher un fichier `decks.json` | il n'existe pas ; tout est dans le TOML `[account] decks` |
| éditer le TOML à la main | risque de casser l'échappement JSON |
| remplacer `SelectedDeck` par une nouvelle instance | les ViewModels gardent l'ancienne ; utiliser `CopyFromDeck` |
| sauvegarder avant `Deck.Changed` | la sauvegarde peut précéder la modification |
| utiliser `_accountService.SaveDecks` pour le local | le local passe par `LocalDeckStorage` |
| confondre JSON local et protobuf réseau | structures différentes |
| compter sur `RemoteDeckStorage` | classe vide |
| lire `IDeckStorage` | stub |

---

## 8. Voir aussi

- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Sélection : [05_selection_et_validation.md](05_selection_et_validation.md)
- Écran : [06_ui_edit_deck.md](06_ui_edit_deck.md)
- Réseau : [`../reseau_et_steam/04_contrats_front.md`](../reseau_et_steam/04_contrats_front.md)