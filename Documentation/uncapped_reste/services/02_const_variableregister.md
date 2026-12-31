# RGame.Const / RGame.VariableRegister — types `Uncapped` restants

**Identité** : 11 type(s) — **observé** (stubs `DiffableCs`, `il2cpp.json`).
**Sources** : `DiffableCs/<assembly>/Uncapped/*.cs` ; `serveur/analysis/_lot23_inventory.json`.

Chaque entrée donne la **déclaration exacte**, les champs (offset) et les membres : c'est le contrat pour écrire du code. La « nature » est *observée* (nom + membres) ; aucun comportement n'est affirmé sans désassemblage.

| Type | Nature | Usage |
|---|---|---|
| `AudioMixerParams` | classe statique d'utilitaires (0 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `CustomGameConfig` | structure de données (0 champ(s), 6 membre(s)) | cité par 1 fichier(s) de jeu |
| `EnviornmentLoadMode` | énumération (2 valeur(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `FlowGraphScreenIds` | classe statique d'utilitaires (0 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `GraphicsDeviceVendors` | énumération (3 valeur(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `IVariableLoader` | contrat d'interface (2 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `LocalizationKeys` | classe statique d'utilitaires (0 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |
| `RGameBuild` | structure de données (1 champ(s), 0 membre(s)) | cité par 1 fichier(s) de jeu |
| `RGameServerConfig` | structure de données (6 champ(s), 0 membre(s)) | cité par 1 fichier(s) de jeu |
| `RGameVersionInfo` | structure de données (3 champ(s), 0 membre(s)) | cité par 1 fichier(s) de jeu |
| `TomlConst` | classe statique d'utilitaires (0 membre(s)) | aucune trace dans `il2cpp.json` (inliné/supprimé) |

---

### `AudioMixerParams`

**Déclaration** : `internal static class AudioMixerParams`
**Source** : `DiffableCs/RGame.Const/Uncapped/RGameConsts.cs`
**Nature** : classe statique d'utilitaires (0 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

---

### `CustomGameConfig`

**Déclaration** : `internal struct CustomGameConfig`
**Source** : `DiffableCs/RGame.Const/Uncapped/RGameConsts.cs`
**Nature** : structure de données (0 champ(s), 6 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

```csharp
public CustomGameConfig(int allianceCount, int playerCount, int spectatorCapacity)
public int get_AllianceCount()
public int get_MemberCapacity()
public int get_PlayerCount()
public int get_SpectatorCapacity()
public int GetAllianceIndex(int playerSlotIndex)
```

Cité par : `RGame/Uncapped/UI/CustomGameLobbyManager.cs`

---

### `EnviornmentLoadMode`

**Déclaration** : `internal enum EnviornmentLoadMode`
**Source** : `DiffableCs/RGame.VariableRegister/Uncapped/RGameEnvironment.cs`
**Nature** : énumération (2 valeur(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

| Valeur | Int |
|---|---:|
| `Local` | 0 |
| `Remote` | 1 |

---

### `FlowGraphScreenIds`

**Déclaration** : `internal static class FlowGraphScreenIds`
**Source** : `DiffableCs/RGame.Const/Uncapped/RGameConsts.cs`
**Nature** : classe statique d'utilitaires (0 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

---

### `GraphicsDeviceVendors`

**Déclaration** : `internal enum GraphicsDeviceVendors`
**Source** : `DiffableCs/RGame.Const/Uncapped/RGameConsts.cs`
**Nature** : énumération (3 valeur(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

| Valeur | Int |
|---|---:|
| `Amd` | 4098 |
| `Nvidia` | 4318 |
| `Intel` | 32902 |

---

### `IVariableLoader`

**Déclaration** : `public interface IVariableLoader`
**Source** : `DiffableCs/RGame.VariableRegister/Uncapped/IVariableLoader.cs`
**Nature** : contrat d'interface (2 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

```csharp
public int get_Priority()
public void Load(VariableRegister varReg)
```

---

### `LocalizationKeys`

**Déclaration** : `internal static class LocalizationKeys`
**Source** : `DiffableCs/RGame.Const/Uncapped/RGameConsts.cs`
**Nature** : classe statique d'utilitaires (0 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

---

### `RGameBuild`

**Déclaration** : `public struct RGameBuild`
**Source** : `DiffableCs/RGame.VariableRegister/Uncapped/RGameBuild.cs`
**Nature** : structure de données (1 champ(s), 0 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

| Champ | Type | Offset |
|---|---|---|
| `Build` | `string` | `0x0` |

Cité par : `RGame.VariableRegister/Uncapped/RGameServerConfig.cs`

---

### `RGameServerConfig`

**Déclaration** : `public struct RGameServerConfig`
**Source** : `DiffableCs/RGame.VariableRegister/Uncapped/RGameServerConfig.cs`
**Nature** : structure de données (6 champ(s), 0 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

| Champ | Type | Offset |
|---|---|---|
| `Name` | `string` | `0x0` |
| `Address` | `string` | `0x8` |
| `Port` | `int` | `0x10` |
| `ServiceApiVersion` | `RGameVersionInfo` | `0x14` |
| `BuildAllowList` | `RGameBuild[]` | `0x20` |
| `MinBuildVersion` | `RGameBuild` | `0x28` |

Cité par : `RGame.VariableRegister/Uncapped/RGameEnvironment.cs`

---

### `RGameVersionInfo`

**Déclaration** : `public struct RGameVersionInfo`
**Source** : `DiffableCs/RGame.VariableRegister/Uncapped/RGameVersionInfo.cs`
**Nature** : structure de données (3 champ(s), 0 membre(s)) — *observé* (nom + membres)
**Usage** : cité par 1 fichier(s) de jeu

| Champ | Type | Offset |
|---|---|---|
| `Major` | `int` | `0x0` |
| `Minor` | `int` | `0x4` |
| `Patch` | `int` | `0x8` |

Cité par : `RGame.VariableRegister/Uncapped/RGameServerConfig.cs`

---

### `TomlConst`

**Déclaration** : `internal static class TomlConst`
**Source** : `DiffableCs/RGame.Const/Uncapped/RGameConsts.cs`
**Nature** : classe statique d'utilitaires (0 membre(s)) — *observé* (nom + membres)
**Usage** : aucune trace dans `il2cpp.json` (inliné/supprimé)

---

