namespace CommonPb;

public sealed class LobbyState : IMessage<LobbyState>, IMessage, IEquatable<LobbyState>, IDeepCloneable<LobbyState>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyState <.cctor>b__52_0() { }

	}

	private static readonly MessageParser<LobbyState> _parser; //Field offset: 0x0
	public const int LobbyStatusFieldNumber = 1; //Field offset: 0x0
	public const int HostHandleFieldNumber = 2; //Field offset: 0x0
	public const int MembersFieldNumber = 3; //Field offset: 0x0
	public const int GameModeFieldNumber = 4; //Field offset: 0x0
	public const int RegionFieldNumber = 5; //Field offset: 0x0
	public const int GameTryStartExpiryTimeUnixMillisecondsFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<LobbyMember> _repeated_members_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LobbyStatus lobbyStatus_; //Field offset: 0x18
	private PlayerHandleWithName hostHandle_; //Field offset: 0x20
	private readonly RepeatedField<LobbyMember> members_; //Field offset: 0x28
	private GameMode gameMode_; //Field offset: 0x30
	private Region region_; //Field offset: 0x34
	private long gameTryStartExpiryTimeUnixMilliseconds_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public GameMode GameMode
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public long GameTryStartExpiryTimeUnixMilliseconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName HostHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LobbyStatus LobbyStatus
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public RepeatedField<LobbyMember> Members
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyState> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static LobbyState() { }

	[DebuggerNonUserCode]
	public LobbyState() { }

	[DebuggerNonUserCode]
	public LobbyState(LobbyState other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LobbyState Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyState other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public GameMode get_GameMode() { }

	public long get_GameTryStartExpiryTimeUnixMilliseconds() { }

	public PlayerHandleWithName get_HostHandle() { }

	public LobbyStatus get_LobbyStatus() { }

	public RepeatedField<LobbyMember> get_Members() { }

	public static MessageParser<LobbyState> get_Parser() { }

	public Region get_Region() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyState other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameMode(GameMode value) { }

	public void set_GameTryStartExpiryTimeUnixMilliseconds(long value) { }

	public void set_HostHandle(PlayerHandleWithName value) { }

	public void set_LobbyStatus(LobbyStatus value) { }

	public void set_Region(Region value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

