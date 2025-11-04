namespace CommonPb;

public sealed class Criterion : IMessage<Criterion>, IMessage, IEquatable<Criterion>, IDeepCloneable<Criterion>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Criterion <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<Criterion> _parser; //Field offset: 0x0
	public const int StatFieldNumber = 1; //Field offset: 0x0
	public const int OperatorFieldNumber = 2; //Field offset: 0x0
	public const int ValueFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private CriterionStat stat_; //Field offset: 0x18
	private CriterionOperator operator_; //Field offset: 0x20
	private ulong value_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public CriterionOperator Operator
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<Criterion> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public CriterionStat Stat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong Value
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static Criterion() { }

	[DebuggerNonUserCode]
	public Criterion() { }

	[DebuggerNonUserCode]
	public Criterion(Criterion other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Criterion Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(Criterion other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public CriterionOperator get_Operator() { }

	public static MessageParser<Criterion> get_Parser() { }

	public CriterionStat get_Stat() { }

	public ulong get_Value() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Criterion other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Operator(CriterionOperator value) { }

	public void set_Stat(CriterionStat value) { }

	public void set_Value(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

