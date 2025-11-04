namespace DataPb;

public sealed class DataConfig : IMessage<DataConfig>, IMessage, IEquatable<DataConfig>, IDeepCloneable<DataConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DataConfig <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<DataConfig> _parser; //Field offset: 0x0
	public const int NameFieldNumber = 1; //Field offset: 0x0
	public const int AddressFieldNumber = 2; //Field offset: 0x0
	public const int PortFieldNumber = 3; //Field offset: 0x0
	public const int DataApiVersionFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string name_; //Field offset: 0x18
	private string address_; //Field offset: 0x20
	private int port_; //Field offset: 0x28
	private VersionConfig dataApiVersion_; //Field offset: 0x30

	[DebuggerNonUserCode]
	public string Address
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public VersionConfig DataApiVersion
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
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<DataConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public int Port
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	private static DataConfig() { }

	[DebuggerNonUserCode]
	public DataConfig() { }

	[DebuggerNonUserCode]
	public DataConfig(DataConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override DataConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(DataConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_Address() { }

	public VersionConfig get_DataApiVersion() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Name() { }

	public static MessageParser<DataConfig> get_Parser() { }

	public int get_Port() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(DataConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Address(string value) { }

	public void set_DataApiVersion(VersionConfig value) { }

	public void set_Name(string value) { }

	public void set_Port(int value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

