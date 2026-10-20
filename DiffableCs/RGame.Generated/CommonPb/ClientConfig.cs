namespace CommonPb;

public sealed class ClientConfig : IMessage<ClientConfig>, IMessage, IEquatable<ClientConfig>, IDeepCloneable<ClientConfig>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ClientConfig <.cctor>b__57_0() { }

	}

	private static readonly MessageParser<ClientConfig> _parser; //Field offset: 0x0
	public const int FrontApiVersionFieldNumber = 1; //Field offset: 0x0
	public const int GameApiVersionFieldNumber = 2; //Field offset: 0x0
	public const int ClientBuildFieldNumber = 3; //Field offset: 0x0
	public const int DllProfileFieldNumber = 4; //Field offset: 0x0
	public const int DeviceProfileFieldNumber = 5; //Field offset: 0x0
	public const int LocaleFieldNumber = 6; //Field offset: 0x0
	public const int UnifiedBuildVersionFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private VersionConfig frontApiVersion_; //Field offset: 0x18
	private VersionConfig gameApiVersion_; //Field offset: 0x20
	private VersionBuild clientBuild_; //Field offset: 0x28
	private DllProfile dllProfile_; //Field offset: 0x30
	private DeviceProfile deviceProfile_; //Field offset: 0x38
	private string locale_; //Field offset: 0x40
	private VersionConfig unifiedBuildVersion_; //Field offset: 0x48

	[DebuggerNonUserCode]
	public VersionBuild ClientBuild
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
	public DeviceProfile DeviceProfile
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public DllProfile DllProfile
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public VersionConfig FrontApiVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public VersionConfig GameApiVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public string Locale
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public static MessageParser<ClientConfig> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 69
	}

	[DebuggerNonUserCode]
	public VersionConfig UnifiedBuildVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static ClientConfig() { }

	[DebuggerNonUserCode]
	public ClientConfig() { }

	[DebuggerNonUserCode]
	public ClientConfig(ClientConfig other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override ClientConfig Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(ClientConfig other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public VersionBuild get_ClientBuild() { }

	public static MessageDescriptor get_Descriptor() { }

	public DeviceProfile get_DeviceProfile() { }

	public DllProfile get_DllProfile() { }

	public VersionConfig get_FrontApiVersion() { }

	public VersionConfig get_GameApiVersion() { }

	public string get_Locale() { }

	public static MessageParser<ClientConfig> get_Parser() { }

	public VersionConfig get_UnifiedBuildVersion() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(ClientConfig other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ClientBuild(VersionBuild value) { }

	public void set_DeviceProfile(DeviceProfile value) { }

	public void set_DllProfile(DllProfile value) { }

	public void set_FrontApiVersion(VersionConfig value) { }

	public void set_GameApiVersion(VersionConfig value) { }

	public void set_Locale(string value) { }

	public void set_UnifiedBuildVersion(VersionConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

