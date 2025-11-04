namespace FrontPb;

public sealed class DebugInfoUpdateNotification : IMessage<DebugInfoUpdateNotification>, IMessage, IEquatable<DebugInfoUpdateNotification>, IDeepCloneable<DebugInfoUpdateNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DebugInfoUpdateNotification <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<DebugInfoUpdateNotification> _parser; //Field offset: 0x0
	public const int InstancesFieldNumber = 1; //Field offset: 0x0
	public const int QueueStatesFieldNumber = 2; //Field offset: 0x0
	public const int ConnectedClientCountFieldNumber = 3; //Field offset: 0x0
	public const int TimeTravelServerTimeUnixSecondsFieldNumber = 4; //Field offset: 0x0
	private static readonly FieldCodec<GameConnectionInfo> _repeated_instances_codec; //Field offset: 0x8
	private static readonly FieldCodec<MatchmakingQueueInfo> _repeated_queueStates_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<GameConnectionInfo> instances_; //Field offset: 0x18
	private readonly RepeatedField<MatchmakingQueueInfo> queueStates_; //Field offset: 0x20
	private int connectedClientCount_; //Field offset: 0x28
	private long timeTravelServerTimeUnixSeconds_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public int ConnectedClientCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<GameConnectionInfo> Instances
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<DebugInfoUpdateNotification> Parser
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

	[DebuggerNonUserCode]
	public long TimeTravelServerTimeUnixSeconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static DebugInfoUpdateNotification() { }

	[DebuggerNonUserCode]
	public DebugInfoUpdateNotification() { }

	[DebuggerNonUserCode]
	public DebugInfoUpdateNotification(DebugInfoUpdateNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DebugInfoUpdateNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DebugInfoUpdateNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public int get_ConnectedClientCount() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<GameConnectionInfo> get_Instances() { }

	public static MessageParser<DebugInfoUpdateNotification> get_Parser() { }

	public RepeatedField<MatchmakingQueueInfo> get_QueueStates() { }

	public long get_TimeTravelServerTimeUnixSeconds() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DebugInfoUpdateNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ConnectedClientCount(int value) { }

	public void set_TimeTravelServerTimeUnixSeconds(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

