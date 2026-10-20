namespace FrontPb;

public sealed class ChangeLobbyGameMode : IMessage<ChangeLobbyGameMode>, IMessage, IEquatable<ChangeLobbyGameMode>, IDeepCloneable<ChangeLobbyGameMode>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ChangeLobbyGameMode <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ChangeLobbyGameMode> _parser; //Field offset: 0x0
	public const int NewModeFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode newMode_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameMode NewMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ChangeLobbyGameMode> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ChangeLobbyGameMode() { }

	[DebuggerNonUserCode]
	public ChangeLobbyGameMode() { }

	[DebuggerNonUserCode]
	public ChangeLobbyGameMode(ChangeLobbyGameMode other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ChangeLobbyGameMode Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ChangeLobbyGameMode other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_NewMode() { }

	public static MessageParser<ChangeLobbyGameMode> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ChangeLobbyGameMode other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_NewMode(GameMode value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

