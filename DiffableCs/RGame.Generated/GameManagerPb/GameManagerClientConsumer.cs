namespace GameManagerPb;

public sealed class GameManagerClientConsumer : IMessage<GameManagerClientConsumer>, IMessage, IEquatable<GameManagerClientConsumer>, IDeepCloneable<GameManagerClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameManagerClientConsumer <.cctor>b__54_0() { }

	}

	internal enum GameManagerClientMessagesOneofCase
	{
		None = 0,
		GameInstanceList = 10,
		CreateGameResponse = 11,
		GetGameVersionsResponse = 12,
		ProbeConnectionNotification = 13,
	}

	private static readonly MessageParser<GameManagerClientConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int GameInstanceListFieldNumber = 10; //Field offset: 0x0
	public const int CreateGameResponseFieldNumber = 11; //Field offset: 0x0
	public const int GetGameVersionsResponseFieldNumber = 12; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 13; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object gameManagerClientMessages_; //Field offset: 0x28
	private GameManagerClientMessagesOneofCase gameManagerClientMessagesCase_; //Field offset: 0x30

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
	public DebugGameInstanceListNotification GameInstanceList
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GameManagerClientMessagesOneofCase GameManagerClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetGameVersionsResponse GetGameVersionsResponse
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
	public static MessageParser<GameManagerClientConsumer> Parser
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

	private static GameManagerClientConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerClientConsumer() { }

	[DebuggerNonUserCode]
	public GameManagerClientConsumer(GameManagerClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearGameManagerClientMessages() { }

	[DebuggerNonUserCode]
	public override GameManagerClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameManagerClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public CreateGameResponse get_CreateGameResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public DebugGameInstanceListNotification get_GameInstanceList() { }

	public GameManagerClientMessagesOneofCase get_GameManagerClientMessagesCase() { }

	public GetGameVersionsResponse get_GetGameVersionsResponse() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<GameManagerClientConsumer> get_Parser() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameManagerClientConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreateGameResponse(CreateGameResponse value) { }

	public void set_Error(Error value) { }

	public void set_GameInstanceList(DebugGameInstanceListNotification value) { }

	public void set_GetGameVersionsResponse(GetGameVersionsResponse value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

