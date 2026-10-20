namespace FrontPb;

public sealed class InvitePlayerToPartyRequest : IMessage<InvitePlayerToPartyRequest>, IMessage, IEquatable<InvitePlayerToPartyRequest>, IDeepCloneable<InvitePlayerToPartyRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InvitePlayerToPartyRequest <.cctor>b__92_0() { }

	}

	private static readonly MessageParser<InvitePlayerToPartyRequest> _parser; //Field offset: 0x0
	public const int GameConfigParametersFieldNumber = 13; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 17; //Field offset: 0x0
	public const int GameModeFieldNumber = 12; //Field offset: 0x0
	public const int SenderDeckFieldNumber = 11; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 18; //Field offset: 0x0
	public const int CustomGameDataFieldNumber = 10; //Field offset: 0x0
	public const int RegionFieldNumber = 8; //Field offset: 0x0
	public const int RatingFieldNumber = 15; //Field offset: 0x0
	public const int AutomaticAcceptanceFieldNumber = 7; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 14; //Field offset: 0x0
	public const int RichPresenceJoinRequestFieldNumber = 6; //Field offset: 0x0
	public const int FrontSenderFieldNumber = 3; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 2; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private ServiceHandle frontHandle_; //Field offset: 0x20
	private PlayerHandleWithName frontSender_; //Field offset: 0x28
	private bool richPresenceJoinRequest_; //Field offset: 0x30
	private bool automaticAcceptance_; //Field offset: 0x31
	private Region region_; //Field offset: 0x34
	private GameData customGameData_; //Field offset: 0x38
	private Deck senderDeck_; //Field offset: 0x40
	private GameMode gameMode_; //Field offset: 0x48
	private GameConfigParameters gameConfigParameters_; //Field offset: 0x50
	private PartyType partyType_; //Field offset: 0x58
	private MatchmakingRating rating_; //Field offset: 0x60
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x68
	private BICommonFields biCommonFields_; //Field offset: 0x70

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
	public GameData CustomGameData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName FrontSender
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameConfigParameters GameConfigParameters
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
	public static MessageParser<InvitePlayerToPartyRequest> Parser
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
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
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

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool RichPresenceJoinRequest
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public Deck SenderDeck
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static InvitePlayerToPartyRequest() { }

	[DebuggerNonUserCode]
	public InvitePlayerToPartyRequest() { }

	[DebuggerNonUserCode]
	public InvitePlayerToPartyRequest(InvitePlayerToPartyRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InvitePlayerToPartyRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InvitePlayerToPartyRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_AutomaticAcceptance() { }

	public BICommonFields get_BiCommonFields() { }

	public GameData get_CustomGameData() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public ServiceHandle get_FrontHandle() { }

	public PlayerHandleWithName get_FrontSender() { }

	public GameConfigParameters get_GameConfigParameters() { }

	public GameMode get_GameMode() { }

	public static MessageParser<InvitePlayerToPartyRequest> get_Parser() { }

	public PartyType get_PartyType() { }

	public PlayerHandle get_PlayerHandle() { }

	public MatchmakingRating get_Rating() { }

	public Region get_Region() { }

	public bool get_RichPresenceJoinRequest() { }

	public Deck get_SenderDeck() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InvitePlayerToPartyRequest other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AutomaticAcceptance(bool value) { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_CustomGameData(GameData value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_FrontSender(PlayerHandleWithName value) { }

	public void set_GameConfigParameters(GameConfigParameters value) { }

	public void set_GameMode(GameMode value) { }

	public void set_PartyType(PartyType value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Rating(MatchmakingRating value) { }

	public void set_Region(Region value) { }

	public void set_RichPresenceJoinRequest(bool value) { }

	public void set_SenderDeck(Deck value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

