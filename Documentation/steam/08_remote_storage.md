# 08 — Remote storage (Steam Cloud)

**Rôle** : documenter `UncappedSteamRemoteStorageSync` : fichiers synchronisés,
format, quotas, sauvegarde/restauration, et le fichier `TailoredUXTracking`.

Preuves : `UncappedSteamRemoteStorageSync.cs`, `TailoredUXTracking.cs`,
`SteamRemoteStorageError.cs`, désassemblage `InitializeAll` `0x183E92110`,
`EvaluateIsCloudEnabled` `0x183E92B20`, `ValidateQuotaUsages` `0x183E92560`,
`TryGetQuotaBytes` `0x183E92A20`.

---

## 1. Types

```csharp
public static class UncappedSteamRemoteStorageSync
{
    public const uint ProductionMaxStorageFileCount = 10;
    public const ulong ProductionMaxStorageQuota = 1000000;   // 1 000 000 octets
    public static SteamRemoteStorageError InitializationError;
    private const uint BytesErrorBuffer = 500;
    private static readonly string BackupRemoteSyncRoot;
    private static readonly SteamRemoteFile<TailoredUXTracking, SerializedData> TailoredUXTrackingFile;
    public static readonly ISteamRemoteFile[] AllRemoteFiles;
    public static bool ShowJsonInLogOutput;
}
```

```csharp
public class SteamRemoteFile<TFileAccess, TSerializedData> : ISteamRemoteFile
{
    public string Id { get; }
    public string DebugName { get; }
    public DateTime LastEdit { get; }
    public bool HasChanges { get; }
    public TFileAccess DataAccess { get; }
    public event Action Changed;
    public event Action WrittenToSteam;

    public void Initialize();
    public bool Read(bool onlyAcceptIfNewer = true);
    public bool ReadJsonText(out string jsonText);
    public bool Write(bool onlyWriteIfDirty = true);
    public void MarkAsChanged();
    public void Reset();
}
```

`FileStorage` : `Id`, `LastEditDateTime`, `Data`.

---

## 2. `InitializeAll` — VA `0x183E92110`

```text
InitializeAll():
    pour chaque fichier de AllRemoteFiles:
        fichier.Initialize()
    InitializationError = ValidateQuotaUsages()
    if InitializationError == Ok:
        Log("[UncappedSteamRemoteStorageSync] Storage usage validation complete, usages within valid range")
    else:
        LogError(...)
        ResetAll()
        VariableRegister.get_Instance()...   // signale l'erreur
```

- `ValidateQuotaUsages` est appelé **une fois** au démarrage ;
- en cas d'erreur, `ResetAll()` vide les fichiers ;
- `ShowJsonInLogOutput` permet de journaliser le JSON (debug).

---

## 3. `EvaluateIsCloudEnabled` — VA `0x183E92B20`

```text
EvaluateIsCloudEnabled():
    account = SteamRemoteStorage.IsCloudEnabledForAccount()
    app     = SteamRemoteStorage.IsCloudEnabledForApp()
    if !account:
        LogWarning("[UncappedSteamRemoteStorageSync: Warning] SteamRemoteStorage does not have cloud enabled for this account ...")
    if !app:
        LogWarning("... Steam does not have cloud enabled for this app ...")
    return account && app
```

Preuve : appels `0x180A734F0` (`get_IsCloudEnabledForAccount`) et
`0x180A73590` (`get_IsCloudEnabledForApp`).

---

## 4. `ValidateQuotaUsages` — VA `0x183E92560`

```text
ValidateQuotaUsages():
    if AllRemoteFiles.Length > ProductionMaxStorageFileCount (10):
        LogError("[{0}] Too many files in storage sync (max {1} - count {2})")
        return MaxFilesInStorage

    if !TryCalculateQuotaBytesRemaining(out remaining):
        return Uninitialized

    if remaining < BytesErrorBuffer (500):
        LogError("[{0}] Remote file storage is using too close to the production quota ({1} bytes remaining)")
        return InsufficientStorage

    return Ok
```

`SteamRemoteStorageError` :

```csharp
enum SteamRemoteStorageError
{
    Ok = 0,
    Uninitialized = 1,
    MaxFilesInStorage = 2,
    InsufficientStorage = 3,
}
```

---

## 5. `TryGetQuotaBytes` — VA `0x183E92A20`

```text
TryGetQuotaBytes(out ulong used, out ulong quota):
    used  = SteamRemoteStorage.QuotaUsedBytes
    quota = SteamRemoteStorage.QuotaBytes
    return true
```

`TryCalculateQuotaBytesRemaining` calcule `quota - used`.

---

## 6. `Read` / `Write`

> **Niveau de preuve** : `InitializeAll`, `EvaluateIsCloudEnabled`,
> `ValidateQuotaUsages` et `TryGetQuotaBytes` sont **prouvés** par
> désassemblage. Les corps de `Read`/`Write` ci-dessous sont un **contrat**
> (signature + effets observables) ; le détail JSON est une reconstruction
> cohérente avec `FileStorage`/`SerializedData`.

### 6.1 `Write(bool onlyWriteIfDirty = true)`

