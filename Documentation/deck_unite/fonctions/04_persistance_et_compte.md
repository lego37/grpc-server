# 04 — Persistance et compte

**Rôle de la fiche** : décrire le comportement exact de `LocalDeckStorage`,
`ClientDeckSelector` et des méthodes `AccountService` liées au deck, avec une
réimplémentation propre. Le format de sérialisation est dans
[03](03_serialisation_et_hex.md) ; le TOML est détaillé dans
`../04_persistance_et_comptes.md`.

---

## 1. `LocalDeckStorage`

```csharp
public class LocalDeckStorage
{
    public Deck SelectedDeck;        // +0x10
    public List<Deck> Decks;         // +0x18

    public static LocalDeckStorage Load();              // 0x183DAC3B0
    public static void Save(LocalDeckStorage storage);  // 0x183DAC4B0
    public void Save();                                 // instance
}
```

### 1.1 `Load()` — VA `0x183DAC3B0`

**Algorithme prouvé** :

```text
register = VariableRegister.Instance
variable = register._decks                    // champ à +0x30
json     = variable.Get<string>()             // 0x1812790D0
storage  = JsonUtility.FromJson<LocalDeckStorage>(json)   // 0x1814C41F0
si storage == null :
    storage = new LocalDeckStorage()
    storage.Decks = new List<Deck>()
retourner storage
```

**Code propre** :

```csharp
public static LocalDeckStorage Load()
{
    string json = VariableRegister.Instance.DecksVariable.GetString();
    if (string.IsNullOrEmpty(json)) return NewEmpty();

    var storage = JsonUtility.FromJson<LocalDeckStorage>(json);
    return storage ?? NewEmpty();
}

private static LocalDeckStorage NewEmpty() => new()
{
    SelectedDeck = null,
    Decks = new List<Deck>()
};
```

> Le JSON réel est `{"SelectedDeck": {...}, "Decks": [...]}` (voir
> `../04_persistance_et_comptes.md` §2.2).

### 1.2 `Save(LocalDeckStorage)` — VA `0x183DAC4B0`

**Algorithme prouvé** :

```text
json = JsonUtility.ToJson(storage, prettyPrint: false)   // 0x185119630
VariableRegister.Instance._decks.Set(json)
VariableRegister.Write(ConfigUser)                        // TOML [account]
```

**Code propre** :

```csharp
public static void Save(LocalDeckStorage storage)
{
    string json = JsonUtility.ToJson(storage, false);
    var register = VariableRegister.Instance;
    register.DecksVariable.Set(json);
    register.Write(VariableRegister.ConfigUser);   // écrit gameconfig-localuser.toml
}
```

### 1.3 `Save()` (instance)

```csharp
public void Save() => Save(this);
```

**Pièges** :

- ne **pas** écrire un fichier dédié : le jeu utilise `VariableRegister` ;
- `prettyPrint: false` : le JSON doit rester compact pour tenir sur une ligne TOML ;
- le TOML échappe les guillemets (`\"`) : ne pas éditer à la main sans précaution.

---

## 2. `ClientDeckSelector`

```csharp
public class ClientDeckSelector : IDeckSelector, IDisposable
{
    private LocalDeckStorage _localDeckStorage;                 // +0x10
    private AccountService _accountService;                     // +0x18
    private IStaticGameDataProvider _staticGameDataProvider;    // +0x20
    private Action DeckChanged;                                 // +0x28
    private Deck SelectedDeck;                                  // +0x30
}
```

### 2.1 Constructeur — VA `0x183CCFC10`

**Algorithme prouvé** :

```text
_localDeckStorage       = LocalDeckStorage.Load()
_accountService         = deps.AccountService
_staticGameDataProvider = deps.StaticGameDataProvider
_accountService.FeatureFlagsChanged += OnFeatureFlagsUpdated   // Action<ValueTuple<ulong,ulong>>
SelectedDeck            = GetSelectedDeck(deps.ClientGlobalConfig, _localDeckStorage)
SelectedDeck.Changed   += OnDeckContentsChanged
```

**Code propre** :

```csharp
public ClientDeckSelector(IMenuDependenciesProvider deps)
{
    _localDeckStorage = LocalDeckStorage.Load();
    _accountService = deps.AccountService;
    _staticGameDataProvider = deps.StaticGameDataProvider;

    _accountService.FeatureFlagsChanged += OnFeatureFlagsUpdated;

    SelectedDeck = GetSelectedDeck(deps.ClientGlobalConfig, _localDeckStorage);
    SelectedDeck.Changed += OnDeckContentsChanged;
}
```

