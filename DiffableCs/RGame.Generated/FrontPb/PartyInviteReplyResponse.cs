namespace FrontPb;

public sealed class PartyInviteReplyResponse : IMessage<PartyInviteReplyResponse>, IMessage, IEquatable<PartyInviteReplyResponse>, IDeepCloneable<PartyInviteReplyResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyInviteReplyResponse <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<PartyInviteReplyResponse> _parser; //Field offset: 0x0
	public const int InPartyFieldNumber = 1; //Field offset: 0x0
	public const int MembersFieldNumber = 2; //Field offset: 0x0
	public const int InviterFieldNumber = 3; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 4; //Field offset: 0x0
	public const int ExternalTeamRatingFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<PlayerHandleWithName> _repeated_members_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool inParty_; //Field offset: 0x18
	private readonly RepeatedField<PlayerHandleWithName> members_; //Field offset: 0x20
	private PlayerHandleWithName inviter_; //Field offset: 0x28
	private PartyType partyType_; //Field offset: 0x30
	private int externalTeamRating_; //Field offset: 0x34

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ExternalTeamRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool InParty
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName Inviter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<PlayerHandleWithName> Members
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<PartyInviteReplyResponse> Parser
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

	private static PartyInviteReplyResponse() { }

	[DebuggerNonUserCode]
	public PartyInviteReplyResponse() { }

	[DebuggerNonUserCode]
	public PartyInviteReplyResponse(PartyInviteReplyResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyInviteReplyResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyInviteReplyResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalTeamRating() { }

	public bool get_InParty() { }

	public PlayerHandleWithName get_Inviter() { }

	public RepeatedField<PlayerHandleWithName> get_Members() { }

	public static MessageParser<PartyInviteReplyResponse> get_Parser() { }

	public PartyType get_PartyType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyInviteReplyResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExternalTeamRating(int value) { }

	public void set_InParty(bool value) { }

	public void set_Inviter(PlayerHandleWithName value) { }

	public void set_PartyType(PartyType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

