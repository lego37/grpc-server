namespace GamePb;

public sealed class CreateEntityAction : IMessage<CreateEntityAction>, IMessage, IEquatable<CreateEntityAction>, IDeepCloneable<CreateEntityAction>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CreateEntityAction <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<CreateEntityAction> _parser; //Field offset: 0x0
	public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
	public const int ArmyIdFieldNumber = 2; //Field offset: 0x0
	public const int InitialPositionFieldNumber = 3; //Field offset: 0x0
	public const int InitialRotationFieldNumber = 4; //Field offset: 0x0
	public const int UnitSetupDataFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<UnitSetupData> _repeated_unitSetupData_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint entityType_; //Field offset: 0x18
	private uint armyId_; //Field offset: 0x1C
	private Position initialPosition_; //Field offset: 0x20
	private Rotation initialRotation_; //Field offset: 0x28
	private readonly RepeatedField<UnitSetupData> unitSetupData_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public uint ArmyId
	{
		 get { } //Length: 4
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
	public Position InitialPosition
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Rotation InitialRotation
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<CreateEntityAction> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UnitSetupData> UnitSetupData
	{
		 get { } //Length: 5
	}

	private static CreateEntityAction() { }

	[DebuggerNonUserCode]
	public CreateEntityAction() { }

	[DebuggerNonUserCode]
	public CreateEntityAction(CreateEntityAction other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CreateEntityAction Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CreateEntityAction other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_ArmyId() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_EntityType() { }

	public Position get_InitialPosition() { }

	public Rotation get_InitialRotation() { }

	public static MessageParser<CreateEntityAction> get_Parser() { }

	public RepeatedField<UnitSetupData> get_UnitSetupData() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CreateEntityAction other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ArmyId(uint value) { }

	public void set_EntityType(uint value) { }

	public void set_InitialPosition(Position value) { }

	public void set_InitialRotation(Rotation value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

