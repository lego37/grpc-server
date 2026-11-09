# 10 — Plateforme, audio et télémétrie

**Rôle** : documenter les sous-systèmes `RGame` qui dépendent de la plateforme
ou du poste de travail : Steam (identité, inventaire, rich presence, stockage
distant), audio (mixage, playlists, annonceur, ambiances), télémétrie BI et
remontée de crashs.

**Preuves principales** : `UncappedSteamManager.cs`, `ISteamManager.cs`,
`UncappedSteamFriends.cs`, `SteamInventory.cs`, `SteamRichPresence.cs`,
`UncappedSteamRemoteStorageSync.cs`, `AudioManager.cs`,
`AudioSourceManager.cs`, `MusicManager.cs`, `AnnouncerManager.cs`,
`AmbienceManager.cs`, `TelemetryDataProvider.cs`, `AnalyticsUIActions.cs`,
`BugsnagCrashReporter.cs`, `CrashMetadata.cs`, `ICrashReporter.cs`,
`ExceptionHandler.cs`, adresses RVA de `serveur/analysis/names_index.tsv`.

**Renvois** : les variables de volume et de qualité audio sont dans
[`07_options_variables_et_config.md`](07_options_variables_et_config.md) ;
`LargeGroupAudioSystem` est listé dans
[`05_partie_simulation_et_gameplay.md`](05_partie_simulation_et_gameplay.md).

---

## 1. Steam

### 1.1 `UncappedSteamManager`

`MonoBehaviour` qui implémente `ISteamManager`, `IInjectGameDependencies`,
`ICreateHandler`, `IInitializeHandler`, `IReleaseHandler`.

| Champ | Offset | Rôle |
|---|---:|---|
| `_simulation` | `0x20` | simulation |
| `_steamFriends` | `0x28` | amis Steam |
| `_clientGlobalConfig` | `0x30` | config client |

| Méthode | Rôle |
|---|---|
| `Create` / `Initialize` / `Release` | cycle de vie |
| `OnGameCreated` | réagit à la création d'une partie |
| `OnSimulationShutdown` | réagit à l'arrêt |
| `OnSteamDefinitionsUpdated` | rafraîchit l'inventaire |
| `UpdateSteamInventoryCBTOnlyFlag` | applique les entitlements CBT |

Il ne fait pas le login : le ticket Steam est demandé par
`FrontServerIntegration` et `GameServerIntegration` au moment de la connexion.
Il maintient l'état Steam une fois la session ouverte.

### 1.2 `UncappedSteamFriends`

| Élément | Rôle |
|---|---|
| `Friends` (`List<FriendModel>`) | amis |
| `FriendsChanged` | événement |
| `Initialize` / `Release` | cycle |
| `ForceFriendUpdate(ulong)` | rafraîchit un ami |
| `TryGetFriendModel(ulong, out FriendModel)` | lookup |
| `SteamOverlayAddFriend(ulong)` | ouvre l'overlay |
| `OnFriendUpdated` / `OnFriendRichPresenceUpdated` | callbacks Steam |

Il sert au panneau social et à l'invitation de party.

### 1.3 `SteamInventory`

`SteamInventory` est **statique**. C'est le plus gros sous-système plateforme.

#### Constantes

| Constante | Valeur | Rôle |
|---|---:|---|
| `MaxCraftItemsPerCall` | `50` | limite de craft |
| `GeneratorPerRequestMax` | `10000` | limite de générateur |
| `GeneratorPerSteamCallMax` | `200` | limite par appel Steam |
| `MaxInventoryUpdateFailedCount` | `3` | échecs avant abandon |
| `AutoConsumeIfGeneratorCountAboveThis` | `10` | consommation auto |
| `IntervalRequestTime` | `7,5` s | intervalle de rafraîchissement |
| `InventoryUpdateDelayPostMicroTranaction` | `5` s | délai après achat |
| `ItemTypeBundle` / `ItemTypeItem` / `ItemTypeGenerator` | `"bundle"` / `"item"` / `"generator"` | types |

#### État statique

