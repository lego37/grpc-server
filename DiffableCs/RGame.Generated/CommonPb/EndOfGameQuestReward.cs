namespace CommonPb;

public sealed class EndOfGameQuestReward : IMessage<EndOfGameQuestReward>, IMessage, IEquatable<EndOfGameQuestReward>, IDeepCloneable<EndOfGameQuestReward>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameQuestReward <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<EndOfGameQuestReward> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int InstanceIdFieldNumber = 2; //Field offset: 0x0
	public const int RewardStateFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private QuestKey key_; //Field offset: 0x18
	private long instanceId_; //Field offset: 0x20
	private QuestItemState rewardState_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long InstanceId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public QuestKey Key
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfGameQuestReward> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public QuestItemState RewardState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static EndOfGameQuestReward() { }

	[DebuggerNonUserCode]
	public EndOfGameQuestReward() { }

	[DebuggerNonUserCode]
	public EndOfGameQuestReward(EndOfGameQuestReward other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfGameQuestReward Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfGameQuestReward other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_InstanceId() { }

	public QuestKey get_Key() { }

	public static MessageParser<EndOfGameQuestReward> get_Parser() { }

	public QuestItemState get_RewardState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfGameQuestReward other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_InstanceId(long value) { }

	public void set_Key(QuestKey value) { }

	public void set_RewardState(QuestItemState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

