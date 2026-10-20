namespace GameManagerPb;

public sealed class GameShutdownNotification : IMessage<GameShutdownNotification>, IMessage, IEquatable<GameShutdownNotification>, IDeepCloneable<GameShutdownNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameShutdownNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GameShutdownNotification> _parser; //Field offset: 0x0
	public const int ShutdownGameFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameConnectionInfo shutdownGame_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameShutdownNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public GameConnectionInfo ShutdownGame
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GameShutdownNotification() { }

	[DebuggerNonUserCode]
	public GameShutdownNotification() { }

	[DebuggerNonUserCode]
	public GameShutdownNotification(GameShutdownNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameShutdownNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GameShutdownNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<GameShutdownNotification> get_Parser() { }

	public GameConnectionInfo get_ShutdownGame() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameShutdownNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ShutdownGame(GameConnectionInfo value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

