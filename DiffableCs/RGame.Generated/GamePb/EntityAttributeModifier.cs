namespace GamePb;

public sealed class EntityAttributeModifier : IMessage<EntityAttributeModifier>, IMessage, IEquatable<EntityAttributeModifier>, IDeepCloneable<EntityAttributeModifier>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EntityAttributeModifier <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<EntityAttributeModifier> _parser; //Field offset: 0x0
	public const int ModifierTypeFieldNumber = 1; //Field offset: 0x0
	public const int AttributeFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AttributeModifierType modifierType_; //Field offset: 0x18
	private EntityAttribute attribute_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public EntityAttribute Attribute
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
	public AttributeModifierType ModifierType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<EntityAttributeModifier> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static EntityAttributeModifier() { }

	[DebuggerNonUserCode]
	public EntityAttributeModifier() { }

	[DebuggerNonUserCode]
	public EntityAttributeModifier(EntityAttributeModifier other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EntityAttributeModifier Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EntityAttributeModifier other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public EntityAttribute get_Attribute() { }

	public static MessageDescriptor get_Descriptor() { }

	public AttributeModifierType get_ModifierType() { }

	public static MessageParser<EntityAttributeModifier> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EntityAttributeModifier other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Attribute(EntityAttribute value) { }

	public void set_ModifierType(AttributeModifierType value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

