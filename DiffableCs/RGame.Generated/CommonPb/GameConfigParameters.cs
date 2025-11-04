namespace CommonPb;

public sealed class GameConfigParameters : IMessage<GameConfigParameters>, IMessage, IEquatable<GameConfigParameters>, IDeepCloneable<GameConfigParameters>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameConfigParameters <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<GameConfigParameters> _parser; //Field offset: 0x0
	public const int GameApiVersionFieldNumber = 1; //Field offset: 0x0
	public const int BuildVersionFieldNumber = 2; //Field offset: 0x0
	public const int DllProfileFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private VersionConfig gameApiVersion_; //Field offset: 0x18
	private VersionBuild buildVersion_; //Field offset: 0x20
	private DllProfile dllProfile_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public VersionBuild BuildVersion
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
	public DllProfile DllProfile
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
	public static MessageParser<GameConfigParameters> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GameConfigParameters() { }

	[DebuggerNonUserCode]
	public GameConfigParameters() { }

	[DebuggerNonUserCode]
	public GameConfigParameters(GameConfigParameters other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GameConfigParameters Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(GameConfigParameters other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public VersionBuild get_BuildVersion() { }

	public static MessageDescriptor get_Descriptor() { }

	public DllProfile get_DllProfile() { }

	public VersionConfig get_GameApiVersion() { }

	public static MessageParser<GameConfigParameters> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GameConfigParameters other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_BuildVersion(VersionBuild value) { }

	public void set_DllProfile(DllProfile value) { }

	public void set_GameApiVersion(VersionConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

