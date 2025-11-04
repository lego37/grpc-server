namespace GamePb;

public sealed class DebugUpdateGameConfigCommand : IMessage<DebugUpdateGameConfigCommand>, IMessage, IEquatable<DebugUpdateGameConfigCommand>, IDeepCloneable<DebugUpdateGameConfigCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugUpdateGameConfigCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugUpdateGameConfigCommand> _parser; //Field offset: 0x0
	public const int GameConfigFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameConfig gameConfig_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameConfig GameConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugUpdateGameConfigCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugUpdateGameConfigCommand() { }

	[DebuggerNonUserCode]
	public DebugUpdateGameConfigCommand() { }

	[DebuggerNonUserCode]
	public DebugUpdateGameConfigCommand(DebugUpdateGameConfigCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugUpdateGameConfigCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugUpdateGameConfigCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConfig get_GameConfig() { }

	public static MessageParser<DebugUpdateGameConfigCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugUpdateGameConfigCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameConfig(GameConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

