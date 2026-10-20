namespace MatchmakingPb;

public sealed class MatchmakingClientConsumer : IMessage<MatchmakingClientConsumer>, IMessage, IEquatable<MatchmakingClientConsumer>, IDeepCloneable<MatchmakingClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingClientConsumer <.cctor>b__70_0() { }

	}

	internal enum MatchmakingClientMessagesOneofCase
	{
		None = 0,
		MatchmakingUpdate = 10,
		DebugMatchmakingQueueUpdatesNotification = 11,
		CreateGameNotification = 12,
		CurrentDeckRequest = 13,
		MatchmakingUpdateNotification = 14,
		ConnectedHandshakeNotification = 15,
		CreateGameResponse = 16,
		ProbeConnectionNotification = 17,
	}

	private static readonly MessageParser<MatchmakingClientConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MatchmakingUpdateFieldNumber = 10; //Field offset: 0x0
	public const int DebugMatchmakingQueueUpdatesNotificationFieldNumber = 11; //Field offset: 0x0
	public const int CreateGameNotificationFieldNumber = 12; //Field offset: 0x0
	public const int CurrentDeckRequestFieldNumber = 13; //Field offset: 0x0
	public const int MatchmakingUpdateNotificationFieldNumber = 14; //Field offset: 0x0
	public const int ConnectedHandshakeNotificationFieldNumber = 15; //Field offset: 0x0
	public const int CreateGameResponseFieldNumber = 16; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 17; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object matchmakingClientMessages_; //Field offset: 0x28
	private MatchmakingClientMessagesOneofCase matchmakingClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public ConnectedHandshakeNotification ConnectedHandshakeNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateGameNotification CreateGameNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateGameResponse CreateGameResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CurrentDeckRequest CurrentDeckRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugMatchmakingQueueNotification DebugMatchmakingQueueUpdatesNotification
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
	public MatchmakingClientMessagesOneofCase MatchmakingClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdate MatchmakingUpdate
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdateNotification MatchmakingUpdateNotification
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
	public static MessageParser<MatchmakingClientConsumer> Parser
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

	private static MatchmakingClientConsumer() { }

	[DebuggerNonUserCode]
	public MatchmakingClientConsumer() { }

	[DebuggerNonUserCode]
	public MatchmakingClientConsumer(MatchmakingClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearMatchmakingClientMessages() { }

	[DebuggerNonUserCode]
	public override MatchmakingClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ConnectedHandshakeNotification get_ConnectedHandshakeNotification() { }

	public CreateGameNotification get_CreateGameNotification() { }

	public CreateGameResponse get_CreateGameResponse() { }

	public CurrentDeckRequest get_CurrentDeckRequest() { }

	public DebugMatchmakingQueueNotification get_DebugMatchmakingQueueUpdatesNotification() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public MatchmakingClientMessagesOneofCase get_MatchmakingClientMessagesCase() { }

	public MatchmakingQueueUpdate get_MatchmakingUpdate() { }

	public MatchmakingQueueUpdateNotification get_MatchmakingUpdateNotification() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<MatchmakingClientConsumer> get_Parser() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingClientConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ConnectedHandshakeNotification(ConnectedHandshakeNotification value) { }

	public void set_CreateGameNotification(CreateGameNotification value) { }

	public void set_CreateGameResponse(CreateGameResponse value) { }

	public void set_CurrentDeckRequest(CurrentDeckRequest value) { }

	public void set_DebugMatchmakingQueueUpdatesNotification(DebugMatchmakingQueueNotification value) { }

	public void set_Error(Error value) { }

	public void set_MatchmakingUpdate(MatchmakingQueueUpdate value) { }

	public void set_MatchmakingUpdateNotification(MatchmakingQueueUpdateNotification value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