| Champ | Rôle |
|---|---|
| `InventoryCache` | cache `Entitlement` → items |
| `PendingInventoryCache` | entitlements en attente |
| `EntitlementCache` | définitions d'entitlements |
| `OutstandingRequest` / `ExpectedInventoryUpdate` | corrélation des réponses |
| `OustandingCallsInParallel` | appels en cours |
| `InventoryUpdateRequestQueued` | file |
| `InventoryUpdateFailedCount` | compteur d'échecs |
| `TimeLastRequestedInventoryUpdate` | horodatage |
| `LastDuplicateToCurrencyResults` | résultat de conversion |
| `LastCraftResults` | résultat de craft |
| `QueuedSignalRouter` | signaux à poster |
| `MessageQueue` (`ConcurrentQueue<object>`) | file thread-safe |
| `HasReceivedFirstInventoryUpdate` / `IsConnected` | état |

#### API

| Méthode | Rôle |
|---|---|
| `Init` (`0x3E7E6F0`) | initialise l'interface Steam |
| `RunCallbacks` (`0x3E7FCA0`) | pompe les callbacks Steam |
| `ForceRefresh(bool, double)` (`0x3E89F80`) | force un rafraîchissement |
| `IsOwned(IntKey<Entitlement>)` (`0x3E86920`) | possession |
| `GetTotalItemCount` / `GetItemCountForInstance` | comptage |
| `IsEntitlementVisible` | visibilité |
| `TryGetEntitlementConfig` | définition |
| `StartPurchase` (`0x3E85710`) | achat |
| `CraftItems` | craft |
| `BuildExchangeResultsByInput` | conversion |
| `AddEntitlementToPendingInventoryCache` | attente |
| `AutoDuplicateProtectionEnabled` | flag |
| `UpdateCBTFlagOnEntitlementConfig` | CBT |
| `IsPendingInventoryRequest` | test |

`SteamInventory` est **thread-safe par file** : les callbacks Steam arrivent
hors du thread Unity, sont mis dans `MessageQueue`, puis `RunCallbacks` les
dépile côté Unity.

> **Précision (31/10/2026)** : les champs (`MessageQueue` de type
> `ConcurrentQueue<object>`, `RunCallbacks`) sont prouvés ; l'affectation
> « hors du thread Unity » est **mesurée** : `ba_thread.js` relève le même tid
> (10116) pour `RGameSingleton.Awake`, `Init`, `RGameInstance.InitSystems`,
> `OnSteamInventoryUpdated` et `OnSteamDefinitionsUpdated` — les callbacks
> tournent donc sur le **thread principal Unity** (voir
> [`../stack/04_runtime_et_boucles.md`](../stack/04_runtime_et_boucles.md)).

### 1.4 `SteamRichPresence`

Publie l'état du joueur dans Steam. Les clés sont doublées : une version
normale et une version `aliased_` pour les joueurs qui masquent leur identité.

| Statut | Valeur |
|---|---|
| `AtMainMenu` | menu principal |
| `Spectating` | spectateur |
| `InQueue1v1` / `InQueue2v2` / `InQueue2vAI` | en file |
| `InCustomGameLobby` | lobby custom |
| `Playing1v1` / `Playing2v2` / `Playing1vAI` / `Playing2vAI` | en partie |
| `Playing1v1_Custom` / `Playing2v2_Custom` | parties custom |
| `PlayingTutorial` | didacticiel |

Clés : `steam_display`, `game`, `rating_and_league`, `portrait_and_banner`,
`party_status`, `game_status`, `environment`, `front_handle`,
`filtered_name`, et leurs variantes `aliased_*`.

`RichPresenceCachedState` évite de republier un état identique.

### 1.5 `UncappedSteamRemoteStorageSync`

Synchronisation des fichiers de sauvegarde via Steam Cloud.

| Élément | Valeur |
|---|---|
| `ProductionMaxStorageFileCount` | `10` |
| `ProductionMaxStorageQuota` | `1 000 000` octets |
| `BytesErrorBuffer` | `500` |
| `BackupRemoteSyncRoot` | racine de secours |
| `AllRemoteFiles` | fichiers suivis |
| `TailoredUXTrackingFile` | fichier de suivi UX |
| `ShowJsonInLogOutput` | log de debug |

