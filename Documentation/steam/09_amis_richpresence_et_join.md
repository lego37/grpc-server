# 09 — Amis, rich presence et invitations

**Rôle** : documenter la liste d'amis Steam, la rich presence (statut, partie,
rang, cosmétiques) et le flux « rejoindre une partie » depuis l'overlay.

Preuves : `UncappedSteamFriends.cs`, `SteamRichPresence.cs`,
`SteamGameRichPresenceJoinRequestedSignal.cs`,
`UncappedSteamFriends.Initialize` `0x183E733A0`,
`SteamRichPresence.Init` `0x183E8E3D0`, `OnSteamConnected` `0x183E8E5B0`,
`EnterMainMenu` `0x183E8E960`, `SetCurrentGame` `0x183E8EE40`,
`SteamInventory.OnGameRichPresenceJoinRequested` `0x183E82A30`,
`ProtocolUtil.TryBuildSteamGameRichPresenceJoinRequestedSignal` `0x183DC7070`.

---

## 1. Liste d'amis — `UncappedSteamFriends`

```csharp
public class UncappedSteamFriends
{
    private const string SteamFriendAdd = "friendadd";
    private static Comparison<FriendModel> FriendModelComparison;
    private Dictionary<ulong, FriendModel> _lookupFriends;   // +0x18
    private List<FriendModel> _sortedFriends;               // +0x20
    private bool _isInitialized;                            // +0x28
    public List<FriendModel> Friends { get; }
    public Action FriendsChanged;
}
```

### 1.1 `Initialize` — VA `0x183E733A0`

```text
Initialize():
    SteamFriends.OnPersonaStateChange += OnFriendUpdated
    SteamFriends.OnFriendRichPresenceUpdate += OnFriendRichPresenceUpdated
    AddNewFriend(SteamClient.SteamId)          // soi-même
    pour chaque Friend de SteamFriends.GetFriends(flags):
        AddNewFriend(friend)
    _isInitialized = true
```

Preuve : `add_OnPersonaStateChange` (`0x180A54530`),
`add_OnFriendRichPresenceUpdate` (`0x180A554D0`), `get_SteamId` (`0x180A52850`),
`AddNewFriend` (`0x183E73E50`).

### 1.2 Modèle d'ami

`FriendModel` (UI) expose `SteamId`, `Name`, `Status`, `RichPresence`,
`IsPlayingBattleAces`, `CanJoin`, `Banner`, `Portrait`, etc. La liste est triée
(`FriendModelComparison`) : soi-même d'abord, puis les joueurs en partie, puis
les autres.

### 1.3 Mise à jour

| Méthode | Effet |
|---|---|
| `OnFriendUpdated(Friend)` | met à jour le `FriendModel` |
| `OnFriendRichPresenceUpdated(Friend)` | met à jour la rich presence |
| `ForceFriendUpdate(ulong)` | force la mise à jour d'un ami |
| `TryGetFriendModel(ulong, out FriendModel)` | lookup |
| `SteamOverlayAddFriend(ulong)` | `SteamFriends.OpenOverlay("friendadd" + id)` |

### 1.4 Libération

`Release()` désabonne les deux callbacks et vide `_lookupFriends` /
`_sortedFriends`.

---

## 2. Rich presence — `SteamRichPresence`

### 2.1 Clés

| Constante | Valeur | Sens |
|---|---|---|
| `SteamDisplayKeyBase` | `steam_display` | clé d'affichage Steam |
| `GameKeyBase` | `game` | partie en cours |
| `RatingAndLeagueKeyBase` | `rating_and_league` | rang |
| `PortraitAndBannerBase` | `portrait_and_banner` | cosmétiques |
| `PartyStatusKeyBase` | `party_status` | état de groupe |
| `GameStatusKeyBase` | `game_status` | statut |
| `EnvironmentKeyBase` | `environment` | environnement |
| `FrontHandleKeyBase` | `front_handle` | front |
| `FilteredNameKeyBase` | `filtered_name` | nom filtré |

Les variantes `aliased_*` (`aliased`, `aliased_game`, ...) sont utilisées quand
le joueur est en mode « alias » (`IsAliased`).

### 2.2 Statuts

| Constante | Valeur |
|---|---|
| `StatusStandard` | `#StatusStandard` |
| `StatusAtMainMenu` | `AtMainMenu` |
| `StatusSpectating` | `Spectating` |
| `StatusInQueue1v1` | `InQueue1v1` |
| `StatusInQueue2v2` | `InQueue2v2` |
| `StatusInQueue2vAI` | `InQueue2vAI` |
| `StatusPlaying1v1` | `Playing1v1` |
| `StatusPlaying2v2` | `Playing2v2` |
| `StatusPlaying1vAI` | `Playing1vAI` |
| `StatusPlaying2vAI` | `Playing2vAI` |
| `StatusInCustomGameLobby` | `InCustomGameLobby` |
| `StatusPlaying1v1CustomGame` | `Playing1v1_Custom` |
| `StatusPlaying2v2CustomGame` | `Playing2v2_Custom` |
| `StatusPlayingTutorial` | `PlayingTutorial` |

### 2.3 `Init` — VA `0x183E8E3D0`

```text
Init(playerHandle, frontHandle, environment, bannerKey, portraitKey, rating):
    Reset()
    SetRichPresence(SteamDisplayKey, "#StatusStandard")
    SetExternalRatingAndLeague(...)
    SetEnvironment(environment)
    SetBannerAndPortrait(bannerKey, portraitKey)
    SetFrontHandle(frontHandle)
    SetAliased(false)
    EnterMainMenu()
    SetFilteredName(playerHandle.Name)
```

