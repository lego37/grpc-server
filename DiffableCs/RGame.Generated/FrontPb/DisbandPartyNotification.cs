namespace FrontPb;

public sealed class DisbandPartyNotification : IMessage<DisbandPartyNotification>, IMessage, IEquatable<DisbandPartyNotification>, IDeepCloneable<DisbandPartyNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DisbandPartyNotification <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<DisbandPartyNotification> _parser; //Field offset: 0x0
	public const int FrontSenderFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName frontSender_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName FrontSender
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<DisbandPartyNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static DisbandPartyNotification() { }

	[DebuggerNonUserCode]
	public DisbandPartyNotification() { }

	[DebuggerNonUserCode]
	public DisbandPartyNotification(DisbandPartyNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DisbandPartyNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(DisbandPartyNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public PlayerHandleWithName get_FrontSender() { }

	public static MessageParser<DisbandPartyNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DisbandPartyNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_FrontSender(PlayerHandleWithName value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

