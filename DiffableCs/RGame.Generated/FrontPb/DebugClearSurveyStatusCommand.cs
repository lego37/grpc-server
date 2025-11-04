namespace FrontPb;

public sealed class DebugClearSurveyStatusCommand : IMessage<DebugClearSurveyStatusCommand>, IMessage, IEquatable<DebugClearSurveyStatusCommand>, IDeepCloneable<DebugClearSurveyStatusCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugClearSurveyStatusCommand <.cctor>b__22_0() { }

	}

	private static readonly MessageParser<DebugClearSurveyStatusCommand> _parser; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugClearSurveyStatusCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugClearSurveyStatusCommand() { }

	[DebuggerNonUserCode]
	public DebugClearSurveyStatusCommand() { }

	[DebuggerNonUserCode]
	public DebugClearSurveyStatusCommand(DebugClearSurveyStatusCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugClearSurveyStatusCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugClearSurveyStatusCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugClearSurveyStatusCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugClearSurveyStatusCommand other) { }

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

