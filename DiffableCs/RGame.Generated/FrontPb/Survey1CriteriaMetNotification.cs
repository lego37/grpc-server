namespace FrontPb;

public sealed class Survey1CriteriaMetNotification : IMessage<Survey1CriteriaMetNotification>, IMessage, IEquatable<Survey1CriteriaMetNotification>, IDeepCloneable<Survey1CriteriaMetNotification>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Survey1CriteriaMetNotification <.cctor>b__22_0() { }

	}

	private static readonly MessageParser<Survey1CriteriaMetNotification> _parser; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<Survey1CriteriaMetNotification> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static Survey1CriteriaMetNotification() { }

	[DebuggerNonUserCode]
	public Survey1CriteriaMetNotification() { }

	[DebuggerNonUserCode]
	public Survey1CriteriaMetNotification(Survey1CriteriaMetNotification other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override Survey1CriteriaMetNotification Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(Survey1CriteriaMetNotification other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<Survey1CriteriaMetNotification> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(Survey1CriteriaMetNotification other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

