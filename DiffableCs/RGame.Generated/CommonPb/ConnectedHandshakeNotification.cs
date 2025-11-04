namespace CommonPb;

public sealed class ConnectedHandshakeNotification : IMessage<ConnectedHandshakeNotification>, IMessage, IEquatable<ConnectedHandshakeNotification>, IDeepCloneable<ConnectedHandshakeNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ConnectedHandshakeNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ConnectedHandshakeNotification> _parser; //Field offset: 0x0
	public const int ServiceHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ServiceHandle serviceHandle_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public static MessageParser<ConnectedHandshakeNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ServiceHandle ServiceHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ConnectedHandshakeNotification() { }

	[DebuggerNonUserCode]
	public ConnectedHandshakeNotification() { }

	[DebuggerNonUserCode]
	public ConnectedHandshakeNotification(ConnectedHandshakeNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ConnectedHandshakeNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(ConnectedHandshakeNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ConnectedHandshakeNotification> get_Parser() { }

	public ServiceHandle get_ServiceHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ConnectedHandshakeNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ServiceHandle(ServiceHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

