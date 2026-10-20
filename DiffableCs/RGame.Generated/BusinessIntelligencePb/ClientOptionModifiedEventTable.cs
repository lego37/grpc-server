namespace BusinessIntelligencePb;

public sealed class ClientOptionModifiedEventTable : IMessage<ClientOptionModifiedEventTable>, IMessage, IEquatable<ClientOptionModifiedEventTable>, IDeepCloneable<ClientOptionModifiedEventTable>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientOptionModifiedEventTable <.cctor>b__32_0() { }

	}

	private static readonly MessageParser<ClientOptionModifiedEventTable> _parser; //Field offset: 0x0
	public const int IOptionTypeFieldNumber = 12; //Field offset: 0x0
	public const int SOptionValueFieldNumber = 13; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private BIClientOptionType iOptionType_; //Field offset: 0x18
	private string sOptionValue_; //Field offset: 0x20

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public BIClientOptionType IOptionType
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientOptionModifiedEventTable> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public string SOptionValue
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static ClientOptionModifiedEventTable() { }

	[DebuggerNonUserCode]
	public ClientOptionModifiedEventTable() { }

	[DebuggerNonUserCode]
	public ClientOptionModifiedEventTable(ClientOptionModifiedEventTable other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientOptionModifiedEventTable Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientOptionModifiedEventTable other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public BIClientOptionType get_IOptionType() { }

	public static MessageParser<ClientOptionModifiedEventTable> get_Parser() { }

	public string get_SOptionValue() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientOptionModifiedEventTable other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IOptionType(BIClientOptionType value) { }

	public void set_SOptionValue(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

