namespace CommonPb;

public sealed class MessageContext : IMessage<MessageContext>, IMessage, IEquatable<MessageContext>, IDeepCloneable<MessageContext>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MessageContext <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<MessageContext> _parser; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int MetadataFieldNumber = 2; //Field offset: 0x0
	private static readonly Codec<String, String> _map_metadata_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong id_; //Field offset: 0x18
	private readonly MapField<String, String> metadata_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public ulong Id
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public MapField<String, String> Metadata
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<MessageContext> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static MessageContext() { }

	[DebuggerNonUserCode]
	public MessageContext() { }

	[DebuggerNonUserCode]
	public MessageContext(MessageContext other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override MessageContext Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(MessageContext other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public ulong get_Id() { }

	public MapField<String, String> get_Metadata() { }

	public static MessageParser<MessageContext> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(MessageContext other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Id(ulong value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

