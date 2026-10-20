namespace FrontPb;

public sealed class DebugForceABPostGradLosingBotProbCommand : IMessage<DebugForceABPostGradLosingBotProbCommand>, IMessage, IEquatable<DebugForceABPostGradLosingBotProbCommand>, IDeepCloneable<DebugForceABPostGradLosingBotProbCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceABPostGradLosingBotProbCommand <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DebugForceABPostGradLosingBotProbCommand> _parser; //Field offset: 0x0
	public const int ProbMultFieldNumber = 1; //Field offset: 0x0
	public const int ProbConstantFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private double probMult_; //Field offset: 0x18
	private double probConstant_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceABPostGradLosingBotProbCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public double ProbConstant
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	[DebuggerNonUserCode]
	public double ProbMult
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	private static DebugForceABPostGradLosingBotProbCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABPostGradLosingBotProbCommand() { }

	[DebuggerNonUserCode]
	public DebugForceABPostGradLosingBotProbCommand(DebugForceABPostGradLosingBotProbCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceABPostGradLosingBotProbCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceABPostGradLosingBotProbCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugForceABPostGradLosingBotProbCommand> get_Parser() { }

	public double get_ProbConstant() { }

	public double get_ProbMult() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceABPostGradLosingBotProbCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ProbConstant(double value) { }

	public void set_ProbMult(double value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

