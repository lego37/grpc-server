namespace CommonPb;

public sealed class ServerConfig : IMessage<ServerConfig>, IMessage, IEquatable<ServerConfig>, IDeepCloneable<ServerConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ServerConfig <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<ServerConfig> _parser; //Field offset: 0x0
	public const int NameFieldNumber = 1; //Field offset: 0x0
	public const int AddressFieldNumber = 2; //Field offset: 0x0
	public const int PortFieldNumber = 3; //Field offset: 0x0
	public const int ServiceApiVersionFieldNumber = 4; //Field offset: 0x0
	public const int RegionFieldNumber = 8; //Field offset: 0x0
	public const int BuildAllowListFieldNumber = 5; //Field offset: 0x0
	public const int ServiceHandleFieldNumber = 7; //Field offset: 0x0
	public const int MinBuildVersionFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<VersionBuild> _repeated_buildAllowList_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string name_; //Field offset: 0x18
	private string address_; //Field offset: 0x20
	private int port_; //Field offset: 0x28
	private VersionConfig serviceApiVersion_; //Field offset: 0x30
	private readonly RepeatedField<VersionBuild> buildAllowList_; //Field offset: 0x38
	private VersionBuild minBuildVersion_; //Field offset: 0x40
	private ServiceHandle serviceHandle_; //Field offset: 0x48
	private Region region_; //Field offset: 0x50

	[DebuggerNonUserCode]
	public string Address
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public RepeatedField<VersionBuild> BuildAllowList
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public VersionBuild MinBuildVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public string Name
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<ServerConfig> Parser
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

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public VersionConfig ServiceApiVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public ServiceHandle ServiceHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ServerConfig() { }

	[DebuggerNonUserCode]
	public ServerConfig() { }

	[DebuggerNonUserCode]
	public ServerConfig(ServerConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ServerConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ServerConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public string get_Address() { }

	public RepeatedField<VersionBuild> get_BuildAllowList() { }

	public static MessageDescriptor get_Descriptor() { }

	public VersionBuild get_MinBuildVersion() { }

	public string get_Name() { }

	public static MessageParser<ServerConfig> get_Parser() { }

	public int get_Port() { }

	public Region get_Region() { }

	public VersionConfig get_ServiceApiVersion() { }

	public ServiceHandle get_ServiceHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ServerConfig other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Address(string value) { }

	public void set_MinBuildVersion(VersionBuild value) { }

	public void set_Name(string value) { }

	public void set_Port(int value) { }

	public void set_Region(Region value) { }

	public void set_ServiceApiVersion(VersionConfig value) { }

	public void set_ServiceHandle(ServiceHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

