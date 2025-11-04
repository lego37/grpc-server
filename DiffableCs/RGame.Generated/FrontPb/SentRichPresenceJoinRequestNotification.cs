namespace FrontPb;

public sealed class SentRichPresenceJoinRequestNotification : IMessage<SentRichPresenceJoinRequestNotification>, IMessage, IEquatable<SentRichPresenceJoinRequestNotification>, IDeepCloneable<SentRichPresenceJoinRequestNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SentRichPresenceJoinRequestNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<SentRichPresenceJoinRequestNotification> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle playerHandle_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<SentRichPresenceJoinRequestNotification> Parser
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

	private static SentRichPresenceJoinRequestNotification() { }

	[DebuggerNonUserCode]
	public SentRichPresenceJoinRequestNotification() { }

	[DebuggerNonUserCode]
	public SentRichPresenceJoinRequestNotification(SentRichPresenceJoinRequestNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override SentRichPresenceJoinRequestNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(SentRichPresenceJoinRequestNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SentRichPresenceJoinRequestNotification> get_Parser() { }

	public PlayerHandle get_PlayerHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(SentRichPresenceJoinRequestNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_PlayerHandle(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

