namespace CommonPb;

public sealed class AIS_Instructions : IMessage<AIS_Instructions>, IMessage, IEquatable<AIS_Instructions>, IDeepCloneable<AIS_Instructions>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AIS_Instructions <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<AIS_Instructions> _parser; //Field offset: 0x0
	public const int TypeFieldNumber = 1; //Field offset: 0x0
	public const int UrlFieldNumber = 2; //Field offset: 0x0
	public const int ModalFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private AIS_FactType type_; //Field offset: 0x18
	private string url_; //Field offset: 0x20
	private bool modal_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public bool Modal
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageParser<AIS_Instructions> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public AIS_FactType Type
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public string Url
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static AIS_Instructions() { }

	[DebuggerNonUserCode]
	public AIS_Instructions() { }

	[DebuggerNonUserCode]
	public AIS_Instructions(AIS_Instructions other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override AIS_Instructions Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(AIS_Instructions other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_Modal() { }

	public static MessageParser<AIS_Instructions> get_Parser() { }

	public AIS_FactType get_Type() { }

	public string get_Url() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(AIS_Instructions other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Modal(bool value) { }

	public void set_Type(AIS_FactType value) { }

	public void set_Url(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

