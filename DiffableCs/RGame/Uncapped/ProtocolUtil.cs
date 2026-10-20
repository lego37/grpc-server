namespace Uncapped;

[Extension]
public static class ProtocolUtil
{
	[CompilerGenerated]
	private struct <>c__DisplayClass35_0
	{
		public ClientGlobalConfigDefinition clientGlobalConfig; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass36_0
	{
		public ClientGlobalConfigDefinition clientGlobalConfig; //Field offset: 0x0

	}

	private struct ExpansionTypeFilter : ITypeFilter
	{

		public override bool Passes(GlobalConfigDefinition globalConfig, uint type) { }

	}

	private interface ITypeFilter
	{

		public bool Passes(GlobalConfigDefinition globalConfig, uint type) { }

	}

	private struct UnitTypeFilter : ITypeFilter
	{

		public override bool Passes(GlobalConfigDefinition globalConfig, uint type) { }

	}

	private struct WorkerTypeFilter : ITypeFilter
	{

		public override bool Passes(GlobalConfigDefinition globalConfig, uint type) { }

	}

	public static string PlayerDebugName; //Field offset: 0x0
	private static readonly Quaternion FlipRotation; //Field offset: 0x8

	private static ProtocolUtil() { }

	[CompilerGenerated]
	internal static void <BuildDynamicGameData>g__Inject|35_0(IToProtoConverter converter, ref <>c__DisplayClass35_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static EntityCast <BuildStaticGameConfig>g__CastCast|39_0(AbilityCastType abilityCast) { }

	[CompilerGenerated]
	internal static void <BuildStaticGameData>g__Inject|36_0(IToProtoConverter converter, ref <>c__DisplayClass36_0 unnamed_param_1) { }

	private static void AddStat(CriterionStatType statType, ulong value, ArmyStatTracker targetArmyTracker) { }

	private static void AddStat(GameAnalyticsStatType statType, ulong value, ArmyGameAnalyticsTracker targetArmyTracker) { }

	private static void AddSubIndexStat(GameAnalyticsStatType statType, uint subIndex, ulong value, ArmyGameAnalyticsTracker targetArmyTracker) { }

	public static GameConfig BuildBaseStaticGameConfig(GameDataConverter baseDataProvider, GlobalConfigDefinition globalConfig) { }

	public static FrontServerConsumer BuildClientCheckVersion() { }

	public static GameServerConsumer BuildConnectRequest(PlayerGameHandle playerHandle, ClientConfig clientConfig) { }

	public static DailyLoginRewardTrackConfig BuildDailyLoginRewardsTrackConfig(IntKey<DailyLoginRewardTrackItem> key) { }

	public static FrontServerConsumer BuildDebugLogin(string playerName, Deck deck, StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics, ClientConfig clientConfig, bool shouldDeleteProfileBeforeLogin) { }

	public static PlayerHandleWithName BuildDebugPlayerHandleWithName() { }

	public static DynamicGameConfig BuildDynamicGameData(GameDataConverter gameModeDataConverter, FrontServerIntegration frontServerIntegration, ClientGlobalConfigDefinition clientGlobalConfig, Cosmetics cosmetics) { }

	public static GameServerConsumer BuildEndGame() { }

	public static GameServerConsumer BuildEndOfGameRequest(GameCompletedEventArgs gameCompletedEvent, GlobalConfigDefinition globalConfig, SimStats simStats) { }

	public static FrontServerConsumer BuildForceMatchmakingBatch() { }

	public static GameConnectionInfo BuildGameConnectionInfo(string gameString) { }

	public static GameHandle BuildGameHandle(string gameName) { }

	public static FrontServerConsumer BuildGetFilteredEnvironmentList() { }

	public static FrontServerConsumer BuildGetGameVersions() { }

	public static GameServerConsumer BuildJoinGame(string gameName, int currentGameFrame, bool reconnecting, bool spectator, PlayerHandle spectatePlayerHandle) { }

	public static FrontServerConsumer BuildJudgePayRequest(int payAmount) { }

	public static GameServerConsumer BuildLeaveGame() { }

	public static MapConfig BuildMapConfig(MapMeta map, string assetRuntimeKey) { }

	public static PlayerGameHandle BuildPlayerGameHandle(uint aiProfileId, PlayerHandleWithName player) { }

	public static PlayerHandle BuildPlayerHandle(SteamId id, bool aliased = false) { }

	public static PlayerHandleWithName BuildPlayerHandleWithName(string playerName, SteamId id, bool aliased = false) { }

	public static ProgressionConfig BuildProgressionConfig(IntKey<ProgressionItem> key) { }

	public static FrontServerConsumer BuildReconileProgressionRequest() { }

	public static FrontServerConsumer BuildReportPayNotification(int payAmount, ulong payOrderId) { }

	public static ServiceHandle BuildServiceHandle(string serviceHandle) { }

	public static GameConfig BuildStaticGameConfig(GameDataConverter gameModeConverter, GlobalConfigDefinition globalConfig, MapMeta map, MapConfig mapConfig, GameMode gameMode) { }

	public static GameData BuildStaticGameData(GameDataConverter gameModeConverter, ClientGlobalConfigDefinition clientGlobalConfig, GlobalConfigDefinition globalConfig, MapMeta map, MapConfig mapConfig, GameMode gameMode) { }

	public static FrontServerConsumer BuildSurvey1CriteriaMet() { }

	public static FrontServerConsumer BuildTutorial01Complete() { }

	public static FrontServerConsumer BuildTutorial02Complete() { }

	public static UnreleasedGameDataConfig BuildUnreleasedGameDataConfig() { }

	public static FrontServerConsumer BuildValidateJudgeLoginRequest() { }

	public static FrontServerConsumer CancelInviteToPartyRequest(PlayerHandle playerHandle) { }

	public static bool ComparePlayerHandles(PlayerHandleWithName handleOne, PlayerHandleWithName handleTwo) { }

	public static bool ComparePlayerHandles(PlayerHandleWithName handleOne, PlayerGameHandle handleTwo) { }

	public static bool ComparePlayerHandles(PlayerGameHandle handleOne, PlayerGameHandle handleTwo) { }

	public static bool ComparePlayerHandles(PlayerHandle handleOne, PlayerHandle handleTwo) { }

	public static LobbyStateUpdateAction CreateChangeGameModeLobbyUpdateAction(GameMode newMode) { }

	public static CreateLobbyRequest CreateCreateLobbyRequest(GameMode gameMode, MatchmakingRating highestRating) { }

	public static FrontServerConsumer CreateGameRequest(GameMode gameMode, GameData gameData, DynamicGameConfig dynamicConfig) { }

	public static GameConnectionInfo CreateInvalidGameConnectionInfo() { }

	public static InvitePlayerToPartyRequest CreateInvitePlayerToPartyRequest(PlayerHandle playerHandle, ServiceHandle frontHandle, PartyType partyType, GameMode gameMode, bool richPresenceJoinRequest = false) { }

	public static LobbyStateUpdateAction CreateKickMemberLobbyUpdateAction(PlayerHandleWithName kickedPlayer) { }

	public static LobbyStateUpdateAction CreateLeaveLobbyUpdateAction() { }

	public static PlayerHandleWithName CreateNewLocalPlayerHandleWithName() { }

	public static LobbyStateUpdateAction CreatePromoteToHostLobbyUpdateAction(PlayerHandleWithName newHost) { }

	public static LobbyStateUpdateAction CreateReadyToStartLobbyGameUpdateAction() { }

	public static LobbyStateUpdateAction CreateTryStartLobbyGameUpdateAction() { }

	public static UpdateLobbyStateRequest CreateUpdateLobbyStateRequest(LobbyStateUpdateAction updateAction) { }

	public static UpdateLobbyStateRequest CreateUpdateLobbyStateRequest(List<LobbyStateUpdateAction> updateActions) { }

	public static LobbyStateUpdateAction CreateUpdateMemberLobbyUpdateAction(PlayerHandleWithName playerToChange, LobbyRole role, int slot, PlayerHandleWithName swapWithPlayer) { }

	public static GameServerConsumer DebugChangeGameInstanceSpeed(int framesPerSecond, float gameSpeed) { }

	public static float DegreesToRadians(float degrees) { }

	public static FrontServerConsumer DisbandPartyNotification() { }

	private static TTracker EnsureAndGetArmyTracker(uint armyId, RepeatedField<TTracker> tracks) { }

	public static int ExtractCurrencyRewardQuantity(Reward reward, IntKey<Entitlement> currencyType) { }

	public static int ExtractCurrencyRewardQuantity(Reward reward, IntKey<Entitlement> currencyType) { }

	public static ulong ExtractNewlyRewardedFeatureFlags(EndOfGameResponse message) { }

	public static void ExtractRewardEntitlements(Reward reward, ref List<IntKey`1<Entitlement>>& items) { }

	public static void ExtractRewardEntitlementsIgnoreBundles(Reward reward, ref List<IntKey`1<Entitlement>>& items) { }

	public static ulong ExtractStatRewardQuantity(Reward reward, CriterionStatType statType) { }

	public static ulong ExtractStatRewardQuantity(Reward reward, CriterionStatType statType) { }

	public static void ExtractUnitRewards(Reward reward, ref List<IntKey`1<Entitlement>>& units) { }

	[Extension]
	public static float3 FlipFloat3(float3 position) { }

	public static long FloorUnixTimeSecondsToUTCDay(long unixTimeSeconds) { }

	public static FrontServerConsumer InvitePlayerToPartyRequest(PlayerHandle playerHandle, ServiceHandle frontHandle, PartyType partyType, GameMode gameMode, bool richPresenceJoinRequest = false) { }

	public static bool IsValid(GameConnectionInfo gameConnectionInfo) { }

	public static FrontServerConsumer JoinMatchmakingQueue(GameMode gameMode) { }

	public static FrontServerConsumer JoinMatchmakingQueueAsParty(GameMode gameMode) { }

	public static FrontServerConsumer LeaveMatchmakingQueue() { }

	private static void MakeAbilityStats(SimStats simStats, GameAnalyticsStatTracker targetStats) { }

	private static void MakeAllUnitTrackStats(ReadOnlySpan<UnitTrack> sourceTrack, GameAnalyticsStatType statType, GameAnalyticsStatTracker targetStats) { }

	private static void MakeAllUnitTypeStats(SimStats simStats, GameAnalyticsStatTracker targetStats) { }

	private static void MakeArmyActionsStats(SimStats simStats, GameAnalyticsStatTracker analyticStats) { }

	private static void MakeConcedeArray(GameAnalyticsStatTracker analyticsStats, GameCompletedEventArgs gameCompletedEvent) { }

	private static void MakeExpansionTimestamps(SimStats simStats, GameAnalyticsStatTracker analyticStats) { }

	public static void MakeResourcesSpentStat(SimStats simStats, GameAnalyticsStatTracker targetStats) { }

	public static void MakeResourcesStat(SimStats simStats, GameStatTracker targetStats) { }

	private static void MakeSupply(SimStats simStats, GameAnalyticsStatTracker analyticStats) { }

	public static void MakeTechStats(SimStats simStats, GameStatTracker targetStats) { }

	private static void MakeTechTimestamps(SimStats simStats, GameAnalyticsStatTracker analyticStats) { }

	private static void MakeUnitTrackStat(GlobalConfigDefinition globalConfig, ReadOnlySpan<UnitTrack> sourceTrack, TFilter filter, CriterionStatType statType, GameStatTracker targetStats) { }

	private static void MakeUnitTypeStats(GlobalConfigDefinition globalConfig, SimStats simStats, GameStatTracker targetStats) { }

	public static FrontServerConsumer PartyInviteReplyRequest(PlayerHandle hostPlayerHandle, bool accepted, PartyType partyType, GameMode gameMode, MatchmakingRating highestRating) { }

	public static float RadiansToDegrees(float degrees) { }

	public static GameServerConsumer ReadyToPlay() { }

	public static long SecondsIntoDayOffset(long unixTimeSeconds) { }

	public static FrontServerConsumer SentRichPresenceJoinRequestNotification(PlayerHandle playerHandle) { }

	[Extension]
	public static Rotation ToProto(Quaternion rotation, Perspective mapPerspective) { }

	[Extension]
	public static AttackModifierConfig ToProto(AttackModifier element) { }

	[Extension]
	public static TargetPriorityFilter[] ToProto(TargetPriorityFilter[] filters) { }

	[Extension]
	public static UInt32[] ToProto(IntKey<TElement>[] keys) { }

	[Extension]
	public static UnitUpgrade ToProto(UnitUpgrade unitUpgrade) { }

	[Extension]
	public static UnitUpgrade[] ToProto(UnitUpgrade[] unitUpgrades) { }

	[Extension]
	public static OutOfCombatUpgrade[] ToProto(OutOfCombatUpgrade[] outOfCombatUpgrades) { }

	[Extension]
	public static SuddenDeathRules[] ToProto(SuddenDeathRules[] suddenDeathRules) { }

	[Extension]
	public static AttackAbilityUpgrade[] ToProto(AttackAbilityUpgrade[] upgrades) { }

	[Extension]
	public static WeaponConfig[] ToProto(WeaponData[] weaponData) { }

	[Extension]
	public static EntityAttributeModifier[] ToProto(GameAttributeModifier[] modifiers) { }

	[Extension]
	public static EntityAttributeModifier ToProto(GameAttributeModifier modifier) { }

	[Extension]
	public static EntityAttribute[] ToProto(GameAttribute[] attributes) { }

	[Extension]
	public static PerformActionConfig[] ToProto(PerformAction[] performActions) { }

	[Extension]
	public static Position ToProto(Vector3 position, Perspective mapPerspective) { }

	[Extension]
	public static ModifierConfig ToProto(Modifier element) { }

	[Extension]
	public static Vector3 ToVector3(Position position, Perspective mapPerspective) { }

	public static bool TryBuildSteamGameRichPresenceJoinRequestedSignal(string connectString, out SteamGameRichPresenceJoinRequestedSignal outSignal) { }

	public static FrontServerConsumer UpdateDeck(Deck deck, StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics) { }

	public static FrontServerConsumer UpdateInGameStatusNotification(bool inGame) { }

}

