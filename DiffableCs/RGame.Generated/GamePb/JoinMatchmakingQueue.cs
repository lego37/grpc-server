namespace GamePb;

public sealed class JoinMatchmakingQueue : IMessage<JoinMatchmakingQueue>, IMessage, IEquatable<JoinMatchmakingQueue>, IDeepCloneable<JoinMatchmakingQueue>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JoinMatchmakingQueue <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<JoinMatchmakingQueue> _parser; //Field offset: 0x0
	public const int PartyMembersFieldNumber = 2; //Field offset: 0x0
	public const int TimeJoinedQueueFieldNumber = 3; //Field offset: 0x0
	public const int RegionFieldNumber = 4; //Field offset: 0x0
	public const int GameModeFieldNumber = 5; //Field offset: 0x0
	public const int GameConfigParametersFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<MatchmakingPartyMember> _repeated_partyMembers_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<MatchmakingPartyMember> partyMembers_; //Field offset: 0x18
	private long timeJoinedQueue_; //Field offset: 0x20
	private Region region_; //Field offset: 0x28
	private GameMode gameMode_; //Field offset: 0x2C
	private GameConfigParameters gameConfigParameters_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public GameConfigParameters GameConfigParameters
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<JoinMatchmakingQueue> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public RepeatedField<MatchmakingPartyMember> PartyMembers
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long TimeJoinedQueue
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	private static JoinMatchmakingQueue() { }

	[DebuggerNonUserCode]
	public JoinMatchmakingQueue() { }

	[DebuggerNonUserCode]
	public JoinMatchmakingQueue(JoinMatchmakingQueue other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override JoinMatchmakingQueue Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(JoinMatchmakingQueue other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameConfigParameters get_GameConfigParameters() { }

	public GameMode get_GameMode() { }

	public static MessageParser<JoinMatchmakingQueue> get_Parser() { }

	public RepeatedField<MatchmakingPartyMember> get_PartyMembers() { }

	public Region get_Region() { }

	public long get_TimeJoinedQueue() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(JoinMatchmakingQueue other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameConfigParameters(GameConfigParameters value) { }

	public void set_GameMode(GameMode value) { }

	public void set_Region(Region value) { }

	public void set_TimeJoinedQueue(long value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

