namespace CommonPb;

public sealed class ExpansionTimestamp : IMessage<ExpansionTimestamp>, IMessage, IEquatable<ExpansionTimestamp>, IDeepCloneable<ExpansionTimestamp>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ExpansionTimestamp <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ExpansionTimestamp> _parser; //Field offset: 0x0
	public const int OrderFieldNumber = 1; //Field offset: 0x0
	public const int FrameFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int order_; //Field offset: 0x18
	private int frame_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int Frame
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int Order
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ExpansionTimestamp> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static ExpansionTimestamp() { }

	[DebuggerNonUserCode]
	public ExpansionTimestamp() { }

	[DebuggerNonUserCode]
	public ExpansionTimestamp(ExpansionTimestamp other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ExpansionTimestamp Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ExpansionTimestamp other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_Frame() { }

	public int get_Order() { }

	public static MessageParser<ExpansionTimestamp> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ExpansionTimestamp other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Frame(int value) { }

	public void set_Order(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