| Méthode | Rôle |
|---|---|
| `InitializeAll` (`0x3E92110`) | initialise tous les fichiers |
| `ResetAll` | réinitialise |
| `EvaluateIsCloudEnabled` | cloud disponible |
| `TryGetQuotaBytes` / `TryCalculateQuotaBytesRemaining` | quota |
| `ValidateQuotaUsages` | contrôle |

`ISteamRemoteFile`, `ISteamRemoteFileDataAccessor` et `SteamRemoteFile` sont
les abstractions internes ; `SteamRemoteFile<TTailored, TSerialized>` porte un
fichier JSON typé.

**Prouvé** : classes, champs, constantes, méthodes, adresses. **Limite
(externe)** : la politique de résolution de conflit entre le cloud et le fichier
local n'est pas observable sans le backend Steam réel.

### 1.6 Dépendance Steam

Le client **démarre sans émulateur Steam** : le boot, le menu et une partie
locale ne nécessitent pas Steam. En revanche, le login front et l'inventaire
passent par un `AuthTicket` Steam ; sans Steam, ces chemins échouent ou
attendent. C'est cohérent avec les observations du démarrage
([`../../demarrage/README_FR.md`](../../demarrage/README_FR.md)).

---

## 2. Audio

### 2.1 `AudioManager`

`MonoBehaviour` qui implémente `IAudioManager`. C'est le mixeur central.

#### Volumes par défaut

| Champ | Rôle |
|---|---|
| `DefaultMasterVolume` | master |
| `DefaultMusicVolume` | musique |
| `DefaultSFXVolume` | effets |
| `DefaultEnvironmentVolume` | ambiance |
| `DefaultDialogVolume` | dialogue |
| `DefaultAnnouncerVolume` | annonceur |
| `DefaultUnitVolume` | unités |
| `DefaultUnitMovementVolume` | déplacement |

`HasDefaultValue` évite de recalculer les valeurs par défaut.

#### État

| Champ | Rôle |
|---|---|
| `_uiAudioTemplate` | template audio UI |
| `_clientGlobalConfig` | config client |
| `_audioContainerStates` | état par `AudioContainer` |
| `_soundState` | état par `SoundCollection` |
| `_playerbackContextRegistry` (`IdRegistry`) | handles de lecture |
| `_registeredAudioOwner` | propriétaires |
| `_activePlayback` | lectures actives |
| `_updatingContext` | contextes à mettre à jour |
| `_futureSoundEventList` (`PriorityQueue`) | événements planifiés |
| `_mixerEventQueue` / `_futureMixerEventList` | événements de mixeur |
| `_soundTypeEventCount` / `_soundTypeCountSum` | comptage par type |
| `MasterMixer` (`AudioMixer`) | mixeur Unity |
| `_audioChannels` | canaux |
| `_unitSelector` / `_unitManager` | sélection et unités |
| `_signalRouter` / `_simulation` / `_gameServerIntegration` | dépendances |

#### Cycle

`Init` (`0x3B32980`, variante
`Init(AudioSourceManager, IGameDependenciesProvider, Simulation)` à
`0x3B343B0`), `InitializeAudioMixer` (`0x3B356C0`), `InitializeAudioConfiguration`
(`0x3B367A0`). Il s'abonne aux signaux de jeu (sélection, unités, UI,
partie) et planifie les sons dans `_futureSoundEventList`.

### 2.2 `AudioSourceManager`

Gestionnaire de sources audio poolées. Il implémente `ITimePresenter`.

| Élément | Valeur / rôle |
|---|---|
| `MaxAudioObjectCount` | `512` |
| `_audioSourcePool` | pool |
| `_inUseAudioSources` | sources actives |
| `_tempFinishedAudio` | sources terminées |
| `_activeAudioSourceIdRegistry` | handles |
| `_musicPitch` / `_sfxPitch` | pitch (replay) |
| `_clientGlobalConfig` / `_gameServerIntegration` | dépendances |
| `GetAvailableAudioSource` | prend une source |
| `Resolve(uint)` | handle → source |
| `ProcessUpdate` | pompe |
| `SetTimeScale` | suit le timescale (replay) |

Le pitch `_musicPitch` / `_sfxPitch` est piloté par
`SpectatorPlaybackSettings` pendant un replay.

### 2.3 `MusicManager`

`BaseListener` qui gère les playlists.

