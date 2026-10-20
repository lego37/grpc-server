namespace GamePb;

public sealed class DebugModifyPlayerControlCommand : IMessage<DebugModifyPlayerControlCommand>, IMessage, IEquatable<DebugModifyPlayerControlCommand>, IDeepCloneable<DebugModifyPlayerControlCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugModifyPlayerControlCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugModifyPlayerControlCommand> _parser; //Field offset: 0x0
	public const int ArmyIdToggleAllControlFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint armyIdToggleAllControl_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public uint ArmyIdToggleAllControl
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugModifyPlayerControlCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugModifyPlayerControlCommand() { }

	[DebuggerNonUserCode]
	public DebugModifyPlayerControlCommand() { }

	[DebuggerNonUserCode]
	public DebugModifyPlayerControlCommand(DebugModifyPlayerControlCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugModifyPlayerControlCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugModifyPlayerControlCommand other) { }

	public uint get_ArmyIdToggleAllControl() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugModifyPlayerControlCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugModifyPlayerControlCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyIdToggleAllControl(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

