namespace GamePb;

public sealed class TargetPriorityFilter : IMessage<TargetPriorityFilter>, IMessage, IEquatable<TargetPriorityFilter>, IDeepCloneable<TargetPriorityFilter>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TargetPriorityFilter <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<TargetPriorityFilter> _parser; //Field offset: 0x0
	public const int FilterFieldNumber = 1; //Field offset: 0x0
	public const int LowThreatFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LabelFilter filter_; //Field offset: 0x18
	private bool lowThreat_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public LabelFilter Filter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public bool LowThreat
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<TargetPriorityFilter> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static TargetPriorityFilter() { }

	[DebuggerNonUserCode]
	public TargetPriorityFilter() { }

	[DebuggerNonUserCode]
	public TargetPriorityFilter(TargetPriorityFilter other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TargetPriorityFilter Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(TargetPriorityFilter other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public LabelFilter get_Filter() { }

	public bool get_LowThreat() { }

	public static MessageParser<TargetPriorityFilter> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TargetPriorityFilter other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Filter(LabelFilter value) { }

	public void set_LowThreat(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