| Champ | Rôle |
|---|---|
| `_playlists` | toutes les playlists |
| `_inGamePlaylist` | partie |
| `_lobbyPlaylist` | lobby |
| `_playerSelectedInGamePlaylist` | sélection du joueur |
| `_suddenDeathPlaylist` | mort subite |
| `_ftuePlaylist` | didacticiel |
| `_editDeckPlaylist` | édition de deck |
| `_balanceOfPowerTriggered` / `_suddenDeathTriggered` | transitions |
| `_musicTrackTable` (`IngameMusicTrackTable`) | table |
| `_audioManager` / `_audioSourceManager` / `_simulation` | dépendances |
| `_deckSelector` | deck |
| `_currentPlaylist` | playlist courante |
| `_uiScreenSignalStream` / `_loadoutScreenSignalStream` / `_mainScreenSignalStream` | flux de signaux |

Méthodes : `Init` (`0x3CB9A00`), `StartFTUEPlaylist`,
`StartInGamePlaylist`, `StartLobbylist`, `LoadPlaylist`, `StartPlaylist`,
`FadeCurrentPlaylist`, `UpdateMusicPlaylist`, `PauseCurrentPlaylist`,
`QueueBalanceOfPower`, `QueueSuddenDeath`, `LoadPlayerSelectedMusicPlaylist`,
`IsMusicTrackSelected`, `AddToPlayerSelectedInGamePlaylist`,
`RemoveFromPlayerSelectedInGamePlaylist`, `HandleApplicationQuit`.

`Simulation_FrameUpdated` (`0x3CBB7B0`) surveille les frames pour déclencher
`BalanceOfPower` et `SuddenDeath`.

### 2.4 `AnnouncerManager`

`MonoBehaviour` qui gère les annonceurs (voix) de jeu et de menu.

| Champ | Rôle |
|---|---|
| `_audioManager` | audio |
| `_simulation` | simulation |
| `_dependencies` | provider |
| `_signalRouter` | signaux |
| `_cosmetics` | cosmétiques |
| `_serviceManager` | services |
| `AlertManager` | alertes |
| `MenuUIAudioManager` | audio de menu |
| `SelectedGameAnnouncer` / `SelectedMenuUIAnnouncer` | annonceurs équipés |
| `InGameAnnouncerCosmeticSlot` / `MenuAnnouncerCosmeticSlot` | slots (offsets `0x78` / `0x7C`) |
| `_registeredAlertEvent` | alertes par exigence |
| `_previousScreenSignalStream` | écran précédent |

Les annonceurs sont des **cosmétiques** : `GetEquipedAnnouncer` lit le slot
équipé et charge l'asset correspondant.

### 2.5 `AmbienceManager`

`MonoBehaviour` qui place les émetteurs d'ambiance sur la carte.

| Champ | Rôle |
|---|---|
| `_audioManager` | audio |
| `_camera` | caméra |
| `_parentEmitter` | parent des émetteurs |
| `_staticEmitters` | émetteurs statiques |
| `Init` | initialisation |
| `MapManager_OnLoadMap` | recharge à chaque carte |
| `OnPlayerJoined` / `SimEvent_SimulationShutdown` | cycle |

### 2.6 `AudioListenerControllable`

`Controllable<AudioListenerControlContext>` : permet de modifier le listener
audio selon le contexte (menu, jeu, replay, cinématique).

### 2.7 Autres objets audio

| Type | Rôle |
|---|---|
| `LargeGroupAudioSystem` | audio de groupes d'unités (système de jeu) |
| `MenuUIAudioManager` | sons de l'UI de menu |
| `UIAudioTemplate` | template de sons UI |
| `AudioContainer` | playlist / banque |
| `SoundCollection` | collection de sons |
| `AudioOwner` | propriétaire d'une lecture |
| `PlaybackContext` | contexte de lecture |
| `ActiveAudioSource` | source active |
| `SoundEventLimiterTable` | limite d'événements |
| `UIButtonAudioTable`, `UIContainerAudioTable`, `UIDragAndDropAudioTable`, `UIAnimatorAudioTable`, `PlaySoundNodeAudioTable` | tables de sons UI |
| `IngameMusicTrackTable` | pistes de musique |

---

## 3. Télémétrie

### 3.1 `TelemetryDataProvider`

`MonoBehaviour`, `IInjectGameDependencies`.

