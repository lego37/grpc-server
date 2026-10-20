namespace GamePb;

public sealed class LabelFilter : IMessage<LabelFilter>, IMessage, IEquatable<LabelFilter>, IDeepCloneable<LabelFilter>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LabelFilter <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<LabelFilter> _parser; //Field offset: 0x0
	public const int RequiredLabelsFieldNumber = 1; //Field offset: 0x0
	public const int UndesirableLabelsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_requiredLabels_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_undesirableLabels_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<UInt32> requiredLabels_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> undesirableLabels_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<LabelFilter> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> RequiredLabels
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> UndesirableLabels
	{
		 get { } //Length: 5
	}

	private static LabelFilter() { }

	[DebuggerNonUserCode]
	public LabelFilter() { }

	[DebuggerNonUserCode]
	public LabelFilter(LabelFilter other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LabelFilter Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(LabelFilter other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<LabelFilter> get_Parser() { }

	public RepeatedField<UInt32> get_RequiredLabels() { }

	public RepeatedField<UInt32> get_UndesirableLabels() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LabelFilter other) { }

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

