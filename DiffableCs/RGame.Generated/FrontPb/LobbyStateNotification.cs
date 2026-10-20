namespace FrontPb;

public sealed class LobbyStateNotification : IMessage<LobbyStateNotification>, IMessage, IEquatable<LobbyStateNotification>, IDeepCloneable<LobbyStateNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyStateNotification <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<LobbyStateNotification> _parser; //Field offset: 0x0
	public const int LobbyStateFieldNumber = 1; //Field offset: 0x0
	public const int PermissionsFieldNumber = 2; //Field offset: 0x0
	public const int FrontReceiverFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private LobbyState lobbyState_; //Field offset: 0x18
	private LobbyPermissions permissions_; //Field offset: 0x20
	private PlayerHandle frontReceiver_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public PlayerHandle FrontReceiver
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public LobbyState LobbyState
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyStateNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public LobbyPermissions Permissions
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static LobbyStateNotification() { }

	[DebuggerNonUserCode]
	public LobbyStateNotification() { }

	[DebuggerNonUserCode]
	public LobbyStateNotification(LobbyStateNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LobbyStateNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyStateNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public PlayerHandle get_FrontReceiver() { }

	public LobbyState get_LobbyState() { }

	public static MessageParser<LobbyStateNotification> get_Parser() { }

	public LobbyPermissions get_Permissions() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyStateNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FrontReceiver(PlayerHandle value) { }

	public void set_LobbyState(LobbyState value) { }

	public void set_Permissions(LobbyPermissions value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

