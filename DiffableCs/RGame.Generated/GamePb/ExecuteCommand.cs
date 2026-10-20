namespace GamePb;

public sealed class ExecuteCommand : IMessage<ExecuteCommand>, IMessage, IEquatable<ExecuteCommand>, IDeepCloneable<ExecuteCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExecuteCommand <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ExecuteCommand> _parser; //Field offset: 0x0
	public const int EntityTypeDataFieldNumber = 1; //Field offset: 0x0
	public const int QueuedFieldNumber = 2; //Field offset: 0x0
	public const int CommandDataFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ExecuteCommandEntityTypeData> _repeated_entityTypeData_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ExecuteCommandEntityTypeData> entityTypeData_; //Field offset: 0x18
	private bool queued_; //Field offset: 0x20
	private CommandData commandData_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public CommandData CommandData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ExecuteCommandEntityTypeData> EntityTypeData
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ExecuteCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public bool Queued
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static ExecuteCommand() { }

	[DebuggerNonUserCode]
	public ExecuteCommand() { }

	[DebuggerNonUserCode]
	public ExecuteCommand(ExecuteCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ExecuteCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ExecuteCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CommandData get_CommandData() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ExecuteCommandEntityTypeData> get_EntityTypeData() { }

	public static MessageParser<ExecuteCommand> get_Parser() { }

	public bool get_Queued() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ExecuteCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CommandData(CommandData value) { }

	public void set_Queued(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

