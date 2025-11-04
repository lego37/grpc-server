namespace GamePb;

public sealed class CommandData : IMessage<CommandData>, IMessage, IEquatable<CommandData>, IDeepCloneable<CommandData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CommandData <.cctor>b__40_0() { }

	}

	internal enum CommandDataOneofCase
	{
		None = 0,
		InstantCommandData = 1,
		TargetUnitCommandData = 2,
		TargetGroundCommandData = 3,
	}

	private static readonly MessageParser<CommandData> _parser; //Field offset: 0x0
	public const int InstantCommandDataFieldNumber = 1; //Field offset: 0x0
	public const int TargetUnitCommandDataFieldNumber = 2; //Field offset: 0x0
	public const int TargetGroundCommandDataFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object commandData_; //Field offset: 0x18
	private CommandDataOneofCase commandDataCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public CommandDataOneofCase CommandDataCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public InstantCommandData InstantCommandData
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<CommandData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public TargetGroundCommandData TargetGroundCommandData
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public TargetUnitCommandData TargetUnitCommandData
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static CommandData() { }

	[DebuggerNonUserCode]
	public CommandData() { }

	[DebuggerNonUserCode]
	public CommandData(CommandData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearCommandData() { }

	[DebuggerNonUserCode]
	public override CommandData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CommandData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CommandDataOneofCase get_CommandDataCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public InstantCommandData get_InstantCommandData() { }

	public static MessageParser<CommandData> get_Parser() { }

	public TargetGroundCommandData get_TargetGroundCommandData() { }

	public TargetUnitCommandData get_TargetUnitCommandData() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CommandData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_InstantCommandData(InstantCommandData value) { }

	public void set_TargetGroundCommandData(TargetGroundCommandData value) { }

	public void set_TargetUnitCommandData(TargetUnitCommandData value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

