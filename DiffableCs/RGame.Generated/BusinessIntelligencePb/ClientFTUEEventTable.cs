namespace BusinessIntelligencePb;

public sealed class ClientFTUEEventTable : IMessage<ClientFTUEEventTable>, IMessage, IEquatable<ClientFTUEEventTable>, IDeepCloneable<ClientFTUEEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientFTUEEventTable <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<ClientFTUEEventTable> _parser; //Field offset: 0x0
	public const int IEventTypeFieldNumber = 12; //Field offset: 0x0
	public const int IPgGamesFieldNumber = 13; //Field offset: 0x0
	public const int IPgWinsFieldNumber = 14; //Field offset: 0x0
	public const int IPostPgGamesFieldNumber = 15; //Field offset: 0x0
	public const int IPostPgWinsFieldNumber = 16; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private FTUEEventType iEventType_; //Field offset: 0x18
	private int iPgGames_; //Field offset: 0x1C
	private int iPgWins_; //Field offset: 0x20
	private int iPostPgGames_; //Field offset: 0x24
	private int iPostPgWins_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public FTUEEventType IEventType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPgGames
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPgWins
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPostPgGames
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int IPostPgWins
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientFTUEEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ClientFTUEEventTable() { }

	[DebuggerNonUserCode]
	public ClientFTUEEventTable() { }

	[DebuggerNonUserCode]
	public ClientFTUEEventTable(ClientFTUEEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientFTUEEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientFTUEEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public FTUEEventType get_IEventType() { }

	public int get_IPgGames() { }

	public int get_IPgWins() { }

	public int get_IPostPgGames() { }

	public int get_IPostPgWins() { }

	public static MessageParser<ClientFTUEEventTable> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientFTUEEventTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IEventType(FTUEEventType value) { }

	public void set_IPgGames(int value) { }

	public void set_IPgWins(int value) { }

	public void set_IPostPgGames(int value) { }

	public void set_IPostPgWins(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

