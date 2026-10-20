namespace CommonPb;

public sealed class ABTestingGroupProvingGrounds : IMessage<ABTestingGroupProvingGrounds>, IMessage, IEquatable<ABTestingGroupProvingGrounds>, IDeepCloneable<ABTestingGroupProvingGrounds>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ABTestingGroupProvingGrounds <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ABTestingGroupProvingGrounds> _parser; //Field offset: 0x0
	public const int ProgressionIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint progressionId_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ABTestingGroupProvingGrounds> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint ProgressionId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ABTestingGroupProvingGrounds() { }

	[DebuggerNonUserCode]
	public ABTestingGroupProvingGrounds() { }

	[DebuggerNonUserCode]
	public ABTestingGroupProvingGrounds(ABTestingGroupProvingGrounds other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ABTestingGroupProvingGrounds Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ABTestingGroupProvingGrounds other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ABTestingGroupProvingGrounds> get_Parser() { }

	public uint get_ProgressionId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ABTestingGroupProvingGrounds other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ProgressionId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

