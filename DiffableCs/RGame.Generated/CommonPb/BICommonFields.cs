namespace CommonPb;

public sealed class BICommonFields : IMessage<BICommonFields>, IMessage, IEquatable<BICommonFields>, IDeepCloneable<BICommonFields>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal BICommonFields <.cctor>b__72_0() { }

	}

	private static readonly MessageParser<BICommonFields> _parser; //Field offset: 0x0
	public const int SLanguageFieldNumber = 9; //Field offset: 0x0
	public const int SSteamCountryFieldNumber = 8; //Field offset: 0x0
	public const int SCountryFieldNumber = 7; //Field offset: 0x0
	public const int SDeviceModelFieldNumber = 6; //Field offset: 0x0
	public const int SSessionIdFieldNumber = 10; //Field offset: 0x0
	public const int SServerBuildIdFieldNumber = 4; //Field offset: 0x0
	public const int SDeviceIdFieldNumber = 5; //Field offset: 0x0
	public const int SClientBuildIdFieldNumber = 3; //Field offset: 0x0
	public const int IRegionFieldNumber = 2; //Field offset: 0x0
	public const int NSteamIdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ulong nSteamId_; //Field offset: 0x18
	private Region iRegion_; //Field offset: 0x20
	private string sClientBuildId_; //Field offset: 0x28
	private string sServerBuildId_; //Field offset: 0x30
	private string sDeviceId_; //Field offset: 0x38
	private string sDeviceModel_; //Field offset: 0x40
	private string sCountry_; //Field offset: 0x48
	private string sSteamCountry_; //Field offset: 0x50
	private string sLanguage_; //Field offset: 0x58
	private string sSessionId_; //Field offset: 0x60

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[DebuggerNonUserCode]
	public Region IRegion
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public ulong NSteamId
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<BICommonFields> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 231
	}

	[DebuggerNonUserCode]
	public string SClientBuildId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SCountry
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SDeviceId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SDeviceModel
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SLanguage
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SServerBuildId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SSessionId
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	[DebuggerNonUserCode]
	public string SSteamCountry
	{
		 get { } //Length: 5
		 set { } //Length: 246
	}

	private static BICommonFields() { }

	[DebuggerNonUserCode]
	public BICommonFields() { }

	[DebuggerNonUserCode]
	public BICommonFields(BICommonFields other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override BICommonFields Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(BICommonFields other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public Region get_IRegion() { }

	public ulong get_NSteamId() { }

	public static MessageParser<BICommonFields> get_Parser() { }

	public string get_SClientBuildId() { }

	public string get_SCountry() { }

	public string get_SDeviceId() { }

	public string get_SDeviceModel() { }

	public string get_SLanguage() { }

	public string get_SServerBuildId() { }

	public string get_SSessionId() { }

	public string get_SSteamCountry() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(BICommonFields other) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_IRegion(Region value) { }

	public void set_NSteamId(ulong value) { }

	public void set_SClientBuildId(string value) { }

	public void set_SCountry(string value) { }

	public void set_SDeviceId(string value) { }

	public void set_SDeviceModel(string value) { }

	public void set_SLanguage(string value) { }

	public void set_SServerBuildId(string value) { }

	public void set_SSessionId(string value) { }

	public void set_SSteamCountry(string value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

