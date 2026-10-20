namespace CommonPb;

public sealed class QuestConfig : IMessage<QuestConfig>, IMessage, IEquatable<QuestConfig>, IDeepCloneable<QuestConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal QuestConfig <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<QuestConfig> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int RewardFieldNumber = 2; //Field offset: 0x0
	public const int CriteriaFieldNumber = 3; //Field offset: 0x0
	public const int QueueTypeFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<Reward> _repeated_reward_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint id_; //Field offset: 0x18
	private readonly RepeatedField<Reward> reward_; //Field offset: 0x20
	private ProgressionCriteria criteria_; //Field offset: 0x28
	private GameMode queueType_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public ProgressionCriteria Criteria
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
	public uint Id
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<QuestConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public GameMode QueueType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<Reward> Reward
	{
		 get { } //Length: 5
	}

	private static QuestConfig() { }

	[DebuggerNonUserCode]
	public QuestConfig() { }

	[DebuggerNonUserCode]
	public QuestConfig(QuestConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override QuestConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(QuestConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ProgressionCriteria get_Criteria() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Id() { }

	public static MessageParser<QuestConfig> get_Parser() { }

	public GameMode get_QueueType() { }

	public RepeatedField<Reward> get_Reward() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(QuestConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Criteria(ProgressionCriteria value) { }

	public void set_Id(uint value) { }

	public void set_QueueType(GameMode value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

