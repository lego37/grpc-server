namespace CommonPb;

public sealed class WeeklyQuestsProgression : IMessage<WeeklyQuestsProgression>, IMessage, IEquatable<WeeklyQuestsProgression>, IDeepCloneable<WeeklyQuestsProgression>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeeklyQuestsProgression <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<WeeklyQuestsProgression> _parser; //Field offset: 0x0
	public const int QuestsFieldNumber = 1; //Field offset: 0x0
	public const int WeeklyIdFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<QuestStateAndStatSource> _repeated_quests_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<QuestStateAndStatSource> quests_; //Field offset: 0x18
	private uint weeklyId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<WeeklyQuestsProgression> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<QuestStateAndStatSource> Quests
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint WeeklyId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static WeeklyQuestsProgression() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsProgression() { }

	[DebuggerNonUserCode]
	public WeeklyQuestsProgression(WeeklyQuestsProgression other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override WeeklyQuestsProgression Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(WeeklyQuestsProgression other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<WeeklyQuestsProgression> get_Parser() { }

	public RepeatedField<QuestStateAndStatSource> get_Quests() { }

	public uint get_WeeklyId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(WeeklyQuestsProgression other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_WeeklyId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

