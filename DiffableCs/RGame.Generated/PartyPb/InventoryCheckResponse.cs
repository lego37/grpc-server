namespace PartyPb;

public sealed class InventoryCheckResponse : IMessage<InventoryCheckResponse>, IMessage, IEquatable<InventoryCheckResponse>, IDeepCloneable<InventoryCheckResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InventoryCheckResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<InventoryCheckResponse> _parser; //Field offset: 0x0
	public const int PassedInventoryRequirementsFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool passedInventoryRequirements_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<InventoryCheckResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public bool PassedInventoryRequirements
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static InventoryCheckResponse() { }

	[DebuggerNonUserCode]
	public InventoryCheckResponse() { }

	[DebuggerNonUserCode]
	public InventoryCheckResponse(InventoryCheckResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InventoryCheckResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(InventoryCheckResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<InventoryCheckResponse> get_Parser() { }

	public bool get_PassedInventoryRequirements() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InventoryCheckResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PassedInventoryRequirements(bool value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

