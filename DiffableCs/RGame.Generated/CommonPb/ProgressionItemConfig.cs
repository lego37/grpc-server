namespace CommonPb;

public sealed class ProgressionItemConfig : IMessage<ProgressionItemConfig>, IMessage, IEquatable<ProgressionItemConfig>, IDeepCloneable<ProgressionItemConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProgressionItemConfig <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ProgressionItemConfig> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int RewardFieldNumber = 2; //Field offset: 0x0
	public const int CriteriaFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint id_; //Field offset: 0x18
	private Reward reward_; //Field offset: 0x20
	private ProgressionCriteria criteria_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public ProgressionCriteria Criteria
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
	public uint Id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProgressionItemConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Reward Reward
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ProgressionItemConfig() { }

	[DebuggerNonUserCode]
	public ProgressionItemConfig() { }

	[DebuggerNonUserCode]
	public ProgressionItemConfig(ProgressionItemConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProgressionItemConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProgressionItemConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ProgressionCriteria get_Criteria() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Id() { }

	public static MessageParser<ProgressionItemConfig> get_Parser() { }

	public Reward get_Reward() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProgressionItemConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Criteria(ProgressionCriteria value) { }

	public void set_Id(uint value) { }

	public void set_Reward(Reward value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

