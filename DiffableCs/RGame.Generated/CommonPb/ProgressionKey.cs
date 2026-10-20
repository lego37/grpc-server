namespace CommonPb;

public sealed class ProgressionKey : IMessage<ProgressionKey>, IMessage, IEquatable<ProgressionKey>, IDeepCloneable<ProgressionKey>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ProgressionKey <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ProgressionKey> _parser; //Field offset: 0x0
	public const int SeasonIdFieldNumber = 1; //Field offset: 0x0
	public const int ProgressionIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private uint seasonId_; //Field offset: 0x18
	private uint progressionId_; //Field offset: 0x1C

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<ProgressionKey> Parser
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

	[DebuggerNonUserCode]
	public uint SeasonId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static ProgressionKey() { }

	[DebuggerNonUserCode]
	public ProgressionKey() { }

	[DebuggerNonUserCode]
	public ProgressionKey(ProgressionKey other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ProgressionKey Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ProgressionKey other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ProgressionKey> get_Parser() { }

	public uint get_ProgressionId() { }

	public uint get_SeasonId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ProgressionKey other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ProgressionId(uint value) { }

	public void set_SeasonId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

