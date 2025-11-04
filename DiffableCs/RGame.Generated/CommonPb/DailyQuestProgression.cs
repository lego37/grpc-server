namespace CommonPb;

public sealed class DailyQuestProgression : IMessage<DailyQuestProgression>, IMessage, IEquatable<DailyQuestProgression>, IDeepCloneable<DailyQuestProgression>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DailyQuestProgression <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DailyQuestProgression> _parser; //Field offset: 0x0
	public const int QuestFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private QuestStateAndStatSource quest_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DailyQuestProgression> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public QuestStateAndStatSource Quest
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static DailyQuestProgression() { }

	[DebuggerNonUserCode]
	public DailyQuestProgression() { }

	[DebuggerNonUserCode]
	public DailyQuestProgression(DailyQuestProgression other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DailyQuestProgression Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DailyQuestProgression other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DailyQuestProgression> get_Parser() { }

	public QuestStateAndStatSource get_Quest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DailyQuestProgression other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Quest(QuestStateAndStatSource value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