### 2.2 `GetSelectedDeck(ClientGlobalConfigDefinition, LocalDeckStorage)` — VA `0x183CD0190`

**Prouvé par IL** (voir `../04_persistance_et_comptes.md` §3.2) :

```text
si storage.SelectedDeck != null et !storage.SelectedDeck.IsEmpty :
    retourner storage.SelectedDeck
sinon :
    deck = new Deck { Name = "SelectedDeck" }
    si clientConfig.PremadeDecks.Length > 0   : deck.CopyFromDeck(PremadeDecks[0])
    sinon si storage.Decks.Count > 0          : deck.CopyFromDeck(storage.Decks[0])
    storage.SelectedDeck = deck
    LocalDeckStorage.Save(storage)
    retourner storage.SelectedDeck
```

**Code propre** :

```csharp
private static Deck GetSelectedDeck(ClientGlobalConfigDefinition cfg,
                                    LocalDeckStorage storage)
{
    if (storage.SelectedDeck is { IsEmpty: false })
        return storage.SelectedDeck;

    var deck = new Deck { Name = "SelectedDeck" };

    if (cfg.PremadeDecks is { Length: > 0 })
        deck.CopyFromDeck(cfg.PremadeDecks[0]);
    else if (storage.Decks is { Count: > 0 })
        deck.CopyFromDeck(storage.Decks[0]);

    storage.SelectedDeck = deck;
    LocalDeckStorage.Save(storage);
    return storage.SelectedDeck;
}
```

### 2.3 `SetDeck(Deck)` — VA `0x183CD03A0`

**Prouvé** : `SelectedDeck.CopyFromDeck(deck)` puis `DeckChanged?.Invoke()`.

```csharp
public void SetDeck(Deck deck)
{
    SelectedDeck.CopyFromDeck(deck);   // ne remplace jamais l'instance
    DeckChanged?.Invoke();
}
```

> `CopyFromDeck` lève déjà `SelectedDeck.Changed`, ce qui déclenche
> `OnDeckContentsChanged` (sauvegarde). `SetDeck` lève en plus `DeckChanged`
> pour les ViewModels d'écran.

### 2.4 `OnDeckContentsChanged()` — VA `0x183CD03E0`

```text
LocalDeckStorage.Save(_localDeckStorage)
DeckChanged?.Invoke()
```

```csharp
private void OnDeckContentsChanged()
{
    LocalDeckStorage.Save(_localDeckStorage);
    DeckChanged?.Invoke();
}
```

### 2.5 Commandes de debug

| Méthode | VA | Comportement |
|---|---:|---|
| `CommandCopyDeck(CommandArg[])` | `0x183CD0420` | `GUIUtility.systemCopyBuffer = ToHexString()` |
| `CommandLoadDeck(CommandArg[])` | `0x183CD04C0` | `LoadFromHexString(arg, isDebug)` |
| `ClearSavedDecks(CommandArg[])` | `0x183CD0500` | vide `Decks`, sauvegarde locale, puis `AccountService.SaveDecks` |
| `SaveDecks(CommandArg[])` | `0x183CD05A0` | `AccountService.SaveDecks(SelectedDeck, Decks)` |

```csharp
private void CommandCopyDeck(CommandArg[] args)
    => GUIUtility.systemCopyBuffer = SelectedDeck.ToHexString();

private void CommandLoadDeck(CommandArg[] args)
    => SelectedDeck.LoadFromHexString(args[0].Text, isDebug: true);

private void ClearSavedDecks(CommandArg[] args)
{
    _localDeckStorage.Decks.Clear();
    LocalDeckStorage.Save(_localDeckStorage);
    _accountService.SaveDecks(SelectedDeck, _localDeckStorage.Decks);
}
```

### 2.6 `OnFeatureFlagsUpdated(ValueTuple<ulong,ulong>)`

**Rôle** : invalider le cache d'unités débloquées du deck quand les flags de
compte changent.

```csharp
private void OnFeatureFlagsUpdated((ulong, ulong) flags)
{
    SelectedDeck?.InvalidateSelectableAbilityCache();
    DeckChanged?.Invoke();
}
```

> Le corps exact n'est pas lisible ligne à ligne ; le contrat (invalidation +
> notification) est celui observé dans les appels. Marqué **contrat**.

