namespace GamePb;

public sealed class AttachUnitArmyAbility : IMessage<AttachUnitArmyAbility>, IMessage, IEquatable<AttachUnitArmyAbility>, IDeepCloneable<AttachUnitArmyAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AttachUnitArmyAbility <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<AttachUnitArmyAbility> _parser; //Field offset: 0x0
	public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
	public const int AttachTargetFilterFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint entityType_; //Field offset: 0x18
	private LabelFilter attachTargetFilter_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public LabelFilter AttachTargetFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint EntityType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AttachUnitArmyAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static AttachUnitArmyAbility() { }

	[DebuggerNonUserCode]
	public AttachUnitArmyAbility() { }

	[DebuggerNonUserCode]
	public AttachUnitArmyAbility(AttachUnitArmyAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AttachUnitArmyAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AttachUnitArmyAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public LabelFilter get_AttachTargetFilter() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_EntityType() { }

	public static MessageParser<AttachUnitArmyAbility> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AttachUnitArmyAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AttachTargetFilter(LabelFilter value) { }

	public void set_EntityType(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

