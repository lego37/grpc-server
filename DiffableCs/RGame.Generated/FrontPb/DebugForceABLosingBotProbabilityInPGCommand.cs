namespace FrontPb;

public sealed class DebugForceABLosingBotProbabilityInPGCommand : IMessage<DebugForceABLosingBotProbabilityInPGCommand>, IMessage, IEquatable<DebugForceABLosingBotProbabilityInPGCommand>, IDeepCloneable<DebugForceABLosingBotProbabilityInPGCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABLosingBotProbabilityInPGCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceABLosingBotProbabilityInPGCommand> _parser; //Field offset: 0x0
	public const int ProbabilityFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double probability_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABLosingBotProbabilityInPGCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public double Probability
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static DebugForceABLosingBotProbabilityInPGCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABLosingBotProbabilityInPGCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABLosingBotProbabilityInPGCommand(DebugForceABLosingBotProbabilityInPGCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABLosingBotProbabilityInPGCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABLosingBotProbabilityInPGCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugForceABLosingBotProbabilityInPGCommand> get_Parser() { }

	public double get_Probability() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABLosingBotProbabilityInPGCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Probability(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

