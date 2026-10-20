namespace GamePb;

public sealed class LoadTargetAbility : IMessage<LoadTargetAbility>, IMessage, IEquatable<LoadTargetAbility>, IDeepCloneable<LoadTargetAbility>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LoadTargetAbility <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<LoadTargetAbility> _parser; //Field offset: 0x0
	public const int LoadCapacityFieldNumber = 1; //Field offset: 0x0
	public const int WhileContainingModifierKeysFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<UInt32> _repeated_whileContainingModifierKeys_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long loadCapacity_; //Field offset: 0x18
	private readonly RepeatedField<UInt32> whileContainingModifierKeys_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long LoadCapacity
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<LoadTargetAbility> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<UInt32> WhileContainingModifierKeys
	{
		 get { } //Length: 5
	}

	private static LoadTargetAbility() { }

	[DebuggerNonUserCode]
	public LoadTargetAbility() { }

	[DebuggerNonUserCode]
	public LoadTargetAbility(LoadTargetAbility other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LoadTargetAbility Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LoadTargetAbility other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_LoadCapacity() { }

	public static MessageParser<LoadTargetAbility> get_Parser() { }

	public RepeatedField<UInt32> get_WhileContainingModifierKeys() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LoadTargetAbility other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_LoadCapacity(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

