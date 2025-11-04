namespace PartyPb;

public sealed class InventoryRequirement : IMessage<InventoryRequirement>, IMessage, IEquatable<InventoryRequirement>, IDeepCloneable<InventoryRequirement>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InventoryRequirement <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<InventoryRequirement> _parser; //Field offset: 0x0
	public const int DefIdFieldNumber = 1; //Field offset: 0x0
	public const int QuantityFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong defId_; //Field offset: 0x18
	private ulong quantity_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public ulong DefId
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
	public static MessageParser<InventoryRequirement> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ulong Quantity
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static InventoryRequirement() { }

	[DebuggerNonUserCode]
	public InventoryRequirement() { }

	[DebuggerNonUserCode]
	public InventoryRequirement(InventoryRequirement other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InventoryRequirement Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InventoryRequirement other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ulong get_DefId() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<InventoryRequirement> get_Parser() { }

	public ulong get_Quantity() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InventoryRequirement other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DefId(ulong value) { }

	public void set_Quantity(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

