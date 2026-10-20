namespace CommonPb;

public sealed class DailyLoginReward : IMessage<DailyLoginReward>, IMessage, IEquatable<DailyLoginReward>, IDeepCloneable<DailyLoginReward>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyLoginReward <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DailyLoginReward> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int RewardStateFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private DailyLoginRewardTrackKey key_; //Field offset: 0x18
	private DailyLoginRewardItemState rewardState_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DailyLoginRewardTrackKey Key
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyLoginReward> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public DailyLoginRewardItemState RewardState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static DailyLoginReward() { }

	[DebuggerNonUserCode]
	public DailyLoginReward() { }

	[DebuggerNonUserCode]
	public DailyLoginReward(DailyLoginReward other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyLoginReward Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyLoginReward other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public DailyLoginRewardTrackKey get_Key() { }

	public static MessageParser<DailyLoginReward> get_Parser() { }

	public DailyLoginRewardItemState get_RewardState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyLoginReward other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Key(DailyLoginRewardTrackKey value) { }

	public void set_RewardState(DailyLoginRewardItemState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

