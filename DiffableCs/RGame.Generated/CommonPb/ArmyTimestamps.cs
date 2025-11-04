namespace CommonPb;

public sealed class ArmyTimestamps : IMessage<ArmyTimestamps>, IMessage, IEquatable<ArmyTimestamps>, IDeepCloneable<ArmyTimestamps>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ArmyTimestamps <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ArmyTimestamps> _parser; //Field offset: 0x0
	public const int ExpansionTimestampsFieldNumber = 1; //Field offset: 0x0
	public const int TechTimestampsFieldNumber = 2; //Field offset: 0x0
	public const int DestroyedExpansionTimestampsFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ExpansionTimestamp> _repeated_expansionTimestamps_codec; //Field offset: 0x8
	private static readonly FieldCodec<TechTimestamp> _repeated_techTimestamps_codec; //Field offset: 0x10
	private static readonly FieldCodec<ExpansionTimestamp> _repeated_destroyedExpansionTimestamps_codec; //Field offset: 0x18
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ExpansionTimestamp> expansionTimestamps_; //Field offset: 0x18
	private readonly RepeatedField<TechTimestamp> techTimestamps_; //Field offset: 0x20
	private readonly RepeatedField<ExpansionTimestamp> destroyedExpansionTimestamps_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ExpansionTimestamp> DestroyedExpansionTimestamps
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public RepeatedField<ExpansionTimestamp> ExpansionTimestamps
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ArmyTimestamps> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<TechTimestamp> TechTimestamps
	{
		 get { } //Length: 5
	}

	private static ArmyTimestamps() { }

	[DebuggerNonUserCode]
	public ArmyTimestamps() { }

	[DebuggerNonUserCode]
	public ArmyTimestamps(ArmyTimestamps other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ArmyTimestamps Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ArmyTimestamps other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ExpansionTimestamp> get_DestroyedExpansionTimestamps() { }

	public RepeatedField<ExpansionTimestamp> get_ExpansionTimestamps() { }

	public static MessageParser<ArmyTimestamps> get_Parser() { }

	public RepeatedField<TechTimestamp> get_TechTimestamps() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ArmyTimestamps other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

