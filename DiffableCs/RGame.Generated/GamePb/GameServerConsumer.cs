namespace GamePb;

public sealed class GameServerConsumer : IMessage<GameServerConsumer>, IMessage, IEquatable<GameServerConsumer>, IDeepCloneable<GameServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameServerConsumer <.cctor>b__65_0() { }

	}

	internal enum GameServerMessagesOneofCase
	{
		None = 0,
		JoinGame = 10,
		EndGame = 11,
		LeaveGame = 12,
		PlayerInput = 13,
		DebugChangeGameInstanceSpeed = 14,
		ReadyToPlay = 15,
		ConnectRequest = 16,
		EndOfGameRequest = 17,
	}

	private static readonly MessageParser<GameServerConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int JoinGameFieldNumber = 10; //Field offset: 0x0
	public const int EndGameFieldNumber = 11; //Field offset: 0x0
	public const int LeaveGameFieldNumber = 12; //Field offset: 0x0
	public const int PlayerInputFieldNumber = 13; //Field offset: 0x0
	public const int DebugChangeGameInstanceSpeedFieldNumber = 14; //Field offset: 0x0
	public const int ReadyToPlayFieldNumber = 15; //Field offset: 0x0
	public const int ConnectRequestFieldNumber = 16; //Field offset: 0x0
	public const int EndOfGameRequestFieldNumber = 17; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private object gameServerMessages_; //Field offset: 0x20
	private GameServerMessagesOneofCase gameServerMessagesCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public ConnectRequest ConnectRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public DebugChangeGameInstanceSpeed DebugChangeGameInstanceSpeed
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
	public EndGame EndGame
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public EndOfGameRequest EndOfGameRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public GameServerMessagesOneofCase GameServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public JoinGame JoinGame
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LeaveGame LeaveGame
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
	public static MessageParser<GameServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 69
	}

	[DebuggerNonUserCode]
	public PlayerInput PlayerInput
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public ReadyToPlay ReadyToPlay
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static GameServerConsumer() { }

	[DebuggerNonUserCode]
	public GameServerConsumer() { }

	[DebuggerNonUserCode]
	public GameServerConsumer(GameServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearGameServerMessages() { }

	[DebuggerNonUserCode]
	public override GameServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GameServerConsumer other) { }

	public ConnectRequest get_ConnectRequest() { }

	public DebugChangeGameInstanceSpeed get_DebugChangeGameInstanceSpeed() { }

	public static MessageDescriptor get_Descriptor() { }

	public EndGame get_EndGame() { }

	public EndOfGameRequest get_EndOfGameRequest() { }

	public GameServerMessagesOneofCase get_GameServerMessagesCase() { }

	public JoinGame get_JoinGame() { }

	public LeaveGame get_LeaveGame() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<GameServerConsumer> get_Parser() { }

	public PlayerInput get_PlayerInput() { }

	public ReadyToPlay get_ReadyToPlay() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameServerConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ConnectRequest(ConnectRequest value) { }

	public void set_DebugChangeGameInstanceSpeed(DebugChangeGameInstanceSpeed value) { }

	public void set_EndGame(EndGame value) { }

	public void set_EndOfGameRequest(EndOfGameRequest value) { }

	public void set_JoinGame(JoinGame value) { }

	public void set_LeaveGame(LeaveGame value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_PlayerInput(PlayerInput value) { }

	public void set_ReadyToPlay(ReadyToPlay value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

