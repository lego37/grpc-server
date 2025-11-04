namespace FrontPb;

public sealed class LoginResponse : IMessage<LoginResponse>, IMessage, IEquatable<LoginResponse>, IDeepCloneable<LoginResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LoginResponse <.cctor>b__122_0() { }

	}

	private static readonly MessageParser<LoginResponse> _parser; //Field offset: 0x0
	public const int ABetterChoiceExperimentsFieldNumber = 15; //Field offset: 0x0
	public const int LobbyGameDataFieldNumber = 18; //Field offset: 0x0
	public const int DailyQuestsFieldNumber = 14; //Field offset: 0x0
	public const int DailyLoginRewardsTrackFieldNumber = 19; //Field offset: 0x0
	public const int CurrentSeasonFieldNumber = 13; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 20; //Field offset: 0x0
	public const int FrontSessionHandleFieldNumber = 12; //Field offset: 0x0
	public const int NameRestrictedRegionFieldNumber = 21; //Field offset: 0x0
	public const int ServerFlagsFieldNumber = 11; //Field offset: 0x0
	public const int MatchmakingRegionFieldNumber = 10; //Field offset: 0x0
	public const int AccountCreatedFieldNumber = 9; //Field offset: 0x0
	public const int JudgeLoginDataFieldNumber = 17; //Field offset: 0x0
	public const int FreeUnitRotationFieldNumber = 8; //Field offset: 0x0
	public const int CosmeticLoadoutFieldNumber = 16; //Field offset: 0x0
	public const int UnixServerTimeMillisecondsFieldNumber = 4; //Field offset: 0x0
	public const int StatSourceCollectionsFieldNumber = 7; //Field offset: 0x0
	public const int ProfileDataFieldNumber = 2; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 3; //Field offset: 0x0
	public const int ProgressionProvingGroundsFieldNumber = 6; //Field offset: 0x0
	public const int EnvironmentNameFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<StatSourceCollection> _repeated_statSourceCollections_codec; //Field offset: 0x8
	private static readonly FieldCodec<QuestRuntimeState> _repeated_dailyQuests_codec; //Field offset: 0x10
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_aBetterChoiceExperiments_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProfileData profileData_; //Field offset: 0x18
	private ServiceHandle frontHandle_; //Field offset: 0x20
	private long unixServerTimeMilliseconds_; //Field offset: 0x28
	private string environmentName_; //Field offset: 0x30
	private ProgressionRuntimeState progressionProvingGrounds_; //Field offset: 0x38
	private readonly RepeatedField<StatSourceCollection> statSourceCollections_; //Field offset: 0x40
	private FreeUnitRotationConfig freeUnitRotation_; //Field offset: 0x48
	private bool accountCreated_; //Field offset: 0x50
	private Region matchmakingRegion_; //Field offset: 0x54
	private ServerFlags serverFlags_; //Field offset: 0x58
	private PlayerSessionHandle frontSessionHandle_; //Field offset: 0x60
	private SeasonRuntimeState currentSeason_; //Field offset: 0x68
	private readonly RepeatedField<QuestRuntimeState> dailyQuests_; //Field offset: 0x70
	private readonly RepeatedField<ABetterChoiceExperiment> aBetterChoiceExperiments_; //Field offset: 0x78
	private CosmeticLoadout cosmeticLoadout_; //Field offset: 0x80
	private JudgeLoginData judgeLoginData_; //Field offset: 0x88
	private GameConfig lobbyGameData_; //Field offset: 0x90
	private DailyLoginRewardTrackRuntimeState dailyLoginRewardsTrack_; //Field offset: 0x98
	private PlayerHandleWithName playerHandle_; //Field offset: 0xA0
	private bool nameRestrictedRegion_; //Field offset: 0xA8

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> ABetterChoiceExperiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public bool AccountCreated
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public CosmeticLoadout CosmeticLoadout
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public SeasonRuntimeState CurrentSeason
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackRuntimeState DailyLoginRewardsTrack
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<QuestRuntimeState> DailyQuests
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string EnvironmentName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public FreeUnitRotationConfig FreeUnitRotation
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerSessionHandle FrontSessionHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public JudgeLoginData JudgeLoginData
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameConfig LobbyGameData
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Region MatchmakingRegion
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool NameRestrictedRegion
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageParser<LoginResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ProfileData ProfileData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ProgressionRuntimeState ProgressionProvingGrounds
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ServerFlags ServerFlags
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<StatSourceCollection> StatSourceCollections
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long UnixServerTimeMilliseconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static LoginResponse() { }

	[DebuggerNonUserCode]
	public LoginResponse() { }

	[DebuggerNonUserCode]
	public LoginResponse(LoginResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LoginResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LoginResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<ABetterChoiceExperiment> get_ABetterChoiceExperiments() { }

	public bool get_AccountCreated() { }

	public CosmeticLoadout get_CosmeticLoadout() { }

	public SeasonRuntimeState get_CurrentSeason() { }

	public DailyLoginRewardTrackRuntimeState get_DailyLoginRewardsTrack() { }

	public RepeatedField<QuestRuntimeState> get_DailyQuests() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_EnvironmentName() { }

	public FreeUnitRotationConfig get_FreeUnitRotation() { }

	public ServiceHandle get_FrontHandle() { }

	public PlayerSessionHandle get_FrontSessionHandle() { }

	public JudgeLoginData get_JudgeLoginData() { }

	public GameConfig get_LobbyGameData() { }

	public Region get_MatchmakingRegion() { }

	public bool get_NameRestrictedRegion() { }

	public static MessageParser<LoginResponse> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public ProfileData get_ProfileData() { }

	public ProgressionRuntimeState get_ProgressionProvingGrounds() { }

	public ServerFlags get_ServerFlags() { }

	public RepeatedField<StatSourceCollection> get_StatSourceCollections() { }

	public long get_UnixServerTimeMilliseconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LoginResponse other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AccountCreated(bool value) { }

	public void set_CosmeticLoadout(CosmeticLoadout value) { }

	public void set_CurrentSeason(SeasonRuntimeState value) { }

	public void set_DailyLoginRewardsTrack(DailyLoginRewardTrackRuntimeState value) { }

	public void set_EnvironmentName(string value) { }

	public void set_FreeUnitRotation(FreeUnitRotationConfig value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_FrontSessionHandle(PlayerSessionHandle value) { }

	public void set_JudgeLoginData(JudgeLoginData value) { }

	public void set_LobbyGameData(GameConfig value) { }

	public void set_MatchmakingRegion(Region value) { }

	public void set_NameRestrictedRegion(bool value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	public void set_ProfileData(ProfileData value) { }

	public void set_ProgressionProvingGrounds(ProgressionRuntimeState value) { }

	public void set_ServerFlags(ServerFlags value) { }

	public void set_UnixServerTimeMilliseconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

