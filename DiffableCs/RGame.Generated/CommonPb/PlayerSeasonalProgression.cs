namespace CommonPb;

public sealed class PlayerSeasonalProgression : IMessage<PlayerSeasonalProgression>, IMessage, IEquatable<PlayerSeasonalProgression>, IDeepCloneable<PlayerSeasonalProgression>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerSeasonalProgression <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<PlayerSeasonalProgression> _parser; //Field offset: 0x0
	public const int SeasonIdFieldNumber = 1; //Field offset: 0x0
	public const int BattlePassFieldNumber = 2; //Field offset: 0x0
	public const int StatSourceFieldNumber = 3; //Field offset: 0x0
	public const int WeeklyQuestsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<WeeklyQuestsProgression> _repeated_weeklyQuests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint seasonId_; //Field offset: 0x18
	private BattlePassState battlePass_; //Field offset: 0x20
	private StatSourceCollection statSource_; //Field offset: 0x28
	private readonly RepeatedField<WeeklyQuestsProgression> weeklyQuests_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public BattlePassState BattlePass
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
	public static MessageParser<PlayerSeasonalProgression> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint SeasonId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public StatSourceCollection StatSource
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeeklyQuestsProgression> WeeklyQuests
	{
		 get { } //Length: 5
	}

	private static PlayerSeasonalProgression() { }

	[DebuggerNonUserCode]
	public PlayerSeasonalProgression() { }

	[DebuggerNonUserCode]
	public PlayerSeasonalProgression(PlayerSeasonalProgression other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerSeasonalProgression Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerSeasonalProgression other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BattlePassState get_BattlePass() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerSeasonalProgression> get_Parser() { }

	public uint get_SeasonId() { }

	public StatSourceCollection get_StatSource() { }

	public RepeatedField<WeeklyQuestsProgression> get_WeeklyQuests() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerSeasonalProgression other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BattlePass(BattlePassState value) { }

	public void set_SeasonId(uint value) { }

	public void set_StatSource(StatSourceCollection value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

