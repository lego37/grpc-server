namespace GamePb;

public sealed class JoinedGame : IMessage<JoinedGame>, IMessage, IEquatable<JoinedGame>, IDeepCloneable<JoinedGame>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JoinedGame <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<JoinedGame> _parser; //Field offset: 0x0
	public const int InputActionsEncodedFieldNumber = 8; //Field offset: 0x0
	public const int GameConnectionInfoFieldNumber = 6; //Field offset: 0x0
	public const int SpectatorFieldNumber = 5; //Field offset: 0x0
	public const int ReconnectedFieldNumber = 9; //Field offset: 0x0
	public const int ServerStateFieldNumber = 3; //Field offset: 0x0
	public const int GameDataEncodedFieldNumber = 4; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 2; //Field offset: 0x0
	public const int GameHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameHandle gameHandle_; //Field offset: 0x18
	private PlayerGameHandle playerHandle_; //Field offset: 0x20
	private GameInstanceState serverState_; //Field offset: 0x28
	private ByteString gameDataEncoded_; //Field offset: 0x30
	private bool spectator_; //Field offset: 0x38
	private GameConnectionInfo gameConnectionInfo_; //Field offset: 0x40
	private ByteString inputActionsEncoded_; //Field offset: 0x48
	private bool reconnected_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameConnectionInfo GameConnectionInfo
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ByteString GameDataEncoded
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ByteString InputActionsEncoded
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<JoinedGame> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerGameHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool Reconnected
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GameInstanceState ServerState
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool Spectator
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static JoinedGame() { }

	[DebuggerNonUserCode]
	public JoinedGame() { }

	[DebuggerNonUserCode]
	public JoinedGame(JoinedGame other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JoinedGame Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(JoinedGame other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConnectionInfo get_GameConnectionInfo() { }

	public ByteString get_GameDataEncoded() { }

	public GameHandle get_GameHandle() { }

	public ByteString get_InputActionsEncoded() { }

	public static MessageParser<JoinedGame> get_Parser() { }

	public PlayerGameHandle get_PlayerHandle() { }

	public bool get_Reconnected() { }

	public GameInstanceState get_ServerState() { }

	public bool get_Spectator() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JoinedGame other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameConnectionInfo(GameConnectionInfo value) { }

	public void set_GameDataEncoded(ByteString value) { }

	public void set_GameHandle(GameHandle value) { }

	public void set_InputActionsEncoded(ByteString value) { }

	public void set_PlayerHandle(PlayerGameHandle value) { }

	public void set_Reconnected(bool value) { }

	public void set_ServerState(GameInstanceState value) { }

	public void set_Spectator(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

