namespace CommonPb;

public sealed class ProgressionRuntimeState : IMessage<ProgressionRuntimeState>, IMessage, IEquatable<ProgressionRuntimeState>, IDeepCloneable<ProgressionRuntimeState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProgressionRuntimeState <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ProgressionRuntimeState> _parser; //Field offset: 0x0
	public const int ProgressionConfigFieldNumber = 1; //Field offset: 0x0
	public const int ProgressionStateFieldNumber = 2; //Field offset: 0x0
	public const int OptionalStatSourceFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ProgressionConfig progressionConfig_; //Field offset: 0x18
	private ProgressionState progressionState_; //Field offset: 0x20
	private StatSourceCollection optionalStatSource_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public StatSourceCollection OptionalStatSource
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProgressionRuntimeState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ProgressionConfig ProgressionConfig
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ProgressionState ProgressionState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ProgressionRuntimeState() { }

	[DebuggerNonUserCode]
	public ProgressionRuntimeState() { }

	[DebuggerNonUserCode]
	public ProgressionRuntimeState(ProgressionRuntimeState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProgressionRuntimeState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProgressionRuntimeState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public StatSourceCollection get_OptionalStatSource() { }

	public static MessageParser<ProgressionRuntimeState> get_Parser() { }

	public ProgressionConfig get_ProgressionConfig() { }

	public ProgressionState get_ProgressionState() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProgressionRuntimeState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_OptionalStatSource(StatSourceCollection value) { }

	public void set_ProgressionConfig(ProgressionConfig value) { }

	public void set_ProgressionState(ProgressionState value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

