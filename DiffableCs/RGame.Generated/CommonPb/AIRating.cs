namespace CommonPb;

public sealed class AIRating : IMessage<AIRating>, IMessage, IEquatable<AIRating>, IDeepCloneable<AIRating>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIRating <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AIRating> _parser; //Field offset: 0x0
	public const int MmrFieldNumber = 1; //Field offset: 0x0
	public const int VarianceFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double mmr_; //Field offset: 0x18
	private double variance_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public double Mmr
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIRating> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public double Variance
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static AIRating() { }

	[DebuggerNonUserCode]
	public AIRating() { }

	[DebuggerNonUserCode]
	public AIRating(AIRating other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIRating Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIRating other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public double get_Mmr() { }

	public static MessageParser<AIRating> get_Parser() { }

	public double get_Variance() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIRating other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Mmr(double value) { }

	public void set_Variance(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

