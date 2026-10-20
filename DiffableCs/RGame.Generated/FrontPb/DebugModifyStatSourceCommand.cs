namespace FrontPb;

public sealed class DebugModifyStatSourceCommand : IMessage<DebugModifyStatSourceCommand>, IMessage, IEquatable<DebugModifyStatSourceCommand>, IDeepCloneable<DebugModifyStatSourceCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugModifyStatSourceCommand <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<DebugModifyStatSourceCommand> _parser; //Field offset: 0x0
	public const int StatFieldNumber = 1; //Field offset: 0x0
	public const int ValueFieldNumber = 2; //Field offset: 0x0
	public const int SourceTypeFieldNumber = 3; //Field offset: 0x0
	public const int ActionFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private CriterionStat stat_; //Field offset: 0x18
	private ulong value_; //Field offset: 0x20
	private ProgressionSourceType sourceType_; //Field offset: 0x28
	private DebugModifyStatType action_; //Field offset: 0x2C

	[DebuggerNonUserCode]
	public DebugModifyStatType Action
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugModifyStatSourceCommand> Parser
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

	[DebuggerNonUserCode]
	public CriterionStat Stat
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ulong Value
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DebugModifyStatSourceCommand() { }

	[DebuggerNonUserCode]
	public DebugModifyStatSourceCommand() { }

	[DebuggerNonUserCode]
	public DebugModifyStatSourceCommand(DebugModifyStatSourceCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugModifyStatSourceCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugModifyStatSourceCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public DebugModifyStatType get_Action() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugModifyStatSourceCommand> get_Parser() { }

	public ProgressionSourceType get_SourceType() { }

	public CriterionStat get_Stat() { }

	public ulong get_Value() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugModifyStatSourceCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Action(DebugModifyStatType value) { }

	public void set_SourceType(ProgressionSourceType value) { }

	public void set_Stat(CriterionStat value) { }

	public void set_Value(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

