namespace DiscoveryPb;

public sealed class DiscoveryClientConsumer : IMessage<DiscoveryClientConsumer>, IMessage, IEquatable<DiscoveryClientConsumer>, IDeepCloneable<DiscoveryClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DiscoveryClientConsumer <.cctor>b__37_0() { }

	}

	internal enum DiscoveryClientMessagesOneofCase
	{
		None = 0,
		GetEnvironmentsResponse = 4,
	}

	private static readonly MessageParser<DiscoveryClientConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int GetEnvironmentsResponseFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private object discoveryClientMessages_; //Field offset: 0x20
	private DiscoveryClientMessagesOneofCase discoveryClientMessagesCase_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DiscoveryClientMessagesOneofCase DiscoveryClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public GetEnvironmentsResponse GetEnvironmentsResponse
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
	public static MessageParser<DiscoveryClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DiscoveryClientConsumer() { }

	[DebuggerNonUserCode]
	public DiscoveryClientConsumer(DiscoveryClientConsumer other) { }

	[DebuggerNonUserCode]
	public DiscoveryClientConsumer() { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearDiscoveryClientMessages() { }

	[DebuggerNonUserCode]
	public override DiscoveryClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DiscoveryClientConsumer other) { }

	public static MessageDescriptor get_Descriptor() { }

	public DiscoveryClientMessagesOneofCase get_DiscoveryClientMessagesCase() { }

	public GetEnvironmentsResponse get_GetEnvironmentsResponse() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<DiscoveryClientConsumer> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DiscoveryClientConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GetEnvironmentsResponse(GetEnvironmentsResponse value) { }

	public void set_MessageContext(MessageContext value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

