# Popups et login — `UIPopupController`, `UILoginFlowController`

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : [`../services/10_uipopupcontroller_et_dialogues.md`](../services/10_uipopupcontroller_et_dialogues.md),
[`../services/11_uiloginflowcontroller.md`](../services/11_uiloginflowcontroller.md).

---

## 1. Rôle et frontière

- `UIPopupController` : affiche les **dialogues simples**, les erreurs serveur /
  achat, et le **spinner**. Il traduit un `PopupType` en titre localisé.
- `UILoginFlowController` : gère l'UI de **connexion / reconnexion** selon le
  `ConnectionStatus` ; affiche une modale et la referme.

Les deux **délèguent l'instanciation** au pool via `ShowUIObject.Show`.

---

## 2. Cartographie

| Type | Champs | Rôle |
|---|---|---|
| `UIPopupController` | `_popupTypeToTilteTable`, `_purchaseErrorStringTable`, `_serverErrorStringTable`, `_simpleDialog` (id `89`) | tables + prefab |
| `UILoginFlowController` | modales de connexion, `_existingModal`, coroutines | UI login |
| `PopupType` | `PurchaseError = 0`, `ServerError = 1` | type |
| `ConnectionStatus` | enum | état réseau |

---

## 3. Flux

```text
UIPopupController.HandleShowServerErrorDialog(signal)     0x3D68020
  title = GetTitle(PopupType.ServerError)                 0x3D67ED0
  ShowSimpleDialog(title, message)                        0x3D68300

UIPopupController.HandleShowPurchaseErrorDialog(signal)   0x3D68190
  title = GetTitle(PopupType.PurchaseError)
  ShowSimpleDialog(title, message)

UIPopupController.ShowSimpleDialog(title, message)        0x3D68300
  uiObject = _simpleDialog.Show(pool)                     0x3D628C0
  abonne OnSimpleDialogRelease

UILoginFlowController.Initialize()                        0x3D06B20
  UpdateView(ConnectionStatus)                            0x3D07280
     ├─ HideReconnectUI()                                 0x3D079C0
     └─ ShowModal(showUIObject)                           0x3D07390
```

---

## 4. Comportement des méthodes

### 4.1 `UIPopupController.GetTitle(PopupType)` — `0x3D67ED0`

```text
GetTitle(type):
  table = _popupTypeToTilteTable
  return table[type]        # LocalizedString ; repli non sérialisé (voir services/10)
```

### 4.2 `UIPopupController.ShowSimpleDialog(LocalizedString title, LocalizedString message)` — `0x3D68300`

```text
ShowSimpleDialog(title, message):
  obj = _simpleDialog.Show(pool)        # 0x3D628C0
  obj.Set(title, message)
  OnSimpleDialogRelease += ...
```

### 4.3 `UIPopupController.HandleShowServerErrorDialog(UIShowServerErrorDialogSignal)` — `0x3D68020`

```text
HandleShowServerErrorDialog(sig):
  title = GetTitle(PopupType.ServerError)     # 0x3D67ED0
  ShowSimpleDialog(title, sig.message)        # 0x3D68300
```

### 4.4 `UIPopupController.HandleShowPurchaseErrorDialog(UIShowPurchaseErrorDialogSignal)` — `0x3D68190`

Idem avec `PopupType.PurchaseError` (`0`).

### 4.5 `UIPopupController.HandleShowSimpleDialog(UIShowSimpleDialogSignal)` — `0x3D685A0`

```text
HandleShowSimpleDialog(sig):
  obj = _simpleDialog.Show(pool)        # 0x3D628C0
  abonne OnSimpleDialogRelease
```

### 4.6 `UIPopupController.HandleShowSpinnerDialog(UIShowSpinnerDialogSignal)` — `0x3D68A30`

```text
HandleShowSpinnerDialog(sig): spinner.Show(pool)    # 0x3D628C0
```

### 4.7 `UIPopupController.HandleDismissSpinnerDialog(UIHideSpinnerDialogSignal)` — `0x3D68C10`

Cache/libère le spinner.

### 4.8 `UILoginFlowController.Initialize()` — `0x3D06B20`

```text
Initialize(): UpdateView(currentConnectionStatus)    # 0x3D07280
```

