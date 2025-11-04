namespace CommonPb;

public sealed class GameConnectionInfo : IMessage<GameConnectionInfo>, IMessage, IEquatable<GameConnectionInfo>, IDeepCloneable<GameConnectionInfo>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameConnectionInfo <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<GameConnectionInfo> _parser; //Field offset: 0x0
	public const int AddressFieldNumber = 1; //Field offset: 0x0
	public const int PortFieldNumber = 2; //Field offset: 0x0
	public const int GameHandleFieldNumber = 3; //Field offset: 0x0
	public const int SpectateTargetHandleFieldNumber = 4; //Field offset: 0x0
	public const int GameCreationTimeUnixSFieldNumber = 5; //Field offset: 0x0
	public const int IsSpectatorFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string address_; //Field offset: 0x18
	private int port_; //Field offset: 0x20
	private GameHandle gameHandle_; //Field offset: 0x28
	private PlayerHandle spectateTargetHandle_; //Field offset: 0x30
	private long gameCreationTimeUnixS_; //Field offset: 0x38
	private bool isSpectator_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public string Address
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long GameCreationTimeUnixS
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GameHandle GameHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool IsSpectator
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameConnectionInfo> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public int Port
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PlayerHandle SpectateTargetHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GameConnectionInfo() { }

	[DebuggerNonUserCode]
	public GameConnectionInfo() { }

	[DebuggerNonUserCode]
	public GameConnectionInfo(GameConnectionInfo other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameConnectionInfo Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameConnectionInfo other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_Address() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_GameCreationTimeUnixS() { }

	public GameHandle get_GameHandle() { }

	public bool get_IsSpectator() { }

	public static MessageParser<GameConnectionInfo> get_Parser() { }

	public int get_Port() { }

	public PlayerHandle get_SpectateTargetHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameConnectionInfo other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Address(string value) { }

	public void set_GameCreationTimeUnixS(long value) { }

	public void set_GameHandle(GameHandle value) { }

	public void set_IsSpectator(bool value) { }

	public void set_Port(int value) { }

	public void set_SpectateTargetHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

