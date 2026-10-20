namespace CommonPb;

public sealed class MatchmakingPartyMember : IMessage<MatchmakingPartyMember>, IMessage, IEquatable<MatchmakingPartyMember>, IDeepCloneable<MatchmakingPartyMember>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingPartyMember <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<MatchmakingPartyMember> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int DeckFieldNumber = 2; //Field offset: 0x0
	public const int FrontHandleFieldNumber = 3; //Field offset: 0x0
	public const int RatingFieldNumber = 4; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 9; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 5; //Field offset: 0x0
	public const int AiDifficultyLevelFieldNumber = 8; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 7; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private Deck deck_; //Field offset: 0x20
	private ServiceHandle frontHandle_; //Field offset: 0x28
	private MatchmakingRating rating_; //Field offset: 0x30
	private ulong featureFlags_; //Field offset: 0x38
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x40
	private int aiDifficultyLevel_; //Field offset: 0x48
	private BICommonFields biCommonFields_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public int AiDifficultyLevel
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
	public ulong FeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ServiceHandle FrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingPartyMember> Parser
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

	private static MatchmakingPartyMember() { }

	[DebuggerNonUserCode]
	public MatchmakingPartyMember() { }

	[DebuggerNonUserCode]
	public MatchmakingPartyMember(MatchmakingPartyMember other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingPartyMember Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingPartyMember other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_AiDifficultyLevel() { }

	public BICommonFields get_BiCommonFields() { }

	public Deck get_Deck() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public ulong get_FeatureFlags() { }

	public ServiceHandle get_FrontHandle() { }

	public static MessageParser<MatchmakingPartyMember> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public MatchmakingRating get_Rating() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingPartyMember other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AiDifficultyLevel(int value) { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_Deck(Deck value) { }

	public void set_FeatureFlags(ulong value) { }

	public void set_FrontHandle(ServiceHandle value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	public void set_Rating(MatchmakingRating value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

