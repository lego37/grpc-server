namespace CommonPb;

public sealed class LobbyGameModeConfig : IMessage<LobbyGameModeConfig>, IMessage, IEquatable<LobbyGameModeConfig>, IDeepCloneable<LobbyGameModeConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyGameModeConfig <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<LobbyGameModeConfig> _parser; //Field offset: 0x0
	public const int NumPlayersFieldNumber = 1; //Field offset: 0x0
	public const int NumAlliancesFieldNumber = 2; //Field offset: 0x0
	public const int MaxSpectatorsFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int numPlayers_; //Field offset: 0x18
	private int numAlliances_; //Field offset: 0x1C
	private int maxSpectators_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int MaxSpectators
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int NumAlliances
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int NumPlayers
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyGameModeConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static LobbyGameModeConfig() { }

	[DebuggerNonUserCode]
	public LobbyGameModeConfig() { }

	[DebuggerNonUserCode]
	public LobbyGameModeConfig(LobbyGameModeConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LobbyGameModeConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyGameModeConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_MaxSpectators() { }

	public int get_NumAlliances() { }

	public int get_NumPlayers() { }

	public static MessageParser<LobbyGameModeConfig> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyGameModeConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_MaxSpectators(int value) { }

	public void set_NumAlliances(int value) { }

	public void set_NumPlayers(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

