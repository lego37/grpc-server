namespace FrontPb;

public sealed class DebugAddJudgeTimingCommand : IMessage<DebugAddJudgeTimingCommand>, IMessage, IEquatable<DebugAddJudgeTimingCommand>, IDeepCloneable<DebugAddJudgeTimingCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugAddJudgeTimingCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugAddJudgeTimingCommand> _parser; //Field offset: 0x0
	public const int DurationSecondsFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int durationSeconds_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int DurationSeconds
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugAddJudgeTimingCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugAddJudgeTimingCommand() { }

	[DebuggerNonUserCode]
	public DebugAddJudgeTimingCommand() { }

	[DebuggerNonUserCode]
	public DebugAddJudgeTimingCommand(DebugAddJudgeTimingCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugAddJudgeTimingCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugAddJudgeTimingCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_DurationSeconds() { }

	public static MessageParser<DebugAddJudgeTimingCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugAddJudgeTimingCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DurationSeconds(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

