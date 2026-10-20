namespace CommonPb;

public sealed class RewardItemStat : IMessage<RewardItemStat>, IMessage, IEquatable<RewardItemStat>, IDeepCloneable<RewardItemStat>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RewardItemStat <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<RewardItemStat> _parser; //Field offset: 0x0
	public const int StatFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private StatSource stat_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<RewardItemStat> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public StatSource Stat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static RewardItemStat() { }

	[DebuggerNonUserCode]
	public RewardItemStat() { }

	[DebuggerNonUserCode]
	public RewardItemStat(RewardItemStat other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RewardItemStat Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(RewardItemStat other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<RewardItemStat> get_Parser() { }

	public StatSource get_Stat() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RewardItemStat other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Stat(StatSource value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

