namespace CommonPb;

public sealed class MatchmakingQueueUpdateNotification : IMessage<MatchmakingQueueUpdateNotification>, IMessage, IEquatable<MatchmakingQueueUpdateNotification>, IDeepCloneable<MatchmakingQueueUpdateNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MatchmakingQueueUpdateNotification <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<MatchmakingQueueUpdateNotification> _parser; //Field offset: 0x0
	public const int QueueUpdateFieldNumber = 1; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private MatchmakingQueueUpdate queueUpdate_; //Field offset: 0x18
	private PlayerHandle playerHandle_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<MatchmakingQueueUpdateNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandle PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdate QueueUpdate
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static MatchmakingQueueUpdateNotification() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdateNotification() { }

	[DebuggerNonUserCode]
	public MatchmakingQueueUpdateNotification(MatchmakingQueueUpdateNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MatchmakingQueueUpdateNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MatchmakingQueueUpdateNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<MatchmakingQueueUpdateNotification> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public MatchmakingQueueUpdate get_QueueUpdate() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MatchmakingQueueUpdateNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_QueueUpdate(MatchmakingQueueUpdate value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

