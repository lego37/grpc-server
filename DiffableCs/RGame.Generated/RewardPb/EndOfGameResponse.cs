namespace RewardPb;

public sealed class EndOfGameResponse : IMessage<EndOfGameResponse>, IMessage, IEquatable<EndOfGameResponse>, IDeepCloneable<EndOfGameResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EndOfGameResponse <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<EndOfGameResponse> _parser; //Field offset: 0x0
	public const int ProgressionDataFieldNumber = 1; //Field offset: 0x0
	public const int PlayerRatingsFieldNumber = 2; //Field offset: 0x0
	public const int GameModeFieldNumber = 3; //Field offset: 0x0
	public const int WinningAllianceIdFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<PlayerProgressionData> _repeated_progressionData_codec; //Field offset: 0x8
	private static readonly FieldCodec<MatchmakingRating> _repeated_playerRatings_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<PlayerProgressionData> progressionData_; //Field offset: 0x18
	private readonly RepeatedField<MatchmakingRating> playerRatings_; //Field offset: 0x20
	private GameMode gameMode_; //Field offset: 0x28
	private uint winningAllianceId_; //Field offset: 0x2C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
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
	public RepeatedField<PlayerProgressionData> ProgressionData
	{
		 get { } //Length: 5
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

	public GameMode get_GameMode() { }

	public static MessageParser<EndOfGameResponse> get_Parser() { }

	public RepeatedField<MatchmakingRating> get_PlayerRatings() { }

	public RepeatedField<PlayerProgressionData> get_ProgressionData() { }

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

	public void set_GameMode(GameMode value) { }

	public void set_WinningAllianceId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

