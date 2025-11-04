namespace GameManagerPb;

public sealed class GameManagerInternalGameClientConsumer : IMessage<GameManagerInternalGameClientConsumer>, IMessage, IEquatable<GameManagerInternalGameClientConsumer>, IDeepCloneable<GameManagerInternalGameClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameManagerInternalGameClientConsumer <.cctor>b__58_0() { }

	}

	internal enum GameManagerInternalGameClientMessagesOneofCase
	{
		None = 0,
		CreateGameRequest = 10,
		GameShutdown = 11,
		GetGameVersion = 12,
		GetGameServiceConfigRequest = 13,
		ProbeConnectionNotification = 14,
	}

	private static readonly MessageParser<GameManagerInternalGameClientConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int CreateGameRequestFieldNumber = 10; //Field offset: 0x0
	public const int GameShutdownFieldNumber = 11; //Field offset: 0x0
	public const int GetGameVersionFieldNumber = 12; //Field offset: 0x0
	public const int GetGameServiceConfigRequestFieldNumber = 13; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 14; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object gameManagerInternalGameClientMessages_; //Field offset: 0x28
	private GameManagerInternalGameClientMessagesOneofCase gameManagerInternalGameClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public CreateGameRequest CreateGameRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameManagerInternalGameClientMessagesOneofCase GameManagerInternalGameClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameShutdownNotification GameShutdown
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetGameServiceConfigRequest GetGameServiceConfigRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetGameVersion GetGameVersion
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
	public static MessageParser<GameManagerInternalGameClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProbeConnectionNotification ProbeConnectionNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static GameManagerInternalGameClientConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerInternalGameClientConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerInternalGameClientConsumer(GameManagerInternalGameClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearGameManagerInternalGameClientMessages() { }

	[DebuggerNonUserCode]
	public override GameManagerInternalGameClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameManagerInternalGameClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CreateGameRequest get_CreateGameRequest() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public GameManagerInternalGameClientMessagesOneofCase get_GameManagerInternalGameClientMessagesCase() { }

	public GameShutdownNotification get_GameShutdown() { }

	public GetGameServiceConfigRequest get_GetGameServiceConfigRequest() { }

	public GetGameVersion get_GetGameVersion() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<GameManagerInternalGameClientConsumer> get_Parser() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameManagerInternalGameClientConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreateGameRequest(CreateGameRequest value) { }

	public void set_Error(Error value) { }

	public void set_GameShutdown(GameShutdownNotification value) { }

	public void set_GetGameServiceConfigRequest(GetGameServiceConfigRequest value) { }

	public void set_GetGameVersion(GetGameVersion value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

