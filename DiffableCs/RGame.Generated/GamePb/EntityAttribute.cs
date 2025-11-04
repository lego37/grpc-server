namespace GamePb;

public sealed class EntityAttribute : IMessage<EntityAttribute>, IMessage, IEquatable<EntityAttribute>, IDeepCloneable<EntityAttribute>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EntityAttribute <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<EntityAttribute> _parser; //Field offset: 0x0
	public const int TypeFieldNumber = 1; //Field offset: 0x0
	public const int ValueFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AttributeType type_; //Field offset: 0x18
	private long value_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<EntityAttribute> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public AttributeType Type
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long Value
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static EntityAttribute() { }

	[DebuggerNonUserCode]
	public EntityAttribute() { }

	[DebuggerNonUserCode]
	public EntityAttribute(EntityAttribute other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override EntityAttribute Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(EntityAttribute other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<EntityAttribute> get_Parser() { }

	public AttributeType get_Type() { }

	public long get_Value() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(EntityAttribute other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Type(AttributeType value) { }

	public void set_Value(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

