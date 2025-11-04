namespace CommonPb;

public sealed class ProgressionCriteria : IMessage<ProgressionCriteria>, IMessage, IEquatable<ProgressionCriteria>, IDeepCloneable<ProgressionCriteria>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProgressionCriteria <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ProgressionCriteria> _parser; //Field offset: 0x0
	public const int OperatorFieldNumber = 1; //Field offset: 0x0
	public const int CriteriaFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<Criterion> _repeated_criteria_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionOperator operator_; //Field offset: 0x18
	private readonly RepeatedField<Criterion> criteria_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public RepeatedField<Criterion> Criteria
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ProgressionOperator Operator
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProgressionCriteria> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ProgressionCriteria() { }

	[DebuggerNonUserCode]
	public ProgressionCriteria() { }

	[DebuggerNonUserCode]
	public ProgressionCriteria(ProgressionCriteria other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProgressionCriteria Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProgressionCriteria other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<Criterion> get_Criteria() { }

	public static MessageDescriptor get_Descriptor() { }

	public ProgressionOperator get_Operator() { }

	public static MessageParser<ProgressionCriteria> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProgressionCriteria other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Operator(ProgressionOperator value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

