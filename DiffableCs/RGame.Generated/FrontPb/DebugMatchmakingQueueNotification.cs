namespace FrontPb;

public sealed class DebugMatchmakingQueueNotification : IMessage<DebugMatchmakingQueueNotification>, IMessage, IEquatable<DebugMatchmakingQueueNotification>, IDeepCloneable<DebugMatchmakingQueueNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugMatchmakingQueueNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DebugMatchmakingQueueNotification> _parser; //Field offset: 0x0
	public const int QueueStatesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<MatchmakingQueueInfo> _repeated_queueStates_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<MatchmakingQueueInfo> queueStates_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugMatchmakingQueueNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchmakingQueueInfo> QueueStates
	{
		 get { } //Length: 5
	}

	private static DebugMatchmakingQueueNotification() { }

	[DebuggerNonUserCode]
	public DebugMatchmakingQueueNotification() { }

	[DebuggerNonUserCode]
	public DebugMatchmakingQueueNotification(DebugMatchmakingQueueNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugMatchmakingQueueNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugMatchmakingQueueNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<DebugMatchmakingQueueNotification> get_Parser() { }

	public RepeatedField<MatchmakingQueueInfo> get_QueueStates() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugMatchmakingQueueNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

