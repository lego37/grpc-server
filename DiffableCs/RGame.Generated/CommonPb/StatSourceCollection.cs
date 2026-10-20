namespace CommonPb;

public sealed class StatSourceCollection : IMessage<StatSourceCollection>, IMessage, IEquatable<StatSourceCollection>, IDeepCloneable<StatSourceCollection>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StatSourceCollection <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<StatSourceCollection> _parser; //Field offset: 0x0
	public const int SourceTypeFieldNumber = 1; //Field offset: 0x0
	public const int SourceKeyFieldNumber = 2; //Field offset: 0x0
	public const int StatsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<StatSource> _repeated_stats_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionSourceType sourceType_; //Field offset: 0x18
	private ProgressionKey sourceKey_; //Field offset: 0x20
	private readonly RepeatedField<StatSource> stats_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<StatSourceCollection> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionKey SourceKey
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ProgressionSourceType SourceType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<StatSource> Stats
	{
		 get { } //Length: 5
	}

	private static StatSourceCollection() { }

	[DebuggerNonUserCode]
	public StatSourceCollection() { }

	[DebuggerNonUserCode]
	public StatSourceCollection(StatSourceCollection other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override StatSourceCollection Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(StatSourceCollection other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<StatSourceCollection> get_Parser() { }

	public ProgressionKey get_SourceKey() { }

	public ProgressionSourceType get_SourceType() { }

	public RepeatedField<StatSource> get_Stats() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(StatSourceCollection other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SourceKey(ProgressionKey value) { }

	public void set_SourceType(ProgressionSourceType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

