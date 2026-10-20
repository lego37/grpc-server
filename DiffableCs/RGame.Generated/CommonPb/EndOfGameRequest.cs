namespace CommonPb;

public sealed class EndOfGameRequest : IMessage<EndOfGameRequest>, IMessage, IEquatable<EndOfGameRequest>, IDeepCloneable<EndOfGameRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameRequest <.cctor>b__112_0() { }

	}

	private static readonly MessageParser<EndOfGameRequest> _parser; //Field offset: 0x0
	public const int IsSuddenDeathFieldNumber = 17; //Field offset: 0x0
	public const int MsPerFrameFieldNumber = 16; //Field offset: 0x0
	public const int ClientStatsFieldNumber = 15; //Field offset: 0x0
	public const int GameAnalyticsStatsFieldNumber = 14; //Field offset: 0x0
	public const int GameStatsFieldNumber = 13; //Field offset: 0x0
	public const int GameEndTimeSFieldNumber = 12; //Field offset: 0x0
	public const int GameStartTimeSFieldNumber = 11; //Field offset: 0x0
	public const int GameModeFieldNumber = 10; //Field offset: 0x0
	public const int WasZombieGameFieldNumber = 18; //Field offset: 0x0
	public const int GameLengthFieldNumber = 8; //Field offset: 0x0
	public const int UpdateRatingFieldNumber = 7; //Field offset: 0x0
	public const int RegionFieldNumber = 9; //Field offset: 0x0
	public const int FrameGameEndedFieldNumber = 3; //Field offset: 0x0
	public const int WinningAllianceIdFieldNumber = 1; //Field offset: 0x0
	public const int FinalChecksumFieldNumber = 2; //Field offset: 0x0
	public const int PlayersFieldNumber = 6; //Field offset: 0x0
	public const int BuildVersionFieldNumber = 5; //Field offset: 0x0
	public const int GameHandleFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<GamePlayerInfo> _repeated_players_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint winningAllianceId_; //Field offset: 0x18
	private ulong finalChecksum_; //Field offset: 0x20
	private uint frameGameEnded_; //Field offset: 0x28
	private GameHandle gameHandle_; //Field offset: 0x30
	private VersionBuild buildVersion_; //Field offset: 0x38
	private readonly RepeatedField<GamePlayerInfo> players_; //Field offset: 0x40
	private bool updateRating_; //Field offset: 0x48
	private uint gameLength_; //Field offset: 0x4C
	private Region region_; //Field offset: 0x50
	private GameMode gameMode_; //Field offset: 0x54
	private long gameStartTimeS_; //Field offset: 0x58
	private long gameEndTimeS_; //Field offset: 0x60
	private GameStatTracker gameStats_; //Field offset: 0x68
	private GameAnalyticsStatTracker gameAnalyticsStats_; //Field offset: 0x70
	private ClientStatTracker clientStats_; //Field offset: 0x78
	private uint msPerFrame_; //Field offset: 0x80
	private bool isSuddenDeath_; //Field offset: 0x84
	private bool wasZombieGame_; //Field offset: 0x85

	[DebuggerNonUserCode]
	public VersionBuild BuildVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ClientStatTracker ClientStats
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
	public ulong FinalChecksum
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint FrameGameEnded
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameAnalyticsStatTracker GameAnalyticsStats
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public long GameEndTimeS
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint GameLength
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long GameStartTimeS
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GameStatTracker GameStats
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool IsSuddenDeath
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint MsPerFrame
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfGameRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<GamePlayerInfo> Players
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool UpdateRating
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool WasZombieGame
	{
		 get { } //Length: 8
		 set { } //Length: 7
	}

	[DebuggerNonUserCode]
	public uint WinningAllianceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static EndOfGameRequest() { }

	[DebuggerNonUserCode]
	public EndOfGameRequest() { }

	[DebuggerNonUserCode]
	public EndOfGameRequest(EndOfGameRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfGameRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfGameRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public VersionBuild get_BuildVersion() { }

	public ClientStatTracker get_ClientStats() { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FinalChecksum() { }

	public uint get_FrameGameEnded() { }

	public GameAnalyticsStatTracker get_GameAnalyticsStats() { }

	public long get_GameEndTimeS() { }

	public GameHandle get_GameHandle() { }

	public uint get_GameLength() { }

	public GameMode get_GameMode() { }

	public long get_GameStartTimeS() { }

	public GameStatTracker get_GameStats() { }

	public bool get_IsSuddenDeath() { }

	public uint get_MsPerFrame() { }

	public static MessageParser<EndOfGameRequest> get_Parser() { }

	public RepeatedField<GamePlayerInfo> get_Players() { }

	public Region get_Region() { }

	public bool get_UpdateRating() { }

	public bool get_WasZombieGame() { }

	public uint get_WinningAllianceId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfGameRequest other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BuildVersion(VersionBuild value) { }

	public void set_ClientStats(ClientStatTracker value) { }

	public void set_FinalChecksum(ulong value) { }

	public void set_FrameGameEnded(uint value) { }

	public void set_GameAnalyticsStats(GameAnalyticsStatTracker value) { }

	public void set_GameEndTimeS(long value) { }

	public void set_GameHandle(GameHandle value) { }

	public void set_GameLength(uint value) { }

	public void set_GameMode(GameMode value) { }

	public void set_GameStartTimeS(long value) { }

	public void set_GameStats(GameStatTracker value) { }

	public void set_IsSuddenDeath(bool value) { }

	public void set_MsPerFrame(uint value) { }

	public void set_Region(Region value) { }

	public void set_UpdateRating(bool value) { }

	public void set_WasZombieGame(bool value) { }

	public void set_WinningAllianceId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

