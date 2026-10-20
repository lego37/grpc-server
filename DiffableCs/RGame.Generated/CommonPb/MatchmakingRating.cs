namespace CommonPb;

public sealed class MatchmakingRating : IMessage<MatchmakingRating>, IMessage, IEquatable<MatchmakingRating>, IDeepCloneable<MatchmakingRating>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingRating <.cctor>b__87_0() { }

	}

	private static readonly MessageParser<MatchmakingRating> _parser; //Field offset: 0x0
	public const int LeaguePrevFieldNumber = 11; //Field offset: 0x0
	public const int GamesPlayedFieldNumber = 8; //Field offset: 0x0
	public const int LeagueFieldNumber = 12; //Field offset: 0x0
	public const int CurrentStreakFieldNumber = 7; //Field offset: 0x0
	public const int UpdatedExternalTeamRatingFieldNumber = 13; //Field offset: 0x0
	public const int GameModeFieldNumber = 6; //Field offset: 0x0
	public const int MinMmrFieldNumber = 5; //Field offset: 0x0
	public const int GamesWonFieldNumber = 9; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 10; //Field offset: 0x0
	public const int ExternalRatingPrevFieldNumber = 3; //Field offset: 0x0
	public const int VarianceFieldNumber = 2; //Field offset: 0x0
	public const int MmrFieldNumber = 1; //Field offset: 0x0
	public const int ExternalRatingFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double mmr_; //Field offset: 0x18
	private double variance_; //Field offset: 0x20
	private int externalRatingPrev_; //Field offset: 0x28
	private int externalRating_; //Field offset: 0x2C
	private double minMmr_; //Field offset: 0x30
	private GameMode gameMode_; //Field offset: 0x38
	private int currentStreak_; //Field offset: 0x3C
	private int gamesPlayed_; //Field offset: 0x40
	private int gamesWon_; //Field offset: 0x44
	private PlayerGameHandle playerHandle_; //Field offset: 0x48
	private MatchmakingLeague leaguePrev_; //Field offset: 0x50
	private MatchmakingLeague league_; //Field offset: 0x54
	private int updatedExternalTeamRating_; //Field offset: 0x58

	[DebuggerNonUserCode]
	public int CurrentStreak
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ExternalRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int ExternalRatingPrev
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
	public int GamesPlayed
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int GamesWon
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingLeague League
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingLeague LeaguePrev
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public double MinMmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double Mmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingRating> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public int UpdatedExternalTeamRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public double Variance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static MatchmakingRating() { }

	[DebuggerNonUserCode]
	public MatchmakingRating() { }

	[DebuggerNonUserCode]
	public MatchmakingRating(MatchmakingRating other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingRating Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingRating other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_CurrentStreak() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalRating() { }

	public int get_ExternalRatingPrev() { }

	public GameMode get_GameMode() { }

	public int get_GamesPlayed() { }

	public int get_GamesWon() { }

	public MatchmakingLeague get_League() { }

	public MatchmakingLeague get_LeaguePrev() { }

	public double get_MinMmr() { }

	public double get_Mmr() { }

	public static MessageParser<MatchmakingRating> get_Parser() { }

	public PlayerGameHandle get_PlayerHandle() { }

	public int get_UpdatedExternalTeamRating() { }

	public double get_Variance() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingRating other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CurrentStreak(int value) { }

	public void set_ExternalRating(int value) { }

	public void set_ExternalRatingPrev(int value) { }

	public void set_GameMode(GameMode value) { }

	public void set_GamesPlayed(int value) { }

	public void set_GamesWon(int value) { }

	public void set_League(MatchmakingLeague value) { }

	public void set_LeaguePrev(MatchmakingLeague value) { }

	public void set_MinMmr(double value) { }

	public void set_Mmr(double value) { }

	public void set_PlayerHandle(PlayerGameHandle value) { }

	public void set_UpdatedExternalTeamRating(int value) { }

	public void set_Variance(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

