namespace CommonPb;

public sealed class RewardItemStatList : IMessage<RewardItemStatList>, IMessage, IEquatable<RewardItemStatList>, IDeepCloneable<RewardItemStatList>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RewardItemStatList <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<RewardItemStatList> _parser; //Field offset: 0x0
	public const int ListFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<RewardItemStat> _repeated_list_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<RewardItemStat> list_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<RewardItemStat> List
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<RewardItemStatList> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static RewardItemStatList() { }

	[DebuggerNonUserCode]
	public RewardItemStatList() { }

	[DebuggerNonUserCode]
	public RewardItemStatList(RewardItemStatList other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override RewardItemStatList Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(RewardItemStatList other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<RewardItemStat> get_List() { }

	public static MessageParser<RewardItemStatList> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RewardItemStatList other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

