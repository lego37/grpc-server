namespace PartyPb;

public sealed class PartyTryInviteRequest : IMessage<PartyTryInviteRequest>, IMessage, IEquatable<PartyTryInviteRequest>, IDeepCloneable<PartyTryInviteRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyTryInviteRequest <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<PartyTryInviteRequest> _parser; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 7; //Field offset: 0x0
	public const int RegionFieldNumber = 6; //Field offset: 0x0
	public const int RichPresenceJoinSenderFieldNumber = 5; //Field offset: 0x0
	public const int GameModeFieldNumber = 8; //Field offset: 0x0
	public const int DllProfileFieldNumber = 3; //Field offset: 0x0
	public const int RichPresenceJoinRequestFieldNumber = 4; //Field offset: 0x0
	public const int VersionBuildFieldNumber = 2; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private VersionBuild versionBuild_; //Field offset: 0x20
	private DllProfile dllProfile_; //Field offset: 0x28
	private bool richPresenceJoinRequest_; //Field offset: 0x30
	private PlayerHandle richPresenceJoinSender_; //Field offset: 0x38
	private Region region_; //Field offset: 0x40
	private PartyType partyType_; //Field offset: 0x44
	private GameMode gameMode_; //Field offset: 0x48

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public DllProfile DllProfile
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
	public static MessageParser<PartyTryInviteRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PartyType PartyType
	{
		 get { } //Length: 4
		 set { } //Length: 4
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
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool RichPresenceJoinRequest
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PlayerHandle RichPresenceJoinSender
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public VersionBuild VersionBuild
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PartyTryInviteRequest() { }

	[DebuggerNonUserCode]
	public PartyTryInviteRequest() { }

	[DebuggerNonUserCode]
	public PartyTryInviteRequest(PartyTryInviteRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyTryInviteRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyTryInviteRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public DllProfile get_DllProfile() { }

	public GameMode get_GameMode() { }

	public static MessageParser<PartyTryInviteRequest> get_Parser() { }

	public PartyType get_PartyType() { }

	public PlayerHandle get_PlayerHandle() { }

	public Region get_Region() { }

	public bool get_RichPresenceJoinRequest() { }

	public PlayerHandle get_RichPresenceJoinSender() { }

	public VersionBuild get_VersionBuild() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyTryInviteRequest other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DllProfile(DllProfile value) { }

	public void set_GameMode(GameMode value) { }

	public void set_PartyType(PartyType value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_Region(Region value) { }

	public void set_RichPresenceJoinRequest(bool value) { }

	public void set_RichPresenceJoinSender(PlayerHandle value) { }

	public void set_VersionBuild(VersionBuild value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

