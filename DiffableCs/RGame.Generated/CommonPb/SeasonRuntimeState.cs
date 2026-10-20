namespace CommonPb;

public sealed class SeasonRuntimeState : IMessage<SeasonRuntimeState>, IMessage, IEquatable<SeasonRuntimeState>, IDeepCloneable<SeasonRuntimeState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SeasonRuntimeState <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<SeasonRuntimeState> _parser; //Field offset: 0x0
	public const int BattlePassFieldNumber = 1; //Field offset: 0x0
	public const int SeasonIdFieldNumber = 2; //Field offset: 0x0
	public const int SeasonStatSourceFieldNumber = 3; //Field offset: 0x0
	public const int WeeklyQuestsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<WeeklyQuestsRuntimeState> _repeated_weeklyQuests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private BattlePassRuntimeState battlePass_; //Field offset: 0x18
	private uint seasonId_; //Field offset: 0x20
	private StatSourceCollection seasonStatSource_; //Field offset: 0x28
	private readonly RepeatedField<WeeklyQuestsRuntimeState> weeklyQuests_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public BattlePassRuntimeState BattlePass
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
	public static MessageParser<SeasonRuntimeState> Parser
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
	public StatSourceCollection SeasonStatSource
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<WeeklyQuestsRuntimeState> WeeklyQuests
	{
		 get { } //Length: 5
	}

	private static SeasonRuntimeState() { }

	[DebuggerNonUserCode]
	public SeasonRuntimeState() { }

	[DebuggerNonUserCode]
	public SeasonRuntimeState(SeasonRuntimeState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SeasonRuntimeState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SeasonRuntimeState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BattlePassRuntimeState get_BattlePass() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SeasonRuntimeState> get_Parser() { }

	public uint get_SeasonId() { }

	public StatSourceCollection get_SeasonStatSource() { }

	public RepeatedField<WeeklyQuestsRuntimeState> get_WeeklyQuests() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SeasonRuntimeState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BattlePass(BattlePassRuntimeState value) { }

	public void set_SeasonId(uint value) { }

	public void set_SeasonStatSource(StatSourceCollection value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

