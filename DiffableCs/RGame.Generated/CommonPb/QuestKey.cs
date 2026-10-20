namespace CommonPb;

public sealed class QuestKey : IMessage<QuestKey>, IMessage, IEquatable<QuestKey>, IDeepCloneable<QuestKey>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal QuestKey <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<QuestKey> _parser; //Field offset: 0x0
	public const int QuestIdFieldNumber = 1; //Field offset: 0x0
	public const int QuestTypeFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint questId_; //Field offset: 0x18
	private QuestType questType_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<QuestKey> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint QuestId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public QuestType QuestType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static QuestKey() { }

	[DebuggerNonUserCode]
	public QuestKey() { }

	[DebuggerNonUserCode]
	public QuestKey(QuestKey other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override QuestKey Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(QuestKey other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<QuestKey> get_Parser() { }

	public uint get_QuestId() { }

	public QuestType get_QuestType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(QuestKey other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_QuestId(uint value) { }

	public void set_QuestType(QuestType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

