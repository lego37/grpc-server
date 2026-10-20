namespace GamePb;

public sealed class LeftGame : IMessage<LeftGame>, IMessage, IEquatable<LeftGame>, IDeepCloneable<LeftGame>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LeftGame <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<LeftGame> _parser; //Field offset: 0x0
	public const int GameHandleFieldNumber = 1; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 2; //Field offset: 0x0
	public const int ServerStateFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameHandle gameHandle_; //Field offset: 0x18
	private PlayerGameHandle playerHandle_; //Field offset: 0x20
	private GameInstanceState serverState_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<LeftGame> Parser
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
	public GameInstanceState ServerState
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static LeftGame() { }

	[DebuggerNonUserCode]
	public LeftGame() { }

	[DebuggerNonUserCode]
	public LeftGame(LeftGame other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LeftGame Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LeftGame other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameHandle get_GameHandle() { }

	public static MessageParser<LeftGame> get_Parser() { }

	public PlayerGameHandle get_PlayerHandle() { }

	public GameInstanceState get_ServerState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LeftGame other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameHandle(GameHandle value) { }

	public void set_PlayerHandle(PlayerGameHandle value) { }

	public void set_ServerState(GameInstanceState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

