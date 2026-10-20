namespace BusinessIntelligencePb;

public sealed class DispatchBase : IMessage<DispatchBase>, IMessage, IEquatable<DispatchBase>, IDeepCloneable<DispatchBase>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DispatchBase <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<DispatchBase> _parser; //Field offset: 0x0
	public const int LogNameFieldNumber = 1; //Field offset: 0x0
	public const int DatasetFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string logName_; //Field offset: 0x18
	private string dataset_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public string Dataset
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public string LogName
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<DispatchBase> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static DispatchBase() { }

	[DebuggerNonUserCode]
	public DispatchBase() { }

	[DebuggerNonUserCode]
	public DispatchBase(DispatchBase other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DispatchBase Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DispatchBase other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_Dataset() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_LogName() { }

	public static MessageParser<DispatchBase> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DispatchBase other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Dataset(string value) { }

	public void set_LogName(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

