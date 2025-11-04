namespace AccountPb;

public sealed class StartSessionRequest : IMessage<StartSessionRequest>, IMessage, IEquatable<StartSessionRequest>, IDeepCloneable<StartSessionRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StartSessionRequest <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<StartSessionRequest> _parser; //Field offset: 0x0
	public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
	public const int RegionFieldNumber = 2; //Field offset: 0x0
	public const int CountryFieldNumber = 3; //Field offset: 0x0
	public const int BuildFieldNumber = 4; //Field offset: 0x0
	public const int ServiceHandleFieldNumber = 5; //Field offset: 0x0
	public const int DevLoginDataFieldNumber = 6; //Field offset: 0x0
	public const int BiCommonFieldsFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private PlayerHandleWithName playerHandle_; //Field offset: 0x18
	private Region region_; //Field offset: 0x20
	private Country country_; //Field offset: 0x28
	private VersionBuild build_; //Field offset: 0x30
	private ServiceHandle serviceHandle_; //Field offset: 0x38
	private DevLoginData devLoginData_; //Field offset: 0x40
	private BICommonFields biCommonFields_; //Field offset: 0x48

	[DebuggerNonUserCode]
	public BICommonFields BiCommonFields
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public VersionBuild Build
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public Country Country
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
	public DevLoginData DevLoginData
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<StartSessionRequest> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public PlayerHandleWithName PlayerHandle
	{
		 get { } //Length: 5
		 set { } //Length: 82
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

	private static StartSessionRequest() { }

	[DebuggerNonUserCode]
	public StartSessionRequest() { }

	[DebuggerNonUserCode]
	public StartSessionRequest(StartSessionRequest other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override StartSessionRequest Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(StartSessionRequest other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public BICommonFields get_BiCommonFields() { }

	public VersionBuild get_Build() { }

	public Country get_Country() { }

	public static MessageDescriptor get_Descriptor() { }

	public DevLoginData get_DevLoginData() { }

	public static MessageParser<StartSessionRequest> get_Parser() { }

	public PlayerHandleWithName get_PlayerHandle() { }

	public Region get_Region() { }

	public ServiceHandle get_ServiceHandle() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(StartSessionRequest other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BiCommonFields(BICommonFields value) { }

	public void set_Build(VersionBuild value) { }

	public void set_Country(Country value) { }

	public void set_DevLoginData(DevLoginData value) { }

	public void set_PlayerHandle(PlayerHandleWithName value) { }

	public void set_Region(Region value) { }

	public void set_ServiceHandle(ServiceHandle value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

