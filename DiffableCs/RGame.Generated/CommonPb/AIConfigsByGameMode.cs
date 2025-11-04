namespace CommonPb;

public sealed class AIConfigsByGameMode : IMessage<AIConfigsByGameMode>, IMessage, IEquatable<AIConfigsByGameMode>, IDeepCloneable<AIConfigsByGameMode>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIConfigsByGameMode <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<AIConfigsByGameMode> _parser; //Field offset: 0x0
	public const int GameModeFieldNumber = 1; //Field offset: 0x0
	public const int OpponentAiProfilesByWeightFieldNumber = 2; //Field offset: 0x0
	public const int TeammateAiProfilesByWeightFieldNumber = 3; //Field offset: 0x0
	public const int PgProfilesByWinsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<AIProfileByWeight> _repeated_opponentAiProfilesByWeight_codec; //Field offset: 0x8
	private static readonly FieldCodec<AIProfileByWeight> _repeated_teammateAiProfilesByWeight_codec; //Field offset: 0x10
	private static readonly Codec<UInt32, AIConfig> _map_pgProfilesByWins_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameMode gameMode_; //Field offset: 0x18
	private readonly RepeatedField<AIProfileByWeight> opponentAiProfilesByWeight_; //Field offset: 0x20
	private readonly RepeatedField<AIProfileByWeight> teammateAiProfilesByWeight_; //Field offset: 0x28
	private readonly MapField<UInt32, AIConfig> pgProfilesByWins_; //Field offset: 0x30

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
	public RepeatedField<AIProfileByWeight> OpponentAiProfilesByWeight
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIConfigsByGameMode> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public MapField<UInt32, AIConfig> PgProfilesByWins
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<AIProfileByWeight> TeammateAiProfilesByWeight
	{
		 get { } //Length: 5
	}

	private static AIConfigsByGameMode() { }

	[DebuggerNonUserCode]
	public AIConfigsByGameMode() { }

	[DebuggerNonUserCode]
	public AIConfigsByGameMode(AIConfigsByGameMode other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIConfigsByGameMode Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIConfigsByGameMode other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_GameMode() { }

	public RepeatedField<AIProfileByWeight> get_OpponentAiProfilesByWeight() { }

	public static MessageParser<AIConfigsByGameMode> get_Parser() { }

	public MapField<UInt32, AIConfig> get_PgProfilesByWins() { }

	public RepeatedField<AIProfileByWeight> get_TeammateAiProfilesByWeight() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIConfigsByGameMode other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameMode(GameMode value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

