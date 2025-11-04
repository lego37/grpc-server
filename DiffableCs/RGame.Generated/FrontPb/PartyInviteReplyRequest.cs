namespace FrontPb;

public sealed class PartyInviteReplyRequest : IMessage<PartyInviteReplyRequest>, IMessage, IEquatable<PartyInviteReplyRequest>, IDeepCloneable<PartyInviteReplyRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyInviteReplyRequest <.cctor>b__77_0() { }

	}

	private static readonly MessageParser<PartyInviteReplyRequest> _parser; //Field offset: 0x0
	public const int GameModeFieldNumber = 11; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 10; //Field offset: 0x0
	public const int RatingFieldNumber = 8; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 7; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 12; //Field offset: 0x0
	public const int BannerIdFieldNumber = 5; //Field offset: 0x0
	public const int DeckFieldNumber = 4; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 6; //Field offset: 0x0
	public const int AcceptedFieldNumber = 3; //Field offset: 0x0
	public const int FrontSenderFieldNumber = 2; //Field offset: 0x0
	public const int PartyLeaderHandleFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle partyLeaderHandle_; //Field offset: 0x18
	private PlayerHandleWithName frontSender_; //Field offset: 0x20
	private bool accepted_; //Field offset: 0x28
	private Deck deck_; //Field offset: 0x30
	private uint bannerId_; //Field offset: 0x38
	private uint portraitId_; //Field offset: 0x3C
	private PartyType partyType_; //Field offset: 0x40
	private MatchmakingRating rating_; //Field offset: 0x48
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x50
	private GameMode gameMode_; //Field offset: 0x58
	private BICommonFields biCommonFields_; //Field offset: 0x60

	[DebuggerNonUserCode]
	public bool Accepted
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint BannerId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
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
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName FrontSender
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<PartyInviteReplyRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PlayerHandle PartyLeaderHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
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
	public uint PortraitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingRating Rating
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PartyInviteReplyRequest() { }

	[DebuggerNonUserCode]
	public PartyInviteReplyRequest() { }

	[DebuggerNonUserCode]
	public PartyInviteReplyRequest(PartyInviteReplyRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyInviteReplyRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyInviteReplyRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_Accepted() { }

	public uint get_BannerId() { }

	public BICommonFields get_BiCommonFields() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public PlayerHandleWithName get_FrontSender() { }

	public GameMode get_GameMode() { }

	public static MessageParser<PartyInviteReplyRequest> get_Parser() { }

	public PlayerHandle get_PartyLeaderHandle() { }

	public PartyType get_PartyType() { }

	public uint get_PortraitId() { }

	public MatchmakingRating get_Rating() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyInviteReplyRequest other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Accepted(bool value) { }

	public void set_BannerId(uint value) { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_Deck(Deck value) { }

	public void set_FrontSender(PlayerHandleWithName value) { }

	public void set_GameMode(GameMode value) { }

	public void set_PartyLeaderHandle(PlayerHandle value) { }

	public void set_PartyType(PartyType value) { }

	public void set_PortraitId(uint value) { }

	public void set_Rating(MatchmakingRating value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

