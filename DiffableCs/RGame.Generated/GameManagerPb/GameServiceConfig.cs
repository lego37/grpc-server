namespace GameManagerPb;

public sealed class GameServiceConfig : IMessage<GameServiceConfig>, IMessage, IEquatable<GameServiceConfig>, IDeepCloneable<GameServiceConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameServiceConfig <.cctor>b__47_0() { }

	}

	private static readonly MessageParser<GameServiceConfig> _parser; //Field offset: 0x0
	public const int ServiceHandleFieldNumber = 1; //Field offset: 0x0
	public const int ExternalAddressFieldNumber = 2; //Field offset: 0x0
	public const int ExternalPortFieldNumber = 3; //Field offset: 0x0
	public const int GameVersionFieldNumber = 4; //Field offset: 0x0
	public const int RegionFieldNumber = 5; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ServiceHandle serviceHandle_; //Field offset: 0x18
	private string externalAddress_; //Field offset: 0x20
	private int externalPort_; //Field offset: 0x28
	private VersionConfig gameVersion_; //Field offset: 0x30
	private Region region_; //Field offset: 0x38

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public string ExternalAddress
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public int ExternalPort
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public VersionConfig GameVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GameServiceConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public Region Region
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ServiceHandle ServiceHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static GameServiceConfig() { }

	[DebuggerNonUserCode]
	public GameServiceConfig() { }

	[DebuggerNonUserCode]
	public GameServiceConfig(GameServiceConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameServiceConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameServiceConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_ExternalAddress() { }

	public int get_ExternalPort() { }

	public VersionConfig get_GameVersion() { }

	public static MessageParser<GameServiceConfig> get_Parser() { }

	public Region get_Region() { }

	public ServiceHandle get_ServiceHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameServiceConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ExternalAddress(string value) { }

	public void set_ExternalPort(int value) { }

	public void set_GameVersion(VersionConfig value) { }

	public void set_Region(Region value) { }

	public void set_ServiceHandle(ServiceHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

