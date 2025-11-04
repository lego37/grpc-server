namespace FrontPb;

public sealed class PartyInviteRequestNotification : IMessage<PartyInviteRequestNotification>, IMessage, IEquatable<PartyInviteRequestNotification>, IDeepCloneable<PartyInviteRequestNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyInviteRequestNotification <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<PartyInviteRequestNotification> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ExpiryTimeUnixMillisecondsFieldNumber = 2; //Field offset: 0x0
	public const int FrontReceiverFieldNumber = 3; //Field offset: 0x0
	public const int PartyTypeFieldNumber = 4; //Field offset: 0x0
	public const int GameModeFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private long expiryTimeUnixMilliseconds_; //Field offset: 0x20
	private PlayerHandle frontReceiver_; //Field offset: 0x28
	private PartyType partyType_; //Field offset: 0x30
	private GameMode gameMode_; //Field offset: 0x34

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public long ExpiryTimeUnixMilliseconds
	{
		 get { } //Length: 5
		 set { } //Length: 5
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
	public static MessageParser<PartyInviteRequestNotification> Parser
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
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PartyInviteRequestNotification() { }

	[DebuggerNonUserCode]
	public PartyInviteRequestNotification() { }

	[DebuggerNonUserCode]
	public PartyInviteRequestNotification(PartyInviteRequestNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyInviteRequestNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyInviteRequestNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public long get_ExpiryTimeUnixMilliseconds() { }

	public PlayerHandle get_FrontReceiver() { }

	public GameMode get_GameMode() { }

	public static MessageParser<PartyInviteRequestNotification> get_Parser() { }

	public PartyType get_PartyType() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyInviteRequestNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExpiryTimeUnixMilliseconds(long value) { }

	public void set_FrontReceiver(PlayerHandle value) { }

	public void set_GameMode(GameMode value) { }

	public void set_PartyType(PartyType value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