### 4.9 `UILoginFlowController.UpdateView(ConnectionStatus)` — `0x3D07280`

```text
UpdateView(status):
  switch status:
    Connected      -> HideReconnectUI()
    Connecting     -> ShowModal(<connecting>)
    Reconnecting   -> ShowModal(<reconnecting>)
    Disconnected   -> ShowModal(<disconnected>)
    ...            -> ShowModal(<...>)
```

### 4.10 `UILoginFlowController.ShowModal(ShowUIObject)` — `0x3D07390`

```text
ShowModal(show):
  HideExistingModal()                     # 0x3D078C0
  modal = show.Show(pool)                 # 0x3D628C0
  modal.OnRelease += OnModalReleased
  _existingModal = modal
```

### 4.11 `UILoginFlowController.OnModalReleased()` — `0x3D076B0`

```text
OnModalReleased(): Remove(handler) ; _existingModal = null
```

### 4.12 `UILoginFlowController.HideReconnectUI()` — `0x3D079C0`

```text
HideReconnectUI():
  KillCoroutines(reconnectCoroutine)      # 0x3B303860
  HideExistingModal()
```

### 4.13 `UILoginFlowController.OnConnectionStatusChanged(ConnectionStatusSignal)` — `0x3D07050`

```text
OnConnectionStatusChanged(sig):
  si coroutine IsRunning: RunCoroutine(...)
  UpdateView(sig.status)                  # 0x3D07280
  ou HideReconnectUI()                    # 0x3D079C0
```

### 4.14 `UILoginFlowController.RetryLogin()` — `0x3D06FA0` / `DisconnectSequence()` — `0x3D071E0`

`RetryLogin` relance le login ; `DisconnectSequence` (coroutine) enchaîne la
déconnexion et la mise à jour de la vue.

---

## 5. Dépendances

| Méthode | Dépend de |
|---|---|
| `ShowSimpleDialog` | `ShowUIObject`, `UIPoolManager`, tables de localisation |
| `GetTitle` | `LocalizedStringTable` (`_popupTypeToTilteTable`) |
| `ShowModal` | `ShowUIObject`, `HideExistingModal` |
| `UpdateView` | `ConnectionStatus`, `UILoginFlowController` modales |

---

## 6. Points d'entrée

- **Ajouter un popup** : une entrée `PopupType` + une ligne de table.
- **Changer le prefab de dialogue** : `_simpleDialog` (id `89`).
- **Ajouter un état de connexion** : `UpdateView` + une modale.

---

## 7. Contraintes

1. **`ShowSimpleDialog` réutilise le même prefab** (`_simpleDialog`, id `89`).
2. **Le repli pour un `PopupType` inconnu n'est pas sérialisé** (voir
   `services/10`) : ne pas compter sur un titre par défaut.
3. **Une seule modale de login** : `ShowModal` appelle `HideExistingModal`.

---

## 8. Exemples techniques / réimplémentation

```csharp
void HandleShowServerErrorDialog(UIShowServerErrorDialogSignal sig) {
    var title = GetTitle(PopupType.ServerError);
    ShowSimpleDialog(title, sig.Message);
}

void ShowSimpleDialog(LocalizedString title, LocalizedString msg) {
    var obj = _simpleDialog.Show(pool);
    obj.Set(title, msg);
    obj.OnRelease += OnSimpleDialogRelease;
}

void UpdateView(ConnectionStatus status) {
    switch (status) {
        case ConnectionStatus.Connected:    HideReconnectUI(); break;
        case ConnectionStatus.Connecting:   ShowModal(connecting); break;
        case ConnectionStatus.Reconnecting: ShowModal(reconnecting); break;
        default:                            ShowModal(disconnected); break;
    }
}
```

---

## 9. Preuves

| Affirmation | Preuve |
|---|---|
| Erreurs → `GetTitle` + `ShowSimpleDialog` | `il2cpp_disasm.py 0x3d68020`, `0x3d68190` |
| Dialogue simple via `Show` | `0x3d68300`, `0x3d685a0` |
| Login → `UpdateView` | `0x3d06b20` |
| `ShowModal` remplace l'existante | `0x3d07390` (`HideExistingModal`) |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3d68020 0x3d68300 0x3d06b20 0x3d07280 0x3d07390
```