namespace CommonPb;

public sealed class SteamLoginRequestData : IMessage<SteamLoginRequestData>, IMessage, IEquatable<SteamLoginRequestData>, IDeepCloneable<SteamLoginRequestData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SteamLoginRequestData <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<SteamLoginRequestData> _parser; //Field offset: 0x0
	public const int CountryFieldNumber = 7; //Field offset: 0x0
	public const int RegionFieldNumber = 6; //Field offset: 0x0
	public const int PlayerNameFieldNumber = 5; //Field offset: 0x0
	public const int LobbyGameDataHashFieldNumber = 8; //Field offset: 0x0
	public const int DeckFieldNumber = 3; //Field offset: 0x0
	public const int ClientConfigFieldNumber = 4; //Field offset: 0x0
	public const int SteamAuthTicketFieldNumber = 2; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private ByteString steamAuthTicket_; //Field offset: 0x20
	private Deck deck_; //Field offset: 0x28
	private ClientConfig clientConfig_; //Field offset: 0x30
	private string playerName_; //Field offset: 0x38
	private Region region_; //Field offset: 0x40
	private Country country_; //Field offset: 0x48
	private string lobbyGameDataHash_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public ClientConfig ClientConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Country Country
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Deck Deck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string LobbyGameDataHash
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<SteamLoginRequestData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public string PlayerName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ByteString SteamAuthTicket
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static SteamLoginRequestData() { }

	[DebuggerNonUserCode]
	public SteamLoginRequestData() { }

	[DebuggerNonUserCode]
	public SteamLoginRequestData(SteamLoginRequestData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SteamLoginRequestData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SteamLoginRequestData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ClientConfig get_ClientConfig() { }

	public Country get_Country() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LobbyGameDataHash() { }

	public static MessageParser<SteamLoginRequestData> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public string get_PlayerName() { }

	public Region get_Region() { }

	public ByteString get_SteamAuthTicket() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SteamLoginRequestData other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClientConfig(ClientConfig value) { }

	public void set_Country(Country value) { }

	public void set_Deck(Deck value) { }

	public void set_LobbyGameDataHash(string value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_PlayerName(string value) { }

	public void set_Region(Region value) { }

	public void set_SteamAuthTicket(ByteString value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

