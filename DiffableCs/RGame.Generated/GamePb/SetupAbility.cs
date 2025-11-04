namespace GamePb;

public sealed class SetupAbility : IMessage<SetupAbility>, IMessage, IEquatable<SetupAbility>, IDeepCloneable<SetupAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SetupAbility <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<SetupAbility> _parser; //Field offset: 0x0
	public const int SetupTimeFieldNumber = 1; //Field offset: 0x0
	public const int AddModifierInstantKeysFieldNumber = 2; //Field offset: 0x0
	public const int AddModifierCompleteKeysFieldNumber = 3; //Field offset: 0x0
	public const int RemoveModifierInstantKeysFieldNumber = 4; //Field offset: 0x0
	public const int RemoveModifierCompleteKeysFieldNumber = 5; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_addModifierInstantKeys_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_addModifierCompleteKeys_codec; //Field offset: 0x10
	private static readonly FieldCodec<UInt32> _repeated_removeModifierInstantKeys_codec; //Field offset: 0x18
	private static readonly FieldCodec<UInt32> _repeated_removeModifierCompleteKeys_codec; //Field offset: 0x20
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long setupTime_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> addModifierInstantKeys_; //Field offset: 0x20
	private readonly RepeatedField<UInt32> addModifierCompleteKeys_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> removeModifierInstantKeys_; //Field offset: 0x30
	private readonly RepeatedField<UInt32> removeModifierCompleteKeys_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> AddModifierCompleteKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> AddModifierInstantKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SetupAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> RemoveModifierCompleteKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> RemoveModifierInstantKeys
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long SetupTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static SetupAbility() { }

	[DebuggerNonUserCode]
	public SetupAbility() { }

	[DebuggerNonUserCode]
	public SetupAbility(SetupAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SetupAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SetupAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_AddModifierCompleteKeys() { }

	public RepeatedField<UInt32> get_AddModifierInstantKeys() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SetupAbility> get_Parser() { }

	public RepeatedField<UInt32> get_RemoveModifierCompleteKeys() { }

	public RepeatedField<UInt32> get_RemoveModifierInstantKeys() { }

	public long get_SetupTime() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SetupAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SetupTime(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

