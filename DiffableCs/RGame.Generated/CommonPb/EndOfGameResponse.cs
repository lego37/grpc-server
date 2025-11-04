namespace CommonPb;

public sealed class EndOfGameResponse : IMessage<EndOfGameResponse>, IMessage, IEquatable<EndOfGameResponse>, IDeepCloneable<EndOfGameResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameResponse <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<EndOfGameResponse> _parser; //Field offset: 0x0
	public const int ProgressionFieldNumber = 1; //Field offset: 0x0
	public const int NewRewardsFieldNumber = 2; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 3; //Field offset: 0x0
	public const int PlayerRatingsFieldNumber = 4; //Field offset: 0x0
	public const int GameModeFieldNumber = 5; //Field offset: 0x0
	public const int WinningAllianceIdFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<GrantedNewReward> _repeated_newRewards_codec; //Field offset: 0x8
	private static readonly FieldCodec<MatchmakingRating> _repeated_playerRatings_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerProgression progression_; //Field offset: 0x18
	private readonly RepeatedField<GrantedNewReward> newRewards_; //Field offset: 0x20
	private ulong featureFlags_; //Field offset: 0x28
	private readonly RepeatedField<MatchmakingRating> playerRatings_; //Field offset: 0x30
	private GameMode gameMode_; //Field offset: 0x38
	private uint winningAllianceId_; //Field offset: 0x3C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong FeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<GrantedNewReward> NewRewards
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<EndOfGameResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchmakingRating> PlayerRatings
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public PlayerProgression Progression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint WinningAllianceId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static EndOfGameResponse() { }

	[DebuggerNonUserCode]
	public EndOfGameResponse() { }

	[DebuggerNonUserCode]
	public EndOfGameResponse(EndOfGameResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EndOfGameResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EndOfGameResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FeatureFlags() { }

	public GameMode get_GameMode() { }

	public RepeatedField<GrantedNewReward> get_NewRewards() { }

	public static MessageParser<EndOfGameResponse> get_Parser() { }

	public RepeatedField<MatchmakingRating> get_PlayerRatings() { }

	public PlayerProgression get_Progression() { }

	public uint get_WinningAllianceId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EndOfGameResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FeatureFlags(ulong value) { }

	public void set_GameMode(GameMode value) { }

	public void set_Progression(PlayerProgression value) { }

	public void set_WinningAllianceId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

