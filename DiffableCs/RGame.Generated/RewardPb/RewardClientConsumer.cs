namespace RewardPb;

public sealed class RewardClientConsumer : IMessage<RewardClientConsumer>, IMessage, IEquatable<RewardClientConsumer>, IDeepCloneable<RewardClientConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RewardClientConsumer <.cctor>b__50_0() { }

	}

	internal enum RewardClientMessagesOneofCase
	{
		None = 0,
		EndOfGameResponse = 10,
		ReconcileProgressionResponse = 11,
		ServiceEventResponse = 12,
	}

	private static readonly MessageParser<RewardClientConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int EndOfGameResponseFieldNumber = 10; //Field offset: 0x0
	public const int ReconcileProgressionResponseFieldNumber = 11; //Field offset: 0x0
	public const int ServiceEventResponseFieldNumber = 12; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private object rewardClientMessages_; //Field offset: 0x28
	private RewardClientMessagesOneofCase rewardClientMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public EndOfGameResponse EndOfGameResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<RewardClientConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public ReconcileProgressionResponse ReconcileProgressionResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public RewardClientMessagesOneofCase RewardClientMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ServiceEventResponse ServiceEventResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static RewardClientConsumer() { }

	[DebuggerNonUserCode]
	public RewardClientConsumer() { }

	[DebuggerNonUserCode]
	public RewardClientConsumer(RewardClientConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearRewardClientMessages() { }

	[DebuggerNonUserCode]
	public override RewardClientConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(RewardClientConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public EndOfGameResponse get_EndOfGameResponse() { }

	public Error get_Error() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<RewardClientConsumer> get_Parser() { }

	public ReconcileProgressionResponse get_ReconcileProgressionResponse() { }

	public RewardClientMessagesOneofCase get_RewardClientMessagesCase() { }

	public ServiceEventResponse get_ServiceEventResponse() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RewardClientConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_EndOfGameResponse(EndOfGameResponse value) { }

	public void set_Error(Error value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ReconcileProgressionResponse(ReconcileProgressionResponse value) { }

	public void set_ServiceEventResponse(ServiceEventResponse value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

