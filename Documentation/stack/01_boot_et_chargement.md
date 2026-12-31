# 01 — Boot et chargement

**Rôle** : décrire **dans l'ordre** ce qui se charge au démarrage, avec le point
d'entrée et la preuve de chaque étape.

## 1. Points d'entrée

| Élément | VA | Rôle |
|---|---:|---|
| `RGameSingleton..ctor` | `0x183DEA900` / `0x183DEC0B0` | singleton de jeu (MonoBehaviour) |
| `RGameSingleton.Awake` | `0x183DE5DC0` | réveil Unity (warmup TypeInfo) |
| `RGameSingleton.Init` | `0x183DE6B00` | initialisation globale |
| `ServiceManager..ctor` | `0x183E56FD0` | agrégateur de services |
| `ServiceManager.Init` | `0x183E57470` | `Init(IMenuDependenciesProvider, IGameDependenciesProvider, TelemetryDataProvider)` |
| `ServiceManager.InitAsAI` | `0x183E579C0` | variante IA |
| `FrontServerIntegration.Init` | `0x183E36630` | service front |
| `FrontServerIntegration.OnConnectionEstablished` | `0x183E381F0` | après connexion |
| `GameServerIntegration.Init` | `0x183E4CDB0` | service partie |
| `RGameInstance.Init` | `0x183DE1390` | `Init(UnitManager, Simulation, ServiceManager)` |
| `RGameInstance.InitSystems` | `0x183DE1510` | 31 systèmes (LOT-01) |
| `Uncapped.SteamInventory.Init` | `0x183E7E6F0` | inventaire Steam |

## 2. Séquence observée

```text
[1] Unity charge la scène (RGameMenuScene / RGameManagers)
      -> RGameSingleton.Awake (0x183DE5DC0)
[2] Steam : SteamAPI_Init (proxy) -> "Steam Initialized!"
      -> Uncapped.SteamInventory.Init (0x183E7E6F0)
[3] RGameSingleton.Init (0x183DE6B00)
      -> FeatureToggles, Cosmetics, ClientDeckSelector, InputBindManager,
         AIProgram, NativePluginLoader, AudioManager, PlayerGameInstance
[4] ServiceManager.Init (0x183E57470)
      -> FrontServerIntegration.Init (0x183E36630)
[5] Connexion front
      -> FrontServerIntegration.NewServiceClient (0x183E344B0)
      -> NewGrpcConnection (0x183E34550)
      -> [journal] "Connecting to: 127.0.0.1:10148 Service: front"
[6] Login
      -> steam_login_request -> login_response
      -> [journal] "[Front] FinalizeLoginResponse Login successful!"
[7] Menu principal (RGameMenuScene)
[8] Entrée en partie : GameServerIntegration.Init (0x183E4CDB0)
      -> NewServiceClient (0x183E4CBF0) -> NewGrpcConnection (0x183E4CC90)
[9] RGameInstance.Init (0x183DE1390) + InitSystems (0x183DE1510)
      -> simulation + 31 systèmes
```

> Les étapes **[2]**, **[4]–[6]** et **[8]–[9]** sont observées dans les journaux
> (`ba_retail.log`, `front_emu.log`). Les VAs sont prouvées par désassemblage.

## 3. Ce qui se charge à chaque étape

| Étape | Ce qui est créé |
|---|---|
| [1] | `RGameSingleton` (persistant), managers UI, `SignalRouter` |
| [2] | `SteamInventory` (caches vides), callbacks Steam |
| [3] | toggles, cosmétiques, deck local, input, audio, plugins natifs |
| [4] | `ServiceManager` (front, game, account, saison, proving grounds) |
| [5] | canal gRPC front + flux duplex |
| [6] | profil (`ProfileData`), `AccountData`, entitlements Steam |
| [8] | canal gRPC partie + flux duplex |
| [9] | `Simulation` + systèmes de gameplay |

## 4. Dépendances d'ordre

1. Steam **avant** le login (ticket) et **avant** l'inventaire.
2. `ServiceManager.Init` **avant** toute connexion service.
3. Front **avant** Game (le Game lit `CurrentConnectionInfo` du front).
4. `InitSystems` **après** `Simulation` créée.

## 5. Où intervenir

| Objectif | Point |
|---|---|
| Changer l'adresse front | `frontconfig-client.toml` `[server] address/port` |
| Changer les environnements | `gameconfig-client.toml` `[[environments]]` |
| Simuler le backend | `serveur/frontemu/front_emu.py` |
| Forcer des droits | pont Steam (`steam_stack/`) |
| Instrumenter le boot | agents Frida `serveur/analysis/ba_*.js` |

## 6. Vérifier

```powershell
Select-String -Path "$env:TEMP\ba_retail.log" -Pattern 'Steam Initialized|Connecting to|Login successful'
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' -Tail 20
```

Voir le détail des services dans [`services/`](services/README.md).