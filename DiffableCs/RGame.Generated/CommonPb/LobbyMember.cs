namespace CommonPb;

public sealed class LobbyMember : IMessage<LobbyMember>, IMessage, IEquatable<LobbyMember>, IDeepCloneable<LobbyMember>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyMember <.cctor>b__67_0() { }

	}

	private static readonly MessageParser<LobbyMember> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int PlayerFrontHandleFieldNumber = 2; //Field offset: 0x0
	public const int IsHostFieldNumber = 3; //Field offset: 0x0
	public const int LobbyRoleFieldNumber = 4; //Field offset: 0x0
	public const int LeagueFieldNumber = 9; //Field offset: 0x0
	public const int RoleSlotFieldNumber = 5; //Field offset: 0x0
	public const int ExternalRatingFieldNumber = 8; //Field offset: 0x0
	public const int BannerIdFieldNumber = 6; //Field offset: 0x0
	public const int PortraitIdFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private ServiceHandle playerFrontHandle_; //Field offset: 0x20
	private bool isHost_; //Field offset: 0x28
	private LobbyRole lobbyRole_; //Field offset: 0x2C
	private int roleSlot_; //Field offset: 0x30
	private uint bannerId_; //Field offset: 0x34
	private uint portraitId_; //Field offset: 0x38
	private int externalRating_; //Field offset: 0x3C
	private MatchmakingLeague league_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public uint BannerId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public int ExternalRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool IsHost
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public MatchmakingLeague League
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public LobbyRole LobbyRole
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyMember> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public ServiceHandle PlayerFrontHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public uint PortraitId
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public int RoleSlot
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static LobbyMember() { }

	[DebuggerNonUserCode]
	public LobbyMember() { }

	[DebuggerNonUserCode]
	public LobbyMember(LobbyMember other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LobbyMember Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyMember other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public uint get_BannerId() { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalRating() { }

	public bool get_IsHost() { }

	public MatchmakingLeague get_League() { }

	public LobbyRole get_LobbyRole() { }

	public static MessageParser<LobbyMember> get_Parser() { }

	public ServiceHandle get_PlayerFrontHandle() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public uint get_PortraitId() { }

	public int get_RoleSlot() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyMember other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BannerId(uint value) { }

	public void set_ExternalRating(int value) { }

	public void set_IsHost(bool value) { }

	public void set_League(MatchmakingLeague value) { }

	public void set_LobbyRole(LobbyRole value) { }

	public void set_PlayerFrontHandle(ServiceHandle value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	public void set_PortraitId(uint value) { }

	public void set_RoleSlot(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

