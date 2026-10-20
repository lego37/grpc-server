namespace GamePb;

public sealed class CadenceRules : IMessage<CadenceRules>, IMessage, IEquatable<CadenceRules>, IDeepCloneable<CadenceRules>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CadenceRules <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<CadenceRules> _parser; //Field offset: 0x0
	public const int ExecutionsPerCadenceFieldNumber = 1; //Field offset: 0x0
	public const int CadenceTimeFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long executionsPerCadence_; //Field offset: 0x18
	private long cadenceTime_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public long CadenceTime
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long ExecutionsPerCadence
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<CadenceRules> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static CadenceRules() { }

	[DebuggerNonUserCode]
	public CadenceRules() { }

	[DebuggerNonUserCode]
	public CadenceRules(CadenceRules other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CadenceRules Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CadenceRules other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public long get_CadenceTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_ExecutionsPerCadence() { }

	public static MessageParser<CadenceRules> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CadenceRules other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CadenceTime(long value) { }

	public void set_ExecutionsPerCadence(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

