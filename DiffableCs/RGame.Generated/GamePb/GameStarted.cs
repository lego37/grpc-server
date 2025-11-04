namespace GamePb;

public sealed class GameStarted : IMessage<GameStarted>, IMessage, IEquatable<GameStarted>, IDeepCloneable<GameStarted>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameStarted <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GameStarted> _parser; //Field offset: 0x0
	public const int GameHandleFieldNumber = 1; //Field offset: 0x0
	public const int ServerStateFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameHandle gameHandle_; //Field offset: 0x18
	private GameInstanceState serverState_; //Field offset: 0x20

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
	public static MessageParser<GameStarted> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public GameInstanceState ServerState
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static GameStarted() { }

	[DebuggerNonUserCode]
	public GameStarted() { }

	[DebuggerNonUserCode]
	public GameStarted(GameStarted other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameStarted Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameStarted other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameHandle get_GameHandle() { }

	public static MessageParser<GameStarted> get_Parser() { }

	public GameInstanceState get_ServerState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameStarted other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameHandle(GameHandle value) { }

	public void set_ServerState(GameInstanceState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