---

## 3. `AccountService`

```csharp
public void SaveDeckAtIndex(Deck deck, uint index);    // 0x183E2DE40
public void SaveSelectedDeck();                        // 0x183E2E040
public void SaveDecks(Deck selectedDeck, List<Deck> decks); // 0x183E2E260
```

### 3.1 `SaveDeckAtIndex` — VA `0x183E2DE40`

```text
proto = deck.ToProtoRuntime(staticData, account, cosmetics, ...)   // 0x183CD4180
request = new SaveDeckRequest { Deck = proto, Index = index }
FrontServerConsumer.Send(request)
```

### 3.2 `SaveSelectedDeck` — VA `0x183E2E040`

```text
proto = _deckSelector.SelectedDeck.ToProtoRuntime(...)
request = new SaveSelectedDeckRequest { Deck = proto }
FrontServerConsumer.Send(request)
```

### 3.3 `SaveDecks` — VA `0x183E2E260`

Délègue à `SaveDecks(selectedDeck, decks, staticData, account, cosmetics)`
(`0x183E3D560`), qui construit `SaveDecksRequest` avec les protos de tous les
decks.

**Code propre** :

```csharp
public void SaveDeckAtIndex(Deck deck, uint index)
{
    var request = new SaveDeckRequest
    {
        Deck = deck.ToProtoRuntime(_staticData, this, _cosmetics, true),
        Index = index
    };
    _front.Send(request);
}

public void SaveSelectedDeck()
{
    var request = new SaveSelectedDeckRequest
    {
        Deck = _deckSelector.SelectedDeck.ToProtoRuntime(_staticData, this, _cosmetics, true)
    };
    _front.Send(request);
}
```

> `SaveDecksRequest` n'est pas nécessaire pour une reconstruction locale ;
> `LocalDeckStorage` suffit si le backend n'est pas disponible.

---

## 4. Persistance complète : code propre autonome

```csharp
[Serializable]
public sealed class DeckStorageDto
{
    public DeckDto SelectedDeck;
    public List<DeckDto> Decks = new();
}

[Serializable]
public sealed class DeckDto
{
    public string _name = "";
    public UnitRef[] _units = new UnitRef[8];
    public AbilityRef[] _activeAbilities = new AbilityRef[4];
}

[Serializable] public struct UnitRef { public uint _id; }
[Serializable] public struct AbilityRef { public uint _id; }

public static class DeckPersistence
{
    public static DeckStorageDto Load(string tomlPath)
    {
        var doc = Toml.Parse(File.ReadAllText(tomlPath));
        if (!doc.TryGet("account", "decks", out var raw)) return new DeckStorageDto();
        return JsonUtility.FromJson<DeckStorageDto>(raw) ?? new DeckStorageDto();
    }

    public static void Save(string tomlPath, DeckStorageDto dto)
    {
        var doc = Toml.Parse(File.ReadAllText(tomlPath));
        doc.Set("account", "decks", JsonUtility.ToJson(dto, false));
        File.WriteAllText(tomlPath, doc.ToString());
    }
}
```

> Pour **relire un profil retail**, il faut accepter la forme
> `[account] decks = "<json>"` ; le reste (nom de fichier, emplacement) est
> décrit dans `../04_persistance_et_comptes.md`.

---

## 5. Pièges

| Piège | Réalité |
|---|---|
| écrire un `decks.json` | tout est dans `[account] decks` du TOML |
| remplacer `SelectedDeck` | `CopyFromDeck` uniquement |
| sauvegarder avant `Changed` | l'ordre est mutation → `Changed` → `Save` |
| oublier `Decks = new List<Deck>()` au chargement | `NullReferenceException` |
| éditer le TOML à la main | l'échappement JSON casse |
| confondre JSON local et protobuf réseau | structures différentes |
| compter sur `RemoteDeckStorage` | classe vide ; la synchro passe par `AccountService` |

## 6. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183DAC3B0 0x183DAC4B0 0x183CCFC10 0x183CD03A0 0x183CD03E0
python -u il2cpp_disasm.py 0x183E2DE40 0x183E2E040 0x183E2E260
```

Attendu : `VariableRegister.Instance` + `JsonUtility` pour le local ; `ToProtoRuntime`
+ `FrontServerConsumer` pour le réseau.

Voir aussi : [03](03_serialisation_et_hex.md), [05](05_chargement_assets.md),
`../04_persistance_et_comptes.md`.