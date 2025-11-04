namespace GamePb;

public sealed class ConnectRequest : IMessage<ConnectRequest>, IMessage, IEquatable<ConnectRequest>, IDeepCloneable<ConnectRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ConnectRequest <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<ConnectRequest> _parser; //Field offset: 0x0
	public const int AiPlayerConnInfoFieldNumber = 7; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 6; //Field offset: 0x0
	public const int FrontSessionHandleFieldNumber = 5; //Field offset: 0x0
	public const int PracticeVsAiInitFieldNumber = 8; //Field offset: 0x0
	public const int SteamAuthTicketFieldNumber = 3; //Field offset: 0x0
	public const int CountryFieldNumber = 4; //Field offset: 0x0
	public const int ClientConfigFieldNumber = 2; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerGameHandle playerHandle_; //Field offset: 0x18
	private ClientConfig clientConfig_; //Field offset: 0x20
	private ByteString steamAuthTicket_; //Field offset: 0x28
	private Country country_; //Field offset: 0x30
	private PlayerSessionHandle frontSessionHandle_; //Field offset: 0x38
	private ServiceHandle frontHandle_; //Field offset: 0x40
	private AIPlayerConnectInfo aiPlayerConnInfo_; //Field offset: 0x48
	private PracticeVsAIInitiation practiceVsAiInit_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public AIPlayerConnectInfo AiPlayerConnInfo
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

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
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerSessionHandle FrontSessionHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConnectRequest> Parser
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
	public PracticeVsAIInitiation PracticeVsAiInit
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

	private static ConnectRequest() { }

	[DebuggerNonUserCode]
	public ConnectRequest() { }

	[DebuggerNonUserCode]
	public ConnectRequest(ConnectRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ConnectRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ConnectRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public AIPlayerConnectInfo get_AiPlayerConnInfo() { }

	public ClientConfig get_ClientConfig() { }

	public Country get_Country() { }

	public static MessageDescriptor get_Descriptor() { }

	public ServiceHandle get_FrontHandle() { }

	public PlayerSessionHandle get_FrontSessionHandle() { }

	public static MessageParser<ConnectRequest> get_Parser() { }

	public PlayerGameHandle get_PlayerHandle() { }

	public PracticeVsAIInitiation get_PracticeVsAiInit() { }

	public ByteString get_SteamAuthTicket() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ConnectRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiPlayerConnInfo(AIPlayerConnectInfo value) { }

	public void set_ClientConfig(ClientConfig value) { }

	public void set_Country(Country value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_FrontSessionHandle(PlayerSessionHandle value) { }

	public void set_PlayerHandle(PlayerGameHandle value) { }

	public void set_PracticeVsAiInit(PracticeVsAIInitiation value) { }

	public void set_SteamAuthTicket(ByteString value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

