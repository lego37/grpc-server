namespace GamePb;

public sealed class AttackModifierConfig : IMessage<AttackModifierConfig>, IMessage, IEquatable<AttackModifierConfig>, IDeepCloneable<AttackModifierConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AttackModifierConfig <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<AttackModifierConfig> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int AttackFilterFieldNumber = 2; //Field offset: 0x0
	public const int TargetFilterFieldNumber = 3; //Field offset: 0x0
	public const int DamageModifierTypeFieldNumber = 4; //Field offset: 0x0
	public const int DamageModifierValueFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint key_; //Field offset: 0x18
	private LabelFilter attackFilter_; //Field offset: 0x20
	private LabelFilter targetFilter_; //Field offset: 0x28
	private AttributeModifierType damageModifierType_; //Field offset: 0x30
	private long damageModifierValue_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public LabelFilter AttackFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public AttributeModifierType DamageModifierType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long DamageModifierValue
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint Key
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AttackModifierConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public LabelFilter TargetFilter
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static AttackModifierConfig() { }

	[DebuggerNonUserCode]
	public AttackModifierConfig() { }

	[DebuggerNonUserCode]
	public AttackModifierConfig(AttackModifierConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AttackModifierConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AttackModifierConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public LabelFilter get_AttackFilter() { }

	public AttributeModifierType get_DamageModifierType() { }

	public long get_DamageModifierValue() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Key() { }

	public static MessageParser<AttackModifierConfig> get_Parser() { }

	public LabelFilter get_TargetFilter() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AttackModifierConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AttackFilter(LabelFilter value) { }

	public void set_DamageModifierType(AttributeModifierType value) { }

	public void set_DamageModifierValue(long value) { }

	public void set_Key(uint value) { }

	public void set_TargetFilter(LabelFilter value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

