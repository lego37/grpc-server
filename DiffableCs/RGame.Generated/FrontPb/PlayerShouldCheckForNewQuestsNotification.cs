namespace FrontPb;

public sealed class PlayerShouldCheckForNewQuestsNotification : IMessage<PlayerShouldCheckForNewQuestsNotification>, IMessage, IEquatable<PlayerShouldCheckForNewQuestsNotification>, IDeepCloneable<PlayerShouldCheckForNewQuestsNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayerShouldCheckForNewQuestsNotification <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<PlayerShouldCheckForNewQuestsNotification> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int ServiceHandleFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18
	private ServiceHandle serviceHandle_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<PlayerShouldCheckForNewQuestsNotification> Parser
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
	public ServiceHandle ServiceHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static PlayerShouldCheckForNewQuestsNotification() { }

	[DebuggerNonUserCode]
	public PlayerShouldCheckForNewQuestsNotification() { }

	[DebuggerNonUserCode]
	public PlayerShouldCheckForNewQuestsNotification(PlayerShouldCheckForNewQuestsNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PlayerShouldCheckForNewQuestsNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(PlayerShouldCheckForNewQuestsNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<PlayerShouldCheckForNewQuestsNotification> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	public ServiceHandle get_ServiceHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PlayerShouldCheckForNewQuestsNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	public void set_ServiceHandle(ServiceHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

