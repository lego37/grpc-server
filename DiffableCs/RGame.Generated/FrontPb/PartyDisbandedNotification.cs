namespace FrontPb;

public sealed class PartyDisbandedNotification : IMessage<PartyDisbandedNotification>, IMessage, IEquatable<PartyDisbandedNotification>, IDeepCloneable<PartyDisbandedNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PartyDisbandedNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<PartyDisbandedNotification> _parser; //Field offset: 0x0
	public const int FrontReceiverFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandle frontReceiver_; //Field offset: 0x18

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
	public static MessageParser<PartyDisbandedNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static PartyDisbandedNotification() { }

	[DebuggerNonUserCode]
	public PartyDisbandedNotification() { }

	[DebuggerNonUserCode]
	public PartyDisbandedNotification(PartyDisbandedNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override PartyDisbandedNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(PartyDisbandedNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public PlayerHandle get_FrontReceiver() { }

	public static MessageParser<PartyDisbandedNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(PartyDisbandedNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FrontReceiver(PlayerHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

