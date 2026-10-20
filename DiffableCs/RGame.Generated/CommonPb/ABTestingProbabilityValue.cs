namespace CommonPb;

public sealed class ABTestingProbabilityValue : IMessage<ABTestingProbabilityValue>, IMessage, IEquatable<ABTestingProbabilityValue>, IDeepCloneable<ABTestingProbabilityValue>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingProbabilityValue <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ABTestingProbabilityValue> _parser; //Field offset: 0x0
	public const int ValueFieldNumber = 1; //Field offset: 0x0
	public const int MinRatingFieldNumber = 2; //Field offset: 0x0
	public const int MaxRatingFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double value_; //Field offset: 0x18
	private int minRating_; //Field offset: 0x20
	private int maxRating_; //Field offset: 0x24

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int MaxRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int MinRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingProbabilityValue> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public double Value
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static ABTestingProbabilityValue() { }

	[DebuggerNonUserCode]
	public ABTestingProbabilityValue() { }

	[DebuggerNonUserCode]
	public ABTestingProbabilityValue(ABTestingProbabilityValue other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingProbabilityValue Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingProbabilityValue other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_MaxRating() { }

	public int get_MinRating() { }

	public static MessageParser<ABTestingProbabilityValue> get_Parser() { }

	public double get_Value() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingProbabilityValue other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_MaxRating(int value) { }

	public void set_MinRating(int value) { }

	public void set_Value(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

