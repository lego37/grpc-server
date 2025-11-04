namespace MatchmakingPb;

public sealed class MatchmakingServerConsumer : IMessage<MatchmakingServerConsumer>, IMessage, IEquatable<MatchmakingServerConsumer>, IDeepCloneable<MatchmakingServerConsumer>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingServerConsumer <.cctor>b__71_0() { }

	}

	internal enum MatchmakingServerMessagesOneofCase
	{
		None = 0,
		JoinMatchmakingQueue = 10,
		LeaveMatchmakingQueue = 11,
		ForceMatchmakingBatch = 12,
		CurrentDeckResponse = 13,
		ConnectedHandshakeNotification = 14,
		CreateGameRequest = 15,
		ProbeConnectionNotification = 16,
	}

	private static readonly MessageParser<MatchmakingServerConsumer> _parser; //Field offset: 0x0
	public const int MessageContextFieldNumber = 1; //Field offset: 0x0
	public const int ErrorFieldNumber = 2; //Field offset: 0x0
	public const int ExperimentsFieldNumber = 3; //Field offset: 0x0
	public const int ProbeConnectionNotificationFieldNumber = 16; //Field offset: 0x0
	public const int JoinMatchmakingQueueFieldNumber = 10; //Field offset: 0x0
	public const int LeaveMatchmakingQueueFieldNumber = 11; //Field offset: 0x0
	public const int ForceMatchmakingBatchFieldNumber = 12; //Field offset: 0x0
	public const int CurrentDeckResponseFieldNumber = 13; //Field offset: 0x0
	public const int ConnectedHandshakeNotificationFieldNumber = 14; //Field offset: 0x0
	public const int CreateGameRequestFieldNumber = 15; //Field offset: 0x0
	private static readonly FieldCodec<ABetterChoiceExperiment> _repeated_experiments_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MessageContext messageContext_; //Field offset: 0x18
	private Error error_; //Field offset: 0x20
	private readonly RepeatedField<ABetterChoiceExperiment> experiments_; //Field offset: 0x28
	private object matchmakingServerMessages_; //Field offset: 0x30
	private MatchmakingServerMessagesOneofCase matchmakingServerMessagesCase_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public ConnectedHandshakeNotification ConnectedHandshakeNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CreateGameRequest CreateGameRequest
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public CurrentDeckResponse CurrentDeckResponse
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public Error Error
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<ABetterChoiceExperiment> Experiments
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public ForceMatchmakingBatch ForceMatchmakingBatch
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public JoinMatchmakingQueue JoinMatchmakingQueue
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public LeaveMatchmakingQueue LeaveMatchmakingQueue
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	[DebuggerNonUserCode]
	public MatchmakingServerMessagesOneofCase MatchmakingServerMessagesCase
	{
		 get { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MessageContext MessageContext
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingServerConsumer> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ProbeConnectionNotification ProbeConnectionNotification
	{
		 get { } //Length: 89
		 set { } //Length: 94
	}

	private static MatchmakingServerConsumer() { }

	[DebuggerNonUserCode]
	public MatchmakingServerConsumer() { }

	[DebuggerNonUserCode]
	public MatchmakingServerConsumer(MatchmakingServerConsumer other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public void ClearMatchmakingServerMessages() { }

	[DebuggerNonUserCode]
	public override MatchmakingServerConsumer Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingServerConsumer other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public ConnectedHandshakeNotification get_ConnectedHandshakeNotification() { }

	public CreateGameRequest get_CreateGameRequest() { }

	public CurrentDeckResponse get_CurrentDeckResponse() { }

	public static MessageDescriptor get_Descriptor() { }

	public Error get_Error() { }

	public RepeatedField<ABetterChoiceExperiment> get_Experiments() { }

	public ForceMatchmakingBatch get_ForceMatchmakingBatch() { }

	public JoinMatchmakingQueue get_JoinMatchmakingQueue() { }

	public LeaveMatchmakingQueue get_LeaveMatchmakingQueue() { }

	public MatchmakingServerMessagesOneofCase get_MatchmakingServerMessagesCase() { }

	public MessageContext get_MessageContext() { }

	public static MessageParser<MatchmakingServerConsumer> get_Parser() { }

	public ProbeConnectionNotification get_ProbeConnectionNotification() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingServerConsumer other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ConnectedHandshakeNotification(ConnectedHandshakeNotification value) { }

	public void set_CreateGameRequest(CreateGameRequest value) { }

	public void set_CurrentDeckResponse(CurrentDeckResponse value) { }

	public void set_Error(Error value) { }

	public void set_ForceMatchmakingBatch(ForceMatchmakingBatch value) { }

	public void set_JoinMatchmakingQueue(JoinMatchmakingQueue value) { }

	public void set_LeaveMatchmakingQueue(LeaveMatchmakingQueue value) { }

	public void set_MessageContext(MessageContext value) { }

	public void set_ProbeConnectionNotification(ProbeConnectionNotification value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

