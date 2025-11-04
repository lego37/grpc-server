namespace BusinessIntelligencePb;

public sealed class QuestProgressionTable : IMessage<QuestProgressionTable>, IMessage, IEquatable<QuestProgressionTable>, IDeepCloneable<QuestProgressionTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal QuestProgressionTable <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<QuestProgressionTable> _parser; //Field offset: 0x0
	public const int ISeasonIdFieldNumber = 7; //Field offset: 0x0
	public const int NProgressFieldNumber = 6; //Field offset: 0x0
	public const int STransactionIdFieldNumber = 5; //Field offset: 0x0
	public const int ICreatedTimeFieldNumber = 8; //Field offset: 0x0
	public const int IInstanceIdFieldNumber = 3; //Field offset: 0x0
	public const int QuestTypeFieldNumber = 4; //Field offset: 0x0
	public const int IQuestIdFieldNumber = 2; //Field offset: 0x0
	public const int SGameIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string sGameId_; //Field offset: 0x18
	private uint iQuestId_; //Field offset: 0x20
	private long iInstanceId_; //Field offset: 0x28
	private QuestType questType_; //Field offset: 0x30
	private string sTransactionId_; //Field offset: 0x38
	private ulong nProgress_; //Field offset: 0x40
	private uint iSeasonId_; //Field offset: 0x48
	private long iCreatedTime_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long ICreatedTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long IInstanceId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint IQuestId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public uint ISeasonId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong NProgress
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<QuestProgressionTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public QuestType QuestType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public string SGameId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string STransactionId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static QuestProgressionTable() { }

	[DebuggerNonUserCode]
	public QuestProgressionTable() { }

	[DebuggerNonUserCode]
	public QuestProgressionTable(QuestProgressionTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override QuestProgressionTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(QuestProgressionTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_ICreatedTime() { }

	public long get_IInstanceId() { }

	public uint get_IQuestId() { }

	public uint get_ISeasonId() { }

	public ulong get_NProgress() { }

	public static MessageParser<QuestProgressionTable> get_Parser() { }

	public QuestType get_QuestType() { }

	public string get_SGameId() { }

	public string get_STransactionId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(QuestProgressionTable other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ICreatedTime(long value) { }

	public void set_IInstanceId(long value) { }

	public void set_IQuestId(uint value) { }

	public void set_ISeasonId(uint value) { }

	public void set_NProgress(ulong value) { }

	public void set_QuestType(QuestType value) { }

	public void set_SGameId(string value) { }

	public void set_STransactionId(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

