namespace GamePb;

public sealed class UICommand : IMessage<UICommand>, IMessage, IEquatable<UICommand>, IDeepCloneable<UICommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UICommand <.cctor>b__44_0() { }

	}

	internal enum CommandOneofCase
	{
		None = 0,
		PingCommand = 1,
		EmoteCommand = 2,
		SprayCommand = 3,
		CameraCommand = 4,
	}

	private static readonly MessageParser<UICommand> _parser; //Field offset: 0x0
	public const int PingCommandFieldNumber = 1; //Field offset: 0x0
	public const int EmoteCommandFieldNumber = 2; //Field offset: 0x0
	public const int SprayCommandFieldNumber = 3; //Field offset: 0x0
	public const int CameraCommandFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private object command_; //Field offset: 0x18
	private CommandOneofCase commandCase_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public CameraCommand CameraCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CommandOneofCase CommandCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public EmoteCommand EmoteCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageParser<UICommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PingCommand PingCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public SprayCommand SprayCommand
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static UICommand() { }

	[DebuggerNonUserCode]
	public UICommand() { }

	[DebuggerNonUserCode]
	public UICommand(UICommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearCommand() { }

	[DebuggerNonUserCode]
	public override UICommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(UICommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CameraCommand get_CameraCommand() { }

	public CommandOneofCase get_CommandCase() { }

	public static MessageDescriptor get_Descriptor() { }

	public EmoteCommand get_EmoteCommand() { }

	public static MessageParser<UICommand> get_Parser() { }

	public PingCommand get_PingCommand() { }

	public SprayCommand get_SprayCommand() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(UICommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CameraCommand(CameraCommand value) { }

	public void set_EmoteCommand(EmoteCommand value) { }

	public void set_PingCommand(PingCommand value) { }

	public void set_SprayCommand(SprayCommand value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

