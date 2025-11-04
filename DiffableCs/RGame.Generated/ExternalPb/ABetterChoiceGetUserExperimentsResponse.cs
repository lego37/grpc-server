namespace ExternalPb;

public sealed class ABetterChoiceGetUserExperimentsResponse : IMessage<ABetterChoiceGetUserExperimentsResponse>, IMessage, IEquatable<ABetterChoiceGetUserExperimentsResponse>, IDeepCloneable<ABetterChoiceGetUserExperimentsResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABetterChoiceGetUserExperimentsResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ABetterChoiceGetUserExperimentsResponse> _parser; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABetterChoiceGetUserExperimentsResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ABetterChoiceGetUserExperimentsResponse() { }

	[DebuggerNonUserCode]
	public ABetterChoiceGetUserExperimentsResponse() { }

	[DebuggerNonUserCode]
	public ABetterChoiceGetUserExperimentsResponse(ABetterChoiceGetUserExperimentsResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABetterChoiceGetUserExperimentsResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ABetterChoiceGetUserExperimentsResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public static MessageParser<ABetterChoiceGetUserExperimentsResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABetterChoiceGetUserExperimentsResponse other) { }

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

