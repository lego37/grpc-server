namespace CommonPb;

public sealed class ABTestingLosingBotProbabilityValues : IMessage<ABTestingLosingBotProbabilityValues>, IMessage, IEquatable<ABTestingLosingBotProbabilityValues>, IDeepCloneable<ABTestingLosingBotProbabilityValues>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingLosingBotProbabilityValues <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ABTestingLosingBotProbabilityValues> _parser; //Field offset: 0x0
	public const int ValuesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABTestingProbabilityValue> _repeated_values_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABTestingProbabilityValue> values_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingLosingBotProbabilityValues> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABTestingProbabilityValue> Values
	{
		 get { } //Length: 5
	}

	private static ABTestingLosingBotProbabilityValues() { }

	[DebuggerNonUserCode]
	public ABTestingLosingBotProbabilityValues() { }

	[DebuggerNonUserCode]
	public ABTestingLosingBotProbabilityValues(ABTestingLosingBotProbabilityValues other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingLosingBotProbabilityValues Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingLosingBotProbabilityValues other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ABTestingLosingBotProbabilityValues> get_Parser() { }

	public RepeatedField<ABTestingProbabilityValue> get_Values() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingLosingBotProbabilityValues other) { }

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

