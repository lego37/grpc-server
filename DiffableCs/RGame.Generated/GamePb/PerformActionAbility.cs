namespace GamePb;

public sealed class PerformActionAbility : IMessage<PerformActionAbility>, IMessage, IEquatable<PerformActionAbility>, IDeepCloneable<PerformActionAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PerformActionAbility <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<PerformActionAbility> _parser; //Field offset: 0x0
	public const int RemoveModifierCompleteKeysFieldNumber = 7; //Field offset: 0x0
	public const int PerformTimeFieldNumber = 1; //Field offset: 0x0
	public const int RemoveModifierInstantKeysFieldNumber = 6; //Field offset: 0x0
	public const int PerformArcHalfAngleFieldNumber = 2; //Field offset: 0x0
	public const int AddModifierCompleteKeysFieldNumber = 5; //Field offset: 0x0
	public const int PerformActionsFieldNumber = 3; //Field offset: 0x0
	public const int AddModifierInstantKeysFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<PerformActionConfig> _repeated_performActions_codec; //Field offset: 0x8
	private static readonly FieldCodec<UInt32> _repeated_addModifierInstantKeys_codec; //Field offset: 0x10
	private static readonly FieldCodec<UInt32> _repeated_addModifierCompleteKeys_codec; //Field offset: 0x18
	private static readonly FieldCodec<UInt32> _repeated_removeModifierInstantKeys_codec; //Field offset: 0x20
	private static readonly FieldCodec<UInt32> _repeated_removeModifierCompleteKeys_codec; //Field offset: 0x28
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long performTime_; //Field offset: 0x18
	private long performArcHalfAngle_; //Field offset: 0x20
	private readonly RepeatedField<PerformActionConfig> performActions_; //Field offset: 0x28
	private readonly RepeatedField<UInt32> addModifierInstantKeys_; //Field offset: 0x30
	private readonly RepeatedField<UInt32> addModifierCompleteKeys_; //Field offset: 0x38
	private readonly RepeatedField<UInt32> removeModifierInstantKeys_; //Field offset: 0x40
	private readonly RepeatedField<UInt32> removeModifierCompleteKeys_; //Field offset: 0x48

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
	public static MessageParser<PerformActionAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<PerformActionConfig> PerformActions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long PerformArcHalfAngle
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public long PerformTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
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

	private static PerformActionAbility() { }

	[DebuggerNonUserCode]
	public PerformActionAbility() { }

	[DebuggerNonUserCode]
	public PerformActionAbility(PerformActionAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PerformActionAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PerformActionAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public RepeatedField<UInt32> get_AddModifierCompleteKeys() { }

	public RepeatedField<UInt32> get_AddModifierInstantKeys() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PerformActionAbility> get_Parser() { }

	public RepeatedField<PerformActionConfig> get_PerformActions() { }

	public long get_PerformArcHalfAngle() { }

	public long get_PerformTime() { }

	public RepeatedField<UInt32> get_RemoveModifierCompleteKeys() { }

	public RepeatedField<UInt32> get_RemoveModifierInstantKeys() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PerformActionAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PerformArcHalfAngle(long value) { }

	public void set_PerformTime(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

