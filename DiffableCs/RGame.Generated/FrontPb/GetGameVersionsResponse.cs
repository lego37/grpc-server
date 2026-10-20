namespace FrontPb;

public sealed class GetGameVersionsResponse : IMessage<GetGameVersionsResponse>, IMessage, IEquatable<GetGameVersionsResponse>, IDeepCloneable<GetGameVersionsResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetGameVersionsResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GetGameVersionsResponse> _parser; //Field offset: 0x0
	public const int GameVersionsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<VersionConfig> _repeated_gameVersions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<VersionConfig> gameVersions_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public RepeatedField<VersionConfig> GameVersions
	{
		 get { } //Length: 5
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetGameVersionsResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GetGameVersionsResponse() { }

	[DebuggerNonUserCode]
	public GetGameVersionsResponse() { }

	[DebuggerNonUserCode]
	public GetGameVersionsResponse(GetGameVersionsResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetGameVersionsResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GetGameVersionsResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<VersionConfig> get_GameVersions() { }

	public static MessageParser<GetGameVersionsResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetGameVersionsResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

