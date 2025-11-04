namespace GamePb;

public sealed class PingCommand : IMessage<PingCommand>, IMessage, IEquatable<PingCommand>, IDeepCloneable<PingCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PingCommand <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PingCommand> _parser; //Field offset: 0x0
	public const int LocationFieldNumber = 1; //Field offset: 0x0
	public const int PingIdFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Position location_; //Field offset: 0x18
	private uint pingId_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public Position Location
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<PingCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public uint PingId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static PingCommand() { }

	[DebuggerNonUserCode]
	public PingCommand() { }

	[DebuggerNonUserCode]
	public PingCommand(PingCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PingCommand Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PingCommand other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public Position get_Location() { }

	public static MessageParser<PingCommand> get_Parser() { }

	public uint get_PingId() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PingCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Location(Position value) { }

	public void set_PingId(uint value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

