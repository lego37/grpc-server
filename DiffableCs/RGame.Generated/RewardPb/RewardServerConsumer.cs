namespace RewardPb;

public sealed class RewardServerConsumer : IMessage<RewardServerConsumer>, IMessage, IEquatable<RewardServerConsumer>, IDeepCloneable<RewardServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal RewardServerConsumer <.cctor>b__50_0() { }

	}

	internal enum RewardServerMessagesOneofCase
	{
		None = 0,
		EndOfGameRequest = 10,
		ReconcileProgressionRequest = 11,
		ServiceEventRequest = 12,
	}

	private static readonly MessageParser<RewardServerConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 2; //Field offset: 0x0
	public const int EndOfGameRequestFieldNumber = 10; //Field offset: 0x0
	public const int ReconcileProgressionRequestFieldNumber = 11; //Field offset: 0x0
	public const int ServiceEventRequestFieldNumber = 12; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x20
	private object rewardServerMessages_; //Field offset: 0x28
	private RewardServerMessagesOneofCase rewardServerMessagesCase_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public EndOfGameRequest EndOfGameRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<RewardServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ReconcileProgressionRequest ReconcileProgressionRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public RewardServerMessagesOneofCase RewardServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ServiceEventRequest ServiceEventRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static RewardServerConsumer() { }

	[DebuggerNonUserCode]
	public RewardServerConsumer() { }

	[DebuggerNonUserCode]
	public RewardServerConsumer(RewardServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearRewardServerMessages() { }

	[DebuggerNonUserCode]
	public override RewardServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(RewardServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public EndOfGameRequest get_EndOfGameRequest() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<RewardServerConsumer> get_Parser() { }

	public ReconcileProgressionRequest get_ReconcileProgressionRequest() { }

	public RewardServerMessagesOneofCase get_RewardServerMessagesCase() { }

	public ServiceEventRequest get_ServiceEventRequest() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(RewardServerConsumer other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_EndOfGameRequest(EndOfGameRequest value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ReconcileProgressionRequest(ReconcileProgressionRequest value) { }

	public void set_ServiceEventRequest(ServiceEventRequest value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

