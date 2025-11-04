namespace FrontPb;

public sealed class LobbyClosedNotification : IMessage<LobbyClosedNotification>, IMessage, IEquatable<LobbyClosedNotification>, IDeepCloneable<LobbyClosedNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal LobbyClosedNotification <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<LobbyClosedNotification> _parser; //Field offset: 0x0
	public const int FrontReceiverFieldNumber = 2; //Field offset: 0x0
	public const int ClosureTypeFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle frontReceiver_; //Field offset: 0x18
	private LobbyCloseType closureType_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public LobbyCloseType ClosureType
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
	public PlayerHandle FrontReceiver
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<LobbyClosedNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static LobbyClosedNotification() { }

	[DebuggerNonUserCode]
	public LobbyClosedNotification() { }

	[DebuggerNonUserCode]
	public LobbyClosedNotification(LobbyClosedNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override LobbyClosedNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(LobbyClosedNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public LobbyCloseType get_ClosureType() { }

	public static MessageDescriptor get_Descriptor() { }

	public PlayerHandle get_FrontReceiver() { }

	public static MessageParser<LobbyClosedNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(LobbyClosedNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClosureType(LobbyCloseType value) { }

	public void set_FrontReceiver(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

