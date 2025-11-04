namespace BusinessIntelligencePb;

public sealed class PlayerMatchmakingInfo : IMessage<PlayerMatchmakingInfo>, IMessage, IEquatable<PlayerMatchmakingInfo>, IDeepCloneable<PlayerMatchmakingInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerMatchmakingInfo <.cctor>b__82_0() { }

	}

	private static readonly MessageParser<PlayerMatchmakingInfo> _parser; //Field offset: 0x0
	public const int IQueueDurationSFieldNumber = 11; //Field offset: 0x0
	public const int TsEnterQueueFieldNumber = 10; //Field offset: 0x0
	public const int ILeaderboardRatingFieldNumber = 9; //Field offset: 0x0
	public const int FVarianceFieldNumber = 8; //Field offset: 0x0
	public const int IExternalMmrFieldNumber = 7; //Field offset: 0x0
	public const int IAiReasonFieldNumber = 12; //Field offset: 0x0
	public const int ILeagueFieldNumber = 5; //Field offset: 0x0
	public const int FInternalMmrFieldNumber = 6; //Field offset: 0x0
	public const int IAlianceIdFieldNumber = 3; //Field offset: 0x0
	public const int IAiProfileIdFieldNumber = 2; //Field offset: 0x0
	public const int IArmyIdFieldNumber = 4; //Field offset: 0x0
	public const int BIsAiFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool bIsAi_; //Field offset: 0x18
	private int iAiProfileId_; //Field offset: 0x1C
	private uint iAlianceId_; //Field offset: 0x20
	private uint iArmyId_; //Field offset: 0x24
	private MatchmakingLeague iLeague_; //Field offset: 0x28
	private double fInternalMmr_; //Field offset: 0x30
	private int iExternalMmr_; //Field offset: 0x38
	private double fVariance_; //Field offset: 0x40
	private int iLeaderboardRating_; //Field offset: 0x48
	private long tsEnterQueue_; //Field offset: 0x50
	private uint iQueueDurationS_; //Field offset: 0x58
	private AIReason iAiReason_; //Field offset: 0x5C

	[DebuggerNonUserCode]
	public bool BIsAi
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public double FInternalMmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double FVariance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public int IAiProfileId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public AIReason IAiReason
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IAlianceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IArmyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IExternalMmr
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int ILeaderboardRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingLeague ILeague
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint IQueueDurationS
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerMatchmakingInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public long TsEnterQueue
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static PlayerMatchmakingInfo() { }

	[DebuggerNonUserCode]
	public PlayerMatchmakingInfo() { }

	[DebuggerNonUserCode]
	public PlayerMatchmakingInfo(PlayerMatchmakingInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerMatchmakingInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerMatchmakingInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_BIsAi() { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_FInternalMmr() { }

	public double get_FVariance() { }

	public int get_IAiProfileId() { }

	public AIReason get_IAiReason() { }

	public uint get_IAlianceId() { }

	public uint get_IArmyId() { }

	public int get_IExternalMmr() { }

	public int get_ILeaderboardRating() { }

	public MatchmakingLeague get_ILeague() { }

	public uint get_IQueueDurationS() { }

	public static MessageParser<PlayerMatchmakingInfo> get_Parser() { }

	public long get_TsEnterQueue() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerMatchmakingInfo other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BIsAi(bool value) { }

	public void set_FInternalMmr(double value) { }

	public void set_FVariance(double value) { }

	public void set_IAiProfileId(int value) { }

	public void set_IAiReason(AIReason value) { }

	public void set_IAlianceId(uint value) { }

	public void set_IArmyId(uint value) { }

	public void set_IExternalMmr(int value) { }

	public void set_ILeaderboardRating(int value) { }

	public void set_ILeague(MatchmakingLeague value) { }

	public void set_IQueueDurationS(uint value) { }

	public void set_TsEnterQueue(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

