namespace PartyPb;

public sealed class PartyTryInviteResponse : IMessage<PartyTryInviteResponse>, IMessage, IEquatable<PartyTryInviteResponse>, IDeepCloneable<PartyTryInviteResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyTryInviteResponse <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<PartyTryInviteResponse> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int CanInviteFieldNumber = 2; //Field offset: 0x0
	public const int AutomaticAcceptanceFieldNumber = 3; //Field offset: 0x0
	public const int RatingFieldNumber = 4; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private bool canInvite_; //Field offset: 0x20
	private bool automaticAcceptance_; //Field offset: 0x21
	private MatchmakingRating rating_; //Field offset: 0x28
	private BICommonFields biCommonFields_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public bool AutomaticAcceptance
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool CanInvite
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
	public static MessageParser<PartyTryInviteResponse> Parser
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

	[DebuggerNonUserCode]
	public MatchmakingRating Rating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PartyTryInviteResponse() { }

	[DebuggerNonUserCode]
	public PartyTryInviteResponse() { }

	[DebuggerNonUserCode]
	public PartyTryInviteResponse(PartyTryInviteResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyTryInviteResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyTryInviteResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AutomaticAcceptance() { }

	public BICommonFields get_BiCommonFields() { }

	public bool get_CanInvite() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PartyTryInviteResponse> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public MatchmakingRating get_Rating() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyTryInviteResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AutomaticAcceptance(bool value) { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_CanInvite(bool value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	public void set_Rating(MatchmakingRating value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

