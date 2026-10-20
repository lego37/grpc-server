namespace GamePb;

public sealed class CreateUnitAbility : IMessage<CreateUnitAbility>, IMessage, IEquatable<CreateUnitAbility>, IDeepCloneable<CreateUnitAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateUnitAbility <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<CreateUnitAbility> _parser; //Field offset: 0x0
	public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
	public const int DebugIgnoreCostFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint entityType_; //Field offset: 0x18
	private bool debugIgnoreCost_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public bool DebugIgnoreCost
	{
		 get { } //Length: 5
		 set { } //Length: 4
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
	public static MessageParser<CreateUnitAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static CreateUnitAbility() { }

	[DebuggerNonUserCode]
	public CreateUnitAbility() { }

	[DebuggerNonUserCode]
	public CreateUnitAbility(CreateUnitAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CreateUnitAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CreateUnitAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_DebugIgnoreCost() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_EntityType() { }

	public static MessageParser<CreateUnitAbility> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CreateUnitAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DebugIgnoreCost(bool value) { }

	public void set_EntityType(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

