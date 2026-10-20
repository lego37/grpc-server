namespace FrontPb;

public sealed class DebugSetServerTimeTravelCommand : IMessage<DebugSetServerTimeTravelCommand>, IMessage, IEquatable<DebugSetServerTimeTravelCommand>, IDeepCloneable<DebugSetServerTimeTravelCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugSetServerTimeTravelCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugSetServerTimeTravelCommand> _parser; //Field offset: 0x0
	public const int UnixSecondsFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private long unixSeconds_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugSetServerTimeTravelCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public long UnixSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DebugSetServerTimeTravelCommand() { }

	[DebuggerNonUserCode]
	public DebugSetServerTimeTravelCommand() { }

	[DebuggerNonUserCode]
	public DebugSetServerTimeTravelCommand(DebugSetServerTimeTravelCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugSetServerTimeTravelCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugSetServerTimeTravelCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugSetServerTimeTravelCommand> get_Parser() { }

	public long get_UnixSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugSetServerTimeTravelCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_UnixSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

