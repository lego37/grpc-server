namespace FrontPb;

public sealed class LoginRequest : IMessage<LoginRequest>, IMessage, IEquatable<LoginRequest>, IDeepCloneable<LoginRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LoginRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<LoginRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int DeckFieldNumber = 2; //Field offset: 0x0
	public const int ClientConfigFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private Deck deck_; //Field offset: 0x20
	private ClientConfig clientConfig_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public ClientConfig ClientConfig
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
	public static MessageParser<LoginRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static LoginRequest() { }

	[DebuggerNonUserCode]
	public LoginRequest() { }

	[DebuggerNonUserCode]
	public LoginRequest(LoginRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LoginRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LoginRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ClientConfig get_ClientConfig() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<LoginRequest> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LoginRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClientConfig(ClientConfig value) { }

	public void set_Deck(Deck value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

