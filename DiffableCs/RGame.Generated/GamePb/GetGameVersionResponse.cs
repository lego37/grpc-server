namespace GamePb;

public sealed class GetGameVersionResponse : IMessage<GetGameVersionResponse>, IMessage, IEquatable<GetGameVersionResponse>, IDeepCloneable<GetGameVersionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GetGameVersionResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<GetGameVersionResponse> _parser; //Field offset: 0x0
	public const int GameVersionFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private VersionConfig gameVersion_; //Field offset: 0x18

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[DebuggerNonUserCode]
	public VersionConfig GameVersion
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	[DebuggerNonUserCode]
	public static MessageParser<GetGameVersionResponse> Parser
	{
		 get { } //Length: 83
	}

	[DebuggerNonUserCode]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 234
	}

	private static GetGameVersionResponse() { }

	[DebuggerNonUserCode]
	public GetGameVersionResponse() { }

	[DebuggerNonUserCode]
	public GetGameVersionResponse(GetGameVersionResponse other) { }

	[DebuggerNonUserCode]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	public override GetGameVersionResponse Clone() { }

	[DebuggerNonUserCode]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	public override bool Equals(GetGameVersionResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public VersionConfig get_GameVersion() { }

	public static MessageParser<GetGameVersionResponse> get_Parser() { }

	[DebuggerNonUserCode]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	public override void MergeFrom(GetGameVersionResponse other) { }

	[DebuggerNonUserCode]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_GameVersion(VersionConfig value) { }

	[DebuggerNonUserCode]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	public override void WriteTo(CodedOutputStream output) { }

}

