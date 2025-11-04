namespace AccountPb;

public sealed class SaveProgressionRequest : IMessage<SaveProgressionRequest>, IMessage, IEquatable<SaveProgressionRequest>, IDeepCloneable<SaveProgressionRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SaveProgressionRequest <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<SaveProgressionRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ProgressionFieldNumber = 2; //Field offset: 0x0
	public const int RecentGameHistoryFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private PlayerProgression progression_; //Field offset: 0x20
	private RecentGameHistory recentGameHistory_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SaveProgressionRequest> Parser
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
	public PlayerProgression Progression
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public RecentGameHistory RecentGameHistory
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static SaveProgressionRequest() { }

	[DebuggerNonUserCode]
	public SaveProgressionRequest() { }

	[DebuggerNonUserCode]
	public SaveProgressionRequest(SaveProgressionRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SaveProgressionRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(SaveProgressionRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SaveProgressionRequest> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public PlayerProgression get_Progression() { }

	public RecentGameHistory get_RecentGameHistory() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SaveProgressionRequest other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Progression(PlayerProgression value) { }

	public void set_RecentGameHistory(RecentGameHistory value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

