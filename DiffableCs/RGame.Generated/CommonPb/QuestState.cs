namespace CommonPb;

public sealed class QuestState : IMessage<QuestState>, IMessage, IEquatable<QuestState>, IDeepCloneable<QuestState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal QuestState <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<QuestState> _parser; //Field offset: 0x0
	public const int InstanceIdFieldNumber = 1; //Field offset: 0x0
	public const int KeyFieldNumber = 2; //Field offset: 0x0
	public const int ItemsFieldNumber = 3; //Field offset: 0x0
	public const int SourceTypeFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<QuestItemState> _repeated_items_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long instanceId_; //Field offset: 0x18
	private QuestKey key_; //Field offset: 0x20
	private readonly RepeatedField<QuestItemState> items_; //Field offset: 0x28
	private ProgressionSourceType sourceType_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long InstanceId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<QuestItemState> Items
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public QuestKey Key
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<QuestState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionSourceType SourceType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static QuestState() { }

	[DebuggerNonUserCode]
	public QuestState() { }

	[DebuggerNonUserCode]
	public QuestState(QuestState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override QuestState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(QuestState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_InstanceId() { }

	public RepeatedField<QuestItemState> get_Items() { }

	public QuestKey get_Key() { }

	public static MessageParser<QuestState> get_Parser() { }

	public ProgressionSourceType get_SourceType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(QuestState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_InstanceId(long value) { }

	public void set_Key(QuestKey value) { }

	public void set_SourceType(ProgressionSourceType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

