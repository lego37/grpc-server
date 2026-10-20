namespace GamePb;

public sealed class GrantImmunityArmyAbility : IMessage<GrantImmunityArmyAbility>, IMessage, IEquatable<GrantImmunityArmyAbility>, IDeepCloneable<GrantImmunityArmyAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GrantImmunityArmyAbility <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GrantImmunityArmyAbility> _parser; //Field offset: 0x0
	public const int ImmunityTargetFilterFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LabelFilter immunityTargetFilter_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public LabelFilter ImmunityTargetFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GrantImmunityArmyAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GrantImmunityArmyAbility() { }

	[DebuggerNonUserCode]
	public GrantImmunityArmyAbility() { }

	[DebuggerNonUserCode]
	public GrantImmunityArmyAbility(GrantImmunityArmyAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GrantImmunityArmyAbility Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GrantImmunityArmyAbility other) { }

	public static MessageDescriptor get_Descriptor() { }

	public LabelFilter get_ImmunityTargetFilter() { }

	public static MessageParser<GrantImmunityArmyAbility> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GrantImmunityArmyAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ImmunityTargetFilter(LabelFilter value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

