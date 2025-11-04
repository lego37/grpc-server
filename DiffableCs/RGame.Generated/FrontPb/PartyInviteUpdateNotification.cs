namespace FrontPb;

public sealed class PartyInviteUpdateNotification : IMessage<PartyInviteUpdateNotification>, IMessage, IEquatable<PartyInviteUpdateNotification>, IDeepCloneable<PartyInviteUpdateNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyInviteUpdateNotification <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<PartyInviteUpdateNotification> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int InviteStateFieldNumber = 2; //Field offset: 0x0
	public const int FrontReceiverFieldNumber = 3; //Field offset: 0x0
	public const int PartyLeaderFieldNumber = 4; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 5; //Field offset: 0x0
	public const int ExternalTeamRatingFieldNumber = 6; //Field offset: 0x0
	public const int GameModeFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private PartyInviteState inviteState_; //Field offset: 0x20
	private PlayerHandle frontReceiver_; //Field offset: 0x28
	private PlayerHandleWithName partyLeader_; //Field offset: 0x30
	private PartyType partyType_; //Field offset: 0x38
	private int externalTeamRating_; //Field offset: 0x3C
	private GameMode gameMode_; //Field offset: 0x40

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public int ExternalTeamRating
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public PlayerHandle FrontReceiver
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
	public PartyInviteState InviteState
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<PartyInviteUpdateNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PartyLeader
	{
		 get { } //Length: 5
		 set { } //Length: 82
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
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PartyInviteUpdateNotification() { }

	[DebuggerNonUserCode]
	public PartyInviteUpdateNotification() { }

	[DebuggerNonUserCode]
	public PartyInviteUpdateNotification(PartyInviteUpdateNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyInviteUpdateNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyInviteUpdateNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public int get_ExternalTeamRating() { }

	public PlayerHandle get_FrontReceiver() { }

	public GameMode get_GameMode() { }

	public PartyInviteState get_InviteState() { }

	public static MessageParser<PartyInviteUpdateNotification> get_Parser() { }

	public PlayerHandleWithName get_PartyLeader() { }

	public PartyType get_PartyType() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyInviteUpdateNotification other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExternalTeamRating(int value) { }

	public void set_FrontReceiver(PlayerHandle value) { }

	public void set_GameMode(GameMode value) { }

	public void set_InviteState(PartyInviteState value) { }

	public void set_PartyLeader(PlayerHandleWithName value) { }

	public void set_PartyType(PartyType value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