```text
Write(onlyWriteIfDirty):
    if onlyWriteIfDirty and !HasChanges: return false
    data = DataAccess.BuildSerializedData()
    json = JsonUtility.ToJson(data)
    SteamRemoteStorage.FileWrite(Id, json)
    LastEdit = Now
    HasChanges = false
    WrittenToSteam?.Invoke()
    return true
```

### 6.2 `Read(bool onlyAcceptIfNewer = true)`

```text
Read(onlyAcceptIfNewer):
    if !SteamRemoteStorage.FileExists(Id): return false
    json = SteamRemoteStorage.FileRead(Id)
    data = JsonUtility.FromJson<TSerializedData>(json)
    if onlyAcceptIfNewer and data.LastEditDateTime <= LastEdit: return false
    DataAccess.SetFromSerializedData(data)
    LastEdit = data.LastEditDateTime
    Changed?.Invoke()
    return true
```

### 6.3 Sauvegarde locale

`FileStorage.CalculateLocalLastEditDateTime` fournit l'horodatage local ;
`EstablishBackupPath` construit un chemin de secours sous
`BackupRemoteSyncRoot` (utilisé si Steam Cloud est indisponible).

---

## 7. `TailoredUXTracking` — le fichier synchronisé

```csharp
public class TailoredUXTracking : ISteamRemoteFileDataAccessor
{
    private List<uint> _knownUnitOwnerships;       // +0x18
    private List<uint> _newUnitOwnerships;         // +0x20
    private List<long> _newQuestsList;             // +0x28
    private List<long> _activeQuestsList;          // +0x30
    private List<long> _completedQuestsList;       // +0x38
    private long _completedMainMenuTutorials;      // +0x40
    private ProvingGroundsBotMatchSetting _provingGroundsBotMatchSetting; // +0x48
    private List<uint> _presentedDailyLoginRewardIds; // +0x50
    private long _receivedSurveys;                 // +0x60
    private long _openedSurveys;                   // +0x68
}
```

Rôle : mémoriser côté Steam Cloud ce qui a déjà été **vu** par le joueur
(nouveaux units, quêtes, tutoriels, daily rewards, sondages) pour ne pas
réafficher les pastilles « nouveau ».

### 7.1 Sérialisation

```csharp
public class SerializedData
{
    public uint[] KnownUnitOwnerships;
    public uint[] NewUnitOwnerships;
    public long[] NewQuestsList;
    public long[] ActiveQuestsList;
    public long[] CompletedQuestsList;
    public long CompletedMainMenuTutorials;
    public ProvingGroundsBotMatchSetting ProvingGroundsBotMatchSetting;
    public uint[] PresentedDailyLoginRewardIds;
    public long ReceivedSurveys;
    public long OpenedSurveys;
}
```

### 7.2 Mise à jour

`TailoredUXTracking` s'abonne à `SteamInventoryUpdatedSignal` :

```text
OnInventoryChanged(SteamInventoryUpdatedSignal):
    ReprocessInventory()
```

`ReprocessInventory` compare les unités possédées à `_knownUnitOwnerships` et
alimente `_newUnitOwnerships` ; les quêtes suivent le même principe.

### 7.3 Méthodes utiles

| Méthode | Effet |
|---|---|
| `IsNewUnit(uint)` | unité jamais vue |
| `RemoveNewUnitDesignation(uint)` | marque vue |
| `IsNewQuest(long)` / `MarkAsViewed(long)` | quêtes |
| `IsMainMenuTutorialComplete(flag)` / `SetMainMenuTutorialComplete(flag)` | tutoriels |
| `GetPresentedDailyRewardIds()` / `AddPresentedDailyRewardIds(ids)` | daily rewards |
| `HasSurveyBeenReceived/Opened` / `SetSurveyReceived/Opened` | sondages |
| `WriteBack()` | force l'écriture |

---

## 8. Émulation

Un émulateur Steam doit fournir `ISteamRemoteStorage` :

```python
class RemoteStorage:
    def __init__(self):
        self.files = {}
        self.quota_bytes = 1_000_000
        self.cloud_account = True
        self.cloud_app = True

    def file_write(self, name, data):
        if len(self.files) >= 10 and name not in self.files:
            return False
        if self.quota_used() + len(data) > self.quota_bytes:
            return False
        self.files[name] = data
        return True

    def file_read(self, name):
        return self.files.get(name)

    def file_exists(self, name):
        return name in self.files

    def quota_used(self):
        return sum(len(v) for v in self.files.values())
```

Contraintes à respecter : **10 fichiers max**, **1 000 000 octets**, **500
octets de marge**.

---

## 9. Pièges

| Piège | Réalité |
|---|---|
| quota illimité | 10 fichiers / 1 000 000 octets |
| écrire sans `MarkAsChanged` | `Write` ne fait rien si `HasChanges` est faux |
| lire un fichier absent | `FileExists` d'abord |
| ignorer `LastEdit` | `Read(onlyAcceptIfNewer)` refuse un fichier plus ancien |
| Cloud désactivé | `EvaluateIsCloudEnabled` renvoie faux et log un warning |
| confondre backup local et Cloud | `BackupRemoteSyncRoot` est un repli |

## 10. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E92110 0x183E92B20 0x183E92560 0x183E92A20
```

Voir aussi : [09_amis_richpresence_et_join.md](09_amis_richpresence_et_join.md),
[`../steam/01_cartographie_stack.md`](01_cartographie_stack.md).