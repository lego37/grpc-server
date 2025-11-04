namespace CommonPb;

public sealed class HandledDrops : IMessage<HandledDrops>, IMessage, IEquatable<HandledDrops>, IDeepCloneable<HandledDrops>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal HandledDrops <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<HandledDrops> _parser; //Field offset: 0x0
	public const int SocialLinkTypeFieldNumber = 1; //Field offset: 0x0
	public const int HandledDropIdsFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<String> _repeated_handledDropIds_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private SocialLinkTypeFlag socialLinkType_; //Field offset: 0x18
	private readonly RepeatedField<String> handledDropIds_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<String> HandledDropIds
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<HandledDrops> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public SocialLinkTypeFlag SocialLinkType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static HandledDrops() { }

	[DebuggerNonUserCode]
	public HandledDrops() { }

	[DebuggerNonUserCode]
	public HandledDrops(HandledDrops other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override HandledDrops Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(HandledDrops other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<String> get_HandledDropIds() { }

	public static MessageParser<HandledDrops> get_Parser() { }

	public SocialLinkTypeFlag get_SocialLinkType() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(HandledDrops other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_SocialLinkType(SocialLinkTypeFlag value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

