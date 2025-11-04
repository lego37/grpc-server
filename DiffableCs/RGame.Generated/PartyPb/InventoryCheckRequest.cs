namespace PartyPb;

public sealed class InventoryCheckRequest : IMessage<InventoryCheckRequest>, IMessage, IEquatable<InventoryCheckRequest>, IDeepCloneable<InventoryCheckRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InventoryCheckRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<InventoryCheckRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ServiceHandleFieldNumber = 2; //Field offset: 0x0
	public const int RequirementsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<InventoryRequirement> _repeated_requirements_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private ServiceHandle serviceHandle_; //Field offset: 0x20
	private readonly RepeatedField<InventoryRequirement> requirements_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<InventoryCheckRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RepeatedField<InventoryRequirement> Requirements
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ServiceHandle ServiceHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static InventoryCheckRequest() { }

	[DebuggerNonUserCode]
	public InventoryCheckRequest() { }

	[DebuggerNonUserCode]
	public InventoryCheckRequest(InventoryCheckRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override InventoryCheckRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(InventoryCheckRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<InventoryCheckRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public RepeatedField<InventoryRequirement> get_Requirements() { }

	public ServiceHandle get_ServiceHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(InventoryCheckRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_ServiceHandle(ServiceHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

