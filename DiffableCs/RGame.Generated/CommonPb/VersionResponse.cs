namespace CommonPb;

public sealed class VersionResponse : IMessage<VersionResponse>, IMessage, IEquatable<VersionResponse>, IDeepCloneable<VersionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal VersionResponse <.cctor>b__42_0() { }

	}

	private static readonly MessageParser<VersionResponse> _parser; //Field offset: 0x0
	public const int ApiVersionOkFieldNumber = 1; //Field offset: 0x0
	public const int BuildVersionOkFieldNumber = 3; //Field offset: 0x0
	public const int ServerApiVersionFieldNumber = 5; //Field offset: 0x0
	public const int ServerAllowedBuildVersionsFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<VersionBuild> _repeated_serverAllowedBuildVersions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private bool apiVersionOk_; //Field offset: 0x18
	private bool buildVersionOk_; //Field offset: 0x19
	private VersionConfig serverApiVersion_; //Field offset: 0x20
	private readonly RepeatedField<VersionBuild> serverAllowedBuildVersions_; //Field offset: 0x28

	[DebuggerNonUserCode]
	public bool ApiVersionOk
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public bool BuildVersionOk
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public static MessageParser<VersionResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	[DebuggerNonUserCode]
	public RepeatedField<VersionBuild> ServerAllowedBuildVersions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public VersionConfig ServerApiVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	private static VersionResponse() { }

	[DebuggerNonUserCode]
	public VersionResponse() { }

	[DebuggerNonUserCode]
	public VersionResponse(VersionResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override VersionResponse Clone() { }

	[DebuggerNonUserCode]
	public override bool Equals(VersionResponse other) { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	public bool get_ApiVersionOk() { }

	public bool get_BuildVersionOk() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<VersionResponse> get_Parser() { }

	public RepeatedField<VersionBuild> get_ServerAllowedBuildVersions() { }

	public VersionConfig get_ServerApiVersion() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(VersionResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_ApiVersionOk(bool value) { }

	public void set_BuildVersionOk(bool value) { }

	public void set_ServerApiVersion(VersionConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

