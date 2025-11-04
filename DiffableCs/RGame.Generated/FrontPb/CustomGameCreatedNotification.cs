namespace FrontPb;

public sealed class CustomGameCreatedNotification : IMessage<CustomGameCreatedNotification>, IMessage, IEquatable<CustomGameCreatedNotification>, IDeepCloneable<CustomGameCreatedNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CustomGameCreatedNotification <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<CustomGameCreatedNotification> _parser; //Field offset: 0x0
	public const int CreatedGameFieldNumber = 1; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 2; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private GameConnectionInfo createdGame_; //Field offset: 0x18
	private PlayerHandle playerHandle_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public GameConnectionInfo CreatedGame
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<CustomGameCreatedNotification> Parser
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

	private static CustomGameCreatedNotification() { }

	[DebuggerNonUserCode]
	public CustomGameCreatedNotification() { }

	[DebuggerNonUserCode]
	public CustomGameCreatedNotification(CustomGameCreatedNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override CustomGameCreatedNotification Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(CustomGameCreatedNotification other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public GameConnectionInfo get_CreatedGame() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<CustomGameCreatedNotification> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CustomGameCreatedNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_CreatedGame(GameConnectionInfo value) { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

