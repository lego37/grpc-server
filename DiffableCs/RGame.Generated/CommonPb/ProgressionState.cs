namespace CommonPb;

public sealed class ProgressionState : IMessage<ProgressionState>, IMessage, IEquatable<ProgressionState>, IDeepCloneable<ProgressionState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProgressionState <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ProgressionState> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int ItemsFieldNumber = 2; //Field offset: 0x0
	public const int SourceTypeFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ProgressionItemState> _repeated_items_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionKey key_; //Field offset: 0x18
	private readonly RepeatedField<ProgressionItemState> items_; //Field offset: 0x20
	private ProgressionSourceType sourceType_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProgressionItemState> Items
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ProgressionKey Key
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProgressionState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionSourceType SourceType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ProgressionState() { }

	[DebuggerNonUserCode]
	public ProgressionState() { }

	[DebuggerNonUserCode]
	public ProgressionState(ProgressionState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProgressionState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProgressionState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ProgressionItemState> get_Items() { }

	public ProgressionKey get_Key() { }

	public static MessageParser<ProgressionState> get_Parser() { }

	public ProgressionSourceType get_SourceType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProgressionState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Key(ProgressionKey value) { }

	public void set_SourceType(ProgressionSourceType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

