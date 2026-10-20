namespace BusinessIntelligencePb;

public sealed class BIPlayerMMRInfo : IMessage<BIPlayerMMRInfo>, IMessage, IEquatable<BIPlayerMMRInfo>, IDeepCloneable<BIPlayerMMRInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BIPlayerMMRInfo <.cctor>b__72_0() { }

	}

	private static readonly MessageParser<BIPlayerMMRInfo> _parser; //Field offset: 0x0
	public const int FPostGameVarianceFieldNumber = 9; //Field offset: 0x0
	public const int IPostGameExternalMmrFieldNumber = 8; //Field offset: 0x0
	public const int FPostGameInternalMmrFieldNumber = 7; //Field offset: 0x0
	public const int IPostGameLeagueFieldNumber = 6; //Field offset: 0x0
	public const int IPostGameLeaderboardRatingFieldNumber = 10; //Field offset: 0x0
	public const int FPreGameVarianceFieldNumber = 4; //Field offset: 0x0
	public const int IPreGameLeaderboardRatingFieldNumber = 5; //Field offset: 0x0
	public const int IPreGameExternalMmrFieldNumber = 3; //Field offset: 0x0
	public const int FPreGameInternalMmrFieldNumber = 2; //Field offset: 0x0
	public const int IPreGameLeagueFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MatchmakingLeague iPreGameLeague_; //Field offset: 0x18
	private double fPreGameInternalMmr_; //Field offset: 0x20
	private int iPreGameExternalMmr_; //Field offset: 0x28
	private double fPreGameVariance_; //Field offset: 0x30
	private int iPreGameLeaderboardRating_; //Field offset: 0x38
	private MatchmakingLeague iPostGameLeague_; //Field offset: 0x3C
	private double fPostGameInternalMmr_; //Field offset: 0x40
	private int iPostGameExternalMmr_; //Field offset: 0x48
	private double fPostGameVariance_; //Field offset: 0x50
	private int iPostGameLeaderboardRating_; //Field offset: 0x58

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public double FPostGameInternalMmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double FPostGameVariance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double FPreGameInternalMmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double FPreGameVariance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public int IPostGameExternalMmr
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPostGameLeaderboardRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingLeague IPostGameLeague
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPreGameExternalMmr
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPreGameLeaderboardRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingLeague IPreGameLeague
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<BIPlayerMMRInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static BIPlayerMMRInfo() { }

	[DebuggerNonUserCode]
	public BIPlayerMMRInfo() { }

	[DebuggerNonUserCode]
	public BIPlayerMMRInfo(BIPlayerMMRInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BIPlayerMMRInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BIPlayerMMRInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_FPostGameInternalMmr() { }

	public double get_FPostGameVariance() { }

	public double get_FPreGameInternalMmr() { }

	public double get_FPreGameVariance() { }

	public int get_IPostGameExternalMmr() { }

	public int get_IPostGameLeaderboardRating() { }

	public MatchmakingLeague get_IPostGameLeague() { }

	public int get_IPreGameExternalMmr() { }

	public int get_IPreGameLeaderboardRating() { }

	public MatchmakingLeague get_IPreGameLeague() { }

	public static MessageParser<BIPlayerMMRInfo> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BIPlayerMMRInfo other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FPostGameInternalMmr(double value) { }

	public void set_FPostGameVariance(double value) { }

	public void set_FPreGameInternalMmr(double value) { }

	public void set_FPreGameVariance(double value) { }

	public void set_IPostGameExternalMmr(int value) { }

	public void set_IPostGameLeaderboardRating(int value) { }

	public void set_IPostGameLeague(MatchmakingLeague value) { }

	public void set_IPreGameExternalMmr(int value) { }

	public void set_IPreGameLeaderboardRating(int value) { }

	public void set_IPreGameLeague(MatchmakingLeague value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

