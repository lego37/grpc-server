namespace GamePb;

public sealed class ExecuteCommandEntityTypeData : IMessage<ExecuteCommandEntityTypeData>, IMessage, IEquatable<ExecuteCommandEntityTypeData>, IDeepCloneable<ExecuteCommandEntityTypeData>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExecuteCommandEntityTypeData <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ExecuteCommandEntityTypeData> _parser; //Field offset: 0x0
	public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
	public const int AbilityIdFieldNumber = 2; //Field offset: 0x0
	public const int EntityIdsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_entityIds_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint entityType_; //Field offset: 0x18
	private uint abilityId_; //Field offset: 0x1C
	private readonly RepeatedField<UInt32> entityIds_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public uint AbilityId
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
	public RepeatedField<UInt32> EntityIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public uint EntityType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ExecuteCommandEntityTypeData> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ExecuteCommandEntityTypeData() { }

	[DebuggerNonUserCode]
	public ExecuteCommandEntityTypeData() { }

	[DebuggerNonUserCode]
	public ExecuteCommandEntityTypeData(ExecuteCommandEntityTypeData other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ExecuteCommandEntityTypeData Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ExecuteCommandEntityTypeData other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_AbilityId() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<UInt32> get_EntityIds() { }

	public uint get_EntityType() { }

	public static MessageParser<ExecuteCommandEntityTypeData> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ExecuteCommandEntityTypeData other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_AbilityId(uint value) { }

	public void set_EntityType(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

