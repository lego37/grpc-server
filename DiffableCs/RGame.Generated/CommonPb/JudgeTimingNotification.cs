namespace CommonPb;

public sealed class JudgeTimingNotification : IMessage<JudgeTimingNotification>, IMessage, IEquatable<JudgeTimingNotification>, IDeepCloneable<JudgeTimingNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JudgeTimingNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<JudgeTimingNotification> _parser; //Field offset: 0x0
	public const int InstructionsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<AIS_Instructions> _repeated_instructions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<AIS_Instructions> instructions_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<AIS_Instructions> Instructions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<JudgeTimingNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static JudgeTimingNotification() { }

	[DebuggerNonUserCode]
	public JudgeTimingNotification() { }

	[DebuggerNonUserCode]
	public JudgeTimingNotification(JudgeTimingNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JudgeTimingNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(JudgeTimingNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<AIS_Instructions> get_Instructions() { }

	public static MessageParser<JudgeTimingNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JudgeTimingNotification other) { }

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

