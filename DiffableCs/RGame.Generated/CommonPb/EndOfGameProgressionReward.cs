namespace CommonPb;

public sealed class EndOfGameProgressionReward : IMessage<EndOfGameProgressionReward>, IMessage, IEquatable<EndOfGameProgressionReward>, IDeepCloneable<EndOfGameProgressionReward>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameProgressionReward <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<EndOfGameProgressionReward> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int RewardStateFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionKey key_; //Field offset: 0x18
	private ProgressionItemState rewardState_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ProgressionKey Key
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfGameProgressionReward> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionItemState RewardState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static EndOfGameProgressionReward() { }

	[DebuggerNonUserCode]
	public EndOfGameProgressionReward() { }

	[DebuggerNonUserCode]
	public EndOfGameProgressionReward(EndOfGameProgressionReward other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfGameProgressionReward Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfGameProgressionReward other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ProgressionKey get_Key() { }

	public static MessageParser<EndOfGameProgressionReward> get_Parser() { }

	public ProgressionItemState get_RewardState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfGameProgressionReward other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Key(ProgressionKey value) { }

	public void set_RewardState(ProgressionItemState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

