namespace GamePb;

public sealed class TargetAbilityConstraint : IMessage<TargetAbilityConstraint>, IMessage, IEquatable<TargetAbilityConstraint>, IDeepCloneable<TargetAbilityConstraint>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TargetAbilityConstraint <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<TargetAbilityConstraint> _parser; //Field offset: 0x0
	public const int RequiredFilterFieldNumber = 1; //Field offset: 0x0
	public const int TargetFilterFieldNumber = 2; //Field offset: 0x0
	public const int RangeFieldNumber = 3; //Field offset: 0x0
	public const int ActivatedArmyFilterFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LabelFilter requiredFilter_; //Field offset: 0x18
	private LabelFilter targetFilter_; //Field offset: 0x20
	private long range_; //Field offset: 0x28
	private uint activatedArmyFilter_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public uint ActivatedArmyFilter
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
	public static MessageParser<TargetAbilityConstraint> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long Range
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public LabelFilter RequiredFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LabelFilter TargetFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static TargetAbilityConstraint() { }

	[DebuggerNonUserCode]
	public TargetAbilityConstraint() { }

	[DebuggerNonUserCode]
	public TargetAbilityConstraint(TargetAbilityConstraint other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TargetAbilityConstraint Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(TargetAbilityConstraint other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_ActivatedArmyFilter() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<TargetAbilityConstraint> get_Parser() { }

	public long get_Range() { }

	public LabelFilter get_RequiredFilter() { }

	public LabelFilter get_TargetFilter() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TargetAbilityConstraint other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ActivatedArmyFilter(uint value) { }

	public void set_Range(long value) { }

	public void set_RequiredFilter(LabelFilter value) { }

	public void set_TargetFilter(LabelFilter value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

