namespace CommonPb;

public sealed class GamePlayerInfo : IMessage<GamePlayerInfo>, IMessage, IEquatable<GamePlayerInfo>, IDeepCloneable<GamePlayerInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GamePlayerInfo <.cctor>b__147_0() { }

	}

	private static readonly MessageParser<GamePlayerInfo> _parser; //Field offset: 0x0
	public const int SentEndOfGameRequestFieldNumber = 16; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 18; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 31; //Field offset: 0x0
	public const int ShouldCheckForNewQuestsFieldNumber = 20; //Field offset: 0x0
	public const int PreviousSeasonalXpFieldNumber = 21; //Field offset: 0x0
	public const int EarnedFromMatchXpFieldNumber = 22; //Field offset: 0x0
	public const int QueuedWithFieldNumber = 10; //Field offset: 0x0
	public const int CurrentSeasonalXpFieldNumber = 23; //Field offset: 0x0
	public const int LastErrorFieldNumber = 25; //Field offset: 0x0
	public const int GrantedRewardsFieldNumber = 26; //Field offset: 0x0
	public const int ProgressionLockAcquiredFieldNumber = 27; //Field offset: 0x0
	public const int AbTestExperimentsFieldNumber = 28; //Field offset: 0x0
	public const int ClientStatsFieldNumber = 29; //Field offset: 0x0
	public const int AiDifficultyLevelFieldNumber = 30; //Field offset: 0x0
	public const int PracticeVsAiInitFieldNumber = 24; //Field offset: 0x0
	public const int AiPlayerInfoFieldNumber = 9; //Field offset: 0x0
	public const int BattlePassPaidTrackOwnedFieldNumber = 19; //Field offset: 0x0
	public const int RecentGameHistoryFieldNumber = 8; //Field offset: 0x0
	public const int PlayerGameHandleFieldNumber = 1; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 7; //Field offset: 0x0
	public const int AllianceIdFieldNumber = 3; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 4; //Field offset: 0x0
	public const int ProgressionFieldNumber = 6; //Field offset: 0x0
	public const int DeckFieldNumber = 2; //Field offset: 0x0
	public const int RatingFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<GrantedNewReward> _repeated_grantedRewards_codec; //Field offset: 0x8
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_abTestExperiments_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle playerGameHandle_; //Field offset: 0x18
	private Deck deck_; //Field offset: 0x20
	private uint allianceId_; //Field offset: 0x28
	private uint armyId_; //Field offset: 0x2C
	private MatchmakingRating rating_; //Field offset: 0x30
	private PlayerProgression progression_; //Field offset: 0x38
	private ulong featureFlags_; //Field offset: 0x40
	private RecentGameHistory recentGameHistory_; //Field offset: 0x48
	private AIPlayerInfo aiPlayerInfo_; //Field offset: 0x50
	private PlayersQueuedTogether queuedWith_; //Field offset: 0x58
	private bool sentEndOfGameRequest_; //Field offset: 0x60
	private ServiceHandle frontHandle_; //Field offset: 0x68
	private bool battlePassPaidTrackOwned_; //Field offset: 0x70
	private bool shouldCheckForNewQuests_; //Field offset: 0x71
	private ulong previousSeasonalXp_; //Field offset: 0x78
	private ulong earnedFromMatchXp_; //Field offset: 0x80
	private ulong currentSeasonalXp_; //Field offset: 0x88
	private PracticeVsAIInitiation practiceVsAiInit_; //Field offset: 0x90
	private Error lastError_; //Field offset: 0x94
	private readonly RepeatedField<GrantedNewReward> grantedRewards_; //Field offset: 0x98
	private bool progressionLockAcquired_; //Field offset: 0xA0
	private readonly RepeatedField<ABetterChoiceExperiment> abTestExperiments_; //Field offset: 0xA8
	private ClientStatTracker clientStats_; //Field offset: 0xB0
	private int aiDifficultyLevel_; //Field offset: 0xB8
	private BICommonFields biCommonFields_; //Field offset: 0xC0

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> AbTestExperiments
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	public int AiDifficultyLevel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public AIPlayerInfo AiPlayerInfo
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint AllianceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ArmyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BattlePassPaidTrackOwned
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ClientStatTracker ClientStats
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong CurrentSeasonalXp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public Deck Deck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong EarnedFromMatchXp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	public ulong FeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<GrantedNewReward> GrantedRewards
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	public Error LastError
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageParser<GamePlayerInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle PlayerGameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PracticeVsAIInitiation PracticeVsAiInit
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public ulong PreviousSeasonalXp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public PlayerProgression Progression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool ProgressionLockAcquired
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public PlayersQueuedTogether QueuedWith
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RecentGameHistory RecentGameHistory
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool SentEndOfGameRequest
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool ShouldCheckForNewQuests
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static GamePlayerInfo() { }

	[DebuggerNonUserCode]
	public GamePlayerInfo() { }

	[DebuggerNonUserCode]
	public GamePlayerInfo(GamePlayerInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GamePlayerInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GamePlayerInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<ABetterChoiceExperiment> get_AbTestExperiments() { }

	public int get_AiDifficultyLevel() { }

	public AIPlayerInfo get_AiPlayerInfo() { }

	public uint get_AllianceId() { }

	public uint get_ArmyId() { }

	public bool get_BattlePassPaidTrackOwned() { }

	public BICommonFields get_BiCommonFields() { }

	public ClientStatTracker get_ClientStats() { }

	public ulong get_CurrentSeasonalXp() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_EarnedFromMatchXp() { }

	public ulong get_FeatureFlags() { }

	public ServiceHandle get_FrontHandle() { }

	public RepeatedField<GrantedNewReward> get_GrantedRewards() { }

	public Error get_LastError() { }

	public static MessageParser<GamePlayerInfo> get_Parser() { }

	public PlayerGameHandle get_PlayerGameHandle() { }

	public PracticeVsAIInitiation get_PracticeVsAiInit() { }

	public ulong get_PreviousSeasonalXp() { }

	public PlayerProgression get_Progression() { }

	public bool get_ProgressionLockAcquired() { }

	public PlayersQueuedTogether get_QueuedWith() { }

	public MatchmakingRating get_Rating() { }

	public RecentGameHistory get_RecentGameHistory() { }

	public bool get_SentEndOfGameRequest() { }

	public bool get_ShouldCheckForNewQuests() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GamePlayerInfo other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiDifficultyLevel(int value) { }

	public void set_AiPlayerInfo(AIPlayerInfo value) { }

	public void set_AllianceId(uint value) { }

	public void set_ArmyId(uint value) { }

	public void set_BattlePassPaidTrackOwned(bool value) { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_ClientStats(ClientStatTracker value) { }

	public void set_CurrentSeasonalXp(ulong value) { }

	public void set_Deck(Deck value) { }

	public void set_EarnedFromMatchXp(ulong value) { }

	public void set_FeatureFlags(ulong value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_LastError(Error value) { }

	public void set_PlayerGameHandle(PlayerGameHandle value) { }

	public void set_PracticeVsAiInit(PracticeVsAIInitiation value) { }

	public void set_PreviousSeasonalXp(ulong value) { }

	public void set_Progression(PlayerProgression value) { }

	public void set_ProgressionLockAcquired(bool value) { }

	public void set_QueuedWith(PlayersQueuedTogether value) { }

	public void set_Rating(MatchmakingRating value) { }

	public void set_RecentGameHistory(RecentGameHistory value) { }

	public void set_SentEndOfGameRequest(bool value) { }

	public void set_ShouldCheckForNewQuests(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

