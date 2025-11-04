namespace CommonPb;

public sealed class CurrentDeckResponse : IMessage<CurrentDeckResponse>, IMessage, IEquatable<CurrentDeckResponse>, IDeepCloneable<CurrentDeckResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CurrentDeckResponse <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<CurrentDeckResponse> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int PlayerDeckFieldNumber = 2; //Field offset: 0x0
	public const int BannerIdFieldNumber = 3; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private Deck playerDeck_; //Field offset: 0x20
	private uint bannerId_; //Field offset: 0x28
	private uint portraitId_; //Field offset: 0x2C

	[DebuggerNonUserCode]
	public uint BannerId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<CurrentDeckResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Deck PlayerDeck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint PortraitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static CurrentDeckResponse() { }

	[DebuggerNonUserCode]
	public CurrentDeckResponse() { }

	[DebuggerNonUserCode]
	public CurrentDeckResponse(CurrentDeckResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CurrentDeckResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CurrentDeckResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BannerId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<CurrentDeckResponse> get_Parser() { }

	public Deck get_PlayerDeck() { }

	public PlayerHandle get_PlayerHandle() { }

	public uint get_PortraitId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CurrentDeckResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BannerId(uint value) { }

	public void set_PlayerDeck(Deck value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_PortraitId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

