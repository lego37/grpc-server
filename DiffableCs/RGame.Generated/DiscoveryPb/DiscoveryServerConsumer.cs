namespace DiscoveryPb;

public sealed class DiscoveryServerConsumer : IMessage<DiscoveryServerConsumer>, IMessage, IEquatable<DiscoveryServerConsumer>, IDeepCloneable<DiscoveryServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DiscoveryServerConsumer <.cctor>b__37_0() { }

	}

	internal enum DiscoveryServerMessagesOneofCase
	{
		None = 0,
		GetEnvironmentsRequest = 4,
	}

	private static readonly MessageParser<DiscoveryServerConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int GetEnvironmentsRequestFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private object discoveryServerMessages_; //Field offset: 0x20
	private DiscoveryServerMessagesOneofCase discoveryServerMessagesCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public DiscoveryServerMessagesOneofCase DiscoveryServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetEnvironmentsRequest GetEnvironmentsRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<DiscoveryServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	private static DiscoveryServerConsumer() { }

	[DebuggerNonUserCode]
	public DiscoveryServerConsumer(DiscoveryServerConsumer other) { }

	[DebuggerNonUserCode]
	public DiscoveryServerConsumer() { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDiscoveryServerMessages() { }

	[DebuggerNonUserCode]
	public override DiscoveryServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DiscoveryServerConsumer other) { }

	public static MessageDescriptor get_Descriptor() { }

	public DiscoveryServerMessagesOneofCase get_DiscoveryServerMessagesCase() { }

	public GetEnvironmentsRequest get_GetEnvironmentsRequest() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<DiscoveryServerConsumer> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DiscoveryServerConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GetEnvironmentsRequest(GetEnvironmentsRequest value) { }

	public void set_MessageContext(MessageContext value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

