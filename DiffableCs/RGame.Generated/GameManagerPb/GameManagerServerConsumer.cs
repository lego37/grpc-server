namespace GameManagerPb;

public sealed class GameManagerServerConsumer : IMessage<GameManagerServerConsumer>, IMessage, IEquatable<GameManagerServerConsumer>, IDeepCloneable<GameManagerServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameManagerServerConsumer <.cctor>b__45_0() { }

	}

	internal enum GameManagerServerMessagesOneofCase
	{
		None = 0,
		CreateGameRequest = 10,
		GetGameVersions = 11,
		ProbeConnectionNotification = 12,
	}

	private static readonly MessageParser<GameManagerServerConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int CreateGameRequestFieldNumber = 10; //Field offset: 0x0
	public const int GetGameVersionsFieldNumber = 11; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 12; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private object gameManagerServerMessages_; //Field offset: 0x20
	private GameManagerServerMessagesOneofCase gameManagerServerMessagesCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public CreateGameRequest CreateGameRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public GameManagerServerMessagesOneofCase GameManagerServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetGameVersions GetGameVersions
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameManagerServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ProbeConnectionNotification ProbeConnectionNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static GameManagerServerConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerServerConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerServerConsumer(GameManagerServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearGameManagerServerMessages() { }

	[DebuggerNonUserCode]
	public override GameManagerServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameManagerServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CreateGameRequest get_CreateGameRequest() { }

	public static MessageDescriptor get_Descriptor() { }

	public GameManagerServerMessagesOneofCase get_GameManagerServerMessagesCase() { }

	public GetGameVersions get_GetGameVersions() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<GameManagerServerConsumer> get_Parser() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameManagerServerConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreateGameRequest(CreateGameRequest value) { }

	public void set_GetGameVersions(GetGameVersions value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