Preuves : `SetRichPresence` (`0x180A57030`), `SetExternalRatingAndLeague`
(`0x183E8F990`), `SetEnvironment` (`0x183E8FE40`), `SetBannerAndPortrait`
(`0x183E902D0`), `SetFrontHandle` (`0x183E90060`), `SetAliased`
(`0x183E8F740`), `EnterMainMenu` (`0x183E8E960`), `SetFilteredName`
(`0x183E8F580`).

### 2.4 `OnSteamConnected` — VA `0x183E8E5B0`

Réapplique **tout** l'état après une (re)connexion : `steam_display`, rang,
front, environnement, partie, cosmétiques, alias, statut, groupe. C'est le
point à utiliser si Steam se reconnecte.

### 2.5 `EnterMainMenu` — VA `0x183E8E960`

```text
EnterMainMenu():
    SetRichPresence(SteamDisplayKey, "AtMainMenu")
```

### 2.6 `SetCurrentGame` — VA `0x183E8EE40`

```text
SetCurrentGame(GameConnectionInfo info):
    value = string.Format("{0}:{1}:{2}:{3}:{4}", ...)
    SetRichPresence(GameKey, value)
```

Le format `{0}:{1}:{2}:{3}:{4}` est prouvé (`0x183E8EEB8`).

### 2.7 API de statut

```csharp
Queue1v1(); Queue2v2(); Queue2vAI();
Playing1v1(); Playing2v2(); Playing1vAI(); Playing2vAI();
InCustomGameLobby(); Playing1v1CustomGame(); Playing2v2CustomGame();
PlayingTutorial(); Spectating();
ClearCurrentGame(); ClearGameStatus();
```

Chacune appelle `UpdateRichPresenceGameStatusKeyHelper(value)` (`0x183E8E820`)
qui met à jour `game_status` et `IsAliased`.

### 2.8 Lecture côté ami

`GetSteamDisplay`, `GetGame`, `GetEnvironment`, `GetPartyStatus`,
`GetFilteredName`, `GetFrontHandle`, `GetExternalRatingAndLeague`,
`GetBannerAndPortrait` prennent `(bool aliased, ref Friend friend)` et lisent
les clés correspondantes (ou `aliased_*`).

---

## 3. Invitation « rejoindre »

### 3.1 Callback

`SteamInventory.OnGameRichPresenceJoinRequested(Friend friend, string connect)`
— VA `0x183E82A30` :

```text
Log("Rich Presence Join Requested From: {0}-{1}", friend.Name, connect)
parts = connect.Split(":")
if ProtocolUtil.TryBuildSteamGameRichPresenceJoinRequestedSignal(connect, out signal):
    QueuedSignalRouter.Publish(signal)
```

`SteamGameRichPresenceJoinRequestedSignal` :

```csharp
public struct SteamGameRichPresenceJoinRequestedSignal
{
    public readonly PlayerHandle PlayerHandle;   // +0x0
    public readonly ServiceHandle FrontHandle;   // +0x8
    public readonly GameMode GameMode;           // +0x10
}
```

### 3.2 Traitement

`FrontServerIntegration.OnGameRichPresenceJoinRequested` (`0x183E3EB00`)
consomme le signal et rejoint la partie (ou le groupe) correspondant.

### 3.3 Format de la chaîne

`connect` encode le handle joueur, le front, le mode et éventuellement des
paramètres de partie. Le parseur est
`ProtocolUtil.TryBuildSteamGameRichPresenceJoinRequestedSignal`
(`0x183DC7070`) ; le séparateur est `:` (`0x183E82AB3`).

---

## 4. Cycle de vie

```text
Menu
  SteamRichPresence.Init(...)         -> AtMainMenu
File d'attente
  Queue1v1() / Queue2v2() / Queue2vAI()
Partie
  SetCurrentGame(info)                -> game = "h:f:mode:..."
  Playing1v1() / ...                  -> game_status
Fin de partie
  ClearCurrentGame() ; EnterMainMenu()
Déconnexion / reconnexion
  OnSteamConnected()                  -> réapplique tout
```

---

## 5. Émulation

Un émulateur doit fournir :

```python
class Friends:
    def get_friends(self): ...
    def set_rich_presence(self, key, value): ...
    def open_overlay(self, dialog): ...

class RichPresence:
    def set(self, key, value): ...
```

Pour tester le « join », injecter une chaîne `connect` au format
`player:front:mode:...` et déclencher le callback
`OnGameRichPresenceJoinRequested`.

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| rich presence = simple texte | clés structurées (`steam_display`, `game`, ...) |
| oublier `OnSteamConnected` | état perdu à la reconnexion |
| `AtMainMenu` = statut par défaut | oui, posé par `EnterMainMenu` |
| join = matchmaking | c'est une invitation de rich presence |
| `friendadd` = un ami | c'est le nom du dialogue d'overlay |
| `aliased_*` toujours | seulement si `IsAliased` |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E733A0 0x183E8E3D0 0x183E8E5B0
python -u il2cpp_disasm.py 0x183E8E960 0x183E8EE40 0x183E82A30
```

Voir aussi : [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md),
[10_locale_identite_watermark.md](10_locale_identite_watermark.md).