namespace GameManagerPb;

public sealed class GameManagerInternalGameServerConsumer : IMessage<GameManagerInternalGameServerConsumer>, IMessage, IEquatable<GameManagerInternalGameServerConsumer>, IDeepCloneable<GameManagerInternalGameServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameManagerInternalGameServerConsumer <.cctor>b__58_0() { }

	}

	internal enum GameManagerInternalGameServerMessagesOneofCase
	{
		None = 0,
		CreateGameResponse = 10,
		GameShutdown = 11,
		GetGameVersionResponse = 12,
		GetGameServiceConfigResponse = 13,
		ProbeConnectionNotification = 14,
	}

	private static readonly MessageParser<GameManagerInternalGameServerConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int CreateGameResponseFieldNumber = 10; //Field offset: 0x0
	public const int GameShutdownFieldNumber = 11; //Field offset: 0x0
	public const int GetGameVersionResponseFieldNumber = 12; //Field offset: 0x0
	public const int GetGameServiceConfigResponseFieldNumber = 13; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 14; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object gameManagerInternalGameServerMessages_; //Field offset: 0x28
	private GameManagerInternalGameServerMessagesOneofCase gameManagerInternalGameServerMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public CreateGameResponse CreateGameResponse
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
	public GameManagerInternalGameServerMessagesOneofCase GameManagerInternalGameServerMessagesCase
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
	public GetGameServiceConfigResponse GetGameServiceConfigResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GetGameVersionResponse GetGameVersionResponse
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
	public static MessageParser<GameManagerInternalGameServerConsumer> Parser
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

	private static GameManagerInternalGameServerConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerInternalGameServerConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerInternalGameServerConsumer(GameManagerInternalGameServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearGameManagerInternalGameServerMessages() { }

	[DebuggerNonUserCode]
	public override GameManagerInternalGameServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameManagerInternalGameServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CreateGameResponse get_CreateGameResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public GameManagerInternalGameServerMessagesOneofCase get_GameManagerInternalGameServerMessagesCase() { }

	public GameShutdownNotification get_GameShutdown() { }

	public GetGameServiceConfigResponse get_GetGameServiceConfigResponse() { }

	public GetGameVersionResponse get_GetGameVersionResponse() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<GameManagerInternalGameServerConsumer> get_Parser() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameManagerInternalGameServerConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreateGameResponse(CreateGameResponse value) { }

	public void set_Error(Error value) { }

	public void set_GameShutdown(GameShutdownNotification value) { }

	public void set_GetGameServiceConfigResponse(GetGameServiceConfigResponse value) { }

	public void set_GetGameVersionResponse(GetGameVersionResponse value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