| Champ | Rôle |
|---|---|
| `EmoteSystem` | emotes |
| `AnalyticsUIActions` | actions UI agrégées |
| `FPSTracker` (`DebugClientStatTracker`) | moyenne FPS |
| `RTTTrackerSeconds` (`DebugClientStatTracker`) | moyenne RTT |

### 3.2 `AnalyticsUIActions`

Agrège les actions du joueur pour la télémétrie :

| Constante | Valeur |
|---|---:|
| `LargestExpectedUniqueEventType` | `8` |
| `LargestExpectedInstancesOfEachEventType` | `32` |

| Liste | Contenu |
|---|---|
| `_pings` | pings |
| `_sprays` | sprays |
| `_emotes` | emotes |
| `_intelBarActions` | actions de barre d'intelligence |

Méthodes : `AddPlayerPing`, `AddPlayerSpray`, `AddPlayerEmote`,
`AddPlayerIntelligenceBarAction`, `Reset`, `ToProto`.

### 3.3 `DebugClientStatTracker`

| Champ | Rôle |
|---|---|
| `_numSamples` | échantillons |
| `_total` | somme |
| `AddSample(float)` | ajoute |
| `GetAverage()` | moyenne |
| `Clear()` | remet à zéro |

C'est un moyenneur simple, utilisé pour les FPS et le RTT.

### 3.4 Envoi vers le front

La télémétrie part par le front, dans le flux `FrontConnection` :

| Méthode | Événement |
|---|---|
| `SendBIClientCosmeticsModifiedTelemetry` | cosmétique modifié |
| `SendBIClientDeckModifiedTelemetry` | deck modifié |
| `SendBIClientErrorEventTelemetry` | erreur client |
| `SendBIClientFTUEEventTelemetry` | étape FTUE |
| `SendBIClientOptionToggleTelemetry` | option changée |
| `SendBIClientShopErrorEventTelemetry` | erreur boutique |
| `SendBIClientWalletBalanceTelemetry` | solde |
| `SendBIClientWalletTelemetry` | transaction |
| `SendBISampleClientTelemetry` | échantillon |
| `DispatchBIClientTelemetryFromReward` | récompense |

Les messages correspondants sont dans `BusinessIntelligencePb`
(`ClientDeckModifiedTable`, `ClientErrorEventTable`, `ClientFTUEEventTable`,
`ClientOptionModifiedEventTable`, `ClientShopErrorEventTable`,
`ClientWalletBalanceTable`, `ClientWalletEventTable`,
`SampleClientTelemetryEventTable`).

**Prouvé** : les méthodes et les types protobuf. **Limite (méthode)** : la
cadence d'envoi et le regroupement des événements ne sont pas mesurés.

---

## 4. Crash reporting

### 4.1 `ICrashReporter`

```csharp
public interface ICrashReporter
{
    void AddStaticMetadata(in CrashMetadata metadata);
    void LeaveBreadcrumb(string message, Dictionary<string, object> metadata = null);
    CrashEnricherRegistrationToken RegisterDynamicMetadataEnricher(Func<CrashMetadata> metadataFunc);
    void UnregisterDynamicMetadataEnricher(CrashEnricherRegistrationToken token);
    void SendReport(Exception exception);
    void SetEnabled(bool enabled);
}
```

### 4.2 `CrashMetadata`

```csharp
[IsReadOnly]
public struct CrashMetadata
{
    public readonly string Section;
    public readonly Dictionary<string, object> Metadata;
    public readonly bool ShouldInclude;
}
```

`CrashMetadata.None()` retourne un bloc vide. `Section` regroupe les clés
dans Bugsnag.

> **Précision (31/10/2026)** : les valeurs exactes des sections ne sont pas
> toutes lisibles. Les exemples « game », « config » et « replay » restent une
> **limite** ; seul `Replay.GenerateCrashMetadata()` et
> `BugsnagCrashReporter.GenerateUserConfigCrashMetadata()` montrent l'usage du
> type.

### 4.3 `BugsnagCrashReporter`

