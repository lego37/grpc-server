namespace CommonPb;

public sealed class MatchmakingQueueRewardConditions : IMessage<MatchmakingQueueRewardConditions>, IMessage, IEquatable<MatchmakingQueueRewardConditions>, IDeepCloneable<MatchmakingQueueRewardConditions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingQueueRewardConditions <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<MatchmakingQueueRewardConditions> _parser; //Field offset: 0x0
	public const int QueueTypeFieldNumber = 1; //Field offset: 0x0
	public const int XpEarnedPerMinuteFieldNumber = 2; //Field offset: 0x0
	public const int XpEarnedMaxFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode queueType_; //Field offset: 0x18
	private double xpEarnedPerMinute_; //Field offset: 0x20
	private double xpEarnedMax_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingQueueRewardConditions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public GameMode QueueType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public double XpEarnedMax
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double XpEarnedPerMinute
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static MatchmakingQueueRewardConditions() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueRewardConditions() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueRewardConditions(MatchmakingQueueRewardConditions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingQueueRewardConditions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingQueueRewardConditions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<MatchmakingQueueRewardConditions> get_Parser() { }

	public GameMode get_QueueType() { }

	public double get_XpEarnedMax() { }

	public double get_XpEarnedPerMinute() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingQueueRewardConditions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_QueueType(GameMode value) { }

	public void set_XpEarnedMax(double value) { }

	public void set_XpEarnedPerMinute(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

