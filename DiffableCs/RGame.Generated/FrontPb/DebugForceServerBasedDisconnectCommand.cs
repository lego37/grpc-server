namespace FrontPb;

public sealed class DebugForceServerBasedDisconnectCommand : IMessage<DebugForceServerBasedDisconnectCommand>, IMessage, IEquatable<DebugForceServerBasedDisconnectCommand>, IDeepCloneable<DebugForceServerBasedDisconnectCommand>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugForceServerBasedDisconnectCommand <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugForceServerBasedDisconnectCommand> _parser; //Field offset: 0x0
	public const int ErrorFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Error error_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugForceServerBasedDisconnectCommand> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DebugForceServerBasedDisconnectCommand() { }

	[DebuggerNonUserCode]
	public DebugForceServerBasedDisconnectCommand() { }

	[DebuggerNonUserCode]
	public DebugForceServerBasedDisconnectCommand(DebugForceServerBasedDisconnectCommand other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugForceServerBasedDisconnectCommand Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugForceServerBasedDisconnectCommand other) { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public static MessageParser<DebugForceServerBasedDisconnectCommand> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugForceServerBasedDisconnectCommand other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Error(Error value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

