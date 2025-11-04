namespace GamePb;

public sealed class GrantModifierArmyAbility : IMessage<GrantModifierArmyAbility>, IMessage, IEquatable<GrantModifierArmyAbility>, IDeepCloneable<GrantModifierArmyAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GrantModifierArmyAbility <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<GrantModifierArmyAbility> _parser; //Field offset: 0x0
	public const int ModifierTargetFilterFieldNumber = 1; //Field offset: 0x0
	public const int ModifierKeyFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LabelFilter modifierTargetFilter_; //Field offset: 0x18
	private uint modifierKey_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint ModifierKey
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public LabelFilter ModifierTargetFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GrantModifierArmyAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GrantModifierArmyAbility() { }

	[DebuggerNonUserCode]
	public GrantModifierArmyAbility() { }

	[DebuggerNonUserCode]
	public GrantModifierArmyAbility(GrantModifierArmyAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GrantModifierArmyAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GrantModifierArmyAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_ModifierKey() { }

	public LabelFilter get_ModifierTargetFilter() { }

	public static MessageParser<GrantModifierArmyAbility> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GrantModifierArmyAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ModifierKey(uint value) { }

	public void set_ModifierTargetFilter(LabelFilter value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

