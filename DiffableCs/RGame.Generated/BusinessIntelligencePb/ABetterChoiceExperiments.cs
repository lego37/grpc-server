namespace BusinessIntelligencePb;

public sealed class ABetterChoiceExperiments : IMessage<ABetterChoiceExperiments>, IMessage, IEquatable<ABetterChoiceExperiments>, IDeepCloneable<ABetterChoiceExperiments>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABetterChoiceExperiments <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ABetterChoiceExperiments> _parser; //Field offset: 0x0
	public const int AExperimentsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_aExperiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ABetterChoiceExperiment> aExperiments_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> AExperiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABetterChoiceExperiments> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ABetterChoiceExperiments() { }

	[DebuggerNonUserCode]
	public ABetterChoiceExperiments() { }

	[DebuggerNonUserCode]
	public ABetterChoiceExperiments(ABetterChoiceExperiments other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABetterChoiceExperiments Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ABetterChoiceExperiments other) { }

	public RepeatedField<ABetterChoiceExperiment> get_AExperiments() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ABetterChoiceExperiments> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABetterChoiceExperiments other) { }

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

