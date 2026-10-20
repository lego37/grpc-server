namespace BusinessIntelligencePb;

public sealed class ABetterChoiceExperiment : IMessage<ABetterChoiceExperiment>, IMessage, IEquatable<ABetterChoiceExperiment>, IDeepCloneable<ABetterChoiceExperiment>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABetterChoiceExperiment <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<ABetterChoiceExperiment> _parser; //Field offset: 0x0
	public const int IIdFieldNumber = 1; //Field offset: 0x0
	public const int SParamNameFieldNumber = 2; //Field offset: 0x0
	public const int SParamValueFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long iId_; //Field offset: 0x18
	private string sParamName_; //Field offset: 0x20
	private string sParamValue_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public long IId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABetterChoiceExperiment> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public string SParamName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SParamValue
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static ABetterChoiceExperiment() { }

	[DebuggerNonUserCode]
	public ABetterChoiceExperiment() { }

	[DebuggerNonUserCode]
	public ABetterChoiceExperiment(ABetterChoiceExperiment other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABetterChoiceExperiment Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ABetterChoiceExperiment other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_IId() { }

	public static MessageParser<ABetterChoiceExperiment> get_Parser() { }

	public string get_SParamName() { }

	public string get_SParamValue() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABetterChoiceExperiment other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IId(long value) { }

	public void set_SParamName(string value) { }

	public void set_SParamValue(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

