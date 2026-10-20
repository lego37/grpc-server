namespace GamePb;

public sealed class GameClientConsumer : IMessage<GameClientConsumer>, IMessage, IEquatable<GameClientConsumer>, IDeepCloneable<GameClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameClientConsumer <.cctor>b__78_0() { }

	}

	internal enum GameClientMessagesOneofCase
	{
		None = 0,
		InputActionsEncoded = 10,
		JoinedGame = 11,
		GameStarted = 12,
		GameEnded = 13,
		LeftGame = 14,
		CreateGameResponse = 15,
		ConnectResponse = 16,
		EndOfGameResponse = 17,
		AiAssignmentNotification = 18,
		DisconnectNotification = 19,
	}

	private static readonly MessageParser<GameClientConsumer> _parser; //Field offset: 0x0
	public const int DisconnectNotificationFieldNumber = 19; //Field offset: 0x0
	public const int AiAssignmentNotificationFieldNumber = 18; //Field offset: 0x0
	public const int EndOfGameResponseFieldNumber = 17; //Field offset: 0x0
	public const int ConnectResponseFieldNumber = 16; //Field offset: 0x0
	public const int CreateGameResponseFieldNumber = 15; //Field offset: 0x0
	public const int LeftGameFieldNumber = 14; //Field offset: 0x0
	public const int GameEndedFieldNumber = 13; //Field offset: 0x0
	public const int GameStartedFieldNumber = 12; //Field offset: 0x0
	public const int JoinedGameFieldNumber = 11; //Field offset: 0x0
	public const int InputActionsEncodedFieldNumber = 10; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object gameClientMessages_; //Field offset: 0x28
	private GameClientMessagesOneofCase gameClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public AIPlayerAssignmentNotification AiAssignmentNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ConnectResponse ConnectResponse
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
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DisconnectNotification DisconnectNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public EndOfGameResponse EndOfGameResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameClientMessagesOneofCase GameClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameEnded GameEnded
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GameStarted GameStarted
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public InputActionsEncoded InputActionsEncoded
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JoinedGame JoinedGame
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LeftGame LeftGame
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
	public static MessageParser<GameClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GameClientConsumer() { }

	[DebuggerNonUserCode]
	public GameClientConsumer() { }

	[DebuggerNonUserCode]
	public GameClientConsumer(GameClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearGameClientMessages() { }

	[DebuggerNonUserCode]
	public override GameClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AIPlayerAssignmentNotification get_AiAssignmentNotification() { }

	public ConnectResponse get_ConnectResponse() { }

	public CreateGameResponse get_CreateGameResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public DisconnectNotification get_DisconnectNotification() { }

	public EndOfGameResponse get_EndOfGameResponse() { }

	public Error get_Error() { }

	public GameClientMessagesOneofCase get_GameClientMessagesCase() { }

	public GameEnded get_GameEnded() { }

	public GameStarted get_GameStarted() { }

	public InputActionsEncoded get_InputActionsEncoded() { }

	public JoinedGame get_JoinedGame() { }

	public LeftGame get_LeftGame() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<GameClientConsumer> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameClientConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiAssignmentNotification(AIPlayerAssignmentNotification value) { }

	public void set_ConnectResponse(ConnectResponse value) { }

	public void set_CreateGameResponse(CreateGameResponse value) { }

	public void set_DisconnectNotification(DisconnectNotification value) { }

	public void set_EndOfGameResponse(EndOfGameResponse value) { }

	public void set_Error(Error value) { }

	public void set_GameEnded(GameEnded value) { }

	public void set_GameStarted(GameStarted value) { }

	public void set_InputActionsEncoded(InputActionsEncoded value) { }

	public void set_JoinedGame(JoinedGame value) { }

	public void set_LeftGame(LeftGame value) { }

	public void set_MessageContext(MessageContext value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