| Élément | Rôle |
|---|---|
| `Enabled` / `FirstEventSent` | état |
| `_registeredEnrichers` | enrichers dynamiques |
| `_nextRegistrationToken` | token |
| `SimExceptionStackTraceLineWithFileRegex` / `WithoutFileRegex` | parsing des traces natives |
| `SimAssertionRegex` | assertions SIM |
| `AllowedVariables` | variables autorisées dans le rapport |
| `GetApiKey` | clé Bugsnag |
| `GetReleaseStage` | `development`, `editor`, `local-build`, `release`, `automated-test` |

| Méthode | Adresse |
|---|---:|
| `SendReport(Exception)` | `0x3CC2FF0` |
| `LeaveBreadcrumb` | `0x3CC2EA0` |
| `SetEnabled` | `0x3CC30F0` |
| `AddStaticMetadata` | `0x3CC2BC0` |
| `RegisterDynamicMetadataEnricher` | `0x3CC2C90` |
| `GetApiKey` | `0x3CC5400` |
| `OnApplicationQuit` | `0x3CC2AF0` |

Fonctions internes : `AddUserConfigToReport`, `AddVariablesToReport`,
`AssignCustomGroupingHash`, `CleanBugEvents`, `FlagFirstEvent`,
`FormatSimError`, `GenerateUserConfigCrashMetadata`, `Subs`.

Le rapport contient donc :

- la stack trace nettoyée (les lignes `at(wrapper managed-to-native)` et
  `BugsnagUnity.MainThreadDispatchBehaviour.Update()` sont filtrées) ;
- les variables de configuration autorisées ;
- un `grouping hash` pour regrouper les erreurs similaires ;
- un flag pour le premier événement de la session ;
- les erreurs de simulation formatées.

### 4.4 `ExceptionHandler`

`MonoBehaviour` qui intercepte les exceptions Unity et affiche un écran.

| Champ | Rôle |
|---|---|
| `_exceptionUI` / `_continueUI` | panneaux |
| `_titleText` / `_descriptionText` | textes |
| `_defaultConfiguration` | affichage par défaut |
| `_failedSimDllLoadConfiguration` | échec de chargement de `Simulation.dll` |
| `AllowContinue` | autorise « continuer » |
| `LogHandler` (`ExceptionInterceptionLogHandler`) | handler `ILogHandler` |

`Start` (`0x3DAC800`) installe le handler et lance `CheckReceivedException`.
`GetDisplayConfiguration` choisit le panneau selon le type d'exception ;
`OnContinue` / `OnQuit` terminent.

**Prouvé** : `GetDisplayConfiguration` (`0x3DAC980`) renvoie
`_failedSimDllLoadConfiguration` (`+0x50`) si l'exception est
`NativePluginLoadException`, sinon `_defaultConfiguration` (`+0x40`) ; c'est
`AllowContinue` de la configuration retenue qui autorise « Continuer ».

---

## 5. Ce qui est local, ce qui est distant

| Donnée | Stockage | Preuve |
|---|---|---|
| Identité joueur | Steam (`AuthTicket`) | `FrontServerIntegration`, `GameServerIntegration` |
| Entitlements | Steam Inventory | `SteamInventory` |
| Rich presence | Steam | `SteamRichPresence` |
| Sauvegardes cloud | Steam Remote Storage | `UncappedSteamRemoteStorageSync` |
| Volumes / options | config utilisateur locale | `VariableRegister` |
| Decks | local + front | `LocalDeckStorage`, `SaveDecks` |
| Télémétrie | front (BI) | `SendBIClient*` |
| Crashs | Bugsnag | `BugsnagCrashReporter` |
| Audio | local (assets Addressables) | `AudioManager`, `MusicManager` |

---

## 6. Limites

- Les callbacks Steam arrivent sur un thread natif ; leur ordre exact par
  rapport à `RunCallbacks` n'est pas prouvé par le code managé.
- `SteamInventory` est entièrement statique : son état survit à un changement
  de scène, ce qui peut masquer un défaut de nettoyage.
- La politique de conflit Steam Cloud / fichier local n'est pas lisible dans
  les stubs.
- Le mixage audio réel dépend des `AudioMixer` Unity, pas du code managé.
- La télémétrie est peuplée par de nombreux appelants ; la liste ci-dessus
  couvre les méthodes du front, pas chaque point d'appel.
- Bugsnag envoie les rapports à un service externe ; aucun test local ne
  prouve la réception.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
