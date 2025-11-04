namespace AccountPb;

public sealed class GetEndOfGameProgressionDependenciesResponse : IMessage<GetEndOfGameProgressionDependenciesResponse>, IMessage, IEquatable<GetEndOfGameProgressionDependenciesResponse>, IDeepCloneable<GetEndOfGameProgressionDependenciesResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetEndOfGameProgressionDependenciesResponse <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<GetEndOfGameProgressionDependenciesResponse> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ProgressionFieldNumber = 2; //Field offset: 0x0
	public const int RecentGameHistoryFieldNumber = 3; //Field offset: 0x0
	public const int FeatureFlagsFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private PlayerProgression progression_; //Field offset: 0x20
	private RecentGameHistory recentGameHistory_; //Field offset: 0x28
	private ulong featureFlags_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong FeatureFlags
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetEndOfGameProgressionDependenciesResponse> Parser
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

	private static GetEndOfGameProgressionDependenciesResponse() { }

	[DebuggerNonUserCode]
	public GetEndOfGameProgressionDependenciesResponse() { }

	[DebuggerNonUserCode]
	public GetEndOfGameProgressionDependenciesResponse(GetEndOfGameProgressionDependenciesResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetEndOfGameProgressionDependenciesResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GetEndOfGameProgressionDependenciesResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_FeatureFlags() { }

	public static MessageParser<GetEndOfGameProgressionDependenciesResponse> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public PlayerProgression get_Progression() { }

	public RecentGameHistory get_RecentGameHistory() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetEndOfGameProgressionDependenciesResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FeatureFlags(ulong value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Progression(PlayerProgression value) { }

	public void set_RecentGameHistory(RecentGameHistory value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

