namespace GamePb;

public sealed class TargetPriorityFilterConfig : IMessage<TargetPriorityFilterConfig>, IMessage, IEquatable<TargetPriorityFilterConfig>, IDeepCloneable<TargetPriorityFilterConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal TargetPriorityFilterConfig <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<TargetPriorityFilterConfig> _parser; //Field offset: 0x0
	public const int KeyFieldNumber = 1; //Field offset: 0x0
	public const int TargetPriorityFiltersFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<TargetPriorityFilter> _repeated_targetPriorityFilters_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint key_; //Field offset: 0x18
	private readonly RepeatedField<TargetPriorityFilter> targetPriorityFilters_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public uint Key
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<TargetPriorityFilterConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<TargetPriorityFilter> TargetPriorityFilters
	{
		 get { } //Length: 5
	}

	private static TargetPriorityFilterConfig() { }

	[DebuggerNonUserCode]
	public TargetPriorityFilterConfig() { }

	[DebuggerNonUserCode]
	public TargetPriorityFilterConfig(TargetPriorityFilterConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override TargetPriorityFilterConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(TargetPriorityFilterConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Key() { }

	public static MessageParser<TargetPriorityFilterConfig> get_Parser() { }

	public RepeatedField<TargetPriorityFilter> get_TargetPriorityFilters() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(TargetPriorityFilterConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Key(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

