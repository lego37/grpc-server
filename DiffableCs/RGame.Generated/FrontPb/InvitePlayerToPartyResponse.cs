namespace FrontPb;

public sealed class InvitePlayerToPartyResponse : IMessage<InvitePlayerToPartyResponse>, IMessage, IEquatable<InvitePlayerToPartyResponse>, IDeepCloneable<InvitePlayerToPartyResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InvitePlayerToPartyResponse <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<InvitePlayerToPartyResponse> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ExpiryTimeUnixMillisecondsFieldNumber = 2; //Field offset: 0x0
	public const int AutomatedAcceptanceFieldNumber = 3; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private long expiryTimeUnixMilliseconds_; //Field offset: 0x20
	private bool automatedAcceptance_; //Field offset: 0x28
	private PartyType partyType_; //Field offset: 0x2C

	[DebuggerNonUserCode]
	public bool AutomatedAcceptance
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long ExpiryTimeUnixMilliseconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<InvitePlayerToPartyResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PartyType PartyType
	{
		 get { } //Length: 4
		 set { } //Length: 4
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

	private static InvitePlayerToPartyResponse() { }

	[DebuggerNonUserCode]
	public InvitePlayerToPartyResponse() { }

	[DebuggerNonUserCode]
	public InvitePlayerToPartyResponse(InvitePlayerToPartyResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InvitePlayerToPartyResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InvitePlayerToPartyResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AutomatedAcceptance() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_ExpiryTimeUnixMilliseconds() { }

	public static MessageParser<InvitePlayerToPartyResponse> get_Parser() { }

	public PartyType get_PartyType() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InvitePlayerToPartyResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AutomatedAcceptance(bool value) { }

	public void set_ExpiryTimeUnixMilliseconds(long value) { }

	public void set_PartyType(PartyType value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

