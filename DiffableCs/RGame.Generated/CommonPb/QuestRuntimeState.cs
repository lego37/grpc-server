namespace CommonPb;

public sealed class QuestRuntimeState : IMessage<QuestRuntimeState>, IMessage, IEquatable<QuestRuntimeState>, IDeepCloneable<QuestRuntimeState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal QuestRuntimeState <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<QuestRuntimeState> _parser; //Field offset: 0x0
	public const int QuestConfigFieldNumber = 1; //Field offset: 0x0
	public const int QuestStateFieldNumber = 2; //Field offset: 0x0
	public const int OptionalStatSourceFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private QuestConfig questConfig_; //Field offset: 0x18
	private QuestState questState_; //Field offset: 0x20
	private StatSourceCollection optionalStatSource_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public StatSourceCollection OptionalStatSource
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<QuestRuntimeState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public QuestConfig QuestConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public QuestState QuestState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static QuestRuntimeState() { }

	[DebuggerNonUserCode]
	public QuestRuntimeState() { }

	[DebuggerNonUserCode]
	public QuestRuntimeState(QuestRuntimeState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override QuestRuntimeState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(QuestRuntimeState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public StatSourceCollection get_OptionalStatSource() { }

	public static MessageParser<QuestRuntimeState> get_Parser() { }

	public QuestConfig get_QuestConfig() { }

	public QuestState get_QuestState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(QuestRuntimeState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_OptionalStatSource(StatSourceCollection value) { }

	public void set_QuestConfig(QuestConfig value) { }

	public void set_QuestState(QuestState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

