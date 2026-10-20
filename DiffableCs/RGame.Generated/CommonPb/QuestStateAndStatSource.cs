namespace CommonPb;

public sealed class QuestStateAndStatSource : IMessage<QuestStateAndStatSource>, IMessage, IEquatable<QuestStateAndStatSource>, IDeepCloneable<QuestStateAndStatSource>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal QuestStateAndStatSource <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<QuestStateAndStatSource> _parser; //Field offset: 0x0
	public const int StateFieldNumber = 1; //Field offset: 0x0
	public const int StatSourceFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private QuestState state_; //Field offset: 0x18
	private StatSourceCollection statSource_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<QuestStateAndStatSource> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public QuestState State
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public StatSourceCollection StatSource
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static QuestStateAndStatSource() { }

	[DebuggerNonUserCode]
	public QuestStateAndStatSource() { }

	[DebuggerNonUserCode]
	public QuestStateAndStatSource(QuestStateAndStatSource other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override QuestStateAndStatSource Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(QuestStateAndStatSource other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<QuestStateAndStatSource> get_Parser() { }

	public QuestState get_State() { }

	public StatSourceCollection get_StatSource() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(QuestStateAndStatSource other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_State(QuestState value) { }

	public void set_StatSource(StatSourceCollection value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

